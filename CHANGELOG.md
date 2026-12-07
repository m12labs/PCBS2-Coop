# Changelog

Every mod version, newest first. Two players must run exactly the same mod version to join; there are no separate protocol or message versions. **Saves** lines mark versions that changed what a co-op save holds. From 0.104 that is tracked by its own number, the save format (`CoopSavePair.SaveFormat`).

Entries up to 0.103 were rebuilt from commit messages, [the sync tracker](docs/sync-progress.md), the phase audits and the version notes that used to sit in code comments. Versions without a note were short-lived development builds.

## 0.121 (December 7, 2026)

- Removes the Steam integration. Players join with an Epic invite code or by IP address (Direct IP, also on a local network). The Steam invite, lobby and friends list, the `LegacySteam` connection setting, the Steamworks dependency and its scripts, the Steam smoke test and the diagnostics Steam probe are gone. A config still set to `LegacySteam` now uses Epic.
- The README follows the project page on m12labs.net.
- All 1,055 automated checks passed. Not run in game.

## 0.120 (December 3, 2026)

- Letting go of a shared screw keeps its angle and depth and frees it for the other player. Players can still turn different screws at the same time.
- The owner confirmed same-screw handoff in a two-player game with Auto-Screw off.

## 0.119 (December 3, 2026)

- Either player can change the tool switches in the Free Build pause menu, including Auto-Screw. The host orders the change, both games update their tool inventory and open options, and the native save carries the result. Finish a running PC edit before changing tools.

## 0.118 (December 3, 2026)

- Extends the shared panel-removal screw interaction to a fitted PCIe lock. The lock's own screws get stable IDs on first use. The game's native removal still handles the surrounding generated bracket screws. Existing format 2 co-op worlds can Continue.
- The owner confirmed shared PCIe lock removal. Both local logs show shared turns and the native removal on two PCIe locks.

## 0.117 (December 3, 2026)

- Ordinary cable connections and disconnections share sooner once the game shows the expected cable change and goes idle. The previous wait remains for splitter, adapter, inventory and power changes. Cable replays on the same PC run in order. Two-player timing needs an in-game check.

## 0.116 (December 3, 2026)

- During shared panel removal, the game's screw outlines show which screws still need turning and which screw the local player is aiming at. The panel outline is hidden during that work, and the screw outlines clear when the work ends or the player leaves the bench.
- The owner confirmed screw outlines in two local games. Both logs show the four-screw side panel removed after shared work.

## 0.115 (December 3, 2026)

- Two players can loosen different screws on a supported case panel. Either player starts the usual removal gesture. Both can then aim at a screw and hold the action button. The host orders the turns and removes the panel once all required screws are loose.
- Leaving the workbench or disconnecting rolls back unfinished turns from that player. Confirmed loose screws stay loose and can be saved after leaving the shared work. Shared screw work starts with ordinary case-panel removal.
- **Saves:** save format 2 stores confirmed loose screw endpoints. Co-op saves from 0.114 and earlier require a fresh co-op world.
- All 1,040 automated checks passed. The Epic game build `c3b2df8d` loaded 0.115 and installed its hooks without logged errors. The owner saw screw movement on both screens and completed a side-panel removal in two local games on build `92d05e5a`.

## 0.114 (December 1, 2026)

- Fixes Collect missing for the player who hadn't carried the job's PC back ("Go to PC" instead). The bench a PC had left kept that PC's old record on the other game, and the game's job check found that one first. The same fault could keep a job unfinished on the host after the client carried its PC back. A returned PC's job is now also checked at once, and a job finished on the host stays finished on the client.
- Fixes an error in every frame at the first virus job's "collect your pay" step on the game that followed the other player there. The step lacked the e-mail app an earlier step remembers; it, the virus scanner and the workstation are now found again.
- The virus scanner scans and cleans at the same speed on both games (the speed at 60 frames a second) and finds the same number of files. It used to advance once per drawn frame, so the game with more frames finished seconds earlier.
- Not run in game.

## 0.113 (December 1, 2026)

- New co-op HUD ([design](docs/hud-redesign.md)). The line at the top is gone. A small chip in the top left corner shows the other player or what the game waits for, with a red "!" once this mod logged an error (also while in sync) and a yellow triangle while this game is out of sync. No message covers them.
- "The other player is changing this" now shows under the crosshair, says who does what ("Client is installing a part here") and fades. It never stacks.
- Other messages show at the bottom centre, one at a time, with an icon for what they are. Refusals are short; the whole reason is in the log.
- Hold F6 for the details: connection, ping, errors this session, warnings such as the install ID (no longer on screen all the time) and the latest messages.
- F8 asks to sync both games: a second F8 confirms, F9 cancels, and the host answers the client's request with the same keys. `/sync`, `/yes` and `/no` still work. That request and "Client is ready to end the day" stay on screen until answered.
- The chat moved up, off the game's controls, and scales with the window.
- Game run on 0.112: the pickup fix works. Game run on 0.113: the owner says the new HUD looks good; chip, sync and a clean start ran on both games. The messages under the crosshair and the other checks are in needs_testing.md.

## 0.112 (November 30, 2026)

- Fixes the host going out of sync when it picked up a PC with a USB device in it (the first virus job). A pickup returns the device to the inventory and the game removes it at the end of the frame; the mod compared the PC earlier in that same frame.
- Game run on 0.111: the e-mail screens work. The rest of this version is not run in game.

## 0.111 (November 30, 2026)

- Fixes a player whose e-mail app stopped taking clicks while it worked for the other. A tutorial locks the desktop down to one control, on each game for itself, and a game that followed the other player past a step kept the old lock. In co-op the tutorials no longer lock anything: pointers and texts stay, every control stays usable, and a monitor can always be left.
- After a load, both games return to the same e-mail step, and to selecting the e-mail instead of accepting one that isn't open.
- The "click Inbox" step no longer opens another folder on one game only.
- Game run on 0.110: the e-mail lists match. The rest of this version is not run in game.

## 0.110 (November 30, 2026)

- Fixes the guest's e-mail app listing every e-mail twice after the host's inbox changed, so a click opened a different e-mail on each game. The app's rows are now filled again from the host's lists (also in minimised windows and the tablet), and the open folder, scroll and selection stay.
- The guest no longer replaces and redraws its inbox when it already shows what the host has.
- Game run on 0.109: the workbench exit fix and the tutorial guides work. The rest of this version is not run in game.

## 0.109 (November 30, 2026)

- Fixes a player stuck in work mode (and "PC is in use" for the other) after the other player left the workbench: their tutorial went on to a step that allows no exit. On a tutorial step a game followed from the other player, the exit is always allowed.
- Ending a tutorial guide no longer fails (and waits two seconds) when the part it guided is already used: the guides inside it are stopped first. Guides left behind by leaving the screen are stopped, so the next visit starts its own.
- A game that follows the first tutorial past the workbench gets the bench's cable connectors back.
- Game run on 0.108: the GPU step and the shared tutorial cards work. The rest of this version is not run in game.

## 0.108 (November 30, 2026)

- Fixes the 0.106 guide change sending both games back to "install the GPU": while a game ended its guide it also sent its old step as a move of its own. A game now sends a step only when its own step changed; if only the other player's did, it follows.
- Tutorial cards (such as "Pick Up Your PC") that come up for one player come up for the other too. Before, a card came up on the game that ran the step, which was the host's for some of the guest's actions.
- Game run on 0.107: the stuck-intro fix works. The rest of this version is not run in game.

## 0.107 (November 30, 2026)

- Fixes a Career world that loaded stuck: no pause menu, no tutorial and no way to open the delivery boxes. A new world's first save was made while the opening intro was still playing, and the game can't play on from there. Co-op saves now wait for the intro to end, and the host finishes the intro of a world that was already saved during it (such a world doesn't need to be started again). Not run in game.

## 0.106 (November 30, 2026)

- Fixes a tutorial pointer that stayed on the old step for the second player, for example on Graphics Cards after the other player had installed the GPU. Before a game follows the other player past a step, it ends its own running guide for that step through the guide's own finished state. Covers the install, removal, screw, part selection, power-on and exit guides. The `/outlines` and followed-step log lines now name a running guide. Not run in game.

## 0.105 (November 30, 2026)

- Fixes a desync when a USB drive goes into a PC whose motherboard a player installed. The new board also listed the USB ports of its own preview, so the two games numbered the port differently. The guest then reloaded the PC without the drive (a different boot message on each game), went out of sync and could not rejoin. Not run in game.

## 0.104 (November 29, 2026)

- The mod version is now the only version. The last per-feature markers are gone: the workshop state's version byte, the inbox layout byte and the `v2:` catalog binding prefix.
- Co-op saves get their own save format number, starting at **save format 1**. A build reads its own format only. A save in any other format is refused, and the message names the mod version that wrote it.
- Version history moved out of code comments into this file.
- **Saves:** save format 1. Co-op saves from 0.103 and earlier no longer load; start a new co-op world. All readers for older layouts, optional world states and optional trailing fields were removed.

## 0.103 (November 29, 2026)

- Epic join codes: Epic Device ID sign-in and lobby creation (passed on the Epic install).
- Power restoration skips repeated native bench and cable searches when a PC needs no work.
- The self test, audit probes, Steam probe and census moved into the optional `PCBS2Coop.Diagnostics.dll`, with an F1 panel (F2 diagnostics zip, F3 census, F4 open folder). Without it the mod ignores every `PCBS2COOP_*` test variable.

## 0.102

- Development build of the 0.103 performance and Epic work.

## 0.101

- Performance: a same-PC two-instance Free Build retest with name tags ran at a median of about 144 FPS, up from 45–46 FPS on 0.100.

## 0.100

- Development build of the 0.103 performance and Epic work.

## 0.99 (November 18, 2026)

- Removes the temporary tracing from 0.98; behaviour is unchanged. Career co-op testing checkpoint.

## 0.98 (November 18, 2026)

- Career menu returns clear the native tutorial scene-routing flag, as a normal Exit does. A guest's loading screen now ends and the Rejoin button shows. The fix also covers the shared `/sync` menu-return paths. Passed in game.

## 0.97

- Tracing build for the guest menu-return investigation (fixed in 0.98).

## 0.96

- Tracing build for the guest menu-return investigation (fixed in 0.98).

## 0.95 (November 18, 2026)

- First-job settlement checkpoint: the first virus job's Collect pays once on both games and retires its PC. The pair cold-restored, a restarted guest rejoined the live host, and guest bench movement and host Exit passed.

## 0.94

- Exposes native door and day-screen acceptance controls in the isolated probe.

## 0.93

- Job, mail and inbox guards refuse a mirrored desktop click before projection starts.

## 0.92

- Job PC removal is checked after native destruction, waiting one frame for `Object.Destroy` while keeping the PC's custody. Saves wait until retirement settles. Ledger evidence is recorded.

## 0.91 (November 17, 2026)

- Agreed power is restored through later tutorial input gates (load only; a player's own power gestures keep their gates).

## 0.90

- PC pickup includes case USB ports, and inbox updates keep the host's job display caches (`m_pcStatus`).
- **Saves:** inbox data gains the job status map.

## 0.89

- Exposes native workstation cable choices to the isolated probe. A guest run found that native pickup also removes front-port USB devices.

## 0.88

- Replays the owned reusable USB tool and clears previews before a reload. A reusable USB install copies an owned template and never grants a missing tool.

## 0.87

- Pickup rebinding prefers the live carried record over a cleared bench cache.

## 0.86

- Physical assembly bindings refresh after a bench pickup.

## 0.85

- Accepted PC transfers carry USB retirement, resource versions and a host-predicted assembly profile; native pickup USB removal is ordered in transfer confirmations.

## 0.84 (November 17, 2026)

- The opening tutorial reached COMPLETE on both games and cold-restored. The isolated Career probe shows native inbox fingerprint details. Found here: moving the virus PC left stale USB part facts (fixed in 0.85–0.91).

## 0.83 (November 16, 2026)

- Bounded test input includes walking's `InputButton.ConsumeDown` seam.

## 0.82

- Bounded, state-scoped test input (`input-hold`, `gesture-pickup`) and native Career evidence (`career-report` digests of jobs, inbox, calendar and ledger) for cursor-locked testing.

## 0.81

- The avatar uses the game's compiled HDRP/Lit shader with plain material defaults, so player colours are solid.

## 0.80

- Install screw positions use the install camera (`InstallingPartState.m_camera`); opt-in test camera view (`work-view`).

## 0.79

- A followed tutorial step waits for the other player's panel or edit replay without a time limit, so a slow hand-turned screw can't advance the next step early.

## 0.78

- The first paired restore matches native case panels to the saved world before identity validation.

## 0.77

- Career starts at day zero, and the day state tells a ready mark on day zero from no mark. Tutorial refit steps bind their slot caches from shared panels when the other player removed them.
- **Saves:** the day state gains a ready flag.

## 0.76 (November 16, 2026)

- Corrects isolated Career probe resume paths and closes a failed test setup.

## 0.75

- Bundled plain player material (`PlayerModel.FlatLit`) for remote palette colours; isolated held-action test input (`action-hold`).

## 0.74

- Opt-in Career test launch and observation (`Start-Phase6Probe.ps1 -World career`).

## 0.73 (November 12, 2026)

- A tutorial step from the other player waits while their part or panel change isn't shown here yet, and follows again once if this game steps back right after following. `/outlines` names outline colours and the renderers under the screen centre.

## 0.72

- Bracket screws and the screws inside a fitted PCI lock are left out of assembly manifests. The other player's finished panel change replays through the game's own edit replay.
- **Saves:** manifests no longer list those screws.

## 0.71 (November 12, 2026)

- Owner decision: bracket screws aren't shared. Removed case panels (`Case_SKU/Panel`) are left out of shared Career items. Following a first-tutorial step runs the game's own step-end handler.

## 0.70 (November 12, 2026)

- A replayed install fits automatic power adapters after settling. Outline entries whose object is gone or hidden are pruned.

## 0.69 (November 10, 2026)

- Owner request: in Career the other game replays a part edit only at its commit (screws are turned by hand); Free Build still replays live.
- A PC save refreshes the case's power adapter slots first. Loaded PCs match the shared panels before binding.
- Tutorial outlines in the action-tip colour are cleared, and Uncle Tim's note follows the other player.

## 0.68 (November 10, 2026)

- Owner decision: Career panel screws are turned by hand. A panel request holds the PC for the requester until their game finishes, and the other game shows the change only then.
- Power adapter part paths count filled adapter slots only; destroyed adapter slots are dropped.
- Following a tutorial step clears the old step's outlines; the first tutorial's PC step code is guarded in co-op. A failed manifest check names what differs.
- **Saves:** power adapters are named by their order among filled slots.

## 0.67 (November 10, 2026)

- Phase 18a: Career fault model tests run every Career action through repeated, late, lost and interrupted requests. A host save waits for the client's job actions; an interrupted shop renovation loads again.
- **Saves:** the sidecar gains a flag byte (the renovation's save binds IDs afresh).

## 0.66 (November 10, 2026)

- Phase 17e: shared inbox organization and tutorial progress (command 23); achievements stay with the player who earned them.
- **Saves:** tutorial state added.

## 0.65 (November 10, 2026)

- Phase 17d: End Day ready check (command 22), bills and the renovation offer from either player, and the shop renovation as a host world change.
- **Saves:** day state added; job state gains e-mails.

## 0.64 (November 10, 2026)

- Phase 17c: shared cleaning (the vacuum) and job objective results decided by the host's game.

## 0.63 (November 9, 2026)

- Phase 17b: either player's job actions, and the host's inbox, job lists and calendar (command 21).
- **Saves:** job state added.

## 0.62 (November 9, 2026)

- Phase 16d: PC Bay, shares, shop-front prices and PCs the host's game makes by itself (adopted PCs).
- **Saves:** PCs can have the adopted origin.

## 0.61 (November 9, 2026)

- Phase 16c: shared delivery box, packages and job notes (command 20).
- **Saves:** package state added; the delivery box becomes an owned-item list.

## 0.60 (November 8, 2026)

- Phase 16b: shared shop carts, checkout and part sales (command 19).
- **Saves:** shop state added.

## 0.59 (November 8, 2026)

- Phase 15c: shared Career numbers, ledger and owned items (command 18).
- **Saves:** career state added.

## 0.58 (November 8, 2026)

- Phase 15b/15d: Host Career, mode-aware saves and admission.
- **Saves:** new sidecar layout with the world's campaign (mode, run ID, scene).

## 0.57 (November 8, 2026)

- Closes the Free Build gameplay checklist (90/90 applicable checks). Restores the original PSU lead when loading automatic splitters.
- The remote avatar is Mannequiny, with poses driven by co-op activity.

## 0.56 (November 8, 2026)

- Waits for the native automatic splitter install before settling.

## 0.55 (November 8, 2026)

- The mirrored desktop's program manager starts on its own workstation.

## 0.54

- Program manager workstation work leading to 0.55.

## 0.53 (November 8, 2026)

- Shared part edits stay open while manual screws and standoffs wait for input. Native USB replay resolves the edited workstation. The live boot drive is reconciled and its installed apps refreshed.

## 0.52 (November 8, 2026)

- The workshop's native wall colour picker and pulse controls are shared.

## 0.51 (November 7, 2026)

- Native reservoir clone caches stay out of new bindings.

## 0.50 (November 7, 2026)

- Native child states close after a refused tool table claim.

## 0.49 (November 7, 2026)

- Attached and nested part prefabs load before an edit replay of a variant install.

## 0.48 (November 7, 2026)

- Generated motherboard standoffs are bound across save and load.
- **Saves:** standoffs get stable binding keys.

## 0.47 (November 7, 2026)

- A piped cooler is removed as a whole when the editor selects its proxy.

## 0.46 (November 6, 2026)

- A matching startup and simulation failure is shared once per boot.

## 0.45 (November 6, 2026)

- Native CPU heat failures raised during boot are shared.

## 0.44 (November 6, 2026)

- The walking power shortcut is shared when aiming at the monitor.

## 0.43 (November 6, 2026)

- The guest's lighting effect clock starts after it enters the world.

## 0.42 (November 6, 2026)

- Saved LED settings are restored once a peripheral finishes loading.

## 0.41 (November 6, 2026)

- The Lighting HUD stays with the player who opens it.

## 0.40 (November 6, 2026)

- Workshop decorations refresh and the light switch keeps its state; desktop icon clicks replay while the other player is in work mode.

## 0.39 (November 6, 2026)

- A refused Decorator closes after its native window opens.

## 0.38 (November 6, 2026)

- Cupboard file imports stay local until the shared pickup is accepted.

## 0.37 (November 6, 2026)

- Remote carrier records match the stock case layout.

## 0.36 (November 6, 2026)

- The case prefab behind a catalog colour variant is resolved before reading default fans.

## 0.35 (November 5, 2026)

- Shared panel refits stay disconnected until a cable edit.

## 0.34 (November 5, 2026)

- The work-mode player pose is corrected. A connected panel must be disconnected before a shared removal.

## 0.33 (November 5, 2026)

- `/sync` recovers failed assembly rebinds. Avatars stay visible during native work modes.

## 0.32 (November 5, 2026)

- Recovery after an interrupted native write is reported.

## 0.31 (November 5, 2026)

- Native part orientation stays active while choosing.

## 0.30 (November 5, 2026)

- Desk USB cable ends resolve on their workstation; unaccepted pipe routes are discarded.

## 0.29 (November 5, 2026)

- Waits for local wiring replay before rebinding the assembly.

## 0.28 (November 5, 2026)

- The Windows wallpaper gallery preview is restored when its registry path is stale.

## 0.27 (November 5, 2026)

- Cold co-op PCs keep booting when the BIOS hint can't render.

## 0.26 (November 5, 2026)

- The walking bench power shortcut is shared.

## 0.25 (November 4, 2026)

- No duplicate admission snapshots before the guest has received one.

## 0.24 (November 2, 2026)

- Phase 12: workshop decorating, lights, seasonal decoration, wallpapers and PC import.
- **Saves:** workshop state added (lights, seasonal decoration, shared pictures).

## 0.23 (November 2, 2026)

- Phase 11: case modding, lighting, table switching and the Cable app.

## 0.22 (November 2, 2026)

- Phase 9: thermal paste, delid and water-cooling tables.

## 0.21 (November 2, 2026)

- Phase 8: durable saves, hidden backups, pause-menu Load/Reset and Rejoin.
- **Saves:** the world state is compressed on the wire and on disk; the catalog binding covers stock rows only.

## 0.20 (November 1, 2026)

- Phase 7: host-ordered failures, live GPU Tuner and shared fan curves.

## 0.19 (October 31, 2026)

- Phase 6: mirrored desktop, BIOS and boot-screen input. Edit replay finds a camera when the other player is at a monitor. A PC reloads instead of going out of sync when an edit can't be shown.
- **Saves:** optional software transfer state.

## 0.18 (October 30, 2026)

- Phase 6b: host-ordered BIOS apply and reset, projected to the game's PC record.

## 0.17 (October 30, 2026)

- Co-op autosave interval (the game's own autosaves are skipped in co-op) and simultaneous edit replay.

## 0.16 (October 29, 2026)

- Phase 10: shared custom water cooling by PC reload. Co-op main menu with named worlds and a side panel.
- **Saves:** the oldest layout later builds read, up to 0.103.

## 0.15 (October 29, 2026)

- Phase 5b–5c: shared cables, splitters and power.

## 0.14 (October 27, 2026)

- Phase 4e: shared component installs and removals with native replay.

## 0.13 (October 27, 2026)

- Phase 4d: shared latches and case panels; unshared edits are refused.

## 0.12 (October 27, 2026)

- Phase 4c: slot identity, mechanical state and edit claims.

## 0.11 (October 26, 2026)

- Phase 3h: acceptance, chat box and `/sync` repair. A change a game can't show puts it out of sync instead of only showing a notice.

## 0.10 (October 26, 2026)

- Phase 3g: shared workstation peripherals; worlds with packages or notes are refused.
- **Saves:** workstation state added.

## 0.9 (October 26, 2026)

- Optional Steamworks connections and invites.

## 0.8 (October 25, 2026)

- Phase 3a–3f complete: shared PCs, carrying, benches and storage. The creation template includes prefab default fans. Animated remote player with floor snap and carry anchor.

## 0.7 (October 25, 2026)

- PC transfers (command type 4).

## 0.6 (October 25, 2026)

- Phase 3e: host-ordered PC creation and removal.
- **Saves:** wire and save state changed.

## 0.5 (October 25, 2026)

- Phase 3d: actor activity and operation ownership.
- **Saves:** paired saves gain session activity.

## 0.4 (October 25, 2026)

- Phase 3c: object state and the paired save format (native save plus `.coop` sidecar). Native-only co-op saves are refused.

## 0.3 (October 25, 2026)

- Phase 2: shared Free Build world; a single mod version for joining.

## 0.2

- No notes recorded.

## 0.1 (October 25, 2026)

- LAN co-op proof of concept and phase 1 synchronization foundations (shown by BepInEx as 0.1.0).
