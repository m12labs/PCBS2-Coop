using LiteNetLib.Utils;

namespace PCBS2Coop.Network;

/// <summary>Shared Free Build tool switches. The native inventory carries their accepted values in saves and snapshots.</summary>
public sealed class FreebuildToolWorld : ICommandHandler
{
    private readonly Func<ActorSlot, string, string?> _check;
    private readonly Action<string, bool> _apply;

    public FreebuildToolWorld(Func<ActorSlot, string, string?> check, Action<string, bool> apply)
    { _check = check; _apply = apply; }

    public string Name => "freebuild-tool";

    public static byte[] Set(string tool, bool active)
    {
        var w = new NetDataWriter(); w.Put(tool); w.Put(active); return w.CopyData();
    }

    public CommandVerdict Validate(in CommandContext ctx, NetDataReader payload)
    {
        var (tool, _) = Read(payload);
        return _check(ctx.Op.Actor, tool) is { } why ? CommandVerdict.Reject(why) : CommandVerdict.Accept;
    }

    public void Apply(in MutationContext ctx, NetDataReader payload)
    {
        var (tool, active) = Read(payload);
        _apply(tool, active);
    }

    private static (string Tool, bool Active) Read(NetDataReader r)
    {
        var tool = r.GetString(128); var active = r.GetBool();
        if (string.IsNullOrWhiteSpace(tool) || tool.Any(char.IsControl) || r.AvailableBytes != 0)
            throw new FormatException("Invalid Free Build tool switch.");
        return (tool, active);
    }
}
