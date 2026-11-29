using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using BepInEx;
using PCBS2Coop.Network;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PCBS2Coop;

/// <summary>
/// The live summary the F1 panel shows and the diagnostics zip. Game state is read on the main thread; files are copied
/// and compressed on a worker thread so the game keeps running. Text is masked with <see cref="Redactor"/>; save files
/// go in unchanged.
/// </summary>
internal static class DiagnosticsReport
{
    /// <summary>Text files larger than this keep only their end.</summary>
    private const long MaxTextBytes = 16L << 20;
    /// <summary>Save files stop being added past this total.</summary>
    private const long MaxSaveBytes = 300L << 20;

    public static string ReportsDir => Path.Combine(Diagnostics.Dir, "reports");

    public static string Summary(CoopRunner r)
    {
        var sb = new StringBuilder();
        var coop = r.Coop;
        var s = coop.Session;
        sb.AppendLine($"PCBS2 Coop {ModVersion.Value} · {DateTime.Now:yyyy-MM-dd HH:mm:ss} (UTC {DateTime.UtcNow:HH:mm:ss})");
        Line(sb, "Game", () => $"{GameInfo.ReadGame()} · {GameInfo.ReadContent()} · Unity {Application.unityVersion}");
        Line(sb, "System", () => $"{SystemInfo.operatingSystem} · {SystemInfo.graphicsDeviceName} · {SystemInfo.systemMemorySize} MB RAM");
        Line(sb, "Scene", () => $"{r.Scene}{(DiagnosticsHooks.TestRun ? " · test run" : "")} · {Time.realtimeSinceStartup:F0} s since start · {1f / Mathf.Max(Time.smoothDeltaTime, 0.0001f):F0} fps");
        Line(sb, "Connection", () =>
            $"{CoopSettings.Method} · Epic {(EosBootstrap.Available ? "available" : EosBootstrap.Reason)} · Steam {(SteamBootstrap.Service?.Available == true ? "available" : SteamBootstrap.Reason)}");
        Line(sb, "Session", () => !s.IsRunning ? "not in co-op" :
            $"{s.Role} over {s.TransportName} · {coop.StatusLine}{coop.ProblemSummary} · joined {s.IsJoined} · guest {s.GuestState} · ping {s.PingMs} ms");
        if (s.IsRunning)
        {
            Line(sb, "This game", () => s.LocalIdentity?.ToString() ?? "none");
            Line(sb, "Other game", () => s.RemoteIdentity?.ToString() ?? "none");
            Line(sb, "World", () => $"{Diagnostics.WorldSummary(coop)} · ready {coop.WorldReady}{(coop.WorldReady ? "" : " (waiting for " + coop.WorldWaiting + ")")}");
            Line(sb, "Sync", () => $"out of sync: {coop.OutOfSync ?? "no"} · syncing {coop.SyncRunning}");
            foreach (var w in s.Warnings) sb.AppendLine("Warning: " + w);
        }
        Line(sb, "Saves", () => $"{CoopSaves.Current} · {CoopSaves.Kind} · world {CoopSaves.WorldStem ?? "none"} · folder {CoopSaves.CoopDir}");
        if (coop.LastFailure != null) sb.AppendLine("Last failure: " + coop.LastFailure);
        if (coop.ActiveNotice != null) sb.AppendLine("Notice: " + coop.ActiveNotice);
        return sb.ToString();
    }

    /// <summary>Collect what the zip needs on the main thread, then write it on a worker. The task's result is the zip path.</summary>
    public static Task<string> SaveZip(CoopRunner r)
    {
        var redactor = new Redactor();
        var s = r.Coop.Session;
        if (s.LocalIdentity is { } local) redactor.AddPlayer(local.Player.Value);
        if (s.RemoteIdentity is { } remote) redactor.AddPlayer(remote.Player.Value);
        redactor.Add(Environment.UserName, "user");
        redactor.Add(Environment.MachineName, "machine");
        redactor.Keep(Plugin.Guid);
        redactor.Keep(DiagnosticsHooks.PluginGuid);

        var stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
        var texts = new List<(string Name, string Text)>
        {
            ("summary.txt", Summary(r) + "\nRecent warnings and errors:\n" + string.Join("\n", RecentLog.Snapshot())),
            ("census.txt", Safe(() => Diagnostics.Census("report"))),
        };
        var textFiles = new List<(string Name, string Path)>();
        foreach (var log in Directory.GetFiles(Paths.BepInExRootPath, "LogOutput*.log")) textFiles.Add(("logs/" + Path.GetFileName(log), log));
        var unityLog = Safe(() => Application.consoleLogPath);
        if (!string.IsNullOrEmpty(unityLog))
        {
            textFiles.Add(("logs/" + Path.GetFileName(unityLog), unityLog));
            var previous = Path.Combine(Path.GetDirectoryName(unityLog) ?? "", "Player-prev.log");
            textFiles.Add(("logs/Player-prev.log", previous));
        }
        textFiles.Add(("config/" + Plugin.Guid + ".cfg", Path.Combine(Paths.ConfigPath, Plugin.Guid + ".cfg")));
        var saves = Safe(SaveFiles) ?? new List<string>();
        var modDir = Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
        var file = Path.Combine(ReportsDir, $"PCBS2Coop-diagnostics-{stamp}.zip");

        return Task.Run(() =>
        {
            Directory.CreateDirectory(ReportsDir);
            var temp = file + ".part";
            using (var zip = ZipFile.Open(temp, ZipArchiveMode.Create))
            {
                var notes = new StringBuilder();
                var written = new StringBuilder();
                foreach (var (name, text) in texts) Add(zip, name, redactor.Mask(text));
                foreach (var (name, path) in textFiles)
                {
                    try
                    {
                        if (!File.Exists(path)) continue;
                        // An old log (say a second game's LogOutput.1.log from another day) is easy to mistake for this run's.
                        written.AppendLine($"  {name,-34} last written {File.GetLastWriteTime(path):yyyy-MM-dd HH:mm:ss}");
                        Add(zip, name, redactor.Mask(ReadText(path)));
                    }
                    catch (Exception e) { notes.AppendLine($"{name}: not read ({e.Message})"); }
                }
                Add(zip, "files.txt", redactor.Mask(ModFiles(modDir)));
                long saveBytes = 0;
                foreach (var save in saves)
                {
                    try
                    {
                        var length = new FileInfo(save).Length;
                        if (saveBytes + length > MaxSaveBytes) { notes.AppendLine($"saves/{Path.GetFileName(save)}: left out (over {MaxSaveBytes >> 20} MB of saves)"); continue; }
                        using var source = new FileStream(save, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                        using var target = zip.CreateEntry("saves/" + Path.GetFileName(save)).Open();
                        source.CopyTo(target);
                        saveBytes += length;
                    }
                    catch (Exception e) { notes.AppendLine($"saves/{Path.GetFileName(save)}: not read ({e.Message})"); }
                }
                Add(zip, "README.txt", Readme(saves.Count, written.ToString(), redactor.Mask(notes.ToString())));
            }
            File.Move(temp, file, true);
            return file;
        });
    }

    /// <summary>The save pair being played; otherwise the newest paired save of each mode.</summary>
    private static List<string> SaveFiles()
    {
        var files = new List<string>();
        void Pair(string save)
        {
            if (save == null || !File.Exists(save) || files.Contains(save)) return;
            files.Add(save);
            if (File.Exists(save + CoopSavePair.Extension)) files.Add(save + CoopSavePair.Extension);
        }
        switch (CoopSaves.Current)
        {
            case CoopSaves.Mode.Host when CoopSaves.WorldStem != null:
                foreach (var f in CoopSaves.WorldSaves(CoopSaves.Kind))
                    if (string.Equals(CoopWorldNames.StemOf(f.Name), CoopSaves.WorldStem, StringComparison.OrdinalIgnoreCase)) Pair(f.FullName);
                break;
            case CoopSaves.Mode.Guest:
                foreach (var dir in new[] { CoopSaves.GuestSessionDir, CoopSaves.JoinedDir })
                    if (Directory.Exists(dir))
                        foreach (var f in new DirectoryInfo(dir).GetFiles().Where(f => !f.Name.EndsWith(CoopSavePair.Extension, StringComparison.OrdinalIgnoreCase))
                                     .OrderByDescending(f => f.LastWriteTimeUtc).Take(2))
                            Pair(f.FullName);
                break;
            default:
                foreach (var mode in new[] { CoopGameMode.FreeBuild, CoopGameMode.Career })
                    Pair(CoopSaves.WorldSaves(mode).FirstOrDefault()?.FullName);
                break;
        }
        return files;
    }

    private static string ModFiles(string dir)
    {
        var sb = new StringBuilder("Files next to PCBS2Coop.dll (bytes, SHA-256, last written UTC):\n");
        if (dir == null || !Directory.Exists(dir)) return sb.AppendLine("folder not found").ToString();
        foreach (var path in Directory.GetFiles(dir, "*", SearchOption.AllDirectories).OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
        {
            var info = new FileInfo(path);
            string hash;
            try
            {
                using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var sha = SHA256.Create();
                hash = Convert.ToHexString(sha.ComputeHash(stream));
            }
            catch (Exception e) { hash = "unreadable: " + e.Message; }
            sb.AppendLine($"{Path.GetRelativePath(dir, path)}  {info.Length}  {hash}  {info.LastWriteTimeUtc:yyyy-MM-dd HH:mm:ss}");
        }
        return sb.ToString();
    }

    private static string Readme(int saves, string written, string notes) =>
        $"PCBS2 Coop diagnostics {ModVersion.Value}, saved {DateTime.Now:yyyy-MM-dd HH:mm:ss}.\n\n" +
        "summary.txt  session, world and sync state at the moment of saving, plus recent warnings and errors\n" +
        "census.txt   scene, save folder and workbench state\n" +
        "logs/        BepInEx and Unity logs (a log written long before the zip is from an earlier session)\n" +
        "config/      PCBS2 Coop settings\n" +
        "files.txt    installed mod files with hashes\n" +
        $"saves/       {saves} co-op save file(s): the world being played, or the newest of each mode\n\n" +
        (written.Length > 0 ? "Logs and settings, local time:\n" + written + "\n" : "") +
        "In the text files IP addresses, Steam and Epic IDs, co-op player IDs, the PC name and the Windows user name are " +
        "replaced by <ip-1>, <steam-id-1>, <player-1> and similar. The same value has the same name in every file of this zip. " +
        "The game build, world run IDs and the game's own Epic IDs stay readable. " +
        "Save files are included unchanged; they hold the world and the player names and IDs of its members.\n" +
        (notes.Length > 0 ? "\nNot included:\n" + notes : "");

    private static string ReadText(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        var cut = stream.Length > MaxTextBytes;
        if (cut) stream.Seek(-MaxTextBytes, SeekOrigin.End);
        using var reader = new StreamReader(stream, Encoding.UTF8, true);
        var text = reader.ReadToEnd();
        return cut ? $"[only the last {MaxTextBytes >> 20} MB of this file]\n" + text : text;
    }

    private static void Add(ZipArchive zip, string name, string text)
    {
        using var writer = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false));
        writer.Write(text ?? "");
    }

    private static void Line(StringBuilder sb, string label, Func<string> value)
    {
        string text;
        try { text = value(); }
        catch (Exception e) { text = $"unavailable ({e.GetType().Name}: {e.Message})"; }
        sb.AppendLine($"{label}: {text}");
    }

    private static T Safe<T>(Func<T> read) where T : class
    {
        try { return read(); }
        catch (Exception e) { Plugin.Logger.LogWarning("[diagnostics] " + e.Message); return null; }
    }
}
