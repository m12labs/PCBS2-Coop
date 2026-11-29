using BepInEx.Logging;

namespace PCBS2Coop;

/// <summary>The latest warnings and errors from every BepInEx log source, for the F1 panel.</summary>
internal sealed class RecentLog : ILogListener
{
    private const int Kept = 40;
    private static readonly object Gate = new();
    private static readonly Queue<string> Lines = new();
    private static RecentLog _installed;

    public LogLevel LogLevelFilter => LogLevel.Error | LogLevel.Warning | LogLevel.Fatal;

    public static void Install()
    {
        if (_installed != null) return;
        _installed = new RecentLog();
        BepInEx.Logging.Logger.Listeners.Add(_installed);
    }

    /// <summary>Newest last.</summary>
    public static List<string> Snapshot()
    {
        lock (Gate) return Lines.ToList();
    }

    public void LogEvent(object sender, LogEventArgs e)
    {
        if ((e.Level & LogLevelFilter) == 0) return;
        var text = $"{DateTime.Now:HH:mm:ss} [{e.Level} {e.Source?.SourceName}] {e.Data}";
        lock (Gate)
        {
            Lines.Enqueue(text);
            while (Lines.Count > Kept) Lines.Dequeue();
        }
    }

    public void Dispose() { }
}
