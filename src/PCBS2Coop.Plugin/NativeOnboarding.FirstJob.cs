using HarmonyLib;

namespace PCBS2Coop;

/// <summary>
/// The first virus job's tutorial on a monitor. Its steps use objects an earlier step remembered: the workstation, the virus
/// scanner, the e-mail app. A game that followed the other player past that step never remembered them, so "collect your
/// pay" failed in every frame, hundreds of times (game run, December 1, 2026), and the rest of that monitor's frame was
/// skipped with it. They are found again here, and a step whose window isn't open waits for it.
/// </summary>
internal sealed partial class NativeOnboarding
{
    private const int OpenAppStep = 7, RunScanStep = 8, ClearVirusStep = 9, HandInStep = 13, SelectEmailStep = 14, CollectStep = 15; // FirstDayActionsEnum

    /// <summary>Whether the step has what it needs on this monitor.</summary>
    private static bool HasItsObjects(FirstDayProgressionOnboardings tutorial, LookingAtMonitorState monitor)
    {
        var step = (int)tutorial.firstDayProgression;
        if (step is OpenAppStep or RunScanStep or ClearVirusStep)
        {
            if (tutorial.m_workStation == null) tutorial.m_workStation = monitor.m_ws;
            if (tutorial.m_workStation?.m_virtualComputer == null) return false;
            if (step == OpenAppStep || tutorial.m_virusScanApp != null) return true;
            tutorial.m_virusScanApp = tutorial.m_workStation.m_virtualComputer.GetComponentInChildren<VirusScanApp>();
            tutorial.addedListener = false;
            return tutorial.m_virusScanApp != null;
        }
        if (step is not (HandInStep or SelectEmailStep or CollectStep)) return true;
        // Unity's null: also an e-mail window that was closed.
        if (tutorial.emailApp == null) { tutorial.emailApp = null; tutorial.currentPane = null; }
        if (step == HandInStep || tutorial.emailApp != null) return true;
        var screen = monitor.m_ws?.m_virtualComputer;
        var app = screen == null ? null : screen.GetComponentInChildren<EmailApp>();
        if (app == null || app.m_pane == null) return false;
        tutorial.emailApp = app;
        return true;
    }

    [HarmonyPatch(typeof(FirstDayProgressionOnboardings), nameof(FirstDayProgressionOnboardings.LookingAtMonitorTickState))]
    internal static class FirstJobTick
    {
        private static bool Prefix(FirstDayProgressionOnboardings __instance, LookingAtMonitorState __2)
        {
            if (!NoLocks || __2 == null) return true;
            try { return HasItsObjects(__instance, __2); }
            catch (Exception e)
            {
                if (GuideWarned.Add("!firstjob")) Plugin.Logger.LogWarning("[tutorial] the first job's step could not be checked: " + e.Message);
                return true;
            }
        }

        /// <summary>A failing step must not stop the monitor's own frame.</summary>
        private static Exception Finalizer(Exception __exception, FirstDayProgressionOnboardings __instance)
        {
            if (__exception == null || !NoLocks) return __exception;
            var step = (int)__instance.firstDayProgression;
            if (GuideWarned.Add("!firstjob" + step)) Plugin.Logger.LogWarning($"[tutorial] the first job's step {step} failed on this monitor: {__exception.Message}");
            return null;
        }
    }
}
