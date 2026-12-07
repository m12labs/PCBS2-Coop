using UnityEngine;
using PCBS2Coop.Network;
using Object = UnityEngine.Object;

namespace PCBS2Coop;

/// <summary>
/// Owns the network session, the shared world lifecycle and the remote player view. Main thread only.
/// <list type="bullet">
/// <item>Host: loads the co-op world (New world / Continue), starts a world generation once it is ready, sends a
/// snapshot to a guest that needs the world, and sends a copy after each of its saves.</item>
/// <item>Guest: connects on the main menu, receives the snapshot, loads it from its session folder and enters the
/// world once its load has settled. Leaving the host's world in any way returns it to the main menu.</item>
/// </list>
/// </summary>
internal sealed partial class CoopController
{
    private const float SendInterval = 1f / 20f;
    private const float RemoteTimeout = 2f;
    private const float GuestLoadTimeout = 180f;
    private const float SnapshotWriteTimeout = 60f;
    public const string SnapshotFileName = "coopworld.binary";

    private float _nextSend;
    private float _lastRemoteAt = -1;
    private PlayerState _remote;
    private MonitorCursor _localCursor;
    private readonly NativeDesktopPointers _pointers = new();
    private RemotePlayerView _view;
    private readonly WorldReadiness _readiness = new();

    // Host
    private bool _hostWorldStarted;
    private string _hostWorldKind;
    private (uint Id, SnapshotPurpose Purpose, string Path, float Deadline)? _pendingFile;
    private readonly Queue<string> _copiesToSend = new();
    private readonly Queue<(string Path, SnapshotPosition Position, IReadOnlyList<CarrierPayload> Carriers, CoopCampaign Campaign, bool Rebind)> _pairWrites = new();
    private (SnapshotPosition Position, IReadOnlyList<CarrierPayload> Carriers)? _saveCapture;
    private SaveMetadata _loadingPair;
    private (SnapshotPosition Position, IReadOnlyList<CarrierPayload> Carriers)? _snapshotPair;
    private string _saveError;
    /// <summary>Host: a new world's stem, saved once under its own name as soon as the world is ready.</summary>
    private string _initialSave;
    private float _initialSaveAt, _initialSaveGiveUp;
    internal bool NewWorldUnsaved => _initialSave != null;

    // Guest
    private bool _guestLoading;
    private float _guestLoadDeadline;
    private bool _leavingToMenu;
    private bool _runInBackgroundWas;
    private bool _runInBackgroundSet;

    public CoopSession Session { get; } = new();
    public DiagnosticMarkerHandler Markers { get; private set; } = new();
    public NativeObjectState Objects { get; private set; } = new();
    public ActivityWorld Activity { get; private set; }
    private NativeActivity _nativeActivity;
    public NativePcLifecycle Lifecycle { get; private set; }
    public NativePcTransfers Transfers { get; private set; }
    public NativeWorkstations Workstations { get; private set; }
    public NativeMechanisms Mechanisms { get; private set; }
    public NativeCaseAccess Panels { get; private set; }
    public NativeFreebuildTools FreebuildTools { get; private set; }
    /// <summary>The game's own install/removal animations for the other player's edits (task 4e).</summary>
    public NativeEditReplay Replays { get; } = new();
    /// <summary>Host-ordered component installs and removals (task 4e, command 9).</summary>
    public NativeComponentEdits Edits { get; private set; }
    /// <summary>Host-ordered BIOS apply and factory reset (phase 6b).</summary>
    public NativeBios Bios { get; private set; }
    /// <summary>Host-published resulting OS software on the PC's boot drive (phase 6b).</summary>
    public NativeSoftwareSync Software { get; private set; }
    public NativeDesktopInput Desktop { get; private set; }
    public NativePcRepair Repair { get; private set; }
    /// <summary>The host's PC failures and shared fan curves (phase 7, command 14).</summary>
    public NativeSimulation Simulation { get; private set; }
    public NativeToolBenches ToolBenches { get; private set; }
    public NativeCustomization Customization { get; private set; }
    public NativeWorkshop Workshop { get; private set; }
    /// <summary>The messages the HUD shows (<see cref="CoopHud"/>).</summary>
    public HudQueue Messages { get; } = new();
    /// <summary>The message on screen now, or null (for the diagnostics plugin).</summary>
    public string ActiveNotice => (Messages.Toast(Time.realtimeSinceStartup) ?? Messages.Crosshair(Time.realtimeSinceStartup))?.Text;
    /// <summary>Why the last co-op save failed, or null.</summary>
    public string SaveError => _saveError;
    private string _saveErrorShown;
    /// <summary>Reason the last connection or world entry failed, or null. Shown on the main menu.</summary>
    public string LastFailure { get; private set; }
    /// <summary>A reason to show once the main menu is back (the guest left a world). Read with <see cref="TakeMenuMessage"/>.</summary>
    private string _menuMessage;
    public string TakeMenuMessage() { var m = _menuMessage; _menuMessage = null; return m; }
    private bool _returnToCoopMenu;
    /// <summary>The main menu was reached from a co-op world: open it on the co-op list. Read once.</summary>
    public bool TakeReturnToCoopMenu() { var r = _returnToCoopMenu; _returnToCoopMenu = false; return r; }
    /// <summary>Show a short message to this player.</summary>
    public void Notice(string text, HudKind kind = HudKind.Info, float seconds = 6f)
    {
        Messages.Post(text, kind, kind == HudKind.Busy ? HudQueue.BusySeconds : seconds, Time.realtimeSinceStartup);
        Plugin.Logger.LogWarning("[notice] " + text);
    }

    /// <summary>A change of this player was refused: log the whole reason and show a short one. When the other player is
    /// in the way, it says what they are doing (under the crosshair).</summary>
    public void Refuse(string what, string why)
    {
        var host = Session.Role == Role.Host;
        string doing = null;
        if (Activity != null)
            try { doing = HudWording.Doing(host ? ActorSlot.Guest : ActorSlot.Host, Activity, Edits?.Handler); }
            catch (Exception e) { Plugin.Logger.LogInfo("[notice] could not tell what the other player is doing: " + e.Message); }
        var (text, kind) = HudWording.Refusal(why, host, doing);
        Messages.Post(text, kind, kind == HudKind.Busy ? HudQueue.BusySeconds : 5f, Time.realtimeSinceStartup);
        Plugin.Logger.LogWarning($"[notice] {what} refused: {why} (shown as \"{text}\")");
    }
    public string PeerLabel => Session.Role == Role.Host ? "Client" : "Host";
    /// <summary>The local world finished loading (both roles).</summary>
    public bool WorldReady => _readiness.Ready;
    public string WorldWaiting => _readiness.Waiting;
    /// <summary>Guest: a world load from the host's snapshot has been started.</summary>
    public bool GuestLoadStarted { get; private set; }
    /// <summary>Guest: copies of the host's world received after host saves (for tests and logs).</summary>
    public int CopiesReceived { get; private set; }
    /// <summary>Host: a snapshot save is in progress; the save hook ignores it.</summary>
    internal static bool TakingSnapshot { get; private set; }
    internal static CoopController Instance { get; private set; }

    public CoopController()
    {
        Instance = this;
        Session.Log += (string m) => Plugin.Logger.LogInfo("[net] " + m);
        Session.PeerJoined += () => LastFailure = null;
        Session.PeerDisconnected += OnPeerDisconnected;
        Session.RemoteState += (PlayerState s) => { _remote = s; _lastRemoteAt = Time.realtimeSinceStartup; };
        Session.WorldCreated += OnWorldCreated;
        Session.SnapshotReceived += OnSnapshotReceived;
        Session.GuestStateChanged += OnGuestState;
        Session.SpawnReceived += (PlayerState at) => { _spawnAt = at; Plugin.Logger.LogInfo($"[world] the host says this player stood at ({at.X:F2}, {at.Y:F2}, {at.Z:F2}) when it left."); };
        HookChatAndSync();
        if (SteamBootstrap.Service != null)
        {
            SteamBootstrap.Service.InviteRequested += (ulong lobby) =>
            {
                if (CoopSettings.Method == CoopConnectionMethod.LegacySteam) OnSteamInvite(lobby);
            };
            SteamBootstrap.Service.Failed += OnSteamFailure;
        }
    }

    // ---------------- starting and stopping ----------------

    /// <summary>Host: start listening and load a co-op world (new, the most recent, or a chosen save). Call on the main menu.</summary>
    public bool HostWorld(int port, HostStart start, out string error)
        => HostWorld(port, start, null, out error);

    /// <summary>The world <paramref name="start"/> names exists (or, for a new one, doesn't yet). Gives its stem and save file.</summary>
    /// <summary>Host: a backup was put back for the world about to load; said in the world once it starts.</summary>
    private RestoredNote _restoredNote;
    private sealed class RestoredNote
    {
        public RestoredNote(string full, string brief) { Full = full; Short = brief; }
        public string Full { get; }
        public string Short { get; }
    }

    private void NoteRestored(IEnumerable<string> names)
    {
        var list = names.Distinct().ToList();
        if (list.Count == 0) return;
        var quoted = string.Join(", ", list.Select(n => $"\"{n}\""));
        _restoredNote = new RestoredNote(
            $"The latest save of {quoted} couldn't be read (the game may have closed while saving). Its previous save was loaded instead.",
            $"Loaded the previous save of {quoted}.");
    }

    private bool ResolveStart(HostStart start, out string stem, out string file, out string error)
    {
        stem = file = null; error = null;
        var mode = start.Mode;
        var noun = mode == CoopGameMode.Career ? "career" : "world";
        switch (start.What)
        {
            case HostStart.Kind.New:
                stem = start.Name;
                if (CoopSaves.WorldExists(stem, mode)) error = $"There is already a {noun} called \"{CoopWorldNames.WorldName(stem)}\".";
                break;
            case HostStart.Kind.Continue:
                // The newest save that loads (owner decision, phase 8: an unreadable newest save falls back).
                NoteRestored(CoopSaves.RestoreUnreadable(mode));
                file = CoopSaves.NewestReadable(mode)?.Name;
                if (file == null) error = CoopSaves.HasCoopWorld(mode) ? $"None of your co-op {noun}s can be loaded. See the log for why." : $"There is no co-op {noun} to continue.";
                break;
            default:
                file = Path.GetFileName(start.Name ?? "");
                if (file.Length == 0) error = "No co-op world was chosen.";
                break;
        }
        if (file != null)
            stem = mode == CoopGameMode.FreeBuild && CoopSaves.IsEarlierWorld(file)
                ? CoopWorldNames.StemFromName(CoopWorldNames.NextDefaultName(CoopSaves.WorldStems(mode), mode), out _)
                : CoopWorldNames.SafeStem(CoopWorldNames.StemOf(file));
        return error == null;
    }

    private bool HostWorld(int port, HostStart start, ISessionTransport transport, out string error)
    {
        if (transport == null) Stop(null, "Starting a new host session.");
        LastFailure = null;
        if (!GamePatches.Ready) { error = "The co-op save/object hooks could not be installed. See the log."; return false; }
        var menu = Object.FindObjectOfType<NewMainMenu>();
        if (menu == null) { error = "The main menu isn't ready."; return false; }
        if (!ResolveStart(start, out var stem, out var file, out error)) return false;
        var local = GameInfo.Build();
        if (!(transport == null ? Session.Host(port, local, out error) : Session.Host(transport, local, out error))) return false;
        BeginBackgroundRun();
        var career = start.Mode == CoopGameMode.Career;
        var newWorld = start.What == HostStart.Kind.New;
        // A new run gets its own run ID; a saved one takes the ID its pair recorded (read below).
        CoopSaves.EnterHost(stem, career ? CoopCampaign.NewCareer() : CoopCampaign.NewFreeBuild());
        _hostWorldKind = (newWorld ? "new co-op " : "continued co-op ") + (career ? "career" : "world");
        _initialSave = newWorld ? stem : null;

        string name;
        if (!newWorld)
        {
            name = CoopSaves.FindSaveFile(file);
            if (name == null) { Fail($"The co-op {(career ? "career" : "world")} \"{CoopWorldNames.DisplayOf(file)}\" isn't in the save list."); error = LastFailure; return false; }
        }
        else if (career)
        {
            Plugin.Logger.LogInfo($"[world] host starts the new co-op career '{CoopWorldNames.WorldName(stem)}' in '{CoopSaves.CoopDir}'.");
            try { StartNewCareer(); return true; }
            catch (Exception e) { Fail("Could not start the co-op career: " + e.Message); error = LastFailure; return false; }
        }
        else
        {
            name = CoopSaves.FindSaveName(f => f.StartsWith("defaultFreebuild.binary", StringComparison.OrdinalIgnoreCase));
            if (name == null)
            {
                Plugin.Logger.LogWarning("[world] the game's default build isn't in the co-op folder; starting through PlayFree.");
                menu.PlayFree();
                return true;
            }
        }
        Plugin.Logger.LogInfo($"[world] host loads the {_hostWorldKind} '{CoopWorldNames.WorldName(stem)}' from '{CoopSaves.CoopDir}' ('{name}').");
        try
        {
            if (!newWorld)
            {
                var path = CoopSaves.NativeFile(CoopSaves.CoopDir, name);
                if (CoopSaveBackups.Restore(path, CoopSaves.BackupDir, out var problem))
                {
                    Plugin.Logger.LogWarning($"[saves] '{name}' didn't load ({problem}); its backup was put back and loads instead.");
                    NoteRestored(new[] { CoopSaves.DisplayName(name) });
                }
                _loadingPair = CoopSavePair.ReadSidecar(path);
                if (_loadingPair.Campaign.Problem(start.Mode) is { } wrong) throw new InvalidDataException(wrong);
                if (NativeModeProblem(name, start.Mode) is { } native) throw new InvalidDataException(native);
                CoopSaves.SetCampaign(_loadingPair.Campaign);
                if (_loadingPair.Rebind)
                {
                    // Phase 18a: the game stopped between the shop renovation's save and the renovated shop's first save.
                    // Bind the shared IDs from the game, as the renovation's own reload does, and save once loaded.
                    Plugin.Logger.LogWarning($"[saves] '{name}' is the shop renovation's save: its shared IDs are bound afresh in the renovated workshop.");
                    _loadingPair = null;
                    _saveAfterRenovation = true;
                }
            }
            LoadExact(name, CoopSaves.Campaign); return true;
        }
        catch (Exception e)
        {
            Fail($"Could not load the co-op {(career ? "career" : "world")}: " + e.Message);
            error = LastFailure;
            return false;
        }

        void Fail(string why)
        {
            LastFailure = why;
            Stop(null, why);
            CoopSaves.Restore(why);
        }
    }

    /// <summary>
    /// Load one exact co-op save in its mode and scene, for host and guest alike.
    /// <list type="bullet">
    /// <item>Free Build: ContinueFreeBuild's string is a default-save switch, not a filename (a nonempty value prefers the
    /// shipped default save), so use the same lower-level entry point with our exact save.</item>
    /// <item>Career: what <c>NewMainMenu.ContinueCareer</c> does (decompile): <c>gameModeToLoad = CAREER</c>, then
    /// <c>LoadGameFromDir(file, header.m_scene, false)</c>. The scene is the one the run was saved in.</item>
    /// </list>
    /// </summary>
    private static void LoadExact(string name, CoopCampaign campaign)
    {
        var level = Object.FindObjectOfType<LevelLoadPersistency>();
        if (level == null) throw new InvalidOperationException("The game's loading system isn't ready.");
        if (campaign.Problem(campaign.Mode) is { } problem) throw new InvalidDataException(problem);
        NewMainMenu.RefreshControllerInput();
        level.gameModeToLoad = campaign.Mode == CoopGameMode.Career ? GameMode.CAREER : GameMode.FREEBUILD;
        level.LoadGameFromDir(name, campaign.Mode == CoopGameMode.Career ? campaign.Scene : CoopRunner.WorkshopScene, false);
    }

    /// <summary>
    /// Host, new co-op career: what <c>NewMainMenu.PlayCareer</c> does (decompile), without its "overwrite your save?"
    /// prompt (each co-op career has its own files): <c>loadedFromMainMenu</c>, <c>m_isNewGame</c>, Career mode, no hard
    /// mode, the run-down starting shop as the workshop to load, then <c>StartNewGame(CAREER)</c>. The career's first
    /// save under its name follows once the world is ready (<see cref="SaveNewWorld"/>).
    /// </summary>
    private static void StartNewCareer()
    {
        // The game's own accessors, as PlayCareer uses them (Singleton<T>.Instance may create the object).
        var level = PCBS.Singleton<LevelLoadPersistency>.Instance;
        var workshops = PCBS.Singleton<PCBS.WorkshopManager>.Instance;
        if (level == null || workshops == null) throw new InvalidOperationException("The game's loading system isn't ready.");
        if (level.isLevelLoading) throw new InvalidOperationException("The game is already loading.");
        NewMainMenu.RefreshControllerInput();
        level.loadedFromMainMenu = true;
        level.m_isNewGame = true;
        level.gameModeToLoad = GameMode.CAREER;
        level.startHardCareer = false;
        workshops.WorkshopToLoad = CoopCampaign.CareerStartScene;
        level.StartNewGame(GameMode.CAREER);
    }

    /// <summary>Why the game's own header of save <paramref name="name"/> (in the current save folder) says it isn't a
    /// <paramref name="mode"/> save, or null. A header the save list doesn't give is left to the pair's check.</summary>
    private static string NativeModeProblem(string name, CoopGameMode mode)
    {
        SaveGameHeader header = null;
        foreach (var info in SaveLoadSystem.GetSaveGamesWindows())
            if (info.m_name == name || info.m_info?.Name == name) { header = info.m_header; break; }
        if (header == null) { Plugin.Logger.LogWarning($"[saves] no native header listed for '{name}'; relying on its co-op pair."); return null; }
        Plugin.Logger.LogInfo($"[saves] '{name}' native header: mode {header.m_gameMode}, scene '{header.m_scene}', hard {header.m_hardMode}.");
        return (mode, header.m_gameMode) switch
        {
            (_, GameMode.NEWGAMEPLUS) => "New Game Plus isn't supported in co-op yet.",
            (CoopGameMode.FreeBuild, GameMode.CAREER) => "This save is a Career game, not Free Build.",
            (CoopGameMode.Career, GameMode.FREEBUILD) => "This save is a Free Build game, not Career.",
            (CoopGameMode.Career, _) when header.m_hardMode => "Hard mode careers aren't supported in co-op yet.",
            (CoopGameMode.Career, _) when !string.IsNullOrEmpty(header.m_scene) && !CoopCampaign.Supports(CoopGameMode.Career, header.m_scene) =>
                $"This career is in a workshop co-op doesn't support yet ({header.m_scene}).",
            _ => null,
        };
    }

    /// <summary>Host: the run as it is now (the scene can change with the native shop renovation).</summary>
    private static CoopCampaign CurrentCampaign()
    {
        var campaign = CoopSaves.Campaign ?? throw new InvalidOperationException("No co-op run is being hosted.");
        var scene = CoopRunner.Instance?.Scene;
        return RenovationCampaign(scene != campaign.Scene && CoopCampaign.Supports(campaign.Mode, scene) ? campaign.InScene(scene) : campaign);
    }

    public bool Join(string address, int port, out string error)
    {
        Stop(null, "Starting a new join attempt.");
        LastFailure = null;
        if (!GamePatches.Ready) { error = "The co-op save/object hooks could not be installed. See the log."; return false; }
        if (!Session.Join(address, port, GameInfo.Build(), out error)) return false;
        _lastJoin = new JoinTarget(address, port, 0);
        BeginBackgroundRun();
        return true;
    }

    public bool SteamStarting => SteamBootstrap.Service?.Busy == true;
    public bool EpicStarting => EosBootstrap.Service?.Busy == true;
    public bool IsSteamHost => Session.Role == Role.Host && Session.TransportName == "Steam";
    public bool IsEpicHost => Session.Role == Role.Host && Session.TransportName == "Epic";

    private IEosService _observedEos;

    public bool HostEpic(HostStart start, out string error) => StartEpic(start, null, out error);
    public bool JoinEpic(string code, out string error) => StartEpic(null, code.Trim(), out error);

    private bool StartEpic(HostStart start, string code, out string error)
    {
        Stop(null, "Preparing an Epic co-op session.");
        LastFailure = null;
        if (!GamePatches.Ready || !IdleMainMenu)
        { error = "The main menu or co-op hooks are not ready."; return false; }
        if (start is { } world && !ResolveStart(world, out _, out _, out error)) return false;
        if (!PrepareEpic(out error)) return false;
        var eos = EosBootstrap.Service;
        void OnConnected(ISessionTransport transport, string failure)
        {
            if (failure != null) { LastFailure = failure; return; }
            try
            {
                if (!IdleMainMenu)
                { eos.Cancel(); LastFailure = "Return to the main menu before connecting."; return; }
                if (start is { } chosen)
                {
                    if (!HostWorld(0, chosen, transport, out var why)) { LastFailure = why; eos.Cancel(); }
                }
                else
                {
                    if (!Session.Join(transport, GameInfo.Build(), out var why)) { LastFailure = why; eos.Cancel(); return; }
                    _lastJoin = new JoinTarget(null, 0, 0, code);
                    BeginBackgroundRun();
                }
            }
            catch (Exception e)
            {
                LastFailure = "Could not start the Epic session: " + e.Message;
                Stop(null, LastFailure);
                CoopSaves.Restore(LastFailure);
            }
        }
        if (start != null) eos.BeginHost(OnConnected);
        else eos.BeginJoin(code, OnConnected);
        error = LastFailure;
        return error == null;
    }

    private bool PrepareEpic(out string error)
    {
        if (!EosBootstrap.TryStart(out error)) return false;
        var eos = EosBootstrap.Service;
        if (_observedEos == eos) return true;
        _observedEos = eos;
        eos.Failed += (string reason) =>
        {
            if (Session.IsRunning && Session.TransportName == "Epic") LeaveToMenu(reason, failAdmission: false);
            else LastFailure = reason;
        };
        eos.InviteAccepted += OnEpicInvite;
        return true;
    }

    private void OnEpicInvite(string code)
    {
        var menu = CoopRunner.Instance?.Menu;
        if (!IdleMainMenu || EpicStarting) return;
        if (JoinEpic(code, out var error)) menu?.ShowEpicJoining();
        else if (menu != null) menu.ShowMessage(error);
        else _menuMessage = error;
    }

    public bool OpenEpicFriends(Action<string> completed, out string error)
    {
        if (!EosBootstrap.FriendsEnabled)
        { error = "Epic friends are unavailable. Use an invite code."; return false; }
        if (!IsEpicHost && !IdleMainMenu)
        { error = "Open Epic friends from the main menu or your hosted world."; return false; }
        if (!PrepareEpic(out error)) return false;
        EosBootstrap.Service.ShowFriends(completed);
        return true;
    }

    public bool HostSteam(HostStart start, out string error)
    {
        Stop(null, "Preparing a Steam host session.");
        LastFailure = null;
        var steam = SteamBootstrap.Service;
        if (steam?.Available != true) { error = steam?.UnavailableReason ?? SteamBootstrap.Reason; return false; }
        if (!GamePatches.Ready || Object.FindObjectOfType<NewMainMenu>() == null)
        { error = "The main menu or co-op hooks are not ready."; return false; }
        if (!ResolveStart(start, out _, out _, out error)) return false;
        steam.BeginHost(GameInfo.Build(), (ISessionTransport transport, string failure) =>
        {
            if (failure != null) { LastFailure = failure; return; }
            try
            {
                if (!IdleMainMenu) { transport?.Dispose(); steam.Cancel(); LastFailure = "Return to the main menu before hosting."; return; }
                if (!HostWorld(0, start, transport, out var why)) { LastFailure = why; steam.Cancel(); }
            }
            catch (Exception e) { LastFailure = "Could not start the Steam world: " + e.Message; Stop(null, LastFailure); CoopSaves.Restore(LastFailure); }
        });
        error = LastFailure;
        return error == null;
    }

    private bool IdleMainMenu => CoopRunner.Instance?.Scene == CoopRunner.MenuScene && !Session.IsRunning && !_guestLoading && !_leavingToMenu;
    private void OnSteamInvite(ulong lobby)
    {
        var steam = SteamBootstrap.Service;
        if (!IdleMainMenu || steam.Busy || steam.HasLobby)
        { Notice("Return to the main menu, then accept the Steam invite again.", HudKind.Refused); return; }
        if (!GamePatches.Ready) { ShowSteamMessage("The co-op hooks are not ready. See the log."); return; }
        LastFailure = null;
        _lastJoin = new JoinTarget(null, 0, lobby);
        // Open first: opening an ordinary co-op dialog cancels previous attempts.
        CoopRunner.Instance.Menu?.ShowSteamJoining();
        steam.BeginJoin(lobby, GameInfo.Build(), (ISessionTransport transport, string failure) =>
        {
            if (failure != null) { LastFailure = failure; return; }
            try
            {
                if (!IdleMainMenu) { transport?.Dispose(); steam.Cancel(); LastFailure = "Return to the main menu and accept again."; return; }
                if (!Session.Join(transport, GameInfo.Build(), out var error)) { LastFailure = error; steam.Cancel(); return; }
                BeginBackgroundRun();
            }
            catch (Exception e) { LastFailure = "Could not join Steam session: " + e.Message; Stop(null, LastFailure); }
        });
    }
    private void ShowSteamMessage(string reason)
    {
        LastFailure = reason;
        if (CoopRunner.Instance?.Menu != null) CoopRunner.Instance.Menu.ShowMessage(reason);
        else _menuMessage = reason;
    }
    private void OnSteamFailure(string reason)
    {
        if (Session.TransportName == "Steam" && Session.IsRunning) LeaveToMenu(reason, failAdmission: false);
        else if (IdleMainMenu) ShowSteamMessage(reason);
    }

    /// <summary>End the session. <paramref name="toPeer"/> is shown to the other player (null = generic).</summary>
    public void Stop(string toPeer, string why)
    {
        // Publish a completed pair before dropping pending state on a normal menu/quit path.
        if (_pairWrites.Count > 0 && !SaveLoadSystem.WaitingOnThread()) FinishPairWrites();
        if (Session.IsRunning) Plugin.Logger.LogInfo($"Stopping session: {why}");
        Session.Stop(toPeer);
        SteamBootstrap.Service?.Cancel();
        EosBootstrap.Service?.Cancel();
        Objects.Reset();
        Activity?.Reset(); _nativeActivity = null; Lifecycle = null; Transfers = null; Workstations = null; Career = null; Commerce = null; Packages = null; Jobs = null; Day = null; Onboarding = null; NativeAchievements.Reset(); Messages.Clear(); ResetAutosave(); ResetDayEnd(); ResetRenovation();
        DestroyView();
        _pointers.Reset(); _localCursor = default;
        _readiness.Reset();
        _lastRemoteAt = -1;
        _hostWorldStarted = false;
        _pendingFile = null;
        _copiesToSend.Clear();
        _guestPoses.Clear(); _spawnAt = null; _restoredNote = null;
        _pairWrites.Clear(); _saveCapture = null; _loadingPair = null; _snapshotPair = null; _saveError = null; _initialSave = null;
        _guestLoading = false;
        GuestLoadStarted = false;
        ResetSync();
        EndBackgroundRun();
    }

    /// <summary>The main menu is showing: end any session and give the game its solo save folder back.</summary>
    public void OnMainMenu()
    {
        if (SyncKeepsSession && Session.IsRunning)
        {
            // A /sync passes through the menu on purpose; the session and the co-op save folder stay as they are.
            _readiness.Reset();
            Plugin.Logger.LogInfo("[sync] on the main menu; the session stays open.");
            return;
        }
        // Back from a co-op world (or a failed attempt): the menu opens on the co-op list.
        if (Session.IsRunning || CoopSaves.Current != CoopSaves.Mode.None || _menuMessage != null) _returnToCoopMenu = true;
        if (Session.IsRunning)
            Stop(Session.Role == Role.Host ? "The host ended the session." : "The other player left.", "Returned to the main menu.");
        _leavingToMenu = false;
        CoopSaves.Restore("main menu");
        _readiness.Reset();
    }

    public void OnQuit() =>
        Stop(Session.Role == Role.Host ? "The host closed the game." : "The other player closed the game.", "Game closing.");

    // ---------------- per frame ----------------

    public void Update(bool inWorkshop)
    {
        Session.Poll();
        Objects.CleanupCompletedLoads();
        Objects.RefreshBenches();
        if (Session.IsRunning) _readiness.Update(inWorkshop);
        if (inWorkshop && Session.World is { Admitted: true } && Objects.Initialized) Objects.Assembly.Update();
        UpdateOutOfSync();

        // A guest whose session ended while its load was starting must not stay in a world nobody shares.
        if (!Session.IsRunning && CoopSaves.Current == CoopSaves.Mode.Guest && inWorkshop && !_leavingToMenu)
            LeaveToMenu(LastFailure ?? "The co-op session ended.", failAdmission: false);

        if (Session.Role == Role.Host) UpdateHost();
        else if (Session.Role == Role.Client) UpdateGuest(inWorkshop);
        SteamBootstrap.Service?.SetHostReady(IsSteamHost && _hostWorldStarted && WorldReady && Session.World is { Admitted: true });
        EosBootstrap.Service?.SetHostReady(IsEpicHost && _hostWorldStarted && WorldReady && Session.World is { Admitted: true });

        if (inWorkshop) { _nativeActivity?.Update(); Lifecycle?.Update(); Transfers?.Update(); Workstations?.Update(); Mechanisms?.Update(); Panels?.Update(); Edits?.Update(); Bios?.Update(); Software?.Update(); Desktop?.Update(); Repair?.Update(); Simulation?.Update(); ToolBenches?.Update(); Customization?.Update(); Workshop?.Update(); Career?.Update(); Commerce?.Update(); Packages?.Update(); Jobs?.Update(); Day?.Update(); Onboarding?.Update(); NativeAchievements.Update(); Replays.Update(); if (Session.Role == Role.Host) { UpdateAutosave(); UpdateDayEnd(); } }
        else if (Replays.Busy) Replays.Reset();

        UpdateRejoinPosition(inWorkshop);
        _localCursor = inWorkshop && Session.IsJoined && Session.World is { Admitted: true } ? NativeMonitorCursor.Observe(this) : default;
        UpdateRemoteView(inWorkshop);
        _pointers.Update(this, _localCursor, _remote.Cursor,
            _lastRemoteAt >= 0 && Time.realtimeSinceStartup - _lastRemoteAt < RemoteTimeout && _remote.InWorkshop);
    }

    private void UpdateHost()
    {
        UpdateHostSync();
        if (!_hostWorldStarted && _readiness.Ready && CoopSaves.Current == CoopSaves.Mode.Host)
        {
            // Owner decision (3g): a world with packages or physical notes is refused rather than half shared.
            if (NativeWorkstations.Unsupported() is { } unsupported)
            {
                LeaveToMenu($"Co-op can't host this world: it contains {unsupported}. Packages and physical notes aren't shared in co-op yet.", false);
                return;
            }
            try
            {
                Session.World!.BeginGeneration(_hostWorldKind ?? "co-op world");
                if (_loadingPair != null)
                {
                    Session.World.RestoreState(_loadingPair.Position.State);
                    Objects.FinishHostRestore(Session.LocalIdentity.Player);
                    _loadingPair = null;
                }
                Objects.CaptureHost(Session.LocalIdentity.Player);
                Workstations.CaptureHost();
                Career.BindHost();
                Commerce.BindHost();
                Packages.BindHost();
                Jobs.BindHost();
                Day.BindHost();
                Onboarding.BindHost();
                // Saved work/reservations belong to the previous session. Preserve committed objects only.
                Session.World.Submit(CommandTypes.ActorActivity, ActivityWorld.Presence(ActorSlot.Guest, default), out _);
                Session.World.Submit(CommandTypes.ActorActivity, ActivityWorld.Presence(ActorSlot.Host, Session.LocalIdentity.Player), out _);
                _hostWorldStarted = true;
                // Shown longer than other notices: the loading screen may still be fading out.
                if (_restoredNote != null) { AddChat(_restoredNote.Full); Notice(_restoredNote.Short, seconds: 15f); _restoredNote = null; }
                Plugin.Logger.LogInfo($"[objects] host bound {Objects.Model.Pcs.Count} PCs, next ID {Objects.Model.NextId}, world {Objects.Model.WorldId}.");
                _initialSaveAt = Time.realtimeSinceStartup + 1; _initialSaveGiveUp = Time.realtimeSinceStartup + 60;
            }
            catch (Exception e) { Plugin.Logger.LogError(e); LeaveToMenu("Could not bind co-op object identities: " + e.Message, false); return; }
        }
        if (_initialSave != null && _hostWorldStarted && _readiness.Ready) SaveNewWorld();

        if (_hostWorldStarted && Session.IsJoined && Activity.Get(ActorSlot.Guest)?.Player != Session.RemoteIdentity.Player)
            Session.World.Submit(CommandTypes.ActorActivity, ActivityWorld.Presence(ActorSlot.Guest, Session.RemoteIdentity.Player), out _);
        if (_pairWrites.Count > 0 && !SaveLoadSystem.WaitingOnThread()) FinishPairWrites();
        if (_pendingFile is { } p) PollSnapshotFile(p);
        else if (Session.GuestNeedsWorld && _hostWorldStarted && _readiness.Ready && Workstations?.Settled != false &&
            _sync == SyncStep.None && NativeAssembly.CanCapture && OutOfSync == null && !UnsharedGamePcs) TakeSnapshot();
        else if (_copiesToSend.Count > 0 && Session.GuestState == GuestState.InWorld && !SaveLoadSystem.WaitingOnThread()) SendCopy(_copiesToSend.Dequeue());
    }

    private void UpdateGuest(bool inWorkshop)
    {
        UpdateGuestSync();
        if (!_guestLoading) return;
        var now = Time.realtimeSinceStartup;
        if (inWorkshop && _readiness.Ready)
        {
            _guestLoading = false;
            // The host refuses such worlds; never enter one that got through anyway.
            if (NativeWorkstations.Unsupported() is { } unsupported)
            {
                LeaveToMenu($"The host's world contains {unsupported}, which co-op doesn't share yet.", failAdmission: true);
                return;
            }
            if (Session.CompleteAdmission(out var error))
            {
                Objects.FinishGuestRestore(); _loadingPair = null;
                Career?.BindGuest();
                Commerce?.BindGuest();
                Packages?.BindGuest();
                Jobs?.BindGuest();
                Day?.BindGuest();
                Onboarding?.BindGuest();
                Plugin.Logger.LogInfo($"[world] entered the host's world with {Objects.Model.Pcs.Count} bound PCs.");
                OnGuestSyncAdmitted();
            }
            else LeaveToMenu("Could not enter the host's world: " + error, failAdmission: true);
        }
        else if (now > _guestLoadDeadline)
        {
            _guestLoading = false;
            LeaveToMenu($"Loading the host's world took too long (still waiting: {_readiness.Waiting}).", failAdmission: true);
        }
    }

    // ---------------- host: snapshots and copies ----------------

    /// <summary>
    /// A new world is loaded from the game's default build, so it has no save of its own yet. Save it once under its
    /// name (a normal paired co-op save), so it is in Load Game and Continue straight away.
    /// </summary>
    private void SaveNewWorld()
    {
        var now = Time.realtimeSinceStartup;
        if (now < _initialSaveAt) return;
        if (now > _initialSaveGiveUp && Onboarding?.IntroPlaying != true)
        {
            Plugin.Logger.LogWarning($"[saves] the new world '{_initialSave}' was not saved under its name (the game kept refusing); its first autosave will add it.");
            _initialSave = null; return;
        }
        _initialSaveAt = now + 2;
        // The game never saves before its opening intro ends, and can't play on from there.
        if (Onboarding?.IntroPlaying == true) { _initialSaveGiveUp = now + 60; return; }
        if (SaveLoadSystem.WaitingOnThread() || _pairWrites.Count > 0 || _pendingFile != null || _sync != SyncStep.None || Workstations?.Settled == false || Software?.Handler.Busy == true) return;
        var saves = Object.FindObjectOfType<SaveLoadSystem>();
        if (saves == null) return;
        var file = CoopWorldNames.FileOf(_initialSave);
        string path = null;
        try { path = saves.CreateSaveGame(file, false, CoopWorldNames.DisplayOf(file)); }
        catch (Exception e) { Plugin.Logger.LogWarning($"[saves] first save of the new world failed: {e.Message}"); }
        if (string.IsNullOrEmpty(path)) return;
        Plugin.Logger.LogInfo($"[saves] new world saved as '{path}'.");
        _initialSave = null;
    }

    private void TakeSnapshot()
    {
        if (Software?.Handler.Busy == true || Workshop?.Settled == false) return;
        var saves = Object.FindObjectOfType<SaveLoadSystem>();
        var level = Object.FindObjectOfType<LevelLoadPersistency>();
        if (saves == null) return;
        // Owner decision (4d): a joining guest's load closes clips over installed sticks; close them here first.
        try { Mechanisms?.SettleForCapture(); }
        catch (InvalidOperationException e) { Plugin.Logger.LogInfo("[world] snapshot waits: " + e.Message); return; }
        try
        {
            Lifecycle?.ExtendHost(); Lifecycle?.ObserveHost(force: true);
            Career?.FlushHost(); // the snapshot carries the current career
            Objects.Assembly.BindMissing();
            Objects.CaptureHost(Session.LocalIdentity.Player);
            Workstations?.CheckNative();
            _saveCapture = (Session.World.CapturePosition(), Objects.CaptureCarriers());
            ToolBenches?.Snapshotted(); // the guest gets this inventory; a running table session shares only what changes next
        }
        catch (Exception e) { ProjectionFailed("The host's native assembly differs from the accepted world; snapshot capture was refused", e); return; }
        CoopSaves.Recreate(CoopSaves.TransferDir);
        var saveName = level?.SaveName;
        var opened = saves.GetOpenedSaveName();
        string path;
        TakingSnapshot = true;
        SaveLoadSystem.s_saveDir = CoopSaves.TransferDir;
        try
        {
            path = saves.CreateSaveGame(SnapshotFileName, false, "");
            if (string.IsNullOrEmpty(path)) throw new InvalidDataException("The native snapshot save did not start.");
        }
        catch (Exception e) { LeaveToMenu("Could not save the co-op snapshot: " + e.Message, false); return; }
        finally
        {
            SaveLoadSystem.s_saveDir = CoopSaves.CoopDir;
            TakingSnapshot = false;
            if (level != null) level.SaveName = saveName;
            saves.SetOpenedSaveName(opened);
        }
        // Same frame as the save: the snapshot's place in the change stream matches what the save captured.
        var id = Session.BeginSnapshot(SnapshotPurpose.Load);
        _snapshotPair = _saveCapture;
        _saveCapture = null;
        // CreateSaveGame makes the snapshot the game's "current save"; put the real one back.
        if (level != null) level.SaveName = saveName;
        saves.SetOpenedSaveName(opened);
        _pendingFile = (id, SnapshotPurpose.Load, path, Time.realtimeSinceStartup + SnapshotWriteTimeout);
        Plugin.Logger.LogInfo($"[world] snapshot {id} saving to '{path}' (save name kept as '{saveName}').");
    }

    private void PollSnapshotFile((uint Id, SnapshotPurpose Purpose, string Path, float Deadline) p)
    {
        if (SaveLoadSystem.WaitingOnThread())
        {
            if (Time.realtimeSinceStartup > p.Deadline) { Session.AbortSnapshot(p.Id, "the save took too long"); _pendingFile = null; _snapshotPair = null; }
            return;
        }
        _pendingFile = null;
        var file = File.Exists(p.Path + ".zip") ? p.Path + ".zip" : p.Path;
        try
        {
            var bytes = File.ReadAllBytes(file);
            var pair = CoopSavePair.Create(bytes, _snapshotPair.Value.Position, _snapshotPair.Value.Carriers, CurrentCampaign());
            CoopSavePair.WriteSidecar(file, bytes, pair);
            Session.SetSnapshotFile(p.Id, Path.GetFileName(file), CoopSavePair.Pack(bytes, pair));
            _snapshotPair = null;
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError($"[world] snapshot {p.Id}: could not read '{file}': {e.Message}");
            Session.AbortSnapshot(p.Id, "the host could not read its save");
            _snapshotPair = null;
        }
    }

    /// <summary>Called by the save hook after any game save while hosting (not the snapshot saves).</summary>
    internal void OnHostSaved(string path)
    {
        if (Session.Role != Role.Host || string.IsNullOrEmpty(path) || _saveCapture == null) return;
        Plugin.Logger.LogInfo($"[world] host saved '{path}'.");
        if (RenovationRunning) _renovationSave = path;
        // The renovation's save keeps the old shop's bench bindings; a load of it binds afresh (phase 18a).
        _pairWrites.Enqueue((path, _saveCapture.Value.Position, _saveCapture.Value.Carriers, CurrentCampaign(), RenovationRunning));
        HostSaveWritten(_saveCapture.Value.Position.Revision);
        _saveCapture = null;
    }

    internal bool BeforeHostSave()
    {
        if (TakingSnapshot || Session.Role != Role.Host || !Objects.Initialized) return true;
        try
        {
            if (SaveLoadSystem.WaitingOnThread() || _pairWrites.Count > 0 || _pendingFile != null)
                throw new InvalidOperationException("The previous co-op save is still being paired.");
            if (Software?.Handler.Busy == true)
                throw new InvalidOperationException("A software result is still being shared; wait before saving.");
            if (!_syncSaving && Workshop?.Settled == false)
                throw new InvalidOperationException("Workshop decorations are still being shown; wait before saving.");
            var s = Object.FindObjectOfType<SaveLoadSystem>();
            var wc = Object.FindObjectOfType<WorkshopController>();
            var db = PartsDatabase.s_instance;
            if (s == null || s.SpawningPC || wc == null || wc.IsCaseLoading ||
                (db?.m_loadPCOperations?.Count ?? 0) + (db?.m_loadPartOperations?.Count ?? 0) + (db?.m_loadPlugOperations?.Count ?? 0) +
                (db?.m_loadCableOperations?.Count ?? 0) + (db?.m_loadPrefabOperations?.Count ?? 0) > 0)
                throw new InvalidOperationException("Objects are still loading; wait before saving.");
            Lifecycle?.ExtendHost(); Lifecycle?.ObserveHost(force: true);
            Career?.FlushHost(); // the save carries the current career
            if (_syncSaving)
                foreach (var id in Objects.RecoverUnshown(Session.LocalIdentity.Player))
                    AddChat($"Sync: PC {id.Value} wasn't shown on your game; it's in the storage cupboard.");
            // Owner decision (4d): what a reload closes (clips over installed sticks) is closed on both games first.
            if (!_syncSaving) Mechanisms?.SettleForCapture();
            if (!_syncSaving) Objects.Assembly.BindMissing();
            Objects.CaptureHost(Session.LocalIdentity.Player, repair: _syncSaving);
            // A /sync save takes what the host's game shows; any other save must match the shared peripherals.
            if (_syncSaving) Workstations?.CaptureHost(rebind: true); else Workstations?.CheckNative();
            _saveCapture = (Session.World.CapturePosition(), Objects.CaptureCarriers());
            return true;
        }
        catch (Exception e)
        {
            _saveCapture = null; _saveError = LastFailure = "Co-op save was not written: " + e.Message;
            if (e is InvalidDataException && NativeAssembly.CanCapture && !_syncSaving)
                ProjectionFailed("Unconfirmed native assembly state was refused by the save guard", e);
            Plugin.Logger.LogError("[saves] " + LastFailure); return false;
        }
    }

    private void FinishPairWrites()
    {
        while (_pairWrites.Count > 0)
        {
            var p = _pairWrites.Dequeue();
            try
            {
                var file = File.Exists(p.Path + ".zip") ? p.Path + ".zip" : p.Path;
                var bytes = File.ReadAllBytes(file);
                CoopSavePair.WriteSidecar(file, bytes, CoopSavePair.Create(bytes, p.Position, p.Carriers, p.Campaign, p.Rebind));
                _saveError = null;
                Plugin.Logger.LogInfo($"[saves] paired identities with '{file}'.");
                if (Session.GuestState == GuestState.InWorld) _copiesToSend.Enqueue(file);
            }
            catch (Exception e) { _saveError = LastFailure = "The co-op save is incomplete: " + e.Message; Plugin.Logger.LogError("[saves] " + LastFailure); }
        }
    }

    internal bool PrepareNativeLoad(SaveGame save)
    {
        if (_loadingPair == null) return true;
        try { Objects.PrepareLoad(_loadingPair, save, Session.Role == Role.Host, Session.LocalIdentity.Player); return true; }
        catch (Exception e) { LeaveToMenu("Invalid paired co-op save: " + e.Message, Session.Role == Role.Client); return false; }
    }

    private void SendCopy(string path)
    {
        var file = File.Exists(path + ".zip") ? path + ".zip" : path;
        var name = Path.GetFileName(file);
        if (!Protocol.IsValidSnapshotName(name) || !File.Exists(file)) { Plugin.Logger.LogWarning($"[world] not sending copy '{file}'."); return; }
        try
        {
            var pair = CoopSavePair.ReadSidecar(file);
            var bytes = CoopSavePair.Pack(File.ReadAllBytes(file), pair);
            var id = Session.BeginSnapshot(SnapshotPurpose.Copy);
            Session.SetSnapshotFile(id, name, bytes);
        }
        catch (Exception e) { _saveError = LastFailure = "Could not send the paired co-op save: " + e.Message; Plugin.Logger.LogError("[saves] " + LastFailure); }
    }

    // ---------------- guest: receiving and loading ----------------

    private void OnSnapshotReceived(Snapshot s)
    {
        try
        {
            var pair = CoopSavePair.Unpack(s.File);
            if (s.Purpose == SnapshotPurpose.Copy)
            {
                CoopSaves.StoreJoinedCopy(s.FileName, pair.Native, pair.Metadata);
                CopiesReceived++;
                return;
            }
            var menu = Object.FindObjectOfType<NewMainMenu>();
            if (CoopRunner.Instance?.Scene != CoopRunner.MenuScene || menu == null)
            {
                LeaveToMenu("The host's world arrived while this game wasn't on the main menu.", failAdmission: true);
                return;
            }
            var campaign = pair.Metadata.Campaign;
            if (campaign.Problem(campaign.Mode) is { } unsupported) throw new InvalidDataException(unsupported);
            CoopSaves.EnterGuest(campaign.Mode);
            if (s.Position == null || s.Position.Generation != pair.Metadata.Position.Generation || s.Position.Revision != pair.Metadata.Position.Revision ||
                s.Position.ChainHash != pair.Metadata.Position.ChainHash || !s.Position.State.AsSpan().SequenceEqual(pair.Metadata.Position.State))
                throw new InvalidDataException("Snapshot mark and paired save state do not match.");
            CoopSaves.WriteGuestWorld(s.FileName, pair.Native, pair.Metadata);
            CoopSaves.StoreJoinedCopy(s.FileName, pair.Native, pair.Metadata);
            _loadingPair = pair.Metadata;
            var name = CoopSaves.FindSaveName(f => f.Equals(s.FileName, StringComparison.OrdinalIgnoreCase));
            if (name == null) { LeaveToMenu("The game could not read the host's world file.", failAdmission: true); return; }
            Plugin.Logger.LogInfo($"[world] loading the host's {CoopCampaign.ModeName(campaign.Mode)} world '{name}' (scene '{campaign.Scene}', run {campaign.RunId:N}) from '{CoopSaves.GuestSessionDir}'.");
            _guestLoading = true;
            GuestLoadStarted = true;
            _guestLoadDeadline = Time.realtimeSinceStartup + GuestLoadTimeout;
            _readiness.Reset();
            LoadExact(name, campaign);
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError(e);
            LeaveToMenu("Could not load the host's world: " + e.Message, failAdmission: true);
        }
    }

    /// <summary>Guest: leave the host's world and show <paramref name="reason"/> on the main menu.</summary>
    private void LeaveToMenu(string reason, bool failAdmission)
    {
        Plugin.Logger.LogWarning("[world] leaving: " + reason);
        LastFailure = reason;
        _menuMessage = reason;
        OfferRejoin(reason);
        if (failAdmission && Session.IsRunning) Session.FailAdmission(reason);
        Stop(null, reason);
        if (CoopRunner.Instance?.Scene == CoopRunner.MenuScene || _leavingToMenu) return;
        _leavingToMenu = true;
        var loader = Object.FindObjectOfType<NewLoadingScreen>();
        if (loader != null) LoadMenu(loader);
        else Plugin.Logger.LogError("[world] no loading screen found to return to the main menu.");
    }

    /// <summary>Match ExitPanel.Exit's tutorial-scene cleanup before a mod-initiated menu load. Otherwise
    /// LevelLoadPersistency.OnSceneLoaded takes its opening-tutorial branch and skips the menu PC setup that the
    /// loading screen waits for. This is a scene-routing flag, not the saved/shared tutorial progress.</summary>
    private static void LoadMenu(NewLoadingScreen loader)
    {
        var level = Object.FindObjectOfType<LevelLoadPersistency>();
        if (level != null) level.isNewStartObjectiveActive = false;
        loader.LoadScene(CoopRunner.MenuScene, false);
    }

    private void OnPeerDisconnected(string reason)
    {
        DestroyView();
        if (Session.Role == Role.Client)
        {
            var inWorld = CoopRunner.InWorkshop || _guestLoading;
            if (inWorld) LeaveToMenu(reason, failAdmission: false);
            else { LastFailure = reason; Stop(null, reason); }
        }
        else
        {
            // During a /sync reload the next generation start records the guest's absence instead.
            if (Session.World is { Admitted: true } && _hostWorldStarted)
            {
                Session.World.Submit(CommandTypes.ActorActivity, ActivityWorld.Presence(ActorSlot.Guest, default), out _);
                Transfers?.RecoverDeparted(); // a PC the guest carried goes to the shared cupboard
            }
            Plugin.Logger.LogInfo($"[world] the guest left: {reason.TrimEnd('.')}. Still hosting.");
        }
    }

    // ---------------- world setup ----------------

    private void OnWorldCreated(WorldSync world)
    {
        Markers = new DiagnosticMarkerHandler();
        Objects = new NativeObjectState();
        Replays.Reset();
        Activity = new ActivityWorld(Objects.Model);
        Objects.Assembly.Configure(Activity);
        _nativeActivity = new NativeActivity(this, world);
        Lifecycle = new NativePcLifecycle(this, world);
        Transfers = new NativePcTransfers(this, world);
        Workstations = new NativeWorkstations(this, world);
        Mechanisms = new NativeMechanisms(this, world);
        Panels = new NativeCaseAccess(this, world);
        FreebuildTools = new NativeFreebuildTools(this, world);
        Edits = new NativeComponentEdits(this, world);
        Bios = new NativeBios(this, world);
        Software = new NativeSoftwareSync(this, world);
        Desktop = new NativeDesktopInput(this, world);
        Desktop.Bind();
        Repair = new NativePcRepair(this, world);
        Simulation = new NativeSimulation(this, world);
        ToolBenches = new NativeToolBenches(this, world);
        Customization = new NativeCustomization(this, world);
        Workshop = new NativeWorkshop(this, world);
        Career = new NativeCareer(this, world);
        Commerce = new NativeCommerce(this, world, Career.Handler);
        Packages = new NativePackages(this, world, Career.Handler);
        Jobs = new NativeJobs(this, world);
        Day = new NativeDay(this, world);
        Onboarding = new NativeOnboarding(this, world);
        // Career (phase 15c): an install names its exact owned item; the host refuses one that's gone or in use.
        Edits.Handler.ItemCheck = CheckCareerItem;
        Lifecycle.Handler.ItemCheck = CheckCareerCase;
        ResetDayEnd();
        world.Register(CommandTypes.DiagnosticMarker, Markers);
        world.RegisterState(Markers);
        world.RegisterState(Objects);
        world.Register(CommandTypes.ActorActivity, Activity);
        world.RegisterState(Activity);
        world.Register(CommandTypes.PcLifecycle, Lifecycle.Handler);
        world.Register(CommandTypes.PcTransfer, Transfers.Handler);
        world.Register(CommandTypes.PeripheralSwap, Workstations.Model);
        world.Register(CommandTypes.AssemblyManifest, Objects.Assembly.Handler);
        world.Register(CommandTypes.Mechanism, Mechanisms.Handler);
        world.Register(CommandTypes.CasePanel, Panels.Handler);
        world.Register(CommandTypes.FreebuildTool, FreebuildTools.Handler);
        world.Register(CommandTypes.ComponentEdit, Edits.Handler);
        world.Register(CommandTypes.Bios, Bios.Handler);
        world.Register(CommandTypes.Software, Software.Handler);
        world.Register(CommandTypes.DesktopInput, Desktop.Handler);
        world.Register(CommandTypes.PcRepair, Repair.Handler);
        world.Register(CommandTypes.Simulation, Simulation.Handler);
        world.Register(CommandTypes.ToolBench, ToolBenches.Handler);
        world.Register(CommandTypes.Customization, Customization.Handler);
        world.Register(CommandTypes.Workshop, Workshop.Handler);
        world.Register(CommandTypes.Career, Career.Handler);
        world.RegisterState(Career.Handler);
        world.Register(CommandTypes.Commerce, Commerce.Handler);
        world.RegisterState(Commerce.Handler);
        world.Register(CommandTypes.Packages, Packages.Handler);
        world.RegisterState(Packages.Handler);
        world.Register(CommandTypes.Jobs, Jobs.Handler);
        world.RegisterState(Jobs.Handler);
        world.Register(CommandTypes.Day, Day.Handler);
        world.RegisterState(Day.Handler);
        world.Observe(Day.Handler);
        world.Register(CommandTypes.Onboarding, Onboarding.Handler);
        world.RegisterState(Onboarding.Handler);

        world.RegisterState(Software.Handler);
        world.RegisterState(Workshop.Handler);
        world.RegisterState(Workstations);
        world.Rejected += (OperationId op, RejectReason reason, string text) => Plugin.Logger.LogWarning($"[world] {op} refused: {reason} {text}");
        world.Diverged += (string why) => { Plugin.Logger.LogError($"[world] OUT OF SYNC: {why}"); AnnounceOutOfSync(why); };
        world.GenerationStarted += (uint gen, string why) => { Plugin.Logger.LogInfo($"[world] generation {gen}: {why}"); Replays.Reset(); ClearProjectionFault(); };
        world.WorldReplaced += (string why) => LeaveToMenu("The host loaded a different world.", failAdmission: false);
    }

    /// <summary>The game already runs in the background (runInBackground is on in this build); keep it so during a session.</summary>
    private void BeginBackgroundRun()
    {
        if (_runInBackgroundSet) return;
        _runInBackgroundWas = Application.runInBackground;
        _runInBackgroundSet = true;
        Application.runInBackground = true;
    }

    private void EndBackgroundRun()
    {
        if (!_runInBackgroundSet) return;
        Application.runInBackground = _runInBackgroundWas;
        _runInBackgroundSet = false;
    }

    // ---------------- remote player ----------------

    private void UpdateRemoteView(bool inWorkshop)
    {
        if (!Session.IsJoined || Session.World is not { Admitted: true } world ||
            (Session.Role != Role.Client && Session.GuestState != GuestState.InWorld))
        { DestroyView(); return; }

        if (inWorkshop && Time.realtimeSinceStartup >= _nextSend && LocalPlayer.Find(forRemote: true) is { } local)
        {
            _nextSend = Time.realtimeSinceStartup + SendInterval;
            Session.SendState(local with { Cursor = _localCursor });
        }

        var fresh = _lastRemoteAt >= 0 && Time.realtimeSinceStartup - _lastRemoteAt < RemoteTimeout;
        if (inWorkshop && fresh && _remote.InWorkshop)
        {
            _view ??= RemotePlayerView.Create(PeerLabel, CoopSettings.NameTagsOnly);
            _view.SetTarget(_remote);
            _view.SetActivity(RemoteActivity);
            if (!_view.NameTagsOnly)
            {
                _view.SetCarrying(RemoteCarries);
                var other = world.Local == ActorSlot.Host ? ActorSlot.Guest : ActorSlot.Host;
                _view.SetWorkPose(WorkPoseOf(other));
            }
            _view.Update();
        }
        else DestroyView();
    }

    private RemoteWorkPose WorkPoseOf(ActorSlot actor)
    {
        if (ToolBenches?.Handler.Of(actor) != null) return RemoteWorkPose.ToolTable;
        if (Activity?.Get(actor) is not { } activity || activity.WorkingPc.IsNone) return RemoteWorkPose.Free;
        return _remote.Cursor.Visible && _remote.Cursor.Pc == activity.WorkingPc ? RemoteWorkPose.Monitor : RemoteWorkPose.Workbench;
    }

    /// <summary>What the other player is doing at a tool table or with thermal paste, shown under their name (phase 9,
    /// owner decision November 2, 2026), or null.</summary>
    public string RemoteActivity
    {
        get
        {
            if (Session.World is not { Admitted: true } world) return null;
            var other = world.Local == ActorSlot.Host ? ActorSlot.Guest : ActorSlot.Host;
            if (ToolBenches?.LabelOf(other) is { } table) return table;
            if (Workshop?.Handler.Decorator == other) return "Decorating";
            if (Edits?.Handler.Edits.Any(e => e.Actor == other && e.Cleaned) == true) return "Cleaning";
            var paste = Edits?.Handler.Edits.FirstOrDefault(e => e.Actor == other && e.Pasted);
            return paste == null ? null : paste.Part == "remove" ? "Removing thermal paste" : "Applying thermal paste";
        }
    }

    /// <summary>The accepted facts say the other player carries a PC.</summary>
    public bool RemoteCarries
    {
        get
        {
            var remote = Session.Role == Role.Host ? ActorSlot.Guest : ActorSlot.Host;
            return Objects?.Initialized == true && Objects.Model.Pcs.Any(x => x.Location.Place == PcPlace.Carrier && x.Location.Actor == remote) ||
                   Packages?.Handler.Bound == true && Packages.Handler.CarriedBy(remote) != null;
        }
    }
    public bool RemoteBoxShown => _view?.CarryShown == true;
    public string RemoteBoxLook => _view?.CarryLook ?? "none";

    /// <summary>The other player's capsule is currently shown.</summary>
    public bool HasRemoteView => _view != null;
    public Vector3? RemoteViewPosition => _view?.Position;

    /// <summary>Renderer evidence of the other player's view, for the diagnostics plugin's probes.</summary>
    internal object RemoteViewDiagnostic => _view?.Diagnostic();

    /// <summary>Where the remote capsule is relative to the local camera, for test logs.</summary>
    public string RemoteViewReport
    {
        get
        {
            var cam = Camera.main;
            if (_view == null || cam == null) return "remote view: none";
            var pos = _view.Position;
            var to = pos - cam.transform.position;
            return $"remote view at {pos}, {to.magnitude:F1} m from camera, {Vector3.Angle(cam.transform.forward, to):F0}° off view centre, body {_view.BodyLook}, ground speed {_view.GroundSpeed:F2} m/s, pose {_view.PoseLook}";
        }
    }

    /// <summary>The words of the HUD's chip.</summary>
    public HudChip Chip => HudChip.Of(Session.Role == Role.Host, _hostWorldStarted, Session.IsJoined, Session.GuestState, Session.SendingSnapshot,
        SyncRunning, OutOfSync != null);

    /// <summary>Short status suffix for the diagnostics report, or "".</summary>
    public string ProblemSummary
    {
        get
        {
            if (_saveError != null) return " · SAVE FAILED (see log)";
            if (OutOfSync != null) return " · OUT OF SYNC (type /sync)";
            if (SyncRunning) return " · syncing";
            var w = Session.Warnings;
            if (!Session.IsJoined || w.Count == 0) return "";
            return " · Warning: " + w[0] + (w.Count > 1 ? $" (+{w.Count - 1} more in log)" : "");
        }
    }

    /// <summary>One-line session status for the diagnostics report.</summary>
    public string StatusLine
    {
        get
        {
            var s = Session;
            var ping = s.PingMs >= 0 ? $" ({s.PingMs} ms)" : "";
            if (s.Role == Role.Host)
            {
                var head = s.TransportName is "Steam" or "Epic" ? $"Co-op host · {s.TransportName}" : $"Co-op host · LAN port {s.Port}";
                if (!_hostWorldStarted) return head + " · loading world";
                if (!s.IsJoined) return head + " · waiting for Client";
                return head + (s.GuestState switch
                {
                    GuestState.InWorld => " · Client in world" + ping,
                    GuestState.Loading => " · Client loading the world",
                    _ => s.SendingSnapshot ? " · sending world to Client" : " · Client connecting",
                });
            }
            if (s.Role == Role.Client)
                return s.GuestState == GuestState.InWorld ? "Co-op client · in Host's world" + ping : "Co-op client · loading Host's world";
            return "";
        }
    }

    private void DestroyView()
    {
        _view?.Destroy();
        _view = null;
    }
}

/// <summary>Reads the local workshop player: root "Player" (CharacterController) with a "Main Camera" child.</summary>
internal static class LocalPlayer
{
    private static CharacterController _cc;
    private static Transform _camera;

    public static PlayerState? Find(bool forRemote = false)
    {
        if (_cc == null)
        {
            var go = GameObject.Find("Player");
            _cc = go != null ? go.GetComponent<CharacterController>() : null;
            _camera = _cc != null ? _cc.transform.Find("Main Camera") : null;
            if (_cc == null) return null;
        }
        var t = _cc.transform;
        var feet = t.TransformPoint(_cc.center) - Vector3.up * (_cc.height * 0.5f * t.lossyScale.y);
        if (forRemote && WorkPosition() is { } standingAt) feet += standingAt - t.position;
        var yaw = (_camera != null ? _camera : t).eulerAngles.y;
        return new PlayerState(feet.x, feet.y, feet.z, yaw, true);
    }

    private static Vector3? WorkPosition()
    {
        var controller = GameController.Get();
        var state = controller?.GetCurrentState();
        if (state == null || state.TryCast<WalkingState>() != null) return null;

        // Work mode moves the first-person controller under the floor. Its outermost work state remembers
        // where the player stood, even while a paste, cable or inventory state covers it.
        var work = state.TryCast<WorkingOnComputerStateBase>();
        if (controller.m_previousState != null)
            foreach (var previous in controller.m_previousState)
                if (previous?.TryCast<WorkingOnComputerStateBase>() is { } outer) work = outer;
        return work?.m_lastPlayerPosition;
    }

    public static Transform Root => _cc != null ? _cc.transform : null;
    public static CharacterController Controller => _cc;
}

/// <summary>Which co-op world the host plays, and in which mode (phase 15: Host Free Build or Host Career).</summary>
internal sealed class HostStart
{
    public enum Kind { New, Continue, Load }

    private HostStart(Kind what, string name, CoopGameMode mode) { What = what; Name = name; Mode = mode; }
    public Kind What { get; }
    /// <summary>New: the world's stem. Load: the chosen save's name.</summary>
    public string Name { get; }
    public CoopGameMode Mode { get; }

    /// <summary>A new world saved as <paramref name="stem"/> (see <see cref="PCBS2Coop.Network.CoopWorldNames"/>): Free Build
    /// from the game's default build, Career from the game's own new-career start.</summary>
    public static HostStart New(string stem, CoopGameMode mode = CoopGameMode.FreeBuild) => new(Kind.New, stem, mode);

    /// <summary>The most recently saved co-op Free Build world (its named save or its autosave, whichever is newer).</summary>
    public static HostStart Continue { get; } = new(Kind.Continue, null, CoopGameMode.FreeBuild);

    /// <summary>The most recently saved co-op world of <paramref name="mode"/>.</summary>
    public static HostStart ContinueIn(CoopGameMode mode) => mode == CoopGameMode.FreeBuild ? Continue : new(Kind.Continue, null, mode);

    /// <summary>One save chosen on the load screen, by its save list name.</summary>
    public static HostStart Load(string saveName, CoopGameMode mode = CoopGameMode.FreeBuild) => new(Kind.Load, saveName, mode);

}
