namespace PCBS2Coop.Network;

public readonly record struct ScrewPose(float Rotation, float Offset);
public sealed record PanelScrewBinding(string Key, string NativeType, ScrewPose Pose);
public readonly record struct ScrewTravel(NetObjectId Id, float LooseOffset)
{
    public PanelScrewBinding? Binding { get; init; }
}

/// <summary>Per-screw progress and exclusive ownership. Only completed poses are written to the assembly manifest.</summary>
public sealed class ScrewWork
{
    public const float MaxStep = .125f;
    private readonly ScrewTravel _travel;
    private readonly ScrewPose _start;
    private (ActorSlot Actor, ulong Epoch)? _owner;
    private (ActorSlot Actor, ulong Epoch)? _lastEditor;
    private float _progress;

    internal ScrewWork(AssemblyResource resource, ScrewTravel travel)
    {
        _travel = travel;
        _start = new(resource.Rotation, resource.Offset);
        if (resource.ScrewReleased) _progress = 1;
    }

    public NetObjectId Id => _travel.Id;
    public bool Done => _progress >= 1;
    public ScrewPose Pose => _progress == 0 || (Done && _start.Offset == _travel.LooseOffset) ? _start :
        new(_start.Rotation - 360f * _progress, Done ? _travel.LooseOffset : _start.Offset + (_travel.LooseOffset - _start.Offset) * _progress);

    public bool HeldBy(ActorActivity actor) => _owner == (actor.Actor, actor.Epoch);
    public bool CanTurn(ActorActivity actor) => !Done && (_owner == null || HeldBy(actor));

    internal void Turn(ActorActivity actor, float amount)
    {
        _owner = _lastEditor = (actor.Actor, actor.Epoch);
        _progress = Math.Min(1, _progress + amount);
        if (Done) _owner = _lastEditor = null;
    }

    internal void Release() => _owner = null;

    internal bool RollBackUnless(Func<ActorSlot, ulong, bool> stillWorking)
    {
        if (_lastEditor is not { } editor || stillWorking(editor.Actor, editor.Epoch)) return false;
        _owner = _lastEditor = null;
        _progress = 0;
        return true;
    }
}
