using PCBS2Coop.Network;
using UnityEngine;

namespace PCBS2Coop;

internal sealed partial class NativeCaseAccess
{
    private OperationId? _screwInputPending, _resolvingScrews, _failedScrewResolution;
    private float _nextScrewTurn;
    private NetObjectId _oneClickScrew;

    public IReadOnlyList<ScrewTravel> GetScrewTravel(PcFact pc, AssemblyResource fact)
    {
        var slot = _coop.Objects.Assembly.NativeFor(pc.Id, fact.Id)?.TryCast<Slot>();
        var component = slot?.GetComponent();
        if (component == null) return Array.Empty<ScrewTravel>();
        var pciLock = component.UIName == CasePartName.PCILock;
        var screws = component.GetScrews();
        if (screws == null || screws.Count is < 1 or > CasePanelWorld.MaxSharedScrews) return Array.Empty<ScrewTravel>();
        var rows = new List<ScrewTravel>(screws.Count);
        foreach (var screw in screws)
        {
            var binding = pciLock ? NativeAssembly.PciLockScrewBinding(fact.Binding, component, screw) : null;
            if (pciLock && binding == null) continue;
            if (screw == null || screw.m_isStandOff || screw.m_requiresStandOff != null || screw.m_ForWaterCooling ||
                !float.IsFinite(screw.m_uninstallDist) || screw.m_uninstallDist is <= 0 or > .2f ||
                !float.IsFinite(screw.m_offset) || screw.m_offset > screw.m_uninstallDist || !float.IsFinite(screw.m_rotation))
                return Array.Empty<ScrewTravel>();
            var (_, id) = _coop.Objects.Assembly.Find(screw);
            if (id.IsNone && binding != null)
            {
                if (screw.m_offset != 0 || rows.Any(r => r.Binding?.Key == binding)) return Array.Empty<ScrewTravel>();
                rows.Add(new(default, screw.m_uninstallDist)
                {
                    Binding = new(binding, screw.GetIl2CppType().FullName, new(0, 0))
                });
                continue;
            }
            if (!fact.Carries.Contains(id) || rows.Any(r => r.Id == id)) return Array.Empty<ScrewTravel>();
            var resource = pc.Resources.Single(r => r.Id == id);
            if (resource.Offset > screw.m_uninstallDist || (resource.ScrewReleased && resource.Offset != screw.m_uninstallDist))
                return Array.Empty<ScrewTravel>();
            rows.Add(new(id, screw.m_uninstallDist));
        }
        if (_coop.Session.GuestState != GuestState.InWorld && !pc.Resources.Any(r => r.ScrewReleased && rows.Any(s => s.Id == r.Id)))
            return Array.Empty<ScrewTravel>();
        return rows;
    }

    public void ScrewWorkStarted(PanelScrewWork work)
    {
        try
        {
            var pc = _coop.Objects.Model.Pcs.Single(p => p.Id == work.Pc);
            _coop.Objects.Assembly.BindPanelScrews(pc, pc.Resources.Single(r => r.Id == work.Slot), work.Screws);
        }
        catch (Exception e)
        {
            _coop.ProjectionFailed($"Could not bind the screws on panel {work.Slot}", e);
            return;
        }
        Plugin.Logger.LogInfo($"[panels] shared screws on PC {work.Pc}, panel {work.Slot}: {work.Screws.Count}.");
        if (_coop.Activity.Get(_world.Local)?.WorkingPc == work.Pc)
            _coop.Notice("Aim at a panel screw and hold the action button. The other player can turn a different screw.");
    }

    public void ScrewMoved(NetObjectId pc, NetObjectId id, ScrewPose pose)
    {
        try
        {
            var screw = _coop.Objects.Assembly.NativeFor(pc, id)?.TryCast<Screw>();
            if (screw == null) throw new InvalidDataException($"Screw {id} on PC {pc} is unbound.");
            ShowScrewPose(screw, pose);
        }
        catch (Exception e) { _coop.ProjectionFailed($"Could not show screw {id} on PC {pc}", e); }
    }

    public bool ShowsLooseScrews(PanelScrewWork work)
    {
        foreach (var screw in work.Screws)
        {
            var native = _coop.Objects.Assembly.NativeFor(work.Pc, screw.Id)?.TryCast<Screw>();
            var pose = screw.Pose;
            if (native == null || native.m_offset != pose.Offset || native.m_rotation != pose.Rotation) return false;
        }
        return true;
    }

    /// <summary>Absolute pose from the native screw's home and axis. Applying twice leaves the same pose.</summary>
    internal static void ShowScrewPose(Screw screw, ScrewPose pose)
    {
        var t = screw.transform;
        t.Rotate(Vector3.up, pose.Rotation - screw.m_rotation, Space.Self);
        screw.m_rotation = pose.Rotation;
        screw.m_offset = pose.Offset;
        var home = t.parent != null ? t.parent.TransformPoint(screw.m_homePos) : screw.m_homePos;
        t.position = home + t.up * (pose.Offset * t.lossyScale.y);
        if (screw.m_hideWhenRemoved) screw.gameObject.SetActive(pose.Offset < screw.m_uninstallDist);
    }

    public void ScrewWorkEnded(PanelScrewWork work, bool remove)
    {
        _oneClickScrew = default;
        if (_outlinedScrewWork == work) ClearScrewOutlines();
        if (!remove) return;
        try
        {
            var slot = _coop.Objects.Assembly.NativeFor(work.Pc, work.Slot)?.TryCast<Slot>();
            if (slot == null) throw new InvalidDataException("The panel slot is unbound.");
            if (slot.GetComponent()?.UIName == CasePartName.PCILock)
            {
                // The native removal owns generated bracket-screw and blocker cleanup on each game.
                var description = $"removal of PCI lock {work.Slot} on PC {work.Pc} after shared screw work";
                ShowNative(work.Pc, slot, true, "", description);
                _finishing.Add(new Finishing { Pc = work.Pc, SlotId = work.Slot, Slot = slot, Remove = true, Started = Time.realtimeSinceStartup });
                Plugin.Logger.LogInfo($"[panels] {description}.");
                return;
            }
            NativeProjection.Run(() => RemoveDirect(slot));
            _coop.Objects.Assembly.RequestRebind(work.Pc);
            Plugin.Logger.LogInfo($"[panels] removed panel {work.Slot} on PC {work.Pc} after all shared screws were loose.");
        }
        catch (Exception e) { _coop.ProjectionFailed($"Could not remove panel {work.Slot} on PC {work.Pc}", e); }
    }

    private void ResetScrewInput()
    {
        ClearScrewOutlines();
        _screwInputPending = _resolvingScrews = _failedScrewResolution = null;
        _nextScrewTurn = 0;
        _oneClickScrew = default;
    }

    private void UpdateScrews()
    {
        if (!Active || Handler.ScrewPreparations.Count == 0) return;
        try
        {
            if (_world.IsAuthority)
                foreach (var ready in Handler.ScrewPreparations.Where(w => w.Ready).ToArray())
                {
                    _resolvingScrews = ready.Token;
                    try { _world.Submit(CommandTypes.CasePanel, CasePanelWorld.Resolve(ready.Token, _failedScrewResolution != ready.Token), out _); }
                    finally { _resolvingScrews = null; }
                }
            if (_screwInputPending != null || Time.realtimeSinceStartup < _nextScrewTurn) return;
            var actor = _coop.Activity.Get(_world.Local);
            if (actor == null) return;
            var work = Handler.ScrewPreparations.FirstOrDefault(w => w.Pc == actor.WorkingPc);
            if (work == null || (actor.Pending != null && actor.Pending.Token != work.Token)) return;
            var held = work.Screws.FirstOrDefault(s => s.HeldBy(actor));
            var auto = work.Token.Actor == _world.Local && CareerStatus.Get()?.IsUpgradeActive("AutoBuild") == true;
            var controller = GameController.Get();
            ScrewWork target = null;
            if (controller != null && !controller.GetPaused() &&
                controller.GetCurrentState()?.TryCast<WorkingOnComputerState>() is { } native &&
                actor.WorkingPc == _coop.Objects.IdOf(native.Case))
                target = auto ? held ?? work.Screws.FirstOrDefault(s => s.CanTurn(actor)) : SelectManualScrew(work, actor, native);

            if (held != null && held != target)
            {
                _oneClickScrew = default;
                SubmitScrewInput(CasePanelWorld.ReleaseTurn(actor.Epoch, work.Token, held.Id));
                return;
            }
            if (target == null) return;
            const float interval = .06f;
            _nextScrewTurn = Time.realtimeSinceStartup + interval;
            SubmitScrewInput(CasePanelWorld.Turn(actor.Epoch, work.Token, target.Id, auto ? ScrewWork.MaxStep : interval));
        }
        catch (Exception e)
        {
            _nextScrewTurn = Time.realtimeSinceStartup + 1f;
            _coop.ProjectionFailed("Could not advance shared panel screw work", e);
        }
    }

    private void SubmitScrewInput(byte[] payload)
    {
        if (_world.Submit(CommandTypes.CasePanel, payload, out var op) && !_world.IsAuthority) _screwInputPending = op;
    }

    private ScrewWork SelectManualScrew(PanelScrewWork work, ActorActivity actor, WorkingOnComputerState state)
    {
        var continuing = work.Screws.FirstOrDefault(s => s.Id == _oneClickScrew && s.CanTurn(actor));
        if (continuing != null) return continuing;
        _oneClickScrew = default;
        if (PCBSInput.m_action?.IsHeld() != true) return null;
        var nearest = AimedScrew(work, state);
        if (nearest == null || !nearest.CanTurn(actor)) return null;
        if (CareerStatus.Get()?.IsUpgradeActive("ScrewUpgrade") == true) _oneClickScrew = nearest.Id;
        return nearest;
    }

    private ScrewWork AimedScrew(PanelScrewWork work, WorkingOnComputerState state)
    {
        if (state.m_camera == null) return null;
        var cursor = InputModule.GetLocalCursorPos();
        var ray = state.m_camera.ScreenPointToRay(new Vector3(cursor.x, cursor.y, 0));
        ScrewWork nearest = null;
        var depth = float.PositiveInfinity;
        foreach (var screw in work.Screws)
        {
            if (screw.Done) continue;
            var native = _coop.Objects.Assembly.NativeFor(work.Pc, screw.Id)?.TryCast<Screw>();
            if (native == null) continue;
            var point = native.transform.position;
            var distance = Vector3.Dot(point - ray.origin, ray.direction);
            if (distance <= 0 || distance >= depth || !UnityExt.TestSphere(ray, point, .018f)) continue;
            depth = distance;
            nearest = screw;
        }
        return nearest;
    }
}
