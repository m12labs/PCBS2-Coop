using HarmonyLib;
using PCBS2Coop.Network;
using UnityEngine;
using UnityEngine.UI;

namespace PCBS2Coop;

/// <summary>
/// Tutorials on the PC's screen. A tutorial step locks the desktop down to the one control it wants clicked (icons, task
/// bar, the window, every control of the e-mail app) and the next step unlocks the next one. Each game does that for
/// itself, in its own screen code. A game that followed the other player past a step kept the old step's lock: no e-mail,
/// tab or icon could be clicked any more, while the same clicks worked on the other game, so the mirrored screens went
/// apart (game run, November 30, 2026). In co-op the tutorials guide without locking: their pointers and texts stay, every
/// control stays usable, and a monitor can always be left.
/// </summary>
internal sealed partial class NativeOnboarding
{
    private const int OpenEmailStep = 19, AcceptPaintStep = 22, GoToVirusScanStep = 25; // NewStartEnum
    private const float ReleaseEvery = 0.25f;
    private static bool s_monitorTick;
    private static float s_nextRelease;

    private static bool NoLocks => NativePcLifecycle.InCoopWorkshop;

    /// <summary>After a load with the e-mail app closed the game goes back to "open the e-mail app" and remembers the step
    /// to return to. Steps 22 and 25 need an e-mail that is open, which it isn't then: return to selecting it.</summary>
    private static int ReturnStep(int step) => step is AcceptPaintStep or GoToVirusScanStep ? step - 1 : step;

    /// <summary>Both games return to the same step: the one that went back first did it in its own screen code.</summary>
    private static void FollowReturn(BaseOnboardingClass tutorial, OnboardingFact was, OnboardingFact now)
    {
        if (now.Progress != OpenEmailStep || was.Progress <= OpenEmailStep || was.Progress > GoToVirusScanStep) return;
        if (tutorial.TryCast<NewStartOnboarding>() is { } start) start.stateWhenReloaded = (PCBS2.Onboarding.Enums.NewStartEnum)ReturnStep(was.Progress);
    }

    private static bool EmailOpen()
    {
        foreach (var app in UnityEngine.Object.FindObjectsOfType<EmailApp>())
            if (app != null && !app.m_isTablet) return true;
        return false;
    }

    /// <summary>The first tutorial locks every control of the e-mail app once (<c>StoreStateAndDisableType</c>, shared
    /// generic code that can't be hooked) and the task bar's button.</summary>
    private static void Release(NewStartOnboarding start)
    {
        var now = Time.realtimeSinceStartup;
        if (now < s_nextRelease) return;
        s_nextRelease = now + ReleaseEvery;
        var app = start.emailApp;
        if (app != null && start.shownIntro)
            foreach (var control in app.GetComponentsInChildren<Selectable>(true))
                if (control != null && !control.enabled) control.enabled = true;
        var bar = start.VC?.m_os?.m_taskBar;
        if (bar != null)
            foreach (var control in bar.GetComponentsInChildren<Selectable>(true))
                if (control != null && !control.enabled) control.enabled = true;
    }

    internal static void ApplyScreenHooks(Harmony h)
    {
        foreach (var t in new[] { typeof(MonitorTick), typeof(KeepFolder), typeof(Window), typeof(Taskbar), typeof(AppsOff), typeof(AppOff),
                     typeof(Icons), typeof(Icon), typeof(Rows), typeof(Row), typeof(Blocker), typeof(FirstJobTick) })
            h.PatchAll(t);
    }

    [HarmonyPatch(typeof(NewStartOnboarding), nameof(NewStartOnboarding.LookingAtMonitorTickState))]
    internal static class MonitorTick
    {
        private static void Prefix(NewStartOnboarding __instance)
        {
            if (!NoLocks) return;
            s_monitorTick = true;
            try
            {
                var step = __instance.getOnboardingProgress;
                if (ReturnStep(step) != step && !EmailOpen()) SetProgress(__instance, ReturnStep(step));
            }
            catch (Exception e) { if (GuideWarned.Add("!return")) Plugin.Logger.LogWarning("[tutorial] the e-mail step could not be checked: " + e.Message); }
        }

        private static void Finalizer(NewStartOnboarding __instance)
        {
            s_monitorTick = false;
            if (!NoLocks) return;
            try { Release(__instance); }
            catch (Exception e) { if (GuideWarned.Add("!release")) Plugin.Logger.LogWarning("[tutorial] the screen could not be unlocked: " + e.Message); }
        }
    }

    /// <summary>The "click Inbox" step first shows another folder, on the game whose player is at the screen only.</summary>
    [HarmonyPatch(typeof(EmailApp), nameof(EmailApp.OnClickChangeInbox), typeof(InboxType))]
    internal static class KeepFolder { private static bool Prefix() => !s_monitorTick; }

    [HarmonyPatch(typeof(WindowFrame), nameof(WindowFrame.LockForOnboarding))]
    internal static class Window { private static void Prefix(ref bool __0) { if (NoLocks) __0 = false; } }

    [HarmonyPatch(typeof(JobTutorialHintUi), nameof(JobTutorialHintUi.EnableTaskbar))]
    internal static class Taskbar { private static void Prefix(ref bool __1) { if (NoLocks) __1 = true; } }

    [HarmonyPatch(typeof(JobTutorialHintUi), nameof(JobTutorialHintUi.SwitchAppsOffExcept), typeof(Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStringArray), typeof(VirtualComputer), typeof(bool))]
    internal static class AppsOff { private static bool Prefix() => !NoLocks; }

    [HarmonyPatch(typeof(JobTutorialHintUi), nameof(JobTutorialHintUi.SwitchAppsOffExcept), typeof(string), typeof(VirtualComputer), typeof(bool))]
    internal static class AppOff { private static bool Prefix() => !NoLocks; }

    [HarmonyPatch(typeof(JobTutorialHintUi), nameof(JobTutorialHintUi.ToggleOsIcons))]
    internal static class Icons { private static void Prefix(ref bool __1) { if (NoLocks) __1 = true; } }

    [HarmonyPatch(typeof(ProgramIcon), nameof(ProgramIcon.ToggleInteraction))]
    internal static class Icon { private static void Prefix(ref bool __0) { if (NoLocks) __0 = true; } }

    [HarmonyPatch(typeof(EmailApp), nameof(EmailApp.AllowRowInteractability))]
    internal static class Rows { private static void Prefix(ref bool __0) { if (NoLocks) __0 = true; } }

    [HarmonyPatch(typeof(EmailRow), nameof(EmailRow.AllowRowInteraction))]
    internal static class Row { private static void Prefix(ref bool __0) { if (NoLocks) __0 = true; } }

    [HarmonyPatch(typeof(EmailApp), nameof(EmailApp.EnableOnboardingBlocker))]
    internal static class Blocker { private static void Prefix(ref bool __0) { if (NoLocks) __0 = false; } }
}
