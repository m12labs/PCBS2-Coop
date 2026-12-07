using HarmonyLib;
using LiteNetLib.Utils;
using PCBS2Coop.Network;
using System.Security.Cryptography;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PCBS2Coop;

/// <summary>Main-thread prefab bindings. Pointers validate one local projection only; durable identity is
/// the physical owner plus a path inside that owner's prefab, excluding workshop/bench/load-root names.</summary>
internal sealed class NativeAssembly : IAssemblyNative
{
    private sealed class Row
    {
        public readonly Component Native;
        public readonly NetObjectId Parent, Occupant;
        public readonly string Key;
        public readonly AssemblyResourceKind Kind;
        public readonly long OccupantMesh;
        public readonly bool Open;
        public readonly float Rotation, Offset;
        public string IntegralPart = "";
        /// <summary>A fitted integral case panel in this slot (its home and carried resources go in the manifest).</summary>
        public ComponentPC Panel;
        public Row(Component native, Transform root, NetObjectId parent, string key, AssemblyResourceKind kind,
            NetObjectId occupant, long occupantMesh, bool open, float rotation, float offset)
        { Native = native; Parent = parent; Key = key; Kind = kind; Occupant = occupant; OccupantMesh = occupantMesh; Open = open; Rotation = rotation; Offset = offset; }
    }
    private sealed class Binding
    {
        public readonly Case Mesh;
        public readonly Dictionary<NetObjectId, (Component Native, long Occupant)> Resources;
        public Binding(Case mesh, Dictionary<NetObjectId, (Component Native, long Occupant)> resources) { Mesh = mesh; Resources = resources; }
    }
    private readonly NativeObjectState _objects;
    private readonly int _thread = Environment.CurrentManagedThreadId;
    private readonly Dictionary<NetObjectId, Binding> _bindings = new();
    private readonly Dictionary<NetObjectId, IReadOnlyList<AssemblyTemplate>> _prepared = new();
    private readonly Dictionary<NetObjectId, PcBuildProfile> _preparedProfiles = new();
    private readonly HashSet<NetObjectId> _faults = new();
    private readonly HashSet<NetObjectId> _rebind = new();
    private static readonly Dictionary<long, ComponentPC> Previews = new();
    private static int _previewDepth;
    public AssemblyManifest Handler { get; private set; }

    public NativeAssembly(NativeObjectState objects, ActivityWorld activity = null)
    { _objects = objects; if (activity != null) Handler = new(objects.Model, activity, this); }
    internal void Configure(ActivityWorld activity) => Handler = new(_objects.Model, activity, this);
    private void MainThread() { if (Environment.CurrentManagedThreadId != _thread) throw new InvalidOperationException("Assembly bindings require the main thread."); }
    /// <summary>A repaired PC may bind again.</summary>
    internal void ClearFault(NetObjectId pc) => _faults.Remove(pc);

    public void Reset() { MainThread(); _bindings.Clear(); _prepared.Clear(); _preparedProfiles.Clear(); _faults.Clear(); _rebind.Clear(); _destroying.Clear(); }
    /// <summary>An accepted change replaced native instances on this PC (a panel removed or refitted): bind it again
    /// once its native work has finished (no edit state, no moving latch).</summary>
    internal void RequestRebind(NetObjectId pc)
    {
        if (!_faults.Contains(pc)) _rebind.Add(pc);
    }
    /// <summary>The last frame in which a forgotten PC may still hold parts the game has destroyed: <c>Object.Destroy</c>
    /// takes effect at the end of the frame (a pickup returns the PC's USB devices to the inventory that way).</summary>
    private readonly Dictionary<NetObjectId, int> _destroying = new();
    private bool Destroying(NetObjectId id) => _destroying.TryGetValue(id, out var frame) && Time.frameCount <= frame;
    internal bool RebindPending => _rebind.Count > 0 || _destroying.Values.Any(frame => Time.frameCount <= frame);
    public void Forget(NetObjectId id)
    {
        _bindings.Remove(id); _prepared.Remove(id); _preparedProfiles.Remove(id);
        _destroying[id] = Time.frameCount;
    }

    private static bool Preview(ComponentPC c) => c != null && Previews.TryGetValue(c.Pointer.ToInt64(), out var held) && held != null;
    internal static bool IsPreview(ComponentPC c) => Preview(c);

    /// <summary>The PC and resource a bound native latch/slot/screw belongs to, or none.</summary>
    internal (NetObjectId Pc, NetObjectId Resource) Find(Component native)
    {
        if (native == null) return default;
        foreach (var (pc, binding) in _bindings)
            if (binding.Mesh != null)
                foreach (var (id, row) in binding.Resources)
                    if (row.Native != null && row.Native.Pointer == native.Pointer) return (pc, id);
        return default;
    }

    /// <summary>The bound native component of a resource on this game, or null (unbound, reloaded or destroyed).</summary>
    internal Component NativeFor(NetObjectId pc, NetObjectId resource) =>
        _bindings.TryGetValue(pc, out var b) && b.Mesh != null && b.Resources.TryGetValue(resource, out var row) && row.Native != null ? row.Native : null;
    internal static bool HasPreview
    {
        get
        {
            foreach (var key in Previews.Where(p => p.Value == null).Select(p => p.Key).ToArray()) Previews.Remove(key);
            return Previews.Values.Any(c => c != null);
        }
    }

    internal IReadOnlyList<AssemblyTemplate> Describe(PcFact pc, Case mesh, ComputerSave save)
    {
        MainThread();
        return Scan(pc, mesh, save).Templates;
    }
    public IReadOnlyList<AssemblyTemplate> Describe(PcFact pc) => _prepared.GetValueOrDefault(pc.Id);
    public PcBuildProfile Profile(PcFact pc) => _preparedProfiles.GetValueOrDefault(pc.Id);
    public void Bound(PcFact pc)
    {
        _prepared.Remove(pc.Id);
        _preparedProfiles.Remove(pc.Id);
        if (_objects.Projections.TryGet(pc.Id, out var mesh) && mesh != null)
            Bind(pc, mesh, _objects.RecordFor(pc.Id));
    }

    /// <summary>Explicit host publication boundary, never a SaveComputer polling loop. Unknown manifests
    /// stay unknown for record-only PCs until their first native load; existing manifests survive storage.</summary>
    internal void BindMissing()
    {
        MainThread(); var c = CoopController.Instance;
        if (c?.Session.Role != Role.Host || !c.WorldReady || !_objects.Initialized || !CanCapture || c.OutOfSync != null) return;
        var missing = _objects.Model.Pcs.Where(p => p.Resources.Count == 0 && _objects.Projections.TryGet(p.Id, out var mesh) && mesh != null).Select(p => p.Id).ToArray();
        if (missing.Length == 0) return;
        c.Lifecycle?.ExtendHost(); // explicit first-projection load growth, before its manifest is published
        foreach (var id in missing)
        {
            var pc = _objects.Model.Pcs.Single(p => p.Id == id);
            if (!_objects.Projections.TryGet(pc.Id, out var mesh) || mesh == null) continue;
            var record = _objects.CaptureRecord(pc.Id);
            NativeObjectState.CheckParts(pc, record);
            _prepared[pc.Id] = Describe(pc, mesh, record);
            _preparedProfiles[pc.Id] = CaptureProfile(pc, mesh, record);
            if (Handler == null || !c.Session.World.Submit(CommandTypes.AssemblyManifest, AssemblyManifest.Bind(pc.Id), out _))
                throw new InvalidDataException("The prefab manifest could not be published.");
            if (_objects.Model.Pcs.Single(p => p.Id == pc.Id).Resources.Count == 0)
                throw new InvalidDataException("The host refused the prefab manifest; it was not allocated.");
        }
    }

    internal void Update()
    {
        MainThread(); var c = CoopController.Instance;
        if (c?.WorldReady != true || !_objects.Initialized || HasPreview) return;
        foreach (var pc in _objects.Model.Pcs.Where(p => p.Resources.Count != 0))
        {
            if (_faults.Contains(pc.Id) || !_objects.Projections.TryGet(pc.Id, out var mesh) || mesh == null ||
                (_bindings.TryGetValue(pc.Id, out var prior) && prior.Mesh != null && prior.Mesh.Pointer == mesh.Pointer && !_rebind.Contains(pc.Id))) continue;
            if (Destroying(pc.Id)) continue;
            if (_rebind.Contains(pc.Id) && !CanCaptureNative) continue;
            // A water-cooling reload shows the finished record before the host's settle updates the facts: bind after it.
            if (c.Edits?.Reloading(pc.Id) == true || c.Repair?.Reloading(pc.Id) == true) continue;
            // The host can settle a wiring edit while the guest is still showing it, including before its animation starts.
            if (c.Edits?.WireMoving(mesh) == true) continue;
            // A freshly loaded PC can still be running the native load's own latch animation; check again later.
            if (mesh.GetComponentsInChildren<CPin>(true).Any(p => p != null && p.IsAnimating())) continue;
            try
            {
                var record = _objects.CaptureRecord(pc.Id); NativeObjectState.CheckParts(pc, record);
                // A freshly loaded PC shows its case panels as the game's save had them; the shared world decides.
                var loaded = !(_bindings.TryGetValue(pc.Id, out var bound) && bound.Mesh != null && bound.Mesh.Pointer == mesh.Pointer);
                if (loaded && MatchPanels(pc, mesh, record)) record = _objects.CaptureRecord(pc.Id);
                Bind(pc, mesh, record);
                _rebind.Remove(pc.Id);
            }
            catch (Exception e)
            {
                // A failed binding can only be retried after repair. It must stop blocking the repair save.
                _rebind.Remove(pc.Id);
                _faults.Add(pc.Id);
                // A guest whose copy no longer matches the host's reloads that PC (NativePcRepair); the host is the reference.
                if (c.Repair != null && !c.Session.World!.IsAuthority) c.Repair.Failed(pc.Id, $"PC {pc.Id}'s assembly could not be rebound after its load", e);
                else c.ProjectionFailed($"PC {pc.Id}'s assembly could not be rebound after its load", e);
            }
        }
        try { BindMissing(); }
        catch (Exception e) { c.ProjectionFailed("A loaded PC's assembly manifest could not be published", e); }
    }

    /// <summary>Game run, November 10: the game's save doesn't always bring a case panel back the way it was. The
    /// first Career job's PCI lock, removed on both games, came back fitted when the guest reloaded the PC from the host's
    /// record. Panel presence is a shared fact (4d): after a native load, fit or remove panels to match the model. Panels
    /// carried by a removed panel are left to it. Returns whether anything changed.</summary>
    internal bool MatchPanels(PcFact pc, Case mesh, ComputerSave save)
    {
        MainThread();
        var dormant = AssemblyResources.Dormant(pc);
        var panels = pc.Resources.Where(r => r.Kind == AssemblyResourceKind.Slot && r.IntegralHome != "" && !dormant.Contains(r.Id)).ToArray();
        if (panels.Length == 0) return false;
        var rows = new Dictionary<(NetObjectId, string), Row>();
        foreach (var row in Scan(pc, mesh, save).Rows) rows.TryAdd((row.Parent, row.Key), row);
        var changed = new List<string>();
        foreach (var r in panels)
        {
            // A slot this game doesn't show is reported by the manifest check that follows.
            if (!rows.TryGetValue((r.Parent, r.Binding), out var row) || row.Native.TryCast<Slot>() is not { } slot) continue;
            var fitted = row.IntegralPart != "";
            if (fitted == (r.IntegralPart != "")) continue;
            NativeProjection.Run(() => { if (fitted) NativeCaseAccess.RemoveDirect(slot, inventory: false); else NativeCaseAccess.RefitDirect(slot, r.IntegralHome, inventory: false); });
            changed.Add($"{slot.name} {(fitted ? "removed" : "fitted")}");
        }
        if (changed.Count == 0) return false;
        Plugin.Logger.LogWarning($"[panels] PC {pc.Id} loaded with case panels that differ from the shared world; matched: {string.Join(", ", changed)}.");
        return true;
    }

    internal HashSet<NetObjectId> ReplacedParts(PcFact pc, Case mesh)
    {
        var result = new HashSet<NetObjectId>();
        if (mesh == null || !_bindings.TryGetValue(pc.Id, out var binding) || binding.Mesh == null || binding.Mesh.Pointer != mesh.Pointer) return result;
        foreach (var r in pc.Resources.Where(r => !r.Occupant.IsNone))
            if (binding.Resources.TryGetValue(r.Id, out var old))
            {
                var slot = old.Native == null ? null : old.Native.TryCast<Slot>(); var component = slot?.GetComponent();
                if (slot == null || (component == null ? 0 : component.Pointer.ToInt64()) != old.Occupant) result.Add(r.Occupant);
            }
        return result;
    }

    internal static void CheckStable()
    {
        if (HasPreview) throw new InvalidDataException("Put the selected component away before saving or joining.");
        if (GameController.Get()?.GetCurrentState()?.TryCast<InstallingPartState>() != null)
            throw new InvalidDataException("A component edit is still running.");
        if (LatchesBusy) throw new InvalidDataException("A latch is still moving.");
        if (CoopController.Instance?.Replays.Busy == true) throw new InvalidDataException("The other player's component edit is still being shown.");
        if (CoopController.Instance?.Edits?.Busy == true) throw new InvalidDataException("A component edit is still being shared.");
        if (CoopController.Instance?.Panels?.Busy == true || CoopController.Instance?.Objects?.Assembly?.RebindPending == true)
            throw new InvalidDataException("A case panel is still being changed.");
    }
    /// <summary>A shared latch toggle is waiting for the host or still being shown (task 4d).</summary>
    private static bool LatchesBusy => CoopController.Instance?.Mechanisms?.Busy == true;
    internal static bool CanCapture => CanCaptureNative && !LatchesBusy && CoopController.Instance?.Objects?.Assembly?.RebindPending != true &&
        CoopController.Instance?.Panels?.Busy != true && CoopController.Instance?.Edits?.Busy != true;
    private static bool CanCaptureNative => !HasPreview && GameController.Get()?.GetCurrentState()?.TryCast<InstallingPartState>() == null &&
        CoopController.Instance?.Replays.Busy != true;

    /// <summary>C4b02 N3: native load closes clips over installed RAM after reopening saved pins. /sync uses
    /// that persisted result as its reference, so close those clips synchronously before its repair capture.</summary>
    internal bool PrepareReload()
    {
        MainThread();
        // A reload cancels uncommitted inventory previews. A tutorial can gate Exit until the install completes;
        // waiting for the player to dismiss that preview would otherwise make /sync time out forever.
        var coop = CoopController.Instance;
        if (HasPreview && GameController.Get()?.GetCurrentState()?.TryCast<WorkingOnComputerState>() is { } work &&
            coop?.Edits?.Busy != true && coop?.Panels?.Busy != true && coop?.Replays.Busy != true)
            NativeProjection.Run(work.ClearPlaceholders);
        if (!CanCapture) return false;
        var pins = new Dictionary<long, Pin>();
        foreach (var pc in _objects.Model.Pcs)
            if (_objects.Projections.TryGet(pc.Id, out var mesh) && mesh != null)
                foreach (var ram in mesh.GetComponentsInChildren<RAMSlot>(true))
                    if (ram.ramSlot?.GetComponent() != null && ram.pins != null)
                        foreach (var pin in ram.pins) if (pin != null) pins[pin.Pointer.ToInt64()] = pin;
        if (pins.Values.Any(pin => pin.IsAnimating())) return false;
        foreach (var pin in pins.Values.Where(pin => pin.IsOpen())) NativeProjection.Run(() => pin.Close());
        return true;
    }

    internal void CheckMeshes()
    {
        MainThread();
        CheckStable();
        foreach (var pc in _objects.Model.Pcs)
            if (_objects.Projections.TryGet(pc.Id, out var mesh) && mesh != null && pc.Resources.Count != 0)
                Validate(pc, mesh, _objects.RecordFor(pc.Id), rebind: false);
    }

    internal void Validate(PcFact pc, Case mesh, ComputerSave save, bool rebind)
    {
        MainThread();
        if (mesh == null || pc.Resources.Count == 0) return;
        var scan = Scan(pc, mesh, save);
        if (rebind && RestoreScrewPoses(pc, scan.Rows)) scan = Scan(pc, mesh, save);
        Check(pc, scan.Templates, scan.Locks);
        CheckProfile(pc, save);
        if (!rebind && _bindings.TryGetValue(pc.Id, out var prior) && prior.Mesh != null && prior.Mesh.Pointer == mesh.Pointer)
        {
            var byKey = scan.Rows.ToDictionary(r => (r.Parent, r.Key));
            var dormant = Ignored(pc, scan.Locks);
            foreach (var r in pc.Resources.Where(r => !dormant.Contains(r.Id)))
                if (prior.Resources.TryGetValue(r.Id, out var old) && (old.Native == null ||
                    old.Native.Pointer != byKey[(r.Parent, r.Binding)].Native.Pointer || old.Occupant != byKey[(r.Parent, r.Binding)].OccupantMesh))
                    throw new InvalidDataException($"PC {pc.Id}: physical instance changed at {r.Binding}, including a possible same-SKU replacement.");
        }
    }

    internal void Bind(PcFact pc, Case mesh, ComputerSave save)
    {
        MainThread(); if (mesh == null || pc.Resources.Count == 0) return;
        var scan = Scan(pc, mesh, save);
        if (RestoreScrewPoses(pc, scan.Rows)) scan = Scan(pc, mesh, save);
        Check(pc, scan.Templates, scan.Locks); CheckProfile(pc, save);
        var rows = scan.Rows.ToDictionary(r => (r.Parent, r.Key));
        var dormant = Ignored(pc, scan.Locks);
        _bindings[pc.Id] = new(mesh, pc.Resources.Where(r => !dormant.Contains(r.Id)).ToDictionary(r => r.Id,
            r => (rows[(r.Parent, r.Binding)].Native, rows[(r.Parent, r.Binding)].OccupantMesh)));
    }

    private static bool RestoreScrewPoses(PcFact pc, IReadOnlyList<Row> rows)
    {
        // The manual and automatic refits can stop a tight screw at different rotations. A tight PCI lock
        // screw gets the agreed rotation, while an unexpected change in depth still fails the assembly check.
        var poses = pc.Resources.Where(r => r.ScrewReleased || r.Offset == 0 && r.Binding.StartsWith(PciLockScrewPrefix, StringComparison.Ordinal))
            .ToDictionary(r => (r.Parent, r.Binding));
        if (poses.Count == 0) return false;
        var changed = false;
        foreach (var row in rows)
            if (poses.TryGetValue((row.Parent, row.Key), out var fact) && (fact.ScrewReleased || fact.Offset == row.Offset) &&
                (fact.Rotation != row.Rotation || fact.Offset != row.Offset) && row.Native.TryCast<Screw>() is { } screw)
            {
                NativeCaseAccess.ShowScrewPose(screw, new(fact.Rotation, fact.Offset));
                changed = true;
            }
        return changed;
    }

    /// <summary>Resources on removed panels and old PCI lock screw bindings that the native game cannot match.</summary>
    private static HashSet<NetObjectId> Ignored(PcFact pc, HashSet<(NetObjectId, string)> locks)
    {
        var ignored = AssemblyResources.Dormant(pc);
        var byId = pc.Resources.ToDictionary(r => r.Id);
        foreach (var r in pc.Resources)
        {
            if (r.Kind == AssemblyResourceKind.Slot && r.IntegralPart != "" && locks.Contains((r.Parent, r.Binding)))
                foreach (var id in r.Carries)
                    if (byId.TryGetValue(id, out var c) && c.Kind == AssemblyResourceKind.Screw && !c.Binding.StartsWith(PciLockScrewPrefix, StringComparison.Ordinal))
                        ignored.Add(id);
        }
        return ignored;
    }

    private static bool BracketScrew(string name) => name.StartsWith("screwStandoff", StringComparison.OrdinalIgnoreCase);
    private const string PciLockScrewPrefix = "Screw:@pci-lock/";

    internal static string PciLockScrewBinding(string slot, ComponentPC panel, Screw screw)
    {
        if (screw == null || BracketScrew(screw.name) || !screw.transform.IsChildOf(panel.transform)) return null;
        var path = new Stack<string>();
        for (var node = screw.transform; node.Pointer != panel.transform.Pointer; node = node.parent)
        {
            // A generated bracket fastener can enter or leave this hierarchy and shift sibling indices.
            var sameName = 0;
            for (var i = 0; i < node.GetSiblingIndex(); i++)
                if (node.parent.GetChild(i).name == node.name) sameName++;
            path.Push(node.name + "[" + sameName + "]");
        }
        var component = Array.FindIndex(screw.gameObject.GetComponents<Screw>().ToArray(), s => s.Pointer == screw.Pointer);
        if (component < 0) return null;
        return PciLockScrewPrefix + slot + "/" + string.Join("/", path) + "#" + component;
    }

    internal void BindPanelScrews(PcFact pc, AssemblyResource slot, IReadOnlyList<ScrewWork> screws)
    {
        if (screws.All(s => NativeFor(pc.Id, s.Id) != null)) return;
        var panel = NativeFor(pc.Id, slot.Id)?.TryCast<Slot>()?.GetComponent();
        if (panel == null || panel.UIName != CasePartName.PCILock || !_bindings.TryGetValue(pc.Id, out var binding))
            throw new InvalidDataException("The PCI lock isn't bound on this game.");
        var native = new Dictionary<string, Screw>(StringComparer.Ordinal);
        foreach (var screw in panel.GetScrews())
            if (PciLockScrewBinding(slot.Binding, panel, screw) is { } key) native.Add(key, screw);
        var pending = new List<(AssemblyResource Fact, Screw Native)>();
        foreach (var screw in screws)
        {
            var fact = pc.Resources.Single(r => r.Id == screw.Id);
            if (!native.TryGetValue(fact.Binding, out var found) || found.GetIl2CppType().FullName != fact.NativeType || found.m_offset != fact.Offset)
                throw new InvalidDataException($"The PCI lock screw at {fact.Binding} differs on this game.");
            pending.Add((fact, found));
        }
        foreach (var (fact, screw) in pending)
        {
            if (screw.m_rotation != fact.Rotation) NativeCaseAccess.ShowScrewPose(screw, new(fact.Rotation, fact.Offset));
            binding.Resources[fact.Id] = (screw, 0);
        }
    }

    private static void Check(PcFact pc, IReadOnlyList<AssemblyTemplate> actual, HashSet<(NetObjectId, string)> locks)
    {
        // Resources on a removed panel stay in the model but are absent natively (4d case access).
        var dormant = Ignored(pc, locks);
        var live = pc.Resources.Where(r => !dormant.Contains(r.Id)).ToArray();
        if (live.Length != actual.Count)
        {
            // Name what differs, so a game run shows which resources a Career gesture added or left out.
            var shared = live.Select(r => (r.Parent, r.Binding)).ToHashSet();
            var native = actual.Select(r => (r.Parent, r.Binding)).ToHashSet();
            string Keys(IEnumerable<(NetObjectId Parent, string Binding)> keys) => string.Join(", ", keys.Take(24).Select(k => $"{k.Parent.Value}:{k.Binding}"));
            throw new InvalidDataException($"PC {pc.Id}: native assembly manifest changed ({actual.Count} native resources, {live.Length} shared; " +
                $"shared only [{Keys(shared.Except(native))}]; native only [{Keys(native.Except(shared))}]; {dormant.Count} on removed panels).");
        }
        var byKey = live.ToDictionary(r => (r.Parent, r.Binding));
        var ids = actual.Select(r => byKey.TryGetValue((r.Parent, r.Binding), out var known) ? known.Id : default).ToArray();
        IEnumerable<NetObjectId> Live(IEnumerable<NetObjectId> list) => list.Where(id => !dormant.Contains(id));
        bool Same(IEnumerable<NetObjectId> expected, IReadOnlyList<int> native) => Live(expected).SequenceEqual(native.Select(j => ids[j]).OrderBy(x => x.Value));
        // A slot's coupled list may hold dynamic pins that Scan leaves out, so a fresh scan can list fewer.
        bool Within(IEnumerable<NetObjectId> expected, IReadOnlyList<int> native) => native.Select(j => ids[j]).All(Live(expected).Contains);
        string List(IEnumerable<NetObjectId> list) => string.Join(",", list.Select(x => x.Value));
        string Natives(IReadOnlyList<int> rows) => string.Join(",", rows.Select(j => ids[j].IsNone ? "?" + actual[j].Binding : ids[j].Value.ToString()));
        for (var i = 0; i < actual.Count; i++)
        {
            var a = actual[i];
            if (!byKey.TryGetValue((a.Parent, a.Binding), out var expected))
                throw new InvalidDataException($"PC {pc.Id}: unconfirmed assembly state at {a.Binding} (not in the shared manifest).");
            var diff = new List<string>();
            if (expected.NativeType != a.NativeType || expected.Kind != a.Kind) diff.Add($"type {expected.NativeType}/{a.NativeType}");
            if (expected.Occupant != a.Occupant) diff.Add($"occupant {expected.Occupant.Value}/{a.Occupant.Value}");
            if (expected.Open != a.Open) diff.Add($"open {expected.Open}/{a.Open}");
            if (expected.Rotation != a.Rotation || expected.Offset != a.Offset) diff.Add($"rotation {expected.Rotation}:{expected.Offset}/{a.Rotation}:{a.Offset}");
            if (expected.IntegralPart != a.IntegralPart) diff.Add($"integral '{expected.IntegralPart}'/'{a.IntegralPart}'");
            var slotLinks = a.Kind == AssemblyResourceKind.Slot;
            // A slot's blockers (Slot.blockedBy) depend on how this game got there: the game's own install or panel
            // gesture adds blockers to neighbouring slots that the other game's replay and a fresh load don't (game run
            // p8l, the lower GPU slot). They only size edit claims, and the host's game checks every edit natively, so
            // they are not compared for slots (owner decision, November 2, 2026). Pins and screws are still compared.
            if (!slotLinks && !Same(expected.Dependencies, a.Guards))
                diff.Add($"guards [{List(Live(expected.Dependencies))}]/[{Natives(a.Guards)}]");
            if (!(Same(expected.Coupled, a.Coupled) || slotLinks && Within(expected.Coupled, a.Coupled)))
                diff.Add($"coupled [{List(Live(expected.Coupled))}]/[{Natives(a.Coupled)}]");
            if (!Same(expected.LoadCloses, a.LoadCloses)) diff.Add("load-closed latches");
            // A fitted panel's home and carried resources are prefab facts; a removed one is remembered by the model only.
            if (a.IntegralPart != "" && (expected.IntegralHome != a.IntegralHome || !Live(expected.Carries).SequenceEqual(a.Carries.Select(j => ids[j]).OrderBy(x => x.Value))))
                diff.Add($"panel home/carried [{List(expected.Carries)}]/[{Natives(a.Carries)}]");
            if (diff.Count > 0)
                throw new InvalidDataException($"PC {pc.Id}: unconfirmed assembly state at {a.Binding} (shared/native: {string.Join("; ", diff)}).");
        }
    }

    internal static PcBuildProfile CaptureProfile(PcFact pc, Case mesh, ComputerSave save)
    {
        var connectors = mesh.GetComponentsInChildren<PowerConnector>(true).Select(c => c.id)
            .Where(id => !string.IsNullOrEmpty(id)).Distinct(StringComparer.Ordinal).OrderBy(id => id, StringComparer.Ordinal).ToArray();
        return new(Signature(pc, save, connectors), connectors);
    }

    internal static void CheckProfile(PcFact pc, ComputerSave save)
    {
        if (pc.BuildProfile is { } profile && Signature(pc, save, profile.InternalConnectors) != profile.Signature)
        {
            var wires = save.cablesInstalled?.Take(20).Select(c =>
                $"{c.m_from}>{c.m_to} {c.m_desc}/{c.m_connectorType} fixed={c.m_isNonModularConnector} chosen={c.m_playerChoice} pins={c.m_pinMaterialIndices?.Length ?? -1}");
            throw new InvalidDataException($"PC {pc.Id}: unconfirmed orientation, case membership or internal cable connections (native cables [{string.Join(", ", wires ?? Array.Empty<string>())}]).");
        }
    }

    private const string GeneratedStandoff = "Standoff(Clone)";
    private static string StandoffBinding(int index) => $"Screw:@standoff[{index}]#0";
    private static NetObjectId MotherboardId(PcFact pc) => pc.Links.FirstOrDefault(link => link.Path == "motherboardID")?.Part ?? default;

    private static string Signature(PcFact pc, ComputerSave save, IReadOnlyList<string> internalConnectors)
    {
        var w = new NetDataWriter(); var graph = NativeObjectState.BindingParts(save, pc);
        foreach (var part in pc.Parts.OrderBy(p => p.Id.Value))
        {
            var path = pc.Links.First(l => l.Part == part.Id).Path;
            if (!graph.TryGetValue(path, out var native)) throw new InvalidDataException("Missing native assembly profile part.");
            part.Id.Write(w); w.Put(native.GetSlotOrientation()); w.Put(native.m_flipped);
        }
        void Flags(System.Collections.IEnumerable flags)
        {
            if (flags == null) { w.Put(-1); return; }
            var values = new List<bool>(); foreach (var value in flags) values.Add((bool)value);
            w.Put(values.Count); foreach (var value in values) w.Put(value);
        }
        // Case-panel presence (miscCaseSlots/optionalCaseSlots) is a shared resource fact since 4d; PCI covers stay here.
        Flags(save.casePciCovers);
        var bespoke = new List<string>(); if (save.m_bespokeCaseSlots != null) foreach (var name in save.m_bespokeCaseSlots) bespoke.Add(name);
        w.Put(bespoke.Count); foreach (var name in bespoke.OrderBy(n => n, StringComparer.Ordinal)) w.Put(name);
        var connectors = internalConnectors.ToHashSet(StringComparer.Ordinal);
        var cables = save.cablesInstalled == null ? Array.Empty<CableSave>() : save.cablesInstalled
            .Where(c => connectors.Contains(c.m_from) && connectors.Contains(c.m_to))
            .OrderBy(c => c.m_from, StringComparer.Ordinal).ThenBy(c => c.m_to, StringComparer.Ordinal).ThenBy(c => c.m_desc, StringComparer.Ordinal).ToArray();
        w.Put(cables.Length);
        foreach (var cable in cables)
        {
            w.Put(cable.m_from); w.Put(cable.m_to); w.Put(cable.m_desc); w.Put(cable.m_connectorType);
            w.Put(cable.m_isNonModularConnector); w.Put(cable.m_playerChoice);
            w.Put(cable.m_pinMaterialIndices?.Length ?? -1);
            if (cable.m_pinMaterialIndices != null) foreach (var index in cable.m_pinMaterialIndices) w.Put(index);
        }
        return Convert.ToHexString(SHA256.HashData(w.CopyData()));
    }

    private static (List<Row> Rows, IReadOnlyList<AssemblyTemplate> Templates, HashSet<(NetObjectId, string)> Locks) Scan(PcFact pc, Case mesh, ComputerSave save)
    {
        if (mesh == null || !mesh || save?.caseID == null) throw new InvalidDataException("A native prefab/record is missing.");
        var parts = NativeObjectState.BindingParts(save, pc);
        var identities = new Dictionary<long, NetObjectId>();
        foreach (var link in pc.Links)
            if (parts.TryGetValue(link.Path, out var part)) identities[part.Pointer.ToInt64()] = link.Part;
        var caseId = pc.Links.Single(l => l.Path == "caseID").Part;
        var caseSku = pc.Parts.Single(p => p.Id == caseId).Sku;
        var nativeSlots = mesh.GetComponentsInChildren<Slot>(true).ToArray();
        var componentSlots = new Dictionary<long, Slot>();
        foreach (var observed in nativeSlots)
        {
            var component = observed.GetComponent();
            if (component != null) componentSlots.TryAdd(component.Pointer.ToInt64(), observed);
        }
        Slot Origin(ComponentPC component) => component != null && componentSlots.TryGetValue(component.Pointer.ToInt64(), out var observed) ? observed : component?.Slot;
        string Integral(ComponentPC component)
        {
            if (component == null) return "";
            var part = component?.GetPartInstance(); var sku = part?.GetPartId();
            var origin = Origin(component);
            if ((part != null && identities.ContainsKey(part.Pointer.ToInt64())) || origin?.m_slotType == Slot.SlotType.BLOCKER_DUMMY) return "";
            if (origin?.m_slotType is Slot.SlotType.CASE_PART_REQUIRED or Slot.SlotType.CASE_PART_OPTIONAL or Slot.SlotType.PCI_COVER)
                return sku ?? "native:" + component.GetIl2CppType().FullName;
            if (sku == null) return "";
            if (sku.StartsWith(caseSku + "/", StringComparison.Ordinal)) return sku;
            // Default radiator fans can be generated from the parent rather than stored in FanId. Their
            // physical binding is the typed child slot under that radiator, not a guessed same-SKU record.
            var slot = origin;
            if (slot != null && slot.m_slotType == Slot.SlotType.CASE_COOLER)
                for (var p = slot.transform.parent; p != null && p.Pointer != mesh.transform.Pointer; p = p.parent)
                {
                    var owner = p.GetComponent<ComponentPC>();
                    if (owner == null) continue;
                    var nativePart = owner.GetPartInstance();
                    if (owner.GetComponent<Radiator>() != null && nativePart != null && identities.ContainsKey(nativePart.Pointer.ToInt64()) &&
                        owner.SubSlots != null && owner.SubSlots.Any(s => s != null && s.Pointer == slot.Pointer)) return sku;
                    break;
                }
            return "";
        }
        NetObjectId Part(ComponentPC component, bool strict = true)
        {
            if (component == null || Preview(component)) return default;
            var real = component.m_isProxy ? component.GetProxiedComponent() : component;
            var part = real?.GetPartInstance();
            if (part != null && identities.TryGetValue(part.Pointer.ToInt64(), out var id)) return id;
            if (Integral(component) != "") return default;
            // Native blocker dummies are not physical inventory parts. Other unmapped components are faults,
            // never rebound by SKU/path (that would adopt an unconfirmed replacement).
            if (Origin(component)?.m_slotType == Slot.SlotType.BLOCKER_DUMMY || !strict) return default;
            throw new InvalidDataException($"PC {pc.Id}: a native component is not in the accepted part graph ({component.name}, slot {Origin(component)?.m_slotType}, SKU {part?.GetPartId()}).");
        }
        (NetObjectId Id, Transform Root) Owner(Transform node)
        {
            for (var p = node.parent; p != null && p.Pointer != mesh.transform.Pointer; p = p.parent)
            {
                var c = p.GetComponent<ComponentPC>();
                if (c != null && !Preview(c)) { var id = Part(c, strict: false); if (!id.IsNone) return (id, c.transform); }
            }
            return (caseId, mesh.transform);
        }
        // A refitted panel is a new object named after its part prefab (C4d07: 'Lid_Left' at load, 'Case_MSI_6' after a
        // refit). Paths inside a fitted case panel use one fixed token, so what it carries keeps its identity.
        var panels = new HashSet<IntPtr>();
        foreach (var observed in nativeSlots)
        {
            var fitted = observed.GetComponent();
            if (fitted != null && !Preview(fitted) && observed.m_slotType is Slot.SlotType.CASE_PART_REQUIRED or Slot.SlotType.CASE_PART_OPTIONAL && Integral(fitted) != "")
                panels.Add(fitted.transform.Pointer);
        }
        // Bracket screws can be missing or reparented under the lock depending on how the PC was built or loaded.
        // A lock's own screws enter the manifest on first shared removal, so existing worlds bind as before.
        var locks = new HashSet<IntPtr>();
        foreach (var observed in nativeSlots)
        {
            var fitted = observed.GetComponent();
            if (fitted != null && panels.Contains(fitted.transform.Pointer) && fitted.UIName == CasePartName.PCILock) locks.Add(fitted.transform.Pointer);
        }
        var unshared = new HashSet<IntPtr>();
        var rows = new List<Row>();
        var nativeScrews = mesh.GetComponentsInChildren<Screw>(true);
        var boardId = MotherboardId(pc);
        // The game's install and load paths parent these clones differently. Order the installed mounts in
        // motherboard space, quantized to a tenth of a millimetre to avoid ties caused by transform rounding.
        var standoffs = nativeScrews.Where(s => s.m_isStandOff && s.name == GeneratedStandoff)
            .Select(s => (Screw: s, Owner: Owner(s.transform))).Where(s => s.Owner.Id == boardId)
            .Select(s => (s.Screw.Pointer, Position: s.Owner.Root.InverseTransformPoint(s.Screw.transform.position)))
            .OrderBy(s => Mathf.RoundToInt(s.Position.x * 10000)).ThenBy(s => Mathf.RoundToInt(s.Position.y * 10000))
            .ThenBy(s => Mathf.RoundToInt(s.Position.z * 10000))
            .Select((s, index) => (s.Pointer, Key: StandoffBinding(index))).ToDictionary(s => s.Pointer, s => s.Key);
        void Add(Component native, AssemblyResourceKind kind, NetObjectId occupant, long occupantMesh, bool open = false,
            float rotation = 0, float offset = 0, string binding = null, NetObjectId? parent = null)
        {
            var owner = Owner(native.transform);
            var indices = kind == AssemblyResourceKind.Slot ? native.gameObject.GetComponents<Slot>().Select(c => c.Pointer).ToArray()
                : kind == AssemblyResourceKind.Screw ? native.gameObject.GetComponents<Screw>().Select(c => c.Pointer).ToArray()
                : native.gameObject.GetComponents<CPin>().Select(c => c.Pointer).ToArray();
            if (binding == null && !standoffs.TryGetValue(native.Pointer, out binding))
                binding = kind + ":" + RelativePath(native.transform, owner.Root, panels) + "#" + Array.IndexOf(indices, native.Pointer);
            rows.Add(new(native, owner.Root, parent ?? owner.Id, binding, kind, occupant, occupantMesh, open, rotation, offset));
        }
        foreach (var slot in nativeSlots)
        {
            var c = slot.GetComponent();
            if (Preview(c)) throw new InvalidDataException("A component preview is still present.");
            Add(slot, AssemblyResourceKind.Slot, Part(c), c == null ? 0 : c.Pointer.ToInt64());
            rows[^1].IntegralPart = Integral(c);
            if (rows[^1].IntegralPart != "" && slot.m_slotType is Slot.SlotType.CASE_PART_REQUIRED or Slot.SlotType.CASE_PART_OPTIONAL) rows[^1].Panel = c;
        }
        foreach (var pin in mesh.GetComponentsInChildren<CPin>(true))
        {
            if (pin.IsAnimating()) throw new InvalidDataException("A latch/socket is still animating.");
            Add(pin, pin.TryCast<AM3Slot>() != null || pin.TryCast<LGASlot>() != null ? AssemblyResourceKind.Socket : AssemblyResourceKind.Pin, default, 0, pin.IsOpen());
        }
        var lockRows = rows.Where(r => r.Panel != null && locks.Contains(r.Panel.transform.Pointer)).ToArray();
        var sharedLockScrews = pc.Resources.Where(r => r.Binding.StartsWith(PciLockScrewPrefix, StringComparison.Ordinal))
            .Select(r => (r.Parent, r.Binding)).ToHashSet();
        foreach (var screw in nativeScrews)
        {
            if (BracketScrew(screw.name)) { unshared.Add(screw.Pointer); continue; }
            var pciLock = lockRows.FirstOrDefault(r => screw.transform.IsChildOf(r.Panel.transform));
            var key = pciLock == null || sharedLockScrews.Count == 0 ? null : PciLockScrewBinding(pciLock.Key, pciLock.Panel, screw);
            if (pciLock != null && !sharedLockScrews.Contains((pciLock.Parent, key))) { unshared.Add(screw.Pointer); continue; }
            Add(screw, AssemblyResourceKind.Screw, default, 0, rotation: screw.m_rotation, offset: screw.m_offset, binding: key, parent: pciLock?.Parent);
        }
        rows = rows.OrderBy(r => r.Parent.Value).ThenBy(r => r.Key, StringComparer.Ordinal).ToList();
        var indicesByPointer = rows.Select((r, i) => (r.Native.Pointer, Index: i)).ToDictionary(r => r.Pointer, r => r.Index);
        var ramGroups = mesh.GetComponentsInChildren<RAMSlot>(true).Where(ram => ram.ramSlot != null).ToLookup(ram => ram.ramSlot.Pointer);
        int[] Resolve(IEnumerable<Component> references, int self)
        {
            var found = new HashSet<int>();
            void AddReference(Component c)
            {
                if (c == null) return;
                var ram = c.TryCast<RAMSlot>();
                if (ram != null)
                {
                    AddReference(ram.ramSlot);
                    if (ram.pins != null) foreach (var pin in ram.pins) AddReference(pin);
                    return;
                }
                if (unshared.Contains(c.Pointer)) return;
                if (!indicesByPointer.TryGetValue(c.Pointer, out var index))
                    throw new InvalidDataException($"Blocker {c.GetIl2CppType().FullName} '{c.name}' is outside this PC's resource manifest.");
                if (index != self) found.Add(index);
            }
            foreach (var c in references) AddReference(c);
            return found.OrderBy(i => i).ToArray();
        }
        var templates = rows.Select((r, i) =>
        {
            var guards = new List<Component>(); var coupled = new List<Component>(); var loadCloses = new List<Component>();
            var slot = r.Native.TryCast<Slot>(); var pin = r.Native.TryCast<Pin>(); var screw = r.Native.TryCast<Screw>();
            if (slot != null)
            {
                if (slot.blockedBy != null) foreach (var c in slot.blockedBy) guards.Add(c);
                // m_dynamicBlockedBy / m_dynamicComponentCollidesWith are live caches the game fills only once someone
                // works on that PC on that game (C4d06: an empty list at capture, the water block after work mode).
                // They are not shared structure; live blockers are checked by the host's game when an edit is validated.
                if (slot.closePins != null) coupled.AddRange(slot.closePins.Select(c => (Component)c));
                if (slot.mustBeOpenPins != null) guards.AddRange(slot.mustBeOpenPins.Select(c => (Component)c));
                var component = slot.GetComponent();
                // DynamicClosePins / DynamicMustBeOpenPins are live caches too: an install fills them (Slot.AddToSlot*)
                // and a removal leaves them filled, while a freshly loaded slot only has what its parts set again (game
                // runs p8h/p8j: a removed GPU made the world unloadable, a refitted panel made it go out of sync). They
                // depend on what happened on that game, so they are not shared structure either (0.21).
                if (slot.fillSlots != null) coupled.AddRange(slot.fillSlots.Select(c => (Component)c));
                // 4b N3: the native load closes these clips while the slot holds a stick.
                foreach (var ram in ramGroups[slot.Pointer])
                    if (ram.pins != null) foreach (var clip in ram.pins) { coupled.Add(clip); loadCloses.Add(clip); }
                if (component != null && !Preview(component))
                    foreach (var attached in component.GetScrews()) coupled.Add(attached);
            }
            if (pin != null)
            {
                if (pin.blockedBy != null) guards.AddRange(pin.blockedBy.Select(c => (Component)c));
                if (pin.childPins != null) coupled.AddRange(pin.childPins.Select(c => (Component)c));
            }
            if (screw?.m_requiresStandOff != null)
            {
                // This field normally references the shared Standoff prefab asset, not one of its live
                // clones. Standoffs are automatic in the board edit; guard the parent's actual instances.
                if (indicesByPointer.ContainsKey(screw.m_requiresStandOff.Pointer)) coupled.Add(screw.m_requiresStandOff);
                else coupled.AddRange(rows.Where(x => x.Parent == r.Parent && x.Native.TryCast<Screw>()?.m_isStandOff == true).Select(x => x.Native));
            }
            // Case blockers stand for the root's physical part. Their whole-PC eligibility is checked by the
            // adapter; there is no separate case CBlocker resource to confuse with its installed descendants.
            guards.RemoveAll(g => g != null && g.TryCast<Case>() != null);
            return new AssemblyTemplate(r.Parent, r.Key, r.Native.GetIl2CppType().FullName, r.Kind, r.Occupant, r.Open, r.Rotation, r.Offset,
                Resolve(guards, i), Resolve(coupled, i))
            {
                IntegralPart = r.IntegralPart, LoadCloses = Resolve(loadCloses, i),
                IntegralHome = r.Panel != null ? r.IntegralPart : "",
                Carries = r.Panel == null ? Array.Empty<int>() : rows.Select((x, j) => (x, j))
                    .Where(x => x.j != i && x.x.Native.transform.IsChildOf(r.Panel.transform)).Select(x => x.j).ToArray(),
            };
        }).ToArray();
        var lockSlots = lockRows.Select(r => (r.Parent, r.Key)).ToHashSet();
        return (rows, templates, lockSlots);
    }

    private static string RelativePath(Transform node, Transform root, HashSet<IntPtr> panels = null)
    {
        var rows = new List<string>();
        for (var t = node; t != null && t.Pointer != root.Pointer; t = t.parent)
            rows.Add(panels != null && panels.Contains(t.Pointer) ? "@panel" : t.name + "[" + t.GetSiblingIndex() + "]");
        rows.Reverse(); return rows.Count == 0 ? "." : string.Join("/", rows);
    }

    [HarmonyPatch(typeof(Slot), nameof(Slot.InstantiatePreloadedPart))]
    internal static class PreviewTrace
    {
        private static void Prefix(bool Placeholder, out bool __state) { __state = Placeholder || _previewDepth > 0; if (__state) _previewDepth++; }
        private static void Postfix(ComponentPC __result, bool __state)
        { if (__state && __result != null) Previews[__result.Pointer.ToInt64()] = __result; }
        private static void Finalizer(bool __state) { if (__state) _previewDepth--; }
    }

    /// <summary>A motherboard numbers its USB ports once, in <c>Awake</c>, from every USB slot under its hierarchy root.
    /// Installing one over its own preview (or reloading a PC over its old mesh) destroys the old object only at frame
    /// end, so the new board lists the dying board's ports first. The save's <c>usbSlots</c> index then differs from the
    /// other game's, and the game's own loader drops the drive. Keep only this board's and its case's ports.</summary>
    [HarmonyPatch(typeof(Motherboard), "Awake")]
    internal static class UsbSlotList
    {
        private static void Postfix(Motherboard __instance)
        {
            if (CoopController.Instance is not { } coop || coop.Session.Role == Role.None) return;
            try
            {
                var slots = __instance.cachedUSBSlots?.ToArray();
                if (slots == null || slots.Length == 0) return;
                var mesh = __instance.caseInstalledIn;
                var others = __instance.transform.root.GetComponentsInChildren<Motherboard>(true)
                    .Where(b => b != null && b.Pointer != __instance.Pointer).ToArray();
                var own = slots.Where(s => s != null && (mesh == null || s.transform.IsChildOf(mesh.transform)) &&
                    !others.Any(b => s.transform.IsChildOf(b.transform))).ToArray();
                if (own.Length == slots.Length) return;
                __instance.cachedUSBSlots = own;
                Plugin.Logger.LogInfo($"[assembly] motherboard {__instance.name}: dropped {slots.Length - own.Length} USB port(s) of another object; {own.Length} left.");
            }
            catch (Exception e) { Plugin.Logger.LogError($"[assembly] a motherboard's USB ports could not be checked: {e}"); }
        }
    }
}
