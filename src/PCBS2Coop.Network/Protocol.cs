using LiteNetLib.Utils;

namespace PCBS2Coop.Network;

public enum Role : byte { None = 0, Host = 1, Client = 2 }

/// <summary>First byte of every application message.</summary>
public enum MessageType : byte
{
    /// <summary>Position and facing of the sender's player, sent unreliably at a fixed rate (sequenced).</summary>
    PlayerState = 1,
    /// <summary>Host → guest after a compatible join: host identity, warnings and the current world position. Reliable ordered.</summary>
    Welcome = 2,
    /// <summary>Host → guest: a new world generation started. Reliable ordered.</summary>
    WorldReset = 3,
    /// <summary>Guest → host: a request for a world change. Reliable ordered.</summary>
    Command = 4,
    /// <summary>Host → guest: an accepted world change, in revision order. Reliable ordered.</summary>
    Mutation = 5,
    /// <summary>Host → guest: a refused command, or the original outcome of a duplicate. Reliable ordered.</summary>
    CommandResult = 6,
    /// <summary>
    /// Host → guest: a world snapshot starts here. For a load snapshot it carries the world position (generation,
    /// revision, change hash) and mod state at the moment the game save was taken; world changes after this message
    /// come after the snapshot. Reliable ordered.
    /// </summary>
    SnapshotMark = 7,
    /// <summary>Host → guest: the snapshot's file name, size and SHA-256. Chunks follow. Reliable ordered.</summary>
    SnapshotFile = 8,
    /// <summary>Host → guest: one piece of the snapshot file, in order. Reliable ordered.</summary>
    SnapshotChunk = 9,
    /// <summary>Host → guest: the snapshot can't be completed (for example the save failed). Reliable ordered.</summary>
    SnapshotAbort = 10,
    /// <summary>Guest → host: loading, in the world, back on the menu after a sync, or failed to load. Reliable ordered.</summary>
    GuestStatus = 11,
    /// <summary>Both directions: a chat line from a player, or a short system note (<see cref="ChatLine"/>). Reliable ordered.</summary>
    Chat = 12,
    /// <summary>Sync control (<see cref="SyncAction"/>): the guest asks, the host declines or starts one. Reliable ordered.</summary>
    Sync = 13,
    /// <summary>Host → guest after admission: where the guest stood when it last left this world (<see cref="PlayerState"/>
    /// layout without the workshop flag). Reliable ordered.</summary>
    Spawn = 14,
}

/// <summary>Who wrote a chat line.</summary>
public enum ChatKind : byte
{
    /// <summary>Typed by the other player.</summary>
    Player = 1,
    /// <summary>Written by the other player's mod (for example "Client is out of sync").</summary>
    System = 2,
}

/// <summary>A chat line. Text is one line of at most <see cref="MaxLength"/> characters, without control characters.</summary>
public readonly record struct ChatLine(ChatKind Kind, string Text)
{
    public const int MaxLength = 200;

    public void Write(NetDataWriter w)
    {
        w.Put((byte)MessageType.Chat);
        w.Put((byte)Kind);
        w.Put(Text ?? "", MaxLength + 1);
    }

    public static ChatLine Read(NetDataReader r) => new((ChatKind)r.GetByte(), r.GetString(MaxLength + 1));

    public bool IsValid => Kind is ChatKind.Player or ChatKind.System && !string.IsNullOrWhiteSpace(Text) &&
                           Text.Length <= MaxLength && Text.All(c => !char.IsControl(c));

    /// <summary>Trim, turn control characters into spaces and cut to the maximum length.</summary>
    public static string Clean(string? text)
    {
        var chars = (text ?? "").Select(c => char.IsControl(c) ? ' ' : c).ToArray();
        var s = new string(chars).Trim();
        return s.Length <= MaxLength ? s : s[..MaxLength].TrimEnd();
    }
}

/// <summary>Payload of <see cref="MessageType.Sync"/>.</summary>
public enum SyncAction : byte
{
    /// <summary>Guest → host: please sync both games (the host confirms).</summary>
    Request = 1,
    /// <summary>Host → guest: the host declined the request.</summary>
    Decline = 2,
    /// <summary>Host → guest: a sync starts. Leave the world, return to the menu and ask for the world again.</summary>
    Start = 3,
}

/// <summary>Why a snapshot is sent.</summary>
public enum SnapshotPurpose : byte
{
    /// <summary>The guest loads it and enters the world.</summary>
    Load = 1,
    /// <summary>The guest only stores it (its copy of the co-op world after a host save).</summary>
    Copy = 2,
}

public enum GuestState : byte
{
    /// <summary>Connected; no world loaded yet.</summary>
    Connected = 0,
    /// <summary>Received a snapshot and is loading it.</summary>
    Loading = 1,
    /// <summary>Loaded the host's world and applying its changes.</summary>
    InWorld = 2,
    /// <summary>Could not receive or load the world.</summary>
    Failed = 3,
    /// <summary>Left the world for a sync and is returning to the main menu. It asks for the world again from there
    /// (<see cref="CoopSession.ReadyForWorld"/>); until then the host sends no snapshot.</summary>
    Leaving = 4,
}

/// <summary>Command type numbers. 1–99 are reserved for the mod's own diagnostics/system commands.</summary>
public static class CommandTypes
{
    /// <summary>A harmless shared marker used by tests to exercise ordering and duplicate handling end to end.</summary>
    public const ushort DiagnosticMarker = 1;
    public const ushort ActorActivity = 2;
    /// <summary>Host-ordered PC creation/removal and the host's observed locations (<see cref="PcLifecycle"/>).</summary>
    public const ushort PcLifecycle = 3;
    /// <summary>Host-ordered atomic PC moves between benches, hands and the shared cupboard (<see cref="PcTransfers"/>).</summary>
    public const ushort PcTransfer = 4;
    /// <summary>Host-ordered peripheral replacement at a workstation (<see cref="WorkstationWorld"/>).</summary>
    public const ushort PeripheralSwap = 5;
    public const ushort AssemblyManifest = 6;
    /// <summary>Host-ordered latch toggles and the host's load settle of latches (<see cref="MechanismWorld"/>).</summary>
    public const ushort Mechanism = 7;
    /// <summary>Host-ordered removal and refitting of integral case panels (<see cref="CasePanelWorld"/>).</summary>
    public const ushort CasePanel = 8;
    /// <summary>Host-ordered component installs and removals with the game's own animations (<see cref="ComponentEditWorld"/>).</summary>
    public const ushort ComponentEdit = 9;
    /// <summary>Host-ordered BIOS apply and factory reset on a shared PC.</summary>
    public const ushort Bios = 10;
    /// <summary>Mirrored desktop, BIOS and boot-screen input of one actor on a shared PC (<see cref="DesktopInputWorld"/>).</summary>
    public const ushort DesktopInput = 11;
    /// <summary>Host-published BIOS/software records for a boot drive.</summary>
    public const ushort Software = 12;
    /// <summary>The host's record of one PC, sent to a guest that could not show a change on it (<see cref="PcRepairWorld"/>).</summary>
    public const ushort PcRepair = 13;
    /// <summary>Simulation outcomes: the host's PC failures and applied fan curves (<see cref="SimulationWorld"/>).</summary>
    public const ushort Simulation = 14;
    /// <summary>Tool tables (phases 9, 11): one player per delidding, water-cooling or case-modding table, its result, and switching a table (<see cref="ToolBenchWorld"/>).</summary>
    public const ushort ToolBench = 15;
    /// <summary>Phase 11: Lighting app settings, the host's lighting clock and bought custom cable sets (<see cref="CustomizationWorld"/>).</summary>
    public const ushort Customization = 16;
    /// <summary>Phase 12: decorating, the room lights, seasonal decorations, shared pictures (custom wallpapers) and the
    /// pictures a guest is missing (<see cref="WorkshopWorld"/>).</summary>
    public const ushort Workshop = 17;
    /// <summary>Phase 15c: the host's shared career numbers, owned items and ledger (<see cref="CareerWorld"/>).</summary>
    public const ushort Career = 18;
    /// <summary>Phase 16b: shared shop carts, job baskets, checkout placed by the host and part sales (<see cref="CommerceWorld"/>).</summary>
    public const ushort Commerce = 19;
    /// <summary>Phase 16c: packages and physical job notes on benches, note slots and in players' hands (<see cref="PackageWorld"/>).</summary>
    public const ushort Packages = 20;
    /// <summary>Phase 17b: the host's jobs and inbox, and either player's job actions (<see cref="JobWorld"/>).</summary>
    public const ushort Jobs = 21;
    /// <summary>Phase 17d: the guest's ready mark for ending the day (<see cref="DayWorld"/>).</summary>
    public const ushort Day = 22;
    /// <summary>Phase 17e: tutorial progress either player moves (<see cref="OnboardingWorld"/>).</summary>
    public const ushort Onboarding = 23;
    public const ushort FreebuildTool = 24;
}

/// <summary>One actor's pointer on a shared PC monitor. Coordinates are fractions of that PC's desktop
/// rectangle, independent of each player's screen resolution and monitor geometry.</summary>
public readonly record struct MonitorCursor(NetObjectId Pc, float X, float Y, bool Visible)
{
    public bool IsValid => Visible
        ? !Pc.IsNone && float.IsFinite(X) && float.IsFinite(Y) && X is >= 0 and <= 1 && Y is >= 0 and <= 1
        : Pc.IsNone && X == 0 && Y == 0;

    public void Write(NetDataWriter w) { Pc.Write(w); w.Put(X); w.Put(Y); w.Put(Visible); }
    public static MonitorCursor Read(NetDataReader r) => new(NetObjectId.Read(r), r.GetFloat(), r.GetFloat(), r.GetBool());
}

/// <summary>World-space snapshot of one player and their transient monitor pointer. Position is the feet
/// (bottom of the character controller).</summary>
public readonly record struct PlayerState(float X, float Y, float Z, float Yaw, bool InWorkshop)
{
    /// <summary>Positions outside this range are treated as corrupt. The workshop is tens of metres across.</summary>
    public const float MaxCoordinate = 10_000f;
    public MonitorCursor Cursor { get; init; }

    public void Write(NetDataWriter w)
    {
        w.Put((byte)MessageType.PlayerState);
        w.Put(X); w.Put(Y); w.Put(Z); w.Put(Yaw); w.Put(InWorkshop); Cursor.Write(w);
    }

    public static PlayerState Read(NetDataReader r) =>
        new(r.GetFloat(), r.GetFloat(), r.GetFloat(), r.GetFloat(), r.GetBool()) { Cursor = MonitorCursor.Read(r) };

    public bool IsValid =>
        Ok(X) && Ok(Y) && Ok(Z) && float.IsFinite(Yaw) && MathF.Abs(Yaw) <= 100_000f && Cursor.IsValid &&
        (!Cursor.Visible || InWorkshop);

    private static bool Ok(float v) => float.IsFinite(v) && MathF.Abs(v) <= MaxCoordinate;
}

/// <summary>Payload of <see cref="CommandTypes.DiagnosticMarker"/>.</summary>
public readonly record struct DiagnosticMarker(string Text)
{
    public const int MaxLength = 64;

    public byte[] ToBytes()
    {
        var w = new NetDataWriter();
        w.Put(Text ?? "", MaxLength + 1);
        return w.CopyData();
    }

    public static DiagnosticMarker Read(NetDataReader r) => new(r.GetString(MaxLength + 1));

    public bool IsValid => !string.IsNullOrEmpty(Text) && Text.Length <= MaxLength && Text.All(c => !char.IsControl(c));
}

public static class Protocol
{
    public const int DefaultPort = 7777;

    /// <summary>Largest command/mutation payload. Larger data goes through snapshots (chunked).</summary>
    public const int MaxPayloadBytes = 16 * 1024;
    /// <summary>Largest snapshot file. The game's Free Build saves are a few MB.</summary>
    public const int MaxSnapshotBytes = 64 * 1024 * 1024;
    /// <summary>Size of one snapshot chunk.</summary>
    public const int SnapshotChunkBytes = 32 * 1024;
    /// <summary>Largest mod-side world state carried with a load snapshot, once expanded. It is compressed on the
    /// wire and on disk (<see cref="PackState"/>); a fully built PC is about 29 KB expanded and 4 KB packed.</summary>
    public const int MaxModStateBytes = 16 * 1024 * 1024;
    /// <summary>Largest compressed world state (snapshot mark, <c>.coop</c> sidecar).</summary>
    public const int MaxPackedStateBytes = 1024 * 1024;
    public const int MaxShortString = 256;
    public const int MaxDlcEntries = 32;
    public const int MaxWarnings = 16;

    /// <summary>
    /// Connection key: the first string of a connect request. It carries the mod version, which is the only version
    /// (message layouts change only with it). Mismatched mod versions are refused with a readable reason.
    /// </summary>
    public static string ConnectionKey => KeyPrefix + ModVersion.Value;
    public const string KeyPrefix = "PCBS2Coop/";

    internal static string ReadString(NetDataReader r) => r.GetString(MaxShortString);

    /// <summary>
    /// Snapshot file names the guest accepts: the game's save file names, e.g. "coopworld.binary.zip". No paths.
    /// </summary>
    public static bool IsValidSnapshotName(string? name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        string stem;
        if (name.EndsWith(".binary.zip", StringComparison.Ordinal)) stem = name[..^".binary.zip".Length];
        else if (name.EndsWith(".binary", StringComparison.Ordinal)) stem = name[..^".binary".Length];
        else return false;
        return stem.Length is >= 1 and <= 48 && stem.All(c => c is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z') or (>= '0' and <= '9') or '_' or '-');
    }

    /// <summary>Writes an int length followed by the raw bytes.</summary>
    internal static void WriteBlob(NetDataWriter w, byte[] data)
    {
        w.Put(data.Length);
        w.Put(data, 0, data.Length);
    }

    /// <summary>
    /// Reads a blob written by <see cref="WriteBlob"/>. Returns null if the length is negative, larger than
    /// <paramref name="max"/>, or more than the message holds.
    /// </summary>
    internal static byte[]? ReadBlob(NetDataReader r, int max, out int declaredLength)
    {
        declaredLength = r.GetInt();
        if (declaredLength < 0 || declaredLength > max || declaredLength > r.AvailableBytes) return null;
        var data = new byte[declaredLength];
        r.GetBytes(data, declaredLength);
        return data;
    }

    /// <summary>Compress a world state for the wire or disk.</summary>
    public static byte[] PackState(byte[] state)
    {
        if (state.Length > MaxModStateBytes) throw new InvalidDataException($"Mod world state is {state.Length} bytes; the limit is {MaxModStateBytes}.");
        using var output = new MemoryStream();
        using (var z = new System.IO.Compression.DeflateStream(output, System.IO.Compression.CompressionLevel.Optimal, true)) z.Write(state, 0, state.Length);
        var packed = output.ToArray();
        if (packed.Length > MaxPackedStateBytes) throw new InvalidDataException($"Mod world state is {packed.Length} bytes compressed; the limit is {MaxPackedStateBytes}.");
        return packed;
    }

    /// <summary>Expand a state written by <see cref="PackState"/>, refusing more than <see cref="MaxModStateBytes"/>.</summary>
    public static byte[] UnpackState(byte[] packed)
    {
        if (packed.Length > MaxPackedStateBytes) throw new InvalidDataException("Compressed world state exceeds limits.");
        try
        {
            using var input = new MemoryStream(packed);
            using var z = new System.IO.Compression.DeflateStream(input, System.IO.Compression.CompressionMode.Decompress);
            using var output = new MemoryStream();
            var buffer = new byte[81920];
            int read;
            while ((read = z.Read(buffer, 0, buffer.Length)) > 0)
            {
                if (output.Length + read > MaxModStateBytes) throw new InvalidDataException("World state expansion exceeds limits.");
                output.Write(buffer, 0, read);
            }
            return output.ToArray();
        }
        catch (InvalidDataException) { throw; }
        catch (Exception e) when (e is IOException or NotSupportedException) { throw new InvalidDataException("Damaged compressed world state.", e); }
    }

    /// <summary>Exceptions LiteNetLib and our readers throw for short or corrupt messages.</summary>
    public static bool IsReadError(Exception e) =>
        e is IndexOutOfRangeException or ArgumentException or FormatException or InvalidOperationException or OverflowException;
}
