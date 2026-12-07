# Free Build gameplay acceptance

Career acceptance is in progress; see the [current sweep record](audit/phase-18.md#096099-guest-menu-return-and-visible-rejoin-18b). Career checklist rows stay open until their full cases pass.

Two-game results for the supported Free Build gameplay scope. Each checked row has recorded evidence. The phase audits give the expected outcomes and the boundaries of each check.

Current build **0.57**. All **90 applicable gameplay checks** have passed. One Delidding table case is inapplicable in game 1.17.02. The roadmap separately tracks Free Build presentation and release acceptance. [Roadmap](../plan.md)

The November acceptance record identifies which cases used normal controls, native probes or automated checks. [Run record](audit/acceptance-2026-11-04.md)

## Workbench: building a PC ([phase 4](audit/phase-4.md), 4f)

- [x] Side-panel screw movement, removal and outlines (0.115–0.116). The owner saw screw motion and a completed removal on both screens in 0.115 and confirmed the screw outlines in 0.116. Both 0.116 game logs show shared work on the four-screw side panel followed by its removal.
- [x] Side-panel refit and a released screw pose (0.117). The owner confirmed normal side-panel refit and screw highlights, and reported that a partly loosened screw stayed in place when they stopped turning it.
- [x] Same-screw handoff (0.120). The owner confirmed that two players could hand off a partially loosened screw with Auto-Screw off.
- [ ] Shared side-panel screw conflicts and recovery. Repeat with Auto-Screw and Faster Installation off, one screw per player, and both choices of initiating player. Test both players aiming at the same screw and a guest leaving mid-turn. Check that the unfinished turn rolls back, completed screws stay loose, and outlines clear after leaving the workbench. Leave shared work before saving, then Continue and verify the loose screw is still loose.

The owner passed the two-instance component-edit checklist and built a PC from start to finish. The follow-up runs cover the combined cases below.

- [x] Build a full PC from an empty case (board, CPU, cooler, RAM, GPU, drives, PSU, fans), host and guest each (0.47, November 7, 2026. The host built PC 1000 and the guest built PC 1115. Both native part graphs matched for each build.)
- [x] Take a full PC apart again, host and guest each (0.48–0.49, November 7, 2026. Both stripped their builds to the case and two stock fans. Both games agreed on the remaining parts and zero internal cables.)
- [x] Two identical parts (RAM sticks, fans): remove one, the other stays (0.30, November 5, 2026: both top fans stayed when the identical rear fan was removed)
- [x] Both players work on different parts of the same PC at once: the second edit attempt is refused under the phase 4e waiting rule (0.30, November 5, 2026)
- [x] Both players go for the same slot at once: one wins, one gets a refusal (0.30, November 5, 2026)
- [x] Try a part that doesn't fit, or a blocked removal: refused, nothing changes (0.31, November 5, 2026: the installed cooler blocked CPU removal and both PCs kept the CPU)
- [x] Latches, CPU levers, RAM clips, case panels both ways (0.35 and 0.47, November 5 and 7, 2026. Both players removed and refitted the front panel. Each opened the PCI latch, operated the AM4 lever and opened both RAM clips. Both games agreed on the results.)
- [x] Esc halfway through an install and a removal (In 0.30, real Escape during fan orientation left the native editor open and the eventual install matched on both games. In 0.52 on November 8, 2026, real Escape while three GPU cables were animating out kept the GPU installed and unplugged the same leads on both games.)
- [x] Guest joins while the host is building (0.31, November 5, 2026: fresh guest waited through the host's fan install, then loaded the completed PC)
- [x] Save, Exit, Continue after a build (0.47–0.48, November 7, 2026. Cold Continue initially refused the motherboard standoffs. Both fresh 0.48 games loaded the same pair with both completed builds and the saved empty RAM clip.)

## Workbench: cables and power ([phase 5](audit/phase-5.md), 5d)

- [ ] Back-to-back ordinary leads (0.117). On one PC connect three GPU power leads in quick succession, moving to the next as soon as the native cable animation stops. Check for fewer "One moment, still finishing" messages and that all three leads appear on both games in order. Repeat with the other player as editor, then unplug a lead, cancel a cable choice, and verify a splitter still completes with its original lead reconnected.

- [x] Plug in and unplug each cable type (24-pin, CPU 8-pin, GPU, SATA, fans, front panel/USB). Run acceptance-c checked 24-pin, GPU and fan in 0.27, CPU 8-pin, SATA data and power, and front panel in 0.29, and USB replay in 0.30 on November 5, 2026.
- [x] Automatic PSU splitter when the second GPU needs more leads than the PSU has available (0.56–0.57, November 8, 2026). Host and guest each installed the second GPU. Both games showed the automatically fitted 3×8-pin splitter and all six leads. Cold Continue and a guest join restored the same native wiring. [Run record](audit/acceptance-2026-11-04.md#automatic-psu-splitter-during-gpu-assembly)
- [x] Custom-colour cable: same colours on both games (0.36, November 6, 2026. Both ATX installs kept the same alternating violet and gold pin colours on both games.)
- [x] Esc in the cable tool with nothing connected: no change (0.27, November 5, 2026: real Escape in the guest's HDMI connector choice)
- [x] The other player is refused on that PC while a cable is being placed (0.27, November 5, 2026: host refused on PC 213 and could power PC 26)
- [x] Power on/off with the case button and the HUD button (0.26, November 5, 2026: native case-button callback and real HUD clicks, run acceptance-c)
- [x] Pick up a powered PC: off on both games (0.26, November 5, 2026: actual guest pickup, run acceptance-c)
- [x] Late join and Continue with a powered PC: on again on both games (0.27, November 5, 2026: cold host and guest both reached the desktop, run acceptance-c)
- [x] Part edit on a powered PC: same power state afterwards (0.30, November 5, 2026: rear fan removal shut down both PCs)

## Workbench: custom water cooling ([phase 10](audit/phase-10.md), 10b)

- [x] Lay a pipe with corners (November 5, 2026: guest accepted a red rigid pipe in 0.30, and both games reported the same four nodes and two bend fittings in 0.31)
- [x] Undo and Esc in the pipe tool: nothing shared (0.30 and 0.50, November 5 and 7, 2026. A real rigid bend added a sixth node. Undo restored all five original positions exactly. Escape discarded the preview and both games kept the same committed route.)
- [x] Remove a pipe (0.29, November 5, 2026, run acceptance-c)
- [x] Fill the loop with coolant, then drain it (0.29, November 5, 2026, PC powered off)
- [x] Install and remove a CPU block, GPU block, pump/reservoir, VRM or RAM heatsink (GPU in 0.49 and CPU block in 0.50. Both pump operations passed in 0.51 after the guest rebind fix. The exact Alphacool RAM heatsinks appeared in both native records after fitting the converted kit and after cold Continue and fresh join. Removing the heatsink-bearing DIMM removed both entries on both games in 0.51 on November 8, 2026.)
- [x] The other player gets the water-cooling refusal on that PC; another PC still works (0.29, November 5, 2026)
- [x] Water edits on a powered PC (0.30, November 5, 2026: real reservoir click shut down both PCs and drained both loops)
- [x] Late join and Continue after water edits (0.30, November 5, 2026: cold Continue and fresh guest retained a removed pipe, then `/sync` retained the replacement and coolant)

## Workbench: thermal paste ([phase 9](audit/phase-9.md))

- [x] Put paste on a CPU (paste tool), host and guest each (host in 0.33 and guest in 0.34 on November 5, 2026. Both games reported paste on after each real syringe application.)
- [x] Take paste off with the Q-tip, host and guest each (check whether the other game's paste goes away too). Both games reported paste off after the host's wipe in 0.33 and the guest's wipe in 0.34 on November 5, 2026.
- [x] The other player is refused on that PC and sees "Applying thermal paste" under the name (guest refusal in 0.33, host saw the guest's label in 0.34 on November 5, 2026)
- [x] Run the PC after pasting: no overheat on either game (0.39, November 6, 2026. The CPU pasted in the earlier owned run finished the real OCCT automatic test on both games.)
- [x] Cleaning mode shows "Cleaning isn't shared in co-op yet" (0.33, November 5, 2026. The host selected Compressed Air from the real Tools inventory.) Superseded in 0.64, which shares cleaning.
- [ ] Clean a PC that has dust, host and guest each: the other player waits on that PC and sees "Cleaning" under the name; after the cleaning mode closes, both games show the same dust amount (0.64; see the [phase 17 checks](audit/phase-17.md#064-implementation-objectives-and-cleaning-17c))
- [ ] Career End Day with both players: the host's End Day waits until the guest presses End Day, and a new change takes the guest's mark back; either player pays a bill once; a renovation ordered by the guest reloads both games in the renovated workshop at the day end (0.65; see the [phase 17 checks](audit/phase-17.md#065-implementation-end-day-bills-and-the-renovation-17d))
- [ ] Career inbox and tutorials with both players: the guest's flags, tags, deletes and read marks show on the host; a tutorial step either player does moves both; the guest's job collect earns no achievement on the host's account (0.66; see the [phase 17 checks](audit/phase-17.md#066-implementation-inbox-tutorials-and-achievements-17e))
- [ ] Career recovery: a host save during the client's job action waits for it; Continue after the host's game stopped mid-renovation loads the renovated shop; a client that drops right after Buy, Collect or Pay finds one result after Rejoin (0.67; see the [phase 18 checks](audit/phase-18.md#runtime-checks-for-the-gameplay-sweep))
- [ ] First virus job's end (0.114): the scan, then the cleaning, finish at about the same time on both games with the same number of files. One player carries the PC back to the delivery area, then both open its e-mail: both show Collect, and the one who did not carry it collects. Once with the host carrying, once with the client. No repeated error in either console, also with the e-mail window closed and opened again.
- [ ] Co-op HUD (0.113), at 1280x720 and 1920x1080: only the chip is at the top; nothing covers the shop panel, the tutorial text, the controls or (with the chat open) the action bar. Two players on one PC: the second sees who does what under the crosshair, once. A normal start shows no red "!"; an error of the mod does, also in sync. Out of sync shows the triangle on the game that is out. F6 shows the details (the install-ID warning is only there). F8 asks first; a client's F8 F8 asks the host, who answers F8 or F9. "Client is ready to end the day" stays until the day ends. Click game buttons under a message.
- [ ] Picking up a PC with a USB device in it (0.112): the first virus job's PC, picked up from the delivery area by the host, then (in another load) by the guest. No out of sync; the USB device is in the inventory once on both games; the drop on a workbench and Career save follow normally.
- [ ] Tutorials on the PC's screen (0.111): Continue a world saved at the Paint It Red step. One player sits down, then the other; open e-mail. Both show the same folder and both can click every tab, e-mail and icon and leave the monitor. Select and accept Paint It Red from either player; both pointers go on.
- [ ] Inbox rows (0.110): with the e-mail app open on both games, and once minimised on the guest, change the inbox (read, accept, delete, flag, a new mail). Both list the same e-mails in the same order with the same counts; the open e-mail, folder and scroll stay; a click opens the same e-mail on both.
- [ ] Leaving the workbench in a tutorial (0.109): both players in work mode; one finishes and leaves. The other can leave with Escape and the button, and then either can pick the PC up. Also: leave in the middle of a step the other player reached, come back, and do the step.
- [ ] Career tutorial cards (0.108): each card of the first tutorial comes up once for both players, whoever did the step (the note, the delivery, the workbench). Nothing pops up inside a screen; the card waits until that player can read it.
- [ ] New Career first save (0.107): start a new co-op Career; the world's first save comes after the intro card. Leave and Load it: the pause menu, note and boxes work on both games. Load a world saved during the intro by an older build: the intro shows and play goes on, also for the guest.
- [ ] Career tutorial guides (0.106): both players on the first job PC in work mode; one installs the GPU while the other is on that step. The other player's pointer, text and buttons go on to the PCI lock. Repeat for each step, with the roles swapped, and with the watching player's inventory open and closed.
- [ ] Career panels and the first tutorial job: the other game shows a panel change only after the screws are done; stopping part-way keeps the panel; no tutorial outlines stay behind; the GPU install and PCI lock refit stay in sync (0.68; see the [0.68 checks](audit/phase-18.md#runtime-checks-for-068))
- [ ] Career first tutorial job, second run: Uncle Tim's note on both games and gone once read; no flashing outlines after the pickups; PCI covers and the GPU shown after the screws; no out-of-sync after the GPU install or a PC reload (0.69; see the [0.69 checks](audit/phase-18.md#runtime-checks-for-069))
- [ ] Career tutorial highlights after Continue (0.116). Save with a yellow tutorial target such as the PCI lock visible, return to the menu, then Continue and compare host and guest at the same step before attempting removal. Use `/outlines` while looking at the target on any game where the marker is missing. The owner saw missing highlights after one load and a visible PCI target in a new Career.
- [x] Shared PCIe lock removal (0.118). The owner reported the live interaction passed, and both local logs show two PCIe locks removed after shared screw work.
- [ ] PCIe lock refit and recovery (0.118). Refit the lock after installing the GPU, then repeat removal to check the native bracket fasteners and saved screw bindings. Test cold Continue and guest rejoin with a fitted lock once its screws have been bound.

## Delid table ([phase 9](audit/phase-9.md))

- [x] Delid a CPU, host and guest each: the delidded CPU is in both inventories (0.49–0.50, November 7, 2026. The host finished an i3-8350K and the guest finished an i5-8600K. Both native inventories showed one of each delidded variant.)
- [x] Install the delidded CPU from each side: both games show it delidded (0.50, November 7, 2026. The host installed the delidded i3-8350K and the guest replaced it with the delidded i5-8600K. Both native sockets showed the selected variant after each edit.)
- [x] The other player gets "Someone is using the delidding table." and sees "Delidding" (0.49, November 7, 2026. The guest saw the refusal and the label over the host.)
- **Inapplicable in game 1.17.02.** The native Delidding bench accepts loose CPUs only. The guest tried to place a carried case while the host held the table and after release in 0.51. The table stayed empty. The occupied Case Modding table pickup refusal passed in 0.49.
- [x] Esc halfway through: nothing shared, CPU back in the inventory (0.49, November 7, 2026. The host exited after removing the lid and cleaning the CPU. Both inventories stayed unchanged and the stock i3-8350K was back in the host's CPU list.)
- [x] Save and Continue after a delid: the delidded CPU is still there, and the world loads (0.49, November 7, 2026. Cold Continue and a fresh guest both retained one delidded i3-8350K and the same world.)

## Water-cooling table ([phase 9](audit/phase-9.md))

- [x] Water-cool a GPU (pads, paste, block): the finished card is in both inventories (0.35, November 5, 2026. The guest completed the real GTX 1070 procedure with the EKWB RGB block.)
- [x] Install that card from each side (0.49, November 7, 2026. Host and guest each selected the converted GTX 1070 in the real inventory. Both native installs and remote replays kept its EKWB block and fittings.)
- [x] Same with RAM, a motherboard and a radiator (0.51, November 7–8, 2026. The three finished variants reached both inventories. Host and guest each installed the two-stick RAM, X570 with its Ryzen and VRM monoblock, and radiator with its custom fan. Both games matched after every install.)
- [x] The other player gets "Someone is using the water-cooling table." (0.35, November 5, 2026. The host saw the refusal while the guest worked on the GPU.)
- [x] Esc halfway through: nothing shared (0.51, November 7, 2026. The guest pressed Escape after removing and replacing all 16 RAM pads. Both native inventories stayed unchanged, the claim cleared, and the stock part remained available.)

## Tool tables: switching ([phase 11](audit/phase-11.md))

- [x] Switch a table to delidding, water cooling, case modding and back to the PC from each side: the other game's table switches too (0.35, November 5, 2026. Each player selected all four modes from the actual `B` menu.)
- [x] Switching a table the other player is using is refused with the prompt (0.24, November 4, 2026: guest's real selector refused while host used delidding; run acceptance-a)

## Case modding table ([phase 11](audit/phase-11.md))

- [x] Paint a case, add stickers and a theme, close the table, host and guest each: the other game shows the same design (November 5–6, 2026. Both games rendered the host's Cityscape Deepcool in 0.35 and the guest's sunset, blue heart and yellow paint in 0.36.)
- [x] Undo, redo and clear, then close: the other game shows what was left (0.36, November 6, 2026. The guest saw the test mark disappear, reappear and clear. Both games showed the finished design after closing.)
- [x] Customize two different new cases, one from each side: each keeps its own design on both games (0.36, November 6, 2026. Both games retained separate Deepcool and Kolink design numbers and hashes.)
- [x] The other player gets "Someone is using the case modding table." and sees "Case modding" (0.35, November 5, 2026. The guest saw the prompt and the label under the host's name.)
- [x] The PC on a table in use can't be picked up by the other player (case modding, 0.35, November 5, 2026. The guest's right-click pickup was refused.)
- [x] A heavily painted case still shares (0.35, November 5, 2026. Both games rendered the same 96-layer Deepcool design.)
- [x] Save, Continue and a guest join after case modding: designs still there (0.36, November 6, 2026. Both saved designs retained their numbers, layer counts and native hashes.)

## Lighting ([phase 11](audit/phase-11.md))

- [x] Change colours (wheel and swatches), effects, speed and direction on a running PC, host and guest each: the other game's lights change without a restart (Both shared real swatches, advanced sliders and GPU effect controls in 0.40–0.41. In 0.51 on November 8, 2026, the native hue ring changed the selected RAM from cyan to red on the host and to yellow-green on the guest. Both running PCs matched after each change. The isolated probe supplied the held action while the game read the real pointer.)
- [x] Save and load a preset from each side (0.40–0.41, November 6, 2026. Host Preset 1 and guest Preset 2 each restored distinct native Rainbow speed and direction on both games.)
- [x] Keyboard and mouse lighting from each side (0.40–0.41, November 6, 2026. The host's magenta and guest's blue reached both native peripherals during play.)
- [x] Opening Lighting doesn't change the other player's view (0.41, November 6, 2026. Both real launches kept the other player's HUD hidden and left their view alone.)
- [x] Breathe or rainbow after a guest joins: in step on both games (0.43, November 6, 2026. Rainbow settings matched and the native clocks were within 0.06 seconds one second after admission.)
- [x] Power off and on, then Continue: colours kept (0.41–0.42, November 6, 2026. The real power cycle kept the colours. The 0.42 cold Continue and fresh join restored the cooler, GPU effect, preset and both blue peripherals from the 0.41 save.)

## Cable app ([phase 11](audit/phase-11.md))

- [x] Is the Cable app in Free Build? Yes: Custom Cables on the tablet (November 2, 2026)
- [x] Buy a custom cable set: it is in both inventories (0.36, November 6, 2026. The guest checked out Coop Violet Gold, then both players saw all six styles in the cable inventory.)
- [x] Plug one of its cables in from each side (0.36, November 6, 2026. Both players selected a different style in the real inventory and used the native cable gesture on the same ATX connection.)
- [x] Save and Continue after buying (0.36, November 6, 2026. The host and fresh guest both had all six styles and the installed lead kept its pin colours.)

## Workshop: decorating and lights ([phase 12](audit/phase-12.md))

- [x] Decorator (tablet, T): pick a wall, a floor and a desk, then Apply To All, from each side; the other player is refused while you decorate and sees "Decorating" (0.38–0.39, November 6, 2026. Both made real picks and saw the activity label. On 0.39 both occupied attempts returned to the tablet home.)
- [x] Light colour and pulse in Decorator: the other game's lights follow (0.52, November 8, 2026. The stock MSI walls expose a physical Colour Picker. The host selected violet and Static, the guest selected green and Pulse, and the other room's native lights followed each change. The guest's attempt to open the panel while the host held it was refused.)
- [x] Save, Continue and a guest join after decorating: both rooms show the same decorations (0.40, November 6, 2026. Cold Continue and a fresh guest restored the same Space walls, PCBS1 floor and Future Work Bench selection. The live room refresh also passed.)
- [x] Light switch and the lights key, each side: both rooms and ceiling fans follow; a joining guest gets the same lights (0.39, November 6, 2026. Both clicked the real switch and pressed L. A fresh guest loaded with the lights off and both fans stopped.)

## Wallpapers and PC import ([phase 12](audit/phase-12.md))

- [x] Custom picture from the wallpaper app's custom tab, each side: both screens show it, after Continue and a join too (0.28, November 5, 2026: real picks from both sides and cold reload of the guest's picture with its source file absent)
- [x] Your Windows wallpaper, each side: both screens show the same picture (0.28, November 5, 2026: restored gallery tile and matching native textures, run acceptance-c)
- [x] A picture over 8 MB is refused with a message (0.28, November 5, 2026: real browser applied a 9.45 MB image, refused and previous wallpaper restored)
- [x] Pick up a PC file from the cupboard, each side: it arrives in your hands on both games with its paint job; store it, Continue, join (0.38, November 6, 2026. Both real file pickups and designs persisted in storage after the source files were moved out of the browser.)

## PC screens, BIOS and software ([phase 6](audit/phase-6.md), passed; quick check after updates)

- [x] Boot, BIOS changes and an app on the desktop still mirror both ways (0.40 test build, November 6, 2026. Both initiated BIOS entry, edited the ratio and applied or reset. Each started a real mirrored desktop test.)

## Tests, tuning and failures ([phase 7](audit/phase-7.md), 7e)

- [x] OCCT on an overclocked PC that fails: both games blue-screen once, same reason (host starts it, then the guest) (0.40 test build, November 6, 2026. Each started OCCT on PC 213 at 4,800 MHz and 1.20 V. Both games showed one `CPU_UNDER_VOLTAGE` failure per test.)
- [x] A PC overheating from a missing cooler or paste fails the same way on both (0.46, November 6, 2026. The complete AIO removal cleared every cooler and pipe reference. The next native boot produced one host `CPU_HEAT` result and the guest showed the same failure.)
- [x] GPU Tuner Apply and Reset from either player: same values, no restart (0.27, November 5, 2026: real slider and button interactions on both games)
- [x] Fan Control custom curve, presets and Defaults from either player (0.27, November 5, 2026: real controls on PC 26, run acceptance-c)
- [x] Late join with a custom fan curve applied (0.27, November 5, 2026: fresh guest restored the 11-point Max RPM curve and displayed 2000 RPM on all three GPU fans)
- [x] Power off and on after a blue screen: both reach the desktop (0.30, November 5, 2026: native GPU heat failure entry point and shared case-button power cycle)
- [x] Cinebench and 3DMark results match (0.40 test build, November 6, 2026. Both games scored 1,703 cb in Cinebench R20 and 11,925 in 3DMark Time Spy.)

## Saves and rejoin ([phase 8](audit/phase-8.md), 8g)

The initial p8a–p8m runs covered save and recovery. The follow-ups added the 39-PC case and the fresh build through cold Continue and rejoin. [Phase 8 evidence](audit/phase-8.md#game-runs-november-2-2026)

- [x] New world: build, cable, power, BIOS, GPU Tuner, software; then Exit, Continue, guest joins: everything matches (November 8, 2026, 0.52–0.55. Fresh PC 392 restored with matching parts, paste, 11 cables, CPU x46.75, GPU 1684 MHz, power and installed apps in two cold games. Front USB replay and live app installation passed their follow-up checks.)
- [x] Guest drops (pull the network) and uses Rejoin: comes back where it stood, no duplicates (0.21, November 2, 2026: owned LAN runs, 12-second process suspension; exact position/facing and matching worlds)
- [x] Save waits for active component, latch, cable, water and software changes. BIOS saves use the last applied settings (Cable and Exit in 0.27, coolant drain in 0.29, fan install in 0.30, a moving RAM latch in 0.47, and an active System Info transfer in 0.49. The retries succeeded. In 0.51, cold Continue and a fresh guest restored x43 from the save made with x42 still in the BIOS editor. In 0.49, a save during the Apply restart restored the newly committed x39 and System Info on both games.)
- [x] Close the host's game during a save: next Continue loads the previous good save with a notice (0.32, November 5, 2026. The 39-PC pair stayed byte-identical, the host saw the notice, and the guest rejoined.)
- [x] A world with more than 35 built PCs: save, join, `/sync`, Continue (0.25, November 4, 2026: 39 built PCs, matching native checks and object hashes after every step; fixed the 0.24 duplicate-snapshot failure, run acceptance-b)
- [x] Host pause-menu Load and Reset reload both games; guest Save/Load/Reset are refused (0.21, November 2, 2026: owned two-game runs p8a–p8m)
- [x] Rejoin over Steam (owner confirmed Steam testing complete, November 4, 2026)
- [x] Exit while the world can't be saved shows the message (0.27, November 5, 2026: guest held an HDMI edit open, host got the menu warning and the previous pair stayed byte-identical)

## Steam connection (versions 0.9 to 0.120)

**Complete:** the owner confirmed on November 4, 2026 that Steam testing is complete. The Steam integration was removed in 0.121; Epic and Direct IP remain.

## Everyday basics (quick regression after each update)

- [x] Free Build tool options during play (0.119). The owner reported the shared pause-menu options worked.
- [ ] Free Build tool options after reload (0.119). Toggle a tool, then Save, Continue, and rejoin to check that both games show the saved value.

- [x] Host and guest join, see each other, chat works (0.34, November 5, 2026. Both avatars and names were visible and plain chat reached both games.)
- [x] Spawn, pick up, drop, store and retrieve PCs (0.36–0.38, November 6, 2026. Real catalog, bench and cupboard gestures kept the same PC identities on both games.)
- [x] Swap a workbench monitor, keyboard or mouse (0.38, November 6, 2026. The guest installed the Green Edition monitor with the real workbench controls and both games showed it.)
- [x] `/sync` repairs a world (0.33, November 5, 2026. Repaired a real assembly rebind fault and both games reloaded the same native state.)
- [x] Solo saves are unchanged after playing co-op (0.24/0.25, November 4, 2026: 21 files byte-identical after owned runs acceptance-a and acceptance-b, including every stress-run restart)
