namespace PCBS2Coop.Network;

/// <summary>What a message to the player is about. Busy shows under the crosshair, the others in the toast.</summary>
public enum HudKind : byte { Info, Done, Busy, Refused, Failed }

public sealed record HudMessage(string Text, HudKind Kind, float Seconds);

/// <summary>
/// The messages on screen: one under the crosshair (Busy) and one toast, with a short queue behind it. A repeat restarts
/// the timer of what already shows and never stacks. Times are seconds of any clock that only goes forward.
/// </summary>
public sealed class HudQueue
{
    public const int MaxWaiting = 3, MaxRecent = 6;
    public const float MinShown = 1.5f, BusySeconds = 4f, Fade = 0.6f;

    private readonly List<HudMessage> _waiting = new();
    private readonly List<HudMessage> _recent = new();
    private HudMessage? _toast, _busy;
    private float _toastAt, _busyAt;

    /// <summary>The latest messages, newest last; a repeat moves to the end.</summary>
    public IReadOnlyList<HudMessage> Recent => _recent;
    public int Waiting => _waiting.Count;

    public void Post(string? text, HudKind kind, float seconds, float now)
    {
        text = text?.Trim() ?? "";
        if (text.Length == 0) return;
        var m = new HudMessage(text, kind, seconds);
        _recent.RemoveAll(r => r.Text == text);
        _recent.Add(m);
        if (_recent.Count > MaxRecent) _recent.RemoveAt(0);

        if (kind == HudKind.Busy) { _busy = m; _busyAt = now; return; }
        Advance(now);
        if (_toast == null) { Show(m, now); return; }
        if (_toast.Text == text) { _toast = m; _toastAt = now; return; }
        if (_waiting.Any(w => w.Text == text)) return;
        // A failure goes before anything that isn't one.
        var at = kind == HudKind.Failed ? _waiting.FindIndex(w => w.Kind != HudKind.Failed) : -1;
        if (at >= 0) _waiting.Insert(at, m); else _waiting.Add(m);
        if (_waiting.Count <= MaxWaiting) return;
        var drop = _waiting.FindIndex(w => w.Kind != HudKind.Failed);
        _waiting.RemoveAt(drop < 0 ? 0 : drop);
    }

    public HudMessage? Toast(float now) { Advance(now); return _toast; }
    public HudMessage? Crosshair(float now)
    {
        if (_busy != null && now - _busyAt >= _busy.Seconds) _busy = null;
        return _busy;
    }

    /// <summary>How visible each message is, 0 to 1: both fade out at the end of their time.</summary>
    public float ToastAlpha(float now) => Toast(now) is { } t ? Math.Clamp((_toastAt + t.Seconds - now) / Fade, 0f, 1f) : 0f;
    public float CrosshairAlpha(float now) => Crosshair(now) is { } b ? Math.Clamp((_busyAt + b.Seconds - now) / Fade, 0f, 1f) : 0f;

    public void Clear() { _waiting.Clear(); _recent.Clear(); _toast = _busy = null; }

    private void Show(HudMessage m, float now) { _toast = m; _toastAt = now; }

    private void Advance(float now)
    {
        if (_toast == null) return;
        // Something is waiting: the shown message gives way after a moment, a failure only at the end of its time.
        var hold = _waiting.Count > 0 && _toast.Kind != HudKind.Failed ? Math.Min(MinShown, _toast.Seconds) : _toast.Seconds;
        if (now - _toastAt < hold) return;
        _toast = null;
        if (_waiting.Count == 0) return;
        var next = _waiting[0]; _waiting.RemoveAt(0);
        Show(next, now);
    }
}

public enum HudTone : byte { Connected, Waiting, Working, OutOfSync }

/// <summary>The chip's words and the look of its first icon.</summary>
public readonly record struct HudChip(string Text, HudTone Tone)
{
    public static HudChip Of(bool host, bool worldStarted, bool joined, GuestState guest, bool sending, bool syncing, bool outOfSync)
    {
        if (syncing) return new("Syncing", HudTone.Working);
        if (outOfSync) return new("Out of sync", HudTone.OutOfSync);
        if (!host) return guest == GuestState.InWorld ? new("Host", HudTone.Connected) : new("Loading world", HudTone.Working);
        if (!worldStarted) return new("Loading world", HudTone.Working);
        if (!joined) return new("Waiting for Client", HudTone.Waiting);
        return guest switch
        {
            GuestState.InWorld => new("Client", HudTone.Connected),
            GuestState.Loading => new("Client is loading", HudTone.Working),
            _ => sending ? new("Sending world", HudTone.Working) : new("Client is joining", HudTone.Working),
        };
    }
}

/// <summary>Turns the reason a change was refused into the short text a player sees. The full reason stays in the log.</summary>
public static class HudWording
{
    /// <summary>What <paramref name="other"/> is doing on a PC from the shared facts ("installing a part here"), or null when
    /// that player isn't on one.</summary>
    public static string? Doing(ActorSlot other, ActivityWorld activity, ComponentEditWorld? edits)
    {
        if (edits?.Edits.FirstOrDefault(e => e.Actor == other) is { } edit)
            return edit.Gesture switch
            {
                EditGesture.Install => "installing a part here",
                EditGesture.Remove or EditGesture.RemoveDirect => "removing a part here",
                EditGesture.Connect or EditGesture.Unplug => "changing cables here",
                EditGesture.Power => "switching the power here",
                EditGesture.Water => "building water cooling here",
                EditGesture.Paste => edit.Part == "remove" ? "removing thermal paste here" : "applying thermal paste here",
                EditGesture.Clean => "cleaning this PC",
                _ => "changing this PC",
            };
        if (activity.Get(other) is not { } a) return null;
        if (a.Pending is { } p) return p.Kind == ActivityOperation.Move ? "moving this PC" : "changing this PC";
        return a.WorkingPc.IsNone ? null : "working on this PC";
    }

    private static readonly string[] Busy =
    {
        "PC is in use or has a pending operation", "PC is unavailable for work", "PC unavailable or actor already has", "Resource already in use",
        "The other player is changing a part of that PC", "The other player is building water cooling", "The other player is working on the thermal paste",
        "The other player is cleaning that PC", "That PC is being moved", "That PC has a pending edit", "Something is being changed on that PC",
    };

    private static readonly string[] Finishing =
    {
        "previous change is still finishing", "still showing the previous change", "is still moving", "pending operation first",
        "Your last order is still", "Your last purchase is still", "your last package or note action", "Still waiting for the host",
    };

    private static readonly string[] Loading =
    {
        "is missing on the host's game", "is still loading", "still appearing", "Objects are still loading", "isn't ready", "is not ready", "aren't ready", "are not bound yet",
        "is already bound", "co-op identity", "presence changed", "presence/activity changed", "isn't shown on the host's game", "wait for monitor activity", "isn't loaded on the host's game",
        "isn't on a bench on the host's game",
    };

    private static readonly string[] Changed =
    {
        "was just changed", "was just filled", "was just taken", "just changed", "That bench changed", "Someone else moved that PC", "Someone else took that PC",
        "changed before this request arrived",
    };

    private static readonly string[] Differs =
    {
        "The host's game shows", "changed on the host's game.", "is unknown on the host's game", "That isn't a case panel", "Unknown slot", "Unknown latch", "Unknown PC",
        "PC is unknown or retired", "That PC no longer exists",
    };

    private static readonly string[] Broken = { "Invalid ", "Host check failed", "Host BIOS check failed", "out of order", "doesn't match", "hasn't fully arrived", "Malformed" };

    /// <summary>The short text for a refusal and where it belongs. <paramref name="other"/> is the other player's label, and
    /// <paramref name="doing"/> what <see cref="Doing"/> found.</summary>
    public static (string Text, HudKind Kind) Refusal(string why, bool host, string? doing)
    {
        var other = host ? "Client" : "Host";
        why = Clean(why);
        if (why.StartsWith("Someone is using the ", StringComparison.Ordinal)) return (other + why["Someone".Length..].TrimEnd('.'), HudKind.Busy);
        if (why.StartsWith("Someone is decorating", StringComparison.Ordinal)) return (other + " is decorating the workshop", HudKind.Busy);
        if (why.StartsWith("The other player is working at that workstation", StringComparison.Ordinal)) return (other + " is working at this bench", HudKind.Busy);
        // This can be either player, also the one who asked.
        if (why.Contains("working on that job's PC", StringComparison.Ordinal)) return ("Someone is still working on that job's PC.", HudKind.Refused);
        if (Has(why, Busy)) return doing != null ? ($"{other} is {doing}", HudKind.Busy) : ("One moment, still finishing.", HudKind.Refused);
        if (Has(why, Finishing)) return ("One moment, still finishing.", HudKind.Refused);
        if (Has(why, Loading)) return (host || !why.Contains("host", StringComparison.OrdinalIgnoreCase) ? "Still loading. Try again in a moment." : "Still loading on the host. Try again.", HudKind.Refused);
        if (Has(why, Changed)) return (other + " just changed that", HudKind.Busy);
        if (Has(why, Differs)) return ("The two games don't match there. If it stays, type /sync.", HudKind.Refused);
        if (why.StartsWith("Not connected", StringComparison.OrdinalIgnoreCase)) return ("Not connected.", HudKind.Failed);
        if (why.Length == 0 || Has(why, Broken)) return ("That didn't work. Try again.", HudKind.Failed);
        return (Sentence(Names(why, other)), HudKind.Refused);
    }

    /// <summary>Use the other player's label in a text written for both.</summary>
    public static string Names(string text, string other) =>
        text.Replace("The other player", other).Replace("the other player", other).Replace("Someone ", other + " ");

    /// <summary>Drop the "name: " a rejecting handler puts in front of its reason. Reasons are sentences and a name is
    /// lower case, so a reason that contains a colon itself stays whole.</summary>
    public static string Clean(string? why)
    {
        why = (why ?? "").Trim();
        while (why.IndexOf(": ", StringComparison.Ordinal) is var at and > 0 and <= 24 && why[..at].All(c => char.IsLower(c) || c is '-' or ' '))
            why = why[(at + 2)..].Trim();
        return why;
    }

    public static string Sentence(string text)
    {
        text = text.Trim();
        if (text.Length == 0) return text;
        text = char.ToUpperInvariant(text[0]) + text[1..];
        return text[^1] is '.' or '!' or '?' or '…' ? text : text + ".";
    }

    private static bool Has(string text, string[] parts) => parts.Any(p => text.Contains(p, StringComparison.OrdinalIgnoreCase));
}
