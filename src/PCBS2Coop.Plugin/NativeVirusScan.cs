using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using PCBS2Coop.Network;
using UnityEngine;

namespace PCBS2Coop;

/// <summary>
/// The virus scanner on a shared PC. Each game runs it from the same mirrored click, but scanning and cleaning advance once
/// per drawn frame (<c>ScanProcess</c> 0x9AD2C0, <c>CleanProgress</c> 0x9ABD80), so the game with more frames finished many
/// seconds earlier (game run, December 1, 2026). In co-op both advance by the clock (<see cref="AppPace"/>). The number of
/// files comes from a seed the game makes up at a PC's first scan; both games use the shared PC's ID for it.
/// </summary>
internal static class NativeVirusScan
{
    private sealed class Run { public float Start; public int Steps; }

    private static readonly Dictionary<long, Run> Runs = new();
    private static bool s_stepping, s_warned;

    private static void Begin(Il2CppObjectBase routine) =>
        Runs[routine.Pointer.ToInt64()] = new Run { Start = Time.realtimeSinceStartup };

    /// <summary>Whether the game's own step runs now. Steps beyond one a frame run here first.</summary>
    private static bool Step(Il2CppObjectBase routine, VirusScanApp app, Func<bool> next, ref bool result)
    {
        var key = routine.Pointer.ToInt64();
        if (!Runs.TryGetValue(key, out var run)) return true;
        // The end of the day finishes the count at once.
        if (app == null || app.m_dayEnded) { Runs.Remove(key); return true; }
        var due = AppPace.Due(Time.realtimeSinceStartup - run.Start, run.Steps);
        if (due == 0) { result = true; return false; } // The game calls again next frame.
        run.Steps += due;
        s_stepping = true;
        try
        {
            for (; due > 1; due--)
            {
                if (next()) continue;
                Runs.Remove(key);
                result = false;
                return false;
            }
        }
        finally { s_stepping = false; }
        return true;
    }

    private static void SetSeed(VirusScanApp app)
    {
        var pc = app?.m_virtualComputer?.ComputerSave;
        if (pc == null || CoopController.Instance?.Objects is not { } objects) return;
        var id = objects.IdOf(pc);
        if (!id.IsNone) pc.virusScanDataSeed = AppPace.Seed(id.Value);
    }

    private static void Warn(Exception e)
    {
        if (s_warned) return;
        s_warned = true;
        Plugin.Logger.LogWarning("[sim] the virus scanner could not be paced: " + e);
    }

    [HarmonyPatch(typeof(VirusScanApp._ScanProcess_d__29), nameof(VirusScanApp._ScanProcess_d__29.MoveNext))]
    internal static class Scan
    {
        private static bool Prefix(VirusScanApp._ScanProcess_d__29 __instance, ref bool __result)
        {
            if (s_stepping || !NativePcLifecycle.InCoopWorkshop) return true;
            try
            {
                if (__instance.__1__state != 0) return Step(__instance, __instance.__4__this, __instance.MoveNext, ref __result);
                Begin(__instance);
                SetSeed(__instance.__4__this);
            }
            catch (Exception e) { Warn(e); }
            return true;
        }
    }

    [HarmonyPatch(typeof(VirusScanApp._CleanProgress_d__31), nameof(VirusScanApp._CleanProgress_d__31.MoveNext))]
    internal static class Clean
    {
        private static bool Prefix(VirusScanApp._CleanProgress_d__31 __instance, ref bool __result)
        {
            if (s_stepping || !NativePcLifecycle.InCoopWorkshop) return true;
            try
            {
                if (__instance.__1__state != 0) return Step(__instance, __instance.__4__this, __instance.MoveNext, ref __result);
                Begin(__instance);
            }
            catch (Exception e) { Warn(e); }
            return true;
        }
    }
}
