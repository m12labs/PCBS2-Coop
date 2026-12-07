using cakeslice;
using PCBS2Coop.Network;

namespace PCBS2Coop;

internal sealed partial class NativeCaseAccess
{
    private PanelScrewWork _outlinedScrewWork;
    private bool _screwOutlineFailed;

    // Run after the workbench's own selection update, using the same target as shared screw input.
    internal void UpdateScrewOutlines()
    {
        if (_screwOutlineFailed || (_outlinedScrewWork == null && Handler.ScrewPreparations.Count == 0)) return;
        try
        {
            var controller = GameController.Get();
            var state = controller?.GetCurrentState()?.TryCast<WorkingOnComputerState>();
            var actor = _coop.Activity.Get(_world.Local);
            var work = CoopRunner.InWorkshop && Active && controller?.GetPaused() == false && state != null &&
                actor != null && actor.WorkingPc == _coop.Objects.IdOf(state.Case)
                ? Handler.ScrewPreparations.FirstOrDefault(w => w.Pc == actor.WorkingPc) : null;
            if (_outlinedScrewWork != work) ClearScrewOutlines();
            if (work == null) return;
            _outlinedScrewWork = work;

            var slot = _coop.Objects.Assembly.NativeFor(work.Pc, work.Slot)?.TryCast<Slot>();
            var panel = slot?.GetComponent();
            if (panel != null) panel.SetOutline(false, CustomOutline.OFF, false);

            var aimed = AimedScrew(work, state);
            foreach (var screw in work.Screws)
            {
                var colour = screw.Done ? CustomOutline.OFF :
                    screw == aimed && screw.CanTurn(actor) ? CustomOutline.REMOVABLE : CustomOutline.NOT_REMOVABLE;
                SetScrewOutline(work.Pc, screw.Id, colour);
            }
        }
        catch (Exception e)
        {
            _screwOutlineFailed = true;
            ClearScrewOutlines();
            Plugin.Logger.LogWarning("[panels] Could not show shared screw outlines: " + e.Message);
        }
    }

    private void ClearScrewOutlines()
    {
        var work = _outlinedScrewWork;
        _outlinedScrewWork = null;
        if (work == null) return;
        try
        {
            foreach (var screw in work.Screws) SetScrewOutline(work.Pc, screw.Id, CustomOutline.OFF);
        }
        catch (Exception e) { Plugin.Logger.LogWarning("[panels] Could not clear shared screw outlines: " + e.Message); }
    }

    private void SetScrewOutline(NetObjectId pc, NetObjectId id, int colour)
    {
        var screw = _coop.Objects.Assembly.NativeFor(pc, id)?.TryCast<Screw>();
        if (screw != null && screw.m_outline != null) screw.SetOutline(colour);
    }
}
