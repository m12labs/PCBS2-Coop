using System.Diagnostics;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace PCBS2Coop;

/// <summary>
/// The F1 diagnostics panel, on the main menu and in the workshop. The game keeps running underneath and keeps its
/// controls: the panel only reads state. Its actions work from the keyboard (F2 zip, F3 census, F4 folder, F1 close)
/// and, where the game shows the mouse cursor (menus, pause menu), from its buttons.
/// </summary>
internal sealed class DiagnosticsPanel
{
    private const float RefreshSeconds = 0.5f;
    private const int ErrorLines = 8;

    private GameObject _root;
    private TextMeshProUGUI _body, _status;
    private bool _open;
    private float _nextRefresh;
    private Task<string> _saving;
    private string _lastZip;
    private Redactor _redactor = new();

    public void Update(CoopRunner r)
    {
        if (r.Chat?.Typing == true) return;
        if (Ui.KeyDown(KeyCode.F1)) Toggle();
        if (!_open) return;
        if (_root == null && !Build()) return;
        if (Ui.KeyDown(KeyCode.F2)) SaveZip(r);
        if (Ui.KeyDown(KeyCode.F3)) WriteCensus();
        if (Ui.KeyDown(KeyCode.F4)) OpenFolder();
        FinishSave();
        if (Time.unscaledTime >= _nextRefresh) Refresh(r);
    }

    private void Toggle()
    {
        _open = !_open;
        if (_open) { _redactor = new Redactor(); _nextRefresh = 0; }
        _root?.SetActive(_open);
    }

    private void Refresh(CoopRunner r)
    {
        _nextRefresh = Time.unscaledTime + RefreshSeconds;
        var errors = RecentLog.Snapshot();
        var recent = errors.Count == 0 ? "none" : string.Join("\n", errors.Skip(Math.Max(0, errors.Count - ErrorLines)));
        var s = r.Coop.Session;
        if (s.LocalIdentity is { } local) _redactor.AddPlayer(local.Player.Value);
        if (s.RemoteIdentity is { } remote) _redactor.AddPlayer(remote.Player.Value);
        _body.text = _redactor.Mask(DiagnosticsReport.Summary(r) + "\nRecent warnings and errors:\n" + recent);
    }

    private void SaveZip(CoopRunner r)
    {
        if (_saving != null) return;
        try
        {
            _saving = DiagnosticsReport.SaveZip(r);
            SetStatus("Saving diagnostics zip…");
        }
        catch (Exception e) { SetStatus("Couldn't save the zip: " + e.Message); Plugin.Logger.LogError(e); }
    }

    private void FinishSave()
    {
        if (_saving == null || !_saving.IsCompleted) return;
        if (_saving.IsCompletedSuccessfully)
        {
            _lastZip = _saving.Result;
            SetStatus("Saved " + Path.GetFileName(_lastZip) + " · F4 opens the folder. Send it with a description of what happened.");
            Plugin.Logger.LogInfo("Diagnostics zip saved: " + _lastZip);
        }
        else
        {
            var e = _saving.Exception?.GetBaseException();
            SetStatus("Couldn't save the zip: " + e?.Message);
            Plugin.Logger.LogError("Diagnostics zip failed: " + e);
        }
        _saving = null;
    }

    private void WriteCensus()
    {
        try { SetStatus("Census written: " + Path.GetFileName(Diagnostics.WriteCensus("panel"))); }
        catch (Exception e) { SetStatus("Couldn't write the census: " + e.Message); Plugin.Logger.LogError(e); }
    }

    private void OpenFolder()
    {
        try
        {
            Directory.CreateDirectory(DiagnosticsReport.ReportsDir);
            var args = _lastZip != null && File.Exists(_lastZip) ? $"/select,\"{_lastZip}\"" : $"\"{DiagnosticsReport.ReportsDir}\"";
            Process.Start(new ProcessStartInfo("explorer.exe", args) { UseShellExecute = true });
        }
        catch (Exception e) { SetStatus("Couldn't open the folder: " + e.Message); }
    }

    private void SetStatus(string text)
    {
        if (_status != null) _status.text = text;
    }

    private bool Build()
    {
        TMP_Text style = null;
        foreach (var t in Object.FindObjectsOfType<TextMeshProUGUI>())
            if (t.font != null) { style = t; break; }
        if (style == null) return false;

        _root = new GameObject("PCBS2Coop Diagnostics");
        Object.DontDestroyOnLoad(_root);
        var canvas = _root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 6000;
        var scaler = _root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        _root.AddComponent<GraphicRaycaster>();

        var panel = Ui.NewRect("Panel", _root.transform);
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(1, 1);
        panel.anchoredPosition = new Vector2(-24, -90);
        panel.sizeDelta = new Vector2(940, 760);
        panel.gameObject.AddComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 0.92f);

        var title = Ui.NewText("Title", panel, style, "PCBS2 Coop diagnostics", 26, TextAlignmentOptions.TopLeft);
        Top(title.rectTransform, 18, 40);
        title.color = Color.white;
        var keys = Ui.NewText("Keys", panel, style, "F2 save diagnostics zip · F3 write census · F4 open folder · F1 close", 17, TextAlignmentOptions.TopLeft);
        Top(keys.rectTransform, 56, 26);
        keys.color = new Color(0.7f, 0.8f, 1f);

        _body = Ui.NewText("Body", panel, style, "", 17, TextAlignmentOptions.TopLeft);
        var body = _body.rectTransform;
        body.anchorMin = new Vector2(0, 0); body.anchorMax = new Vector2(1, 1);
        body.offsetMin = new Vector2(20, 120); body.offsetMax = new Vector2(-20, -92);
        _body.enableWordWrapping = true;
        _body.overflowMode = TextOverflowModes.Truncate;
        _body.richText = false;
        _body.color = new Color(0.92f, 0.92f, 0.92f);

        _status = Ui.NewText("Status", panel, style, "Nothing is sent anywhere: a zip stays on this PC until you send it.", 17, TextAlignmentOptions.BottomLeft);
        var status = _status.rectTransform;
        status.anchorMin = new Vector2(0, 0); status.anchorMax = new Vector2(1, 0); status.pivot = new Vector2(0, 0);
        status.anchoredPosition = new Vector2(20, 74); status.sizeDelta = new Vector2(-40, 40);
        _status.enableWordWrapping = true;
        _status.color = new Color(1f, 0.85f, 0.45f);

        var x = 20f;
        foreach (var (label, action) in new (string, Action)[]
                 {
                     ("Save zip (F2)", () => SaveZip(CoopRunner.Instance)), ("Census (F3)", WriteCensus),
                     ("Open folder (F4)", OpenFolder), ("Close (F1)", Toggle),
                 })
            x += Button(panel, style, label, action, x) + 12;
        _root.SetActive(_open);
        return true;
    }

    private static float Button(RectTransform panel, TMP_Text style, string label, Action action, float x)
    {
        const float width = 208, height = 46;
        var rt = Ui.NewRect(label, panel);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 0);
        rt.anchoredPosition = new Vector2(x, 18);
        rt.sizeDelta = new Vector2(width, height);
        rt.gameObject.AddComponent<Image>().color = new Color(0.18f, 0.32f, 0.55f, 1f);
        Ui.MakeButton(rt.gameObject, action);
        var text = Ui.NewText("Label", rt, style, label, 18, TextAlignmentOptions.Center);
        Ui.Stretch(text.rectTransform, 4, 2);
        text.color = Color.white;
        return width;
    }

    private static void Top(RectTransform rt, float y, float height)
    {
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(1, 1); rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(20, -y);
        rt.sizeDelta = new Vector2(-40, height);
    }
}
