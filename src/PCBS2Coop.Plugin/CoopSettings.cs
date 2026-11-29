using BepInEx.Configuration;
using PCBS2Coop.Network;

namespace PCBS2Coop;

internal enum CoopConnectionMethod { Epic, DirectIp, LegacySteam }

/// <summary>Co-op settings remembered in the BepInEx config.
/// The self tests always use 127.0.0.1 and the default port and never change the owner's settings.</summary>
internal static class CoopSettings
{
    private static ConfigEntry<string> _method;
    private static ConfigEntry<string> _lastIp;
    private static ConfigEntry<int> _port;
    private static ConfigEntry<int> _joinPort;
    private static ConfigEntry<int> _autosave;
    private static ConfigEntry<bool> _nameTagsOnly;

    /// <summary>The autosave choices in Co-op Options, in minutes (0 = off). Default 5 (owner decision, October 30, 2026).</summary>
    public static readonly int[] AutosaveChoices = { 0, 2, 5, 10 };
    public const int DefaultAutosaveMinutes = 5;

    private static bool Fixed => AutoTest.IsEnabled || SteamProbe.Enabled;

    public static void Init(ConfigFile config)
    {
        _method = config.Bind("Connection", "Method", nameof(CoopConnectionMethod.Epic),
            "Co-op connection method. Choose Epic or DirectIp in Co-op Options. Set LegacySteam and restart to use the old Steam integration.");
        _lastIp = config.Bind("Connection", "LastIp", "127.0.0.1", "The host IP address last used in Join a Friend.");
        _port = config.Bind("Connection", "Port", Protocol.DefaultPort, "LAN port this PC hosts on (1-65535).");
        _joinPort = config.Bind("Connection", "LastJoinPort", Protocol.DefaultPort, "The host port last used in Join a Friend.");
        _autosave = config.Bind("Saves", "AutosaveMinutes", DefaultAutosaveMinutes,
            "Minutes between co-op autosaves while hosting (Co-op Options: 0 = off, 2, 5 or 10). The game's own autosaves are off in co-op.");
        _nameTagsOnly = config.Bind("Performance", "NameTagsOnly", false,
            "Show only remote name tags. Change Player display in Co-op Options before joining or hosting.");
    }

    public static CoopConnectionMethod Method
    {
        get => AutoTest.IsEnabled ? CoopConnectionMethod.DirectIp
            : SteamProbe.Enabled ? CoopConnectionMethod.LegacySteam
            : _method?.Value switch
            {
                "LAN" or nameof(CoopConnectionMethod.DirectIp) => CoopConnectionMethod.DirectIp,
                nameof(CoopConnectionMethod.LegacySteam) => CoopConnectionMethod.LegacySteam,
                _ => CoopConnectionMethod.Epic,
            };
        set { if (_method != null && !Fixed) _method.Value = value.ToString(); }
    }

    public static bool NameTagsOnly
    {
        get => _nameTagsOnly.Value;
        set { if (!Fixed) _nameTagsOnly.Value = value; }
    }

    public static string LastIp
    {
        get => Fixed ? "127.0.0.1" : _lastIp?.Value ?? "127.0.0.1";
        set { if (_lastIp != null && !Fixed) _lastIp.Value = value; }
    }

    /// <summary>The LAN port this PC hosts on (Co-op Options).</summary>
    public static int Port
    {
        get => Fixed || _port == null || _port.Value is < 1 or > 65535 ? Protocol.DefaultPort : _port.Value;
        set { if (_port != null && !Fixed) _port.Value = value; }
    }

    /// <summary>Minutes between the host's co-op autosaves; 0 = off (Co-op Options).</summary>
    public static int AutosaveMinutes
    {
        get => Fixed || _autosave == null || !AutosaveChoices.Contains(_autosave.Value) ? DefaultAutosaveMinutes : _autosave.Value;
        set { if (_autosave != null && !Fixed && AutosaveChoices.Contains(value)) _autosave.Value = value; }
    }

    public static int LastJoinPort
    {
        get => Fixed || _joinPort == null || _joinPort.Value is < 1 or > 65535 ? Protocol.DefaultPort : _joinPort.Value;
        set { if (_joinPort != null && !Fixed) _joinPort.Value = value; }
    }
}
