using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace PCBS2Coop;

/// <summary>Local pause-menu controls. Does not change pause or session/world state.</summary>
internal sealed class CoopInviteMenu
{
    private readonly CoopController _coop;
    private GameObject _root;
    private Button _invite, _fallback;
    private TMP_Text _inviteText;
    private TMP_Text _style;
    private Button _source;
    private GameController _controller;
    private CanvasGroup _sourceGroup, _group;
    private float _retryAt;
    private float _copiedUntil;

    public CoopInviteMenu(CoopController coop) => _coop = coop;

    public void Update(bool workshop)
    {
        if (!workshop || !_coop.IsEpicHost || !_coop.WorldReady) { DestroyUi(); return; }
        if (_root == null && Time.realtimeSinceStartup >= _retryAt)
        { _retryAt = Time.realtimeSinceStartup + 1; TryBuild(); }
        if (_root == null) return;
        var paused = _controller != null && _controller.GetPaused() && _source != null && _source.gameObject.activeInHierarchy;
        _root.SetActive(paused);
        if (!paused) return;
        _group.alpha = _sourceGroup != null ? _sourceGroup.alpha : 1;
        _group.blocksRaycasts = _group.interactable = _sourceGroup == null || (_sourceGroup.interactable && _sourceGroup.blocksRaycasts);
        _invite.interactable = EosBootstrap.Service?.JoinCode != null;
        if (_fallback != null) _fallback.interactable = _invite.interactable && !_coop.Session.HasPeer;
        if (_copiedUntil != 0 && Time.realtimeSinceStartup >= _copiedUntil)
        {
            _inviteText.text = "Copy Invite Code";
            _copiedUntil = 0;
        }
    }

    private void DestroyUi()
    {
        if (_root != null) Object.Destroy(_root);
        _root = null; _source = _fallback = null; _sourceGroup = null; _style = null; _controller = null;
        _copiedUntil = 0;
    }

    private void TryBuild()
    {
        _controller = Object.FindObjectOfType<GameController>();
        if (_controller == null) return;
        foreach (var menu in Object.FindObjectsOfType<InGameMenu>(true))
        {
            if (menu.newButtons == null) continue;
            foreach (var candidate in menu.newButtons)
            {
                if (candidate?.workingButton == null) continue;
                _source = candidate.workingButton;
                _style = _source.GetComponentInChildren<TMP_Text>(true) ?? candidate.GetComponentInChildren<TMP_Text>(true);
                if (_style == null) continue;
                _sourceGroup = candidate.GetComponent<CanvasGroup>();
                // A nested canvas inherits the game's large reference scale. Use an independent canvas,
                // and follow the actual native Resume control's active/fade state above.
                _root = CanvasRoot("CoopEpicPause", CoopRunner.Instance.transform, 5100);
                _group = _root.AddComponent<CanvasGroup>();
                _invite = Button("Copy Invite Code", _root.transform, new Vector2(0, -390), new Vector2(440, 72), CopyEpicCode);
                _inviteText = _invite.GetComponentInChildren<TMP_Text>();
                if (EosBootstrap.FriendsEnabled)
                    _fallback = Button("Invite Epic Friends", _root.transform, new Vector2(480, -390), new Vector2(440, 72), OpenEpicFriends);
                return;
            }
        }
    }

    private void CopyEpicCode()
    {
        if (EosBootstrap.Service?.JoinCode is not { } code) return;
        GUIUtility.systemCopyBuffer = code;
        _inviteText.text = "Invite Code Copied";
        _copiedUntil = Time.realtimeSinceStartup + 2;
    }

    private void OpenEpicFriends()
    {
        var label = _fallback.GetComponentInChildren<TMP_Text>();
        label.text = "Opening Epic Friends…";
        void Complete(string error)
        {
            if (label != null) label.text = error == null ? "Invite Epic Friends" : "Epic Friends Unavailable";
            if (error != null) Plugin.Logger.LogWarning("[epic] " + error);
        }
        if (!_coop.OpenEpicFriends(Complete, out var problem)) Complete(problem);
    }

    private static GameObject CanvasRoot(string name, Transform parent, int order)
    {
        var rect = Ui.NewRect(name, parent);
        var canvas = rect.gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = order;
        var scaler = rect.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = 0.5f;
        rect.gameObject.AddComponent<GraphicRaycaster>();
        return rect.gameObject;
    }

    private Button Button(string label, Transform parent, Vector2 position, Vector2 size, Action action)
    {
        var rect = Ui.NewRect(label, parent); Ui.Place(rect, position, size);
        var image = rect.gameObject.AddComponent<Image>();
        var sourceImage = _source?.targetGraphic?.TryCast<Image>();
        image.sprite = sourceImage?.sprite; image.type = sourceImage != null ? sourceImage.type : Image.Type.Simple;
        image.color = sourceImage != null ? sourceImage.color : new Color(0.2f, 0.22f, 0.25f, 1);
        var button = Ui.MakeButton(rect.gameObject, action);
        if (_source != null) button.colors = _source.colors;
        var text = Ui.NewText("Label", rect, _style, label, 27, TextAlignmentOptions.Center);
        text.richText = false; text.color = Color.white; Ui.Stretch(text.rectTransform, 12, 0);
        return button;
    }
}
