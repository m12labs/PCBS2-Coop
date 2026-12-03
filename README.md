# PCBS2 Co-op

Build PCs together in **PC Building Simulator 2**. This unofficial co-op mod lets you share a Free Build workshop: build, test and tune PCs together.

[![GitHub stars](https://img.shields.io/github/stars/m12labs/PCBS2-Coop?style=flat)](https://github.com/m12labs/PCBS2-Coop/stargazers)
[![GitHub open issues](https://img.shields.io/github/issues/m12labs/PCBS2-Coop)](https://github.com/m12labs/PCBS2-Coop/issues)
[![GitHub last commit](https://img.shields.io/github/last-commit/m12labs/PCBS2-Coop)](https://github.com/m12labs/PCBS2-Coop/commits)

> **Early playtest.** Follow the instructions included in the playtest ZIP or [build from source](#installation) using your own copy of the game.

**PCBS2 must be owned and launched through Epic Games Launcher.** The game is not sold on Steam. The mod's optional Steam integration makes joining and inviting friends easier; you still launch the game through Epic.

## At a glance

| Fact | Status |
| --- | --- |
| Players | **2 for now** (one host and one guest); goal: **up to 4 players** |
| Joining | **Epic join codes** or **Direct IP** |
| Epic Games invites | Optional overlay integration, pending in-game verification |
| Free Build gameplay | **[90/90 applicable checks passed](docs/needs_testing.md)** at version 0.57 |
| Automated checks | **1,032 passed** for version 0.114 |
| Development version | **[0.114](Directory.Build.props)** ([changelog](CHANGELOG.md)) |
| Platform | **Epic Games Launcher · Windows x64** |

Development is active, and in-game testing is moving slowly as time allows. If you have a copy of the game and want to try a development build with a friend, we’d welcome your help. Pick a case from the [Career testing checklist](docs/career-testing.md) or share a bug you ran into. Include your game and mod versions, whether you were hosting or joining, how you connected, and what you did before it happened. [Join the Discord](https://discord.gg/fVJZtqKYrc) · [Report an issue on GitHub](https://github.com/m12labs/PCBS2-Coop/issues) · [Follow the roadmap](plan.md)

## What's synced?

Free Build highlights below; see the **[full sync tracker](docs/sync-progress.md)** for detailed progress.

| Area | Shared in Free Build |
| --- | --- |
| Building | PCs, parts, storage, panels, latches, cables, power and water cooling |
| Software and tuning | BIOS, desktop input, programs, benchmarks, GPU Tuner, Fan Control and failures |
| Tools and customization | Peripherals, thermal paste, finished tool-table results, case designs, lighting and custom cables |
| Workshop | Decorator, wallpapers and PC imports |
| Sessions and players | Late join, Rejoin, saves, backups, animated avatars with solid player colours, chat and `/sync` |

**Career is experimental.** The source includes hosting, saves, shared progression and inventory, shopping, deliveries, PC Bay and jobs with a shared inbox. Two local game instances verified a single payout for the first virus job, removal of the returned PC, a save restored after restarting, and the guest’s return via the visible **Rejoin** button. The opening tutorial’s pointers, cards and e-mail screens, and picking up the first virus job’s PC, also ran on two local instances. Showcase jobs, End Day and multi-day sessions across two machines still need testing. [Career checklist](docs/career-testing.md)

## Installation

Building from source requires Windows x64, your own copy of PCBS2 installed through **Epic Games Launcher**, PowerShell and the **.NET SDK 10**. The plugin uses BepInEx 6 IL2CPP and targets .NET 6 for the loader's runtime.

The reference setup uses **Unity 6000.2.6f2** and **BepInEx 6 IL2CPP win-x64** pinned to `6.0.0-be.791+b782da4`. Both players must be on the same game build.

<details>
<summary>Build and install from source</summary>

### Path placeholders

All paths here are relative paths or placeholders for your own setup.

| Placeholder | Meaning |
| --- | --- |
| `<RepoDir>` | Your repository checkout. |
| `<GameDir>` | The game folder containing `PCBS2.exe`. |

### Tell the build where your game is

From your repository checkout:

```powershell
Set-Location '<RepoDir>'
Copy-Item .\Directory.Build.local.props.example .\Directory.Build.local.props
```

Edit `Directory.Build.local.props` and set `GameDir` to the folder containing `PCBS2.exe`. That file is git-ignored, so your path stays local. Setting the `PCBS2_GAME_DIR` environment variable or passing `-p:GameDir=...` works too.

### Build and install

In your repository checkout, install the pinned BepInEx loader. The script verifies the archive and preserves an existing install.

```powershell
.\scripts\Install-Loader.ps1
```

Launch the game once through Epic Games Launcher and quit so BepInEx generates `BepInEx\interop`. Fetch and verify the pinned Steamworks dependency, then build and deploy the plugin to `<GameDir>\BepInEx\plugins\PCBS2Coop`.

```powershell
.\scripts\Get-Steamworks.ps1
dotnet build PCBS2Coop.sln -c Release
```

The build also deploys the optional diagnostics plugin, `PCBS2Coop.Diagnostics.dll` (see **Diagnostics for bug reports** below). Close the game before building; Windows locks the plugin files while it runs. The build compiles against the interop assemblies BepInEx generates from your own game; decompiled dummy DLLs can't replace them.

To remove the loader again, run `.\scripts\Uninstall-Loader.ps1`. It restores or removes exactly the files the installer recorded.

</details>

### Verify the install

Launch PCBS2 through Epic Games Launcher, then open `<GameDir>\BepInEx\LogOutput.log` and look for:

```text
[Info   :PCBS2 Coop] PCBS2 Coop 0.114 loaded.
```

The main menu also gains a **Co-op** entry above Options, and a GitHub icon with the mod version in the bottom row.

## Play together

Both players launch their own copy through **Epic Games Launcher** and need the same mod version and game build. On the main menu, click **Co-op**:

- **Host Free Build:** **New Game** names and starts a world, **Continue** opens the most recently saved one, and **Load Game** lists them all. Each world has its own autosave, shown as "(auto)".
- **Host Career:** the same New Game, Continue and Load Game choices for the Career mode under development.
- **Join a Friend:** paste the host's invite code and choose **Join by Code**. For direct IP, choose **Join by IP**, enter the host's IPv4 address and port (default `7777`), then click **Connect**.
- **Co-op Options:** choose **Epic** or **Direct IP**. Set the host port, autosave interval, and whether to show player models or just name tags.

**Epic join codes.** Host through Epic, open the pause menu after the workshop loads, and click **Copy Invite Code**. The guest opens **Co-op → Join a Friend** and pastes it. EOS tries a direct connection and can fall back to its relay. The code works while the host's lobby is open.

Starting the game and creating an Epic lobby passed on the Epic install. A guest loading the world from a second PC over direct P2P and relay is a playtest target.

**Building and configuring Epic support.** Extract the Epic Windows x64 C# SDK archive into `.local/eos-sdk` so `SDK/Source` and `SDK/Bin` are inside it. The build picks up the SDK automatically. Both PCs need the same EOS product, sandbox, and deployment. Put their settings in `BepInEx/config/PCBS2Coop.Eos.json` with keys `ProductId`, `SandboxId`, `DeploymentId`, `ClientId`, and `ClientSecret` from a desktop client policy.

**Testing the Epic Friends overlay.** Link the client to an Epic Account Services application with basic profile, friends and presence permissions. Set `EnableEpicFriends` to `true` in the JSON and restart the game. Organization members can test before brand review. From **Join a Friend**, open **Epic Friends** to accept an invite. The host uses **Invite Epic Friends** in the pause menu.

**Legacy Steam invites are available in source builds.** With the game closed, set `Method = LegacySteam` under `[Connection]` in `BepInEx/config/com.macery12.pcbs2coop.cfg` on both PCs. Keep Steam running alongside the Epic-launched game. After hosting, open the pause menu and click **Invite Friends**. The guest accepts the invite with PCBS2 open on its main menu. [Steam dependencies and App ID notes](third-party/Steamworks.md)

The guest can join at any time while the host is in the workshop, and can leave and rejoin. For LAN, `127.0.0.1` only reaches the same PC; allow the game through Windows Firewall on your private network if prompted, or forward the UDP port for direct-IP play outside your LAN.

**Saves.** Free Build worlds use `<GameDir>\Saves\Coop` and Career worlds use `<GameDir>\Saves\Coop\Career`. Each native save needs its matching `.coop` sidecar. Co-op saves have their own save format number (currently 1, since 0.104): a build loads saves in its own format only and tells you when a save is from another one. Co-op worlds saved by 0.103 or earlier can't be loaded; start a new world.

The host saves on an interval (Co-op Options, default 5 minutes), on Exit and from the Save screen; the game's own autosaves are skipped in co-op. If a save is interrupted, Continue restores a readable backup or selects the newest readable save, with a notice. The guest uses a temporary folder and keeps the host's latest save in that mode's `Joined` subfolder. Guests can't save, load or reset the world. Solo saves stay separate.

**Pause and leaving.** The Esc menu is personal for both players; the session keeps running. The host's pause-menu Load Game and Reset reload both games. If the host leaves, the guest returns to the main menu with the reason. If the guest leaves, the host keeps playing, and a PC the guest was carrying goes to the storage cupboard. A guest whose connection drops gets a **Rejoin** button.

**Shared PCs.** The host checks PC changes, which then happen on both screens. You can work on separate PCs at the same time, and your teammate's activity shows under their name.

**Diagnostics for bug reports.** Release downloads don't include `PCBS2Coop.Diagnostics.dll`; development builds install it. If you're asked for diagnostics, put that file in `<GameDir>\BepInEx\plugins\PCBS2Coop` next to the `PCBS2Coop.dll` from the same build. Press **F1** on the main menu or in the workshop to open a live panel (the game keeps running). **F2** saves a zip to `<GameDir>\BepInEx\PCBS2Coop-diag\reports` with the logs, the mod's settings, the session and world state and the current co-op save. **F4** opens that folder. IP addresses, Steam and Epic IDs, player IDs and your Windows user name are masked in the text files; save files go in unchanged. Nothing is uploaded. For a problem between two games, both players save a zip. Checked in game on the main menu (panel, census and zip); use in the workshop is not checked yet.

**Chat and /sync.** Press **Enter** in the workshop to type, **Enter** again to send and **Esc** to cancel; the game ignores your keys while you type. If a game can't show a change, its chip (top left) says **Out of sync** with a yellow triangle. Press **F8** twice or type `/sync` to fix it: the host saves the world and both games reload it, which takes a short loading screen. A guest's `/sync` asks the host first; the host answers with **F8** or **F9** (or `/yes`, `/no`). A red **!** in the chip means the mod logged an error; hold **F6** for details. A PC the guest is carrying goes to the storage cupboard during the reload. `/help` lists the commands.

## Development and testing

```powershell
dotnet run --project tests/PCBS2Coop.Network.Tests -c Release   # network tests, no game needed
dotnet build PCBS2Coop.sln -c Release                           # build and deploy the plugin
```

An opt-in two-instance self test plays a full session on one PC (new world, late join, changes during the load, pause, saves, both players leaving, Continue and rejoin) using disposable save folders. It and every probe live in the diagnostics plugin, which the build deploys; without that DLL the mod ignores these variables. Set `PCBS2COOP_AUTOTEST=host` for one game launch and `=join` for a second; see [AGENTS.md](AGENTS.md) for details. Phase 3 object checks use the opt-in probe scripts in `scripts/` (`Start-Phase3Probe.ps1`, `Stop-Phase3Probe.ps1`, `Test-Phase3Reload.ps1`); the commands and evidence are in the [phase 3 audit](docs/audit/phase-3.md).

Source layout: `src/PCBS2Coop.Network` contains the Unity-free session, handshake, host-ordered world changes and snapshot transfer over LiteNetLib; `src/PCBS2Coop.Plugin` contains the BepInEx/Unity side; `src/PCBS2Coop.Diagnostics` contains the optional diagnostics plugin (F1 panel, zip, self test and probes); `tests/PCBS2Coop.Network.Tests` contains executable network scenarios. Keep Unity calls on Unity's main thread.

See the [roadmap](plan.md), [sync tracker](docs/sync-progress.md), [gameplay acceptance](docs/needs_testing.md), [player model plan](docs/playermodel.md), [audit reports](docs/audit/README.md) and [contributor notes](AGENTS.md). The [decompile workflow](il2cpp-decompile.md) describes how to produce the local research workspace from your installation.

## License and disclaimer

[MIT](LICENSE). PCBS2 Co-op is an unofficial fan project, not affiliated with the developers or publishers of PC Building Simulator 2. The game and its assets belong to their respective owners. This repository distributes no game code or game assets.

The remote player character is an adaptation of Mannequiny by GDQuest, Luciano Muñoz, and contributors under CC BY 4.0. Locomotion uses Quaternius's Universal Animation Library under CC0. [Asset credits and licenses](third-party/Mannequiny.NOTICE.md)
