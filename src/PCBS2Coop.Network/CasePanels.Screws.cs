using LiteNetLib.Utils;

namespace PCBS2Coop.Network;

/// <summary>The host reserves the parent while players on that PC can acquire and turn its individual screws.</summary>
public sealed record PanelScrewWork(OperationId Token, NetObjectId Pc, NetObjectId Slot, IReadOnlyList<ScrewWork> Screws)
{
    public bool Ready => Screws.All(s => s.Done);
}

public sealed partial class CasePanelWorld
{
    private const byte TurnScrew = 3, ResolveScrews = 4, ReleaseScrew = 5;
    public const int MaxSharedScrews = 24;
    private readonly Dictionary<OperationId, PanelScrewWork> _screwWork = new();
    public IReadOnlyCollection<PanelScrewWork> ScrewPreparations => _screwWork.Values;

    private sealed record PanelRequest(PanelCommand Command, ScrewTravel[] Travel);
    private sealed record PanelScrewInput(ulong Epoch, OperationId Token, NetObjectId Screw, float? Amount);
    private sealed record PanelScrewResolution(OperationId Token, bool Remove);

    private static OperationId ReadOperation(NetDataReader r) => new((ActorSlot)r.GetByte(), r.GetUInt());

    public static byte[] Turn(ulong epoch, OperationId token, NetObjectId screw, float amount)
    {
        var w = new NetDataWriter();
        w.Put(TurnScrew); w.Put(epoch); w.Put((byte)token.Actor); w.Put(token.Sequence); screw.Write(w); w.Put(amount);
        return w.CopyData();
    }

    public static byte[] ReleaseTurn(ulong epoch, OperationId token, NetObjectId screw)
    {
        var w = new NetDataWriter();
        w.Put(ReleaseScrew); w.Put(epoch); w.Put((byte)token.Actor); w.Put(token.Sequence); screw.Write(w);
        return w.CopyData();
    }

    public static byte[] Resolve(OperationId token, bool remove)
    {
        var w = new NetDataWriter();
        w.Put(ResolveScrews); w.Put((byte)token.Actor); w.Put(token.Sequence); w.Put(remove);
        return w.CopyData();
    }

    private static PanelRequest ReadPanel(NetDataReader r, bool canonical)
    {
        var command = new PanelCommand(r.GetULong(), NetObjectId.Read(r), NetObjectId.Read(r), r.GetULong(), r.GetString(1024));
        var count = canonical ? r.GetByte() : 0;
        if (count > MaxSharedScrews || (!command.Remove && count != 0)) throw new FormatException("Invalid panel screw set.");
        var travel = new ScrewTravel[count];
        for (var i = 0; i < count; i++)
        {
            var screw = new ScrewTravel(NetObjectId.Read(r), r.GetFloat());
            if (r.GetBool()) screw = screw with { Binding = new(r.GetString(1024), r.GetString(1024), new(r.GetFloat(), r.GetFloat())) };
            travel[i] = screw;
        }
        return new(command, travel);
    }

    public byte[] Canonicalize(in CommandContext ctx, NetDataReader payload)
    {
        var bytes = payload.GetRemainingBytes();
        if (bytes[0] != Request) return bytes;
        var request = ((PanelRequest)Parse(new NetDataReader(bytes))).Command;
        var pc = _objects.Pcs.Single(p => p.Id == request.Pc);
        var slot = pc.Resources.Single(s => s.Id == request.Slot);
        var travel = request.Remove ? _native.GetScrewTravel(pc, slot) : Array.Empty<ScrewTravel>();
        if (travel.Count > MaxSharedScrews) throw new InvalidDataException("Too many panel screws.");
        var bindings = travel.Where(s => s.Binding != null).Select(s => s.Binding!.Key).ToArray();
        if (bindings.Length != 0 && (pc.Resources.Count + bindings.Length > AssemblyResources.MaxPerPc ||
            Math.Max(slot.Carries.Count, slot.Coupled.Count) + bindings.Length > AssemblyResources.MaxClaimResources ||
            bindings.Distinct(StringComparer.Ordinal).Count() != bindings.Length ||
            pc.Resources.Any(r => r.Parent == slot.Parent && bindings.Contains(r.Binding, StringComparer.Ordinal))))
            throw new InvalidDataException("The new panel screws conflict with the existing assembly bindings.");
        var allocator = new NetObjectIdAllocator { Next = _objects.NextId };
        var w = new NetDataWriter();
        w.Put(bytes); w.Put(checked((byte)travel.Count));
        foreach (var screw in travel)
        {
            (screw.Binding == null ? screw.Id : allocator.Allocate()).Write(w);
            w.Put(screw.LooseOffset);
            w.Put(screw.Binding != null);
            if (screw.Binding is { } binding)
            {
                w.Put(binding.Key); w.Put(binding.NativeType); w.Put(binding.Pose.Rotation); w.Put(binding.Pose.Offset);
            }
        }
        return w.CopyData();
    }

    private void BeginScrews(OperationId token, PcFact pc, AssemblyResource slot, ScrewTravel[] travel)
    {
        if (travel.DistinctBy(s => s.Id).Count() != travel.Length) throw new InvalidDataException("Duplicate panel screw.");
        var screws = new List<ScrewWork>(travel.Length);
        var added = new List<AssemblyResource>();
        var allocator = new NetObjectIdAllocator { Next = _objects.NextId };
        foreach (var row in travel)
        {
            AssemblyResource? resource;
            if (row.Binding is { } binding)
            {
                if (row.Id != allocator.Allocate()) throw new InvalidDataException("Unexpected panel screw ID.");
                resource = new(row.Id, slot.Parent, binding.Key, binding.NativeType, AssemblyResourceKind.Screw,
                    default, false, binding.Pose.Rotation, binding.Pose.Offset, Array.Empty<NetObjectId>());
                added.Add(resource);
            }
            else resource = slot.Carries.Contains(row.Id) ? pc.Resources.SingleOrDefault(r => r.Id == row.Id) : null;
            if (resource is not { Kind: AssemblyResourceKind.Screw } ||
                !float.IsFinite(row.LooseOffset) || row.LooseOffset <= 0 || row.LooseOffset > .2f || resource.Offset > row.LooseOffset ||
                (resource.ScrewReleased && resource.Offset != row.LooseOffset))
                throw new InvalidDataException("Invalid panel screw binding or travel.");
            screws.Add(new(resource, row));
        }
        if (added.Count != 0)
        {
            var ids = added.Select(r => r.Id);
            var updated = slot with { Version = checked(slot.Version + 1),
                Carries = slot.Carries.Concat(ids).ToArray(), Coupled = slot.Coupled.Concat(ids).ToArray() };
            pc = pc with { Resources = pc.Resources.Select(r => r.Id == slot.Id ? updated : r).Concat(added).ToArray() };
            ReplacePanelPc(pc, allocator.Next);
        }
        _activity.SetEditClaim(token, token.Actor, pc, Array.Empty<NetObjectId>(), allowWalking: false);
        var work = new PanelScrewWork(token, pc.Id, slot.Id, screws.AsReadOnly());
        _screwWork.Add(token, work);
        _native.ScrewWorkStarted(work);
    }

    private CommandVerdict VerifyScrewInput(ActorSlot requester, PanelScrewInput input)
    {
        if (!_screwWork.TryGetValue(input.Token, out var work) || _activity.Get(work.Token.Actor)?.Pending?.Token != work.Token)
            return CommandVerdict.Reject("That panel is no longer being worked on.");
        var actor = _activity.Get(requester);
        if (actor == null || actor.Epoch != input.Epoch || actor.WorkingPc != work.Pc ||
            (actor.Pending != null && actor.Pending.Token != work.Token))
            return CommandVerdict.Reject("You must be working on that PC.");
        var screw = work.Screws.SingleOrDefault(s => s.Id == input.Screw);
        if (input.Amount is not { } amount)
            return screw?.HeldBy(actor) == true ? CommandVerdict.Accept : CommandVerdict.Reject("You are not turning that screw.");
        if (!float.IsFinite(amount) || amount <= 0 || amount > ScrewWork.MaxStep)
            return CommandVerdict.Reject("Invalid screw turn.");
        if (work.Screws.Any(s => s != screw && s.HeldBy(actor)))
            return CommandVerdict.Reject("Release the screw you are turning first.");
        return screw?.CanTurn(actor) == true ? CommandVerdict.Accept : CommandVerdict.Reject("That screw is loose or in use.");
    }

    private void ApplyScrewInput(in MutationContext ctx, PanelScrewInput input)
    {
        var verdict = VerifyScrewInput(ctx.Op.Actor, input);
        if (!verdict.Accepted) throw new InvalidDataException(verdict.Reason);
        var work = _screwWork[input.Token];
        var screw = work.Screws.Single(s => s.Id == input.Screw);
        if (input.Amount is not { } amount)
        {
            screw.Release();
            return;
        }
        screw.Turn(_activity.Get(ctx.Op.Actor)!, amount);
        var pose = screw.Pose;
        if (screw.Done)
        {
            var pc = _objects.Pcs.Single(p => p.Id == work.Pc);
            var resources = pc.Resources.Select(r => r.Id == screw.Id ? r with
                { Rotation = pose.Rotation, Offset = pose.Offset, ScrewReleased = true, Version = checked(r.Version + 1) } : r).ToArray();
            ReplacePanelPc(pc with { Resources = resources });
        }
        _native.ScrewMoved(work.Pc, screw.Id, pose);
    }

    private CommandVerdict VerifyResolution(in CommandContext ctx, PanelScrewResolution resolution)
    {
        if (ctx.Op.Actor != ActorSlot.Host || !_screwWork.TryGetValue(resolution.Token, out var work))
            return CommandVerdict.Reject("Only the host can finish this panel work.");
        if (!resolution.Remove) return CommandVerdict.Accept;
        if (!work.Ready) return CommandVerdict.Reject("Turn all of the panel's screws first.");
        if (!_native.ShowsLooseScrews(work)) return CommandVerdict.Reject("The host could not show all of the loose screws.");
        if (_activity.Get(work.Token.Actor) is not { } actor || actor.Pending?.Token != work.Token)
            return CommandVerdict.Reject("The panel is no longer reserved.");
        var pc = _objects.Pcs.Single(p => p.Id == work.Pc);
        var slot = pc.Resources.Single(s => s.Id == work.Slot);
        var c = new PanelCommand(actor.Epoch, work.Pc, work.Slot, slot.Version, "");
        return _native.CheckHost(ctx, pc, slot, c) is { } error ? CommandVerdict.Reject(error) : CommandVerdict.Accept;
    }

    private void ApplyResolution(PanelScrewResolution resolution)
    {
        var work = _screwWork[resolution.Token];
        if (resolution.Remove)
        {
            if (!work.Ready) throw new InvalidDataException("Panel screws are still fitted.");
            var pc = _objects.Pcs.Single(p => p.Id == work.Pc);
            ReplacePanelPc(Toggle(pc, pc.Resources.Single(s => s.Id == work.Slot), ""));
        }
        EndScrews(work, resolution.Remove);
    }

    private void ReplacePanelPc(PcFact pc, ulong? nextId = null) => _objects.Replace(_objects.WorldId, nextId ?? _objects.NextId, _objects.Locations,
        _objects.Pcs.Select(p => p.Id == pc.Id ? pc : p), _objects.Retired);

    private void EndScrews(PanelScrewWork work, bool remove)
    {
        _screwWork.Remove(work.Token);
        _activity.ClearClaim(work.Token.Actor, work.Token);
        foreach (var screw in work.Screws)
            if (screw.RollBackUnless((_, _) => false)) _native.ScrewMoved(work.Pc, screw.Id, screw.Pose);
        _native.ScrewWorkEnded(work, remove);
    }

    public void ResetScrewWork() => _screwWork.Clear();

    public void Applied(ushort type, in MutationContext ctx, byte[] payload)
    {
        if (type != CommandTypes.ActorActivity || _screwWork.Count == 0) return;
        foreach (var work in _screwWork.Values.ToArray())
        {
            if (_activity.Get(work.Token.Actor)?.Pending?.Token != work.Token) { EndScrews(work, false); continue; }
            foreach (var screw in work.Screws)
                if (screw.RollBackUnless((actor, epoch) => _activity.Get(actor) is { } current && current.Epoch == epoch && current.WorkingPc == work.Pc))
                    _native.ScrewMoved(work.Pc, screw.Id, screw.Pose);
        }
    }
}
