using UnityEngine;
using UnityEngine.SceneManagement;
using PCBS2Coop.Network;

namespace PCBS2Coop;

/// <summary>Main-thread driver for the mod. Lives on a DontDestroyOnLoad object.</summary>
public sealed class CoopRunner : MonoBehaviour
{
    public CoopRunner(IntPtr ptr) : base(ptr) { }

    public const string MenuScene = "Main_Menu";
    /// <summary>The Free Build workshop.</summary>
    public const string WorkshopScene = CoopCampaign.FreeBuildScene;

    /// <summary>A workshop a co-op world can be played in: the Free Build workshop or a supported Career shop (phase 15).</summary>
    internal static bool IsWorkshop(string scene) => CoopCampaign.IsWorkshop(scene);

    /// <summary>The active scene is a co-op workshop.</summary>
    internal static bool InWorkshop => Instance != null && IsWorkshop(Instance.Scene);

    internal static CoopRunner Instance { get; private set; }
    internal CoopController Coop { get; private set; }
    internal CoopMenu Menu { get; private set; }
    internal string Scene { get; private set; } = "";
    internal ChatBox Chat { get; private set; }
    internal CoopHud Hud { get; private set; }

    private CoopInviteMenu _inviteMenu;
    private bool _hudFailed;

    private void Awake()
    {
        Instance = this;
        Coop = new CoopController();
        Chat = new ChatBox(Coop);
        Hud = new CoopHud(Coop);
        if (DiagnosticsHooks.Attached) Plugin.Logger.LogInfo("Diagnostics plugin attached.");
        DiagnosticsHooks.RaiseStarted(this);
    }

    private void Update()
    {
        try { Tick(); }
        catch (Exception e) { Plugin.Logger.LogError(e); }
    }

    private void Tick()
    {
        var scene = SceneManager.GetActiveScene().name;
        if (scene != Scene)
        {
            Plugin.Logger.LogInfo($"Active scene: '{Scene}' -> '{scene}'");
            Scene = scene;
            Menu = null;
            // Back on the main menu: any session ends and the solo save folder is restored.
            if (scene == MenuScene) Coop.OnMainMenu();
        }

        if (scene == MenuScene && (Menu == null || !Menu.IsAlive)) Menu = CoopMenu.TryBuild(Coop);
        SteamBootstrap.Service?.Poll();
        EosBootstrap.Service?.Poll();
        Menu?.Update();

        var workshop = IsWorkshop(scene);
        Coop.Update(workshop);
        _inviteMenu ??= new CoopInviteMenu(Coop);
        _inviteMenu.Update(workshop);
        try { Hud.Update(workshop); }
        catch (Exception e) { if (!_hudFailed) { _hudFailed = true; Plugin.Logger.LogError("[hud] " + e); } } // once, not every frame
        Chat.Update(workshop);
        DiagnosticsHooks.RaiseUpdated(this);
    }

    private void LateUpdate() => Coop?.Panels?.UpdateScrewOutlines();

    private void OnApplicationQuit()
    {
        try { Coop?.OnQuit(); }
        finally
        {
            EosBootstrap.Service?.Dispose();
            SteamBootstrap.Service?.Dispose();
        }
    }
}
