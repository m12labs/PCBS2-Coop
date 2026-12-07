using HarmonyLib;
using PCBS2Coop.Network;
using Object = UnityEngine.Object;

namespace PCBS2Coop;

internal sealed class NativeFreebuildTools
{
    private readonly CoopController _coop;
    private readonly WorldSync _world;
    private readonly Dictionary<string, (OperationId Op, bool Active)> _pending = new(StringComparer.Ordinal);
    private string _submitting;
    public FreebuildToolWorld Handler { get; }

    public NativeFreebuildTools(CoopController coop, WorldSync world)
    {
        _coop = coop; _world = world;
        Handler = new FreebuildToolWorld(Check, Apply);
        world.Accepted += (OperationId op, ulong revision) => Take(op);
        world.Rejected += (OperationId op, RejectReason reason, string why) =>
        {
            var tool = _submitting ?? Take(op);
            if (tool == null) return;
            RefreshRows(tool, CareerStatus.Get()?.IsUpgradeActive(tool) == true);
            _coop.Refuse("Free Build tool", why);
        };
        world.GenerationStarted += (uint generation, string why) => _pending.Clear();
    }

    private static bool InFreebuild => NativePcLifecycle.InCoopWorkshop && CoopSaves.Kind == CoopGameMode.FreeBuild;
    private bool Ready => InFreebuild && _world.Admitted && _world.Divergence == null && _coop.WorldReady;

    // The pause menu lists exactly the catalog's Free Build tool upgrades.
    private static bool Available(PartDesc part) => part != null && part.m_type == PartDesc.Type.TOOL_UPGRADE && part.m_inFreebuildInventory;

    private string Check(ActorSlot actor, string tool)
    {
        if (!Ready || _coop.Activity.Get(actor) == null || CareerStatus.Get() == null)
            return "The shared Free Build workshop isn't ready yet.";
        if (!Available(PartsDatabase.s_instance?.GetDesc(tool, null))) return "That tool isn't a Free Build option here.";
        if (_coop.Edits?.Busy == true || _coop.Panels?.Busy == true)
            return "Finish the current PC edit before changing tools.";
        return null;
    }

    private string Take(OperationId op)
    {
        if (op.Actor != _world.Local) return null;
        var result = _pending.FirstOrDefault(p => p.Value.Op == op).Key;
        if (result != null) _pending.Remove(result);
        return result;
    }

    private void Request(string tool, bool active)
    {
        var before = CareerStatus.Get()?.IsUpgradeActive(tool) == true;
        if (!Ready)
        {
            RefreshRows(tool, before);
            _coop.Refuse("Free Build tool", "The shared Free Build workshop isn't ready yet.");
            return;
        }
        // OptionsSlider calls OnToggle both through the native Toggle listener and directly.
        if (_pending.TryGetValue(tool, out var waiting) ? waiting.Active == active : before == active) return;
        _submitting = tool;
        try
        {
            if (_world.Submit(CommandTypes.FreebuildTool, FreebuildToolWorld.Set(tool, active), out var op))
            {
                if (!_world.IsAuthority) _pending[tool] = (op, active);
            }
            else RefreshRows(tool, before);
        }
        finally { _submitting = null; }
    }

    private void Apply(string tool, bool active)
    {
        try
        {
            var career = CareerStatus.Get() ?? throw new InvalidDataException("The Free Build inventory isn't loaded.");
            NativeProjection.Run(() =>
            {
                if (active && !career.IsUpgradeActive(tool))
                {
                    var item = PartInstance.NewPartInstance(tool, 0, null) ?? throw new InvalidDataException("The tool is missing from the catalog.");
                    career.AddItemToInventory(item, false, false, true, false);
                }
                else if (!active)
                    foreach (var item in career.GetInventory().ToArray())
                        if (item?.GetPartId() == tool) career.RemoveItemFromInventory(item);
            });
            if (career.IsUpgradeActive(tool) != active) throw new InvalidDataException("The native inventory kept the old setting.");
            RefreshRows(tool, active);
            Plugin.Logger.LogInfo($"[freebuild-tools] {tool}: {(active ? "on" : "off")}.");
        }
        catch (Exception e) { _coop.ProjectionFailed($"Could not apply Free Build tool {tool}", e); }
    }

    private static void RefreshRows(string tool, bool active)
    {
        foreach (var row in Object.FindObjectsOfType<ToggleToolUpgrade>())
        {
            if (row == null || row.m_upgrade?.m_id != tool) continue;
            row.m_toggle?.SetIsOnWithoutNotify(active);
            row.CustomSlider?.SetValueWithoutNotify(active ? 1f : 0f);
        }
    }

    [HarmonyPatch(typeof(ToggleToolUpgrade), "OnToggle")]
    internal static class ToggleHook
    {
        private static bool Prefix(ToggleToolUpgrade __instance, bool active)
        {
            if (!InFreebuild || NativeProjection.Active) return true;
            var adapter = CoopController.Instance?.FreebuildTools;
            var part = __instance.m_upgrade;
            if (adapter == null || !Available(part)) return false;
            try { adapter.Request(part.m_id, active); }
            catch (Exception e) { Plugin.Logger.LogWarning("[freebuild-tools] The tool switch failed: " + e.Message); }
            return false;
        }
    }
}
