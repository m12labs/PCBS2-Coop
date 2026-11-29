using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using BepInEx;
using BepInEx.Configuration;
using PCBS2Coop.Network;

namespace PCBS2Coop;

internal static class EosBootstrap
{
    private const string ConfigName = "PCBS2Coop.Eos.json";
    private static EosCredentials _credentials;
    private static ConfigEntry<bool> _forceRelay;
    private static string _sdkPath;
    public static IEosService Service { get; private set; }
    public static string Reason { get; private set; }
    public static bool Available => Reason == null;
    public static bool FriendsEnabled => Available && _credentials?.EnableEpicFriends == true;

    public static void Init(ConfigFile config)
    {
        _forceRelay = config.Bind("Epic", "ForceRelay", false, "Force Epic P2P to use its relay for testing. Restart the game after changing.");
        _sdkPath = Path.Combine(Path.GetDirectoryName(typeof(Plugin).Assembly.Location), "eos", "PCBS2Coop.Eos.dll");
        if (!File.Exists(_sdkPath))
        {
            Reason = "This build does not include Epic online play.";
            return;
        }
        try
        {
            var path = Path.Combine(Paths.ConfigPath, ConfigName);
            if (File.Exists(path))
                _credentials = JsonSerializer.Deserialize<EosCredentials>(File.ReadAllText(path));
            else
            {
                using var embedded = typeof(Plugin).Assembly.GetManifestResourceStream("PCBS2Coop.EosClientConfig.json");
                if (embedded != null)
                {
                    using var reader = new StreamReader(embedded);
                    _credentials = JsonSerializer.Deserialize<EosCredentials>(reader.ReadToEnd());
                }
            }
            if (_credentials?.Complete != true) Reason = $"Epic online play needs credentials in BepInEx/config/{ConfigName}.";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
        {
            Reason = $"Could not read BepInEx/config/{ConfigName}.";
            Plugin.Logger.LogWarning(Reason);
        }
    }

    public static bool TryStart(out string error)
    {
        error = Reason;
        if (error != null) return false;
        if (Service != null) return true;
        try
        {
            var assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(_sdkPath);
            var type = assembly.GetType("PCBS2Coop.Eos.EosService", throwOnError: true);
            var cache = Path.Combine(Paths.CachePath, "PCBS2Coop.Eos");
            Service = (IEosService)Activator.CreateInstance(type, _credentials, cache, _forceRelay.Value,
                new Action<string>(message => Plugin.Logger.LogInfo("[epic] " + message)));
            return true;
        }
        catch (Exception e)
        {
            var problem = e is TargetInvocationException { InnerException: { } inner } ? inner : e;
            Reason = error = "Could not initialize Epic online play. Check the mod log.";
            Plugin.Logger.LogWarning("[epic] Initialization failed: " + problem.Message);
            return false;
        }
    }
}
