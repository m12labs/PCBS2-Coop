using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using PCBS2Coop.Network;

namespace PCBS2Coop;

/// <summary>
/// The optional diagnostics plugin. Always: the F1 diagnostics panel and recent warnings and errors for it. Only when
/// the PCBS2COOP_* test variables ask for it: the two-instance self test (<see cref="AutoTest"/>), the audit probes and
/// the Steam probe. It loads before PCBS2Coop.dll (that plugin names it as a soft dependency) so a test run is set up
/// before the mod reads its settings, and does the rest once the mod's driver starts.
/// </summary>
[BepInPlugin(DiagnosticsHooks.PluginGuid, "PCBS2 Coop Diagnostics", ModVersion.Value)]
public sealed class DiagnosticsPlugin : BasePlugin
{
    internal static ManualLogSource Logger { get; private set; }

    private AutoTest _autoTest;
    private Probe _probe;
    private Phase3Probe _phase3Probe;
    private Phase6Probe _phase6Probe;
    private SteamProbe _steamProbe;
    private DiagnosticsPanel _panel;
    private bool _stopped;

    public override void Load()
    {
        Logger = Log;
        if (!SameBuild(out var why)) { Log.LogError(why); return; }
        RecentLog.Install();
        if (AutoTest.IsEnabled || SteamProbe.Enabled)
        {
            DiagnosticsHooks.TestRun = true;
            DiagnosticsHooks.Connection = AutoTest.IsEnabled ? CoopConnectionMethod.DirectIp : CoopConnectionMethod.LegacySteam;
        }
        if (Phase6Probe.Enabled) DiagnosticsHooks.Input = Phase6Probe.TestInput;
        DiagnosticsHooks.Started += Start;
        DiagnosticsHooks.Updated += Update;
        Log.LogInfo($"PCBS2 Coop Diagnostics {ModVersion.Value} loaded. Press F1 in game for the diagnostics panel.");
    }

    /// <summary>This plugin calls the mod's internals, so it only runs next to the PCBS2Coop.dll it was built with.</summary>
    private static bool SameBuild(out string why)
    {
        why = null;
        try
        {
            var mod = typeof(Plugin).Assembly.GetName().Version;
            var own = typeof(DiagnosticsPlugin).Assembly.GetName().Version;
            if (mod == own) return true;
            why = $"PCBS2Coop.Diagnostics.dll {own} doesn't match PCBS2Coop.dll {mod}; diagnostics stay off. Use both DLLs from the same build.";
        }
        catch (Exception e) { why = "PCBS2Coop.dll isn't installed next to PCBS2Coop.Diagnostics.dll; diagnostics stay off. " + e.Message; }
        return false;
    }

    private void Start(CoopRunner runner) => Run(() =>
    {
        _autoTest = AutoTest.FromEnvironment();
        if (Probe.Enabled) _probe = new Probe();
        if (Phase3Probe.Enabled) _phase3Probe = new Phase3Probe();
        if (Phase6Probe.Enabled) _phase6Probe = new Phase6Probe();
        if (SteamProbe.Enabled) _steamProbe = new SteamProbe();
        _panel = new DiagnosticsPanel();
    });

    private void Update(CoopRunner runner)
    {
        Run(() =>
        {
            _autoTest?.Update(runner);
            _probe?.Update(runner);
            _phase3Probe?.Update(runner);
            _phase6Probe?.Update();
            _steamProbe?.Update(runner);
        });
        Run(() => _panel?.Update(runner));
    }

    /// <summary>A DLL from a different build fails with missing members: say so once and switch off instead of
    /// logging the same failure every frame.</summary>
    private void Run(Action body)
    {
        if (_stopped) return;
        try { body(); }
        catch (Exception e) when (e is MissingMemberException or TypeLoadException)
        {
            _stopped = true;
            DiagnosticsHooks.Input = null;
            Log.LogError("Diagnostics switched off: this PCBS2Coop.Diagnostics.dll was built for a different PCBS2Coop.dll. " + e.Message);
        }
        catch (Exception e) { Log.LogError(e); }
    }
}
