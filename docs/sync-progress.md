# PCBS2 Co-op synchronization progress

**December 7, 2026 — Steam removed, version 0.121.** Players join with an Epic invite code or by IP address. Older entries below still mention Steam as it was then.

**December 3, 2026 — shared screw handoff, version 0.120.** Letting go releases ownership of a screw and preserves its live pose. The owner confirmed the handoff in a two-player game with Auto-Screw off. All 1,055 automated checks passed, including handoff and conflicting inputs. [Gameplay checklist](needs_testing.md#workbench-building-a-pc-phase-4-4f)

**December 3, 2026 — shared Free Build tool options, version 0.119.** Either player can change pause-menu tool options through the host. The native inventory carries the settings into saves and joins. The owner confirmed the options work during play. Save, Continue and rejoin still need a live check. All 1,050 automated checks passed. [Gameplay checklist](needs_testing.md#everyday-basics-quick-regression-after-each-update)

**December 3, 2026 — shared PCIe lock screws, version 0.118.** The first shared removal assigns stable bindings to the lock's own screws, and native teardown handles generated bracket hardware. The owner confirmed removal in two local games. Format 2 still applies. All 1,046 automated checks passed. PCIe lock refit and cold recovery remain open. [Gameplay checklist](needs_testing.md#workbench-building-a-pc-phase-4-4f)

**December 3, 2026 — shorter cable waits, version 0.117.** An ordinary confirmed cable connection or disconnection uses a shorter idle wait. Cable replays on the same PC run in order. All 1,043 automated checks passed. [Two-player timing check](needs_testing.md#workbench-cables-and-power-phase-5-5d)

**December 3, 2026 — side-panel follow-up, version 0.117.** The owner confirmed refitting, screw outlines, and a partway loosened screw staying where they stopped. Both local logs show successful shared removal for two-screw and four-screw panels. [Gameplay check](needs_testing.md#workbench-building-a-pc-phase-4-4f)

**December 3, 2026 — shared panel screw removal, versions 0.115–0.116.** The owner confirmed shared side-panel screw motion, removal, and screw outlines in two local games. The tutorial PCI lock (`PCI_Plate`) used the existing removal path, which shows the result after the requester finishes. Same-screw contention and interrupted work still need live checks. Format 2 stores confirmed loose endpoints. [Four-player plan](four-player-plan.md) · [Gameplay check](needs_testing.md#workbench-building-a-pc-phase-4-4f)

**December 1, 2026 — end of the first virus job, version 0.114.** Collect shows on both games, the virus scanner runs at one speed on both, and the "collect your pay" step no longer fails in every frame. Not run in game.

**December 1, 2026 — co-op HUD, version 0.113.** The line at the top became a corner chip with error and out-of-sync icons, messages name who is busy with what, and F6/F8/F9 show details and sync. [Design](hud-redesign.md). Run on two local games: the chip, a clean start and a host sync. The line under the crosshair and the other messages are not seen in game yet. All 1,027 automated checks passed.

**November 30, 2026 — Career tutorial fixes, versions 0.105–0.112.** Checked in two local games: a world saved during the intro, the GPU step and its pointer, shared tutorial cards, leaving the workbench, the guest's e-mail lists, tutorial locks on the desktop, and picking up a PC with a USB device in it. The 0.105 USB port fix is not run in game. Details are in [CHANGELOG.md](../CHANGELOG.md).

**November 29, 2026 — one version and a save format, version 0.104 (not run in game).** The mod version is the only version for joining; per-feature version markers were removed. Co-op saves have their own save format (1). Co-op worlds from 0.103 and earlier are refused with a reason; start a new world. Version history is in [CHANGELOG.md](../CHANGELOG.md). All 977 automated checks passed.

**November 29, 2026 — performance and Epic join codes, version 0.103.** Power restoration skips repeated native bench and cable searches when a PC needs no work. A same-PC two-instance Free Build retest with name tags had a median of about 144 FPS on 0.101, up from 45–46 FPS on 0.100. Epic Device ID sign-in and lobby creation passed on the Epic install. A second-PC join, world snapshot load, and forced-relay run remain playtest targets. The optional Epic Friends overlay still needs in-game verification. All 964 automated checks passed.

**November 18, 2026 — guest loading screen fixed, versions 0.98–0.99.** Career menu returns clear the native tutorial scene-routing flag, matching normal Exit. The timeout regression passed; the guest clicked the visible Rejoin button and returned to the host workshop with cash105. The fix also covers the shared sync menu-return paths. Broader Career checks remain open. [Evidence](audit/phase-18.md#096099-guest-menu-return-and-visible-rejoin-18b)

**November 18, 2026 — first-job settlement and recovery, versions 0.92–0.95.** The actual first virus job Collect now gives one payment on both games and retires its PC. The checkpoint passed cold restore; a restarted guest rejoined the still-live host with matching native and canonical state. Guest bench movement and host Exit passed. The guest loading-screen/Rejoin UI issue, remaining showcase tutorials and day-zero End Day are open. All 963 automated checks pass. [Current evidence](audit/phase-18.md#092095-first-job-settlement-and-recovery-18b)

**November 17, 2026 — first virus job and transfer follow-up, versions 0.85–0.91 (in progress).** Host USB pickup/drop, exact reload, guided reusable-USB replay and the native virus scan passed on the two local games. Guest return exposed front-port USB removal too; its model correction passes automated tests and needs the guest runtime repeat. The live jobs mismatch was isolated to deserialized PC-status caches, and the office PC needs load-only power restoration through the later tutorial gate. Reward and End Day checks remain open. All 963 automated checks pass. [Current evidence](audit/phase-18.md#085091-usb-transfers-and-first-virus-job-18b)

**November 17, 2026 — opening tutorial complete; USB transfer failure found, version 0.84.** Both local games reached opening tutorial COMPLETE (27), accepted Paint It Red and selected the virus job; the completed pair cold-restored with the same campaign and owned items. Moving the virus PC exposed a native USB removal that left stale logical part facts. The next USB install raised out-of-sync, and `/sync` timed out while its required tutorial preview remained active. The correction and remaining day/rejoin cases are open. All 943 checks pass; both owned games are closed and all 41 existing save files are unchanged. [Run evidence](audit/phase-18.md#083084-opening-tutorial-and-usb-transfer-failure-18b)

**November 16, 2026 — autonomous Career sweep, versions 0.74–0.83 (paused at a saved checkpoint).** Two isolated local games passed fresh Career start/join, the guest reading Uncle Tim's note, collecting the GPU and moving its PC to the bench. Cold host Continue and guest admission retained the campaign, PC identities and all 360 items remaining after GPU installation. GPU installation, PCI-lock refit and all three GPU adapter cables now settle on both games without an out-of-sync fault; a guest waits even when hand fitting takes over four minutes. Side-panel refit and cold Continue/rejoin passed at step 17. Both peers now show solid avatar colours using the permanent 0.81 shader fix. The PC is saved powered under the office desk at step 18. The owner requested a stopping point; both test games are closed. Email/remaining tutorial, End Day and drop/rejoin remain open. All 943 checks passed. [Current evidence](audit/phase-18.md#080081-avatar-shader-and-cabling-18b)

**November 10, 2026 — fixes from the second in-game Career run, version 0.69 (not run in game).** In Career the other player now sees a part come off or go in only once it's done, screws included. The GPU install in the first Career job no longer puts the game that watched it out of sync, and a reloaded PC keeps its removed panels off. Tutorial outlines and Uncle Tim's note follow the other player. All 937 automated checks passed. [Phase 18b fixes](audit/phase-18.md#069-fixes-from-the-second-in-game-sweep-run-18b)

**November 10, 2026 — fixes from the first in-game Career run, version 0.68 (not run in game).** In Career a panel's screws are turned by hand; the other player now sees the panel come off or go on only once that's done. Tutorial outlines no longer stay on the other player's game. The GPU's power adapter in the first Career job no longer sends the Client's game into a reload loop. All 937 automated checks passed. [Phase 18b fixes](audit/phase-18.md#068-fixes-from-the-first-in-game-sweep-run-18b)

**November 10, 2026 — Career fault and save recovery sweep, version 0.67 (not run in game).** New model tests run every Career action through repeated, late, lost and interrupted requests on both games, and each has one result. A host save now waits for the client's job actions to finish on the host's game, and a shop renovation interrupted before its first save loads again. Every Career audit factor has a written outcome. All 930 automated checks passed. [Phase 18a](audit/phase-18.md#067-implementation-fault-and-save-recovery-sweep-18a)

**November 10, 2026 — inbox, tutorials and achievements, version 0.66 (not run in game).** Either player reads, flags, tags, deletes and restores e-mails and old jobs, and makes tags; the host's game repeats it. Both players go through the tutorials together: a step either one does counts for both. Achievements stay with the player who earned them, and business milestones count for both. All 907 automated checks passed. [Phase 17e implementation](audit/phase-17.md#066-implementation-inbox-tutorials-and-achievements-17e)

**November 10, 2026 — End Day, bills and the shop renovation, version 0.65 (not run in game).** The day ends only when both players are ready: the guest's End Day or Skip Work marks it ready until it starts something new, and the host's End Day waits with a notice. Either player can pay a bill or order the shop renovation; the host's game runs the e-mail's button once. At the day end the renovation runs on the host as a world change: both games load the renovated workshop. All 890 automated checks passed. [Phase 17d implementation](audit/phase-17.md#065-implementation-end-day-bills-and-the-renovation-17d)

**November 9, 2026 — job objectives and cleaning, version 0.64 (not run in game).** Cleaning is shared, in Free Build and Career: the PC is reserved while one player vacuums, and the other game sets each part's dust when they stop. Every other job objective already reads things both games share, so objectives agree once the PC does. Each game keeps checking objectives itself, and the host's result decides; the guest's Collect waits with a notice while the host's game doesn't show the job finished. All 860 automated checks passed. [Phase 17c implementation](audit/phase-17.md#064-implementation-objectives-and-cleaning-17c)

**November 9, 2026 — shared jobs and inbox, version 0.63 (not run in game).** Either player can accept, collect, quit or turn down a job; the host's game runs it and one result wins a race. The guest's inbox, job lists, reviews and calendar follow the host's during the day instead of waiting for the day-end reload. A job's PC leaves both games when the job is collected, quit or turned down. All 852 automated checks passed. [Phase 17b implementation](audit/phase-17.md#063-implementation-shared-jobs-and-the-inbox-17b)

**November 9, 2026 — PC Bay, shares, shop-front prices and game-made PCs, version 0.62 (not run in game).** Either player can buy from PC Bay and buy shares; the host's game buys. Shop-front sale prices are shared. PCs the host's game makes by itself are now shared on both games: PC Bay purchases, customers' job PCs arriving in the morning and onboarding PCs. Before this, such a PC stopped the host's saves and the guest's day-end reload. Phase 16 is coded. All 826 automated checks passed. [Phase 16d implementation](audit/phase-16.md#062-implementation-pc-bay-shares-shop-front-prices-and-game-made-pcs-16d)

**November 8, 2026 — deliveries, packages and job notes, version 0.61 (not run in game).** Both games share the delivery box, and either player can collect it. Packages and paper job notes are shared: packing, carrying, placing and opening packages, and moving notes. Career worlds with packages or notes are no longer refused; before this, the first accepted job blocked hosting. A guest's carried package goes to a free bench when the guest leaves. All 814 automated checks passed. [Phase 16c implementation](audit/phase-16.md#061-implementation-deliveries-packages-and-job-notes-16c)

**November 8, 2026 — shared shop carts, checkout and part sales, version 0.60 (not run in game).** Each shop has one cart both players edit. The host's game places every order: the guest's Buy goes to the host, which checks the cart, total and cash and then buys with the game's own steps. Either player can sell parts, and the Cable app works for both. Deliveries, PC Bay and shop sales follow in 0.61–0.62. This also fixes a 0.59 delay in the host's career updates. All 787 automated checks passed. [Phase 16b implementation](audit/phase-16.md#060-implementation-shared-carts-checkout-and-part-sales-16b)

**November 8, 2026 — shared Career numbers and owned items, version 0.59 (not run in game).** Both games share the host's cash, XP, rating, bills, unlocks, ledger and every owned part by ID. Installs and new PCs use the exact item. Until phases 16–17, only the host shops, takes jobs and ends the day. After a day ends the host saves and the guest reloads. All 769 automated checks passed. [Phase 15c implementation](audit/phase-15.md#059-implementation-shared-career-facts-and-owned-items-15c)

**November 8, 2026 — Career entry and saves, version 0.58 (not run in game).** The co-op list has Host Career and Host Free Build. Career saves live in `Saves\Coop\Career` with pairs that record the mode, run and scene, and the guest loads the host's mode. Native Career autosaves are skipped and the shop renovation is refused until phase 17. Career state (cash, day, inventory, jobs) isn't shared yet (15c). All 747 automated checks passed. [Phase 15 implementation](audit/phase-15.md#058-implementation-mode-aware-host-join-and-saves-15b-and-the-two-host-rows-15d)

**November 8, 2026 — Free Build gameplay acceptance complete, version 0.57.** All 90 applicable gameplay checks passed. The native automatic PSU splitter and all six GPU leads survived cold Continue and guest admission. The 21 owner save files remained byte-identical. Release built with zero warnings or errors and all 722 automated checks passed. Phase 13 presentation remains open. The owner skipped phase 14 release acceptance for now and moved on to the phase 15 Career audit. [Gameplay checklist](needs_testing.md) · [Run record](audit/acceptance-2026-11-04.md#automatic-psu-splitter-during-gpu-assembly) · [Roadmap](../plan.md)

**November 5, 2026 — overlapping cable edits, version 0.29.** `6f05b8c` waits for the local cable replay before checking the host's new assembly profile. The two-game repeat overlapped CPU 8-pin and SATA data unplug and reconnect with clean native checks and no repair. Front-panel and SATA power also matched. **719/719** automated checks passed. [Run record](audit/acceptance-2026-11-04.md#overlapping-cable-edits-on-separate-pcs-028--029)

**November 5, 2026 — wallpaper gallery, version 0.28.** A stale Windows wallpaper path hid the Windows picture tile despite a readable cached copy. `f69429f` restores the preview. Actual host and guest wallpaper selections matched on both games. The native browser refused a 9.45 MB picture and restored the previous one. **719/719** automated checks passed. [Run record](audit/acceptance-2026-11-04.md#real-wallpaper-picker-028)

**November 5, 2026 — powered Continue and late join, version 0.27.** A native BIOS prompt formatting error left a powered PC at Boot in cold co-op processes. The fix confines recovery to the prompt's atlas and text calls during a co-op boot step. Both games reached the desktop on the first boot in the repeat, with matching world hashes and the host's OCCT window. [Run record](audit/acceptance-2026-11-04.md#cold-continue-and-late-join-027)

**November 5, 2026 — acceptance follow-up, version 0.26.** Two guest presses reproduced a walking bench power shortcut that booted only the guest. `db13358` routes that shortcut through the shared Power edit. The guest's real bench shortcut, native case button and real work HUD button powered PC 213 on and off on both games. The guest's powered pickup turned it off on both. **719/719** automated checks passed. A fresh guest hit a native boot prompt exception while loading the powered PC. [Run record](audit/acceptance-2026-11-04.md#run-acceptance-c-walking-power-and-powered-pickup)

**November 4, 2026 — acceptance follow-up, version 0.25, ongoing.** [Run record](audit/acceptance-2026-11-04.md). The >35-PC case passed with 39 built PCs through save, late join, `/sync`, fresh-process Continue and another join, with matching native checks and object hashes. It exposed duplicate admission snapshots after the sender queue drained; `de2bee3` fixes that race and the received-generation acknowledgement. 0.25 reads 0.24 saves. **715/715** automated checks; Release 0/0. Steam is owner-confirmed complete; prior building and save/rejoin evidence is preserved. Run acceptance-a passed the guest's busy-table switch refusal. All 21 owner-save files stayed byte-identical. Other combined feature cases in [needs_testing.md](needs_testing.md) remain open. Probe ownership and resume-history defects were fixed separately.

**November 2, 2026 — phase 12 workshop, wallpapers and PC import, version 0.24 (checked in owned two-game runs).** [Phase 12 audit](audit/phase-12.md); the owner answered its eight questions the same day.
- Decorator app (tablet): one player at a time ("Someone is decorating the workshop.", "Decorating" under the name). Picks and the light colour reach the other game. The room shows new decorations after the next load, the same way on both games.
- The light switch (and the lights key) changes both rooms. Lights, the seasonal decoration and the host's season are kept with the world, so Continue and a joining guest get them.
- Custom and Windows wallpapers on a PC: the picture is sent to the other game and kept with the world (a guest that lacks it asks the host). Pictures over 8 MB are refused.
- Picking up a PC file in the cupboard imports it into your hands on both games, with its paint job.
- **706/706** checks; Release 0/0; deployed. 0.24 loads 0.23 co-op saves.

**November 2, 2026 — phase 11 PC customization and lighting, version 0.23 (code and model tests only, not run in game).** [Phase 11 audit](audit/phase-11.md); the owner answered its seven questions the same day.
- Case-modding table: one player at a time ("Someone is using the case modding table.", "Case modding" under the name). When the table closes, the other game shows the finished paint, stickers and theme. The host hands out each case's design number, so two cases never share a design.
- Switching a table between delidding, water cooling and case modding is shared, and refused while the other player uses that table.
- Lighting app: colours (wheel included), effects, presets and peripheral lights are shared after a short pause. The other game's lights change in place with no restart. Opening Lighting no longer takes over the other player's view. Animated effects follow the host's timing.
- Cable app: a bought custom cable set appears in both inventories and its cables work on both games.
- **677/677** checks; Release 0/0; deployed. 0.23 loads 0.22 co-op saves.

**November 2, 2026 — phase 9 paste and tool tables, version 0.22 (code and model tests only, not run in game).** [Phase 9 audit](audit/phase-9.md); the owner answered its eight questions the same day.
- Thermal paste: putting paste on or taking it off with the Q-tip on a shared PC asks the host first; the other player waits on that PC, sees "Applying thermal paste" under your name, and their game sets the paste the same way when you close the tool.
- Delidding and water-cooling tables: one player at a time ("Someone is using the delidding table."), with "Delidding" or "Water cooling" under the user's name. Only the result is shared: the delidded CPU or water-cooled part goes into both inventories, and installing it on either game installs that same kind of item.
- Refused in co-op with a notice: cleaning (until 0.64, which shares it) and case modding (until phase 11).
- **654/654** checks; Release 0/0; deployed. 0.22 loads 0.21 co-op saves.

**November 2, 2026 — phase 8 tested in two games (owned runs, owner away).** Every phase 8 path tried passed in two games on one PC: Rejoin after a dropped connection and the guest coming back where it stood, the host's pause-menu Load and Reset reloading both games, the guest's Save/Load/Reset refused, the hidden backup restoring a broken save, a game closed in the middle of a save, and a fresh-process Continue keeping power and GPU Tuner values. Eight bugs found on the way are fixed:

- A world could no longer be loaded (Continue, `/sync` or a guest join) after a side panel or a GPU came out, and a panel refit after another edit went out of sync. These came from phase 4 and are fixed in how PCs are recorded; older saves still load.
- Overwriting the world from the Save screen wrote a second file instead of the world's own.
- Two save-menu hooks landed on one native function (a crash risk); one hook now covers both buttons.
- A desktop replay error when the other player's pointer was over nothing.
- When the guest itself installed a part or removed a panel, its game could reload that PC ("PC reloaded to avoid a desync") and drop out of work mode. Fixed on the owner's go-ahead: blocker links on slots are no longer compared on the other game.
- Clearer messages: a restored save is announced in the world too, and a lost connection says so instead of "PeerNotFound".

**624/624** checks; Release 0/0; deployed. The >35-PC case subsequently passed in 0.25 (November 4, 2026); the remaining deferred cable, water-cooling and simulation checklists remain open. Steam rejoin was subsequently owner-confirmed complete (November 4, 2026).

**November 1, 2026 — phase 8 durable saves and rejoin, version 0.21 (code and model tests only, not run in game).** [Phase 8 audit](audit/phase-8.md) of saves, rejoin and resume across phases 2–7, done without starting the game; the owner answered its nine questions the same day.

- Co-op state is compressed in saves and when a guest joins: a world holds about 250 built PCs instead of 35.
- The host's last good save is kept as a hidden backup. A save cut off by a crash or a closed game is replaced by it, with a message on the main menu, and Continue picks the newest save that loads.
- The host's pause-menu Load Game and Free Build Reset now reload both games into the chosen save, like `/sync` (the world is saved first). The guest's Save, Load and Reset are refused with a notice.
- A guest that drops out gets a Rejoin button, and a rejoining guest comes back where it stood.
- Older co-op saves (0.15 and earlier) and saves from newer versions are refused with a clear message; 0.16–0.20 saves still load.
- The main menu says why the world wasn't saved when the host left.

**622/622** model/network checks; Release **0 warnings/errors**; not deployed or run in game yet. The owner's combined two-game session (8g) also covers the deferred tests 4f, 5d, 10b and 7e.

**November 1, 2026 — phase 7 simulation results, version 0.20 (implemented, not tested in game: code, model tests and short owned two-game runs; the owner's full test is deferred).** [Phase 7 audit](audit/phase-7.md). Both games already run the same apps from the same clicks (phase 6), so each simulates the same load; what could still split them is now shared once:

- A PC failure (blue screen) follows the host's game: the guest holds back its own and shows the host's, with the same reason (command 14).
- GPU Tuner Apply and Reset go through the host like BIOS Apply, but apply live without a restart.
- Fan Control curves are shared when Apply, a preset or Defaults is pressed (the curve dragging itself isn't mirrored); a guest who joins later gets them.
- A quick click pressed and released within one frame is now sent too (phase 6 fix).
- Owned runs sim-1 to sim-4: host and guest failures, a real overclock `GPU_HEAT` failure on both, GPU Tuner from either player, Fan Control by real clicks, late-join curves, radiator fans; identical temperatures under the same OCCT load. Owner saves unchanged every run.

The owner's answers to the seven phase 7 questions all match this build (host decides failures, curves shared on Apply, reading noise accepted, late join leaves a running test idle on the guest, curves unsaved like solo, GPU Tuner waits for the host, career tuning later). **595/595** model/network checks; Release **0 warnings/errors**; 0.20 deployed (reads 0.16–0.19 co-op saves).

**November 1, 2026 — phase 6 complete (owner's two-game test).** The owner tested 0.19 in two games and everything passed except one case: the host inserted a USB drive while the guest sat at a monitor, and the guest went out of sync. Fixed: the other game's replay of a part edit now finds a camera while that player is at a monitor. Owner decision: when a game can't show a change, it reloads that PC from the host's record and says "PC reloaded to avoid a desync. Please report if this keeps happening." instead of going out of sync (command 13). **583/583** checks; Release 0/0; deployed. Next: phase 7 (simulation, tests, tuning and app results).

**November 1, 2026 — phase 6 mirrored desktop input, version 0.19 (code, model tests and short owned two-game runs).** Owner decisions: both games run the same apps from the same clicks (mirror input); your own clicks act instantly; the BIOS mirrors live; the host's software record and results win; tablets stay personal.

- Clicks, drags, the scroll wheel and typing on a shared PC's desktop, BIOS and boot screens run on the other game too (command 11). Each player sees their own name at their pointer and "+ Host"/"+ Guest" where the other player's pointer is.
- Holding F2/Delete into BIOS opens it on both games; BIOS values change live on both; Apply and Factory Reset stay one host-ordered change.
- The monitor power key and Start menu Shut Down are shared power gestures.
- A guest who joins while a PC is running gets the host's open apps; a PC stuck on its boot screen after the guest's load is restarted once.
- The guest adopts the host's software record when they differ (an OS install and a first power-on create random files on each game).
- Owned runs mirror-1 to mirror-11 verified BIOS entry/navigation/apply, desktop clicks, window drag, typing, wallpaper, simultaneous clicks, late join and shared power-off; owner saves unchanged every time. Not mirrored: Fan Control curve points, Wormy keys, BIOS keyboard navigation.

**577/577** model/network checks; Release **0 warnings/errors**; 0.19 deployed. The owner's full two-game test is next ([checklist](audit/phase-6.md#owner-test-checklist-two-games)).

**October 31, 2026 — phase 6 paused at the owner's request; local baseline commit requested.** The [resumption handoff](audit/phase-6.md#resumption-handoff-october-31-2026) records the exact source, deployment and verification boundary. Current source targets 0.19 and adds an untested host software-record transfer; cursor transport, labeled overlays and the actor-specific press model remain groundwork. Remote mouse clicks, typing and shared live app/window state are still open. Deployment-disabled Release build: zero warnings/errors; network checks: **574/574**. The 0.19 source has not been deployed or run in game. No game process was running at the stop; no push.

**October 30, 2026 — phase 6 app-window input probe.** In one isolated host run the owner opened and closed Add Programs and OCCT. The OS window list tracked both launches/closes, and the probe identified the app icon and close-button UI paths. OCCT uses a separate app hierarchy; the first raycaster appeared before the desktop canvas, so probe readiness now waits for the actual desktop. This is input and window evidence only; guest clicks, shared app contents and software result projection are still open. The owned game process is closed and all 21 normal solo saves are unchanged. See [phase 6 evidence](audit/phase-6.md#gpu-watchdog-incidents-during-phase-6-probes).

**October 30, 2026 — flat desktop input path observed.** In an owner-operated isolated host run, PC 213's desktop reported the game's `InputModule`, a live OS raycaster and canvas, and a 1280×720 display rect; the cursor normalized correctly near the screen center. This supports the flat-monitor cursor mapping only. Native clicks, text, shared windows and software state still need implementation and two-instance testing. The owned process was stopped, all 21 solo saves are unchanged, and 0.18 remains deployed at the owner's request. See [phase 6 evidence](audit/phase-6.md#gpu-watchdog-incidents-during-phase-6-probes).

**October 30, 2026 — phase 6 host-only monitor probe and offline input work.** With owner approval, one short visible isolated host run used the screenshot-free build. The owner entered a PC monitor: the probe bound the monitor to PC 26, but the OS raycaster was still null on entry and the OS appeared about six seconds later. The probe now waits to record the desktop raycaster; that follow-up has not run. No screenshot fault or reported GPU reset occurred in this run, which does not identify the cause of the prior two watchdogs. Transient cursor transport, labeled overlays and a model-only actor-specific press lifecycle compile; **568/568** network checks pass. Native remote clicks, typing and shared software/window state are not yet implemented. The owned process is closed, all 21 normal solo save files are unchanged, and the deployed DLLs are restored to the pre-probe 0.17 backup. See [phase 6 evidence](audit/phase-6.md#gpu-watchdog-incidents-during-phase-6-probes). No commit or push.

**October 30, 2026 — phase 6b BIOS apply/reset implemented in 0.18; two-instance validation pending.** An isolated owner-operated run changed CPU multiplier 40 → 41 on PC 213, reached the desktop after Apply and Restart, saved through the game's Save screen, loaded that exact named co-op world, and saw 41 in BIOS and the native record. Factory Reset returned the same PC to 40. The stop script confirmed all 21 owner solo save files unchanged. Version 0.18 adds a host-ordered BIOS command keyed by actor epoch, PC identity and prior-config digest; it projects the accepted config to the game's PC record and restarts the local PC. **558/558** model/network checks pass; Release build has zero warnings/errors. A two-instance game check is in progress. Boot lifecycle, software and shared desktop/mouse behavior remain open; no commit or push.

**October 30, 2026 — phase 6b evidence probe started.** The focused [phase 6 audit](audit/phase-6.md) now has a native boot/BIOS trace and an opt-in, isolated [runtime probe](audit/phase-6.md#6b-probe-start-and-verified-boundaries-october-30-2026). Owned host runs confirmed the installed game build, a ready co-op generation with two bound PCs, and the bench-to-virtual-computer mapping. An off PC's virtual computer has no `ComputerSave` yet, and unrelated active virtual computers appear during load. BIOS commit/reset, software changes and two-instance screen/input behavior still need ordinary gameplay checks. The owner chose two labeled pointers with both players able to click, and normal game boot behavior after Save/Continue. No phase 6 synchronization or version change yet; Release build succeeds with zero warnings/errors. All probe instances were closed; no commit or push.

**October 30, 2026 — version 0.17 committed (`a471f96`); owner built a PC from start to finish in game.**

- Saves: the game's own autosaves (after every edit, drop, decoration switch and load) are off in co-op. The host saves on an interval set in Co-op Options (Off / 2 / 5 / 10 minutes, default 5), when it exits, and from the Save screen. 0.17 still loads 0.16 co-op saves.
- Edits: the other game starts the same install or removal animation as soon as the editor's game starts it. It used to wait for the editor to finish, about 10 s for a motherboard. Fans and coolers wait for the editor's chosen direction, then snap to it.
- Fixes from the owner's run: a guest's cooler or motherboard was refused while the host's game was paused; every removal reloaded the PC as if it were water cooling; the CPU shield didn't move on a paused game; the host's own part preview blocked its next edits ("still finishing").
- The owner marked cables, power and water cooling as synced; their full test of those and the phase 4/5 acceptance passes (4f, 5d) are still to come. The [phase 6 focused audit](audit/phase-6.md) is complete; boot, BIOS, OS, screen and two-pointer synchronization have not been implemented or game-verified.

**553/553** model/network checks; Release **0 warnings/errors**.

**October 29, 2026 — phase 10 water cooling implemented, version 0.16 (code and model tests; not yet tested in game).** [Custom water cooling](audit/phase-10.md):

- Laying or removing a pipe, filling or draining coolant, and installing or removing water blocks, pumps and reservoirs (with VRM, heat-sink and GPU-cooler slots) ask the host first.
- When the change is finished, the other game reloads that PC with the result (owner decision: show the result, not the animation).
- While someone builds water cooling, the other player is told so and waits on that PC.
- The water-cooling workbench is not shared.
- LED strips: the strip tool can't be opened in this build, so there is nothing to share. Existing strips stay with their PC.

**513/513** model/network checks; Release **0 warnings/errors**. Phase 5 was committed as `e40ab30`. No commit of phase 10 yet.

**October 27, 2026 — phase 5 tasks 5b–5c implemented, version 0.15 (code and model tests; not yet tested in game).** [Cables and power](audit/phase-5.md):

- Plugging a cable in, unplugging one and pressing a PC's power button (on the case or in the work HUD) now ask the host first.
- The other game shows the same change with the game's own calls: the button press, the unplug animation, the automatic splitter, the plug-in animation with the same wire colours, and the inventory change.
- The host then publishes the PC, including whether it is on.
- Power survives a late join and a host Continue: each game turns those PCs on again after loading. A PC moved off its bench is off.
- Each game runs its own boot screen until phase 6 (owner decision). Splitter/adapter slots now count as shared 4e parts.

**504/504** model/network checks; Release **0 warnings/errors**. Version 0.15 changes the PC fact format (power) and command 9. No commit or push.

**October 27, 2026 — task 4e complete, version 0.14 (code, model tests and the owner's game test).** [Shared component installs and removals](audit/phase-4.md#task-4e-shared-component-installs-and-removals): installing or removing a motherboard, CPU, CPU cooler, RAM, card, PCI cover, drive, M.2, PSU, case fan, radiator/AIO or USB part now asks the host first. The editor's game runs the edit as in single player. The other game then plays the same edit with the game's own animations, screws, orientation, cables and inventory change. The host then publishes the PC as its game shows it. While an edit runs, the other player waits on that PC. Esc during a removal's cable step is shared as the editor's game ends it (part in, cables off). Water-cooling parts, LED strips, power splitters/adapters and VRM/heat-sink slots stay refused. **493/493** model/network checks; Release **0 warnings/errors**. Version 0.14 adds command type 9. The owner ran the two-instance checklist and reported it passed.

**October 27, 2026 — task 4d implemented, version 0.13 (owner-checked).** [Host-ordered latches and case panels](audit/phase-4.md#task-4d-host-ordered-latches): opening or closing a RAM clip, CPU lever, LGA shield, M.2 cover, PCI cover lock, heatsink pin or hinged door now asks the host, and both games show the latch's animation once. Removing and refitting case panels (side, front, top, filters) is shared the same way, with the panel's own screws and latches kept while it is off. Every other install or removal is refused in co-op with a notice until 4e. Runs C4d01–C4d08 checked late join, toggles both ways, stale/race/blocked refusals, panel remove/refit, the refusals, save settle and `/sync`; they found and fixed a requester rebind race, a renamed refitted panel and a 4c manifest bug (live blocker caches). A toggle where the other player's edit holds that part, a latch blocked on the host's game, or two clicks on one latch at once are refused with a notice. Screw-held covers are refused until probed. Owner decision: clips over installed sticks follow the game, so they close on both games before every host save and snapshot and when their PC leaves the bench; a clip on an empty slot stays open. **466/466** model/network checks; Release **0 warnings/errors**. Feature checkmarks stay unchanged. Component install/remove stays 4e. Older co-op pairs are refused until phase 8 migration. No commit or push.

**October 27, 2026 — task 4c complete, version 0.12.** [Native evidence](audit/phase-4.md#task-4c-native-bindings-and-capture-guard) covers the default PCs' 330 resources, a new catalog case's host-published 60-resource manifest, late join, exact reload and the accepted host-store/guest-retrieve/drop cycle. Both peers agreed on object state before and after `/sync`; unconfirmed latch, identical-SKU replacement and internal-cable changes refused normal saves without overwriting the native file or sidecar. Runtime component instances prevent the old same-SKU/path identity adoption. Shared blocker reads coexist; coupled clips/screws and parent subtrees remain exclusive. A separate persisted native build profile checks orientation, integral membership and internal connections. A directly created native preview blocked capture; cleanup restored saving without divergence. Fresh-process Continue preserved the exact model hash, world ID and allocator with native bindings valid.

**418/418** model/network checks; Release **0 warnings/errors** against real interop. Mechanical and component intents/projection remain 4d/4e; P4-01–08 and feature checkmarks stay unchanged. All owned runs are closed and preserved the owner's 12 save files. Older co-op pairs are explicitly refused until phase 8 migration. Next: 4d. No commit or push.

**October 27, 2026 — task 4c begun (model foundation), version 0.12.** [Assembly resources and claims](audit/phase-4.md#task-4c-model-foundation) now represent empty/occupied slots and settled mechanical state beneath physical parent part IDs. Host-ordered reservations include occupancy aliases, dependency guards and parent subtrees while allowing disjoint slots on one PC. Host-canonical binding stamps plus resource versions invalidate stale callbacks, including same-SKU parent replacement and a destination changed back to its original state. Snapshot/paired-save tests preserve the new facts and exact claims; malformed candidates do not partially publish object/activity state. **401/401** model/network checks; Release build **0 warnings/errors** against real interop, with deployment disabled.

**4c remains In progress:** native slot/mechanic manifest population, native binding validation, and the guard against save capture adopting unconfirmed component changes are next. Full native part data still travels in the existing native save/carrier payloads; this model does not yet validate cable connections, orientation or other native payload changes. No component synchronization or P4-01–08 game acceptance is claimed, and feature checkmarks stay unchanged. Version **0.12** changes object/activity serialization and explicitly refuses older co-op pairs until migration is implemented in phase 8. No game launch, deployment, save write, commit or push.

**October 27, 2026 — task 4b complete (native component research).** [Gap checks G1–G6](audit/phase-4.md#gap-checks-with-normal-controls-c4b03) ran with the owner in run C4b03, on an empty Kolink case added to bench 1. Findings:
- **AM4 socket:** the lever is a click toggle. Refused CPU presses make no native call, and a lever saved open reloads open.
- **Air coolers:** two orientations (0°/180°), set by click-drag. Esc and right-click can't cancel, and the chosen direction persists.
- **Standoffs:** fully automatic inside the motherboard edit, so no partial state.
- **PCI covers:** fitted covers block a GPU until they're removed under the case's cover lock. They go to the inventory and never return by themselves.
- **HDD:** the bay needs the side panel off first.
- **Forced obsolete-callback negative:** a cold GPU loads in about 3 frames (cold RAM loads in the same frame). A same-frame edit or bench switch made the probe discard the late asset with nothing placed.

The owner deferred custom-loop edits and cable-management accessories as a dependency gap to revisit later. Owner saves unchanged at stop. Probe/scripts stay opt-in. No component sync, wire/save change or version bump (still **0.11**), and no feature checkmark change; P4-01–08 are not claimed. Next: task 4c.

**October 26, 2026 — task 4b normal-control checks recorded.** [Desktop checks N1–N8](audit/phase-4.md#desktop-checks-with-normal-controls-c4b01c4b02) ran with ordinary input, mostly performed by the owner while the probe recorded. Findings that shape 4c–4d:
- Selecting a part places previews in every compatible empty slot, and those previews read as occupied.
- An edit commits after a hold of about 0.3 s and always finishes once started. Screws are automatic, so no partial screw state is reachable.
- Esc during a GPU removal leaves the card installed with its cables disconnected, and that state saves. Cable state is absent from the current PC fingerprint.
- Blockers are evaluated live.
- Saved-open RAM latches reopen on load, then close wherever a stick is installed. This happened both in-process and after a fresh-process Continue.
- The stock AIO is one record across four slots, and the aim picks its radiator mount.
- Fan intake/exhaust is a saved 0°/180° rotation chosen at the end of an orientation step.

Gaps remain: AM3/AM4 socket, air cooler orientation and standoffs by hand, cover rules with covers present, custom-loop/accessory edits and a forced obsolete-callback negative. Probe additions (opt-in): fresh-process `-Resume` launch, fan rotation report and orientation hooks. **353/353** checks; Release 0/0; owner saves unchanged in every C4b02 stop. Task 4b remains **Validating** until the owner-requested [gap checks G1–G6](audit/phase-4.md#before-4b-completes) are done. No component sync, wire/save change, version bump, commit or feature checkmark change.

**October 26, 2026 — task 4b native probe evidence recorded; desktop checks handed off.** The [phase 4 results](audit/phase-4.md#subsequent-native-evidence) cover loaded slot/alias graphs, native commits for motherboard/CPU/RAM/PSU/air cooler/fan/SSD/HDD/M.2/physical USB, both cancellation branches and exact paired reload. An input-blocked repeat retained USB but reset the partial screw angle and closed a saved-open RAM latch after `PopOpen` → `TogglePin`; normal-control confirmation and cause analysis remain. All owned B1–B12 games are closed; the owner's 11 save files are hash-identical. **353/353** regression checks, clean Release build, final B12 deployment hashes matched. Task 4b remains **Validating**: the owner requested Claude Opus 5.5 continue desktop-control tests because Codex's native pipe is unavailable. The local `HANDOFF.md` gives the remaining checks. No component sync, wire/save change, version bump, commit or feature checkmark change; 4c onward has not started.

**October 26, 2026 — phase 4 started: focused audit and subplan.** The [phase 4 audit](audit/phase-4.md) and [tasks 4a–4f](../plan.md#4-standard-component-installation-and-removal) cover standard component installation/removal, empty-slot and mechanical identity, resource conflicts, native callbacks and persistence. The next task is an owned native/asset probe before selecting gameplay hooks. Current part claims cannot reserve empty slots, and host save capture can adopt local component changes outside the confirmed change stream; both are explicit implementation prerequisites. Baseline network/model suite: **353/353**. No component synchronization has been implemented, no feature checkmarks change, and no game launch or deployment was performed during this audit. Mod version remains **0.11**.

**October 26, 2026 — phase 3 complete (task 3h), version 0.11.** [Phase 3 acceptance](audit/phase-3.md#task-3h-phase-3-acceptance): a game that can't show a change the host accepted now shows a small "out of sync" marker. A chat box (press Enter) lets players talk, and `/sync` saves and reloads both games to repair it; a Client's request needs the host's `/yes`. A PC load that never finishes now counts as out of sync on both games. New model tests cover disconnects before and after the host answers, and repair after an injected failure. **353/353** model/network checks; Release build clean. Owned game checks H1–H6 passed: duplicate PCs and simultaneous moves by both players, a contested PC and bench, join while the host carries with a move held during the load, disconnects at each point, a fresh-process restart with a carried PC, and `/sync` repairing real and injected faults on either game. They found and fixed four problems (a held drop left unbound on the guest, failures that only showed a notice, a host `/sync` that dropped a PC its game wasn't showing, and different plug states after a move). Moving a running PC with a USB drive now keeps parts, location, power and plug state in step on both games.

**October 26, 2026 — task 3g complete, version 0.10.** [Workstation peripherals](audit/phase-3.md#task-3g-workstation-peripherals-packages-and-physical-notes): replacing a workbench's monitor, keyboard, mouse, mouse pad or headset now asks the host, which applies it once on both games. Two swaps of one slot can't both land, and a swap where the other player is working is refused with a notice. A world that contains a package or a physical note is refused instead of being half shared (Free Build can't create either). 0.8/0.9 co-op saves still load. **309/309** model/network checks; Release build clean. Owned game checks G1–G7 passed: ordinary-input monitor, keyboard, mouse and mouse pad swaps from both players show on both games (G2), the busy refusal shows its notice while a swap at another workstation lands (G3), plus races, a swap during a guest's load, save/Continue/rejoin, a genuine 0.9 save and package refusal. G2 first exposed a host crash when it showed a guest's keyboard swap and a too-large mouse pad being accepted; both are fixed. See the audit for evidence and limits.

**October 26, 2026 — experimental Steam connection, version 0.9.** Steam/LAN selection, private Steam lobby invites, P2P/relay transport and an in-game friends picker are implemented. Single-PC Steam initialization, hosting and UI have running-game evidence; two-PC invitation acceptance and actual relayed gameplay remain pending. Gameplay synchronization scope is unchanged. The two-PC checks are in [needs testing](needs_testing.md#steam-connection-version-09-onward).

**October 25, 2026 — task 3f complete, version 0.8.** [Atomic carry, bench and storage transfers](audit/phase-3.md#task-3f-atomic-carry-bench-and-storage-transfers) now persist correctly after rapid transfers. F11–F16 found the last two causes of failed saves:
- a load whose parts were all cached left its record in the game's load queue, which blocked the next save and resume;
- the game hides a workbench slot on pickup and shows it again only in its own drop handler. A PC the mod placed there, including the other player's drop, was invisible and saved its water pipes without their parts. The game then refused to load that save.

Completed load records are now cleared, and every mod placement shows the slot the way the game's drop handler does. F17 passed over the real network with both native checks passing:
- the F9 failure sequence and exact save/resume;
- drops onto a slot hidden on the other game, in both directions;
- a save while the guest carries, then rejoin;
- departure recovery, and retrieval of the recovered PC after rejoining;
- a final resume and rejoin.

Next: 3g.

**October 25, 2026 — task 3f, earlier runs (F1–F10).** Owned two-instance checks: ordinary pickup/drop/swap/store/retrieve, busy-PC refusal, package carry view, departure recovery, save/resume and rejoin. Pinned real-network competing pickups, drops and retrievals each produced one winner and one refusal. Runtime failures exposed and fixed stale cupboard callbacks, guest-created default fans missing from the host's stored graph, and an obsolete async load placing a PC after a newer transfer. F7 repeated the rapid-transfer failure successfully and verified replacement loads. **260/260** model/network checks pass; Release build is clean. Specialist hooks, forced projection failure/repair and disconnect before confirmation remain explicit 3h cases. F9 passed two save/resume checks, then a rapid replacement sequence left a native load pending and blocked persistence (resolved above).
**October 25, 2026 — task 3e complete, version 0.6.** [Shared Free Build inventory and PC creation/removal](audit/phase-3.md#task-3e-shared-free-build-inventory-and-pc-creationremoval): choosing a case in the inventory, switching an empty carried case, deleting an empty carried case at the in-world inventory and confirming a storage delete now ask the host, which assigns IDs and applies the change once on both peers. The Free Build catalog stays reusable (2,227 entries throughout). Refusals show on the requester's status line and leave the game UI as it was. Runs E3–E5/E7 verified host and guest creation of the same catalog case, switching, both deletion paths, admission while the host carries a new PC, guest rejoin with its case in hand, and save → Host Continue with exact identities; E1/E2/E3 failures and their fixes are recorded. **231/231** checks; clean build; deployed hashes match; original save hashes unchanged and all owned games closed. Until 3f, a guest that places or stores its spawned case natively can't spawn another (the host still records it as carried), and the other player doesn't see moved PCs. Next: 3f, atomic carry, bench and storage transfers.

**October 25, 2026 — task 3d complete, version 0.5.** [Per-player activity and resource ownership](audit/phase-3.md#task-3d-per-player-activity-and-resource-ownership) now synchronize work targets and pending claims with actor epochs, cancellation and host-ordered departure cleanup. Both players can work on one PC; distinct part claims coexist and overlapping claims are refused. D1–D3 verified independent/shared work, corrected active-PC pickup denial, cancellation/overlay behavior, rejoin and same/fresh-process save cleanup. **206/206** checks; clean build; final deployed hashes match; original save hashes unchanged and all owned games closed. Native PC operations still need accepted commands in 3e/3f; actual component commits remain phase 4. Version 0.5 saves require matching current-version sidecars; migration is phase 8. Next: 3e, shared Free Build inventory and PC creation/removal.

**October 25, 2026 — task 3c complete, version 0.4.** [Identity and paired persistence](audit/phase-3.md#task-3c-authoritative-identity-and-paired-persistence) now bind baseline PCs/parts/locations, preserve native aliases, persist allocator/tombstones and both carrier graphs, and restore absent carriers to shared storage. Host-canonical payload support is ready for gameplay commands. Network/model **181/181**; controlled native reload, ordinary storage/retrieval, fresh-process two-carrier recovery, guest admission while carrying and matching paired joined copies passed (C1–C7). Original save hashes unchanged; owned instances closed. Co-op saves require their matching `.coop` sidecar; pre-0.4 native-only co-op saves fail explicitly. Live PC actions remain unsynchronized. Next: 3d, per-player activity/conflicts.

**October 25, 2026 — task 3b complete.** [Controlled runtime evidence](audit/phase-3.md#task-3b-runtime-evidence) covers PC spawn/switch, populated transfers, storage/retrieval, deletion/cancel and monitor replacement. Fixed host/guest save selection after edited-world testing exposed that `ContinueFreeBuild` ignores the requested filename. Edited reload passed three times; guest bench/stored SKU topology matched. Build clean; network **141/141**; original save hashes unchanged and owned games closed. Package/note creation was not exposed by the audited default controls; alternate/imported states remain explicitly gated in 3g. No live PC synchronization or feature checkmark changes. Next: 3c, authoritative identity and persistence.

**October 25, 2026 — phase 3 started; task 3a complete.** The [phase 3 audit](audit/phase-3.md) traces PC/inventory/carry/bench identity and native transfer/save paths; [tasks 3a–3h](../plan.md#3-pcs-inventory-carrying-and-benches) put runtime hook evidence, authoritative identity/persistence and per-player ownership before gameplay transfers. Owner decision: an absent player's carried PC moves into shared cupboard storage, including save recovery. No phase 3 synchronization is implemented and no feature checkmarks change. Baseline network suite: **141/141** after the versioning change; no new game run or deployment during this audit.

**October 25, 2026 — phase 2 complete.** One shared Free Build world: the host loads a co-op world (New world / Continue) from `Saves\Coop`; a guest can drop in at any time and loads a snapshot of the host's current world, with changes made during its load held and applied once; host saves are copied to the guest; host or guest leaving is handled; nobody's pause stops the session. Evidence: [phase 2 audit](audit/phase-2.md#runtime-evidence) (network suite 142/142; two-instance runs S1–S3). The world is shared at join time only: live edits to parts, PCs and benches are not synchronized yet (phase 3 onward).

**October 25, 2026 — phase 1 complete.** Foundations only: join handshake with game/content identity, host-ordered world change pipeline with generations/revisions/duplicate and divergence handling, identity primitives, diagnostics and a save-isolated self test. Evidence: [phase 1 audit](audit/phase-1.md#runtime-evidence) (network suite 90/90; local two-instance runs R1 and R2). No game world state (parts, PCs, saves) is shared yet. The audit-pass notes below are kept as written.

**October 25, 2026 — audit only.** The broad static sync audit is documented under [docs/audit](audit/README.md). Three Luna subagents covered hardware/building, screens/software/simulation, and career/economy/persistence. The tables use Postal-style checkmarks. The implementation order and phase workflow are in [plan.md](../plan.md). No gameplay or networking implementation changed.

(Audit-pass text, before phases 1–2.) The mod remains the two-player LAN proof of concept: Host/Join from the main menu, separate Free Build worlds, and a remote capsule driven by position/yaw. **Parts, PCs, saves, inventory, software, economy and animations are not synchronized.** The checkmarks describe the implementation found in source; no fresh running-game acceptance was performed in this audit. Historical capsule/session evidence is described in the audit.

## Audit progress markers

- [x] Locate the game, preserved inputs, decompile/ISIL/indexes and Postal tracker reference.
- [x] Inspect the current mod/session protocol and remote-view implementation.
- [x] Audit player/workshop/animation/audio: **PW-001–075**.
- [x] Audit hardware/building with Luna: **HW-001–078**.
- [x] Audit screens/software/simulation with Luna: **SW-001–053**.
- [x] Audit career/economy/persistence with Luna: **CP-001–070**.
- [x] Audit session/identity/consistency: **SS-001–042**.
- [x] Reconcile overlap, evidence levels and cross-domain transactions.
- [x] Inventory all **1,598** main-game structural C# files and **32,482** field declaration lines, including nested/generated fields; distinguish automatic inventory from source-reviewed findings.
- [x] Compare installed binary/metadata hashes with the decompile: both match.
- [x] Validate documentation targets, source line bounds, factor IDs and inventory coverage.
- [ ] Finish individual manual/native review of source-index entries marked automatic-only and unresolved native branches.
- [ ] Inspect extracted scenes/prefabs/Animator clips/events/material/screen/audio assets: directory not found.
- [ ] Execute the [running-game backlog](audit/open-questions-and-runtime-checks.md#live-verification-backlog).
- [x] Record the owner's accepted scope decisions in [plan.md](../plan.md#owner-decisions); Free Build is first, career later.

There are **318 audit entries across five registers**, including related/overlapping entries and existing transport features. This is not a count of approved sync features or a multiplayer completion percentage. The broad static audit pass is complete; exhaustive source-path, asset and runtime verification remain open.

## Reading the status tables

Each feature has exactly one checkmark in **Not synced**, **Partially synced** or **Synced**, matching the Postal tracker style.

- **Synced:** the behavior described in the row is implemented and coordinated between peers. This does not claim fresh two-PC acceptance or coverage beyond that row.
- **Partially synced:** a stated subset is implemented; the comment identifies the remaining gap.
- **Not synced:** no implementation coordinates the listed behavior. Scope decisions that remain open are called out in comments; they are not counted as completed work.

Owner-approved personal preferences appear in the **Intentionally local** table. A completed audit or written plan does not change a feature's sync checkmark. Update a checkmark only with implementation evidence and record the relevant test evidence or remaining verification gap.

Since phase 1 the protocol (versioned only by the mod version, now 0.3) has `PlayerState(X, Y, Z, Yaw, InWorkshop)` on a sequenced stream plus `Welcome`, `WorldReset`, `Command`, `Mutation` and `CommandResult` on one reliable ordered stream; see [Protocol.cs](../src/PCBS2Coop.Network/Protocol.cs). The only world command is a diagnostic marker. The tables summarize detailed registers; follow report links for source evidence, small constituent factors, risks and acceptance cases.

## Session and world lifetime

Detailed evidence: [SS-001–042](audit/session-and-consistency.md).

| Feature | Not synced | Partially synced | Synced | Comments |
| --- | :---: | :---: | :---: | --- |
| Direct IPv4 host/join, custom port, one host/one client | | | ✅ | LiteNetLib session; no lobby/friend carrier. |
| Join handshake: mod version/game build/DLC/part catalog identity | | | ✅ | Phase 1b. Different mod version or game build refused with reason (the mod version is the only version); DLC/catalog differences join with a status-line warning. Game run R1 + loopback. |
| Connection failure/full/timeout/refusal messages | | | ✅ | Refusal reasons reach the guest's dialog (loopback-tested). |
| Install player ID | | | ✅ | Phase 1b/1d. Persistent per install (BepInEx config); labels stay Host/Client by owner decision. Not yet used for rejoin. |
| Main-menu Host/Join | | | ✅ | Phase 2: Host dialog has New world / Continue (one co-op world, confirm before replacing); Join connects and loads the host's world. Runs S1–S3. |
| Timeout/disconnect cleanup | | ✅ | | Capsule removal, pending-request abandonment and guest return to menu. Phase 3d adds host-ordered actor work/claim release and fresh rejoin epochs (D2). Phase 3f verifies committed carried-PC recovery to shared storage (F2); specialist tool cleanup follows its phase. |
| Reconnect / rejoin | | | ✅ | Phase 2: a rejoining guest loads a fresh snapshot of the host's current world (loopback + run S3 round 2). Fresh-process resume of live state: phase 8. |
| Common mode/save/workshop, travel/restart/day/load coordination | | ✅ | | Phase 2: Free Build in `Stage_02_Workshop`; host's world starts a generation once its load has settled (readiness barrier); guest enters only after its own load settles. Other workshops/career travel and day changes: phases 12, 15–17. |
| Snapshots, late join, deltas, revisions and resync | | ✅ | | Phase 2: drop-in join from a chunked, hashed snapshot (game save + mod state) with changes during the load held and applied once (S3: held 1). Game-state deltas after the snapshot arrive with each object family (phase 3+); in-world resync after divergence not yet. |
| Stable PC/part/slot/connector/job/order/operation IDs | | ✅ | | Phase 3c binds PC/part identities and workshop locations, persisting allocator/tombstones and native aliases. Phase 3d binds session activity and acquisition tokens to actor epochs. Connector/job/order identities remain later work. |
| Conflict resolution, reliable mutations, exactly-once outcomes | | ✅ | | Host-ordered reliable changes and duplicate/out-of-order/stale handling. Phase 3d adds shared work, exclusive part claims and movement exclusion of an active PC (206 checks; D1–D3). Phase 3e: PC creation/removal is validated and canonicalized by the host with refusals shown to the requester (231 checks; E3–E5). Phase 3f verifies atomic transfers and pinned competing requests over the real network (F5); later families retain their own validation. |
| Shared pause/time/simulation authority and host departure | | ✅ | | Phase 2: no shared pause (owner decision); the game keeps running in the background and sync continues during either player's pause (S3). Host departure returns the guest to the menu with the reason. Shared simulation time: phase 7. |
| Co-op save ownership/isolation and fresh-process recovery | | | ✅ | Named host saves, isolated guest copies, backups, Load/Reset, interrupted-write recovery, the 39-PC case, and a fresh build through cold Continue and rejoin passed. |
| World diagnostics, divergence detection, large payload delivery | | ✅ | | Phase 1c/1f: change-hash divergence, counters, world summary, census dumps. Phase 2: chunked snapshot transfer up to 64 MiB (2.2 MB saves in practice). Images: phase 12. Phase 3h (0.11, H1–H6): out-of-sync marker for divergence, unshown changes and unfinished PC loads on both games; chat box and the players' `/sync` save-and-reload repair. 0.103: the census, self test and probes moved to the optional `PCBS2Coop.Diagnostics.dll`, with an F1 panel and a diagnostics zip whose text files mask IPs and IDs (checked in game on the main menu; workshop not checked yet). |

## Player, workshop, animation and sound

Detailed evidence: [PW-001–075](audit/player-workshop-and-presentation.md).

| Feature | Not synced | Partially synced | Synced | Comments |
| --- | :---: | :---: | :---: | --- |
| Player position and horizontal facing | | | ✅ | Interpolated remote movement, with an animated character and a capsule fallback. |
| Workshop presence/remote visibility | | ✅ | | Flag/freshness gate; no scene identity/readiness or explicit exit snapshot. |
| Character and Host/Client label | | | ✅ | Mannequiny has a player tint, name and activity label. Players pass through each other. The owner confirmed the model in co-op. |
| Look pitch, gait, remote activity/tool/target/pose | | ✅ | | The owner confirmed locomotion, relaxed idle hands, the carry grip and the workbench, specialist table and desktop poses. Exact look pitch and tool gesture timing remain outside this avatar pass. |
| PC/package/post-it pickup/carry/drop/store/spawn/despawn | | ✅ | | Phase 3e: catalog case spawn/switch, in-world carried-case delete and confirmed storage delete are host-approved changes applied once on both peers (E3–E5). Phase 3f adds host-approved pickup/drop/swap/store/retrieve, matching peer placement, a remote package box, races, departure recovery and stale-load suppression (F2/F5/F7, 0.8); packages and physical notes are refused (3g, 0.10): a world containing one can't be hosted. |
| Bench/tool/workstation assignment and independent activities | | ✅ | | Phase 3d verifies independent native work benches/cameras, shared-PC activity and part-claim conflicts. Remote activity stays outside native singleton fields. Live transfers/workstation associations are 3f/3g. Phase 9 (0.22): one player per delidding/water-cooling table (command 15). Phase 11 (0.23): the case-modding table the same way, and switching a table's tool is shared (refused while in use). |
| Job notes, package visuals, status/sale placards and ghost meshes | ✅ | | | Must follow underlying PC/job/location. |
| Doors, workshop travel/upgrade and room customization | ✅ | | | Furniture/material/prefab/collision/AR-preview-versus-commit. |
| Company name plate and generated textures | ✅ | | | Text, position, theme and material appearance. |
| Light switches, roof lights, ceiling-fan ramp/audio | | ✅ | | The switch and L key share lights and fan speeds. The MSI wall picker shares colour and pulse. Detailed audio parity remains phase 13. |
| Seasons/decorations/clocks/traffic/ambience | | ✅ | | The host's season and supported decorations are shared. Clocks and traffic are personal. Seasonal switches are absent in the default Free Build workshop. |
| Tool/screw/latch/connector animations and completion callbacks | | ✅ | | Standard part, latch and cable edits use native animations. Detailed tool presentation and observer effects are phase 13. |
| Tablet raise/lower/orientation/minimize/hidden transitions | ✅ | | | Callbacks, camera/input gates and remote representation. |
| Footsteps, tool sound one-shots/loops and dust particles | ✅ | | | Timing, source attachment and stop/cleanup. |
| Shared music/audio-reactive effects and photo/GIF content | ✅ | | | Shared track/effect phases and automatic required content transfer selected; personal preferences stay local. |

## Hardware and building

Detailed evidence: [HW-001–078](audit/hardware-and-building.md).

| Feature | Not synced | Partially synced | Synced | Comments |
| --- | :---: | :---: | :---: | --- |
| PC/case/part identity, topology, installed/removed/held state | | | ✅ | Host-ordered creation, removal, transfers and part edits. Two-game builds, teardown, interrupted edits and cold restore passed for the tested hardware. |
| Component variants, compatibility and blockers | | | ✅ | Native fit and blocker checks, delidded and water-cooled variants, and refused edits were exercised in game. |
| Screws/standoffs/socket/RAM/PCI locks/covers/hinges | | | ✅ | Native latches, levers, clips, covers and panels passed. The guest's manual GPU screw step waited and finished on both games, followed by a successful save. |
| Paste/Q-tip/dust/cleaning/delid/varnish/pads | | ✅ | | Paste and finished delidding and water-cooling items passed. Tables are exclusive. Cleaning is shared since 0.64 (not run in game). |
| Cable endpoints/connectors/custom colours/pins/routing | | ✅ | | Native standard cables, custom colours, manual and automatic PSU splitters and power passed. Cold Continue and guest admission kept the automatic splitter and its leads. Hand routing has no native caller in this build. |
| Water loops/pipes/fittings/coolant/fill/drain/pump/run/direction | | | ✅ | Supported pipe, coolant, water part and cold-restore cases passed. The peer reloads the finished PC. Specialist table results are shared through inventory. |
| Case themes/paint/material/stickers/brush strokes/transforms | | ✅ | | Both players shared finished case designs from the exclusive table. Painting input stays with the editor. |
| LEDs/RGB/strip nodes and fan curves/direction/flipping/spin/blur | | ✅ | | Lighting settings, colours, presets and effects passed. Fan Control curves share on Apply and late join. The LED strip tool is unreachable in this build. |
| Peripheral/desk/monitor/LCD assignment, plugs and power | | ✅ | | Workbench peripheral swaps and physical power passed in both games, including cold Continue and rejoin. Display presentation details remain in phase 13. |
| Condition/breakage/repair and powered/damage presentation | ✅ | | | Logical consequences versus visual damage evidence. |

## Computer screens, software and simulation

Detailed evidence: [SW-001–053](audit/screens-software-and-simulation.md).

| Feature | Not synced | Partially synced | Synced | Comments |
| --- | :---: | :---: | :---: | --- |
| Power/boot/BIOS/no-signal/install/OS/restart/BSOD phases | | ✅ | | Native shared power, BIOS, USB OS install, desktop boot and host-ordered blue screens were exercised in two games. |
| BIOS pending/applied values, boot drive, CPU/GPU/RAM tuning | | ✅ | | BIOS Apply/Reset host-ordered (phase 6); GPU Tuner Apply/Reset host-ordered and live (0.20). |
| Programs/files/folders/storage/junk/virus/OS clone/USB | | ✅ | | Front USB, USB OS installation, program installation and the host boot-drive record were checked. Other content and clone paths retain their audit coverage. |
| Flat/curved monitor routing/aspect/resolution/display | ✅ | | | Local render/camera binding to the correct PC. |
| Case/component LCD text/graphs/sensors/time/power | ✅ | | | Data source, update clock/history and assignment. |
| Windows/z-order/taskbar/minimize/maximize/cursor/focus/typing | | ✅ | | Phase 6 mirrors input; open apps reconcile, window positions don't. |
| Wallpaper/images/GIF capture/trim/frame/encode/save | | ✅ | | Custom and Windows wallpapers passed live and after cold rejoin. GIF capture is personal and GIF wallpaper remains an open content check. |
| Cinebench/3DMark/OCCT progress/results/video/telemetry | | ✅ | | Two-game runs matched Cinebench and 3DMark scores and OCCT failures. A late guest joins an ongoing test idle by design. |
| Fan/lighting/airflow/thermal/power/noise apps and overlays | | ✅ | | Fan Control curves shared on Apply/presets (0.20, also on late join); Lighting settings shared since 0.23 (phase 11); airflow app is on the personal tablet. |
| Temperature/load/voltage/wattage/throttle/failure schedules | | ✅ | | Each game simulates from the same inputs; readings differ only by the game's sensor noise. Failures follow the host (0.20). |
| RGB effect/flow direction/speed/phase/music/thermal inputs | | ✅ | | Phase 11 (0.23, not tested in game): settings shared; the effect clock follows the host's. Music-reactive lights follow each game's music until music is shared; temperature lights follow each game's sensors. |
| Tablet camera feeds and app lifecycle | ✅ | | | Target: personal tablet per player with remotely visible physical screen/activity; camera/input isolation remains necessary. |
| Notes/music/minigames/tuning/catalogue/shop/decoration apps | ✅ | | | Per-app model/result side effects versus personal UI. |

## Career, economy, inventory and persistence

The focused static audits are recorded for phases [15](audit/phase-15.md), [16](audit/phase-16.md), [17](audit/phase-17.md) and [18](audit/phase-18.md). The owner confirmed standard Career first, separate host rows for the two modes and shared Career transactions. The implementation plan reuses `WorldSync` and adds Career-specific native action adapters. The Career gameplay cases are pending. [Roadmap](../plan.md#career-implementation-and-testing-order) · [Career checklist](career-testing.md) · [CP-001–070](audit/career-economy-and-persistence.md)

| Feature | Not synced | Partially synced | Synced | Comments |
| --- | :---: | :---: | :---: | --- |
| Modes/config and generated/pregenerated jobs/PCs | ✅ | | | Type presence does not prove selectable shipped modes. |
| Jobs/objectives/subjobs/diagnosis/budget/deadline/collection | ✅ | | | 52 direct Objective subclasses inventoried; one settlement. 0.63 (not run in game): either player accepts, collects, quits and turns down jobs through the host. 0.64: objectives follow the shared PC, cleaning is shared, the host's result decides. |
| Inventory quantities/provenance/owned/stored/sale PCs | ✅ | | | Identity across install/carry/store/sell/load. |
| Shop stock/price/cart/discount/checkout/shipping/order | ✅ | | | Separate quote/commit/payment/delivery-option factors. |
| Delivery/package/items/opening/returns/refund boundaries | ✅ | | | Exactly-once transfers; undocumented mechanics not assumed. |
| Cash/overdraft/rent/utilities/bank charges/shares/ledger | ✅ | | | Individual payments/due states/source events. |
| XP/kudos/level/unlocks/reputation/reviews/achievements | ✅ | | | Shared/personal policy and platform effects separate. |
| PC Bay/market/retail/listings/prices/sales | ✅ | | | Offer/item identity, generation and ownership. |
| Calendar/day/events/email/read flags/notes/post-its | ✅ | | | Linked deadlines/bills/deliveries/generated records. 0.63 (not run in game): the host's inbox and calendar follow on the guest during a day; flags, tags and read state are 17e. 0.65: End Day waits for both players; either player pays bills and orders the shop renovation, which reloads both games in the renovated workshop. 0.66: flags, tags, read marks, deletes and restores are shared; the Notes app isn't saved by the game. |
| Tutorials/onboarding/hints and progression flags | ✅ | | | Actor UI versus shared progress and callbacks. |
| Manual/autosave/schema/codec/load/restore ordering | | ✅ | | Phase 3c pairs native saves with exact mod state/allocator/carrier graphs and validates before replay; joined copies retain both files. Missing/mismatched pairs fail explicitly. Phase 3e: created PCs keep their IDs/provenance through save, Host Continue and guest rejoin (E5, E7). 0.16: named co-op worlds, each with its own autosave. 0.17: the game's own autosaves are off in co-op; the host saves on an interval (Co-op Options, default 5 min), on Exit and from the Save screen; 0.17 reads 0.16 saves. Wider recovery/migration remains phase 8. |
| Export/import/local PC files/external sharing | ✅ | | | Target: required custom/imported-PC content transfers automatically in-session. External platform paths remain unverified and need separate scope if encountered. |

## Intentionally local

These personal preferences were accepted with the scope decisions in [plan.md](../plan.md#owner-decisions). Local preferences must not change shared world/simulation outcomes. Personal tablet state is not listed here because its screen/activity must be visible remotely.

| System | Personal behavior |
| --- | --- |
| Audio output volume/mute | Each player chooses their own listening levels; shared music track/playhead and reactive inputs still synchronize. |
| Graphics/detail/display settings | Each player chooses their own machine's rendering quality/window/display settings; simulated computer desktops remain shared. |
| Language | UI localization remains personal; synchronize underlying IDs/values instead of translated strings. |
| Keybindings/input sensitivity | Each player keeps their own controls. |
| Personal camera and pause menus | Cameras and input focus remain per player. Either pause menu leaves the co-op session running. |

## Remaining source and runtime evidence

The broad static audit and documentation checks are finished. [Coverage](audit/coverage-and-evidence.md) distinguishes source-reviewed findings from automatic field enumeration; it does not claim every native method was read. Declarations and inspected ISIL match the installed binary/metadata.

The initial audit found shipped Addressables files and ISIL. Extracted Unity scene, prefab and Animator assets and the native `coverage.json` summary were unavailable. Exact clip and event bindings, scene-specific screen and material assignments, and DLC variants remain in the [verification backlog](audit/open-questions-and-runtime-checks.md).
