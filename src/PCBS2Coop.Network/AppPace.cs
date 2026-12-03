namespace PCBS2Coop.Network;

/// <summary>The pace of an app that counts up once per drawn frame (the virus scanner). Both games must finish together
/// whatever their frame rates are, so in co-op it counts by the clock, at the speed it has at 60 frames a second.</summary>
public static class AppPace
{
    public const int StepsPerSecond = 60;

    /// <summary>How many steps to run now, after <paramref name="done"/> steps and this many seconds since the start.</summary>
    public static int Due(double elapsed, int done)
    {
        if (double.IsNaN(elapsed) || elapsed <= 0) return 0;
        return (int)Math.Clamp(Math.Floor(elapsed * StepsPerSecond) - done, 0, int.MaxValue);
    }

    /// <summary>The same number on both games for one shared PC, never 0 (which the game takes for "not set").</summary>
    public static uint Seed(ulong pc)
    {
        var hash = 2166136261u;
        for (var i = 0; i < 8; i++) hash = unchecked((hash ^ (byte)(pc >> (i * 8))) * 16777619u);
        return hash == 0 ? 1 : hash;
    }
}
