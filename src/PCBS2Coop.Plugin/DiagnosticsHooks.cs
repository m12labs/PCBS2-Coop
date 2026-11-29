namespace PCBS2Coop;

/// <summary>
/// Seams for the optional diagnostics plugin (<c>PCBS2Coop.Diagnostics.dll</c>), which holds the self test, the audit
/// probes, the census and the F1 diagnostics panel. Without that plugin every hook stays empty and this mod never reads
/// the PCBS2COOP_* test variables.
/// </summary>
internal static class DiagnosticsHooks
{
    /// <summary>GUID of the diagnostics plugin. It loads before this mod, so a test run is known when this mod starts.</summary>
    public const string PluginGuid = Plugin.Guid + ".diagnostics";

    /// <summary>A self test or probe run: a temporary player ID, fixed connection settings, and the owner's co-op
    /// folders are left alone (the run moves the game's saves to a disposable folder first).</summary>
    internal static bool TestRun { get; set; }

    /// <summary>The connection method a test run uses instead of the configured one.</summary>
    internal static CoopConnectionMethod? Connection { get; set; }

    /// <summary>Raised once, when the mod's main-thread driver starts.</summary>
    internal static event Action<CoopRunner> Started;

    /// <summary>Raised every frame after the mod's own update.</summary>
    internal static event Action<CoopRunner> Updated;

    /// <summary>A test input for <see cref="InputButton"/> reads (IsDown, IsHeld, IsUp). <c>replaying</c> is true while
    /// another player's edit is being replayed. Return true to replace the game's answer with <c>value</c>.</summary>
    internal delegate bool InputOverride(InputButton button, string method, bool replaying, out bool value);
    internal static InputOverride Input { get; set; }

    internal static bool Attached => Started != null || Updated != null;

    internal static void RaiseStarted(CoopRunner runner) => Started?.Invoke(runner);
    internal static void RaiseUpdated(CoopRunner runner) => Updated?.Invoke(runner);
}
