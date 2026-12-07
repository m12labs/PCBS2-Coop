using LiteNetLib.Utils;
using PCBS2Coop.Network;

/// <summary>Stands in for the native panel adapter: a scripted host check and a log of shown changes.</summary>
internal sealed class FakePanelNative : IPanelNative
{
    public Func<PanelCommand, string?> Host = _ => null;
    public IReadOnlyList<ScrewTravel> Travel = Array.Empty<ScrewTravel>();
    public readonly List<string> Calls = new();
    public readonly Dictionary<NetObjectId, ScrewPose> Poses = new();
    public IReadOnlyList<ScrewTravel> GetScrewTravel(PcFact pc, AssemblyResource slot) => Travel;
    public void ScrewMoved(NetObjectId pc, NetObjectId screw, ScrewPose pose) => Poses[screw] = pose;
    public void ScrewWorkEnded(PanelScrewWork work, bool remove) => Calls.Add($"shared {work.Slot.Value} remove={remove}");
    public string? CheckHost(in CommandContext ctx, PcFact pc, AssemblyResource slot, PanelCommand c) => Host(c);
    public void Changed(in MutationContext ctx, PcFact pc, AssemblyResource slot, PanelCommand c) =>
        Calls.Add($"{slot.Id.Value}={(c.Remove ? "off" : c.Part)} local={ctx.FromLocalPlayer}");
    public void Finished(in MutationContext ctx, PcFact pc, AssemblyResource slot, OperationId token, bool done) =>
        Calls.Add($"finish {slot.Id.Value} {(done ? "done" : "back")} local={ctx.FromLocalPlayer}");
}

internal static class PanelTests
{
    private static NetObjectId Id(ulong n) => new(n);
    private static AssemblyResource Slot(ulong id, ulong parent, string path, ulong occupant = 0) =>
        new(Id(id), Id(parent), path, "Slot", AssemblyResourceKind.Slot, Id(occupant), false, 0, 0, Array.Empty<NetObjectId>());

    /// <summary>PC 2 on bench A. Case 3 has a side panel in slot 10 carrying two screws (11, 12), a hinge latch (13)
    /// and a fan mount (14). The RAM-side slot 15 is guarded by the panel; slot 16 is a PCI cover (integral, no home);
    /// the front panel 17 is fitted. Board 4 sits in slot 8.</summary>
    private static PcFact Fixture(PlayerId creator) => new(Id(2), new(InstanceOrigin.Baseline, creator, default), PcLocation.Bench("A"),
        new[] { new PartFact(Id(3), "case", "CasePartInstance"), new PartFact(Id(4), "board", "MotherboardPartInstance"), new PartFact(Id(5), "fan", "PartInstance") },
        new[] { new PartLink("caseID", Id(3)), new PartLink("motherboardID", Id(4)), new PartLink("caseFanSlots[0]", Id(5)) })
    {
        Resources = new[]
        {
            Slot(8, 3, "Slot:Slots/Slot_Motherboard#0", 4),
            Slot(10, 3, "Slot:Slots/Slot_LeftLid#0") with { IntegralPart = "case/LeftLid", IntegralHome = "case/LeftLid",
                Carries = new[] { Id(11), Id(12), Id(13), Id(14) }, Coupled = new[] { Id(11), Id(12) } },
            new AssemblyResource(Id(11), Id(3), "Screw:Slots/Slot_LeftLid/LeftLid/Screw#0", "Screw", AssemblyResourceKind.Screw, default, false, 0, 0, Array.Empty<NetObjectId>()),
            new AssemblyResource(Id(12), Id(3), "Screw:Slots/Slot_LeftLid/LeftLid/Screw1#0", "Screw", AssemblyResourceKind.Screw, default, false, 0, 0, Array.Empty<NetObjectId>()),
            new AssemblyResource(Id(13), Id(3), "Pin:Slots/Slot_LeftLid/LeftLid/Hinge#0", "Pin", AssemblyResourceKind.Pin, default, false, 0, 0, Array.Empty<NetObjectId>()),
            Slot(14, 3, "Slot:Slots/Slot_LeftLid/LeftLid/FanMount#0"),
            Slot(15, 4, "Slot:RAM[0]#0") with { Dependencies = new[] { Id(10) } },
            Slot(16, 3, "Slot:PCI Covers/PCI_Cover#0") with { IntegralPart = "case/PCI_Shield" },
            Slot(17, 3, "Slot:Slots/Slot_Front#0") with { IntegralPart = "case/Front", IntegralHome = "case/Front" },
            Slot(18, 3, "Slot:Slots/Slot_Fan#0", 5),
        }
    };

    private static byte[] ActivityBytes(ActivityWorld a) { var w = new NetDataWriter(); a.Write(w); return w.CopyData(); }
    private static bool Throws(Action a) { try { a(); return false; } catch (InvalidDataException) { return true; } }

    public static void Run(Checker t)
    {
        t.Section("Case panels: host-ordered removal and refit");
        var l = new FakeLink(); var ho = new ObjectWorld(); var go = new ObjectWorld();
        var ha = new ActivityWorld(ho); var ga = new ActivityWorld(go);
        var hn = new FakePanelNative(); var gn = new FakePanelNative();
        l.Host.RegisterState(ho); l.Guest.RegisterState(go);
        l.Host.Register(CommandTypes.ActorActivity, ha); l.Guest.Register(CommandTypes.ActorActivity, ga);
        l.Host.RegisterState(ha); l.Guest.RegisterState(ga);
        l.Host.Register(CommandTypes.CasePanel, new CasePanelWorld(ho, ha, hn)); l.Guest.Register(CommandTypes.CasePanel, new CasePanelWorld(go, ga, gn));
        l.Host.Register(CommandTypes.Mechanism, new MechanismWorld(ho, ha, new FakeMechanismNative(), true));
        l.Guest.Register(CommandTypes.Mechanism, new MechanismWorld(go, ga, new FakeMechanismNative(), false));
        l.Host.BeginGeneration("panels");
        var host = PlayerId.New(); var guest = PlayerId.New();
        ho.Replace(Guid.NewGuid(), 19, new[] { new LocationFact(Id(1), "A") }, new[] { Fixture(host) }, new[] { Id(6), Id(7), Id(9) });
        OperationId Send(WorldSync w, byte[] bytes, ushort type = CommandTypes.CasePanel) { w.Submit(type, bytes, out var op); l.Flush(); return op; }
        ActorActivity H() => ha.Get(ActorSlot.Host)!; ActorActivity G() => ga.Get(ActorSlot.Guest)!;
        PcFact P(ObjectWorld o) => o.Pcs.Single();
        AssemblyResource R(ObjectWorld o, ulong id) => P(o).Resources.Single(r => r.Id == Id(id));
        byte[] Remove(ActorActivity a, ulong slot, ObjectWorld o) => CasePanelWorld.Remove(a.Epoch, Id(2), Id(slot), R(o, slot).Version);
        byte[] Refit(ActorActivity a, ulong slot, ObjectWorld o, string sku) => CasePanelWorld.Refit(a.Epoch, Id(2), Id(slot), R(o, slot).Version, sku);
        byte[] Finish(ActorActivity a, OperationId token, ulong slot, bool done = true) => CasePanelWorld.Finish(a.Epoch, token, Id(2), Id(slot), done);
        bool Same() => ho.ToBytes().SequenceEqual(go.ToBytes()) && ActivityBytes(ha).SequenceEqual(ActivityBytes(ga)) && l.InStep && l.Divergences.Count == 0;
        Send(l.Host, ActivityWorld.Presence(ActorSlot.Host, host), CommandTypes.ActorActivity);
        Send(l.Host, ActivityWorld.Presence(ActorSlot.Guest, guest), CommandTypes.ActorActivity);
        l.Join();
        t.Check(Same() && AssemblyResources.Dormant(P(go)).Count == 0, "a joining guest receives the panels and what they carry, all fitted");

        var rev = l.Host.Revision;
        Send(l.Guest, Remove(G(), 10, go));
        t.Check(l.Host.Revision == rev && l.GuestRejected.Last().Text.Contains("not working"), "a player not working on that PC can't remove its panels");
        Send(l.Host, ActivityWorld.Work(H(), Id(2)), CommandTypes.ActorActivity);
        Send(l.Guest, ActivityWorld.Work(G(), Id(2)), CommandTypes.ActorActivity);

        rev = l.Host.Revision;
        Send(l.Guest, Remove(G(), 8, go));
        Send(l.Guest, Remove(G(), 16, go));
        Send(l.Guest, Remove(G(), 11, go));
        t.Check(l.Host.Revision == rev && l.GuestRejected.TakeLast(3).All(x => x.Text.Contains("isn't a case panel")),
            "a component slot, a PCI cover and a screw are not case panels");

        var removal = Send(l.Guest, Remove(G(), 10, go));
        t.Check(R(go, 10).IntegralPart == "" && R(go, 10).IntegralHome == "case/LeftLid" && R(go, 10).Version == 1 &&
            AssemblyResources.Dormant(P(go)).SetEquals(new[] { Id(11), Id(12), Id(13), Id(14) }) && R(go, 13).Version == 1 &&
            gn.Calls.Last() == "10=off local=True" && hn.Calls.Last() == "10=off local=False" && Same(),
            "a guest removes a side panel: both peers keep its screws, hinge and fan mount dormant with their IDs, and both games show it once");

        t.Section("Case panels: the other game waits for the finish (0.68)");
        t.Check(G().Pending is { Kind: ActivityOperation.Edit } held && held.Token == removal && held.Pc == Id(2) && ha.Get(ActorSlot.Guest)!.Pending?.Token == removal,
            "the accepted removal holds the whole PC for the guest on both peers while its screws come out");
        rev = l.Host.Revision;
        Send(l.Host, Remove(H(), 17, ho));
        Send(l.Guest, Remove(G(), 17, go));
        t.Check(l.Host.Revision == rev && l.HostRejected.Last().Text.Contains("changing a part of that PC") && l.GuestRejected.Last().Text.Contains("still finishing"),
            "meanwhile the host can't change that PC and the guest can't start another panel");
        Send(l.Host, Finish(H(), removal, 10));
        Send(l.Guest, Finish(G(), new OperationId(ActorSlot.Guest, removal.Sequence + 99), 10));
        t.Check(l.Host.Revision == rev && l.HostRejected.Last().Text.Contains("isn't yours") && l.GuestRejected.Last().Text.Contains("no longer holds"),
            "only the requester finishes it, and only with the request that holds the PC");
        Send(l.Guest, Finish(G(), removal, 10));
        t.Check(l.Host.Revision == rev + 1 && G().Pending == null && R(go, 10).IntegralPart == "" && gn.Calls.Last() == "finish 10 done local=True" &&
            hn.Calls.Last() == "finish 10 done local=False" && Same(),
            "the guest's game reports the panel off: the PC is free again and the host's game shows the removal now");
        Send(l.Guest, Finish(G(), removal, 10));
        t.Check(l.Host.Revision == rev + 1 && l.GuestRejected.Last().Text.Contains("no longer holds"), "a second finish of the same removal is refused");
        rev = l.Host.Revision;
        Send(l.Host, Remove(H(), 10, ho));
        Send(l.Host, MechanismWorld.Toggle(H().Epoch, Id(2), Id(13), R(ho, 13).Version, true), CommandTypes.Mechanism);
        t.Check(l.Host.Revision == rev && l.HostRejected.TakeLast(2).Select(x => x.Text).ToArray() is var why &&
            why[0].Contains("just changed") && why[1].Contains("removed panel"),
            "removing it again, or toggling a latch on the removed panel, is refused");

        rev = l.Host.Revision;
        Send(l.Guest, Refit(G(), 10, go, "case/Front"));
        Send(l.Guest, Refit(G(), 17, go, "case/Front"));
        t.Check(l.Host.Revision == rev && l.GuestRejected.TakeLast(2).Select(x => x.Text).ToArray() is var refits &&
            refits[0].Contains("doesn't belong") && refits[1].Contains("just changed"), "another panel's SKU, or refitting a panel that is on, is refused");
        l.Guest.Submit(CommandTypes.CasePanel, Refit(G(), 10, go, "case/LeftLid"), out _);
        l.Host.Submit(CommandTypes.CasePanel, Refit(H(), 10, ho, "case/LeftLid"), out var refit);
        l.Flush();
        t.Check(l.Host.Revision == rev + 1 && R(go, 10).IntegralPart == "case/LeftLid" && AssemblyResources.Dormant(P(go)).Count == 0 &&
            R(go, 11).Version == 2 && l.GuestRejected.Last().Text.Contains("just changed") && Same(),
            "two refits of one panel: the first lands, restoring the same carried IDs, and the other is refused");
        Send(l.Host, Finish(H(), refit, 10));

        // A refit that stops part-way (the player leaves the screws) is taken back: the panel is off again on both.
        var screwed = R(go, 11).Version;
        var away = Send(l.Guest, Remove(G(), 10, go));
        Send(l.Guest, Finish(G(), away, 10));
        var undo = Send(l.Guest, Refit(G(), 10, go, "case/LeftLid"));
        rev = l.Host.Revision;
        Send(l.Guest, Finish(G(), undo, 10, done: false));
        t.Check(l.Host.Revision == rev + 1 && R(go, 10).IntegralPart == "" && AssemblyResources.Dormant(P(go)).Count == 4 && R(go, 11).Version == screwed + 3 &&
            G().Pending == null && hn.Calls.Last() == "finish 10 back local=False" && Same(),
            "a refit taken back leaves the panel off on both peers, frees the PC and advances what it carries");
        var keep = Send(l.Guest, Refit(G(), 10, go, "case/LeftLid"));
        Send(l.Guest, Finish(G(), keep, 10));
        var latch = R(go, 13);
        var stop = Send(l.Guest, Remove(G(), 10, go));
        Send(l.Guest, Finish(G(), stop, 10, done: false));
        t.Check(R(go, 10).IntegralPart == "case/LeftLid" && AssemblyResources.Dormant(P(go)).Count == 0 && R(go, 13) is var after &&
            after.Open == latch.Open && after.Rotation == latch.Rotation && after.Version == latch.Version + 2 && Same(),
            "a removal taken back leaves the panel on with what it carries as it was");

        // Owner decision (4e): while the other player's edit holds part of a PC, the other player waits on that whole PC.
        var claim = Send(l.Guest, ActivityWorld.Reserve(G(), Id(2), ActivityOperation.Edit, Id(15)), CommandTypes.ActorActivity);
        rev = l.Host.Revision;
        Send(l.Host, Remove(H(), 10, ho));
        t.Check(l.Host.Revision == rev && l.HostRejected.Last().Text.Contains("changing a part of that PC"), "a panel guarding the other player's edit can't be removed");
        Send(l.Host, Remove(H(), 17, ho));
        t.Check(l.Host.Revision == rev && l.HostRejected.Last().Text.Contains("changing a part of that PC"), "nor can a different panel on the same PC while that edit runs");
        Send(l.Guest, ActivityWorld.Release(G(), claim), CommandTypes.ActorActivity);
        var front = Send(l.Host, Remove(H(), 17, ho));
        t.Check(R(go, 17).IntegralPart == "" && Same(), "once the edit is released, the other panel can be removed");
        Send(l.Host, Finish(H(), front, 17));

        var mounted = Fixture(host); var withFan = mounted with { Resources = mounted.Resources.Select(r => r.Id == Id(14) ? r with { Occupant = Id(5) } :
            r.Id == Id(18) ? r with { Occupant = default } : r).ToArray() };
        var fanModel = new ObjectWorld(); var fanActivity = new ActivityWorld(fanModel);
        fanModel.Replace(Guid.NewGuid(), 19, new[] { new LocationFact(Id(1), "A") }, new[] { withFan }, new[] { Id(6), Id(7), Id(9) });
        var fanWorld = new CasePanelWorld(fanModel, fanActivity, new FakePanelNative());
        fanActivity.Apply(new(new(ActorSlot.Host, 1), 1, 1, true), new NetDataReader(ActivityWorld.Presence(ActorSlot.Host, host).Concat(BitConverter.GetBytes(1UL)).ToArray()));
        fanActivity.Apply(new(new(ActorSlot.Host, 2), 1, 2, true), new NetDataReader(ActivityWorld.Work(fanActivity.Get(ActorSlot.Host)!, Id(2))));
        t.Check(fanWorld.Validate(new(new(ActorSlot.Host, 3), 1, 3), new NetDataReader(CasePanelWorld.Remove(fanActivity.Get(ActorSlot.Host)!.Epoch, Id(2), Id(10), 0))) is { Accepted: false } v &&
            v.Reason.Contains("mounted on that panel"), "a panel with a fan mounted on it can't be removed");

        rev = l.Host.Revision;
        hn.Host = _ => "Something is in the way of that panel.";
        Send(l.Guest, Remove(G(), 10, go));
        t.Check(l.Host.Revision == rev && R(ho, 10).IntegralPart != "" && l.GuestRejected.Last().Text.Contains("in the way"), "a host-native refusal leaves the panel fitted");
        hn.Host = _ => null;

        rev = l.Host.Revision; var malformed = l.GuestRejected.Count;
        Send(l.Guest, new byte[] { 9 });
        Send(l.Guest, Remove(G(), 10, go).Concat(new byte[] { 1 }).ToArray());
        t.Check(l.Host.Revision == rev && l.GuestRejected.Count == malformed + 2 && l.GuestRejected.TakeLast(2).All(x => x.Reason == RejectReason.Malformed),
            "unknown actions and trailing bytes are malformed");

        var calls = gn.Calls.Count;
        l.Guest.Submit(CommandTypes.CasePanel, Remove(G(), 10, go), out var dup);
        var raw = l.ToHost[0]; l.Flush(); FakeLink.Deliver(l.Host, raw); l.Flush();
        t.Check(gn.Calls.Count == calls + 1 && R(go, 10).IntegralPart == "" && Same(), "a duplicated removal applies and is shown exactly once");
        Send(l.Guest, Finish(G(), dup, 10));
        l.MarkSnapshot();
        var late = Send(l.Host, Refit(H(), 10, ho, "case/LeftLid"));
        Send(l.Host, Finish(H(), late, 10));
        calls = gn.Calls.Count;
        t.Check(l.Guest.Adopt(out _) && gn.Calls.Count == calls + 2 && gn.Calls.Last() == "finish 10 done local=False" && R(go, 10).IntegralPart == "case/LeftLid" &&
            H().Pending == null && Same(),
            "a refit and its finish after the snapshot mark are held and shown once after admission");

        t.Section("Case panels: state, repair and validation");
        Send(l.Guest, Remove(G(), 10, go));
        var copy = new ObjectWorld(); copy.Read(new NetDataReader(ho.ToBytes()));
        t.Check(copy.ToBytes().SequenceEqual(ho.ToBytes()) && AssemblyResources.Dormant(P(copy)).Count == 4, "a removed panel's home and dormant resources round-trip exactly");
        // /sync repair from a native scan that shows the panel off: no carried rows exist natively.
        var pc = P(ho); var dormant = AssemblyResources.Dormant(pc);
        var rows = pc.Resources.Where(r => !dormant.Contains(r.Id)).ToArray();
        var index = rows.Select((r, i) => (r.Id, i)).ToDictionary(x => x.Id, x => x.i);
        int[] Map(IEnumerable<NetObjectId> ids) => ids.Where(index.ContainsKey).Select(id => index[id]).ToArray();
        var templates = rows.Select(r => new AssemblyTemplate(r.Parent, r.Binding, r.NativeType, r.Kind, r.Occupant, r.Open, r.Rotation, r.Offset, Map(r.Dependencies), Map(r.Coupled))
            { IntegralPart = r.IntegralPart, LoadCloses = Map(r.LoadCloses), IntegralHome = r.IntegralPart != "" ? r.IntegralHome : "", Carries = r.IntegralPart != "" ? Map(r.Carries) : Array.Empty<int>() }).ToArray();
        var allocator = new NetObjectIdAllocator { Next = ho.NextId };
        var repaired = AssemblyManifest.Repair(pc, templates, allocator);
        t.Check(allocator.Next == ho.NextId && repaired.Resources.Select(r => r.Id).OrderBy(x => x.Value).SequenceEqual(pc.Resources.Select(r => r.Id).OrderBy(x => x.Value)) &&
            AssemblyResources.Dormant(repaired).SetEquals(dormant) && repaired.Resources.Single(r => r.Id == Id(10)).IntegralHome == "case/LeftLid",
            "a /sync repair of a PC with a panel off keeps the panel's home and dormant IDs");
        t.Check(repaired.Resources.Single(r => r.Id == Id(10)).Coupled.SequenceEqual(new[] { Id(11), Id(12) }),
            "a capture with a panel off keeps its slot's links to the panel's screws, so a refit matches again");
        var twice = AssemblyManifest.Repair(repaired, templates, new NetObjectIdAllocator { Next = ho.NextId });
        t.Check(twice.Resources.Single(r => r.Id == Id(10)).Version == repaired.Resources.Single(r => r.Id == Id(10)).Version,
            "a second capture with the panel still off changes nothing on its slot");

        void Bad(Func<AssemblyResource, AssemblyResource> edit, ulong id, string message)
        {
            var row = Fixture(host); var m = new ObjectWorld();
            var bad = row with { Resources = row.Resources.Select(r => r.Id == Id(id) ? edit(r) : r).ToArray() };
            t.Check(Throws(() => m.Replace(Guid.NewGuid(), 19, new[] { new LocationFact(Id(1), "A") }, new[] { bad }, new[] { Id(6), Id(7), Id(9) })), message);
        }
        Bad(r => r with { IntegralHome = "case/Other" }, 10, "a fitted panel must be its slot's home SKU");
        Bad(r => r with { IntegralHome = "case/X" }, 11, "only slots have a panel home");
        Bad(r => r with { Carries = new[] { Id(15) } }, 16, "a slot without a panel home carries nothing");
        Bad(r => r with { Carries = new[] { Id(99) } }, 10, "an unknown carried resource is refused");
        Bad(r => r with { Carries = new[] { Id(10) } }, 10, "a panel can't carry itself");
        var live = P(ho); var changed = live with { Resources = live.Resources.Select(r => r.Id == Id(17) ? r with { IntegralHome = "case/Other2" } : r).ToArray() };
        t.Check(Throws(() => ho.Replace(ho.WorldId, ho.NextId, ho.Locations, new[] { changed }, ho.Retired)), "changing a panel's home requires a version advance");
        SharedScrews(t);
    }

    private static void SharedScrews(Checker t)
    {
        t.Section("Case panels: two players share and hand off screws");
        var link = new FakeLink(); var hostPc = new ObjectWorld(); var guestPc = new ObjectWorld();
        var hostActivity = new ActivityWorld(hostPc); var guestActivity = new ActivityWorld(guestPc);
        var hostNative = new FakePanelNative { Travel = new[] { new ScrewTravel(Id(11), .04f), new ScrewTravel(Id(12), .04f) } };
        var guestNative = new FakePanelNative();
        var hostPanels = new CasePanelWorld(hostPc, hostActivity, hostNative);
        var guestPanels = new CasePanelWorld(guestPc, guestActivity, guestNative);
        void Register(WorldSync world, ObjectWorld objects, ActivityWorld activity, CasePanelWorld panels)
        {
            world.RegisterState(objects); world.RegisterState(activity);
            world.Register(CommandTypes.ActorActivity, activity); world.Register(CommandTypes.CasePanel, panels);
            world.Observe(panels);
        }
        Register(link.Host, hostPc, hostActivity, hostPanels); Register(link.Guest, guestPc, guestActivity, guestPanels);
        link.Host.BeginGeneration("shared screws");
        var host = PlayerId.New(); var guest = PlayerId.New();
        hostPc.Replace(Guid.NewGuid(), 19, new[] { new LocationFact(Id(1), "A") }, new[] { Fixture(host) }, new[] { Id(6), Id(7), Id(9) });
        OperationId Send(WorldSync world, byte[] payload, ushort type = CommandTypes.CasePanel)
        { world.Submit(type, payload, out var op); link.Flush(); return op; }
        ActorActivity H() => hostActivity.Get(ActorSlot.Host)!;
        ActorActivity G() => guestActivity.Get(ActorSlot.Guest)!;
        AssemblyResource Fact(ObjectWorld world, ulong id) => world.Pcs.Single().Resources.Single(r => r.Id == Id(id));
        Send(link.Host, ActivityWorld.Presence(ActorSlot.Host, host), CommandTypes.ActorActivity);
        Send(link.Host, ActivityWorld.Presence(ActorSlot.Guest, guest), CommandTypes.ActorActivity);
        link.Join();
        Send(link.Host, ActivityWorld.Work(H(), Id(2)), CommandTypes.ActorActivity);
        Send(link.Guest, ActivityWorld.Work(G(), Id(2)), CommandTypes.ActorActivity);
        var token = Send(link.Host, CasePanelWorld.Remove(H().Epoch, Id(2), Id(10), 0));
        t.Check(Fact(guestPc, 10).IntegralPart == "case/LeftLid" && guestPanels.ScrewPreparations.Single().Screws.Count == 2,
            "the canonical host screw set opens shared work while the panel stays fitted");
        Send(link.Host, CasePanelWorld.Turn(H().Epoch, token, Id(11), ScrewWork.MaxStep));
        var firstPose = hostNative.Poses[Id(11)];
        Send(link.Guest, CasePanelWorld.Turn(G().Epoch, token, Id(11), ScrewWork.MaxStep));
        t.Check(link.GuestRejected.Last().Text.Contains("in use"), "the other player cannot turn an already claimed screw");
        Send(link.Guest, CasePanelWorld.ReleaseTurn(G().Epoch, token, Id(11)));
        t.Check(link.GuestRejected.Last().Text.Contains("not turning"), "a player cannot release another player's screw");
        Send(link.Host, CasePanelWorld.Turn(H().Epoch, token, Id(12), ScrewWork.MaxStep));
        t.Check(link.HostRejected.Last().Text.Contains("first"), "a player must release their first screw before turning a second");
        Send(link.Guest, CasePanelWorld.Turn(G().Epoch, token, Id(12), ScrewWork.MaxStep));
        t.Check(hostNative.Poses[Id(11)].Offset > 0 && hostNative.Poses[Id(11)] == guestNative.Poses[Id(11)] &&
            hostNative.Poses[Id(12)].Offset > 0 && hostNative.Poses[Id(12)] == guestNative.Poses[Id(12)],
            "the two actors turn distinct screws and both peers project both changes");
        Send(link.Host, CasePanelWorld.Resolve(token, true));
        t.Check(link.HostRejected.Last().Text.Contains("all") && Fact(hostPc, 10).IntegralPart != "", "the host cannot remove the panel early");
        Send(link.Guest, CasePanelWorld.ReleaseTurn(G().Epoch, token, Id(12)));
        Send(link.Host, CasePanelWorld.ReleaseTurn(H().Epoch, token, Id(11)));
        t.Check(hostNative.Poses[Id(11)] == firstPose && guestNative.Poses[Id(11)] == firstPose,
            "letting go leaves the screw at the same angle and offset on both peers");
        Send(link.Guest, CasePanelWorld.Turn(G().Epoch, token, Id(11), ScrewWork.MaxStep));
        var handedOffPose = hostNative.Poses[Id(11)];
        t.Check(handedOffPose.Offset > firstPose.Offset && handedOffPose == guestNative.Poses[Id(11)],
            "the guest continues the same screw from the host's progress");
        Send(link.Host, CasePanelWorld.Turn(H().Epoch, token, Id(11), ScrewWork.MaxStep));
        t.Check(link.HostRejected.Last().Text.Contains("in use"), "the new holder has the same exclusive turn");
        Send(link.Guest, CasePanelWorld.ReleaseTurn(G().Epoch, token, Id(11)));
        for (var i = 0; i < 6; i++) Send(link.Host, CasePanelWorld.Turn(H().Epoch, token, Id(11), ScrewWork.MaxStep));
        Send(link.Host, ActivityWorld.Presence(ActorSlot.Guest, default), CommandTypes.ActorActivity);
        t.Check(Fact(hostPc, 11).ScrewReleased && Fact(guestPc, 11).ScrewReleased && !Fact(hostPc, 12).ScrewReleased &&
            hostNative.Poses[Id(12)].Offset == 0 && guestNative.Poses[Id(12)].Offset == 0,
            "guest departure rolls back the released, unfinished turn and keeps confirmed endpoints");
        Send(link.Host, ActivityWorld.Release(H(), token), CommandTypes.ActorActivity);
        var restored = new ObjectWorld(); restored.Read(new NetDataReader(hostPc.ToBytes()));
        t.Check(Fact(restored, 11) is { ScrewReleased: true, Offset: .04f } && !Fact(restored, 12).ScrewReleased &&
            hostPanels.ScrewPreparations.Count == 0 && guestPanels.ScrewPreparations.Count == 0,
            "the settled assembly round-trips without partial screw claims");
        token = Send(link.Host, CasePanelWorld.Remove(H().Epoch, Id(2), Id(10), 0));
        t.Check(hostPanels.ScrewPreparations.Single().Screws.Single(s => s.Id == Id(11)).Done, "reopening panel work keeps completed screws loose");
        for (var i = 0; i < 8; i++) Send(link.Host, CasePanelWorld.Turn(H().Epoch, token, Id(12), ScrewWork.MaxStep));
        Send(link.Host, CasePanelWorld.Resolve(token, true));
        Send(link.Host, CasePanelWorld.Resolve(token, true));
        t.Check(Fact(hostPc, 10).IntegralPart == "" && H().Pending == null &&
            hostNative.Calls.Count(c => c == "shared 10 remove=True") == 1 && guestNative.Calls.Count(c => c == "shared 10 remove=True") == 1 &&
            link.InStep && hostPc.ToBytes().SequenceEqual(guestPc.ToBytes()), "the host removes the panel once after every screw is loose");

        t.Section("Case panels: discover a fitted lock's screw bindings on first use");
        var lockSlot = Fact(hostPc, 17);
        var first = hostPc.NextId;
        hostNative.Travel = new[]
        {
            new ScrewTravel(default, .04f) { Binding = new("Screw:@pci-lock/Front/Screw[0]#0", "Screw", new(0, 0)) },
            new ScrewTravel(default, .04f) { Binding = new("Screw:@pci-lock/Front/Screw[1]#0", "Screw", new(0, 0)) },
        };
        token = Send(link.Host, CasePanelWorld.Remove(H().Epoch, Id(2), lockSlot.Id, lockSlot.Version));
        var bound = Fact(guestPc, 17);
        var ids = new[] { Id(first), Id(first + 1) };
        t.Check(hostPc.NextId == first + 2 && guestPc.NextId == first + 2 && bound.Version == lockSlot.Version + 1 &&
            bound.Carries.SequenceEqual(ids) && bound.Coupled.SequenceEqual(ids) &&
            guestPanels.ScrewPreparations.Single().Screws.Select(s => s.Id).SequenceEqual(ids) && link.InStep,
            "the host adds only the lock's two identified fasteners and both peers bind them to the fitted panel");
        for (var i = 0; i < 8; i++) Send(link.Host, CasePanelWorld.Turn(H().Epoch, token, ids[0], ScrewWork.MaxStep));
        Send(link.Host, CasePanelWorld.Resolve(token, false));
        restored.Read(new NetDataReader(hostPc.ToBytes()));
        t.Check(Fact(restored, first).ScrewReleased && !Fact(restored, first + 1).ScrewReleased && Fact(restored, 17).Carries.SequenceEqual(ids),
            "added screw bindings and the confirmed endpoint use the existing assembly state encoding");
        hostNative.Travel = ids.Select(id => new ScrewTravel(id, .04f)).ToArray();
        token = Send(link.Host, CasePanelWorld.Remove(H().Epoch, Id(2), lockSlot.Id, bound.Version));
        for (var i = 0; i < 8; i++) Send(link.Host, CasePanelWorld.Turn(H().Epoch, token, ids[1], ScrewWork.MaxStep));
        Send(link.Host, CasePanelWorld.Resolve(token, true));
        var refit = Send(link.Host, CasePanelWorld.Refit(H().Epoch, Id(2), lockSlot.Id, Fact(hostPc, 17).Version, lockSlot.IntegralHome));
        Send(link.Host, CasePanelWorld.Finish(H().Epoch, refit, Id(2), lockSlot.Id, true));
        t.Check(Fact(guestPc, 17).IntegralPart == lockSlot.IntegralHome && Fact(guestPc, 17).Carries.SequenceEqual(ids) &&
            ids.All(id => Fact(guestPc, id.Value) is { ScrewReleased: false, Offset: 0, Rotation: 0 }) && link.InStep,
            "removing and refitting the lock keeps its bound screw IDs and resets their released endpoints");
    }
}
