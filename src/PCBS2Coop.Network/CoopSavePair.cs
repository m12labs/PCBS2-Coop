using System.Security.Cryptography;
using LiteNetLib.Utils;

namespace PCBS2Coop.Network;

/// <summary>Full native PC graph for a carrier that the native world's single carry field cannot represent.
/// Only the host constructs these bytes; commands from guests must never contain native serialized objects.</summary>
public sealed record CarrierPayload(NetObjectId Pc, byte[] NativePc);
/// <summary>A save pair's metadata. <see cref="Campaign"/> names the mode, run and scene (0.58); older pairs read as
/// <see cref="CoopCampaign.Legacy"/>.</summary>
public sealed record SaveMetadata(int NativeLength, byte[] NativeHash, SnapshotPosition Position, IReadOnlyList<CarrierPayload> Carriers,
    CoopCampaign Campaign)
{
    /// <summary>The save's shared IDs belong to another workshop layout (the shop renovation's save, phase 18a): a host
    /// load binds them afresh from the game, as the renovation's own reload does, instead of restoring them.</summary>
    public bool Rebind { get; init; }
}

/// <summary>A native save and its exact mod state. Disk uses a SHA-256-bound sidecar; transfer bundles both.
/// A crash between the game's save and sidecar publication leaves a detectable mismatch, never silently minted IDs.</summary>
public static class CoopSavePair
{
    public const string Extension = ".coop";
    public const int MaxCarrierBytes = 4 * 1024 * 1024;
    /// <summary>Up to 0.20: the world state is stored as written.</summary>
    private const ulong Magic = 0x3152494150324350; // PC2PAIR1
    /// <summary>0.21–0.57: the world state is compressed (<see cref="Protocol.PackState"/>).</summary>
    private const ulong PackedMagic = 0x3252494150324350; // PC2PAIR2
    /// <summary>From 0.58: <see cref="PackedMagic"/>'s layout with the world's <see cref="CoopCampaign"/> after the version.</summary>
    private const ulong CampaignMagic = 0x3352494150324350; // PC2PAIR3
    private const ulong BundleMagic = 0x31454C444E423250;
    [Flags] private enum Flags : byte { None = 0, Rebind = 1 }
    private const int MaxMetadataBytes = Protocol.MaxPackedStateBytes + 2 * MaxCarrierBytes + 4096;
    /// <summary>Earlier versions whose co-op saves this build reads: 0.18's BIOS changes live in the native PC record,
    /// and 0.19's software transfer state is optional. 0.17 changed edit progress and host save timing only; 0.20 added
    /// simulation messages (nothing saved). 0.21 compresses the state (both layouts are read); 0.22 adds tool-table and
    /// thermal paste messages (nothing saved); 0.23 adds case-modding, lighting and purchase messages (nothing new saved). 0.24
    /// adds the optional workshop state (lights, seasonal decoration, shared pictures): older saves load without it.
    /// 0.25 fixes admission snapshot timing, 0.26 shares the walking power shortcut, 0.27 fixes cold co-op boot and
    /// 0.28 restores the Windows wallpaper preview when its registry path is stale, 0.29 waits for local cable replays,
    /// 0.30 resolves external cable endpoints and discards unaccepted pipe routes, 0.31 keeps active orientation edits alive,
    /// 0.32 reports recovery after an interrupted native write, 0.33 lets sync recover failed assembly rebinds,
    /// 0.34 corrects the work-mode player pose and guards connected panel removal, 0.35 keeps refits cable-free,
    /// 0.36 resolves the case prefab behind a catalog color variant, 0.37 matches its remote carrier defaults,
    /// 0.38 keeps local cupboard files separate until pickup is accepted, and 0.39 closes a refused Decorator after its window opens.
    /// 0.40 refreshes workshop decorations and replays desktop icon clicks during work mode. 0.41 keeps Lighting's HUD local.
    /// 0.42 restores peripheral lighting from the native save once the peripheral has loaded.
    /// 0.43 sends the first effect clock after the guest enters the world.
    /// 0.44 shares the walking power shortcut when aiming at the monitor.
    /// 0.45 shares the native startup heat failure.
    /// 0.46 shares a matching startup and simulation failure once per boot.
    /// 0.47 removes a piped cooler as a whole when the editor selects its proxy.
    /// 0.48 normalizes generated motherboard standoff bindings on load.
    /// 0.49 loads nested part prefabs for edit replay and 0.50 unwinds refused tool states.
    /// 0.51 keeps existing reservoir clone bindings when reading older saves.
    /// 0.52 shares the workshop's native wall colour picker through the decorating command.
    /// 0.53 lets manual screws and standoffs wait for the editor's input.
    /// 0.54 and 0.55 give the desktop's program manager its own workstation during startup.
    /// 0.56 waits for the native automatic splitter install before settling.
    /// 0.57 drives the remote avatar's poses. 0.58 writes the campaign layout (PC2PAIR3); earlier pairs read as Free Build.
    /// 0.59 adds the optional career state (Free Build and 0.58 Career pairs load without it).
    /// 0.60 adds the optional shop state (carts and job baskets; older pairs load without it).
    /// 0.61 adds the optional package state and the delivery box as an owned-item list (older pairs load without them).
    /// 0.62 adds PCs adopted from the host's own game (an origin the object state already had).
    /// 0.67 adds an optional flag byte at the end (the renovation's save binds afresh); older pairs read without it.
    /// 0.68 names power adapters by their order among filled adapter slots; a 0.67 pair with an empty slot before an adapter no longer matches (unreleased).
    /// 0.69 saves a PC's power adapters after refreshing the case's adapter slots (the save format is unchanged).
    /// 0.72 leaves bracket screws and a fitted PCI lock's screws out of manifest checks; older manifests that list them still load.
    /// 0.73 holds a tutorial step until the other player's part change is shown (the save format is unchanged).
    /// 0.74 adds opt-in Career test launch and observation (the save format is unchanged).
    /// 0.75 uses a bundled plain player material and adds isolated held-action test input (the save format is unchanged).
    /// 0.76 corrects isolated Career probe resume paths and closes a failed test setup (the save format is unchanged).
    /// 0.77 adds an optional day-state ready-presence flag so Career day zero can be ready (older states still read).
    /// 0.78 matches native case panels to the saved world before initial identity validation (the save format is unchanged).
    /// 0.79 waits for a slow panel edit before following its tutorial step (the save format is unchanged).
    /// 0.80 reports native install-camera screw positions and adds an opt-in test camera view (format unchanged).
    /// 0.81 uses the game's compiled shader with the avatar's plain material defaults (format unchanged).
    /// 0.82 adds bounded test input and native Career evidence for cursor-locked testing (format unchanged).
    /// 0.83 includes walking's ConsumeDown seam in bounded test input (format unchanged).
    /// 0.84 exposes native inbox fingerprint details to the isolated Career probe (format unchanged).
    /// 0.85 orders native pickup USB removal in transfer confirmations (paired state layout unchanged).
    /// 0.86 refreshes physical assembly bindings after a bench pickup (format unchanged).
    /// 0.87 prefers the live carried record over a cleared bench cache during pickup rebind (format unchanged).
    /// 0.88 replays the owned reusable USB tool and clears previews before reload (format unchanged).
    /// 0.89 exposes native workstation cable choices to the isolated probe (format unchanged).
    /// 0.90 includes case USB ports in pickup and preserves host job display caches; inbox graph layout 1 still reads.
    /// 0.91 restores agreed power through later tutorial input gates (format unchanged).
    /// 0.92 checks job PC removal after native destruction and records ledger evidence (format unchanged).
    /// 0.93 blocks mirrored job/mail mutations before projection guards (format unchanged).
    /// 0.94 exposes native door/day-screen acceptance controls in the isolated probe (format unchanged).
    /// The world state is the same across those builds.</summary>
    private static readonly string[] SameFormat = { "0.102", "0.101", "0.100", "0.99", "0.97", "0.96", "0.95", "0.94", "0.93", "0.92", "0.91", "0.90", "0.89", "0.88", "0.87", "0.86", "0.85", "0.84", "0.83", "0.82", "0.81", "0.80", "0.79", "0.78", "0.77", "0.76", "0.75", "0.74", "0.73", "0.72", "0.71", "0.70", "0.69", "0.68", "0.67", "0.66", "0.65", "0.64", "0.63", "0.62", "0.61", "0.60", "0.59", "0.58", "0.57", "0.56", "0.55", "0.54", "0.53", "0.52", "0.51", "0.50", "0.49", "0.48", "0.47", "0.46", "0.45", "0.44", "0.43", "0.42", "0.41", "0.40", "0.39", "0.38", "0.37", "0.36", "0.35", "0.34", "0.33", "0.32", "0.31", "0.30", "0.29", "0.28", "0.27", "0.26", "0.25", "0.24", "0.23", "0.22", "0.21", "0.20", "0.19", "0.18", "0.17", "0.16" };

    /// <summary>Whether this build loads a co-op save written by mod version <paramref name="version"/>.</summary>
    public static bool Readable(string version) => version == ModVersion.Value || SameFormat.Contains(version);

    /// <summary>Why a save from mod version <paramref name="version"/> can't be loaded, or null if it can.</summary>
    public static string? VersionProblem(string version)
    {
        if (Readable(version)) return null;
        var oldest = SameFormat.Length > 0 ? SameFormat[^1] : ModVersion.Value;
        return Compare(version, ModVersion.Value) > 0
            ? $"This co-op world was saved by a newer version of the mod ({Shown(version)}). Update the mod to {Shown(version)} or later to load it."
            : $"This co-op world was saved by mod version {Shown(version)}. This version ({ModVersion.Value}) loads co-op worlds from {oldest} onwards only.";
    }

    private static string Shown(string version) => version.Length is > 0 and <= 16 && version.All(c => char.IsDigit(c) || c == '.') ? version : "unknown";

    /// <summary>Orders "major.minor" versions; anything unreadable counts as older.</summary>
    private static int Compare(string a, string b)
    {
        static (int, int) Parse(string v)
        {
            var parts = v.Split('.');
            return parts.Length == 2 && int.TryParse(parts[0], out var major) && int.TryParse(parts[1], out var minor) ? (major, minor) : (-1, -1);
        }
        return Parse(a).CompareTo(Parse(b));
    }

    /// <param name="campaign">The world's mode, run and scene. Plugin callers always pass it; tests may leave it out
    /// for a legacy Free Build pair.</param>
    /// <param name="rebind">See <see cref="SaveMetadata.Rebind"/>.</param>
    public static SaveMetadata Create(byte[] native, SnapshotPosition position, IReadOnlyList<CarrierPayload> carriers, CoopCampaign? campaign = null,
        bool rebind = false)
    {
        var metadata = new SaveMetadata(native.Length, SHA256.HashData(native), position, carriers, campaign ?? CoopCampaign.Legacy) { Rebind = rebind };
        Validate(metadata); return metadata;
    }
    public static void Verify(byte[] native, SaveMetadata metadata)
    {
        Validate(metadata);
        if (native.Length != metadata.NativeLength || !SHA256.HashData(native).AsSpan().SequenceEqual(metadata.NativeHash))
            throw new InvalidDataException("The game save and co-op identity state do not match.");
    }
    public static byte[] Encode(SaveMetadata metadata)
    {
        Validate(metadata);
        var w = new NetDataWriter(); w.Put(CampaignMagic); w.Put(ModVersion.Value);
        metadata.Campaign.Write(w);
        w.Put(metadata.NativeLength); w.Put(metadata.NativeHash);
        w.Put(metadata.Position.Generation); w.Put(metadata.Position.Revision); w.Put(metadata.Position.ChainHash);
        Protocol.WriteBlob(w, Protocol.PackState(metadata.Position.State));
        w.Put(metadata.Carriers.Count);
        foreach (var carrier in metadata.Carriers.OrderBy(x => x.Pc.Value)) { carrier.Pc.Write(w); Protocol.WriteBlob(w, carrier.NativePc); }
        w.Put((byte)(metadata.Rebind ? Flags.Rebind : Flags.None));
        return w.CopyData();
    }
    public static SaveMetadata Decode(byte[] data)
    {
        if (data.Length > MaxMetadataBytes) throw new InvalidDataException("Co-op identity state exceeds limits.");
        try
        {
            var r = new NetDataReader(data);
            var magic = r.GetULong();
            // Every layout starts "PC2PAIR" + a digit, then the writer's version: name the version before the layout.
            if ((magic & 0x00FF_FFFF_FFFF_FFFFUL) != (Magic & 0x00FF_FFFF_FFFF_FFFFUL)) throw new InvalidDataException("This file isn't a co-op save.");
            var version = r.GetString(128);
            // Older object/activity codecs are incompatible and are refused (owner decision, phase 8): never implicit
            // ID minting.
            if (VersionProblem(version) is { } problem) throw new InvalidDataException(problem);
            if (magic != Magic && magic != PackedMagic && magic != CampaignMagic) throw new InvalidDataException("Unsupported co-op save layout.");
            var campaign = magic == CampaignMagic ? CoopCampaign.Read(r) : CoopCampaign.Legacy;
            var size = r.GetInt(); var hash = new byte[32]; r.GetBytes(hash, hash.Length);
            var generation = r.GetUInt(); var revision = r.GetULong(); var chain = r.GetULong();
            var stored = Protocol.ReadBlob(r, Protocol.MaxPackedStateBytes, out _) ?? throw new InvalidDataException("Invalid world state length.");
            var state = magic == Magic ? stored : Protocol.UnpackState(stored);
            var n = r.GetInt();
            if (n is < 0 or > 2) throw new InvalidDataException("Invalid carrier count.");
            var carriers = new CarrierPayload[n];
            for (var i = 0; i < n; i++) carriers[i] = new(NetObjectId.Read(r),
                Protocol.ReadBlob(r, MaxCarrierBytes, out _) ?? throw new InvalidDataException("Invalid carried PC payload length."));
            // From 0.67 the campaign layout ends with a flag byte.
            var flags = magic == CampaignMagic && r.AvailableBytes == 1 ? (Flags)r.GetByte() : Flags.None;
            if ((flags & ~Flags.Rebind) != 0) throw new InvalidDataException("Unknown co-op save flags.");
            if (r.AvailableBytes != 0) throw new InvalidDataException("Trailing co-op save bytes.");
            var metadata = new SaveMetadata(size, hash, new(generation, revision, chain, state), Array.AsReadOnly(carriers), campaign)
                { Rebind = (flags & Flags.Rebind) != 0 };
            Validate(metadata); return metadata;
        }
        catch (Exception e) when (Protocol.IsReadError(e)) { throw new InvalidDataException("Malformed co-op save state.", e); }
    }
    public static void WriteSidecar(string nativePath, byte[] native, SaveMetadata metadata)
    {
        Verify(native, metadata);
        var path = nativePath + Extension;
        var temp = path + ".tmp-" + Guid.NewGuid().ToString("N");
        try
        {
            using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            { var bytes = Encode(metadata); stream.Write(bytes); stream.Flush(true); }
            File.Move(temp, path, true);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
    public static SaveMetadata ReadSidecar(string nativePath)
    {
        var path = nativePath + Extension;
        if (!File.Exists(path)) throw new InvalidDataException("The co-op save is missing its identity state (.coop). Start a new world or restore its matching pair.");
        if (new FileInfo(path).Length > MaxMetadataBytes) throw new InvalidDataException("Co-op state file exceeds limits.");
        var metadata = Decode(File.ReadAllBytes(path));
        if (new FileInfo(nativePath).Length > Protocol.MaxSnapshotBytes) throw new InvalidDataException("Game save exceeds limits.");
        Verify(File.ReadAllBytes(nativePath), metadata); return metadata;
    }
    public static byte[] Pack(byte[] native, SaveMetadata metadata)
    {
        Verify(native, metadata);
        var state = Encode(metadata);
        if ((long)native.Length + state.Length + 16 > Protocol.MaxSnapshotBytes) throw new InvalidDataException("Paired save exceeds the snapshot limit.");
        var w = new NetDataWriter(); w.Put(BundleMagic); Protocol.WriteBlob(w, native); Protocol.WriteBlob(w, state); return w.CopyData();
    }
    public static (byte[] Native, SaveMetadata Metadata) Unpack(byte[] bundle)
    {
        try
        {
            if (bundle.Length > Protocol.MaxSnapshotBytes) throw new InvalidDataException("Paired save exceeds limits.");
            var r = new NetDataReader(bundle);
            if (r.GetULong() != BundleMagic) throw new InvalidDataException("Snapshot is missing its paired co-op state.");
            var native = Protocol.ReadBlob(r, Protocol.MaxSnapshotBytes, out _) ?? throw new InvalidDataException("Invalid game save size.");
            var metadata = Decode(Protocol.ReadBlob(r, MaxMetadataBytes, out _) ?? throw new InvalidDataException("Invalid co-op state size."));
            if (r.AvailableBytes != 0) throw new InvalidDataException("Trailing paired save bytes.");
            Verify(native, metadata); return (native, metadata);
        }
        catch (Exception e) when (Protocol.IsReadError(e)) { throw new InvalidDataException("Malformed paired snapshot.", e); }
    }
    private static void Validate(SaveMetadata m)
    {
        if (m.NativeLength is < 1 or > Protocol.MaxSnapshotBytes || m.NativeHash.Length != 32 || m.Position.Generation == 0 ||
            m.Position.State.Length is < 1 or > Protocol.MaxModStateBytes || m.Carriers.Count > 2 || m.Campaign == null ||
            m.Campaign.Problem(m.Campaign.Mode) != null)
            throw new InvalidDataException("Invalid paired save metadata.");
        var ids = new HashSet<NetObjectId>();
        foreach (var c in m.Carriers)
            if (c.Pc.IsNone || !ids.Add(c.Pc) || c.NativePc.Length is < 1 or > MaxCarrierBytes)
                throw new InvalidDataException("Invalid/duplicate carried PC payload.");
    }
}
