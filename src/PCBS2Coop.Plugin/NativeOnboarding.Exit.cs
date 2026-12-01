using HarmonyLib;
using PCBS2Coop.Network;

namespace PCBS2Coop;

/// <summary>
/// Leaving a screen during a tutorial. Each tutorial allows the exit button on the steps where its player should leave
/// (<c>JobTutorialHintUi.AllowExitButton</c>, 0x7D0AB0, read by the button, the Escape key and the controller). A game
/// that follows the other player can be in a screen that step doesn't expect: when one player left the workbench, the
/// other's tutorial went on to "pick up the PC" while still in work mode, where that step allows no exit. They were stuck,
/// and their hold on the PC refused every pickup (game run, November 30, 2026). On a step this game followed, the exit is
/// always allowed.
/// </summary>
internal sealed partial class NativeOnboarding
{
    private const int PlaceUnderDeskStep = 17; // NewStartEnum, after EXIT_WORKBENCH
    private bool _mayLeave;
    private int _walkingSamples;

    private static bool InScreen
    {
        get { var state = GameController.Get()?.GetCurrentState(); return state != null && state.TryCast<WalkingState>() == null; }
    }

    private static void ShowExitButton()
    {
        var state = GameController.Get()?.GetCurrentState();
        if (state == null || state.TryCast<WalkingState>() != null || !state.ShowExitButton()) return;
        var ui = CommonUI.s_instance;
        if (ui != null) ui.ToggleExitButton(true);
    }

    /// <summary>Whether a tutorial step here is one this game followed. Guides of PC steps whose player left the screen
    /// are ended too: they would wait for a screen that is gone and block the guide of the next visit.</summary>
    private void UpdateExit()
    {
        var was = _mayLeave;
        _mayLeave = Read().Any(x => x.Fact.State == 1 && _followed.TryGetValue(x.Fact.Type, out var f) && f.To == x.Fact.Progress);
        if (_mayLeave && !was) ShowExitButton();
        if (InScreen) { _walkingSamples = 0; return; }
        if (++_walkingSamples != 2) return;
        foreach (var guide in RunningGuides())
            if (guide.Name is not ("ExitState" or "PowerPCAndEnterMonitor")) StopGuide(guide, "this player left the screen");
    }

    /// <summary>The workbench's cable connectors are off while the first tutorial's PC is worked on; the player who
    /// leaves it gets them back (<c>OnExitWorkingOnComputerState</c>, 0x834400). So does a game that follows past it.</summary>
    private static void RestoreConnectors(BaseOnboardingClass tutorial, OnboardingFact was, OnboardingFact now)
    {
        if (was.Progress >= PlaceUnderDeskStep || now.Progress < PlaceUnderDeskStep) return;
        var connectors = tutorial.TryCast<NewStartOnboarding>()?.workstation?.m_connectors;
        if (connectors == null) return;
        foreach (var connector in connectors) if (connector != null) connector.enabled = true;
    }

    [HarmonyPatch(typeof(JobTutorialHintUi), nameof(JobTutorialHintUi.AllowExitButton))]
    internal static class ExitHook
    {
        private static void Postfix(ref bool __result)
        {
            if (__result || JobTutorialHintUi.blockStateExit) return;
            var onboarding = CoopController.Instance?.Onboarding;
            if (onboarding == null || !onboarding.Active || !InScreen) return;
            // A monitor can always be left: its tutorial goes back to opening the program when the player returns.
            if (onboarding._mayLeave || GameController.Get()?.GetCurrentState()?.TryCast<LookingAtMonitorState>() != null) __result = true;
        }
    }
}
