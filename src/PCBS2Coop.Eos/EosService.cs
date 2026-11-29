using System.Runtime.InteropServices;
using Epic.OnlineServices;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.UI;
using PCBS2Coop.Network;
using Account = Epic.OnlineServices.Auth;

namespace PCBS2Coop.Eos;

public sealed class EosService : IEosService
{
    private const string Bucket = "pcbs2-coop";
    private sealed record Attempt(string? Code, Action<ISessionTransport?, string?> Complete, long Deadline);

    private readonly PlatformInterface _platform;
    private readonly LobbyInterface _lobby;
    private readonly ConnectInterface _connect;
    private readonly Account.AuthInterface? _auth;
    private readonly UIInterface? _ui;
    private readonly P2PInterface _p2p;
    private readonly Action<string> _log;
    private readonly bool _ownsInitialize;
    private readonly RelayControl _relayMode;
    private ProductUserId? _user;
    private EpicAccountId? _account;
    private ulong _authNotice, _inviteNotice, _joinNotice;
    private Action<string?>? _friendsRequest;
    private long _friendsDeadline;
    private Attempt? _attempt;
    private EosTransport? _transport;
    private string? _lobbyId;
    private bool _loginPending, _lobbyPending, _hosting, _ready, _disposed, _showingFriends;
    private long _idleTick;

    public bool Busy => _attempt != null;
    public string? JoinCode => _hosting && _ready ? _lobbyId : null;
    public event Action<string>? Failed;
    public event Action<string>? InviteAccepted;

    static EosService()
    {
        var assembly = typeof(EosService).Assembly;
        var dll = Path.Combine(Path.GetDirectoryName(assembly.Location)!, "EOSSDK-Win64-Shipping.dll");
        var library = new Lazy<IntPtr>(() => NativeLibrary.Load(dll));
        NativeLibrary.SetDllImportResolver(assembly, (name, _, _) =>
            name is "EOSSDK-Win64-Shipping" or "EOSSDK-Win64-Shipping.dll" ? library.Value : IntPtr.Zero);
    }

    public EosService(EosCredentials credentials, string cacheDirectory, bool forceRelay, Action<string> log)
    {
        _log = log;
        _relayMode = forceRelay ? RelayControl.ForceRelays : RelayControl.AllowRelays;
        Directory.CreateDirectory(cacheDirectory);
        var initialize = new InitializeOptions { ProductName = "WorkshopCoop", ProductVersion = ModVersion.Value };
        var result = PlatformInterface.Initialize(ref initialize);
        _ownsInitialize = result == Result.Success;
        if (!_ownsInitialize && result != Result.AlreadyConfigured)
            throw new InvalidOperationException($"EOS initialization failed ({result}).");
        try
        {
            var options = new Options
            {
                ProductId = credentials.ProductId,
                SandboxId = credentials.SandboxId,
                DeploymentId = credentials.DeploymentId,
                ClientCredentials = new ClientCredentials { ClientId = credentials.ClientId, ClientSecret = credentials.ClientSecret },
                CacheDirectory = cacheDirectory,
                Flags = credentials.EnableEpicFriends ? PlatformFlags.None : PlatformFlags.DisableOverlay,
                TickBudgetInMilliseconds = 2,
                TaskNetworkTimeoutSeconds = 20,
            };
            _platform = PlatformInterface.Create(ref options) ?? throw new InvalidOperationException("Could not create the EOS platform.");
            _lobby = _platform.GetLobbyInterface();
            _connect = _platform.GetConnectInterface();
            _p2p = _platform.GetP2PInterface();
            if (credentials.EnableEpicFriends)
            {
                _auth = _platform.GetAuthInterface();
                _ui = _platform.GetUIInterface();
            }
        }
        catch
        {
            _platform?.Release();
            if (_ownsInitialize) PlatformInterface.Shutdown();
            throw;
        }
    }

    public void BeginHost(Action<ISessionTransport?, string?> completed) => Begin(null, completed);

    public void BeginJoin(string code, Action<ISessionTransport?, string?> completed)
    {
        code = code.Trim();
        if (!Guid.TryParseExact(code, "N", out var id))
        { completed(null, "Paste the full Epic join code from the host."); return; }
        Begin(id.ToString("N"), completed);
    }

    private void Begin(string? code, Action<ISessionTransport?, string?> completed)
    {
        if (_attempt != null || _lobbyId != null || _lobbyPending)
        { completed(null, "Epic is still finishing the previous lobby. Try again in a moment."); return; }
        if (_disposed) { completed(null, "Epic online play is unavailable."); return; }
        _attempt = new Attempt(code, completed, Environment.TickCount64 + (_auth != null ? 120_000 : 45_000));
        EnsureLogin();
    }

    private void EnsureLogin()
    {
        if (_loginPending) return;
        if (_user != null)
        {
            OpenLobby();
            OpenFriends();
            return;
        }
        _loginPending = true;
        if (_auth != null) { LoginToEpic(Account.LoginCredentialType.PersistentAuth); return; }
        var options = new CreateDeviceIdOptions { DeviceModel = "Windows PC" };
        _connect.CreateDeviceId(ref options, null, (ref CreateDeviceIdCallbackInfo reply) =>
        {
            if (reply.ResultCode is Result.Success or Result.DuplicateNotAllowed) Login();
            else LoginFailed("create a device ID", reply.ResultCode);
        });
    }

    private void LoginToEpic(Account.LoginCredentialType type)
    {
        var options = new Account.LoginOptions
        {
            Credentials = new Account.Credentials { Type = type },
            ScopeFlags = Account.AuthScopeFlags.BasicProfile | Account.AuthScopeFlags.FriendsList | Account.AuthScopeFlags.Presence,
        };
        _auth!.Login(ref options, null, (ref Account.LoginCallbackInfo reply) =>
        {
            if (reply.ResultCode == Result.Success)
            {
                _account = reply.LocalUserId;
                Login();
            }
            else if (type == Account.LoginCredentialType.PersistentAuth && (_attempt != null || _friendsRequest != null))
                LoginToEpic(Account.LoginCredentialType.AccountPortal);
            else LoginFailed("sign in to your Epic account", reply.ResultCode);
        });
    }

    private void Login()
    {
        var credentials = new Credentials { Type = ExternalCredentialType.DeviceidAccessToken };
        if (_auth != null)
        {
            var copy = new Account.CopyIdTokenOptions { AccountId = _account };
            var result = _auth.CopyIdToken(ref copy, out var token);
            if (result != Result.Success || token == null)
            { LoginFailed("get the Epic account token", result); return; }
            credentials = new Credentials { Type = ExternalCredentialType.EpicIdToken, Token = token.Value.JsonWebToken };
        }
        var options = new LoginOptions
        {
            Credentials = credentials,
            UserLoginInfo = _auth == null ? new UserLoginInfo { DisplayName = "Workshop Coop" } : null,
        };
        _connect.Login(ref options, null, (ref LoginCallbackInfo reply) =>
        {
            if (reply.ResultCode == Result.Success) { LoggedIn(reply.LocalUserId); return; }
            if (reply.ResultCode != Result.InvalidUser || reply.ContinuanceToken == null)
            { LoginFailed("sign in with a device ID", reply.ResultCode); return; }
            var create = new CreateUserOptions { ContinuanceToken = reply.ContinuanceToken };
            _connect.CreateUser(ref create, null, (ref CreateUserCallbackInfo user) =>
            {
                if (user.ResultCode == Result.Success) LoggedIn(user.LocalUserId);
                else LoginFailed("create a co-op player", user.ResultCode);
            });
        });
    }

    private void LoggedIn(ProductUserId user)
    {
        _loginPending = false;
        if (_user != null && _user != user && _lobbyId != null)
        { Failed?.Invoke("Epic changed the signed-in player. Rejoin the co-op session."); return; }
        _user = user;
        if (_authNotice == 0)
        {
            var expiration = new AddNotifyAuthExpirationOptions();
            _authNotice = _connect.AddNotifyAuthExpiration(ref expiration, null, (ref AuthExpirationCallbackInfo reply) =>
            {
                if (_loginPending || reply.LocalUserId != _user) return;
                _loginPending = true;
                Login();
            });
            var relay = new SetRelayControlOptions { RelayControl = _relayMode };
            var result = _p2p.SetRelayControl(ref relay);
            if (result != Result.Success)
            {
                LoginFailed("configure P2P relay", result);
                return;
            }
        }
        if (_auth != null && _inviteNotice == 0)
        {
            var invite = new AddNotifyLobbyInviteAcceptedOptions();
            _inviteNotice = _lobby.AddNotifyLobbyInviteAccepted(ref invite, null, (ref LobbyInviteAcceptedCallbackInfo reply) =>
            {
                if (reply.LocalUserId == _user) AcceptInvite(reply.LobbyId);
            });
            var join = new AddNotifyJoinLobbyAcceptedOptions();
            _joinNotice = _lobby.AddNotifyJoinLobbyAccepted(ref join, null, OnJoinAccepted);
        }
        _log("EOS Connect signed in.");
        OpenLobby();
        OpenFriends();
    }

    private void LoginFailed(string action, Result result)
    {
        _loginPending = false;
        var error = $"Epic could not {action} ({result}).";
        if (_attempt != null) Finish(null, error);
        else if (_lobbyId != null) Failed?.Invoke(error);
        FinishFriends(error);
        if (_authNotice != 0) _connect.RemoveNotifyAuthExpiration(_authNotice);
        _authNotice = 0;
        _user = null;
        _log(error);
    }

    private void OpenLobby()
    {
        if (_attempt is not { } attempt || _lobbyPending) return;
        var user = _user!;
        _lobbyPending = true;
        if (attempt.Code == null)
        {
            var create = new CreateLobbyOptions
            {
                LobbyId = Guid.NewGuid().ToString("N"),
                LocalUserId = user,
                MaxLobbyMembers = 2,
                BucketId = Bucket,
                PermissionLevel = LobbyPermissionLevel.Joinviapresence,
                PresenceEnabled = _auth != null,
                AllowInvites = _auth != null,
                EnableJoinById = true,
                DisableHostMigration = true,
            };
            _lobby.CreateLobby(ref create, null, (ref CreateLobbyCallbackInfo reply) =>
                Opened(attempt, user, reply.ResultCode, reply.LobbyId, host: true));
        }
        else
        {
            var join = new JoinLobbyByIdOptions { LocalUserId = user, LobbyId = attempt.Code, PresenceEnabled = _auth != null };
            _lobby.JoinLobbyById(ref join, null, (ref JoinLobbyByIdCallbackInfo reply) =>
                Opened(attempt, user, reply.ResultCode, reply.LobbyId, host: false));
        }
    }

    private void Opened(Attempt attempt, ProductUserId local, Result result, string? id, bool host)
    {
        _lobbyPending = false;
        if (result != Result.Success || string.IsNullOrEmpty(id))
        {
            if (_attempt == attempt) Finish(null, $"Epic could not {(host ? "create" : "join")} the lobby ({result}).");
            return;
        }
        if (_attempt != attempt) { CloseLobby(id, local, host); return; }
        _lobbyId = id;
        _hosting = host;
        ProductUserId? owner = null;
        if (!host)
        {
            var copy = new CopyLobbyDetailsHandleOptions { LobbyId = id, LocalUserId = local };
            if (_lobby.CopyLobbyDetailsHandle(ref copy, out var details) == Result.Success)
            {
                try
                {
                    var info = new LobbyDetailsCopyInfoOptions();
                    if (details.CopyInfo(ref info, out var lobbyInfo) == Result.Success && lobbyInfo is { } room &&
                        room.BucketId == Bucket)
                        owner = room.LobbyOwnerUserId;
                }
                finally { details.Release(); }
            }
            if (owner?.IsValid() != true || owner == local)
            {
                Finish(null, "Could not find the Epic lobby's host. Check the code or ask for a new one.");
                Cancel();
                return;
            }
        }
        _transport = new EosTransport(_p2p, _lobby, local, owner, id, host, () => _ready);
        _log(host ? "Epic co-op lobby created." : "Joined the Epic co-op lobby.");
        Finish(_transport, null);
    }

    private void Finish(ISessionTransport? transport, string? error)
    {
        var attempt = _attempt;
        _attempt = null;
        attempt?.Complete(transport, error);
    }

    public void Poll()
    {
        if (_disposed) return;
        var now = Environment.TickCount64;
        if (_attempt != null || _lobbyId != null || _lobbyPending || _loginPending || now >= _idleTick)
        {
            _platform.Tick();
            _idleTick = now + 100;
        }
        if (_attempt is { } attempt && now >= attempt.Deadline)
            Finish(null, "Epic login or lobby setup timed out.");
        if (_friendsRequest != null && now >= _friendsDeadline)
            FinishFriends("Epic friends timed out. Try again.");
    }

    public void SetHostReady(bool ready) => _ready = ready;

    public void ShowFriends(Action<string?> completed)
    {
        if (_ui == null) { completed("Epic friends are disabled. Join with an invite code."); return; }
        if (_friendsRequest != null) { completed("Epic friends are already opening."); return; }
        _friendsRequest = completed;
        _friendsDeadline = Environment.TickCount64 + 120_000;
        EnsureLogin();
    }

    private void OpenFriends()
    {
        if (_friendsRequest is not { } request || _ui == null || _showingFriends) return;
        _showingFriends = true;
        var options = new ShowFriendsOptions { LocalUserId = _account };
        _ui.ShowFriends(ref options, null, (ref ShowFriendsCallbackInfo reply) =>
        {
            if (_friendsRequest == request)
                FinishFriends(reply.ResultCode == Result.Success ? null : $"Could not open Epic friends ({reply.ResultCode}).");
        });
    }

    private void FinishFriends(string? reason)
    {
        var complete = _friendsRequest;
        _friendsRequest = null;
        _showingFriends = false;
        complete?.Invoke(reason);
    }

    private void OnJoinAccepted(ref JoinLobbyAcceptedCallbackInfo reply)
    {
        if (reply.LocalUserId != _user) return;
        var copy = new CopyLobbyDetailsHandleByUiEventIdOptions { UiEventId = reply.UiEventId };
        var result = _lobby.CopyLobbyDetailsHandleByUiEventId(ref copy, out var details);
        string? lobby = null;
        if (result == Result.Success)
        {
            try
            {
                var info = new LobbyDetailsCopyInfoOptions();
                result = details.CopyInfo(ref info, out var value);
                if (result == Result.Success && value is { } room && room.BucketId == Bucket) lobby = room.LobbyId;
            }
            finally { details.Release(); }
        }
        var acknowledgement = new AcknowledgeEventIdOptions { UiEventId = reply.UiEventId, Result = result };
        _ui!.AcknowledgeEventId(ref acknowledgement);
        AcceptInvite(lobby);
    }

    private void AcceptInvite(string? lobby)
    {
        if (lobby != null && Guid.TryParseExact(lobby, "N", out _)) InviteAccepted?.Invoke(lobby);
    }

    public void Cancel()
    {
        _attempt = null;
        _friendsRequest = null;
        _showingFriends = false;
        _transport?.Dispose();
        _transport = null;
        if (_lobbyId != null && _user != null) CloseLobby(_lobbyId, _user, _hosting);
        _lobbyId = null;
        _hosting = _ready = false;
    }

    private void CloseLobby(string id, ProductUserId local, bool host)
    {
        _lobbyPending = true;
        if (host)
        {
            var options = new DestroyLobbyOptions { LobbyId = id, LocalUserId = local };
            _lobby.DestroyLobby(ref options, null, (ref DestroyLobbyCallbackInfo reply) =>
                LobbyClosed(reply.ResultCode));
        }
        else
        {
            var options = new LeaveLobbyOptions { LobbyId = id, LocalUserId = local };
            _lobby.LeaveLobby(ref options, null, (ref LeaveLobbyCallbackInfo reply) =>
                LobbyClosed(reply.ResultCode));
        }
    }

    private void LobbyClosed(Result result)
    {
        _lobbyPending = false;
        if (result != Result.Success && result != Result.NotFound) _log($"Epic lobby cleanup returned {result}.");
    }

    public void Dispose()
    {
        if (_disposed) return;
        Cancel();
        _disposed = true;
        if (_authNotice != 0) _connect.RemoveNotifyAuthExpiration(_authNotice);
        if (_inviteNotice != 0) _lobby.RemoveNotifyLobbyInviteAccepted(_inviteNotice);
        if (_joinNotice != 0) _lobby.RemoveNotifyJoinLobbyAccepted(_joinNotice);
        _platform.Tick();
        _platform.Release();
        if (_ownsInitialize) PlatformInterface.Shutdown();
    }
}
