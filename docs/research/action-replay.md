# Replaying player actions instead of re-creating results

Researched November 30, 2026, on mod 0.105 and game build 92d05e5a. Question from the owner: can the mod find every function the game uses (install, uninstall, screw, cable, power and so on), hook it, and make the same call on the other game, so the other game behaves as if that player did it alone?

Everything below was read from the decompile, the shipped `GameAssembly.dll`, this repo's source and the logs of one Career run. **Nothing here was run in the game.** Where a claim comes from an earlier game run, the audit or source comment is named. Addresses are RVAs.

## Short answer

- **Dumping every function: yes, and it is already done.** All 34,482 `Assembly-CSharp` methods are indexed with their addresses and arguments.
- **Hooking every function and sending every call: no.** Many functions can't be hooked on their own or are never called at all (inlined). Calls nest, so one action would run several times. Most arguments are objects of one game. The functions read whose camera, hand, menu and input they run under.
- **Hooking every player *action* and running the game's own function for it: yes, for most systems.** There are roughly 80 to 100 such actions, not thousands. Much of the mod already works this way. The game has a usable line between "what this player's screen is doing" and "what happens to the PC": only 50 of 891 methods on PC parts touch player or career globals directly, against 360 of 805 on the player states.
- **It will not remove every bug of the kind in the screenshot.** That one lives in the tutorial guide's own per-player job, not in the install. Section 6 shows the install could be replayed perfectly and the hint would still be stuck. The guide needs its own sync, whichever option is chosen.

**Recommendation:** option (b) below. Keep the host's order, IDs, snapshots and checks. Move one system at a time from "write the result" to "run the action", and add a separate step-and-guide layer. Do not attempt (a).

## 1. Can all functions be dumped and hooked?

Counts come from [`tools/decompile/action_inventory.py`](../../tools/decompile/action_inventory.py) (`counts`, `folded`, `callers`, `calls`, `reach`). It reads `indexes/methods.tsv` and disassembles the preserved DLL.

| Measure | Count |
| --- | --- |
| Methods with code in `Assembly-CSharp` | 34,482 (28,969 distinct native bodies) |
| Methods that share their body with another method (folded) | 6,760 |
| Named methods (no constructors, accessors, closures, generics) | 12,214; 1,556 of them folded |
| Folded named methods by size | 1,081 of 16 bytes or less, 222 up to 64, 253 bigger |
| Types with code / derived from `MonoBehaviour` | 2,966 / 709 (11,037 methods on those) |
| Coroutine bodies (`MoveNext`) / closure methods | 320 / 3,449 |
| Methods named like per-frame work (`Update`, `…Tick`) | 402 |
| Arguments of named methods | 6,444 none, 1,928 plain values only, 3,842 objects |
| Functions that start a coroutine | 362 |
| Functions that call `GameController.SetCurrentState` (0x701B70) | 86 |

"No arguments" is misleading: nearly all are instance methods, so the object itself must still be identified on the other game.

**Folded.** Some gameplay methods share code and can be hooked only once, for all of them:

- The keyboard, mouse and headset `SwapPerif` (0xA07F60; already found in 3g).
- `SaveLoadMenu.NewSaveGame`/`OverwriteSave` (0x8B3460), already found in phase 8.
- `Slot.RemoveComponent`/`SetComponentNull` (0xA3D7A0).
- `Email.OnNegativeAction`/`DecoratorAppDiscountNotificationEmail.OnNegativeAction` (0xE3F670).
- `MultiJob.OnQuit` (0xE65280), `GPUTuner.OnApply` (0x9230C0) and `CableApp.OnSubmit` (0x8E9100), each with its button lambda.
- `WorkStation.OnConfigChange` (0xBBC210) with one other method, and `VirtualComputer.InOS`/`IsPoweredOn` (0x729380).
- Most `BaseOnboardingClass` events. Their base bodies are the empty 3-byte function 0x5DC550, which 2,161 methods share. Hooking it would hook all of them.

None of the main build functions is folded: `Case.OnChangePart`, `Slot.InstantiatePreloadedPart`, `Pin.TogglePin`, `Screw.Tighten`, the `InstallingPartState` steps and the long-press closures have their own bodies.

**Inlined (worse than folded).** A function the compiler copied into its callers is never called, so its hook never fires:

| Getter | Direct callers in game code | Bodies that read its static field directly |
| --- | --- | --- |
| `GameController.Get` (0x6FFBA0) | 0 | 983 |
| `CareerStatus.Get` (0xD20890) | 0 | 615 |
| `WorkshopController.Get` (0xBA2A20) | 0 | 228 |

So a function in the dump is not proof of a hook point. It also means the mod can't give the other player a separate "context" by hooking these getters. It has to swap the fields on the one real object for the length of a call, as `NativeEditReplay` already does with `m_currentState` and the cable choice.

**Volume.** A hook goes native → managed → native. Hooking 28,000 bodies, 402 of them per frame, is not workable for frame time, and the two games' calls could not be matched up anyway.

## 2. Inventory of player actions

The game funnels player actions through four narrow places. These, not "every function", are the natural hook points.

1. **Long press.** `GameController.DoAfterLongPress(Action)` (0x6FE850) has 16 callers. Every assemble, remove, connect, unplug, pipe, latch and LED-strip hold passes its closure here.
2. **World prompts.** Walking prompts are `WorldInteraction` objects (name, control, `m_action`), built by `GetInteractions` in 25 classes.
3. **Player states.** `GameController.SetCurrentState` has 86 callers. A state is one player's mode: walking, working on a PC, installing, cabling, at a monitor.
4. **PC screens.** The game's UI events on a virtual monitor. The mod already mirrors these.

Columns: **args** — what has to cross the network. **Form** — plain call, coroutine (cor.) or state machine (state). **Per-player** — what it reads or changes that belongs to one player. **Today** — REPLAY (runs the game's function on the other game), WRITE (puts the result there), MIX. "Reach" facts are direct calls to depth 4 from the script.

| System | Entry function | Args | Form | Per-player | Hooked | Today |
| --- | --- | --- | --- | --- | --- | --- |
| Install | `<AssemblyTick>b__0` 0xB51360 → `InstallingPartState..ctor` 0xADEAE0 | PC, slot, part item | state, many frames | `SetCurrentState`, career state, cable choice, `WorkStation.AddSelectable` | yes | REPLAY, detached; result compared |
| Remove with cables | `<DisassemblyTick>b__2` 0xB51290 → `Uninstall` `MoveNext` 0xB51900 | PC, part | cor. + state | needs `m_currentState` to be a work state | yes | REPLAY, stand-in state |
| Remove directly | `<DisassemblyTick>b__1` 0xB51190 | PC, part | state | `SetCurrentState`, active workstation | yes | REPLAY |
| Case panels | same closures, `CASE_PART_*` slots | PC, slot, SKU | state | as above | yes | REPLAY, direct instantiation as fallback |
| Screws by hand | `InstallingPartState.DoScrewsStep` 0xAD6EB0 → `Screw.Tighten` 0x6DE330 | screw, float per frame | per-frame input | `InputButton.IsHeld`, state's camera | traced | Automatic screws in replay; hand-turned ones are not followed screw by screw |
| Latches, clips | `<PinTick>b__0` 0xB50960 → `Pin.TogglePin` 0xA17050 | pin | cor. `PinAnimation` | its `MoveNext` reads input and frame time; `ScrewPin.TogglePin` 0xA69C70 opens `SimpleScrewState` | yes | REPLAY (`TogglePin`, or `PopOpen`/`Close` where only this game blocks it) |
| Connect a cable | `<CablingTick>b__0` 0xB514A0 → `ConnectCableState.DoConnect` `MoveNext` 0xADFE10 → `Case.CreateCableAsync` 0x67FEE0 | two connectors, cable, connector and pin choices | state + cor. | cable choice on `GameController`, state stack | yes | WRITE: `CreateCableAsync` with the editor's finished choice |
| Unplug | `<RemoveCableTick>b__0` 0xB50EF0 → `OnChangePart` + `Plug.Unplug` 0x985EE0 | plug | animation | active workstation | yes | MIX: same two calls, from a diff |
| Custom cable lay | `LayCableState` closures 0xAFD780, 0xAFD960 | connectors, nodes | state | `SetCurrentState`, input | partly | WRITE |
| Auto-connect | `Case.AutoConnect` 0x67CA70 | PC, bool | cor. | calls `WorkingOnComputerState.SetDisassemblyMode`; reads upgrades | no (seen in the diff) | WRITE |
| Case power | `PowerButton.Press` 0x6D7C90, `PowerClicked` 0xB367B0, bench callbacks | PC, on/off | cor. | `Motherboard.TurnOn` 0x6C1360 asks `JobTutorialHintUi.AllowPowerButton` | yes | REPLAY of `Press`/`TurnOn` |
| Pipe | `<PipingTick>b__0` 0xB51590 → `ConnectPipeState.DoConnect` 0xAC7530 → `RoutePipeState` | two connectors, edited nodes | state, interactive | state stack, pipe type, input | yes | WRITE: whole PC reloaded |
| Coolant | `WaterLoopController.FillLoop` 0xB85D00, `EmptyLoop` 0xB85C60 | PC, part, coolant | cor. | active workstation through `OnChangePart` | yes | WRITE: whole PC reloaded |
| Paste, Q-tip | `Paste.ApplyPaste` 0x6C26B0, `ErasePaste` 0x6C3390 | positions per frame | per-frame, GPU read-back | mouse, camera | gate only | WRITE (`SetDefaultPaste`, `ClearPaste`) |
| Dust | `VacuumTick` 0xB3A740 → `ComponentDust` | ray per frame | per-frame | mouse ray, objectives | yes | WRITE |
| BIOS | `Bios.ApplyRestart` 0x745880, `ResetSettings` 0x7493A0 | whole BIOS config (values) | plain | none found | yes | REPLAY of clicks + WRITE of the config |
| Desktop, programs | UI events on the PC screen | position, key, text | event | event camera, selection, cursor | yes | REPLAY (mirrored input) + window match + drive record |
| Carry a PC | `BenchSlot.OnPickupPC` 0xB712E0, `WorkshopController.PickUpCase` 0xBA44D0, `DropCase` 0xBA0C60 | PC, bench | load cor. | the single carried-PC slot; autosave; tutorial events | yes | MIX: the other game moves the record, loads the bench PC |
| Store, retrieve | `StoreCarriedCase` 0xBA7770, `PickupComputerFromStorage` 0xA87180 | PC | load cor. | carried slot | yes | WRITE |
| Deliveries, packages | `CareerStatus.CollectDeliveries` 0xD1BDD0, `PickupPackage` 0xBA4BC0, `EmptyPackage` 0xBA1F80 | package or bench | plain | hands; `Achievements.OnDelivery`; `JobTutorialHintUi.OnDeliveryCollected` | yes | Host runs it; guest gets the items (WRITE) |
| Shop | `Checkout.OnBuy` 0x95B130, `CableApp.OnBuy` 0x8E72E0, `PCBayApp.OnBuyAction` 0x949BB0 | cart | plain, long | messages, cash, calendar, random | yes | Host runs it; result shared |
| Jobs, email | `Job.OnPositiveAction` 0xE4CBA0, `OnAccept` 0xE4B8F0, `OnCollected` 0xE4C370, `OnQuit` 0xE4D0B0 | job | plain | moves the player's state; `OnPositiveButtonClicked`; achievements | yes | Host runs it; result shared |
| Tutorials | `NewStartOnboarding` and the other onboarding classes | step enum | polled each tick + static job | almost all of it | state only | WRITE of the step; REPLAY of two step ends |
| Tool tables | `DeliddingState`, `WaterCoolingState`, `CaseModdingState` | parts, tool choices | interactive state | camera, mouse, inventory | yes | WRITE (item or design result) |
| Lighting, fans, GPU Tuner | app controls | values | plain | open window | yes | WRITE of values |
| Peripherals, lights, decor | `PeripheralSlot.SwapPerif`, `LightSwitch`, `DecorationSwitch.OnClickSwitch` 0xB774A0 | slot/switch + SKU | plain | autosave | yes | REPLAY |
| Day | `CareerStatus.AdvanceDay` 0xD1B130 (cor.), `DaySummary` | none | cor., random, time | menus | yes | Host runs it; guest reloads |

What crosses the network is not the hard part. The mod already has stable IDs for PCs, parts, slots, connectors, owned items and jobs. A part ID, a slot ID and a few numbers describe every row except the interactive ones (hand screws, pipes, paste, vacuum, spray).

## 3. What the mod already does this way

| Piece | How it works | Where it fell short |
| --- | --- | --- |
| [`NativeEditReplay`](../../src/PCBS2Coop.Plugin/NativeEditReplay.cs) | Runs the game's own `InstallingPartState` without making it current, stepping `m_updateFn` each frame | Needed a camera (none when at a monitor), a workstation, a stand-in work state, input forced off, guards on five state functions, assets preloaded, and the power adapter fitted by hand (`StartAdapters`), because the game starts a second state for it that a replay never enters |
| Career replay timing | Starts on `Commit` ([NativeComponentEdits.cs:312](../../src/PCBS2Coop.Plugin/NativeComponentEdits.cs)) | Owner's choice: hand screws otherwise made the part appear long before it was finished. The cost is what the log shows: the GPU replay took **0.16 s** after the host was done |
| [`NativeCaseAccess`](../../src/PCBS2Coop.Plugin/NativeCaseAccess.cs) | Panel changes through the same replay | Refit needs automatic cables blocked; panel links differ after a load |
| [`NativeMechanisms`](../../src/PCBS2Coop.Plugin/NativeMechanisms.cs) | The game's `TogglePin` | Silently refused while blocked or animating on one game only |
| [`NativeDesktopInput`](../../src/PCBS2Coop.Plugin/NativeDesktopInput.cs) | Raw input replayed on the other game's screen | Still needs window matching and a host drive record, since timing and random file content differ |
| [`NativeOnboarding.RunStepEnd`](../../src/PCBS2Coop.Plugin/NativeOnboarding.cs) | Runs `OnDeliveryCollected` / `OnCasePickup` for steps 5 and 6 | Only two steps; section 6 |
| [`NativeProjection`](../../src/PCBS2Coop.Plugin/NativeProjection.cs), [`NativeAchievements`](../../src/PCBS2Coop.Plugin/NativeAchievements.cs) | Marks "this is the other player's action" and holds achievements | Only for calls made inside the same frame; a coroutine continues outside the mark |
| Cables, water, dust, paste | Result written | Loses events, animation timing and anything the diff doesn't list |

In both logs of this run the replay also warns that the bench camera has no workstation and is used anyway (`BenchSlotCamera`, `Main Camera`).

The lesson of versions 0.17 to 0.105 is consistent. Where the game's own function was run, missing side effects were mostly things **around** the function (camera, workstation, state, adapter, light layers). Where the result was written, the missing side effects were **inside** it. Both kinds exist; the first kind is finite and shared by every action.

## 4. What breaks plain call mirroring

Found in code, not guessed:

1. **Nested calls run twice.** `InstallingPartState..ctor` calls `Case.OnChangePart`, `Slot.InstantiatePart`, `WorkStation.AddSelectable` and `CareerStatus.RemoveItemFromInventory`. Hook all five and one install spends five calls; the inner four would be repeated.
2. **"Whose workstation" is guessed from the camera.** `WorkStation.GetGetActiveWorkStation` (0xBBB480) takes the first active camera's parent workstation, else `Camera.main`'s, else that of one more local object; with no main camera it returns nothing. `Case.OnChangePart` (0x68A610) calls it, then `VirtualComputer.AppsUpdate`. On the other game that is their own monitor or nothing. `NativeProjection.WorkstationGuard` supplies it, but for edit replays only on USB slots.
3. **Part code reads the local player's mode.** `Case.PostChangePart` (0x68BF10) reads current and previous state, then `WorkingOnComputerState.IsAssembling`, then `Achievements.OnPC`. `Case.Update`, `ComponentPC.RefreshOutlines`, `ComponentPC.OnTriggerEnter`, `Fan.Update` and `Paste.Update` read the current state too.
4. **Part code changes the local player's mode.** `Slot.InstantiatePart` (0xA32260), `Slot.InstantiatePreloadedPart` (0xA360C0), `Slot.InstallPartWhenLoaded` and `ScrewPin.TogglePin` call `SetCurrentState`. Run plainly on the other game, they would pull that player out of what they are doing.
5. **Input inside animation.** `Pin.PinAnimation` `MoveNext` reads `PCBSInput`, `InputButton.IsHeld` and `smoothDeltaTime`. `DoScrewsStep` reads `InputButton.IsHeld`.
6. **Double effects.** `AddItemToInventory` (0xD18F20) has 30 direct callers and leads to `Achievements.OnInventory`; `RemoveItemFromInventory` (0xD25FB0) has 13 callers. `AddCash` (0xD18150) leads to `Achievements.OnCash`. `Case.OnPickup` (0x68B510) puts USB drives in the inventory. Career money and items are one shared pool, so each must happen once.
7. **Random and time.** `UnityEngine.Random` is used in 68 functions, `System.Random` in 29, the clock in 17. The ones that matter: `PartInstance`'s constructor, `CpuPartInstance.InitSiliconLotterCores`, job generation (`Job.GenerateSeed`, `Job.Init`, `RandomJobComputer`), `ShopSalesManager.CalculateDayPurchases`, `Checkout.OnBuy`, `OSInstallProcess`, `VirusScanApp`, `ComponentDust`. Calling them twice gives two different results. Host-runs-it must stay here.
8. **Physics.** `ComponentPC.OnTriggerEnter` (0x699F00) and the box tests behind `Slot.IsUninstallingPathBlocked` (0xA3AFA0) build blocker lists in frame order. Phase 8 already found `Slot.blockedBy` differs by path, and stopped comparing it.
9. **Deferred work.** 362 functions start coroutines; assets load over frames; `Object.Destroy` is deferred. The 0.105 USB bug was exactly this: the same native calls in a different frame order gave a different port list.
10. **Ordering.** Two actions pressed in the same moment need one order. Calls that already ran on the presser can't be un-run. The host-ordered request before the edit (`Begin`) is what prevents this, and must stay.
11. **Join in progress, loads, `/sync`.** A joining guest has no call history. Snapshots and IDs stay whatever is chosen. Anything a load rebuilds differently from a live action must be normalised (standoff screws, USB lists, blockers).
12. **Modal UI.** `MessageBox`, `ShowImmediateTutorial` and `SetCurrentState` sit inside `Checkout.OnBuy`, `Job.OnPositiveAction` and `DropCase`. They must be held back on the other game.
13. **A single object per game.** One `GameController`, one current state, one carried PC, one selected item, one `InstallPartClass.instance`. Two players' modes can't both be "current".

### Where is the line between screen and PC?

Method: classify methods by class, then look at direct calls and at direct reads of `GameController`, `WorkshopController` and `CareerStatus` statics. Folded methods were left out, and indirect effects are not counted, so read this as a map of where to look.

| Side | Touching player or career globals directly |
| --- | --- |
| Part classes (`Case`, `Slot`, `ComponentPC`, `PowerConnector`, `CableInstance`, `Pin`, `Screw`, `Motherboard`, `Water*`, `Paste`, `Fan` …) | **50 of 891** |
| Player states (`*State`) | 360 of 805 |

By class: water loop, pipe and connector 0 of 152; `Plug` 0 of 10; `Screw` 1 of 11; `Pin` 1 of 41; `PowerConnector` 4 of 55; `Slot` 7 of 130; `Case` 18 of 174. The line is real, and the leaks are few enough to list and guard one by one.

The catch: several **actions** live on the wrong side of it. The install animation, screw step and settlement are in `InstallingPartState`. Connecting a cable is in `ConnectCableState.DoConnect`. Pipe routing is in `RoutePipeState`. Delid, water blocks and case painting are whole states. For those the choice is to run the state detached (as today), or call the part-side function under it (`CreateCableAsync`, `OnChangePart` + `Plug.Unplug`).

## 5. The game's own event layer

A mirrored action has to reach these for hints, objectives and status to follow by themselves.

| Layer | Dispatch points | Fires by itself when the part function is run? |
| --- | --- | --- |
| PC status, objectives, LEDs | `Case.OnChangePart` 0x68A610 → `UpdateGameStatus` 0x690420 → `WorkStation.OnConfigChange`; also from `ConnectCables`, `CreateCableAsync`, `Motherboard.TurnOff`, `InstallingPartState.OnStateDestroy` | **Yes** |
| Job completion | `Job.UpdateCompletion` 0xE4E340, polled or on status; the host decides | Yes |
| Inventory UI | `CareerStatus.s_onInventoryUpdated` | Yes, on the game's inventory calls |
| Pins | `Pin.s_onPinChange` | Yes |
| Achievements | `Achievements.On…`; `OnPC` from `PostChangePart`, `OnInventory` from `AddPartToInventory`, `OnDelivery` from `CollectDeliveries` and `CableApp.OnBuy`, `OnJobComplete` from `CareerStatus.OnCollect` | Yes, and it must be held |
| Tutorial events, data side | `OnPickUpCase` 0x7E1D40 (from `PickUpCase`, `DropCase`), `OnDropCase` 0x7DCE00, `OnDeliveryCollected` 0x7DC900 (from `CollectDeliveries`), `OnPinToggled` 0x7E2040 (from `ScrewPin.TogglePin`), `OnPurchasePCBayItem`, `OnNextDay`, job accepted/collected/quit, `OnPositiveButtonClicked` | Only if the outer function is run, not if the result is written |
| Tutorial events, screen side | `OnEnter/OnExitWorkingOnComputerState` (0x7DE980, 0x7E0440), `OnWorkingOnComputerTickState` 0x7E3920 (from `WorkingOnComputerStateBase.Tick`), `OnEnterCablingMode`, `OnEnterUIState`, `OnEnterLookingAtMonitorState`, inventory enter, mouse enter/exit | **No.** These fire from this player's own screen only |
| Guide jobs | 21 `DispatchedOnboardingJobGeneric` subclasses, one static instance each; `GetActiveDispatch` 0x7D6F40 | **No.** Section 6 |
| Button gates | `AllowAssemblyButton`, `AllowDisassemblyButton`, `AllowCablingButton`, `AllowPipingButton`, `AllowModeToggle`, `AllowPowerButton`, `AllowExitButton`, `AllowTabletButton`; all eight call `GetActiveDispatch` | Follow the local guide job |

There is no "part installed" event for tutorials. `BaseOnboardingClass` declares `OnPartInstalled` and `OnEnterInstallingPartState`, but `JobTutorialHintUi` has no dispatcher for either, and by name no other class in the ISIL uses them. (A virtual call from generic code would not show by name.) The tutorials **poll** the PC in their work-mode tick instead. That is good for replay, since the poll sees a replayed part, and bad for guide jobs.

## 6. Case study: the stuck GPU hint

**Seen (0.105, November 30).** The host installed the GPU (edit H#110). Both games reached `NewStartOnboarding` 1/13 with the same text ("select the PCI Lock"). The host's inventory tooltip pointed at Removed Components, the guest's still at Graphics Cards. No out-of-sync, because the shared step, PC and inventory really were equal.

**Cause (static).**

- The text is drawn each tick by `NewStartOnboarding.InstallPCILock` (0x832300), which then asks `InstallPartClass.Run` (0x12FC5A0) to guide the refit.
- `Run` returns at once when that class's single static instance is already busy (`isInProgress` 0xC57D60, checked at 0x12FC6BC).
- It was busy. The guest was in work mode at step 12, so its own `InstallGPU` (0x832160) had started the job for the GPU.
- That job's loop (`MoveNext` 0x1496A30) has steps: remove blockers 1, select part 2, install part 3, finished 4, completed 5. The new step 13 never gets to run while it loops.

**Would replaying the install have fixed it? Checked separately: no.**

- In step 2 (0x1497D31) the job only calls `SelectItemFromInventoryClass.Run` and waits. It does not look at the slot.
- The selection job's item step finishes when `GameController._selectedItem` (field 0x98) is not null: compare at 0x1AF1BE8, finished written at 0x1AF1C3E. (Cables use the cable choice instead.) That field is this player's own hand.
- A remote install must not put an item in this player's hand. So no correct replay of the install can end step 2.

**One nuance.** Step 3 *does* look at the slot. It tests whether any candidate slot holds the part, by the same instance or the same ID (0x14794B0, 0x14795F0), and goes to finished (0x1497D17). A guest who had already picked the GPU would not have been stuck. It also suggests that picking an inventory item now would move the stuck job to step 3 and let it finish by itself. That is an inference and was not tried.

**What it can block.** The eight button gates ask the same stuck job, so a different tutorial could lock a button, not only misplace a pointer. 21 classes share this shape.

**What a fix needs.** End the local job when following a step. The job's finished step (0x1497465) clears the tips, restores colliders and clears the action bar, and its completion then calls `ReturnToCaller`. The game also has `DispatchedOnboardingJobGeneric.StopCoroutine` (0x1EC6740) and calls it itself in `InstallPCILock` (0x8325A2) on the branch that goes back to the GPU step. The bodies are shared generic code, so whether the interop can call or hook the exact generic instance must be checked at run time. Stopping the coroutine alone is not a full clean-up: while it runs the job switches off the desk monitor's colliders (0x1496F9B) and a screen behaviour (0x149743C), and only its finished and completed steps (0x149748F, 0x149824B) put them back. Finishing the job the game's own way is the safer choice; the nested selection job has to end first.

**Conclusion for this report.** Two kinds of state follow an action:

1. **World state** (parts, cables, power, inventory). Action replay improves this.
2. **Guide state** (what this player's screen tells them to do next). It depends on this player's mode and hand. Replay of world actions can't drive it. It needs its own rule: *when the shared step moves, cancel every guide job on this game and let this game's tutorial tick start the right one.* The game rebuilds guides from the PC each tick, so cancelling is enough in principle.

It also shows why no alarm rang. Guide state is outside every comparison, correctly, since players may stand in different places. A cheap warning is possible: log when an active guide job's target part is already installed, or when its tutorial step is older than the shared step.

**Done in 0.106 (not run in game).** Step 0 of the migration: `NativeOnboarding.Guides` ends the running guides through their FINISHED state before this game follows a step. It reads the guide objects by native field, so the shared generic bodies are not called or hooked.

## 7. Options

| | (a) Send every function call | (b) Replay each player action | (c) Today, extended |
| --- | --- | --- | --- |
| Hooks | ~28,000 bodies | ~80–100 actions, most already hooked | Today's, plus one fix per missing effect |
| Order, conflicts | Calls already ran; can't be refused | Host orders the request first, as now | As now |
| Nested/double effects | Constant | Held by one context around the action | Only what is written |
| Looks | Would be the same if it worked | Same game animation, can be live | Varies by system |
| Missed side effects | Few | Few, mostly around the call | The main source of today's bugs |
| Different games drift | No check possible | Host capture and comparison stay | Same |
| Guide/hint state | Pulls the other player's screen about | Separate rule (section 6) | Separate rule |
| Two players on one PC | Not possible | Possible later, by part instead of by PC | Hard for diffs of a whole PC |
| Verdict | **Not feasible** | **Recommended** | Fallback per system |

### Shape of (b)

1. **Action record.** `{action, actor, PC, targets by shared ID, item ID, small values, seed or outcome}`. One record per player gesture.
2. **Request first.** The host orders and claims, as command 9 does now.
3. **Run on the actor** exactly as the game does. Nothing nested is captured.
4. **Run on the other game** inside one `RemoteAction` context. It replaces the guards that are scattered today, and it must last across frames, not only one call:
   - workstation, camera and bench of the target PC;
   - current/previous state as seen by this action (swapped only during a synchronous call);
   - input reads false;
   - `SetCurrentState`, `GoToPreviousState`, message boxes, cards, autosave and achievements held;
   - inventory and cash calls held or bound to the shared item;
   - cable and pipe choices of the actor;
   - coroutines the action starts are wrapped, so each later step re-enters the context.
5. **Progress** for long actions (screws, orientation, pipe nodes) so the replay can run live.
6. **Verify.** The host's capture settles the edit; the other game compares; `PcRepair` fixes a mismatch. This is today's code and is the safety net that makes (b) safe to ship in pieces.
7. **Guide rule** from section 6, outside the context.

### Feasibility by system

| System | Verdict | Why |
| --- | --- | --- |
| Latches, panels, direct removal | **Clean** | Already replayed; move to the shared context |
| Unplug, case power, PSU switch, peripherals, lights, decor | **Clean** | Part-side functions, few leaks |
| Coolant fill and drain | **Clean, promising** | `WaterLoopController` touches no per-player globals directly. Only `OnChangePart`'s workstation. Today it reloads the whole PC |
| Install, removal with cables | **Needs shim** | Works today. Remaining: adapter second state, workstation for every slot type, light layers, live timing in Career |
| Connect cable, auto-connect | **Needs shim** | `CreateCableAsync` is part-side; the choice must travel. `AutoConnect` calls into the work state |
| Hand screws | **Needs shim + progress** | `Screw.Tighten(float, bool)` is nearly clean, so per-screw progress can be streamed. Generated bracket and standoff screws have no stable identity (0.48, 0.72) |
| Pipe routing | **Keep result** (looks: later) | Interactive node editing; the finished record is the right unit |
| Paste, vacuum, spray, delid, water block tables, stickers | **Keep result** | Per-frame mouse and GPU masks |
| BIOS, desktop, programs | **Keep as is** | Already action-level input, with host records for random content |
| Carry, store, deliver | **Needs shim** | One carried PC per game. Keep the record move; add the data-side tutorial events (`OnPickUpCase`, `OnDropCase`, `OnDeliveryCollected`) |
| Shop, jobs, cash, day | **Keep host-runs-it** | Random, time and money must happen once |
| Simulation failures | **Keep host-decides** | Phase 7 |
| Tutorials, guide | **Own layer** | Section 6 |

### What stays and what goes

- **Stays:** the session, `WorldSync` order and snapshots, IDs and registry, activity claims, saves, joining, `PcRepair`, host-run Career, desktop input, all captures and comparisons.
- **Grows into the shared context:** `NativeProjection`, the guards in `NativeEditReplay` and `NativeCaseAccess`, `NativeAchievements`, `NativeActivity`.
- **Shrinks or goes, after proof:** parts of `NativeComponentEdits.Wiring` (665 lines), `NativeComponentEdits.Water` (279; fill and drain only), and the leftover-cleaning code in `NativeOnboarding` (516) once the guide rule works. The result writers in `.Clean` and `.Paste` stay.
- Not a rewrite of the mod. The build and wiring code involved is about 3,500 of its lines.

### Migration order

Sizes are rough: S is a day or less of work, M several days, L more than a week, each plus game testing.

| Step | Work | Size |
| --- | --- | --- |
| 0 | Guide rule: end stale guide jobs when the shared step moves, and log a stale guide. Fixes the reported bug without waiting for anything else | S |
| 1 | `RemoteAction` context with the leak list from section 4; move latches and panels onto it, no behaviour change | M |
| 2 | Install and removal onto it: workstation for every slot type, adapters as a real second action, light layers | M |
| 3 | Career live replay: stream screw progress, so the other player sees the work as it happens | M–L |
| 4 | Unplug, connect, auto-connect as actions; keep the wiring diff as the check | M |
| 5 | Coolant fill/drain as actions; no PC reload | M |
| 6 | Carry/deliver tutorial events; `RunStepEnd` for every data-side event | M |
| 7 | Claims by slot and screw instead of by PC (two players on one PC) | L, own phase |

Each step can ship alone and fall back to the result writer when a replay fails.

### Two players on one PC

(b) is the option that leads there. A diff of "the whole PC before and after" can't tell two people's changes apart; an action record can. Detached install states already run beside the local one. What would still be needed, and is **not** solved by (b):

- claims per slot, cable and screw, with the game's blockers checked by the host at the time of each action;
- settling when the PC is never quiet (today the host waits until nothing moves on it);
- `InstallingPartState.OnStateDestroy` (0xADA6D0) calling `Case.ConnectCables`, `RebuildSlots` and `DisableInvalidGpuSlots` for the **whole** case while the other player is mid-edit. This is the biggest unknown;
- physics blockers, which depend on frame order.

### Risks

- A held native state that expects to be current in a place nobody has read yet. Virtual, interface and delegate calls are not in the script's graph.
- Context that outlives one call is new. A coroutine step that escapes it runs as the local player and can take an item or open a menu.
- Live replay during the local player's own edit on the same PC is not covered.
- Game updates move every address. Hooks by name survive; folding and inlining may change.
- Dropping a result writer too early. Keep both until the comparison stays clean through the owner's tests.

## 8. What a prototype should prove first

Small, behind a switch, in this order:

1. **Coolant fill** as an action instead of a PC reload. Short, part-side, easy to see. Proves the context across a coroutine (`FillLoop` `MoveNext` 0xB82F80) and that the host capture equals the replay.
2. **GPU install with adapter in Career, live.** Proves the second state, the workstation, hand-screw progress, and that the guest can be at a monitor, in the inventory, in work mode on another PC, or walking, with no jump, menu, sound or lost selection.
3. **Guide check.** Repeat the reported case with the guest in work mode and the inventory closed, then open on another category. Both hints must name the next step.

Pass: equal host captures, no repair, no achievements on the wrong game, inventory and cash change once, nothing on the watching player's screen changes except the PC. Run each with the host acting, then the guest.

## 9. Questions for the owner

1. **Guide pointers.** When one player does a step, should the other player's hint jump to the next step at once (as the text does now), or may each player see their own hint?
2. **Live or after?** In Career the other player sees an install only when it is finished (your November 10 choice). Should live screws come back once they can be followed one by one?
3. **How close must it look?** Is "same animation, small delay, screws in the right order" enough, or should hand movement and the held part be visible too? The second needs new work on the player model.
4. **If a replay fails** on one game, keep today's behaviour (reload that PC, with a notice), or write the result silently first?
5. **Order.** Start with step 0 only, then the coolant prototype? Or go straight to install in Career, which is more visible and riskier?
6. **Two players on one PC.** Plan steps 1 to 5 for it from the start (claims per slot), or keep whole-PC claims until the replay is proven?

## Limits of this research

- Static reading only. The call graph sees direct calls and jumps; virtual, interface, delegate, generic and inlined calls and most static fields are missing. A missing edge proves nothing.
- "50 of 891" depends on the class list above and on three static classes found by address. Treat it as an estimate of how many guards are needed.
- The table of actions was built from the states, long presses, prompts and existing hooks. Uncommon tools, showcase jobs, the tablet, photo mode and DLC screens were not traced one by one.
- The claim that cancelling a guide job is enough for the game to start the right one is read from `InstallPCILock` only. The other 20 job classes were counted, not traced.
- The estimates of 80–100 actions and of work sizes are judgement, not measurement.
