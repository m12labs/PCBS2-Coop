using BepInEx.Logging;
using PCBS2Coop.Network;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace PCBS2Coop;

/// <summary>
/// The co-op HUD (0.113, docs/hud-redesign.md; owner chose the corner chip on November 30, 2026).
/// <list type="bullet">
/// <item>Chip, top left: the other player or what the session waits for, a red "!" once this mod logged an error this
/// session, and a yellow triangle while this game is out of sync.</item>
/// <item>Under the crosshair: who is busy with what. Bottom centre: other messages, and a question until it is answered.</item>
/// <item>F6 held: the details panel. F8: sync (asks first), F9: no.</item>
/// </list>
/// The canvas has no raycaster and every graphic ignores the mouse: the HUD never takes a click from the game.
/// </summary>
internal sealed class CoopHud
{
    private const KeyCode DetailsKey = KeyCode.F6, SyncKey = KeyCode.F8, NoKey = KeyCode.F9;
    private const int IconPixels = 96;
    private const float DetailsRefresh = 0.5f, MaxToastText = 900f;

    private static readonly Color PanelColor = new(0x19 / 255f, 0x19 / 255f, 0x18 / 255f, 0.88f);
    private static readonly Color TextColor = Rgb(0xf1efe8), Muted = Rgb(0xb4b2a9), Red = Rgb(0xf09595), Yellow = Rgb(0xfac775), Green = Rgb(0x97c459), Blue = Rgb(0x85b7eb);

    private readonly CoopController _coop;
    private readonly ErrorCounter _errors = new();
    private readonly Dictionary<HudIcon, Sprite> _sprites = new();
    private GameObject _root;
    private Sprite _panel;
    private RectTransform _chip, _details;
    private Image _chipIcon, _errorIcon, _warningIcon;
    private TextMeshProUGUI _chipText, _detailsText;
    private Row _toast, _ask, _busy;
    private bool _wasRunning, _bindingChecked;
    private float _nextDetails;
    private string _chipLayout;
    private float _width = -1;

    public CoopHud(CoopController coop)
    {
        _coop = coop;
        BepInEx.Logging.Logger.Listeners.Add(_errors);
    }

    /// <summary>The yellow triangle is on screen (for the diagnostics probes).</summary>
    public bool OutOfSyncShown => _root != null && _chip.gameObject.activeInHierarchy && _warningIcon.gameObject.activeSelf;

    public void Update(bool inWorkshop)
    {
        var running = _coop.Session.IsRunning;
        if (running != _wasRunning)
        {
            _wasRunning = running;
            if (running) _errors.Reset();
        }
        var inSession = running && inWorkshop;
        var now = Time.realtimeSinceStartup;
        if (inSession) { CheckBindings(); Keys(); }

        var toast = inSession || !running ? _coop.Messages.Toast(now) : null;
        if (_root == null && (inSession || toast != null) && !Build()) return;
        if (_root == null) return;
        Fit();
        _toast.Show(toast, _coop.Messages.ToastAlpha(now));
        _busy.Show(inSession ? _coop.Messages.Crosshair(now) : null, _coop.Messages.CrosshairAlpha(now));
        var ask = inSession && _coop.Question is { } q ? new HudMessage(q, HudKind.Info, 0) : null;
        _ask.Show(ask, 1);
        _toast.Place(ask != null ? 132 + _ask.Height + 12 : 132);
        _chip.gameObject.SetActive(inSession);
        if (inSession) UpdateChip();
        UpdateDetails(inSession && CoopRunner.Instance.Chat?.Typing != true && KeyHeld(DetailsKey), now);
    }

    // ---------------- keys ----------------

    private void Keys()
    {
        if (CoopRunner.Instance.Chat?.Typing == true) return;
        if (Ui.KeyDown(SyncKey)) _coop.SyncKey();
        if (Ui.KeyDown(NoKey)) _coop.NoKey();
    }

    private static bool _keyHeldFailed;
    private static bool KeyHeld(KeyCode key)
    {
        if (!_keyHeldFailed)
            try { return Input.GetKey(key); }
            catch (Exception e) { _keyHeldFailed = true; Plugin.Logger.LogWarning("[hud] Unity key input unavailable, using Rewired: " + e.Message); }
        try { return Rewired.ReInput.isReady && Rewired.ReInput.controllers.Keyboard.GetKey(key); }
        catch { return false; }
    }

    /// <summary>Say once in the log if the player has given one of the HUD's keys to the game (both actions would run).</summary>
    private void CheckBindings()
    {
        if (_bindingChecked) return;
        _bindingChecked = true;
        try
        {
            var inputs = PCBSInput.m_keyboardInputs;
            if (inputs == null) return;
            foreach (var input in inputs)
                if (input != null && input.GetCurrentKeyMapping() is (DetailsKey or SyncKey or NoKey) and var key)
                    Plugin.Logger.LogWarning($"[hud] {key} is also bound to the game's '{input.ActionID}' action.");
        }
        catch (Exception e) { Plugin.Logger.LogInfo("[hud] could not read the game's key bindings: " + e.Message); }
    }

    // ---------------- chip ----------------

    private void UpdateChip()
    {
        var chip = _coop.Chip;
        var icon = chip.Tone == HudTone.Working ? HudIcon.Spinner : HudIcon.People;
        _chipIcon.sprite = _sprites[icon];
        _chipIcon.color = chip.Tone switch { HudTone.Connected => Green, HudTone.Working => Blue, _ => Muted };
        _chipIcon.rectTransform.localRotation = Quaternion.Euler(0, 0, icon == HudIcon.Spinner ? -Time.realtimeSinceStartup % 1f * 360f : 0);
        var error = _errors.Count > 0 || _coop.SaveError != null;
        var warning = _coop.OutOfSync != null;

        var layout = $"{chip.Text}|{error}|{warning}";
        if (layout == _chipLayout) return;
        _chipLayout = layout;
        _errorIcon.gameObject.SetActive(error);
        _warningIcon.gameObject.SetActive(warning);
        var x = 14f;
        At(_chipIcon.rectTransform, x, 30); x += 30 + 12;
        var width = Mathf.Ceil(_chipText.GetPreferredValues(chip.Text, 10000, 10000).x) + 2;
        _chipText.text = chip.Text;
        At(_chipText.rectTransform, x, width, 40); x += width;
        if (warning) { x += 14; At(_warningIcon.rectTransform, x, 30); x += 30; }
        if (error) { x += warning ? 8 : 14; At(_errorIcon.rectTransform, x, 30); x += 30; }
        _chip.sizeDelta = new Vector2(x + 14, 50);
    }

    /// <summary>Left to right inside the chip, centred on its height.</summary>
    private static void At(RectTransform rt, float x, float width, float height = -1)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f); // the spinner turns around its middle
        rt.anchoredPosition = new Vector2(x + width / 2, 0);
        rt.sizeDelta = new Vector2(width, height < 0 ? width : height);
    }

    // ---------------- details ----------------

    private void UpdateDetails(bool show, float now)
    {
        if (_details.gameObject.activeSelf != show) { _details.gameObject.SetActive(show); _nextDetails = 0; }
        if (!show || now < _nextDetails) return;
        _nextDetails = now + DetailsRefresh;
        var text = DetailsText();
        var height = Mathf.Min(Mathf.Ceil(_detailsText.GetPreferredValues(text, 860, 10000).y) + 44, 840);
        _detailsText.text = text;
        _details.sizeDelta = new Vector2(904, height);
    }

    private string DetailsText()
    {
        var s = _coop.Session;
        var lines = new List<string>
        {
            $"PCBS2 Coop {ModVersion.Value}   ·   You are the {(s.Role == Role.Host ? "host" : "client")}   ·   {(s.TransportName is "Steam" or "Epic" ? s.TransportName : s.Role == Role.Host ? "LAN, port " + s.Port : "LAN")}",
            $"{_coop.PeerLabel}: {(!s.IsJoined ? "not here" : s.GuestState == GuestState.InWorld ? "in the world" : "loading")}{(s.IsJoined && s.PingMs >= 0 ? $", {s.PingMs} ms" : "")}",
        };
        if (_coop.OutOfSync is { } why) { lines.Add(""); lines.Add("Out of sync: " + why); }
        if (_coop.SaveError is { } save) { lines.Add(""); lines.Add("Saving failed: " + save); }
        var (count, recent) = _errors.Read();
        lines.Add("");
        lines.Add(count == 0 ? "No errors this session." : $"{count} error{(count == 1 ? "" : "s")} this session (details in BepInEx/LogOutput.log):");
        lines.AddRange(recent.Select(e => "  " + e));
        if (s.IsJoined && s.Warnings.Count > 0)
        {
            lines.Add("");
            lines.Add("Worth knowing:");
            lines.AddRange(s.Warnings.Select(w => "  " + w));
        }
        if (_coop.Messages.Recent.Count > 0)
        {
            lines.Add("");
            lines.Add("Latest messages:");
            lines.AddRange(_coop.Messages.Recent.Reverse().Select(m => "  " + m.Text));
        }
        lines.Add("");
        lines.Add("F8 sync both games   ·   Enter chat   ·   /help commands");
        return string.Join("\n", lines);
    }

    // ---------------- building ----------------

    private bool Build()
    {
        TMP_Text style = null;
        foreach (var t in Object.FindObjectsOfType<TextMeshProUGUI>())
            if (t.font != null) { style = t; break; }
        if (style == null) return false;

        foreach (var icon in Enum.GetValues<HudIcon>()) _sprites[icon] = MakeSprite(icon, icon == HudIcon.Panel ? 32 : IconPixels);
        _panel = _sprites[HudIcon.Panel];

        _root = new GameObject("PCBS2Coop HUD");
        Object.DontDestroyOnLoad(_root);
        var canvas = _root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5000;
        Scale(_root);

        _chip = Panel("Chip", new Vector2(0, 1), new Vector2(16, -16));
        _chipIcon = Icon(_chip, HudIcon.People, Muted);
        _chipText = Text(_chip, style, 26, TextAlignmentOptions.MidlineLeft);
        _warningIcon = Icon(_chip, HudIcon.Warning, Yellow);
        _errorIcon = Icon(_chip, HudIcon.Error, Red);

        _toast = new Row(this, style, "Toast", new Vector2(0.5f, 0), new Vector2(0, 132), 28);
        _ask = new Row(this, style, "Question", new Vector2(0.5f, 0), new Vector2(0, 132), 28);
        _busy = new Row(this, style, "Busy", new Vector2(0.5f, 0.5f), new Vector2(0, -28), 26, pivotTop: true);

        _details = Panel("Details", new Vector2(0.5f, 1), new Vector2(0, -120));
        _detailsText = Text(_details, style, 24, TextAlignmentOptions.TopLeft);
        Ui.Stretch(_detailsText.rectTransform, 22, 20);
        _detailsText.enableWordWrapping = true;
        _detailsText.overflowMode = TextOverflowModes.Truncate;
        _details.gameObject.SetActive(false);
        _chip.gameObject.SetActive(false);
        return true;
    }

    /// <summary>Sizes are for a 1920x1080 window and follow the window's height.</summary>
    internal static void Scale(GameObject canvas)
    {
        var scaler = canvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1;
    }

    /// <summary>Text measured at one canvas scale can be off at another: lay out again after the window's size changed.</summary>
    private void Fit()
    {
        var width = Screen.width * 10000f + Screen.height;
        if (width == _width) return;
        _width = width;
        _chipLayout = null; _nextDetails = 0;
        _toast.Reset(); _ask.Reset(); _busy.Reset();
    }

    private RectTransform Panel(string name, Vector2 corner, Vector2 offset)
    {
        var rt = Ui.NewRect(name, _root.transform);
        rt.anchorMin = rt.anchorMax = rt.pivot = corner;
        rt.anchoredPosition = offset;
        var image = rt.gameObject.AddComponent<Image>();
        image.sprite = _panel;
        image.type = Image.Type.Sliced;
        image.color = PanelColor;
        image.raycastTarget = false;
        return rt;
    }

    private Image Icon(Transform parent, HudIcon icon, Color color)
    {
        var image = Ui.NewRect(icon.ToString(), parent).gameObject.AddComponent<Image>();
        image.sprite = _sprites[icon];
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static TextMeshProUGUI Text(Transform parent, TMP_Text style, float size, TextAlignmentOptions align)
    {
        var text = Ui.NewText("Text", parent, style, "", size, align);
        text.richText = false;
        text.color = TextColor;
        return text;
    }

    private static Sprite MakeSprite(HudIcon icon, int size)
    {
        var alpha = HudIcons.Coverage(icon, size);
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "PCBS2Coop " + icon, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
                tex.SetPixel(x, size - 1 - y, new Color(1, 1, 1, alpha[y * size + x]));
        tex.Apply(false);
        tex.hideFlags = HideFlags.HideAndDontSave; // a scene load unloads what only managed code refers to
        var edge = icon == HudIcon.Panel ? size * HudIcons.PanelCorner : 0;
        var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(edge, edge, edge, edge));
        sprite.hideFlags = HideFlags.HideAndDontSave;
        return sprite;
    }

    private static Color Rgb(int rgb) => new((rgb >> 16 & 255) / 255f, (rgb >> 8 & 255) / 255f, (rgb & 255) / 255f, 1);

    /// <summary>A panel with an icon and a text that fits its message.</summary>
    private sealed class Row
    {
        private readonly CoopHud _hud;
        private readonly RectTransform _rt;
        private readonly CanvasGroup _group;
        private readonly Image _icon;
        private readonly TextMeshProUGUI _text;
        private string _shown;

        public Row(CoopHud hud, TMP_Text style, string name, Vector2 anchor, Vector2 offset, float size, bool pivotTop = false)
        {
            _hud = hud;
            _rt = hud.Panel(name, anchor, offset);
            if (pivotTop) _rt.pivot = new Vector2(0.5f, 1);
            _group = _rt.gameObject.AddComponent<CanvasGroup>();
            _group.blocksRaycasts = false;
            _icon = hud.Icon(_rt, HudIcon.Info, Blue);
            _text = CoopHud.Text(_rt, style, size, TextAlignmentOptions.MidlineLeft);
            _text.enableWordWrapping = true;
            _rt.gameObject.SetActive(false);
        }

        public float Height => _rt.sizeDelta.y;
        public void Place(float y) => _rt.anchoredPosition = new Vector2(0, y);
        public void Reset() => _shown = null;

        public void Show(HudMessage m, float alpha)
        {
            if (_rt.gameObject.activeSelf != (m != null)) _rt.gameObject.SetActive(m != null);
            if (m == null) { _shown = null; return; }
            _group.alpha = alpha;
            var key = m.Kind + m.Text;
            if (key == _shown) return;
            _shown = key;
            var (icon, color) = m.Kind switch
            {
                HudKind.Done => (HudIcon.Check, Green), HudKind.Busy => (HudIcon.Lock, Yellow), HudKind.Refused => (HudIcon.Info, Yellow),
                HudKind.Failed => (HudIcon.Error, Red), _ => (HudIcon.Info, Blue),
            };
            _icon.sprite = _hud._sprites[icon];
            _icon.color = color;
            var one = _text.GetPreferredValues(m.Text, 10000, 10000);
            var width = Mathf.Min(Mathf.Ceil(one.x) + 4, MaxToastText);
            var height = Mathf.Ceil(_text.GetPreferredValues(m.Text, width, 10000).y);
            _text.text = m.Text;
            At(_icon.rectTransform, 16, 30);
            At(_text.rectTransform, 16 + 30 + 12, width, height);
            _rt.sizeDelta = new Vector2(16 + 30 + 12 + width + 18, Mathf.Max(height, 30) + 20);
        }
    }

    /// <summary>Counts the errors this mod logs. The game and other plugins log errors at every start; those don't count.
    /// Log events come from any thread.</summary>
    private sealed class ErrorCounter : ILogListener
    {
        private const int Kept = 4, MaxLine = 150;
        private readonly object _gate = new();
        private readonly Queue<string> _lines = new();
        private int _count;

        public LogLevel LogLevelFilter => LogLevel.Error | LogLevel.Fatal;
        public int Count { get { lock (_gate) return _count; } }
        public (int Count, List<string> Lines) Read() { lock (_gate) return (_count, _lines.ToList()); }
        public void Reset() { lock (_gate) { _count = 0; _lines.Clear(); } }

        public void LogEvent(object sender, LogEventArgs e)
        {
            if ((e.Level & LogLevelFilter) == 0 || !ReferenceEquals(e.Source, Plugin.Logger)) return;
            var text = (e.Data?.ToString() ?? "").Split('\n')[0].Trim();
            if (text.Length > MaxLine) text = text[..MaxLine] + "…";
            lock (_gate)
            {
                _count++;
                _lines.Enqueue(text);
                while (_lines.Count > Kept) _lines.Dequeue();
            }
        }

        public void Dispose() { }
    }
}
