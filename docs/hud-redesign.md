# Co-op HUD redesign

Status, December 1, 2026: **built as 0.113; the owner ran it and says it looks good.** The acceptance list below is not ticked one by one. The owner picked the **corner chip** layout from an interactive mockup ("this is perfect use corner chip") on November 30. Keys as built: **F6** held for details and **F8** to sync (F9 no), because the game uses Tab at the workbench. The survey and the repository state below are from before the build.

## What the owner asked for

- The HUD and display messages redone, after the Career fixes (done and committed, 0.106-0.112).
- The bar at the top is very cluttered. "I want the UI a lot easier to read and not so cluttered."
- Especially the "someone is changing this already" prompts.
- Icons for issues. A simple red `!` for errors, shown when errors are in the console **even if the game isn't out of sync**. A yellow triangle for out of sync.

## The problem today

| Piece | Where | What it does |
| --- | --- | --- |
| Status line | `CoopRunner.UpdateStatus` / `CreateStatus` | One TMP line, top left, size 22, up to 1600 wide, sorting order 5000. Shows `Coop.StatusLine + Coop.ProblemSummary`; outside a session it shows `Coop.ActiveNotice` |
| Connection text | `CoopController.StatusLine` | "Co-op host · LAN port 7777 · Client in world (0 ms)" and its loading/waiting/sending variants |
| Problems | `CoopController.ProblemSummary` | Only one shows, in this order: active notice, save failed, out of sync, syncing, first session warning ("+N more in log") |
| Messages | `CoopController.Notice(text, seconds = 6)` | One string; a new one replaces the old one. About 100 call sites. Always logged as `[notice]` |
| Out-of-sync marker | `ChatBox._marker` | Red text, top right, at (-16, -52): "OUT OF SYNC · press Enter, type /sync". It overlaps the game's own shop panel |
| Chat | `ChatBox` | Log bottom left at (16, 72), 980 x 420, size 20; input at (16, 20). Overlaps the game's action bar and tutorial prompts. Canvas sorting order 5001 |
| Out-of-sync source | `CoopSync.OutOfSync` | `Session.World.Divergence`, the projection fault, or `Objects.ProjectionFault` |
| Other player's work | `CoopController.RemoteActivity` | Only tool tables, decorating, cleaning and paste; shown under the name tag |

Faults that follow from it:

- A message hides OUT OF SYNC and SAVE FAILED while it shows.
- The install-ID warning ("Both players have the same install ID...") stays up for the whole session.
- The line runs under the game's shop panel (top right) and off the window.
- Refusals are written for a developer: "Refused: That panel is missing on the host's game.", "PC is in use or has a pending operation.", "Your previous change is still finishing."

## The chosen design: corner chip

Reference: the game's own HUD keeps the top right (shop name, level, cash) and the bottom left (orange tutorial text, blue controls). Stay out of both.

1. **Chip, top left** (about 10 px from the edges). A small dark rounded panel: people icon, one or two words, then alert icons. Green icon when connected, grey when out of sync, blue spinner while joining. Words: the other player's name ("Client"/"Host"), "Client is loading", "Waiting for Client", "Sending world", "Syncing", "Out of sync". No port, transport or ping.
2. **Alert icons in the chip.** They are never covered by a message.
   - Red circle with `!`: the mod logged an error this session, also when in sync. Count only this mod's errors; the game logs EOS/launcher errors at every start and they must not count. Save failures count.
   - Yellow triangle: out of sync.
3. **Under the crosshair** (about 16 px below the middle): who is busy with what, with a yellow lock icon, for example "Client is installing a part here". Fades after a few seconds; a repeat restarts the timer and never stacks.
4. **Toast, bottom centre:** other messages, short, one at a time, with an icon for the kind (green check for done, blue for information, yellow for a refusal, red for a failure). Queue a few, drop duplicates.
5. **Details panel while a key is held**, upper middle: role, transport and port, mod version; the other player and ping; errors this session; session warnings such as the install ID; the last few messages. This is the only place for warnings that need no action.
6. **Out of sync:** the chip's triangle and "Out of sync", plus one toast that says how to fix it. `/sync` keeps working.
7. **Chat** moves up so it clears the game's action bar.

Mockup colours: panels `#191918`, text `#f1efe8`, muted `#b4b2a9`, red `#f09595`, yellow `#fac775`, green `#97c459`, blue `#85b7eb`. Corner radius about 6, text about 12-13 at 680 wide (scale with the window: the game ran at 1280x720).

Not chosen: icons only; a strip under the shop panel.

### Keys

Tab (details) and F8 (sync) were **placeholders** in the mockup. Before using a key, check the game's bindings the way `ChatBox.CheckBinding` does (`PCBSInput.m_keyboardInputs`) and the diagnostics plugin's F1-F4. A sync key must ask before it saves and reloads both games, and a guest's request still needs the host's answer.

## How to build it

- New `src/PCBS2Coop.Plugin/CoopHud.cs`: one screen-space overlay canvas built like `CoopRunner.CreateStatus` / `ChatBox.Build` (borrow a TMP font from the scene; use a `CanvasScaler`). It replaces the status line and `ChatBox._marker`.
- **Icons:** the game's font lacks many glyphs (it has no arrow, see `ProjectionFailed`). Draw the icons into small textures in code, or use Image shapes; don't rely on font glyphs.
- **Message kinds:** `Notice(text, seconds)` stays, plus a kind: Info, Done, Busy, Refused, Failed. Busy goes under the crosshair, the rest to the toast. Keep the `[notice]` log line.
- **Who is busy:** refusals come from the host as text (`CommandVerdict.Reject`, then each adapter's `OnRejected` adds "Refused: ..."). Find what the other player does on that PC from the facts (`ActivityWorld`, `Edits.Handler.Edits`, `Panels`, `ToolBenches.LabelOf`, `Workshop.Handler.Decorator`) and say that, rather than the reject text.
- **Wording:** keep the reject text in the log; show a short one. Examples: "That panel is missing on the host's game." becomes "Still loading on the host. Try again."; "PC is in use or has a pending operation." becomes "Client is working on this PC."; "Your previous change is still finishing." becomes "One moment, still finishing."; "Not connected to the host's world." becomes "Not connected."
- **Errors:** count errors logged through `Plugin.Logger` (a BepInEx `ILogListener` filtered to this source), reset when a session starts.
- Put pure logic (queue, duplicates, priorities, wording) in `PCBS2Coop.Network` so the test project can check it; the plugin only draws.
- Hide the HUD outside the workshop as today, except a message on the main menu (`ActiveNotice` without a session).
- Version 0.113: `Directory.Build.props`, CHANGELOG, AGENTS.md, a needs_testing.md line. In the CHANGELOG mark 0.112's pickup fix as run in game (the owner confirmed it).

### Where the messages are (`src/PCBS2Coop.Plugin`)

| File | Kind of message |
| --- | --- |
| `NativeComponentEdits.cs:110`, `.Wiring.cs:533`, `NativeCaseAccess.cs:138,416`, `NativeMechanisms.cs:99,303` | "Refused: ..." for parts, cables, panels and latches. **The main "someone is changing this" source** |
| `NativePcTransfers.cs:127,281,317,335`, `NativePcLifecycle.cs:135,461,481,500`, `NativeWorkstations.cs:190,366` | Pickup, drop, spawn, delete and peripheral refusals; busy tables |
| `NativeBios.cs:26-112,247-258` | BIOS and GPU Tuner refusals |
| `NativeToolBenches.cs`, `.Switch.cs`, `NativeWorkshop.cs`, `.Content.cs`, `NativeCustomization.cs`, `NativeSimulation.cs` | Busy tool tables, decorating, lighting, fans, pictures |
| `NativeCommerce.cs`, `.Hooks.cs`, `NativePackages.cs` | Orders, sales, deliveries, packages: done and refused |
| `NativeJobs.cs:439-551,748-757` | Jobs and e-mail: done and refused |
| `NativeDay.cs:59-143` | End-day ready check (needs an action from the host) |
| `NativeCareer.Guards.cs`, `CoopSaveMenus.cs`, `CoopAutosave.cs:131`, `CoopSync.cs:74,161`, `CoopController.cs:460,600` | Host-only actions, saves, sync requests (needs an action), restored save |

Messages that ask for an answer ("Client asks to sync: /yes or /no", "Client is ready to end the day") should stay until answered instead of fading.

## Build order

1. Message queue, kinds and wording with tests (Network).
2. Chip and alert icons; remove the status line and the red marker; error counter.
3. Toasts and the crosshair message; give the call sites their kind, the busy ones first.
4. Details panel and keys, after the binding check.
5. Move the chat.
6. Build, run the checks, deploy when the games are closed, then the owner tests.

## Acceptance

- [ ] Nothing at the top but the chip; nothing covers the shop panel or the action bar at 1280x720 and 1920x1080.
- [ ] Two players editing one PC: the second sees who is doing what under the crosshair, and it doesn't stack.
- [ ] A mod error while in sync shows the red icon; normal game start shows none.
- [ ] Out of sync shows the triangle on the game that is out, and messages never hide it.
- [ ] The install-ID warning is only in the details panel.
- [ ] Sync requests and the end-day ready check stay until answered.

## State of the repository when this was written

- Branch `main`, 12 commits ahead of `origin/main`, **not pushed** (owner: leave them on main, unpushed). `codex/career-basics-sweep` points at the same commit, `af8d5a9`.
- 0.106 to 0.112 are one commit each, each builds cleanly; 980 checks pass. 0.112 is deployed in the game folder.
- Confirmed in game by the owner: 0.107 stuck intro, 0.108 GPU step and shared cards, 0.109 workbench exit, 0.110 matching e-mail lists, 0.111 e-mail screens, 0.112 pickup with a USB device. Not confirmed: 0.105 USB slots and cloning drive, and the swapped-role and reload variants in needs_testing.md.
- Open questions from [the action-replay research](research/action-replay.md) section 9 are unanswered, except that the tutorial guide fix (its step 0) is done. Its recommended next step is a coolant prototype.
- The owner tests with two windowed copies of the game on one PC, so the install-ID warning is expected there.
