using System.Security.Cryptography;
using LiteNetLib.Utils;

namespace PCBS2Coop.Network;

/// <summary>Full native PC graph for a carrier that the native world's single carry field cannot represent.
/// Only the host constructs these bytes; commands from guests must never contain native serialized objects.</summary>
public sealed record CarrierPayload(NetObjectId Pc, byte[] NativePc);
/// <summary>A save pair's metadata. <see cref="Campaign"/> names the mode, run and scene.</summary>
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
    /// <summary>
    /// The co-op save format: the sidecar layout and every world state saved in it. It is separate from the mod
    /// version, which only decides who can join whom. Bump it (by one) whenever a build changes what a <c>.coop</c>
    /// sidecar holds, including any <see cref="IWorldState"/> layout. This build reads this format only; a sidecar of
    /// any other format is refused with a readable reason, never half-read.
    /// </summary>
    public const int SaveFormat = 2;
    /// <summary>"PC2COOPS": every sidecar since save formats began.</summary>
    private const ulong Magic = 0x53504F4F43324350;
    /// <summary>"PC2PAIR" plus a digit: sidecars from before save formats (mod 0.103 and earlier), followed by the writer's
    /// mod version. They are recognised only to name that version in the refusal.</summary>
    private const ulong OldMagicPrefix = 0x0052494150324350, OldMagicMask = 0x00FF_FFFF_FFFF_FFFFUL;
    private const ulong BundleMagic = 0x31454C444E423250;
    [Flags] private enum Flags : byte { None = 0, Rebind = 1 }
    private const int MaxMetadataBytes = Protocol.MaxPackedStateBytes + 2 * MaxCarrierBytes + 4096;

    /// <summary>Why a sidecar of save format <paramref name="format"/>, written by mod version <paramref name="writer"/>,
    /// can't be loaded, or null if it can.</summary>
    public static string? FormatProblem(int format, string writer)
    {
        if (format == SaveFormat) return null;
        return format > SaveFormat
            ? $"This co-op world was saved by a newer version of the mod ({Shown(writer)}). Update the mod to load it."
            : $"This co-op world was saved by mod version {Shown(writer)} in an older co-op save format. This version ({ModVersion.Value}) can't load it; start a new co-op world.";
    }

    private static string Shown(string version) => version.Length is > 0 and <= 16 && version.All(c => char.IsDigit(c) || c == '.') ? version : "unknown";

    /// <param name="campaign">The world's mode, run and scene.</param>
    /// <param name="rebind">See <see cref="SaveMetadata.Rebind"/>.</param>
    public static SaveMetadata Create(byte[] native, SnapshotPosition position, IReadOnlyList<CarrierPayload> carriers, CoopCampaign campaign,
        bool rebind = false)
    {
        var metadata = new SaveMetadata(native.Length, SHA256.HashData(native), position, carriers, campaign) { Rebind = rebind };
        Validate(metadata); return metadata;
    }
    public static void Verify(byte[] native, SaveMetadata metadata)
    {
        Validate(metadata);
        if (native.Length != metadata.NativeLength || !SHA256.HashData(native).AsSpan().SequenceEqual(metadata.NativeHash))
            throw new InvalidDataException("The game save and co-op identity state do not match.");
    }
    /// <summary>Layout: magic, save format, writer's mod version, campaign, native length and SHA-256, world position,
    /// packed world state, carried PCs, flags.</summary>
    public static byte[] Encode(SaveMetadata metadata)
    {
        Validate(metadata);
        var w = new NetDataWriter(); w.Put(Magic); w.Put(SaveFormat); w.Put(ModVersion.Value);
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
            // Name the writer's version before anything else, so an old or newer save says why it can't load.
            if ((magic & OldMagicMask) == OldMagicPrefix) throw new InvalidDataException(FormatProblem(0, r.GetString(128)));
            if (magic != Magic) throw new InvalidDataException("This file isn't a co-op save.");
            var format = r.GetInt();
            var writer = r.GetString(128);
            if (FormatProblem(format, writer) is { } problem) throw new InvalidDataException(problem);
            var campaign = CoopCampaign.Read(r);
            var size = r.GetInt(); var hash = new byte[32]; r.GetBytes(hash, hash.Length);
            var generation = r.GetUInt(); var revision = r.GetULong(); var chain = r.GetULong();
            var stored = Protocol.ReadBlob(r, Protocol.MaxPackedStateBytes, out _) ?? throw new InvalidDataException("Invalid world state length.");
            var state = Protocol.UnpackState(stored);
            var n = r.GetInt();
            if (n is < 0 or > 2) throw new InvalidDataException("Invalid carrier count.");
            var carriers = new CarrierPayload[n];
            for (var i = 0; i < n; i++) carriers[i] = new(NetObjectId.Read(r),
                Protocol.ReadBlob(r, MaxCarrierBytes, out _) ?? throw new InvalidDataException("Invalid carried PC payload length."));
            var flags = (Flags)r.GetByte();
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
