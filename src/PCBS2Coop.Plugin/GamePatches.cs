using HarmonyLib;

namespace PCBS2Coop;

/// <summary>Co-op save barriers, paired-load preparation, and native object binding hooks. Solo paths pass through.</summary>
internal static class GamePatches
{
    public static bool Ready { get; private set; }
    public static void Apply()
    {
        try
        {
            var game = new Harmony(Plugin.Guid + ".game");
            game.PatchAll(typeof(SaveHook));
            game.PatchAll(typeof(CoopController.GameAutosaveGuard));
            game.PatchAll(typeof(CoopController.CareerAutosaveGuard));
            game.PatchAll(typeof(CoopController.PlusAutosaveGuard));
            game.PatchAll(typeof(CoopController.CurrentGameSaveGuard));
            game.PatchAll(typeof(CoopController.ShopRenovationGuard));
            game.PatchAll(typeof(CoopController.RenovationLoad));
            game.PatchAll(typeof(CoopController.RenovationPeripherals));
            CareerGuards.Apply(new Harmony(Plugin.Guid + ".career"));
            CommerceHooks.Apply(new Harmony(Plugin.Guid + ".commerce"));
            PackageHooks.Apply(new Harmony(Plugin.Guid + ".packages"));
            JobHooks.Apply(new Harmony(Plugin.Guid + ".jobs"));
            InboxHooks.Apply(new Harmony(Plugin.Guid + ".inbox"));
            new Harmony(Plugin.Guid + ".achievements").PatchAll(typeof(NativeAchievements.Guard));
            new Harmony(Plugin.Guid + ".tutorial").PatchAll(typeof(NativeOnboarding.StepGuard));
            new Harmony(Plugin.Guid + ".tutorial-card").PatchAll(typeof(NativeOnboarding.CardHook));
            NativeOnboarding.ApplyScreenHooks(new Harmony(Plugin.Guid + ".tutorial-screens"));
            new Harmony(Plugin.Guid + ".tutorial-exit").PatchAll(typeof(NativeOnboarding.ExitHook));
            new Harmony(Plugin.Guid + ".tutorial-pause-card").PatchAll(typeof(NativeOnboarding.PauseCardHook));
            game.PatchAll(typeof(CoopController.ExitSave));
            var menus = new Harmony(Plugin.Guid + ".save-menus");
            menus.PatchAll(typeof(CoopController.PauseLoad));
            menus.PatchAll(typeof(CoopController.FreeBuildReset));
            menus.PatchAll(typeof(NativeFreebuildTools.ToggleHook));
            menus.PatchAll(typeof(CoopController.GuestNewSave));
            new Harmony(Plugin.Guid + ".objects").PatchAll(typeof(NativeLoadHook));
            new Harmony(Plugin.Guid + ".object-save").PatchAll(typeof(ComputerSaveHook));
            new Harmony(Plugin.Guid + ".object-loading").PatchAll(typeof(ComputerLoadingHook));
            new Harmony(Plugin.Guid + ".object-loaded").PatchAll(typeof(ComputerLoadedHook));
            var activity = new Harmony(Plugin.Guid + ".activity");
            activity.PatchAll(typeof(PickupGuard));
            activity.PatchAll(typeof(DestroyGuard));
            activity.PatchAll(typeof(RetrieveGuard));
            var lifecycle = new Harmony(Plugin.Guid + ".lifecycle");
            lifecycle.PatchAll(typeof(NativePcLifecycle.SpawnIntercept));
            lifecycle.PatchAll(typeof(NativePcLifecycle.CarriedDeleteIntercept));
            lifecycle.PatchAll(typeof(NativePcLifecycle.StoredDeleteIntercept));
            lifecycle.PatchAll(typeof(NativePcLifecycle.FileOpenHook));
            lifecycle.PatchAll(typeof(NativePcLifecycle.FileDuplicateHook));
            lifecycle.PatchAll(typeof(NativePcLifecycle.StageFileHook));
            lifecycle.PatchAll(typeof(NativePcLifecycle.FileRowsHook));
            var transfers = new Harmony(Plugin.Guid + ".transfers");
            transfers.PatchAll(typeof(NativePcTransfers.BenchPickupIntercept));
            transfers.PatchAll(typeof(NativePcTransfers.ToolPickupIntercept));
            transfers.PatchAll(typeof(NativePcTransfers.DropIntercept));
            transfers.PatchAll(typeof(NativePcTransfers.StoreIntercept));
            transfers.PatchAll(typeof(NativePcTransfers.RetrieveIntercept));
            var workstations = new Harmony(Plugin.Guid + ".workstations");
            workstations.PatchAll(typeof(NativeWorkstations.SwapIntercept));
            workstations.PatchAll(typeof(NativeWorkstations.SavedLightingHook));
            new Harmony(Plugin.Guid + ".assembly-preview").PatchAll(typeof(NativeAssembly.PreviewTrace));
            new Harmony(Plugin.Guid + ".assembly-usb").PatchAll(typeof(NativeAssembly.UsbSlotList));
            var latches = new Harmony(Plugin.Guid + ".latches");
            latches.PatchAll(typeof(NativeMechanisms.GestureScope));
            latches.PatchAll(typeof(NativeMechanisms.ToggleIntercept));
            latches.PatchAll(typeof(NativeMechanisms.ShieldUnpaused));
            var panels = new Harmony(Plugin.Guid + ".panels");
            panels.PatchAll(typeof(NativeCaseAccess.RemovalIntercept));
            panels.PatchAll(typeof(NativeCaseAccess.PipeRemovalIntercept));
            panels.PatchAll(typeof(NativeCaseAccess.InstallIntercept));
            panels.PatchAll(typeof(NativeCaseAccess.SelectionIntercept));
            panels.PatchAll(typeof(NativeCaseAccess.RefitAutoCableGuard));
            var replay = new Harmony(Plugin.Guid + ".edit-replay");
            replay.PatchAll(typeof(NativeEditReplay.PreviousGuard));
            replay.PatchAll(typeof(NativeEditReplay.LastDifferentGuard));
            replay.PatchAll(typeof(NativeEditReplay.EnterGuard));
            replay.PatchAll(typeof(NativeEditReplay.PreviousStateGuard));
            replay.PatchAll(typeof(NativeProjection.WorkstationGuard));
            replay.PatchAll(typeof(NativeEditReplay.InputGuard));
            replay.PatchAll(typeof(NativeEditReplay.OrientationGuard));
            replay.PatchAll(typeof(NativeEditReplay.SelectableGuard));
            var edits = new Harmony(Plugin.Guid + ".edits");
            edits.PatchAll(typeof(NativeComponentEdits.EnterTrace));
            edits.PatchAll(typeof(NativeComponentEdits.SettleTrace));
            edits.PatchAll(typeof(NativeComponentEdits.RemovalTrace));
            edits.PatchAll(typeof(NativeComponentEdits.ManualScrewTrace));
            var cables = new Harmony(Plugin.Guid + ".cables");
            cables.PatchAll(typeof(NativeComponentEdits.ConnectIntercept));
            cables.PatchAll(typeof(NativeComponentEdits.UnplugIntercept));
            cables.PatchAll(typeof(NativeComponentEdits.SavedSplitterCable));
            cables.PatchAll(typeof(NativeComponentEdits.SplitterCableRoute));
            cables.PatchAll(typeof(NativeComponentEdits.AdapterSlotsGuard));
            cables.PatchAll(typeof(NativeComponentEdits.PowerButtonIntercept));
            cables.PatchAll(typeof(NativeComponentEdits.RestorePowerPermission));
            cables.PatchAll(typeof(NativeComponentEdits.BenchPowerOnIntercept));
            cables.PatchAll(typeof(NativeComponentEdits.BenchPowerToggleIntercept));
            cables.PatchAll(typeof(NativeComponentEdits.WalkingMonitorPowerIntercept));
            cables.PatchAll(typeof(NativeComponentEdits.PowerClickIntercept));
            var water = new Harmony(Plugin.Guid + ".water");
            water.PatchAll(typeof(NativeComponentEdits.PipeIntercept));
            water.PatchAll(typeof(NativeComponentEdits.PipeAcceptTrace));
            water.PatchAll(typeof(NativeComponentEdits.FillIntercept));
            water.PatchAll(typeof(NativeComponentEdits.DrainIntercept));
            var bios = new Harmony(Plugin.Guid + ".bios");
            bios.PatchAll(typeof(NativeBios.ApplyIntercept));
            bios.PatchAll(typeof(NativeBios.ResetIntercept));
            bios.PatchAll(typeof(NativeBios.TunerApplyIntercept));
            bios.PatchAll(typeof(NativeBios.TunerResetIntercept));
            var sim = new Harmony(Plugin.Guid + ".simulation");
            sim.PatchAll(typeof(NativeSimulation.FailureHook));
            sim.PatchAll(typeof(NativeSimulation.StartupFailureHook));
            sim.PatchAll(typeof(NativeSimulation.SimulationBootHook));
            sim.PatchAll(typeof(NativeSimulation.FanApplyHook));
            sim.PatchAll(typeof(NativeVirusScan.Scan));
            sim.PatchAll(typeof(NativeVirusScan.Clean));
            var desktop = new Harmony(Plugin.Guid + ".desktop");
            desktop.PatchAll(typeof(NativeDesktopInput.BootFollow));
            desktop.PatchAll(typeof(NativeDesktopInput.ReplayedProgramIcon));
            desktop.PatchAll(typeof(NativeDesktopInput.ProgramManagerWorkstation));
            desktop.PatchAll(typeof(NativeDesktopInput.BootPromptAtlas));
            desktop.PatchAll(typeof(NativeDesktopInput.BootPromptText));
            desktop.PatchAll(typeof(NativeDesktopInput.MonitorTickScope));
            desktop.PatchAll(typeof(NativeDesktopInput.MonitorPowerOn));
            desktop.PatchAll(typeof(NativeDesktopInput.MonitorPowerOff));
            desktop.PatchAll(typeof(NativeDesktopInput.StartMenuShutdownScope));
            var tools = new Harmony(Plugin.Guid + ".tools");
            tools.PatchAll(typeof(NativeComponentEdits.VacuumGate));
            tools.PatchAll(typeof(NativeToolBenches.DelidDestroyTrace));
            tools.PatchAll(typeof(NativeToolBenches.WaterDestroyTrace));
            tools.PatchAll(typeof(NativeToolBenches.CaseModDestroyTrace));
            tools.PatchAll(typeof(NativeToolBenches.SwitchIntercept));
            tools.PatchAll(typeof(NativeToolBenches.ClearIntercept));
            var looks = new Harmony(Plugin.Guid + ".customization");
            looks.PatchAll(typeof(NativeCustomization.LightingChangeHook));
            looks.PatchAll(typeof(NativeCustomization.LocalLightingHud));
            looks.PatchAll(typeof(NativeCustomization.BuyHook));
            var room = new Harmony(Plugin.Guid + ".workshop");
            room.PatchAll(typeof(NativeWorkshop.AppOpenHook));
            room.PatchAll(typeof(NativeWorkshop.AppCloseHook));
            room.PatchAll(typeof(NativeWorkshop.RoomPickerHook));
            room.PatchAll(typeof(NativeWorkshop.DecorGuard));
            room.PatchAll(typeof(NativeWorkshop.LightSwitchClickScope));
            room.PatchAll(typeof(NativeWorkshop.LightSwitchHook));
            room.PatchAll(typeof(NativeWorkshop.TableLightsScope));
            room.PatchAll(typeof(NativeWorkshop.DecorationSwitchHook));
            room.PatchAll(typeof(NativeWorkshop.SeasonHook));
            room.PatchAll(typeof(NativeWorkshop.WallpaperSpriteHook));
            room.PatchAll(typeof(NativeWorkshop.CustomWallpaperHook));
            room.PatchAll(typeof(NativeWorkshop.UserWallpaperHook));
            room.PatchAll(typeof(NativeWorkshop.MirroredCustomApply));
            foreach (var method in Harmony.GetAllPatchedMethods())
                if (FoldedWith(method) is { } other)
                    Plugin.Logger.LogError($"[hooks] {method.DeclaringType?.Name}.{method.Name} and {other.DeclaringType?.Name}.{other.Name} are one native function hooked twice; running it may crash the game.");
            Ready = true;
            Plugin.Logger.LogInfo("Game hooks installed (save, save menus, Career, shop, packages, jobs, inbox, achievements, tutorial, objects, activity, PC lifecycle, transfers, peripherals, latches, case panels, edit replay, component edits, cables and power, power adapters, water cooling, BIOS, desktop input, simulation, paste, tool tables, lighting and the Cable app, decorating, room lights, seasonal decorations and wallpapers).");
        }
        catch (Exception e) { Plugin.Logger.LogError("Game hooks failed: " + e); }
    }

    /// <summary>The native code a generated IL2CPP method runs, or zero for a managed method. The game's linker merges
    /// identical method bodies into one function (the keyboard, mouse, mouse pad and headset <c>SwapPerif</c> are one).
    /// A second hook on the same code crashes the game in the runtime when the original runs (3g, G2), so hook each
    /// native function through one method only.</summary>
    internal static IntPtr NativeCode(System.Reflection.MethodBase method)
    {
        var field = Il2CppInterop.Common.Il2CppInteropUtils.GetIl2CppMethodInfoPointerFieldForGeneratedMethod(method);
        var info = field?.GetValue(null) is IntPtr p ? p : IntPtr.Zero;
        // Il2CppMethodInfo starts with its methodPointer.
        return info == IntPtr.Zero ? IntPtr.Zero : System.Runtime.InteropServices.Marshal.ReadIntPtr(info);
    }

    /// <summary>Another already patched method that runs the same native code, or null.</summary>
    internal static System.Reflection.MethodBase FoldedWith(System.Reflection.MethodBase method)
    {
        var code = NativeCode(method);
        return code == IntPtr.Zero ? null : Harmony.GetAllPatchedMethods().FirstOrDefault(m => m != method && NativeCode(m) == code);
    }

    [HarmonyPatch(typeof(WorkshopController), nameof(WorkshopController.PickUpCase))]
    private static class PickupGuard
    {
        private static bool Prefix(Case caseC) => NativeActivity.Allow(CoopController.Instance?.Objects.IdOf(caseC) ?? default);
    }
    // Bench pickup (BenchSlot.OnPickupPC, outermost because it clears its slot even when PickUpCase is refused), drop/swap,
    // store and retrieval are host-ordered transfers (NativePcTransfers) whose validation includes the movement check.
    // The guards here remain for native paths outside those gestures.
    [HarmonyPatch(typeof(WorkshopController), nameof(WorkshopController.DestroyCarriedCase))]
    private static class DestroyGuard { private static bool Prefix() => NativeActivity.Allow(NativeActivity.Carried()); }
    [HarmonyPatch(typeof(SaveLoadSystem), nameof(SaveLoadSystem.PickupComputerFromStorage))]
    private static class RetrieveGuard
    {
        private static bool Prefix(ComputerSave computer)
        {
            var coop = CoopController.Instance;
            var id = coop?.Objects.IdOf(computer) ?? default;
            // Phase 17b: in a Career, a job's "work on it" button picks its stored PC up directly. Outside an accepted
            // change, that pickup of a shared PC becomes the shared retrieval.
            if (NativeCareer.InCareer && !NativeProjection.Active && !id.IsNone && coop?.Transfers != null)
            {
                coop.Transfers.RequestRetrieve(computer);
                return false;
            }
            return NativeActivity.Allow(id);
        }
    }
    /// <summary>Every game save (manual, auto, Free Build) goes through CreateSaveGame. The host sends its saves to the guest as copies.</summary>
    [HarmonyPatch(typeof(SaveLoadSystem), nameof(SaveLoadSystem.CreateSaveGame), typeof(string), typeof(bool), typeof(string))]
    private static class SaveHook
    {
        private static bool Prefix(ref string filename, ref string OverrideName)
        {
            // Phase 17d: the shop renovation saves the game's current file (""); in co-op that is the world's autosave.
            if (CoopController.RenovationRunning && CoopSaves.Current == CoopSaves.Mode.Host) { filename = CoopSaves.AutosaveName; OverrideName = ""; }
            try { CoopSaves.RedirectAutosave(ref filename, ref OverrideName); CoopSaves.RedirectShownName(ref filename, ref OverrideName); }
            catch (Exception e) { Plugin.Logger.LogError(e); }
            // Only the host saves the co-op world (owner decision, phase 8); a guest's file would be thrown away anyway.
            if (CoopSaves.Current == CoopSaves.Mode.Guest) { Plugin.Logger.LogInfo($"[saves] skipped a guest save ('{filename}')."); return false; }
            var allow = CoopController.Instance?.BeforeHostSave() ?? true;
            if (allow && !CoopController.TakingSnapshot) CoopSaves.KeepBackup(filename);
            return allow;
        }
        private static void Postfix(string __result)
        {
            try
            {
                if (CoopController.TakingSnapshot || CoopSaves.Current != CoopSaves.Mode.Host) return;
                CoopController.Instance?.OnHostSaved(__result);
            }
            catch (Exception e) { Plugin.Logger.LogError(e); }
        }
    }

    [HarmonyPatch(typeof(SaveLoadSystem), nameof(SaveLoadSystem.LoadGame), typeof(string), typeof(SaveGameHeader), typeof(SaveGame))]
    private static class NativeLoadHook
    {
        private static bool Prefix(SaveGame s) => CoopController.Instance?.PrepareNativeLoad(s) ?? true;
    }

    [HarmonyPatch(typeof(SaveLoadSystem), nameof(SaveLoadSystem.SaveComputer))]
    private static class ComputerSaveHook
    {
        /// <summary>Game run, November 10: the save names power adapters by <c>Case.powerAdapterSlots</c>, which the
        /// game rebuilds when its own player installs a part, not when the other player's install is replayed here. The
        /// replaying game then saved the GPU without its adapter. In co-op, rebuild the list before every PC save.</summary>
        private static void Prefix(Case caseToSave)
        {
            if (caseToSave == null || CoopSaves.Current == CoopSaves.Mode.None) return;
            try { caseToSave.RefreshPowerAdapterSlots(); }
            catch (Exception e) { Plugin.Logger.LogWarning($"[cables] case '{caseToSave.name}': power adapter slots could not be refreshed before its save: {e.Message}"); }
        }

        private static void Postfix(Case caseToSave, ComputerSave __result) => CoopController.Instance?.Objects.SavedComputer(caseToSave, __result);
    }

    [HarmonyPatch(typeof(PartsDatabase), nameof(PartsDatabase.InitComputerLoading))]
    private static class ComputerLoadingHook
    {
        private static void Prefix(ComputerSave CompSave, ref UnityEngine.Events.UnityAction<bool, Case, BenchSlot> OnSpawned)
        {
            var objects = CoopController.Instance?.Objects;
            if (objects != null) OnSpawned = objects.WrapSpawn(CompSave, OnSpawned);
        }
    }

    [HarmonyPatch(typeof(SaveLoadSystem), nameof(SaveLoadSystem.LoadComputerToSlotAsync))]
    private static class ComputerLoadedHook
    {
        private static bool Prefix(Case Case, PartsDatabase.LoadComputerOperation LoadPC) => CoopController.Instance?.Objects.AllowLoadCompletion(Case, LoadPC) ?? true;
        private static void Postfix(Case Case, PartsDatabase.LoadComputerOperation LoadPC) => CoopController.Instance?.Objects.CompletedLoad(Case, LoadPC);
    }
}
