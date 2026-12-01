using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using PCBS2Coop.Network;
using UnityEngine;

namespace PCBS2Coop;

/// <summary>
/// The first Career tutorial, game run November 30, 2026: the host installed the GPU while the guest was in work mode
/// on that step. Both games went on to the PCI lock, but the guest's inventory pointer stayed on Graphics Cards.
/// <para>The pointer and the button limits of a step come from a guide of the game (<c>DispatchedOnboardingJob</c>: one
/// static instance per kind, a coroutine on <c>JobTutorialHintUi.s_instance</c>). A guide waits for this game's own
/// player (<c>InstallPartClass</c> in SELECT_PART waits for the part in this player's hand, 0x1497D31), and a guide of
/// the same kind can't start while one runs (<c>Run</c>, 0x12FC5A0). So before this game follows the other player past
/// a step, its running guides are ended the game's own way: their state is set to the guide's FINISHED, which removes
/// its pointers, gives back the colliders and buttons it limited and then reports to the tutorial, as if this player
/// had done it. Guides run inside each other, and an inner one that finishes sends the outer one on to its next state,
/// which can fail on a part the other player already used (game run, November 30, 2026). So the inner ones are stopped
/// and the outermost one finishes.</para>
/// </summary>
internal sealed partial class NativeOnboarding
{
    private const float GuideTimeout = 2f;
    private const string SelectGuide = "SelectItemFromInventoryClass", OpenAppGuide = "OpenApp", SelectEmailGuide = "SelectEmailClass";

    /// <summary>The guides whose FINISHED branch was read in the decompile, inner ones first, with that state. Those
    /// without one (0) are stopped: co-op leaves nothing locked that their end would give back. The other kinds (cabling,
    /// water, shop) are left alone.</summary>
    private static readonly (string Name, int Finished)[] GuideKinds =
    {
        (OpenAppGuide, 0), (SelectEmailGuide, 0), (SelectGuide, 5), ("UninstallPartClass", 4), ("InstallPartClass", 4), ("InstallScrewClass", 2),
        ("PowerPCAndEnterMonitor", 3), ("ExitState", 2),
    };

    /// <summary>One guide object and its native fields.</summary>
    private sealed class Guide
    {
        public string Name;
        public int Finished;
        public IntPtr Object;
        public int StateOffset, CoroutineOffset;

        public IntPtr Running => Marshal.ReadIntPtr(Object, CoroutineOffset);
        public int State
        {
            get => Marshal.ReadInt32(Object, StateOffset);
            set => Marshal.WriteInt32(Object, StateOffset, value);
        }
    }

    /// <summary>Guides this game is ending before it follows the other player's step.</summary>
    private sealed class Ending
    {
        public string Type;
        public float Until;
        /// <summary>Each guide with the run being ended. Holding the coroutine keeps its address from being reused, so
        /// a run the next step starts is never taken for it.</summary>
        public List<(Guide Guide, Coroutine Run)> Runs;
        /// <summary>The other active tutorials' steps: a guide doesn't say which tutorial it belongs to.</summary>
        public List<OnboardingFact> Others;
    }

    private Ending _ending;
    private static readonly HashSet<string> GuideWarned = new(StringComparer.Ordinal);

    private static List<Guide> RunningGuides()
    {
        var found = new List<Guide>();
        if (JobTutorialHintUi.s_instance == null) return found; // it makes the guides and runs them
        foreach (var (name, finished) in GuideKinds)
        {
            try
            {
                var guide = ReadGuide(name, finished);
                if (guide != null && guide.Running != IntPtr.Zero) found.Add(guide);
            }
            catch (Exception e)
            {
                if (GuideWarned.Add(name)) Plugin.Logger.LogWarning($"[tutorial] the guide {name} could not be read: {e.Message}");
            }
        }
        return found;
    }

    private static unsafe Guide ReadGuide(string name, int finished)
    {
        var type = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "PCBS2.Onboarding.Utility", name);
        if (type == IntPtr.Zero) throw new MissingMemberException(name);
        // instance and internalEnum belong to the generic base, currentlyRunningCoroutine to that one's base.
        IntPtr instance = IntPtr.Zero, state = IntPtr.Zero, coroutine = IntPtr.Zero;
        for (var c = type; c != IntPtr.Zero; c = IL2CPP.il2cpp_class_get_parent(c))
        {
            if (instance == IntPtr.Zero) instance = IL2CPP.il2cpp_class_get_field_from_name(c, "<instance>k__BackingField");
            if (state == IntPtr.Zero) state = IL2CPP.il2cpp_class_get_field_from_name(c, "internalEnum");
            if (coroutine == IntPtr.Zero) coroutine = IL2CPP.il2cpp_class_get_field_from_name(c, "currentlyRunningCoroutine");
        }
        if (instance == IntPtr.Zero || state == IntPtr.Zero || coroutine == IntPtr.Zero) throw new MissingFieldException(name);
        IL2CPP.il2cpp_runtime_class_init(IL2CPP.il2cpp_field_get_parent(instance));
        IntPtr value = IntPtr.Zero;
        IL2CPP.il2cpp_field_static_get_value(instance, &value);
        if (value == IntPtr.Zero) return null; // the game hasn't made its guides yet
        return new Guide
        {
            Name = name, Finished = finished, Object = value,
            StateOffset = (int)IL2CPP.il2cpp_field_get_offset(state), CoroutineOffset = (int)IL2CPP.il2cpp_field_get_offset(coroutine),
        };
    }

    /// <summary>Follow the other player's step once this game's guides for the step it leaves have ended.</summary>
    private void Follow(OnboardingFact fact)
    {
        try
        {
            if (_ending != null) { _held[fact.Type] = 0f; return; }
            if (BeginEnding(fact)) return;
        }
        catch (Exception e)
        {
            _ending = null;
            Plugin.Logger.LogWarning($"[tutorial] {Short(fact.Type)}: this game's guides could not be ended: {e.Message}");
        }
        ApplyFollow(fact);
    }

    /// <summary>Returns whether guides are ending; the step is followed when they have.</summary>
    private bool BeginEnding(OnboardingFact fact)
    {
        var all = Read().Select(x => x.Fact).ToList();
        var here = all.FirstOrDefault(x => x.Type == fact.Type);
        if (here == null || here.State != 1 || here == fact) return false;
        var guides = RunningGuides();
        if (guides.Count == 0) return false;
        if (fact.State == 1 && fact.Progress < here.Progress)
        {
            // Going back a step the game stops the guide instead (InstallPCILock, 0x8325A2).
            foreach (var guide in guides) StopGuide(guide, $"{Short(fact.Type)} goes back to step {fact.Progress}");
            return false;
        }
        foreach (var guide in guides.Where(g => g.Finished == 0)) StopGuide(guide, $"the other player did step {here.Progress}");
        guides.RemoveAll(g => g.Finished == 0);
        if (guides.Count == 0) return false;
        foreach (var inner in guides.Take(guides.Count - 1)) StopGuide(inner, $"it runs inside {guides[^1].Name}");
        guides = guides.Skip(guides.Count - 1).ToList();
        // Now, before its coroutine runs this frame: it would start the stopped inner guide again.
        if (guides[0].State < guides[0].Finished) guides[0].State = guides[0].Finished;
        _ending = new Ending
        {
            Type = fact.Type, Until = Time.realtimeSinceStartup + GuideTimeout,
            Runs = guides.Select(g => (g, new Coroutine(g.Running))).ToList(),
            Others = all.Where(x => x.Type != fact.Type && x.State == 1).ToList(),
        };
        Plugin.Logger.LogInfo($"[tutorial] {Short(fact.Type)}: ending this game's guide for step {here.Progress} ({guides[0].Name}); the other player did it.");
        return true;
    }

    /// <summary>Called each frame while guides end. Coroutines run after Update, so each state set here is seen by its
    /// guide in the same frame.</summary>
    private void ContinueEnding(float now)
    {
        var ending = _ending;
        try
        {
            foreach (var (guide, run) in ending.Runs)
            {
                if (guide.Running != run.Pointer) continue;
                if (now < ending.Until)
                {
                    if (guide.State < guide.Finished) guide.State = guide.Finished;
                    return;
                }
                StopGuide(guide, $"it did not end within {GuideTimeout:0} s");
            }
            var shared = Handler.Fact(ending.Type);
            foreach (var (tutorial, fact) in Read())
            {
                if (fact.Type == ending.Type)
                {
                    // Ending one step's guide moves the tutorial one step, and its tick may already have started the
                    // next guide. That one is only right when the other player is on that step.
                    if (shared != null && fact != shared)
                        foreach (var guide in RunningGuides()) StopGuide(guide, $"{Short(fact.Type)} is on step {shared.Progress}");
                    continue;
                }
                var before = ending.Others.FirstOrDefault(o => o.Type == fact.Type);
                if (before == null || before.Progress == fact.Progress) continue;
                NativeProjection.Run(() => SetProgress(tutorial, before.Progress));
                Plugin.Logger.LogInfo($"[tutorial] {Short(fact.Type)} stays on step {before.Progress}: the ended guide was its own.");
            }
            _ending = null;
            if (shared != null) ApplyFollow(shared);
        }
        catch (Exception e)
        {
            _ending = null;
            Plugin.Logger.LogWarning($"[tutorial] {Short(ending.Type)}: ending this game's guides failed: {e.Message}");
            if (Handler.Fact(ending.Type) is { } shared) ApplyFollow(shared);
        }
    }

    /// <summary>What the game's own <c>StopCoroutine</c> does (0x1EC6740), plus the pointers and the exit button the
    /// guide may have hidden. The tutorial's tick starts the right guide again.</summary>
    private static void StopGuide(Guide guide, string why)
    {
        var run = guide.Running;
        if (run == IntPtr.Zero) return;
        var host = JobTutorialHintUi.s_instance;
        if (host != null) host.StopCoroutine(new Coroutine(run));
        Marshal.WriteIntPtr(guide.Object, guide.CoroutineOffset, IntPtr.Zero);
        guide.State = 0;
        JobTutorialHintUi.DestroyAllActionTips();
        if (guide.Finished == 0) JobTutorialHintUi.ClearJobTutorial(false);
        if (guide.Name == SelectGuide)
        {
            // What its own end gives back (0x1AF1B32, 0x1AF2881).
            JobTutorialHintUi.inventoryOverride = false;
            var inventory = WorkshopUI.s_instance?.m_inventory;
            try { if (inventory != null) { inventory.FocusOnItem((string)null, true); inventory.ClearFocus(); } }
            catch (Exception e) { Plugin.Logger.LogInfo($"[tutorial] the inventory's focus could not be cleared: {e.Message}"); }
        }
        ShowExitButton();
        Plugin.Logger.LogInfo($"[tutorial] stopped the guide {guide.Name}: {why}.");
    }

    private static void SetProgress(BaseOnboardingClass tutorial, int progress)
    {
        var property = tutorial.GetEnumProperty() ?? throw new InvalidDataException("the tutorial has no step property");
        property.SetValue(tutorial, Il2CppSystem.Enum.ToObject(property.PropertyType, progress));
    }
}
