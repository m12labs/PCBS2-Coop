using System.Text.RegularExpressions;

namespace PCBS2Coop;

/// <summary>
/// Masks personal identifiers in text that goes into a diagnostics zip: IP addresses (loopback and 0.x stay, so
/// version numbers survive), Steam IDs, 32-hex Epic account/product user IDs, co-op player IDs, the config's PlayerId and
/// the Windows user name. Each distinct value gets the same alias everywhere in one zip, so lines can still be matched
/// up. Values that only look like IDs stay readable: the game build, a world's run ID, assembly IDs in stack traces,
/// Epic's own IDs of the game, and anything passed to <see cref="Keep"/>. Plain C# with no game types, so the tests
/// compile it too.
/// </summary>
internal sealed class Redactor
{
    private static readonly Regex Ipv4 = new(@"(?<![\d.])(\d{1,3})\.(\d{1,3})\.(\d{1,3})\.(\d{1,3})(?![\d.])", RegexOptions.Compiled);
    private static readonly Regex SteamId = new(@"(?<!\d)7656119\d{10}(?!\d)", RegexOptions.Compiled);
    private static readonly Regex Hex32 = new(@"(?<![0-9A-Za-z])[0-9A-Fa-f]{32}(?![0-9A-Za-z])", RegexOptions.Compiled);
    /// <summary>Player IDs in logs use their 8-hex short form after "player" or "player ID".</summary>
    private static readonly Regex ShortPlayer = new(@"(?i)(\bplayer(?:\s+id)?\s+)([0-9a-f]{8})(?![0-9a-z])", RegexOptions.Compiled);
    private static readonly Regex ConfigPlayerId = new(@"(?im)^([ \t]*PlayerId[ \t]*=[ \t]*)[^\r\n]*", RegexOptions.Compiled);
    private static readonly Regex UserPath = new(@"(?i)([\\/]Users[\\/])([^\\/\r\n""']+)", RegexOptions.Compiled);

    /// <summary>32-hex values that identify the game or a world, not a person: "game 0.1 (build)", "run (ID)",
    /// "in &lt;assembly ID&gt;" in Unity stack traces, and the game's Epic ProductId, SandboxId and DeploymentId.</summary>
    private static readonly Regex Readable = new(
        @"(?<=\bgame \S+ \()[0-9A-Fa-f]{32}(?=\))" +
        @"|(?<=\brun )[0-9A-Fa-f]{32}(?![0-9A-Za-z])" +
        @"|(?<=\bin <)[0-9A-Fa-f]{32}(?=>)" +
        @"|(?<=\b(?:ProductId|SandboxId|DeploymentId)=)[0-9A-Fa-f]{32}(?![0-9A-Za-z])",
        RegexOptions.Compiled);

    private const char TokenStart = '\u0001', TokenEnd = '\u0002';

    private readonly Dictionary<string, string> _aliases = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, int> _counts = new();
    private readonly List<(string Value, string Kind)> _known = new();
    private readonly List<string> _kept = new();

    /// <summary>Also mask this exact value (for example a full player ID) wherever it appears.</summary>
    public void Add(string value, string kind)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length < 4) return;
        if (_known.Exists(k => string.Equals(k.Value, value, StringComparison.OrdinalIgnoreCase))) return;
        _known.Add((value, kind));
        _known.Sort((a, b) => b.Value.Length.CompareTo(a.Value.Length));
    }

    /// <summary>Never mask this exact value, even where it contains a masked one (the mod's GUID holds its author's name).</summary>
    public void Keep(string value)
    {
        if (string.IsNullOrEmpty(value) || _kept.Exists(k => string.Equals(k, value, StringComparison.OrdinalIgnoreCase))) return;
        _kept.Add(value);
        _kept.Sort((a, b) => b.Length.CompareTo(a.Length));
    }

    /// <summary>Mask a co-op player ID in each of its written forms (full, 32-hex and the 8-hex log form).</summary>
    public void AddPlayer(Guid id)
    {
        if (id == Guid.Empty) return;
        var alias = Alias("player", id.ToString("N")[..8]);
        foreach (var form in new[] { id.ToString("D"), id.ToString("N"), id.ToString("N")[..8] })
            _aliases[form] = alias;
        Add(id.ToString("D"), "player");
        Add(id.ToString("N"), "player");
        Add(id.ToString("N")[..8], "player");
    }

    public string Mask(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        // Readable values are swapped for tokens no rule matches, then put back. Named methods, not lambdas:
        // Unity's interop exports its own NullableAttribute, which lambdas here can't use.
        var held = new List<string>();
        foreach (var value in _kept)
            if (text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
                text = Regex.Replace(text, Regex.Escape(value), Hold(held, value), RegexOptions.IgnoreCase);
        text = HoldReadable(text, held);

        foreach (var (value, kind) in _known)
            if (text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
                text = Regex.Replace(text, $"(?<![0-9A-Za-z]){Regex.Escape(value)}(?![0-9A-Za-z])", Alias(kind, value), RegexOptions.IgnoreCase);
        text = ConfigPlayerId.Replace(text, "${1}<hidden>");
        text = UserPath.Replace(text, "${1}<user>");
        text = SteamId.Replace(text, MaskSteamId);
        text = Hex32.Replace(text, MaskHex);
        text = ShortPlayer.Replace(text, MaskShortPlayer);
        text = Ipv4.Replace(text, MaskIp);

        for (var i = held.Count - 1; i >= 0; i--) text = text.Replace(Token(i), held[i]);
        return text;
    }

    private static string Token(int i) => $"{TokenStart}{i}{TokenEnd}";

    private static string Hold(List<string> held, string value)
    {
        held.Add(value);
        return Token(held.Count - 1);
    }

    private static string HoldReadable(string text, List<string> held)
    {
        var matches = Readable.Matches(text);
        if (matches.Count == 0) return text;
        var sb = new System.Text.StringBuilder(text.Length);
        var at = 0;
        foreach (Match m in matches)
        {
            sb.Append(text, at, m.Index - at).Append(Hold(held, m.Value));
            at = m.Index + m.Length;
        }
        return sb.Append(text, at, text.Length - at).ToString();
    }

    private string MaskSteamId(Match m) => Alias("steam-id", m.Value);
    private string MaskHex(Match m) => Alias("id", m.Value);
    private string MaskShortPlayer(Match m) => m.Groups[1].Value + Alias("player", m.Groups[2].Value);

    private string MaskIp(Match m)
    {
        var octets = new int[4];
        for (var i = 0; i < 4; i++)
            if (!int.TryParse(m.Groups[i + 1].Value, out octets[i]) || octets[i] > 255) return m.Value;
        if (octets[0] is 0 or 127) return m.Value;
        return Alias("ip", m.Value);
    }

    private string Alias(string kind, string value)
    {
        if (_aliases.TryGetValue(value, out var alias)) return alias;
        _counts.TryGetValue(kind, out var n);
        _counts[kind] = ++n;
        return _aliases[value] = $"<{kind}-{n}>";
    }
}
