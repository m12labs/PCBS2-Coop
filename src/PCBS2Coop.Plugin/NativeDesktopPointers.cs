using PCBS2Coop.Network;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PCBS2Coop;

/// <summary>Draws actor labels over each locally rendered PC desktop. The game's own software cursor
/// remains the local pointer; the remote label includes its pointer mark. These visuals never receive hits.</summary>
internal sealed class NativeDesktopPointers
{
    private sealed class Overlay
    {
        public long Canvas;
        public RectTransform Root;
        public TextMeshProUGUI Local, Remote;
    }

    private readonly Dictionary<long, Overlay> _overlays = new();
    private readonly HashSet<NetObjectId> _noStyle = new();
    private Overlay _localScreen, _remoteScreen;

    public void Reset()
    {
        foreach (var overlay in _overlays.Values)
            if (overlay.Root != null) Object.Destroy(overlay.Root.gameObject);
        _overlays.Clear();
        _noStyle.Clear();
        _localScreen = _remoteScreen = null;
    }

    public void Update(CoopController coop, MonitorCursor local, MonitorCursor remote, bool remoteFresh)
    {
        if (!coop.Session.IsJoined || !coop.WorldReady || coop.Objects.Initialized != true)
        {
            if (_overlays.Count > 0 || _noStyle.Count > 0) Reset();
            return;
        }

        if (!remoteFresh) remote = default;
        var localScreen = ScreenFor(coop, local);
        var remoteScreen = remote.Visible && local.Visible && remote.Pc == local.Pc ? localScreen : ScreenFor(coop, remote);
        if (_localScreen != localScreen) Hide(_localScreen?.Local);
        if (_remoteScreen != remoteScreen) Hide(_remoteScreen?.Remote);
        _localScreen = localScreen;
        _remoteScreen = remoteScreen;

        if (localScreen != null) Place(localScreen.Root, localScreen.Local, local);
        if (remoteScreen != null) Place(remoteScreen.Root, remoteScreen.Remote, remote);
    }

    private Overlay ScreenFor(CoopController coop, MonitorCursor pointer)
    {
        if (!pointer.Visible || !coop.Objects.Model.Pcs.Any(pc => pc.Id == pointer.Pc && pc.Location.Place == PcPlace.Bench)) return null;
        var bench = coop.Objects.FindBench(pointer.Pc);
        var os = bench?.m_workStation?.m_virtualComputer?.m_os;
        var canvas = os?.m_desktop?.canvas?.rootCanvas;
        if (canvas == null) return null;
        var benchKey = bench.Pointer.ToInt64();
        if (!_overlays.TryGetValue(benchKey, out var overlay) || overlay.Root == null || overlay.Canvas != canvas.Pointer.ToInt64())
        {
            TMP_Text style = os.m_timeDisplay;
            if (style == null || style.font == null) style = canvas.GetComponentInChildren<TMP_Text>(true);
            if (style == null || style.font == null)
            {
                if (_noStyle.Add(pointer.Pc)) Plugin.Logger.LogWarning($"[desktop] PC {pointer.Pc}: no screen font for the pointer labels.");
                return null;
            }
            if (overlay?.Root != null) Object.Destroy(overlay.Root.gameObject);
            overlay = Create(canvas, style, coop.Session.Role == Role.Host ? "Host" : "Guest",
                coop.Session.Role == Role.Host ? "Guest" : "Host");
            _overlays[benchKey] = overlay;
        }
        if (overlay.Root.GetSiblingIndex() != canvas.transform.childCount - 1) overlay.Root.SetAsLastSibling();
        return overlay;
    }

    private static Overlay Create(Canvas canvas, TMP_Text style, string localName, string remoteName)
    {
        var root = Ui.NewRect("PCBS2Coop pointers", canvas.transform);
        Ui.Stretch(root, 0, 0);
        // App windows sit on nested canvases with their own sorting; draw the labels above all of them.
        var layer = root.gameObject.AddComponent<Canvas>();
        layer.overrideSorting = true;
        layer.sortingOrder = 30000;
        var size = Mathf.Clamp(root.rect.height * .026f, 14f, 26f);
        var local = Ui.NewText("Local pointer label", root, style, localName, size, TextAlignmentOptions.MidlineLeft);
        var remote = Ui.NewText("Remote pointer", root, style, "+ " + remoteName, size, TextAlignmentOptions.MidlineLeft);
        foreach (var text in new[] { local, remote })
        {
            var rect = text.rectTransform;
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            rect.pivot = Vector2.zero;
            rect.sizeDelta = new Vector2(size * 7, size * 1.6f);
            text.outlineColor = Color.black;
            text.outlineWidth = .25f;
            text.raycastTarget = false;
            text.gameObject.SetActive(false);
        }
        // The monitor camera renders only the screen's layer; new objects start on Default.
        foreach (var t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = canvas.gameObject.layer;
        Plugin.Logger.LogInfo($"[desktop] pointer labels added to screen '{canvas.name}' (layer {canvas.gameObject.layer}).");
        local.color = new Color(.3f, .8f, 1f);
        remote.color = new Color(1f, .75f, .25f);
        return new Overlay { Canvas = canvas.Pointer.ToInt64(), Root = root, Local = local, Remote = remote };
    }

    private static void Hide(TextMeshProUGUI text)
    {
        if (text != null) text.gameObject.SetActive(false);
    }

    private static void Place(RectTransform root, TextMeshProUGUI text, MonitorCursor pointer)
    {
        if (!text.gameObject.activeSelf) text.gameObject.SetActive(true);
        var rect = root.rect;
        var position = new Vector2(pointer.X * rect.width + 8f, pointer.Y * rect.height + 8f);
        var transform = text.rectTransform;
        if (transform.anchoredPosition != position) transform.anchoredPosition = position;
    }
}
