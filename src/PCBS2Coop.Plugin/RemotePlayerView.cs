using TMPro;
using UnityEngine;
using PCBS2Coop.Network;
using Object = UnityEngine.Object;

namespace PCBS2Coop;

internal enum RemoteWorkPose { Free, Workbench, ToolTable, Monitor }

/// <summary>
/// The other player: the animated character from the player model bundle (docs/playermodel.md), or a colored
/// capsule with a facing marker when the bundle can't load; plus a floating name tag and the carried-PC box.
/// </summary>
internal sealed class RemotePlayerView
{
    private const float Height = 1.8f;
    private const float Radius = 0.3f;
    private const float CameraClearance = 0.65f;
    /// <summary>Faster than this between two frames is a teleport (spawn, respawn), not movement.</summary>
    private const float TeleportSpeed = 10f;

    private static readonly int SpeedParam = Animator.StringToHash("Speed");
    private static readonly int CarryingParam = Animator.StringToHash("Carrying");
    private static readonly int WorkPoseParam = Animator.StringToHash("WorkPose");
    private static readonly int WorkbenchState = Animator.StringToHash("Upper Body.Workbench");
    private static readonly int CarryState = Animator.StringToHash("Upper Body.Carry");
    private const int UpperBodyLayer = 1;
    private const float WorkPoseMaxSpeed = 0.35f;

    /// <summary>The floor is searched from this far above the received feet position…</summary>
    private const float FloorProbeUp = 0.5f;
    /// <summary>…down to this far below it. Further away, the received height is kept.</summary>
    private const float FloorProbeDown = 0.6f;
    private static bool s_floorGapLogged;

    private readonly GameObject _root;
    private readonly Transform _visual;
    private readonly Transform _label;
    private readonly Animator _animator;
    private readonly Transform _carryAnchor;
    private readonly Vector3? _carryVolume;
    private readonly bool _supportsWorkPose;
    private Vector3 _targetPos;
    private float _targetYaw;
    private bool _placed;
    private Vector3 _lastPos;
    private float _speed;
    private float _floorOffset;
    private bool _floorOffsetSet;
    private bool _carrying;
    private RemoteWorkPose _requestedWorkPose;
    private RemoteWorkPose _workPose;

    private string _name = "", _activity;
    private TMP_Text _labelText;

    /// <summary>A line under the name tag for what this player is doing (phase 9: a tool table, thermal paste), or none.</summary>
    public void SetActivity(string activity)
    {
        if (activity == _activity || _labelText == null) return;
        _activity = activity;
        _labelText.text = activity == null ? _name : _name + "\n<size=60%>" + activity + "</size>";
    }

    private RemotePlayerView(GameObject root, Transform visual, Transform label, Animator animator, Transform carryAnchor, bool nameTagsOnly)
    {
        _root = root;
        _visual = visual;
        _label = label;
        _labelText = label.GetComponentInChildren<TMP_Text>();
        _name = _labelText?.text ?? "";
        _animator = animator;
        _carryAnchor = carryAnchor;
        NameTagsOnly = nameTagsOnly;
        var volume = carryAnchor != null ? carryAnchor.Find("CarryVolume") : null;
        if (volume != null) _carryVolume = volume.localScale;
        _supportsWorkPose = animator != null && animator.layerCount > UpperBodyLayer && animator.HasState(UpperBodyLayer, WorkbenchState);
    }

    public bool NameTagsOnly { get; }
    public string BodyLook => NameTagsOnly ? "name tag" : _animator != null ? "model" : "capsule";
    /// <summary>Smoothed horizontal speed of the view in m/s (drives the animation).</summary>
    public float GroundSpeed => _speed;
    public string PoseLook => _carrying ? "Carry" : _workPose.ToString();
    public void SetWorkPose(RemoteWorkPose pose) => _requestedWorkPose = pose;

    /// <summary>Read-only renderer evidence for the diagnostics plugin's probes.</summary>
    internal object Diagnostic()
    {
        var camera = Camera.main ?? GameController.Get()?.GetActiveCamera();
        object[] Occluders(Vector3 center)
        {
            if (camera == null) return Array.Empty<object>();
            var offset = center - camera.transform.position;
            return Physics.RaycastAll(camera.transform.position, offset.normalized, offset.magnitude, ~0,
                    QueryTriggerInteraction.Ignore)
                .Where(h => h.collider != LocalPlayer.Controller).OrderBy(h => h.distance).Take(4)
                .Select(h => (object)new { name = h.collider.name, distance = h.distance }).ToArray();
        }
        return new
        {
            root = _root.transform.position.ToString(), target = _targetPos.ToString(),
            visual = _visual.position.ToString(), active = _visual.gameObject.activeInHierarchy,
            camera = camera?.transform.position.ToString(), cullingMask = camera?.cullingMask,
            renderers = _visual.GetComponentsInChildren<Renderer>(true).Select(r => new
            {
                name = r.name, type = r.GetIl2CppType().Name, enabled = r.enabled,
                active = r.gameObject.activeInHierarchy, layer = r.gameObject.layer,
                center = r.bounds.center.ToString(), size = r.bounds.size.ToString(),
                viewport = camera == null ? null : camera.WorldToViewportPoint(r.bounds.center).ToString(),
                occluders = Occluders(r.bounds.center),
                materials = r.sharedMaterials.Select(m => m == null ? null : new
                {
                    name = m.name, shader = m.shader?.name, shaderPointer = m.shader?.Pointer.ToInt64(), supported = m.shader?.isSupported,
                    queue = m.renderQueue,
                    surface = m.HasProperty("_SurfaceType") ? m.GetFloat("_SurfaceType") : (float?)null,
                    textures = new[] { "_BaseColorMap", "_MaskMap", "_NormalMap", "_DetailMap", "_EmissiveColorMap",
                        "_CoatMaskMap", "_BentNormalMap", "_SubsurfaceMaskMap", "_ThicknessMap", "_SpecularColorMap" }
                        .Where(p => m.HasProperty(p) && m.GetTexture(p) != null).Select(p => p + "=" + m.GetTexture(p).name).ToArray(),
                    color = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor").ToString() : null
                }).ToArray()
            }).ToArray()
        };
    }

    public static RemotePlayerView Create(string name, bool nameTagsOnly)
    {
        var root = new GameObject("PCBS2Coop Remote " + name);

        // Everything visible hangs under Visual, which Update lowers onto the floor (see SnapToFloor).
        var visual = new GameObject("Visual").transform;
        visual.SetParent(root.transform, false);

        Animator animator = null;
        Transform anchor = null;
        if (!nameTagsOnly)
        {
            var color = name == "Host" ? new Color(0.95f, 0.55f, 0.1f) : new Color(0.2f, 0.6f, 1f);
            try { animator = BuildModel(visual, color, out anchor); }
            catch (Exception e) { Plugin.Logger.LogWarning($"[model] building the character failed ({e.GetType().Name}: {e.Message}); using the capsule."); }
            if (animator == null) BuildCapsule(visual, color);
        }

        var label = CreateLabel(visual, name);
        var view = new RemotePlayerView(root, visual, label, animator, anchor, nameTagsOnly);
        Plugin.Logger.LogInfo($"Spawned remote player '{name}' ({view.BodyLook}).");
        return view;
    }

    /// <summary>Instantiate the character and paint copies of its plain Lit material with the palette colours.</summary>
    private static Animator BuildModel(Transform parent, Color tint, out Transform anchor)
    {
        anchor = null;
        var prefab = PlayerModelAssets.Prefab;
        if (prefab == null) return null;
        var model = Object.Instantiate(prefab, parent);
        try
        {
            model.name = "Model";
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            foreach (var c in model.GetComponentsInChildren<Collider>(true)) Object.Destroy(c);

            var palette = PlayerModelAssets.Palette;
            var materials = new Material[palette.Count];
            foreach (var slot in palette) materials[slot.Index] = Paint(MakeMaterial(), slot.Tint ? tint : slot.Color, slot.Smoothness);
            model.GetComponentInChildren<SkinnedMeshRenderer>(true).sharedMaterials = materials;

            var animator = model.GetComponent<Animator>();
            animator.applyRootMotion = false;
            // The anchor hangs on the chest bone, so the box follows the upper body while walking and running.
            foreach (var t in model.GetComponentsInChildren<Transform>(true))
                if (t.name == "CarryAnchor") { anchor = t; break; }
            return animator;
        }
        catch
        {
            Object.Destroy(model);
            throw;
        }
    }

    private static void BuildCapsule(Transform parent, Color color)
    {
        var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Body";
        Object.Destroy(body.GetComponent<Collider>());
        body.transform.SetParent(parent, false);
        body.transform.localPosition = new Vector3(0, Height / 2, 0);
        body.transform.localScale = new Vector3(Radius * 2, Height / 2, Radius * 2);
        Tint(body, color);

        // Small box at eye height so you can tell which way they face.
        var visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visor.name = "Visor";
        Object.Destroy(visor.GetComponent<Collider>());
        visor.transform.SetParent(parent, false);
        visor.transform.localPosition = new Vector3(0, Height - 0.25f, Radius);
        visor.transform.localScale = new Vector3(0.4f, 0.12f, 0.15f);
        Tint(visor, Color.black);
    }

    public void SetTarget(in PlayerState s)
    {
        _targetPos = new Vector3(s.X, s.Y, s.Z);
        _targetYaw = s.Yaw;
        if (_placed) return;
        _placed = true;
        _root.transform.SetPositionAndRotation(_targetPos, Quaternion.Euler(0, _targetYaw, 0));
        _lastPos = _targetPos;
    }

    public void Update()
    {
        var t = _root.transform;
        var dt = Time.deltaTime;
        var k = 1f - Mathf.Exp(-15f * dt);
        t.position = Vector3.Lerp(t.position, _targetPos, k);
        if (!NameTagsOnly)
        {
            t.rotation = Quaternion.Euler(0, Mathf.LerpAngle(t.eulerAngles.y, _targetYaw, k), 0);
            SnapToFloor(t.position, k);
        }

        var cam = Camera.main ?? GameController.Get()?.GetActiveCamera();
        if (cam != null)
        {
            // Both players can stand at the same bench. Keep the model out of a camera that overlaps it.
            var fromBody = cam.transform.position - _visual.position;
            fromBody.y -= Mathf.Clamp(fromBody.y, 0f, Height);
            var visible = fromBody.sqrMagnitude >= CameraClearance * CameraClearance;
            if (_visual.gameObject.activeSelf != visible) _visual.gameObject.SetActive(visible);
            if (visible) _label.rotation = Quaternion.LookRotation(_label.position - cam.transform.position);
        }
        if (NameTagsOnly) return;
        if (_animator != null && _visual.gameObject.activeSelf) Animate(t.position, dt);
        else _lastPos = t.position;
        UpdateCarryBox();
    }

    /// <summary>
    /// The received feet position is the bottom of the other player's CharacterController, which hovers above the
    /// floor by its skin width. Put the visible body on the floor below it (local look only; nothing is sent).
    /// </summary>
    private void SnapToFloor(Vector3 feet, float k)
    {
        float? floor = null;
        var origin = feet + Vector3.up * FloorProbeUp;
        var local = LocalPlayer.Controller;
        foreach (var hit in Physics.RaycastAll(origin, Vector3.down, FloorProbeUp + FloorProbeDown, ~0, QueryTriggerInteraction.Ignore))
        {
            if (local != null && hit.collider == local) continue; // standing in the local player
            var gap = hit.point.y - feet.y;
            if (gap > 0.05f) continue; // something above the feet (a desk edge, a carried box), not the floor
            if (floor == null || gap > floor) floor = gap; // the highest surface at or below the feet
        }
        var target = floor ?? 0f;
        if (!s_floorGapLogged && floor != null)
        {
            s_floorGapLogged = true;
            Plugin.Logger.LogInfo($"[model] floor is {-target:F3} m below the received feet position; the body is lowered onto it.");
        }
        _floorOffset = _floorOffsetSet ? Mathf.Lerp(_floorOffset, target, k) : target;
        _floorOffsetSet = true;
        _visual.localPosition = new Vector3(0, _floorOffset, 0);
    }

    /// <summary>
    /// Speed comes from the smoothed positions already received (nothing new goes over the network). The Speed
    /// parameter is ground speed in m/s; the controller's thresholds are each clip's own speed (docs/playermodel.md 5.1).
    /// </summary>
    private void Animate(Vector3 pos, float dt)
    {
        var moved = pos - _lastPos;
        moved.y = 0;
        _lastPos = pos;
        if (dt <= 0) return;
        var raw = moved.magnitude / dt;
        if (raw > TeleportSpeed) raw = 0;
        _speed = Mathf.Lerp(_speed, raw, 1f - Mathf.Exp(-8f * dt));
        _animator.SetFloat(SpeedParam, _speed);
        _animator.SetBool(CarryingParam, _carrying);
        if (_supportsWorkPose)
        {
            _workPose = _carrying || _speed >= WorkPoseMaxSpeed ? RemoteWorkPose.Free : _requestedWorkPose;
            _animator.SetInteger(WorkPoseParam, (int)_workPose);
        }
    }

    public Vector3 Position => _root != null ? _root.transform.position : Vector3.zero;

    public void Destroy()
    {
        if (_root != null) Object.Destroy(_root);
    }

    // ---------------- carried PC: a cardboard box in front of the capsule ----------------

    private const float BoxSize = 0.6f; // longest side, roughly a mid tower case
    private GameObject _box;
    public bool CarryShown => _box != null && _box.activeSelf;
    /// <summary>"package" when the game's own cardboard package meshes were used, "cube" for the generated fallback.</summary>
    public string CarryLook { get; private set; } = "none";

    /// <summary>Show or hide the box. Derived from the accepted facts; it has no colliders and no game components.</summary>
    public void SetCarrying(bool carrying) => _carrying = carrying;

    private void UpdateCarryBox()
    {
        // The prop appears after the hands have reached it. Older avatar bundles still show it immediately.
        var ready = _carrying && (!_supportsWorkPose || _visual.gameObject.activeSelf &&
            !_animator.IsInTransition(UpperBodyLayer) && _animator.GetCurrentAnimatorStateInfo(UpperBodyLayer).fullPathHash == CarryState);
        if (!ready) { if (_box != null && _box.activeSelf) _box.SetActive(false); return; }
        if (_box == null)
        {
            _box = new GameObject("CarriedPC");
            // The model's CarryAnchor is the box center resting on its hands; the capsule holds it in front.
            _box.transform.SetParent(_carryAnchor != null ? _carryAnchor : _visual, false);
            _box.transform.localPosition = _carryAnchor != null ? Vector3.zero : new Vector3(0, 1.05f, Radius + BoxSize * 0.5f);
            try { CarryLook = BuildPackage(_box.transform, _carryVolume) ? "package" : "cube"; }
            catch (Exception e) { Plugin.Logger.LogWarning("[view] package meshes unavailable for the carried box: " + e.Message); CarryLook = "cube"; }
            if (CarryLook == "cube") BuildCube(_box.transform, _carryVolume);
            Plugin.Logger.LogInfo($"[view] carried-PC box ready ({CarryLook}).");
        }
        if (!_box.activeSelf) _box.SetActive(true);
    }

    /// <summary>Copy the visible meshes of the workshop's cardboard package prefab (no Package component, no colliders).</summary>
    private static bool BuildPackage(Transform parent, Vector3? volume)
    {
        var prefab = Object.FindObjectOfType<WorkshopController>()?.m_packagePrefab;
        if (prefab == null) return false;
        var root = prefab.transform;
        var holder = new GameObject("Package").transform;
        holder.SetParent(parent, false);
        var bounds = new Bounds(); var any = false;
        foreach (var filter in prefab.GetComponentsInChildren<MeshFilter>(true))
        {
            var renderer = filter.GetComponent<MeshRenderer>();
            if (filter.sharedMesh == null || renderer == null || !renderer.enabled || !ActiveChain(filter.transform, root)) continue;
            var rel = root.worldToLocalMatrix * filter.transform.localToWorldMatrix;
            var part = new GameObject(filter.name);
            part.transform.SetParent(holder, false);
            part.transform.localPosition = rel.GetColumn(3);
            part.transform.localRotation = rel.rotation;
            part.transform.localScale = rel.lossyScale;
            part.AddComponent<MeshFilter>().sharedMesh = filter.sharedMesh;
            part.AddComponent<MeshRenderer>().sharedMaterials = renderer.sharedMaterials;
            var b = filter.sharedMesh.bounds;
            foreach (var corner in Corners(b))
            {
                var p = rel.MultiplyPoint3x4(corner);
                if (!any) { bounds = new Bounds(p, Vector3.zero); any = true; } else bounds.Encapsulate(p);
            }
        }
        var size = bounds.size;
        if (!any || Mathf.Min(size.x, Mathf.Min(size.y, size.z)) < 1e-4f) { Object.Destroy(holder.gameObject); return false; }
        var scale = volume is { } fit
            ? new Vector3(fit.x / size.x, fit.y / size.y, fit.z / size.z)
            : Vector3.one * (BoxSize / Mathf.Max(size.x, size.y, size.z));
        holder.localScale = scale;
        holder.localPosition = -Vector3.Scale(bounds.center, scale);
        return true;
    }

    private static bool ActiveChain(Transform t, Transform root)
    {
        for (; t != null; t = t.parent) { if (!t.gameObject.activeSelf) return false; if (t == root) return true; }
        return true;
    }

    private static IEnumerable<Vector3> Corners(Bounds b)
    {
        for (var i = 0; i < 8; i++)
            yield return b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
    }

    /// <summary>Fallback: a case-shaped cube with a generated cardboard texture (brown fibres and a packing-tape band).</summary>
    private static void BuildCube(Transform parent, Vector3? volume)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Cardboard";
        Object.Destroy(cube.GetComponent<Collider>());
        cube.transform.SetParent(parent, false);
        cube.transform.localScale = volume ?? new Vector3(BoxSize * 0.42f, BoxSize * 0.8f, BoxSize);
        var m = MakeMaterial();
        foreach (var tex in new[] { "_MaskMap", "_NormalMap", "_EmissiveColorMap" }) if (m.HasProperty(tex)) m.SetTexture(tex, null);
        var cardboard = CardboardTexture();
        foreach (var tex in new[] { "_BaseColorMap", "_UnlitColorMap", "_MainTex" }) if (m.HasProperty(tex)) m.SetTexture(tex, cardboard);
        foreach (var prop in new[] { "_BaseColor", "_UnlitColor", "_Color" }) if (m.HasProperty(prop)) m.SetColor(prop, Color.white);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.15f);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
        cube.GetComponent<Renderer>().sharedMaterial = m;
    }

    private static Texture2D _cardboard;
    private static Texture2D CardboardTexture()
    {
        if (_cardboard != null) return _cardboard;
        const int size = 128;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true) { name = "PCBS2Coop Cardboard", wrapMode = TextureWrapMode.Repeat };
        var random = new System.Random(20261025);
        var board = new Color(0.60f, 0.45f, 0.29f); var tape = new Color(0.72f, 0.60f, 0.42f);
        for (var y = 0; y < size; y++)
        {
            var fibre = 0.97f + 0.03f * Mathf.Sin(y * 0.9f); // faint corrugation lines
            for (var x = 0; x < size; x++)
            {
                var grain = 0.92f + 0.08f * (float)random.NextDouble();
                var band = Mathf.Abs(x - size / 2) < 11;
                var c = (band ? tape : board) * (band ? 0.97f + 0.03f * (float)random.NextDouble() : grain * fibre);
                if (Mathf.Abs(x - size / 2) == 11) c *= 0.85f; // tape edge
                c.a = 1;
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply(true);
        Object.DontDestroyOnLoad(tex);
        return _cardboard = tex;
    }

    /// <summary>
    /// Unity's default primitive material doesn't render under HDRP, so build one from an HDRP shader.
    /// A copy of a Lit material already in the scene is preferred because its shader variants are in the build.
    /// </summary>
    private static void Tint(GameObject go, Color color) => go.GetComponent<Renderer>().sharedMaterial = Paint(MakeMaterial(), color, 0.3f);

    /// <summary>A flat color: textures cleared, the base color set, not metallic.</summary>
    private static Material Paint(Material m, Color color, float smoothness)
    {
        foreach (var tex in new[] { "_BaseColorMap", "_MaskMap", "_NormalMap", "_EmissiveColorMap", "_UnlitColorMap" })
            if (m.HasProperty(tex)) m.SetTexture(tex, null);
        foreach (var prop in new[] { "_BaseColor", "_UnlitColor", "_Color" })
            if (m.HasProperty(prop)) m.SetColor(prop, color);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
        return m;
    }

    private static Material _template;

    private static Material MakeMaterial()
    {
        if (_template == null)
        {
            foreach (var mr in Object.FindObjectsOfType<MeshRenderer>())
            {
                if (mr.transform.root.name.StartsWith("PCBS2Coop Remote ", StringComparison.Ordinal)) continue;
                var sm = mr.sharedMaterial;
                if (sm != null && sm.shader != null && sm.shader.name == "HDRP/Lit") { _template = sm; break; }
            }
            if (_template != null) Plugin.Logger.LogInfo($"[model] palette uses the game's shader from '{_template.name}' (HDRP/Lit).");
        }
        if (PlayerModelAssets.FlatLit is { } flat)
        {
            // Keep our opaque, texture-free defaults, but use the game's compiled shader. The bundled Lit
            // shader reports supported yet renders room textures across the body (0.80 runtime A/B).
            var material = new Material(flat);
            if (_template?.shader != null) material.shader = _template.shader;
            return material;
        }
        // Compatibility with bundles exported before the plain material was added.
        if (_template != null) return new Material(_template);

        var shader = Shader.Find("HDRP/Lit") ?? Shader.Find("HDRP/Unlit");
        Plugin.Logger.LogInfo($"Remote player material: new from shader '{shader?.name ?? "none"}'.");
        return shader != null ? new Material(shader) : new Material(Shader.Find("Standard"));
    }

    private static Transform CreateLabel(Transform parent, string text)
    {
        var go = new GameObject("NameTag");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(0, Height + 0.3f, 0);
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(400, 100);
        rt.localScale = Vector3.one * 0.0025f;

        var tmp = Ui.NewText("Text", go.transform, FindFontSource(), text, 72, TextAlignmentOptions.Center);
        Ui.Stretch(tmp.rectTransform, 0, 0);
        tmp.color = Color.white;
        tmp.outlineWidth = 0.2f;
        tmp.outlineColor = Color.black;
        return go.transform;
    }

    /// <summary>Any TMP text in the scene, used only to borrow its font asset and material.</summary>
    private static TMP_Text FindFontSource()
    {
        foreach (var t in Object.FindObjectsOfType<TextMeshProUGUI>())
            if (t.font != null) return t;
        var fallback = new GameObject("FontProbe").AddComponent<TextMeshProUGUI>();
        Object.Destroy(fallback.gameObject, 1);
        return fallback;
    }
}
