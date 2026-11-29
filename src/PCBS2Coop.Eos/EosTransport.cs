using System.Text;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.P2P;
using PCBS2Coop.Network;

namespace PCBS2Coop.Eos;

/// <summary>Single-peer transport authenticated by EOS. CoopSession still validates the game's compatibility hello.</summary>
internal sealed class EosTransport : ISessionTransport
{
    private const byte GameChannel = 37;
    private const byte CloseFrame = 4;
    private readonly P2PInterface _p2p;
    private readonly LobbyInterface _lobby;
    private readonly ProductUserId _local;
    private readonly string _lobbyId;
    private readonly bool _host;
    private readonly Func<bool> _hostReady;
    private readonly SocketId _socket;
    private readonly byte[] _buffer = new byte[P2PInterface.MAX_PACKET_SIZE];
    private readonly Func<byte[], FrameSendResult> _sendReliable;
    private ReceivePacketOptions _receiveOptions;
    private PacketStream _stream = NewStream();
    private ProductUserId? _remote, _pendingPeer;
    private ulong _requestNotice, _establishedNotice, _closedNotice, _memberNotice;
    private bool _started, _disposed, _remoteClosed;
    private long _helloDeadline, _pendingDeadline, _nextMemberCheck;
    private string? _failure, _nativeClose;

    public string Name => "Epic";
    public bool IsConnected { get; private set; }
    public int PingMs => -1;
    public Func<byte[], string?>? ValidateHello { get; set; }
    public event Action? Connected;
    public event Action<string>? Disconnected;
    public event Action<byte[], SessionDelivery>? Received;
    public event Action<string>? Log;

    internal EosTransport(P2PInterface p2p, LobbyInterface lobby, ProductUserId local, ProductUserId? owner,
        string lobbyId, bool host, Func<bool> hostReady)
    {
        _p2p = p2p;
        _lobby = lobby;
        _local = local;
        _remote = owner;
        _lobbyId = lobbyId;
        _host = host;
        _hostReady = hostReady;
        _socket = new SocketId { SocketName = "pcbs" + lobbyId[..Math.Min(lobbyId.Length, 24)] };
        _receiveOptions = new ReceivePacketOptions { LocalUserId = local, RequestedChannel = GameChannel, MaxDataSizeBytes = (uint)_buffer.Length };
        _sendReliable = frame => SendNative(frame, reliable: true);
    }

    private static PacketStream NewStream() => new(frameBytes: P2PInterface.MAX_PACKET_SIZE);

    public bool Start(Role role, byte[] hello, out string error)
    {
        error = "";
        if (_started || _disposed || role != (_host ? Role.Host : Role.Client))
        { error = "The Epic transport is no longer available."; return false; }
        _started = true;
        var request = new AddNotifyPeerConnectionRequestOptions { LocalUserId = _local, SocketId = _socket };
        _requestNotice = _p2p.AddNotifyPeerConnectionRequest(ref request, null, OnRequest);
        var established = new AddNotifyPeerConnectionEstablishedOptions { LocalUserId = _local, SocketId = _socket };
        _establishedNotice = _p2p.AddNotifyPeerConnectionEstablished(ref established, null, OnEstablished);
        var closed = new AddNotifyPeerConnectionClosedOptions { LocalUserId = _local, SocketId = _socket };
        _closedNotice = _p2p.AddNotifyPeerConnectionClosed(ref closed, null, OnClosed);
        var member = new AddNotifyLobbyMemberStatusReceivedOptions();
        _memberNotice = _lobby.AddNotifyLobbyMemberStatusReceived(ref member, null, OnMember);
        if (_requestNotice == 0 || _establishedNotice == 0 || _closedNotice == 0 || _memberNotice == 0)
        { error = "Epic could not start the connection callbacks."; return false; }
        if (_host) return true;
        if (_remote == null || !Accept(_remote) || !_stream.Enqueue(hello))
        { error = _failure ?? "Epic could not start the compatibility handshake."; return false; }
        _helloDeadline = Environment.TickCount64 + 30_000;
        return true;
    }

    private void OnRequest(ref OnIncomingConnectionRequestInfo request)
    {
        var peer = request.RemoteUserId;
        if (_disposed || request.SocketId?.SocketName != _socket.SocketName || peer == _local) return;
        if (!_host)
        {
            if (peer == _remote) Accept(peer);
            return;
        }
        if (_remote == peer) { Accept(peer); return; }
        if (_remote != null || !_hostReady() || (_pendingPeer != null && _pendingPeer != peer))
        {
            ClosePeer(peer);
            return;
        }
        if (_pendingPeer == null)
        {
            _pendingPeer = peer;
            _pendingDeadline = Environment.TickCount64 + 3_000;
            _nextMemberCheck = 0;
        }
    }

    private void CheckPendingPeer()
    {
        if (_pendingPeer is not { } peer) return;
        var now = Environment.TickCount64;
        if (now >= _nextMemberCheck && _hostReady() && IsLobbyMember(peer))
        {
            _pendingPeer = null;
            _remote = peer;
            _helloDeadline = now + 30_000;
            Accept(peer);
            return;
        }
        if (now >= _pendingDeadline)
        {
            _pendingPeer = null;
            ClosePeer(peer);
        }
        else if (now >= _nextMemberCheck) _nextMemberCheck = now + 100;
    }

    private bool IsLobbyMember(ProductUserId peer)
    {
        var copy = new CopyLobbyDetailsHandleOptions { LocalUserId = _local, LobbyId = _lobbyId };
        if (_lobby.CopyLobbyDetailsHandle(ref copy, out var details) != Result.Success) return false;
        try
        {
            var countOptions = new LobbyDetailsGetMemberCountOptions();
            var count = details.GetMemberCount(ref countOptions);
            for (uint i = 0; i < count; i++)
            {
                var member = new LobbyDetailsGetMemberByIndexOptions { MemberIndex = i };
                if (details.GetMemberByIndex(ref member) == peer) return true;
            }
            return false;
        }
        finally { details.Release(); }
    }

    private bool Accept(ProductUserId peer)
    {
        var options = new AcceptConnectionOptions { LocalUserId = _local, RemoteUserId = peer, SocketId = _socket };
        var result = _p2p.AcceptConnection(ref options);
        if (result == Result.Success) return true;
        _failure ??= $"Epic could not accept the peer ({result}).";
        return false;
    }

    private void OnEstablished(ref OnPeerConnectionEstablishedInfo connection)
    {
        if (_disposed || connection.RemoteUserId != _remote) return;
        Log?.Invoke($"Epic P2P route: {connection.NetworkType} ({connection.ConnectionType}).");
        if (!_host && !IsConnected)
        {
            IsConnected = true;
            Connected?.Invoke();
        }
    }

    private void OnClosed(ref OnRemoteConnectionClosedInfo connection)
    {
        if (!_disposed && connection.RemoteUserId == _remote)
            _nativeClose ??= $"Epic P2P connection closed ({connection.Reason}).";
    }

    private void OnMember(ref LobbyMemberStatusReceivedCallbackInfo member)
    {
        if (_disposed || member.LobbyId != _lobbyId) return;
        if (member.CurrentStatus == LobbyMemberStatus.Closed)
            _nativeClose ??= "The host ended the session.";
        else if (member.TargetUserId == _remote && member.CurrentStatus is LobbyMemberStatus.Left or LobbyMemberStatus.Disconnected or LobbyMemberStatus.Kicked)
            _nativeClose ??= _host ? "The other player left the Epic lobby." : "The host left the Epic lobby.";
        else if (member.TargetUserId == _local && member.CurrentStatus == LobbyMemberStatus.Kicked)
            _nativeClose ??= "You were removed from the Epic lobby.";
    }

    public void Poll()
    {
        if (_disposed || !_started) return;
        CheckPendingPeer();
        if (_remote == null) return;
        for (var i = 0; i < 128 && !_disposed && _failure == null; i++)
        {
            ProductUserId peer = null!;
            var socket = default(SocketId);
            var result = _p2p.ReceivePacket(ref _receiveOptions, ref peer, ref socket, out _, _buffer, out var size);
            if (result == Result.NotFound) break;
            if (result != Result.Success) { _failure = $"Epic receive failed ({result})."; break; }
            if (peer == _remote && socket.SocketName == _socket.SocketName) Receive(_buffer.AsSpan(0, (int)size));
        }
        if (_disposed) return;
        _failure ??= _nativeClose;
        if (_failure == null && (!_host || IsConnected)) _stream.Pump(_sendReliable);
        if (!IsConnected && Environment.TickCount64 >= _helloDeadline)
            _failure ??= "Epic P2P connection timed out.";
        _stream.CheckTimeout();
        _failure ??= _stream.Failure;
        if (_failure != null) Drop(_failure);
    }

    private void Receive(ReadOnlySpan<byte> frame)
    {
        if (frame.IsEmpty) { _failure = "Received an empty Epic packet."; return; }
        if (frame[0] == CloseFrame)
        {
            _remoteClosed = true;
            _failure = frame.Length > 1 ? Encoding.UTF8.GetString(frame[1..]) : "The other player left.";
            return;
        }
        var data = _stream.Receive(frame, out var delivery);
        if (data == null) return;
        if (_host && !IsConnected)
        {
            if (delivery != SessionDelivery.ReliableOrdered) return;
            _failure = ValidateHello == null ? "The host is no longer accepting guests." : ValidateHello(data);
            if (_failure != null) return;
            IsConnected = true;
            Connected?.Invoke();
            return;
        }
        if (!IsConnected)
        {
            IsConnected = true;
            Connected?.Invoke();
        }
        Received?.Invoke(data, delivery);
    }

    public bool Send(byte[] payload, SessionDelivery delivery, bool bulk = false)
    {
        if (_disposed || _failure != null || !IsConnected) return false;
        return delivery == SessionDelivery.LatestState
            ? SendNative(_stream.Latest(payload), reliable: false) == FrameSendResult.Accepted
            : _stream.Enqueue(payload, bulk);
    }

    private FrameSendResult SendNative(byte[] frame, bool reliable)
    {
        var options = new SendPacketOptions
        {
            LocalUserId = _local,
            RemoteUserId = _remote!,
            SocketId = _socket,
            Channel = GameChannel,
            Data = frame,
            AllowDelayedDelivery = reliable,
            DisableAutoAcceptConnection = true,
            Reliability = reliable ? PacketReliability.ReliableOrdered : PacketReliability.UnreliableUnordered,
        };
        var result = _p2p.SendPacket(ref options);
        if (result == Result.Success) return FrameSendResult.Accepted;
        if (result is Result.LimitExceeded or Result.NoConnection) return FrameSendResult.Retry;
        _failure ??= $"Epic send failed ({result}).";
        return FrameSendResult.Failed;
    }

    public void Disconnect(string reason) => _failure ??= reason;

    private void Drop(string reason)
    {
        EndPeer(reason);
        _stream = NewStream();
        _failure = _nativeClose = null;
        _remoteClosed = false;
        Disconnected?.Invoke(reason);
    }

    private void EndPeer(string reason)
    {
        if (_remote is not { } peer) return;
        if (!_remoteClosed && _nativeClose == null)
        {
            var text = Encoding.UTF8.GetBytes(reason.Length <= 256 ? reason : reason[..256]);
            var frame = new byte[text.Length + 1];
            frame[0] = CloseFrame;
            text.CopyTo(frame, 1);
            SendNative(frame, reliable: true);
        }
        _remote = null;
        IsConnected = false;
        ClosePeer(peer);
    }

    private void ClosePeer(ProductUserId peer)
    {
        var close = new CloseConnectionOptions { LocalUserId = _local, RemoteUserId = peer, SocketId = _socket };
        _p2p.CloseConnection(ref close);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        if (_requestNotice != 0) _p2p.RemoveNotifyPeerConnectionRequest(_requestNotice);
        if (_establishedNotice != 0) _p2p.RemoveNotifyPeerConnectionEstablished(_establishedNotice);
        if (_closedNotice != 0) _p2p.RemoveNotifyPeerConnectionClosed(_closedNotice);
        if (_memberNotice != 0) _lobby.RemoveNotifyLobbyMemberStatusReceived(_memberNotice);
        if (_pendingPeer is { } peer) ClosePeer(peer);
        EndPeer(_failure ?? "The other player left.");
    }
}
