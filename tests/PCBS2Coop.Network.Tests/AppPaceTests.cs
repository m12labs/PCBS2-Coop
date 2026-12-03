using PCBS2Coop.Network;

/// <summary>The virus scanner's pace and number of files (0.114).</summary>
internal static class AppPaceTests
{
    public static void Run(Checker t)
    {
        t.Section("Virus scanner");
        // Seconds both games need for the same count, drawn at different frame rates.
        double Finish(int count, double fps)
        {
            var (done, frame) = (0, 0);
            while (done < count) { frame++; done += AppPace.Due(frame / fps, done); }
            return frame / fps;
        }
        double fast = Finish(1103, 144), slow = Finish(1103, 23.5);
        t.Check(Math.Abs(fast - slow) < 0.1 && Math.Abs(fast - 1103 / 60.0) < 0.1, $"a fast and a slow game finish together ({fast:F2} s, {slow:F2} s)");
        t.Check(AppPace.Due(1, 60) == 0 && AppPace.Due(1, 59) == 1 && AppPace.Due(2, 60) == 60, "steps follow the clock and catch up after a hitch");
        t.Check(AppPace.Due(0, 0) == 0 && AppPace.Due(-1, 0) == 0 && AppPace.Due(double.NaN, 0) == 0 && AppPace.Due(1, 90) == 0, "never back, never before the start");
        t.Check(AppPace.Seed(720) == AppPace.Seed(720) && AppPace.Seed(720) != AppPace.Seed(721), "one PC gives one number of files on both games");
        t.Check(Enumerable.Range(0, 5000).All(i => AppPace.Seed((ulong)i) != 0), "the seed is never 0, which means not set");
    }
}
