namespace PCBS2Coop.Network;

public enum HudIcon : byte { People, Spinner, Error, Warning, Lock, Check, Info, Panel }

/// <summary>
/// The HUD's icons as alpha masks, drawn at runtime: the game's font lacks most symbols and the plugin ships no image
/// files. Pure C#; shapes are in a 24-unit square with y downward, four by four samples per pixel.
/// </summary>
public static class HudIcons
{
    /// <summary>Corner radius of <see cref="HudIcon.Panel"/>, as a part of its size (for nine-slicing).</summary>
    public const float PanelCorner = 0.25f;

    /// <summary>Alpha (0 to 1) per pixel of a <paramref name="size"/> by <paramref name="size"/> image, top row first.</summary>
    public static float[] Coverage(HudIcon icon, int size)
    {
        const int ss = 4;
        var result = new float[size * size];
        for (var row = 0; row < size; row++)
            for (var col = 0; col < size; col++)
            {
                var sum = 0f;
                for (var s = 0; s < ss * ss; s++)
                    sum += Alpha(icon, (col + (s % ss + 0.5f) / ss) * 24 / size, (row + (s / ss + 0.5f) / ss) * 24 / size);
                result[row * size + col] = sum / (ss * ss);
            }
        return result;
    }

    private static float Alpha(HudIcon icon, float x, float y) => icon switch
    {
        HudIcon.People => On(Disc(x, y, 9, 8, 3.6f) || Shoulders(x, y, 9, 21, 7) ||
                             !Disc(x, y, 9, 8, 5f) && !Shoulders(x, y, 9, 21, 8.4f) && (Disc(x, y, 16.2f, 8.8f, 3.2f) || Shoulders(x, y, 16.4f, 21, 6.4f))),
        HudIcon.Spinner => Disc(x, y, 12, 12, 10) && !Disc(x, y, 12, 12, 7.2f) ? Arc(x, y) : 0,
        HudIcon.Error => On(Disc(x, y, 12, 12, 11) && !Mark(x, y, 6, 14, 17.6f)),
        HudIcon.Warning => On(Triangle(x, y) && !Mark(x, y, 8.4f, 15, 18.4f)),
        HudIcon.Lock => On(Box(x, y, 4.5f, 10.5f, 19.5f, 21.5f, 2) && !Disc(x, y, 12, 15.2f, 1.6f) && !Box(x, y, 11.2f, 15.2f, 12.8f, 18.4f, 0.4f) ||
                           y <= 10.5f && Ring(x, y, 12, 8, 5.4f, 3.2f) && y <= 8 || y is > 8 and <= 10.6f && MathF.Abs(x - 12) is >= 3.2f and <= 5.4f),
        HudIcon.Check => On(Disc(x, y, 12, 12, 11) && !Line(x, y, 7, 12.4f, 10.6f, 16, 1.2f) && !Line(x, y, 10.6f, 16, 17.2f, 8.6f, 1.2f)),
        HudIcon.Info => On(Disc(x, y, 12, 12, 11) && !Disc(x, y, 12, 7.2f, 1.5f) && !Box(x, y, 10.8f, 10.4f, 13.2f, 18, 0.8f)),
        _ => On(Box(x, y, 0, 0, 24, 24, 24 * PanelCorner)),
    };

    private static float On(bool inside) => inside ? 1 : 0;
    private static bool Disc(float x, float y, float cx, float cy, float r) => (x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r;
    private static bool Ring(float x, float y, float cx, float cy, float outer, float inner) => Disc(x, y, cx, cy, outer) && !Disc(x, y, cx, cy, inner);
    private static bool Shoulders(float x, float y, float cx, float bottom, float r) => y <= bottom && Disc(x, y, cx, bottom, r) && y >= bottom - r;

    private static bool Box(float x, float y, float left, float top, float right, float bottom, float radius)
    {
        if (x < left || x > right || y < top || y > bottom) return false;
        var dx = MathF.Max(MathF.Max(left + radius - x, x - (right - radius)), 0);
        var dy = MathF.Max(MathF.Max(top + radius - y, y - (bottom - radius)), 0);
        return dx * dx + dy * dy <= radius * radius;
    }

    private static bool Line(float x, float y, float ax, float ay, float bx, float by, float r)
    {
        var t = Math.Clamp(((x - ax) * (bx - ax) + (y - ay) * (by - ay)) / ((bx - ax) * (bx - ax) + (by - ay) * (by - ay)), 0, 1);
        return Disc(x, y, ax + t * (bx - ax), ay + t * (by - ay), r);
    }

    /// <summary>A "!": a stroke and a dot.</summary>
    private static bool Mark(float x, float y, float top, float bottom, float dot) => Box(x, y, 10.8f, top, 13.2f, bottom, 1) || Disc(x, y, 12, dot, 1.5f);

    /// <summary>A triangle with rounded corners: every point within one unit of the inner triangle.</summary>
    private static bool Triangle(float x, float y)
    {
        const float ax = 12, ay = 3.2f, bx = 21.6f, by = 20.4f, cx = 2.4f, cy = 20.4f;
        static float Side(float x, float y, float x0, float y0, float x1, float y1) => (x1 - x0) * (y - y0) - (y1 - y0) * (x - x0);
        if (Side(x, y, ax, ay, bx, by) >= 0 && Side(x, y, bx, by, cx, cy) >= 0 && Side(x, y, cx, cy, ax, ay) >= 0) return true;
        return Line(x, y, ax, ay, bx, by, 1.6f) || Line(x, y, bx, by, cx, cy, 1.6f) || Line(x, y, cx, cy, ax, ay, 1.6f);
    }

    /// <summary>The spinner's ring fades along its turn, so its rotation can be seen.</summary>
    private static float Arc(float x, float y)
    {
        var turn = MathF.Atan2(y - 12, x - 12) / (2 * MathF.PI);
        return turn < 0 ? turn + 1 : turn;
    }
}
