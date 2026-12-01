using PCBS2Coop.Network;

namespace PCBS2Coop;

/// <summary>
/// The opening of a new Career. The game starts the first tutorial at step 2, plays a camera zoom
/// (<c>WorkshopController.ShowInitialZoom</c>, 0xBB93D0), whose end sets step 3, and the walking state then shows the
/// intro (<c>NewStartOnboarding.ShowIntro</c>, 0x837220) and goes to step 4. Only a new game plays the zoom
/// (<c>LoadStartWorkshop</c>), so a save made before its end loads a world that stays on step 2 for good: no pause menu
/// (<c>GameController.CanPause</c> wants step 4) and no world interactions. Game run, November 30, 2026: the new world's
/// first co-op save was such a save. Saves now wait for step 4, and the host resumes a world loaded before it.
/// </summary>
internal sealed partial class NativeOnboarding
{
    private const int IntroStep = 3; // NewStartEnum.SHOW_INTRO; READ_NOTE follows
    private const float IntroResumeAfter = 1f, IntroGiveUp = 30f;
    private float _introSince;
    private bool _introResumed;

    private static NewStartOnboarding Opening()
    {
        if (!NativeCareer.InCareer) return null;
        var start = JobTutorialHintUi.GetNewStart();
        return start != null && (int)start.State == 1 ? start : null;
    }

    /// <summary>The opening intro hasn't ended on this game; a save made now could not be played on.</summary>
    internal bool IntroPlaying
    {
        get
        {
            try { return Opening() is { } start && start.getOnboardingProgress < ReadNoteStep; }
            catch (Exception) { return false; }
        }
    }

    /// <summary>Host: a loaded world never plays the zoom, so give the tutorial the step the zoom would end with. A new
    /// world gets the same if its zoom never ends (a reload during it). The guest follows the shared step.</summary>
    private void ResumeIntro(float now)
    {
        if (_world.Local != ActorSlot.Host) return;
        try
        {
            var start = Opening();
            if (start == null) { _introSince = 0f; return; }
            var step = start.getOnboardingProgress;
            if (_introResumed && step >= ReadNoteStep)
            {
                _introResumed = false;
                // A loaded world has the note only when it was saved on its step.
                FollowNote(start, new OnboardingFact(start.GetIl2CppType().FullName, 1, step));
            }
            if (step >= IntroStep) { _introSince = 0f; return; }
            if (_introSince == 0f) { _introSince = now; return; }
            if (now - _introSince < (_coop.NewWorldUnsaved ? IntroGiveUp : IntroResumeAfter)) return;
            _introSince = 0f; _introResumed = true;
            NativeProjection.Run(() => SetProgress(start, IntroStep));
            Plugin.Logger.LogInfo($"[tutorial] this world was saved during the opening intro (step {step}); showing the rest of the intro.");
        }
        catch (Exception e)
        {
            if (GuideWarned.Add("!intro")) Plugin.Logger.LogWarning("[tutorial] the opening intro could not be checked: " + e.Message);
        }
    }
}
