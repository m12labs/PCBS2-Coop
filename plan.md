# PCBS2 Co-op implementation plan

Initial roadmap: October 25, 2026. Free Build gameplay acceptance is complete for the supported scope. Career planning starts with phase 15.

Implementation status belongs in [docs/sync-progress.md](docs/sync-progress.md). Source evidence and unresolved behavior belong in [docs/audit](docs/audit/README.md). This plan owns phase order, accepted scope decisions, focused work plans and phase completion records.

## Current position

- The [four-player architecture plan](docs/four-player-plan.md) records the December 3, 2026 decisions for shared screw work, per-guest admission and repair, and the save-format cutoff. The current build still supports two players.
- Broad static audit completed; asset/runtime verification and individual native-path gaps remain recorded in the audit.
- Two players share the supported Free Build workshop over LAN/direct IP or Epic (Steam was removed in 0.121). In 0.57, the automatic PSU splitter passed live and after cold Continue and guest admission, closing all 90 applicable gameplay checks. One Delidding table case is inapplicable. [Sync tracker](docs/sync-progress.md) · [Gameplay checklist](docs/needs_testing.md)
- The gameplay pass covers standard building, cabling and power, tuning, save/rejoin, specialist tools, water cooling, customization and the workshop. The remaining Free Build work belongs to phases 13 and 14.
- Phase 13 tracks remote presentation and remains open. The owner skipped phase 14 for now and moved Career planning ahead of Free Build release acceptance.
- The player-model stage is complete. The owner confirmed Mannequiny and its activity poses in PCBS2 co-op. [Player model](docs/playermodel.md)

## Required workflow for every phase

1. **Audit the phase when it starts.** Read applicable `AGENTS.md`, check Git status, inspect the current implementation and the phase's relevant audit factors. Re-check native mutation/callback/save paths and the exact game/content build. Inspect the scene/prefab/animation/screen assets needed for that phase; obtain missing evidence or name the resulting gap. The earlier broad audit is a starting point, not a substitute for this focused audit.
2. **Record the focused audit** in `docs/audit/phase-N.md`, using the actual number, for example `docs/audit/phase-1.md`. Record source/native/runtime evidence separately, affected factor IDs, dependencies, state/event/derived/local boundaries, identity and conflict risks, persistence/rejoin consequences, owner decisions and concrete acceptance cases. Ask about newly uncovered product choices before implementing dependent behavior; continue independent investigation while waiting.
3. **Then expand only that phase** in this file into focused tasks: phase 1 gets **1a, 1b, 1c…**; phase 2 gets **2a, 2b, 2c…**, and so on. Determine their content and order from the focused audit. The initial numbered roadmap deliberately does not pre-author those detailed tasks.
4. **Give every focused task** an outcome, affected audit IDs, dependencies, concrete scope, relevant files/native entry points supported by evidence, validation cases and a checkable completion condition. Include the snapshot/save/rejoin and concurrent-action consequences of every new shared fact. Resolve relevant pending decisions before dependent code.
5. **Implement and verify in substep order.** Keep Unity/IL2CPP calls on the main thread. Run checks appropriate to the change, including logical state and visible results on both peers where applicable. Record what ran and what did not. Use owned test instances/disposable test saves; preserve the owner's processes and solo saves. Build against real generated interop. A build can deploy to the game, so choose deployment deliberately.
6. **Close each focused task with evidence.** Update its status, audit findings and the relevant sync-progress checkmarks. A completed audit, a written task or a passing network-only test does not prove a feature works in the game. If only part is implemented, mark the feature partially synced and describe the remaining gap.
7. **Close the parent phase only when its exit criteria pass.** Record completed substeps, test evidence, open limitations and the next phase. A phase with missing required runtime evidence remains in validation. Carry an item forward only with an explicit destination and reason; changes to product scope or priorities go to the owner. Then repeat the focused audit and subplanning workflow for the next phase.

Phase and task IDs stay stable. Append new substeps instead of renumbering completed work. If an audit discovers a missing prerequisite, document the dependency and adjust the active phase before implementation. Advance through phases in order; do not silently start a later feature while its prerequisite remains incomplete.

## Owner decisions

The owner confirmed these choices on October 25, 2026. Use this table as the current scope authority when older audit reports describe these questions as pending.

| Decision | Accepted behavior | Affected phases |
| --- | --- | --- |
| Initial players/workshop | Two players; current default Free Build workshop first. Other supported workshops follow after the baseline works. | 1–3, 12, 14 |
| World, saves, inventory and career | One shared co-op world; host owns co-op saves; shared inventory and later shared money/jobs/progression; solo saves remain separate. | 1–3, 8, 15–18 |
| Simultaneous PC work | Both players may work on different parts of the same PC. Block conflicting edits and pickup/store/sell or other movement of an actively used PC. Avoid a blanket one-player-per-PC lock. | 3–5, 9–11 |
| Computer desktop/input | Same visible desktop/apps for both players; both may provide input simultaneously. Consistent mutation ordering must preserve this capability rather than introduce one exclusive controller. | 6–7, 13 |
| Tablets | A personal tablet per player; show its physical screen/activity remotely. Each player's input/camera remains their own; tablet commands affecting shared PCs/world still mutate that shared model. | 6, 12–13 |
| Pause and travel | During a co-op session the game runs in the background and nobody's pause menu (host or guest) freezes the shared world; sync keeps going (owner, October 25, 2026, replacing "host pause freezes both"). Guest menu remains personal; host controls load/workshop/day changes. | 2, 7–8, 12, 17 |
| Host departure/recovery | Host departure ends the session and returns the guest to the menu. Support host-save resume and full guest rejoin into the current world. Host migration is outside this roadmap. | 2, 8, 14, 18 |
| Presentation parity | Target all shared-world details, including ambient/music phases. Detailed avatars follow core Free Build functionality. Personal output volume does not change shared track/playhead/effect inputs. | 7, 11–14 |
| Player collision | Players pass through each other; preserve world/interaction validation without introducing player-body blocking. | 3, 13–14 |
| Absent PC carrier | If a guest disconnects while carrying a PC, or a co-op save loads without that PC's carrier, move the same PC and its contents into shared cupboard storage. Do not reserve it for rejoin. Owner answered during the phase 3 audit, October 25, 2026. | 3, 8, 14 |
| Custom content | Automatically transfer required custom wallpapers, GIFs, themes and imported-PC content within the co-op session; local paths alone are not content identity. | 6, 11–14, 18 |
| Personal preferences | Volume/mute, graphics/detail, language, keybindings and personal camera/input preferences remain local. Their values must not change shared simulation or event outcomes. | 2, 6–7, 12–14 |
| Avatar asset preference | Prefer a suitable existing game character if the audit finds one. The owner selected GDQuest's Mannequiny after reviewing the fallback options. | 13 |

### Career decisions confirmed November 8, 2026

| Decision | Accepted behavior | Affected phases |
| --- | --- | --- |
| First supported Career | Fresh standard Career in the native starting workshop, with Continue and exact Load for its co-op saves. Include its native shop renovation as a host-controlled transition. Scope New Game Plus, solo-save imports and other workshops separately. | 15, 17–18 |
| Co-op menu | Host Career and Host Free Build rows each have New Game, Continue and Load Game. One Join a Friend serves either mode. Both rows fit alongside Options and Back. | 15 |
| Shared transactions | Either player can accept jobs, collect rewards and buy or sell from the shared wallet after host validation. Each shop's cart is shared and checkout validates the cart and quote shown to the buyer. | 16–17 |
| Day and departure | Only the host advances the day and accepted actions must settle first. A package or physical note whose carrier leaves goes to shared staging or storage with the same contents and job link. | 16–18 |
| Onboarding and inbox | Either player can complete required onboarding steps. Prompts and input stay local and the host controls skips and travel. Saved inbox flags, tags and notes are shared. Selection, scroll and focus stay local. | 17 |
| Account effects | Steam achievements and external uploads belong to the account performing the action. Replication never writes to the other player's account. | 17–18 |
| Menu availability during development | Host Career is visible in the co-op menu while phases 15–17 are built, with no extra toggle or label. The mod is unreleased and only the owner uses it. | 15 |
| Career names | New Game uses the same name box as Free Build, defaulting to "Co-op Career N", with a per-career autosave. | 15 |
| Career saves | Native Career autosaves (`AutoSave`, `AutoSaveNGP`, onboarding/manifest steps, Exit) are skipped on both games. The host saves on the co-op interval, Exit, the Save screen and `/sync`, plus once after each finished day once accepted work has settled. The guest never saves. | 15, 17 |
| Career actions before phases 16 and 17 | The host may shop, take and collect jobs and end the day; the guest receives the results (cash, parts, XP, ledger). The guest is refused those actions with a notice until their phase shares them. Building and tools work for both. | 15c, 16, 17 |
| Guest catch-up after End Day | Until phase 17 shares the day, the host saves once its day has finished and the guest then reloads the host world (the host keeps playing). Job lists may look stale on the guest during a day. | 15c, 17 |
| Career mismatches | The host wins quietly: the guest takes the host values and logs the difference. Owned parts that cannot be matched show the out-of-sync marker so `/sync` can repair. | 15c |
| Phase 16 checkout | The host's game places every order. The guest's Buy sends the cart lines and total it showed; the host checks price, stock and cash, runs the game's checkout and shares the result, and the guest's screen then confirms. | 16 |
| Phase 16 packages | Packages are fully shared in 16c (fill, carry, place, open, same contents and job link), which removes the hosting refusal. A package whose carrier leaves goes back to a workshop bench. | 16 |
| Phase 16 shop sales | Either player may put a PC up for sale and set its price; both games show the same price. Sales settle at the host's day end. | 16 |
| Phase 16 job notes | Physical job notes are shared in 16c with packages: the same notes on benches and packages, shared pick-up, carry and drop, and notes the host's job actions create. This removes the note and package hosting refusals, which otherwise block a Career once its first job is accepted. | 16–17 |
| Phase 16 package recovery | A package whose carrier leaves goes to a free workshop bench. With no free bench, its parts return to the shared inventory and its note goes to a free note slot. | 16 |
| Phase 16 calendar | The guest's calendar is not shared during a day until phase 17; it catches up at each day-end reload. | 16–17 |
| Phase 16 game-made PCs | The host takes on every PC its game creates by itself (a PC Bay purchase into storage, customer job PCs arriving in the morning, onboarding PCs), and the same PC appears on the guest. Without this, the host's saves and the guest's day-end reload fail once such a PC exists. | 16–17 |
| Phase 16 shares | Either player buys shares from the shared wallet; the host's game buys. | 16 |
| Phase 16 delivery | One version per step: 0.60 carts, checkout, part selling and the Cable app (16b); 0.61 deliveries and packages (16c); 0.62 PC Bay and shop sales (16d). Stop after each for review. Code and model tests only, like phase 15. | 16 |
| Phase 17 delivery | One version per step: 0.63 jobs plus the live inbox, job lists and calendar for the guest (17b; job offers are inbox e-mails); 0.64 objectives and cleaning (17c); 0.65 End Day and the shop renovation (17d); 0.66 e-mail flags and tags, notes, onboarding and account effects (17e). Stop after each for review. Code and model tests only. Owner, November 9, 2026. | 17 |
| Phase 17 day change | The guest keeps getting the new day by reloading the host's world after the host's day ends (the 0.59 hand-off). Phase 17d adds the settle gate, the ready check and the renovation, not a live day projection. | 17 |
| Phase 17 End Day ready check | The day ends only when both players are ready. The guest's End Day or Skip Work marks it ready and tells the host. The host's End Day waits, with a notice naming who it waits for, until the guest is ready. | 17 |
| Phase 17 cleaning | Shared as a result, like thermal paste: the PC is reserved while one player vacuums, and the other game updates that PC's dust when the tool is put away. | 17 |
| Phase 17 objective checks | Each game keeps checking a job's objectives itself (instant ticks and sounds). The host's result decides; the guest's Collect waits with a notice while the host's game doesn't show the job finished. Owner, November 9, 2026. | 17 |
| Phase 17 cleaning in Free Build | Shared cleaning works in Free Build and Career; the 0.22 Free Build refusal is removed. Owner, November 9, 2026. | 17 |
| Phase 17 ready mark | Client stays ready until it starts something new (an edit, a moved PC or package, a table, decorating, a purchase, a job or e-mail action), leaves or rejoins; it then presses End Day again. The host's End Day is refused while Client isn't ready; the host presses again once told Client is ready. Owner, November 10, 2026. | 17 |
| Phase 18 order and old saves | Phase 18 starts with a code sweep (18a, 0.67) of fault model tests, factor outcomes and fixes, with no game launch; the in-game sweep (18b) follows with the owner. The mod is unreleased, so older co-op save formats get no new checks; compatibility matters from now on. Owner, November 10, 2026. | 18 |
| Phase 17 tutorials and achievements | Both players go through the tutorials together: whoever completes a step, it counts for both. E-mail read marks are shared. Business milestones (cash, level, star rating, jobs completed) count on both accounts; action achievements go to the player who did it. Owner, November 10, 2026. | 17 |
| Phase 17 renovation and bills | Either player may accept the shop renovation e-mail or pay a bill. Client's click is sent to the host, whose game runs the e-mail's own button once. The renovation itself runs on the host at the day end. Owner, November 10, 2026. | 17 |
| Phase 15 testing | Code and model tests only. Runtime-only questions are recorded as checks for the gameplay sweep after phase 17. | 15 |

Any UI placement or flow not settled by these answers remains a phase-start question under the repository's working rules.

### Existing player/NPC model evidence

The workshop hierarchy identifies the player as a controller with a first-person camera. The base asset and Addressables audit found a tablet rig and rigged PC parts. The owner selected the rigged Mannequiny fallback from the documented alternatives. [Game asset audit](docs/playermodel.md#1-audit-what-the-game-already-has) · [Model research](docs/research/phase-13-avatar-model.md)

## Numbered implementation phases

Order follows data integrity and dependencies first, usable standard Free Build next, specialist building/presentation next, then career. Save/load, late join and concurrency are obligations of each phase that adds state; their dedicated phases consolidate the earlier work rather than postpone those obligations.

### 1. Synchronization foundations and focused evidence

**Purpose:** establish the rules and identity needed for any shared-world operation.

**Scope:** audit existing transport and native load/mutation paths; apply the accepted owner decisions; define compatible game/mod/content identity, player/world/object/operation identity, world generations/revisions, command validation, ordering, reliable mutations, duplicate handling and main-thread application for two players. Distinguish per-player activity from global single-player controller fields. Establish useful diagnostics and a repeatable controlled test setup. Obtain the asset evidence needed by the next phase rather than requiring every asset in the game to be reconstructed upfront.

**Exit:** contracts and evidence are documented; the chosen message/identity foundations pass meaningful tests for stale/duplicate/invalid requests and world reset boundaries; the existing capsule/session path still works. Required evidence gaps and their phase owners are explicit.

**Audit starting points:** session/consistency register; player/workshop singleton-state risks; source/build coverage ledger.

**Status: Complete.** Focused audit: [docs/audit/phase-1.md](docs/audit/phase-1.md). Owner decisions for this phase (October 25, 2026): the host orders all world changes; the guest waits for the host's confirmation; a different mod/protocol/game build is refused while DLC or part catalog differences only warn; players stay labelled Host/Client with a hidden install ID.

#### 1a. Focused audit and owner decisions

- **Status:** Complete.
- **Outcome and audit IDs:** phase evidence and contracts recorded; SS-002–SS-041 subset, PW-001–003/015, CP-024/025/028 (see the audit's factor table).
- **Dependencies and decisions:** the four phase 1 owner answers above.
- **Scope and evidence:** transport source; native `StartNewGame`, `ResetFreebuild`, pause, `SaveLoadSystem` statics; identity declarations (`PartInstance`, `ComputerSave`, `BenchSlot`); `boot.config`.
- **Work:** audit document; questions asked before any dependent code.
- **Acceptance:** every phase 1 factor has a disposition or named owner phase.
- **Completion evidence:** [phase-1.md](docs/audit/phase-1.md).

#### 1b. Join handshake and compatibility

- **Status:** Complete (loopback + one local two-instance run).
- **Outcome and audit IDs:** each peer sends `PeerIdentity` (install ID, mod, protocol, game version + build GUID, DLC list, part catalog hash/count); incompatible joins are refused with a readable reason, warnings are shown on the in-game status line. SS-002, SS-003, SS-004, SS-012, CP-028.
- **Dependencies and decisions:** mismatch policy decision.
- **Scope and evidence:** [Compatibility.cs](src/PCBS2Coop.Network/Compatibility.cs), [CoopSession.cs](src/PCBS2Coop.Network/CoopSession.cs), [GameInfo.cs](src/PCBS2Coop.Plugin/GameInfo.cs). Build GUID from `PCBS2_Data/boot.config`; DLC from `DlcManagerAssetBundles.Instance.LoadedDlcs`; catalog from `PartsDatabase.s_instance.m_parts`.
- **Work:** handshake in the connect request, `Welcome` from host, guest double-checks; install ID in BepInEx config.
- **Acceptance:** identical installs join without warnings; different build refused with reason on the guest; DLC difference joins with warnings on both; third player refused with reason.
- **Completion evidence:** network suite (90/90) and run R1. Different-build and DLC cases only in loopback (no second install available).

#### 1c. Host-ordered change pipeline

- **Status:** Complete (fault-tested in memory and over loopback; exercised in game with diagnostic markers).
- **Outcome and audit IDs:** `WorldSync`: operation IDs, host validation, revisions per world generation, reliable ordered delivery, duplicate/out-of-order handling with remembered outcomes, stale generation refusal/drop, gap and change-hash divergence detection, size limits. SS-011, SS-016, SS-018, SS-020, SS-021, SS-025 (partial), SS-038, SS-039 (partial), SS-041.
- **Dependencies and decisions:** host decides; wait for host OK.
- **Scope and evidence:** [WorldSync.cs](src/PCBS2Coop.Network/WorldSync.cs), [Protocol.cs](src/PCBS2Coop.Network/Protocol.cs).
- **Work:** pipeline, message types `Welcome`/`WorldReset`/`Command`/`Mutation`/`CommandResult`, diagnostic marker command.
- **Acceptance:** concurrent requests apply in one order on both peers; invalid/unknown/oversize/truncated/duplicate/stale requests change nothing and report once; lost or corrupted changes are detected.
- **Completion evidence:** network suite; run R1 (identical revision 10 and hash on both peers, invalid marker refused).

#### 1d. Object and player identity primitives

- **Status:** Complete (unit-tested; no game objects bound yet by design).
- **Outcome and audit IDs:** `PlayerId`, `ActorSlot`, `OperationId`, `NetObjectId`, `NetObjectIdAllocator`, `NetObjectRegistry<T>` with tombstones. SS-012, SS-013, SS-014, SS-024 (foundation).
- **Dependencies and decisions:** none beyond 1a.
- **Scope and evidence:** [Identity.cs](src/PCBS2Coop.Network/Identity.cs), [ObjectRegistry.cs](src/PCBS2Coop.Network/ObjectRegistry.cs). Game data has no instance IDs for parts/PCs/benches (audit).
- **Work:** types and registry. Binding PCs/parts/benches is phase 3/4; the allocator's next value must be saved with co-op worlds (phase 2/8).
- **Acceptance:** IDs never reused; deleted IDs resolve as retired; world reset clears.
- **Completion evidence:** network suite.

#### 1e. Plugin integration on the main thread

- **Status:** Complete.
- **Outcome and audit IDs:** session/world wired into `CoopController`; host starts a generation on entering the workshop (provisional until phase 2); position validation; out-of-sync and compatibility warnings on the status line; dialog waits for the full handshake. SS-011, SS-027, SS-038, SS-040.
- **Dependencies and decisions:** 1b–1d.
- **Scope and evidence:** [CoopController.cs](src/PCBS2Coop.Plugin/CoopController.cs), [CoopRunner.cs](src/PCBS2Coop.Plugin/CoopRunner.cs), [WorldHandlers.cs](src/PCBS2Coop.Plugin/WorldHandlers.cs), [MultiplayerMenu.cs](src/PCBS2Coop.Plugin/MultiplayerMenu.cs).
- **Work:** as above. Contract: `Apply` makes only the change; remote activity is never written into `GameController`/`WorkshopController` singleton fields.
- **Acceptance:** plugin builds against real interop; existing Host/Join/capsule flow unchanged.
- **Completion evidence:** Release build; run R1.

#### 1f. Diagnostics and controlled test setup

- **Status:** Complete.
- **Outcome and audit IDs:** self test isolates saves in a disposable folder and only auto-accepts overwrite prompts there; exchanges markers and logs a comparable world summary; census (self test, or F3 in the diagnostics plugin's F1 panel) records identity, save paths, load/pause flags, bench slots and scene roots. SS-040; test-safety finding on the shared `Saves` folder.
- **Dependencies and decisions:** working rule 5 (owner's saves untouched).
- **Scope and evidence:** [AutoTest.cs](src/PCBS2Coop.Diagnostics/AutoTest.cs), [Diagnostics.cs](src/PCBS2Coop.Diagnostics/Diagnostics.cs).
- **Work:** as above.
- **Acceptance:** owner's save files unchanged by a self-test run; both peers log the same world summary.
- **Completion evidence:** run R1 (save hashes identical; census files written).

#### 1g. Phase validation

- **Status:** Complete.
- **Outcome and audit IDs:** exit criteria checked with recorded evidence.
- **Acceptance:** network suite passes; two-instance run passes on both peers; capsule visible to the other player; owner saves untouched.
- **Completion evidence:** network suite 90/90; runs R1 and R2 passed on both peers with identical world summaries; owner saves unchanged. Closed October 25, 2026 when the owner approved moving to phase 2. Carried forward: the visual check that the capsule renders (R2 logs show it spawned 1.3–2.7 m away but just outside the screenshot frame) moves to phase 2's first in-game run, which aims the camera at it; a two-machine run stays recommended and is owned by phase 2 validation. Next phase: phase 2.

### 2. One shared Free Build session and world lifecycle

**Purpose:** place players into the same logical Free Build world safely.

**Scope:** implement a shared host-owned default Free Build world with the accepted new/load/join flow, initial baseline, scene and async-content readiness, independent cameras/input, world generation changes, host pause, personal guest menus, host departure and failed-load recovery. Establish host-owned co-op saves isolated from solo saves before any shared-world write. Preserve supported baseline PC data while later phases add live mutations; unsupported state must be reported explicitly. Do not mistake launching two new local Free Builds for sharing one world.

**Exit:** both peers load the selected baseline and agree on world identity/readiness; one player's UI does not seize the other's controls; stale-world traffic is rejected; failed admission or departure leaves usable menus/worlds according to policy; solo saves are preserved.

**Audit starting points:** SS lifecycle/readiness/snapshots; PW scenes/doors/state; CP mode/save boundaries.

**Status: Complete.** Focused audit: [docs/audit/phase-2.md](docs/audit/phase-2.md). Owner decisions for this phase (October 25, 2026): drop-in join at any time with a copy of the host's current world; one co-op Free Build world (new or continue) in `Saves\Coop`; the guest keeps a separate joined copy; Host dialog gets New world / Continue; no shared pause during a session; guest menu personal.

#### 2a. Focused audit and owner decisions

- **Status:** Complete.
- **Outcome and audit IDs:** native save/load/new/continue/exit/pause paths and readiness signals established; decisions recorded. SS-006–SS-011, SS-022, SS-025–SS-026, SS-029, SS-032, SS-034–SS-035, SS-038–SS-039, SS-042, CP-001, CP-022, CP-024, CP-026, CP-055–CP-059, PW-003, PW-012, PW-031–PW-032.
- **Completion evidence:** [phase-2 audit](docs/audit/phase-2.md); probe run P1 (owner saves unchanged).

#### 2b. Co-op save folders

- **Status:** Complete.
- **Outcome and audit IDs:** co-op worlds never touch solo saves (SS-032, CP-022, CP-024, CP-059).
- **Dependencies and decisions:** `Saves\Coop`; guest copy in `Saves\Coop\Joined`.
- **Scope and evidence:** `SaveLoadSystem.s_saveDir` redirect (R: P1), shipped default build copy (N: PlayFree lambdas).
- **Work:** `CoopSaves` folder manager (host, guest session, joined copy, transfer); restore only on the main menu; default build copy; detect an existing co-op world.
- **Acceptance:** solo `Saves` files byte-identical after host and guest sessions; new co-op world has the default PCs.
- **Completion evidence:** `CoopSaves` ([CoopSaves.cs](src/PCBS2Coop.Plugin/CoopSaves.cs)); default build copied once; restore only on the main menu. S1–S3: owner `Saves` hashes unchanged; each instance wrote only inside its `Coop` folder; new co-op world has the default PCs (2 cases).

#### 2c. Snapshot transfer and admission (network layer)

- **Status:** Complete.
- **Outcome and audit IDs:** a guest enters the world only from a host snapshot; changes around the snapshot apply exactly once (SS-022, SS-038, SS-039, SS-041).
- **Work:** new messages (snapshot mark, file header, chunks, abort, guest status); bounded and hashed transfer; guest hold-and-replay of world messages after the mark; mod-state providers in the snapshot; host learns when the guest is in the world; host departure reason.
- **Acceptance:** network tests: late join with earlier changes, changes during transfer, corrupt/oversized/misnamed/out-of-order chunks, disconnect mid-transfer, rejoin, copy transfer.
- **Completion evidence:** [WorldTransfer.cs](src/PCBS2Coop.Network/WorldTransfer.cs), admission in `WorldSync`/`CoopSession`. Network suite 142/142 (all listed cases).

#### 2d. Host world: New world / Continue, snapshot capture, guest copy updates

- **Status:** Complete.
- **Outcome and audit IDs:** host picks the co-op world in the Host dialog; snapshots taken on demand; host saves sent to the guest as copies (SS-009, CP-026, CP-056).
- **Work:** dialog buttons and confirm; `CoopSaves` host mode; generation on world ready; snapshot via `CreateSaveGame` into the transfer folder with save-name restore; Harmony hook on `CreateSaveGame` for copies; wait while carrying.
- **Acceptance:** New/Continue load the co-op world; snapshot doesn't change the host's save name; host save updates the guest copy.
- **Completion evidence:** Host dialog New world / Continue with confirm; generation on world ready; snapshot via `CreateSaveGame` into `Coop/Transfer` with save name restored; [GamePatches.cs](src/PCBS2Coop.Plugin/GamePatches.cs) save hook (fires for native calls). S3: Continue enabled only after a co-op save and loads it; host save copied to the guest.

#### 2e. Guest world: receive, load, ready, hold/replay

- **Status:** Complete.
- **Outcome and audit IDs:** guest loads the host's world through `ContinueFreeBuild` from its session folder and reports ready (SS-010, SS-011, PW-032).
- **Work:** join dialog progress; write file after the hash check; readiness signal; complete admission; timeouts; status line.
- **Acceptance:** both peers' census match after admission; guest summary matches host summary.
- **Completion evidence:** [WorldReadiness.cs](src/PCBS2Coop.Plugin/WorldReadiness.cs); guest loads via `ContinueFreeBuild` from its session folder; join dialog progress. S1/S3: identical summaries; S3 held 1 change during the load; shared census identical.

#### 2f. Departure and failure recovery

- **Status:** Complete.
- **Outcome and audit IDs:** SS-007, SS-025, SS-042, PW-003.
- **Work:** host ends the session with a reason on menu/quit; guest returns to the menu and sees the reason; guest leaving keeps the host playing; failed transfer/load returns the guest to a usable menu; save folder restored on the menu.
- **Acceptance:** host to menu → guest at menu with reason; guest to menu → host keeps world and accepts a rejoin.
- **Completion evidence:** Host leaving → guest on the menu with "The host ended the session." (S1–S3); guest leaving → host keeps hosting (S3 round 2); load failure reason reaches the host (loopback); save folder restored on the menu for both. In-game load failure/timeout exercised only through the network layer.

#### 2g. Background and pause rule

- **Status:** Complete.
- **Outcome and audit IDs:** no shared pause; sync never stops (SS-029). `Application.runInBackground` is already True (R: P1); the mod keeps it on during a session.
- **Acceptance:** host pause during the self test: markers and positions still flow both ways.
- **Completion evidence:** `runInBackground` held on during a session; S3: 50 positions and all markers during a 3 s host pause.

#### 2h. Phase validation

- **Status:** Complete.
- **Acceptance:** network suite passes; two-instance run: late join, changes during transfer, host save → guest copy, host pause, departure; capsule visible in a screenshot (carried from 1g); owner saves untouched.
- **Completion evidence:** Network suite 142/142; runs S1–S3 passed on both peers; capsule visible in both S3 screenshots (closes the 1g carry-over); owner saves unchanged. Two-machine run remains recommended (phase 14 or the owner's own test). Next phase: 3, starting with its focused audit.

### 3. PCs, inventory, carrying and benches

**Purpose:** make shared objects and their locations reliable before component editing.

**Scope:** PC/case/part instance identity, shared inventory/provenance, spawn/delete, bench and storage occupancy, pickup/carry/drop/store/retrieve, packages and physical note associations where used in Free Build, peripherals/workstation binding and per-player operation ownership. Allow different-part work on one PC, block conflicting edits and movement/storage/sale of an actively used PC, and keep players physically pass-through.

**Exit:** transfers produce one logical instance in one location; contested actions neither duplicate nor lose items; independent benches remain independent; current locations and associations restore correctly through baseline sync and disconnect cleanup.

**Audit starting points:** PW carrying/benches/storage; HW identity/topology; CP inventory/StoredPC records.

**Status: Complete — 3a–3h, October 26, 2026.** Findings and evidence: [docs/audit/phase-3.md](docs/audit/phase-3.md). Version 0.8 includes baseline identity/persistence, per-player activity and resource ownership, host-ordered PC creation/removal, and atomic PC transfers (pickup, drop/swap, store, retrieve, departure recovery), verified in owned two-instance runs. Version 0.10 adds host-ordered workstation peripheral swaps and refuses worlds with packages or physical notes (model-tested and verified in owned two-instance runs G1–G7, including ordinary-input swaps and the busy refusal). Version 0.11 (3h) adds an out-of-sync marker, a chat box and the players' `/sync` repair, verified with phase 3's acceptance runs H1–H6. The existing decisions above remain binding, including shared cupboard recovery for an absent carrier. Carried forward: component edits such as a USB drive (phase 4) and an untested physical-note fixture. Next: phase 4.

#### 3a. Focused audit and remaining owner decisions

- **Status:** Complete (source/native audit and owner decision); runtime gaps have explicit checks in 3b.
- **Outcome and audit IDs:** identify the actual instance/inventory/location owners, mutation callbacks, save boundaries and per-player activity hazards. PW-013–PW-030, HW-001–HW-008, HW-048–HW-050, CP-006–CP-009, CP-022–CP-026, CP-029, SS-005, SS-013–SS-022, SS-025–SS-026, SS-032, SS-038–SS-041.
- **Dependencies and scope:** phase 2 complete; inspect the matching installed build, current mod, native carry/spawn/storage/inventory/save paths and available workshop evidence. Preserve the accepted shared inventory, different-part work on one PC, host approval and pass-through players.
- **Completion condition:** audit findings distinguish declarations/native observations/inferences/runtime evidence; task dependencies and acceptance cases are recorded; newly uncovered product choices are answered. Any unresolved native or asset behavior stays gated by 3b rather than becoming an assumed hook.
- **Completion evidence:** [phase 3 audit](docs/audit/phase-3.md); installed binary/metadata hashes and build GUID rechecked against the decompile; network baseline **141/141**; owner selected shared cupboard recovery for an absent carrier. No phase 3 game behavior is runtime-certified by this substep.

#### 3b. Controlled runtime evidence for object binding and hooks

- **Status:** Complete for the controlled default Free Build evidence pass. Runs B1–B8 and limitations are in the [phase 3 audit](docs/audit/phase-3.md#task-3b-runtime-evidence).
- **Outcome and audit IDs:** establish usable bindings and observable commit/cancel boundaries before intercepting gameplay. PW-013–PW-030, HW-001–HW-008, HW-048–HW-050, CP-006–CP-009, CP-022, CP-026, CP-029, SS-010, SS-013–SS-014, SS-026.
- **Dependencies:** static findings from 3a; this evidence work does not depend on choosing departure behavior.
- **Scope and entry points:** extend opt-in diagnostics/probe in disposable self-test saves; observe `WorkshopController` pickup/drop/spawn/store/retrieve, `BenchSlot` occupancy, `CareerStatus` inventory, `StoredPC` actions and `SaveLoadSystem` capture/restore. Census benches/workstations/cupboards/parts and their stable save ordering on both peers. Inspect actual scene/prefab carry anchors, target colliders and callback bindings required by these paths; record missing extracted assets explicitly and obtain equivalent runtime evidence where possible.
- **Validation and completion:** ordinary input exercises spawn, pick up, drop, store, retrieve, delete and cancel; log entry/exit/async completion and resulting ownership/counts. Repeat after save/load with duplicate same-SKU instances. Establish Free Build reachability of packages/notes/peripherals and the save/join behavior while carrying. Name each run and retain evidence; a method name or a successful direct method call alone does not certify the input path. Owner saves and processes remain untouched.
- **Completion evidence:** ordinary spawn/switch, populated pickup/drop/swap, store/retrieve, stored/carried delete and cancel, monitor replacement; 25 matching native bench bindings and bench/stored SKU topology on host/guest; edited-world reload passed three times across B6/B8. Fixed `ContinueFreeBuild`'s misleading filename API by using exact-name loading for host/guest. No package creation control was wired in the audited default inventory; physical note transfers need an existing/job-produced note. Imported/alternate package/note states remain explicitly gated in 3g, career producers in 16–17. Full extracted assets, serialized payload bounds and forced async failure recovery remain implementation checks in 3c–3h. Release build clean; network **141/141**; original save hashes unchanged and owned games closed.

#### 3c. Authoritative object model, identity and persistence

- **Status:** Complete for the supported default Free Build baseline. Implementation and C1–C7 evidence: [phase 3 audit](docs/audit/phase-3.md#task-3c-authoritative-identity-and-paired-persistence).
- **Outcome and audit IDs:** every supported PC/part/location has one host-assigned identity that survives transfer, snapshot and host resume. HW-001–HW-008, CP-006–CP-009, CP-024–CP-026, SS-013–SS-015, SS-020–SS-022, SS-032, SS-038–SS-041.
- **Dependencies:** 3b's binding/save evidence. Technical implementation must preserve the accepted host-authority contract.
- **Scope and files:** extend Network identity/registry/world handlers and Plugin binding/save adapters. Represent logical objects separately from asynchronously rebuilt Unity objects; record location, instance provenance, allocator state and retired IDs. B2 showed two spawned same-SKU PCs can share a native `caseID` PartInstance pointer: bind logical parts in PC/slot context and preserve native aliases rather than assuming one pointer equals one physical part. Validate a complete binding map before admission/replay. Add host canonicalization of accepted payloads so guest creation requests can receive host-assigned IDs safely. Persist new mod state with its matching game save, including joined copies; `IWorldState` alone only transfers it during admission. Preserve the PC contents of both carriers even though the native save has only one carry record, and reconcile that native record with the correct actor before guest admission. Bring this necessary subset of phase 8 forward now; phase 8 still consolidates recovery/migration.
- **Validation and completion:** network/model cases distinguish identical parts, reject unknown/retired/duplicate bindings and malformed state, and preserve IDs through store/retrieve and snapshot replay. Host save/close/Continue/rejoin restores the same object facts and allocator without reusing IDs. Incomplete or mismatched game/mod save pairs fail explicitly. Async replacement cannot bind an obsolete callback to a newer object. The single mod version is now **0.4** for the first phase 3 wire/save change.
- **Completion evidence:** **181/181** model/network checks; native full-PC serializer round-trips; ordinary store/retrieve preserves PC/part IDs; duplicate shared-pointer case fixtures remain distinct; C5 same-host two-carrier resume and C6/C7 fresh-process recovery preserve complete expected facts/allocator; C7 guest admission while carrying and byte-identical paired joined copies. Release build clean, deployed hashes match, original saves unchanged, all owned instances closed. Actual guest movement/spawn commands and native projection repair remain 3d–3f/3h; remote carrier meshes are 3f, imported/alternate states remain 3g/3h.

#### 3d. Per-player activity and conflicting operation ownership

- **Status:** Complete for baseline actor activity and operation ownership (0.5). Implementation and D1–D3 evidence: [phase 3 audit](docs/audit/phase-3.md#task-3d-per-player-activity-and-resource-ownership).
- **Outcome and audit IDs:** independent actor activity with host validation of occupied resources; movement cannot steal an actively used PC. PW-013–PW-016, PW-019, PW-026–PW-030, SS-005, SS-018–SS-020, SS-025–SS-026.
- **Dependencies:** 3c; 3a's departure decision before cleanup behavior.
- **Scope and entry points:** actor records for carried object, bench/PC activity and pending operations; observe local work-state entry/exit/cancel using 3b evidence. Do not project remote activity into `WorkshopController` or `GameController` singleton camera/selection/carry fields. Provide resource-level conflict checks for later component commands without an exclusive whole-PC editing lock. Clear departed actors' reservations through host-ordered changes.
- **Validation and completion:** two different benches and two non-conflicting targets on one PC can be active independently; same-target conflict has one accepted outcome; pickup/store/delete/sale paths cannot move an active PC. Cancel, disconnect, rejoin and generation replacement release stale ownership without changing committed facts. Cameras/input remain independent and players still pass through each other. Actual component commits remain phase 4.
- **Completion evidence:** **206/206** model/network checks. D1 verified independent native benches and held work entry; exposed a too-late pickup guard, corrected at the outer bench interaction. D2 verified shared-PC work, distinct part claims, same-part rejection, ordinary pickup denial preserving occupancy, cancel/overlay behavior, departed-guest cleanup and fresh rejoin epoch. Same-process Continue and final-build D3 fresh-process resume preserved exact object facts while clearing work/claims. Local cameras/selection stayed independent and remote capsules had zero colliders. Build clean, final deployed hashes match, owner saves unchanged and all owned games closed. Claims are production infrastructure exercised through diagnostic requests; actual component commits remain phase 4. Live inventory/removal commands and atomic transfers/races remain 3e/3f; forced busy store/delete/sale runtime cases remain with those handlers and 3h acceptance.

#### 3e. Shared Free Build inventory and PC creation/removal

- **Status:** Complete for the default Free Build creation/removal paths (0.6). Implementation and E1–E7 evidence: [phase 3 audit](docs/audit/phase-3.md#task-3e-shared-free-build-inventory-and-pc-creationremoval).
- **Owner answers (October 25, 2026):** build strict 3e and record the interim gap until 3f; show refusals as a short notice on the co-op status line; run the two-instance game checks.
- **Outcome and audit IDs:** inventory/provenance and spawn/delete have one authoritative result. CP-006–CP-008, CP-022, HW-001–HW-008, SS-013, SS-017–SS-022, SS-026.
- **Dependencies:** 3c–3d; 3b must distinguish Free Build catalog templates from concrete owned instances before coding their changes.
- **Scope and entry points:** intercept the evidenced `CareerStatus` inventory and `WorkshopController.SpawnCase`/deletion input paths; submit intent, wait for the host's accepted mutation, then apply once without resubmission. Keep inventory UI selection/filtering local. Assign a new identity only when a new logical instance is actually created; preserve existing instance provenance. Guard async load failures and stale completions.
- **Validation and completion:** both actors create/remove PCs, including two of the same case/part type, with matching IDs/counts on both peers. Repeated requests/callbacks do not duplicate or lose objects; denied actions leave inventory and occupancy unchanged. Late join during loading, host save/resume and guest rejoin restore the same concrete inventory and PCs. Preserve native Free Build catalog behavior; do not invent finite stock.
- **Completion evidence:** **231/231** model/network checks. Catalog spawn, empty-case switch, in-world carried delete and confirmed storage delete are host-approved and applied once on both peers (E3–E5); the same catalog entry minted distinct PCs for both actors while the 2,227-entry catalog stayed unchanged; the guest's refused spawn showed its notice with UI and models unchanged. Admission while the host carried a new PC, guest rejoin with its case restored to its hands, and save → Host Continue with exact identities passed (E5, E7). Runs exposed and fixed: re-saving PCs while polling, load-added default fans getting IDs outside the stream (now host-ordered Extend before captures), and a guest rejoin hang when its mod-held carried PC was loaded into the hands during the level load (now spawned after admission). Host-native moves are reported to both models (Observe) until 3f. Interim gap: a guest that places/stores its spawned case natively can't spawn another until 3f. Clean build, deployed hashes match, owner saves unchanged, owned games closed.

#### 3f. Atomic carry, bench and storage transfers

- **Status:** Complete (0.8), October 25, 2026. **260/260** checks pass. Persistence after rapid transfers is validated (F17) after fixing an orphaned native load record and PCs placed under hidden bench slots. Details: [phase 3 audit](docs/audit/phase-3.md#task-3f-atomic-carry-bench-and-storage-transfers).
- **Owner answers (October 25, 2026):** show the other player's carried PC as a cardboard box (the game's package model or a textured cube); refuse a drop onto a bench that was just taken, with a notice; code and tests first, then stop for game checks.
- **Outcome and audit IDs:** one logical PC occupies exactly one actor/bench/storage location. PW-017–PW-020, PW-023–PW-028, CP-008, CP-026, HW-048, SS-005, SS-014, SS-018–SS-022, SS-025–SS-026, SS-038–SS-039.
- **Dependencies:** 3c–3e and the departure decision in 3a.
- **Scope and entry points:** evidenced pickup/drop/store/retrieve paths in `WorkshopController`, `BenchSlot` and `StoredPC`; host checks source identity, destination availability and activity before an atomic logical transfer. Preserve the native occupied-bench swap (B2: alternative action enters `DropCase`); validate both PCs and commit both location changes together. Include required movement side effects found in `Case.OnPickup` (power-off/external-cable removal where applicable); ordinary cable editing remains phase 5, but moving an existing PC must not leave stale state on either peer. Apply local carry controls only to the requesting actor and derive a remote carried-object view from accepted state. Async mesh loads must not reopen a committed destination. Extend snapshot/save reconstruction to both actors' carried PCs so phase 2's carry wait cannot strand admission indefinitely.
- **Validation and completion:** contested pickup, two drops into one slot, store/retrieve races and independent transfers produce one owner/location without duplication. Test disconnect before confirmation and after commit, join while host carries, host save/resume while carrying and rejoin after cleanup. Both peers' visible placement and logical summaries match, including changes held during snapshot load.

- **Completion evidence:** F11–F16 traced the remaining save failures to two causes.
  - A load whose parts were all cached left its record in the game's load queue; completed records are now cleared.
  - `BenchSlot.OnPickupPC` hides a workbench slot that only `DropPC` shows again. A PC the mod placed there (an accepted drop, or the other player's projected drop) was invisible and saved its water pipes without their parts, so the game could not load the save. Every mod placement now shows the slot.

  F17 verified, over the real network and with both native checks passing:
  - the F9 sequence and exact save/resume;
  - drops onto a slot hidden on the other game, in both directions;
  - a save while the guest carries, then rejoin;
  - departure recovery, and retrieval of the recovered PC after rejoining;
  - a final exact resume and rejoin.

  Owner saves were unchanged and all owned games closed. The 0.8 wire/save formats are unchanged.
- **Earlier evidence:** F2 ordinary host drop, guest pickup/swap/store/retrieve, busy-PC refusal, carrier departure recovery and exact-identity save/resume/rejoin. F3 exposed missing default-fan facts when a guest case goes straight to storage; creation now reads the actual case asset and allocates those IDs immediately (F5). F5 pinned real-network pickup/drop/retrieve races each produced one winner and one refusal, matching native graphs and models. F6 exposed a late load placing a PC after a newer transfer; F7 retains its carried record, cancels obsolete attempts before native placement, and verifies both rapid drop/pickup/store and replacement loads. Specialist hooks, forced load failures and disconnect-before-confirmation remain in 3h. Details and preserved failures are in the audit.
#### 3g. Associated notes/packages and workstation bindings

- **Status:** Complete (0.10), October 26, 2026: code, model tests and owned game checks G1–G7. G2 found and fixed a host crash (a doubly hooked merged native function) and an unchecked mouse pad size; a physical-note fixture was not tested. Details: [phase 3 audit](docs/audit/phase-3.md#task-3g-workstation-peripherals-packages-and-physical-notes).
- **Owner answers (October 26, 2026):** share all five peripheral slot types; refuse a swap where the other player is working, with a notice; refuse to host a world containing packages or physical notes; code and tests first, then stop for game checks.
- **Outcome and audit IDs:** supported Free Build associations follow their logical object across transfers and restoration. PW-021–PW-022, PW-025–PW-030, CP-009, CP-029, HW-048–HW-050, SS-014–SS-015, SS-020–SS-022, SS-026.
- **Dependencies:** 3b reachability evidence and 3c–3f identities/transfers.
- **Scope and entry points:** physical note/package carrier-slot/content relations where evidenced in Free Build; bench/workstation/peripheral assignment using `PostItSlot`, `Package`, `BenchSlot`, `WorkStation` and `Peripheral`. Update relations atomically with their PC/location and keep per-player selections local. B8 found no package creation control in the default inventory; observed physical note paths require an existing note/job. Detect and explicitly handle/report imported or alternate states until verified; do not silently drop them. Career producers/content transactions need phase 16–17 evidence. Plug/cable mutations and power transitions remain phase 5; job outcomes remain career phases.
- **Validation and completion:** associations remain singular and point at the correct PC/bench after movement, storage, disconnect, late join and host resume. Concurrent placement/removal cannot attach the same note/package/peripheral twice or redirect the other bench. Unsupported/reachable branches cannot be silently marked synced.

#### 3h. Phase 3 acceptance and evidence closure

- **Status:** Complete (0.11), October 26, 2026: **353/353** model/network checks and owned game checks H1–H6. The runs found and fixed four problems: a held drop during admission left the PC unbound on the guest; adapter-caught projection failures only showed a notice; a host `/sync` retired a PC its game wasn't showing; and a moved PC showed different plug states on the two games. Details: [phase 3 audit](docs/audit/phase-3.md#task-3h-phase-3-acceptance).
- **Owner answers (October 26, 2026):**
  - When a game can't show an accepted change: a small "out of sync" marker in the corner, plus a chat box with a `/sync` command that saves and reloads both games for a full sync.
  - `/sync`: the host saves, both games reload from that save. Either player can type it; a Client's request needs the host's confirmation (`/yes` or `/no`).
  - Chat: press Enter to type (first T, changed the same day because T opens the game's tablet); plain text goes to the other player; lines starting with `/` are commands.
  - Specialist game check: a powered PC with USB devices only. Tool-bench pickups and other case layouts move to phase 9; desk and shop-front drops to phases 15–16. DLC layouts can't be tested here (none installed) and stay with phase 12.
  - Code and tests first, then stop for game checks.
- **Outcome and audit IDs:** prove phase 3's exit criteria for the supported Free Build paths; all IDs in 3a–3g. The chat box and `/sync` repair are an owner-approved scope addition (acceptance case 9: a projection failure leads to repair, not silent divergence).
- **Dependencies:** 3a–3g complete or an owner-approved scope change recorded with a destination and reason.
- **Scope and files:** extend network fault-injection cases and the disposable two-instance `AutoTest` with object IDs, per-actor activity, inventory, location and association summaries; record screenshots/census and named runs in the phase audit. Build against actual interop and compare the deployed plugin hashes before game tests.
- **Acceptance and completion:** create duplicate PCs/parts; both actors transfer concurrently; contest one PC and one bench; cancel and disconnect at pending/committed/async boundaries; join while carrying/loading; hold/replay a transfer after the snapshot mark; save/close/Continue/rejoin with stable IDs/occupancy. Network checks and visible results pass on both owned instances with identical object summaries and unchanged owner saves. Update only evidenced sync-progress rows. Leave component editing in phase 4 and unresolved required runtime cases in validation; do not close phase 3 on model tests alone.

### 4. Standard component installation and removal

**Purpose:** build and disassemble ordinary PCs together.

**Scope:** supported case/motherboard/CPU/RAM/GPU/storage/M.2/PSU/cooler/fan/accessory paths, parent/slot topology, compatibility/blockers, screws/standoffs/socket/RAM/PCI locks, covers/hinges and install/remove start/commit/cancel. Include the physical state and minimum visual feedback needed to understand each action; detailed parity is completed later.

**Exit:** two peers agree on parts, slot relations and mechanical state for every supported category, including duplicate identical parts; conflicting edits resolve according to policy; interrupted actions and restoration preserve inventory and topology.

**Audit starting points:** HW component/slot/screw/latch/blocker factors; PW target/tool activity; SS transaction/callback risks.

**Status: Gameplay validation recorded.** The owner completed a build and the component-edit checklist. Later owned runs built and stripped PCs in both directions and checked contention, mechanical state, interrupted edits, joining during a build and cold restore. The phase-wide fault and presentation checks retain their roadmap scope. [Phase 4 audit](docs/audit/phase-4.md) · [Gameplay evidence](docs/needs_testing.md)

#### 4a. Focused evidence and component transaction boundaries

- **Status:** Complete (static audit; native/asset runtime gaps belong to 4b).
- **Outcome and audit IDs:** identify standard component, mechanical, inventory and callback boundaries; map HW-001–015/041/044/051–054/065–066/068–070/073, PW-008–011/013/058–059/065–066 and the session/preservation dependencies to tasks in the focused audit.
- **Dependencies and decisions:** phase 3 complete; accepted same-PC concurrency and Free Build inventory policy.
- **Scope and evidence:** current object/activity/capture code; native `InstallingPartState`, `Slot`, `Screw`, `Pin`, case/slot rebuilding and save declarations. Separate inspected native excerpts from declaration-only paths and running-game results.
- **Work:** record the mutation/cancel/save chain, empty-slot identity gap, same-SKU replacement risk, native hook aliases, required prefab bindings and concrete probe cases.
- **Acceptance:** every selected factor has an owner task; uncertain callback branches and missing asset/runtime evidence have named follow-up work before dependent implementation.
- **Completion evidence:** [focused audit](docs/audit/phase-4.md), matching installed binary/metadata hashes, inspected native lifecycle/setter/mechanical excerpts, explicit category/asset gaps and P4-01–08 acceptance matrix. Existing model/network suite passed **353/353**. No phase 4 game run, plugin build/deploy or gameplay implementation; no new product decision was uncovered.

#### 4b. Owned native and asset probe

- **Status:** Complete (owned native evidence, normal-control checks N1–N8 and [gap checks G1–G6](docs/audit/phase-4.md#gap-checks-with-normal-controls-c4b03); the owner deferred custom-loop and cable-accessory edits).
- **Outcome and audit IDs:** establish actual start/commit/cancel and restoration behavior for standard slots and mechanics (HW-003–013/051/053–054/065–066/068–070/073; PW-009–011/058–059; SS-023/025–027/031/033).
- **Dependencies and decisions:** 4a; use owned instances and disposable saves. Existing native UI/cameras stay per player.
- **Scope and evidence:** real generated interop; `InstallingPartState` construction, update and teardown; slot loading/callbacks; screw/pin/case bindings; native inventory and save paths. `Slot.SetComponent` alone is not the install/remove transaction.
- **Work:** add an opt-in phase 4 probe using the existing isolation pattern; census stable parent/slot/mechanical discriminators in actual prefabs; trace success, cancellation, partial screws/latches, delayed loads and save/reload. Record coverage per component category rather than extrapolating one RAM test to every slot subtype.
- **Acceptance:** hook candidates are checked for shared native addresses; every category either has sufficient mapping/transaction evidence or a named unresolved gap. Demonstrate callback ownership and what native saves preserve for partial mechanical actions. Owner processes/saves remain untouched.
- **Completion evidence:** [owned native results and category gaps](docs/audit/phase-4.md#subsequent-native-evidence), opt-in isolated probe/scripts, both cancellation branches, per-slot save aliases and mechanical reload evidence. [Normal-control checks](docs/audit/phase-4.md#desktop-checks-with-normal-controls-c4b01c4b02) established select/preview/commit/toggle/refusal rules, automatic screws (no reachable partial screw), Esc leaving a GPU with cables disconnected, live blocker evaluation, occupied-slot latch closure on load (same process and fresh Continue), single-record multi-slot AIO with aim-selected radiator mount, and fan direction decided at the end of an orientation step. [Gap checks](docs/audit/phase-4.md#gap-checks-with-normal-controls-c4b03) (C4b03) added:
  - AM4 lever toggles with no native call on refused presses; a saved-open lever stays open.
  - Air coolers have a two-position click-drag orientation that Esc cannot cancel and that persists.
  - Standoffs are fully automatic inside the motherboard edit.
  - Fitted PCI covers block GPU install until removed under a cover lock, and never return by themselves.
  - The HDD needs the side panel off.
  - Forced obsolete-callback negative: cold GPU loads take about 3 frames (cold RAM loads synchronously), and a same-frame edit or bench switch made the probe discard the late asset and place nothing.

  **Deferred by the owner as a dependency gap:** custom-loop edits (Piping tool, pump/reservoir, water block) and cable-management accessories (combs, splitters, adapters, cable styles). No component synchronization is implemented.

#### 4c. Slot identity, mechanical state and edit claims

- **Status:** Complete (0.12), October 27, 2026: model, native bindings and capture guard validated in owned disposable runs.
- **Outcome and audit IDs:** represent empty and occupied slots, parent/child dependencies and mechanical resources without locking the entire PC (HW-001–004/007–014/053–054/065–066/068–070/073; SS-013–014/018/023–025/033–035/038).
- **Dependencies and decisions:** 4b's verified mappings and partial-action save behavior; preserve both players' ability to work on independent resources.
- **Scope and evidence:** `ObjectWorld`, `AssemblyResources`, `AssemblyManifest`, `ActorActivity`, `NativeAssembly`, `NativeObjectState`, snapshot/paired-save state and model/native checks. Runtime mappings include standalone parts, integral case pieces, generated radiator fans, RAM blocker groups and actual standoff instances.
- **Work:** add stable slot/mechanical identity scoped to the correct PC/parent incarnation; define atomic resource sets for empty destinations, multi-slot parts and parent removal; extend claim-token/epoch revalidation. Preserve same-SKU physical identity, aliases and full native part data. Stop normal save capture from silently adopting supported component edits outside the accepted mutation stream. Version the changed wire/save format before use.
- **Acceptance:** disjoint slots on one PC can be claimed together; overlapping slots, blockers and parent/child edits conflict atomically. Stale parent incarnations, replaced identical parts and old callbacks cannot resolve to replacements. Snapshot/paired restore preserves topology and mechanics with no ID reuse; malformed state cannot partially replace the model.
- **Completion evidence (October 27, 2026):** [model foundation](docs/audit/phase-4.md#task-4c-model-foundation) and [native binding/capture evidence](docs/audit/phase-4.md#task-4c-native-bindings-and-capture-guard). **418/418** model/network checks; Release **0 warnings/errors** against real interop. Native runs bound 330 resources across the two default PCs, published a new case's 60-resource manifest through a host mutation, preserved exact IDs across reload/late join and a two-peer storage/guest-drop cycle, and refused latch, identical-SKU replacement and cable-only changes without overwriting either save file. `/sync` repaired those host-reference baselines. A directly created native preview blocked capture without overwriting either file; cleanup restored normal saving without divergence. Fresh-process Continue preserved the exact model hash, world ID and allocator, with native bindings valid. Claims distinguish shared read guards from coupled writes so independent same-PC work remains possible. Version **0.12** changes wire/save data and explicitly refuses older pairs pending phase 8 migration. All owned runs closed; the owner's 12 save files stayed unchanged. Component/mechanical gameplay adapters and P4-01–08 acceptance remain 4d–4f.

#### 4d. Host-ordered screws, latches and case access

- **Status:** Implemented (0.13), October 27, 2026: latches, case panels and the unshared-edit gate; model-tested and owner-checked in runs C4d01–C4d08. Remaining manual cases are folded into the owner's later whole-assembly testing.
- **Owner decisions (October 27, 2026):** 4d covers click-toggled latches (RAM clips, CPU levers/LGA shield, M.2 covers, PCI cover locks, heatsink pins, hinged doors) and, after the first runs, integral case panels (side/front/top panels, filters, built-in bays); PCI shields stay in 4e; screw-held covers are refused with a notice until probed; every other install/removal is refused in co-op until 4e. Clips over installed sticks follow the game: they close before every host save and snapshot (even mid-work) and when their PC leaves the bench. Screws and standoffs are automatic inside edits (4b) and need no command. From now on the owner wants whole features coded and model-tested first, then tests them in game.
- **Outcome and audit IDs:** both peers agree on access and mechanical state required for standard building (HW-009–013/041/068–070; PW-008–011/058–059/065–066; SS-018/020–027/031/033–035).
- **Dependencies and decisions:** 4b–4c. Minimum understandable physical feedback belongs here; detailed character/tool/audio parity remains phase 13.
- **Scope and evidence:** verified `Screw`, `Pin`, socket/retention and cover/hinge entry points, their dependencies and native save projections.
- **Work:** intercept outer gestures, acquire resources before native mutation, validate on the host and apply confirmed state once on both peers. Keep local input/state stacks separate from observer projection; prevent observer callbacks from resubmitting commands. Invalidate obsolete callbacks and release claims on cancellation/departure.
- **Acceptance:** independent mechanical actions coexist; a contested screw/latch resolves once. Interrupted holds, partial assembly, pause, late join, save/Continue and disconnect preserve the accepted physical state and blockers. Projection failures report out of sync.
- **Completion evidence:** [task 4d audit](docs/audit/phase-4.md#task-4d-host-ordered-latches): command types 7 (`MechanismWorld`) and 8 (`CasePanelWorld`), gesture-bounded interception, host save/snapshot settle, load-closed latch lists, dormant panel resources, the unshared-edit gate and the dynamic-blocker manifest fix; **466/466** model/network checks; Release 0 warnings/errors; owner-checked runs C4d01–C4d08 (late join, toggles both ways, stale/race/blocked refusals, panel remove/refit, refusals, save settle, `/sync`).

#### 4e. Transactional standard component installation and removal

- **Status:** Complete (0.14), October 27, 2026: code and model tests, then the owner's two-instance game test, which the owner reported passed.
- **Owner decisions (October 27, 2026):** the other game shows an edit with the game's own animations (replayed); while an edit runs on a PC the other player waits on that whole PC; inventory mirrors, catalog parts are never taken away; Esc during a removal's cable step shares what the editor's game ends with. Custom loops and cable accessories stay deferred.
- **Outcome and audit IDs:** shared install/remove for the phase's case, motherboard, CPU, RAM, GPU, storage/M.2, PSU, cooler, fan and accessory paths, including physical USB occupancy carried from phase 3 (HW-001–015/044/051–054/065–066/073; PW-008–011/013/058–059/065–066; SS-018–027/031/033–035/038).
- **Dependencies and decisions:** 4b–4d; retain Free Build's reusable catalog semantics and full part data. Electrical editing remains phase 5 and USB software effects phase 6; required cross-domain side effects must be evidenced and handled before a path is called supported.
- **Scope and evidence:** verified native install/remove lifecycle, typed slot overrides, asset loads, inventory side effects, topology publication and accepted projection. Do not select a hook from its method name alone.
- **Work:** submit intent before native side effects; host-check slot incarnation, fit/blockers, resource ownership and inventory semantics; canonicalize part IDs/data and commit topology atomically. Project only the affected operation so another actor's independent work survives. Preserve inherited condition/orientation/subtype data and account for auto-generated children and multi-slot aliases. Coordinate snapshots/autosaves with pending loads and partially completed actions.
- **Acceptance:** both actor directions for every supported category; duplicate identical parts and same-SKU replacement; concurrent disjoint work and contested destinations; parent removal versus child installation; incompatible parts; cancel before/after load and commit; duplicate requests and stale completions. Inventory and topology settle exactly once. Late join and save/restart reproduce accepted parts and mechanics.
- **Completion evidence:** [task 4e audit](docs/audit/phase-4.md#task-4e-shared-component-installs-and-removals): command 9 (`ComponentEditWorld`: begin, commit, host settle, cancel), the replay engine traced in runs C4e01–C4e05 (GPU removal/reinstall, fan orientation), **493/493** model/network checks, Release 0 warnings/errors; the owner ran the category checklist in game and reported it passed (October 27, 2026).

#### 4f. Combined phase 4 acceptance

- **Status:** Supported gameplay cases passed in owned two-game runs. Phase-wide fault coverage is tracked in phase 14.
- **Outcome and audit IDs:** prove the phase exit criteria across all selected factors and cross-domain dependencies.
- **Dependencies and decisions:** 4a–4e; unresolved standard-category evidence keeps the phase in validation.
- **Scope and evidence:** repeatable disposable-save fixtures and owned host/guest instances; source/model results and runtime results recorded separately in the focused audit.
- **Work:** combine same-PC disjoint/contested work with movement denial, delayed assets, departure, save/Continue, fresh-process restore, rejoin and changes held during admission. Compare logical part IDs, aliases, slot/parent topology, mechanical state, inventory outcomes and what both games visibly show. Run relevant network regressions and a Release build against real interop, choosing deployment deliberately.
- **Acceptance:** every standard category and conflict/interruption/restore case has evidence; no silent host-capture adoption or stale callback can overwrite a confirmed edit; phase 3 PC transfers/peripherals and `/sync` still work; owner's saves remain unchanged. Update sync-progress only for implemented and verified coverage.
- **Completion evidence:** host and guest full builds and teardowns, slot contention, Escape, join during an edit, and cold restore. The 0.55 manual-screw retest released both games and saved after the guest finished. [Run record](docs/audit/acceptance-2026-11-04.md)

### 5. Electrical cables, peripherals and physical power

**Purpose:** connect an assembled PC and give both peers consistent electrical state.

**Scope:** ordinary/modular/daisy-chain/external cables and connectors, route nodes/frames, adapters/splitters, plug/unplug/cancel, monitor/keyboard/mouse and other supported peripherals, workbench connections, physical powered state and fan/LED activation inputs. Add control/cable configuration that is required for the standard build path.

**Exit:** cable graphs restore to the same endpoints and geometry; disconnects/conflicts do not leave dangling or cross-PC links; physical power and connected peripherals agree, with one logical outcome per action.

**Audit starting points:** HW cables/peripherals/power; PW workstation assignment; SW display association and power animation.

**Status: Supported gameplay acceptance complete in 0.57.** Owned two-game runs cover standard cable types, custom colours, manual and automatic splitters, power controls and save/rejoin. The owner chose native cable animations, shared power and the whole-PC edit claim. Hand routing has no reachable native caller in this game build. [Phase 5 audit](docs/audit/phase-5.md)

#### 5a. Focused audit and owner decisions

- **Status:** Complete (static decompile audit), October 27, 2026.
- **Outcome and audit IDs:** native connect/unplug/power/splitter paths and their saved form; dispositions for HW-022–029, HW-042, HW-046–050, HW-054–055, HW-072.
- **Dependencies and decisions:** phase 4 tasks 4a–4e; the three owner decisions above.
- **Scope and evidence:** `WorkingOnComputerState` cabling/unplug/power ticks, `ConnectCableState`, `Case.CreateCableAsync`, `Plug.Unplug`, `PowerButton`, `Motherboard.TurnOn/TurnOff/PowerOn`, `Case.AutoConnect`, `ComputerSave` cable/accessory arrays. Static only.
- **Work:** record the gesture entry points, the automatic splitter at cable-state entry, the unreachable hand-route mode, the unsaved power state and the existing save refusal after a manual cable change.
- **Acceptance:** every selected factor has a task or a named later phase.
- **Completion evidence:** [phase 5 audit](docs/audit/phase-5.md).

#### 5b. Shared cable plugging and unplugging, with splitters and adapters

- **Status:** Supported gameplay checks passed through 0.57.
- **Outcome and audit IDs:** plugging in and unplugging a cable, including automatic splitters and custom-colour cables, is host-ordered and replayed with the game's own animation (HW-022–029, HW-054).
- **Dependencies and decisions:** 5a; the 4e pipeline (command 9), waiting rule and settle capture.
- **Scope and evidence:** gestures `Connect` and `Unplug` in `ComponentEditWorld`, with a whole-PC edit claim. The commit carries the cable change (removed keys, added `CableSave` data, splitter/adapter slot changes, inventory change). The plugin hooks `<CablingTick>b__0` and `<RemoveCableTick>b__0`; the replay uses `Plug.Unplug`, the splitter sequence and `Case.CreateCableAsync`. `POWER_SPLITTER`/`POWER_ADAPTER` join the 4e shared slots.
- **Work:** network gestures and checks; the cable change format and limits; whole-PC claims in `ActivityWorld`; plugin request, follow, commit, replay and host settle; model tests.
- **Acceptance:** phase 5 audit cases 1–5 and 10 in both directions; duplicate commits applied once; malformed and oversized changes refused; a commit with no change cancelled.
- **Completion evidence:** implemented in 0.15. Standard and custom cable edits passed in owned runs. The automatic splitter passed live and through cold Continue and guest admission in 0.56–0.57. [Run record](docs/audit/acceptance-2026-11-04.md#automatic-psu-splitter-during-gpu-assembly)

#### 5c. Shared physical power

- **Status:** Supported gameplay checks passed.
- **Outcome and audit IDs:** case and HUD power buttons are host-ordered, both games power the PC together, and the powered state survives late join and save/Continue (HW-042, HW-046, HW-050).
- **Dependencies and decisions:** 5b; owner decision on boot screens (own per game until phase 6).
- **Scope and evidence:** gesture `Power` in command 9; `PcFact.Powered` (bench only, cleared when the PC leaves its bench); plugin hooks on `PowerButton.Press` and `WorkingOnComputerStateBase.PowerClicked`; replay by the same press; after a load, the power state is restored from the shared world.
- **Work:** model field, codec and checks; transfer/lifecycle clearing; plugin request, follow, replay, capture and restore; model tests.
- **Acceptance:** phase 5 audit cases 6–9.
- **Completion evidence:** implemented in 0.15. The case, HUD and walking bench controls, powered pickup, and powered Continue and guest admission passed in 0.26–0.27. [Gameplay checks](docs/needs_testing.md#workbench-cables-and-power-phase-5-5d)

#### 5d. Combined phase 5 acceptance

- **Status:** Supported gameplay acceptance complete in 0.57. Release-wide validation stays in phase 14.
- **Outcome and audit IDs:** matching wiring and power in the applicable two-game gameplay checks.
- **Dependencies and decisions:** 5b–5c.
- **Scope and evidence:** the phase 5 audit's acceptance list, the 4e regression list and `/sync`.
- **Work:** fix issues from the owner's report and the `[edits]`/`[replay]`/`[cables]` log lines.
- **Acceptance:** all cases pass in both directions; owner saves unchanged.
- **Completion evidence:** the gameplay checklist and native runs document each exercised path and its input method. All 21 owner save files remained byte-identical. [Gameplay checks](docs/needs_testing.md) · [Phase 5 audit](docs/audit/phase-5.md)

### 6. Boot, BIOS, OS and visible computer screens

**Purpose:** make the shared PC usable as a computer, including what observers see.

**Scope:** boot/off/no-signal/BIOS/OS/restart/install/failure phases; pending/applied BIOS settings and boot drive; software/files/folders/storage, program install/uninstall, USB/OS clone; monitor/case/component LCD binding, aspect/curved-display handling and shared desktop/app/taskbar/window state with simultaneous input from both players. Keep per-player input identity while ordering shared mutations consistently; do not substitute an exclusive desktop-control lock. Establish personal tablet models and remotely visible screen/activity. Include stock wallpaper content; automatic custom asset transfer is integrated in phase 12.

**Exit:** the same logical PC boots the same image/config and shows the agreed screen state on the correct displays; accepted input policy works with concurrent viewers; software operations settle once and restore without replaying installs or boot side effects.

**Audit starting points:** SW lifecycle/BIOS/OS/files/windows/monitor/LCD; HW display/power association; PW monitor/tablet/camera separation.

**Status: complete (November 1, 2026).** The owner ran the full two-game test of 0.19; everything passed except a USB insert while the other player sat at a monitor, which is fixed (replay camera) along with a reload-with-notice fallback for any edit a game can't show (command 13). Owner decisions: mirror desktop/BIOS/boot-screen input so both games run the same apps; a player's own input acts instantly; live BIOS with Apply/Factory Reset host-ordered; the host's software record (and so its benchmark results) wins; tablets stay personal; two labeled pointers, both click; Save/Continue follow the game's normal boot. Short owned two-instance runs verified BIOS entry and navigation, BIOS apply, desktop clicks, window drag, typing, wallpaper, simultaneous clicks, late join and shared power-off. Polled-input app controls (Fan Control curve points, Wormy keys, BIOS keyboard navigation) are known limits. Details: [mirrored desktop input](docs/audit/phase-6.md#mirrored-desktop-input-019-november-1-2026).

#### 6a. Focused audit and mouse policy

- **Status:** Complete for source inspection; the asset and runtime probes listed in the audit remain implementation prerequisites.
- **Outcome and audit IDs:** identify the boot, OS/software, desktop input, display and save boundaries for SW-001–SW-009, SW-028–SW-029 and the phase 6 display/input factors F6-A–F6-F.
- **Evidence:** [phase 6 audit](docs/audit/phase-6.md) records the exact decompile build, native control-flow anchors, current mod baseline, missing screen assets, host-ordered state/input recommendation and concrete two-instance checks. No phase 6 gameplay path was verified in a running game.
- **Owner decision:** show two labeled pointers on the same desktop; both players can click without an exclusive desktop-control lock.

#### 6b. Boot, BIOS and software state

- **Status:** Complete (owner's two-game test, November 1, 2026): BIOS apply/reset, BIOS entry and live navigation, boot-drive software record reconciled to the host's, power key and Start menu Shut Down shared.
- **Outcome and audit IDs:** one PC-owned image/configuration and agreed boot stage across peers (SW-001–SW-005, SW-007, F6-A, F6-D–F6-F).
- **Dependencies and scope:** obtain native coroutine/save and screen-asset evidence from 6a's gap list; define PC identity, BIOS pending/applied values, boot/OS/install/clone results, native side effects and versioned state before implementation. The opt-in [6b probe](docs/audit/phase-6.md#6b-probe-start-and-verified-boundaries-october-30-2026) now checks BIOS commit/reset and bench-to-virtual-computer binding in disposable saves; ordinary host BIOS apply/reset and named Save/Load passed in an owned operator run; two-instance projection and late join remain to test. Preserve the game's native PC record and host-ordered world contract.
- **Validation and completion:** both actors' BIOS/software actions and boot outcomes agree after late join, Save/Continue and `/sync`; one-shot side effects happen once, with owned game checks and model/network tests recorded.

#### 6c. Shared desktop and two-actor mouse input

- **Status:** Complete (owner's two-game test, November 1, 2026): command 11 `DesktopInput` mirrors pointer, wheel and text-field input through a virtual pointer per actor; open apps reconcile to the host's; labeled pointers drawn. Polled-input app controls (Fan Control curve points, Wormy keys, BIOS keyboard navigation) are not mirrored.
- **Outcome and audit IDs:** the same logical desktop/apps/windows appear on both monitors while two labeled actor pointers can move, click, type and drag concurrently (SW-006, SW-008–SW-009, SW-028–SW-029, F6-A–F6-C, F6-E).
- **Dependencies and scope:** probe the concrete monitor EventSystem, cursor prefab and flat/wide/curved mapping; carry actor identity and stable PC/window/target IDs through host ordering. Keep each player's camera, tablet and keyboard focus personal; project accepted shared state locally.
- **Validation and completion:** both actor directions, simultaneous same/different-window gestures, stale targets, lost mouse-up, text entry, display swaps and different resolutions converge; open desktop state is correct for late join, Save/Continue and `/sync`.

#### 6d. Displays, tablets and acceptance

- **Status:** Complete (owner's two-game test, November 1, 2026): personal tablets are excluded from capture and replay; monitor binding follows the bench PC.
- **Outcome and audit IDs:** the correct PC screen is visible on its monitor and supported LCDs, remote activity is visible, and personal tablets do not redirect the shared PC's input (SW-006–SW-007, F6-B–F6-F).
- **Dependencies and scope:** 6b–6c; verify monitor/case/component display bindings, stock wallpapers and personal tablet behavior. Keep custom asset transfer in phase 12 and simulation/app outcomes in phase 7 as specified above.
- **Validation and completion:** run the [phase 6 acceptance cases](docs/audit/phase-6.md#acceptance-plan-owner-run-game-checks-not-run-in-this-audit) with two owned instances and disposable saves; log native/model agreement and remaining limits before closing the phase.

### 7. Simulation, tests, tuning and functional app results

**Purpose:** make shared hardware and software produce consistent meaningful outcomes.

**Scope:** effective clocks/voltage/memory timings, temperature/load/power/throttle/condition/failure, fan curves/control, airflow/thermal/power/noise tools, benchmark and OCCT run identity/progress/results, graph/sensor semantics, hardware-info and tuning app effects, relevant app/minigame outcomes where they mutate PC state. Tie fan/RGB/LCD readings to accepted simulation inputs. Determine random/time inputs from evidence and owner policy.

**Exit:** both peers agree on run/config/result and terminal failure state across supported load/tuning cases; overlapping apps balance their load requests; closing/rejoining/pause does not double-apply load or results; displays reflect the accepted PC model.

**Audit starting points:** SW benchmark/OCCT/tuning/telemetry/failure/app factors; HW condition/fan control; SS clocks and callback suppression.

**Status: Gameplay checks passed.** The owner chose host-ordered failures and live GPU Tuner Apply/Reset, with live Fan Control curves shared on Apply and rejoin. Two-game runs verified CPU under-voltage and heat failures, power recovery, Fan Control, GPU Tuner and matching benchmark results. Fan curves follow the game's save behavior and late guests join ongoing tests idle. [Phase 7 audit](docs/audit/phase-7.md) · [Gameplay evidence](docs/needs_testing.md)

#### 7a. Focused audit

- **Status:** Complete (decompile only).
- **Outcome and audit IDs:** simulation state, time/random inputs, failure paths, load sources, tuning app writes and fan-control persistence (SW-010–SW-016, SW-020–SW-022, SW-040–SW-047, SW-053).
- **Evidence:** [phase 7 audit](docs/audit/phase-7.md). Runtime checks still needed: Fan Control curve persistence in solo Free Build, BSOD with `Force` on a guest sim.

#### 7b. Host-ordered failures

- **Status:** Implemented in 0.20; owned runs sim-1 (host and guest failures) and sim-4 (a real `GPU_HEAT` from an overclock) passed.
- **Outcome:** a shared PC blue-screens once, on both games, for the host's reason (owner decision 1).
- **Scope:** command 14 `Simulation` step `Failure` (host only). Host: a postfix on `ComputerSim.EmergencyShutdown` that turned `m_bsodActive` on queues the failure; `Update` submits it. Guest: a prefix holds back the game's own non-forced failures on shared PCs; the accepted failure runs `EmergencyShutdown(reason, Force: true)` inside `NativeProjection` once that PC's sim is running (waits up to 10 s). Nothing saved (the sim isn't saved).
- **Validation:** model tests (host only, PC benched, reason range); acceptance cases 1–3 and 7.

#### 7c. GPU Tuner through the BIOS command

- **Status:** Implemented in 0.20; owned runs sim-1 (host) and sim-2 (guest) applied once, live, on both. Reset and a real mirrored Apply click not yet run.
- **Outcome:** GPU Tuner Apply/Reset change the PC's BIOS config once, host-ordered, without a restart (owner decision 6).
- **Scope:** `BiosChange` gains a `Live` flag. `GPUTuner.OnApply` (one native function with its button lambda) and `OnReset`: a replayed click does nothing; the clicker's game builds the target config from the tuner and requests it; the accepted change writes the config and calls `AirflowSim.RefreshSimData` instead of restarting.
- **Validation:** model test for the live flag round trip; acceptance case 4.

#### 7d. Fan curves

- **Status:** Implemented in 0.20; owned runs sim-1, sim-2 (real clicks) and sim-4 (late join, radiator fans) passed.
- **Outcome:** the fans' live curves match after Apply, presets or Defaults on either game (owner decision 2).
- **Scope:** command 14 step `Fans` (any actor at that PC's monitor): every controllable fan's `FanControlDataSaveContainer` keyed by native part path + index on the part. Sent by the clicker's game after `FanControlApp.ApplySetting` (not a replay). Applied with `FanControlData.RestoreSaveData` and `AirflowSim.RefreshSimData`; an open Fan Control app is refreshed. The host re-sends every PC's curves when a guest presence arrives (late join). Curves stay unsaved, like solo (owner decision 5).
- **Validation:** model tests (codec limits, validation); acceptance cases 5–6.

#### 7e. Two-game checks and phase close

- **Status:** The gameplay checklist passed in owned runs through 0.46. [Results](docs/needs_testing.md#tests-tuning-and-failures-phase-7-7e)
- **Scope:** run the [acceptance cases](docs/audit/phase-7.md#acceptance-cases-two-games) with two owned instances and disposable saves; record results (owner decisions are recorded).

### 8. Durable Free Build saves and complete core rejoin

**Purpose:** prove the standard build path survives leaving, saving and restarting.

**Scope:** coherent snapshots across all state implemented in phases 2–7; manual/autosave ownership, schema/version and safe restore; loaded-world admission, guest reconnect, host-alone resume, operation cleanup and full baseline/delta reconciliation. Add recovery tests for interrupted transfers, installs, boot and running tests. Every later phase must extend this persistence/restoration coverage when it adds state.

**Exit:** save/load, guest rejoin and fresh-process resume preserve the same supported PCs/inventory/software/config/results without duplication, stale-world events or interference with solo saves; active-operation behavior follows policy and is evidenced.

**Audit starting points:** SS snapshot/persistence/recovery; CP codec/save/load; every earlier phase's state inventory.

**Status: Gameplay checks passed.** The host's pause-menu Load and Reset are supported. Two-game runs covered a dropped guest, interrupted saves, backup recovery, a 39-PC world and a fresh build through cold Continue and rejoin. Steam rejoin is owner-confirmed. [Phase 8 audit](docs/audit/phase-8.md) · [Gameplay evidence](docs/needs_testing.md)

#### 8a. Focused audit

- **Status:** Complete (code, decompile and offline measurement only).
- **Outcome and audit IDs:** state inventory for phases 2–7 and gaps G1–G10 (SS-006, SS-009, SS-020, SS-022, SS-025, SS-031–SS-035, SS-040, SS-042; CP-022, CP-024–CP-026, CP-055–CP-059).
- **Evidence:** [phase 8 audit](docs/audit/phase-8.md); 595/595 model/network checks on 0.20.

#### 8b. Save integrity

- **Status:** Implemented in 0.21; backup restore, a real interrupted save and fresh-process Continue passed in owned runs (p8a, p8d–p8h). A world over 35 PCs is model-tested only.
- **Outcome:** a world can't outgrow its save, and one interrupted save never makes a world unloadable.
- **Work:** compress the world state in the sidecar and snapshot mark and raise the limit (G1: about 29 KB per built PC against a 1 MB limit); keep the previous pair as a hidden backup (owner decision 4); Continue and Load check the pair and fall back (G4); the main menu says why an Exit didn't save (G9). Version 0.21; 0.16–0.20 pairs stay readable.
- **Completion evidence:** `Protocol.PackState`, sidecar layout `PC2PAIR2`, `CoopSaveBackups`, `CoopSaves.KeepBackup`/`RestoreUnreadable`/`NewestReadable`; `PersistenceTests`.
- **Acceptance:** model tests for a stale sidecar, fallback, a state near the new limit; acceptance cases 4–5.

#### 8c. In-world save, load and reset

- **Status:** Implemented in 0.21; host Load, Reset, Save copy and overwrite, and the guest's refusals passed in owned runs (p8b, p8c). Fixed there: a duplicate hook on one native function, and an overwrite that wrote a new file named after the world's display name.
- **Outcome:** the pause menu's Load, Free Build Reset and Save can't leave a game off the shared stream (G2, G3, G5). Owner decisions: the host's Load and Reset reload both games like `/sync`; a guest's Save, Load and Reset are refused; Save under a new name stays a saved copy.
- **Completion evidence:** `CoopSaveMenus.cs` hooks, `CoopController.StartWorldSwitch` on the sync path, guest `CreateSaveGame` skipped.
- **Scope (decompile):** `LevelLoadPersistency.LoadGameFromSaveLoadMenu`, `ResetFreebuild` (`FreebuildOptions` reset lambda), `SaveLoadMenu` save path on the guest.
- **Acceptance:** acceptance case 6 on both games.

#### 8d. Save formats

- **Status:** Implemented in 0.21 (model tests).
- **Outcome:** older and newer co-op saves fail with a clear message (owner decision 8: no migration). `CoopSavePair.VersionProblem`.

#### 8e. Rejoin

- **Status:** Implemented in 0.21; LAN Rejoin and position memory passed in owned runs (p8a–p8l). Steam Rejoin not run (needs two accounts).
- **Outcome:** a guest that left unexpectedly gets a Rejoin button (LAN or Steam), and a rejoining guest appears where it stood when it left (session message 14 `Spawn`; the host remembers positions while the world is loaded). The joined copy stays a hidden backup (owner decision 7).
- **Completion evidence:** `CoopRejoin.cs`, `CoopSession.SendSpawn`; spawn model tests.

#### 8f. Recovery tests

- **Status:** Model tests done (`PersistenceTests`, panel repair checks). In-game recovery cases 1, 3 (after the edit), 5, 7 (limit by model only) and 8 passed in owned runs; they found and fixed three ways a world became unloadable after a side panel or GPU came out (see the audit).
- **Outcome:** the eight recovery paths in the audit are covered by model tests where the network layer can express them and the owner's session where only the game can.

#### 8g. Two-game acceptance and phase close

- **Status:** The gameplay checklist passed through 0.55, including the 39-PC case and fresh build through Exit, cold Continue and rejoin. Steam rejoin is owner-confirmed. [Results](docs/needs_testing.md#saves-and-rejoin-phase-8-8g)
- **Acceptance:** [acceptance cases](docs/audit/phase-8.md#acceptance-cases-two-games) 1–7.

### 9. Cleaning, paste, pads and specialist bench tools

**Purpose:** synchronize maintenance and preparation that affect PC condition and cooling.

**Scope:** dust/cleaning and accumulation, paste/Q-tip application/removal, delid/clamp/heat/scrape/varnish/procedure state, thermal pads and related bench operation stages. Separate surface/progress/thermal outcome from tool gestures, particles, sounds and animation callbacks. Integrate new facts into saves and rejoin immediately.

**Exit:** committed condition/coverage/thermal state and required tool presentation agree; callbacks commit once; cancel/pause/disconnect during each tool family releases ownership and restores a coherent result.

**Audit starting points:** HW paste/dust/delid/pad/tool factors; PW animation callback/particle/audio factors; SW thermal consequences.

**Status: Gameplay checks passed for the supported tools.** Paste is set in place on both games. Delidding and water-cooling tables are exclusive and share finished inventory items. The Delidding table takes loose CPUs. Cleaning is deferred to Career and case modding follows phase 11. [Phase 9 audit](docs/audit/phase-9.md) · [Gameplay evidence](docs/needs_testing.md)

#### 9a. Focused audit and owner decisions

- **Status:** Complete (static decompile and mod source, no game run; owner answered all eight questions).
- **Outcome and audit IDs:** where each tool opens and what it saves; dispositions for HW-017–021, HW-056–058, HW-071, HW-076, HW-078, PW-008, PW-026, PW-029, PW-034, PW-058–061, PW-064, SW-013/014/043.
- **Completion evidence:** [phase 9 audit](docs/audit/phase-9.md); runtime checks R1–R7 listed there.

#### 9b. Tool tables: one player per table, case modding refused

- **Status:** Implemented (0.22), not tested in game.
- **Outcome and audit IDs:** command 15 `ToolBenchWorld` claims a delidding or water-cooling table per actor epoch; the other player gets "Someone is using the … table." and can't move the PC on it; case modding closes with a notice (PW-008, PW-026, PW-029; HW-056, HW-078).
- **Scope:** `ToolBenches.cs`, `NativeToolBenches.cs`, the `SetCurrentState` postfix, the tool-bench pickup/drop hooks.
- **Acceptance:** owner test 4–6 in the audit; model checks for claims, prompts, departure and mid-session join.

#### 9c. Thermal paste and Q-tip

- **Status:** Implemented (0.22), not tested in game.
- **Outcome and audit IDs:** command 9 gesture `Paste` (whole-PC claim); the other game sets each paste in place (HW-018, HW-019, HW-057, HW-071).
- **Scope:** `ComponentEdits.cs` (`PasteFact`, `EditResult.Pastes`), `NativeComponentEdits.Paste.cs`.
- **Acceptance:** owner test 1–2.

#### 9d. Cleaning

- **Status:** Implemented as a refusal (owner decision 2) until 0.64. Since 0.64 cleaning is shared as a result in Free Build and Career (17c, [0.64](docs/audit/phase-17.md#064-implementation-objectives-and-cleaning-17c)). Dust build-up happens in the host's day change; Client takes it with the day-end reload (17d, PW-034).

#### 9e. Inventory items with their own data

- **Status:** Implemented (0.22), not tested in game.
- **Outcome:** `PartVariants` (delid flag, water blocks, motherboard/radiator extras); installs carry the item's variant so the replay installs the same kind; the stock inventory binding leaves variant items out (a 0.21 binding still matches).

#### 9f–9g. Delid and water-cooling table results

- **Status:** Implemented (0.22), not tested in game.
- **Outcome and audit IDs:** at the end of a session, the inventory change (kinds out, whole items in) goes to the other game in chunks (HW-020, HW-021, HW-058, HW-076, HW-078). Pads and GPU paste are part of the finished item.
- **Acceptance:** owner test 4–5 and 7.

#### 9h. Save guard and tests

- **Status:** Model tests done (654/654, Release 0/0, deployed). The build profile is unchanged (see the audit: changing it would break saved profiles, and the paste flag's save writer is unknown).

#### 9i. Two-game acceptance

- **Status:** The supported paste and specialist-table checklist passed in owned runs. The Delidding table only takes loose CPUs, so the occupied-PC pickup case is inapplicable. [Results](docs/needs_testing.md)

### 10. Custom water cooling and pipe routing

**Purpose:** support complete custom cooling builds after ordinary assembly is stable.

**Scope:** blocks/pump/reservoir/radiator relationships, generated slots, loop membership, pipe/fitting endpoints and nodes, routing/edit/cancel, coolant selection/fill/drain/run/direction and supported physical/thermal effects. Follow actual game evidence; names alone do not establish leak/air-block mechanics.

**Exit:** complete and interrupted loops have matching topology, fittings, coolant/run state and derived presentation; removal/conflicts do not corrupt graphs; saves/rejoin rebuild dependencies in a verified order.

**Audit starting points:** HW water graph/save/bench-tool factors; SW thermal/flow input consumers; SS reconstruction order.

**Status: Gameplay checks passed for the supported loop edits.** Both players share pipes, coolant and water-cooling parts. The other game reloads the finished PC under the whole-PC claim. Finished specialist table items are covered in phase 9. [Phase 10 audit](docs/audit/phase-10.md) · [Gameplay evidence](docs/needs_testing.md)

#### 10a. Focused audit and owner decisions

- **Status:** Complete (static decompile audit), October 29, 2026.
- **Outcome and audit IDs:** native pipe, pipe removal, fill/drain and water part paths, and their saved form (HW-030–035, HW-074–075; HW-078 workbench left out by the owner).
- **Completion evidence:** [phase 10 audit](docs/audit/phase-10.md).

#### 10b. Shared water-cooling edits by PC reload

- **Status:** The supported gameplay cases passed in owned runs through 0.51. [Results](docs/needs_testing.md)
- **Outcome and audit IDs:** every in-PC custom water-cooling change is host-ordered and shown on the other game by reloading the finished PC (HW-030–035, HW-074).
- **Dependencies and decisions:** 4e/5 command 9 pipeline; the owner decisions above.
- **Scope and evidence:** gesture `Water`, record `Chunk` steps, `Rebuild` commit; `NativeComponentEdits.Water.cs`, `NativeObjectState.ReloadOnBench`, path-based settle identity.
- **Acceptance:** the phase 10 audit's acceptance list, in both directions.
- **Completion evidence:** native pipe routes and undo, fill and drain, blocks and pump/reservoir, RAM heatsinks, power effects and cold restore. [Run record](docs/audit/acceptance-2026-11-04.md)

### 11. PC customization, RGB and visual hardware configuration

**Purpose:** share the full PC appearance and its dynamic effects.

**Scope:** case paint/material/theme/stickers, saved primitives and brush strokes, position/rotation/scale/mirroring, customization identity/DLC resources, custom cable styles/materials/pins, LED strips/nodes/parent attachment, RGB effect modes/colours/direction/speed/phase, fan flipping/reverse-spin/blur and relevant custom asset references. Handle music/thermal effect inputs according to the accepted parity policy.

**Exit:** configuration and required visual output match during editing, after commit/cancel and after save/rejoin; customizations attach to the correct components; dynamic effects use the intended shared or personal inputs and clocks.

**Audit starting points:** HW customization/cable/LED/fan factors; SW GIF/content/lighting/music-driven effects; PW animation timing.

**Note (October 29, 2026):** the owner asked for LED strips (strips only) with phase 10. The strip tool (`LEDStripState`) has no creator in this build, and the owner confirmed it can't be opened in game. Strips in loaded PC records are preserved; there is nothing to share yet ([phase 10 audit](docs/audit/phase-10.md#led-strips-phase-11-finding)).

**Status: Gameplay checks passed for the supported controls.** Both players tested finished case designs, table switches, Lighting controls and Cable app purchases. Design editing is exclusive and shares the finished design. Lighting follows the host's effect clock. The LED strip tool is unreachable in this game build. [Phase 11 audit](docs/audit/phase-11.md) · [Gameplay evidence](docs/needs_testing.md)

#### 11a. Focused audit and owner decisions

- **Status:** Complete (static decompile and mod source, no game run; owner answered all seven questions).

#### 11b–11c. Case designs and the case-modding table

- **Status:** Implemented (0.23), not tested in game.
- **Outcome and audit IDs:** command 15 `CaseModding` tool and host-given design numbers (canonical leave); the other game replaces the design and reloads the PC on the table (HW-036–039, HW-061–064, HW-077; PW-008, PW-029).

#### 11d–11e. Lighting

- **Status:** Implemented (0.23), not tested in game.
- **Outcome and audit IDs:** command 16 `Lights` (live lights, presets, peripherals), copied into the other game's light objects; phase 6's record adoption keeps the live light objects; a Lighting open for someone else doesn't take over the view (HW-042, HW-045, HW-050, SW-012).

#### 11f. Cable app purchases

- **Status:** Implemented (0.23), not tested in game.
- **Outcome and audit IDs:** command 16 `Purchase` (new cable kinds and inventory items); the mirrored Buy click is skipped (HW-026, HW-027, SW-049).

#### 11g. Effect clock

- **Status:** Implemented (0.23), not tested in game: command 16 `Clock` from the host (HW-067, PW-070).

#### 11h. Table switching

- **Status:** Implemented (0.23), not tested in game: command 15 `Switch`, refused while the other player uses that table.

#### 11i. Tests and version

- **Status:** Done: **677/677**, Release 0/0, deployed (0.23 reads 0.22 saves).

#### 11j. Two-game acceptance

- **Status:** Supported case modding, Lighting and Cable app cases passed in owned runs through 0.51. [Results](docs/needs_testing.md)

### 12. Workshop environment, remaining Free Build apps and content

**Purpose:** complete the playable Free Build space around the PCs.

**Scope:** decorator/furniture/desk/material/prefab changes, AR preview versus commit, company plate, doors/lights/ceiling fans, seasonal decorations/clocks/traffic/ambience as selected; remaining relevant tablet apps, notes/music/catalogue/customization views and peripheral variants. Implement the approved custom wallpaper/GIF/theme/PC import/export transfer boundary. Expand workshop/DLC support at the point approved by the owner, after the baseline workshop works.

**Exit:** room changes preserve PC/bench/input associations, async swaps cannot restore obsolete state, world presentation matches the chosen scope, content availability/fallbacks are defined, and all new supported facts survive save/rejoin.

**Audit starting points:** PW room/environment factors; SW remaining app/capture/content factors; HW catalog/peripheral variants; CP local theme/sharing boundaries.

**Status: Gameplay checks passed in the default workshop.** Two-game runs covered the Decorator claim and live room updates, lights, MSI wall colour and pulse, wallpapers, and real PC imports. The audit records the remaining content and presentation boundaries. [Phase 12 audit](docs/audit/phase-12.md) · [Gameplay evidence](docs/needs_testing.md)
- Owner decisions:
  - decorating shared, one decorator at a time;
  - light switch and ceiling fans shared;
  - seasonal decorations shared, with the host's season;
  - music, clocks, traffic, notes and GIF capture personal;
  - custom and Windows wallpapers sent and kept with the world (8 MB limit);
  - PC import shared, export personal;
  - I ran owned two-game checks.
- Tasks:
  - 12a, the audit: complete.
  - 12b decorating, 12c lights and season, 12d wallpapers, 12e import: implemented in 0.24 (command 17 `WorkshopWorld`, `PcLifecycle` `Import`).
  - 12f music: not needed (music stays personal).
  - 12g: **706/706**, Release 0/0, deployed; 0.24 loads 0.23 saves.
- 12h: the initial owned runs covered lights, Decorator, wallpapers and import. Follow-up runs used the actual cupboard browser, confirmed restored room changes and exercised the MSI wall picker in both directions. The Free Build workshop has no seasonal switches. [Run record](docs/audit/acceptance-2026-11-04.md)

### 13. Remote player detail, animations, screens and audio parity

**Status: In progress.** The player-model stage is complete. The owner confirmed Mannequiny's relaxed idle, fitted carry grip, workbench, tool-table and monitor poses and their return to locomotion in co-op. [Player model](docs/playermodel.md)

**Purpose:** finish the small visible and audible details across supported Free Build actions.

**Scope:** audit existing character/NPC assets first and use a suitable existing rig if available; resolve a fallback with the owner if none is suitable. Implement approved body/head/gaze/tool poses while retaining pass-through players, activity/carry attachments, movement/footsteps, personal tablet physical display/orientation visible remotely, component/screw/latch/plug/tool clip phases, callback separation, boot/display/benchmark/GIF animations, particles, one-shot/looped audio and fan/RGB/ambient/music phase parity and cleanup. Audit real asset/controller/event bindings before choosing replay hooks.

**Exit:** every supported action has the required observer presentation; replicas do not trigger duplicate gameplay; pause/rejoin/cancel/despawn stop or catch up effects correctly. Personal settings and any intentionally local behavior match the recorded owner decisions.

**Audit starting points:** PW presentation register; HW physical transient effects; SW screen/graph/video/GIF and dynamic effect factors; extracted asset evidence.

### 14. Free Build completeness, faults and performance acceptance

**Status: Skipped for now by owner decision, November 8, 2026.** Phase 15 may proceed. The gameplay checklist and the 39-PC run remain inputs when this phase resumes. The release audit, fault and performance checks, and two-machine pass remain open. [Gameplay evidence](docs/needs_testing.md)

**Purpose:** finish Free Build release validation.

**Scope:** reconcile every Free Build-relevant audit entry against implemented/tested/partial/intentionally-local/deferred disposition; exercise independent and same-PC work, late join, save/restart, content mismatches, failed loads, packet faults and disconnect at commit. Measure busy-world bandwidth/frame time/snapshot size and investigate observed bottlenecks. Complete the relevant V-01–V-19 cases with repeatable evidence, including a two-machine pass.

**Exit:** every required Free Build feature meets its acceptance cases and performance expectations; no unresolved integrity/restore blocker remains; approved deferrals/local choices are explicit; tracker and evidence agree. Required unrun native/two-machine cases keep the phase in validation when it resumes.

**Audit starting points:** all Free Build dispositions, source/asset coverage gaps and the verification backlog.

## Career implementation and testing order

Implement the statically evidenced Career sync across 15–17 and run the build and model checks before the first end-to-end gameplay sweep. Host Career is visible while it is built (owner decision, November 8, 2026). During that sweep, use isolated saves and compare both games to identify missing native paths, reachability, state projection and visible results. Fix and rerun the affected cases before marking them passed. Use a narrowly scoped probe earlier only if a missing native boundary prevents safe implementation, and record what the probe establishes. [Career checklist](docs/career-testing.md)

### 15. Shared career model, progression and mode initialization

**Status: Focused audit and planning.**

**Purpose:** add career to the proven Free Build synchronization foundation.

**Scope:** re-audit actual career/New Game Plus reachability, initialization/migrations and owner scope decisions; mode/difficulty/content compatibility, career record identity, cash/overdraft/ledger/shares/XP/level/unlocks/reputation and owned inventory/PC provenance. Establish calendar/day identity and progression prerequisites needed by economic transactions. Extend the co-op persistence schema and restore coverage.

**Exit:** career starts/loads with one agreed logical model according to the chosen personal/shared boundaries; award/spend mutations are attributable and replay-safe; progression/unlocks and saved references agree across restore/rejoin.

**Audit starting points:** CP mode/finance/progression/inventory factors; SS ownership/schema; Free Build persistence contracts.

| Task | Work and completion condition |
| --- | --- |
| **15a. Focused audit and scope** | **Static pass recorded.** Mode/load and save paths, safe sync reuse, and owner decisions are in the [phase 15 audit](docs/audit/phase-15.md). Asset, first-load and layout checks remain for runtime. |
| **15b. Mode-aware host, join and saves** | **Coded in 0.58, not run in game.** [0.58 implementation](docs/audit/phase-15.md#058-implementation-mode-aware-host-join-and-saves-15b-and-the-two-host-rows-15d). CP-001, 024–026, 028, 055–059. Carry mode, campaign identity and native scene through `CoopController`, `CoopRunner`, `CoopSaves` and admission. Add the host-only new Career path and exact paired restore. Model tests cover legacy Free Build, mismatches, stale loads and backup isolation. Complete after New, Continue, Load, `/sync` and join/rejoin pass for both modes. |
| **15c. Shared Career facts and inventory** | **Coded in 0.59, not run in game.** [0.59 implementation](docs/audit/phase-15.md#059-implementation-shared-career-facts-and-owned-items-15c). CP-007–009, 012–014, 030–042. Register Career state and typed mutations with `WorldSync`. Bind the wallet, ledger, day, progression and owned items to native state. Use item IDs and reservations in reused building and tool paths. Complete when duplicate items, exhausted stock, rejoin and cold restore preserve exact identity, condition, provenance and balances. Phase 16 consumes this model for trades. |
| **15d. Career and Free Build menu rows** | **Rows coded in 0.58, not run in game.** CP-001, 026, 059. Wire two rows into the mode-aware host flow from 15b. Keep independent save lists and a common Join and Options. Fit the list and side card at supported sizes. Complete after two-mode hover/focus, controller/keyboard, no-save/has-save, cancel and resize checks pass. |

### 16. Career shopping, deliveries, markets and PC sales

**Purpose:** synchronize career transactions without losing or duplicating money and items.

**Scope:** stock/catalog/prices/discounts, carts/checkout/shipping/orders, transit/delivery scheduling/packages/opening/returns where evidenced, PC Bay/market offers, retail valuation/listings/sales and transaction-ledger effects. Integrate accepted career inventory/wallet semantics and prerequisite day/calendar behavior.

**Exit:** accepted transactions update quote/payment/order/item ownership exactly once; stale offers, simultaneous purchases, retries and interrupted delivery/opening restore coherently; displayed prices and records match the accepted model.

**Audit starting points:** CP commerce/delivery/market/retail/ledger factors; PW package/PC location; SS cross-domain settlement.

| Task | Work and completion condition |
| --- | --- |
| **16a. Focused economy audit** | **Static pass recorded; callbacks traced November 8, 2026.** [Phase 16 audit](docs/audit/phase-16.md) covers checkout, delivery and PC Bay entry points, with the [callback trace](docs/audit/phase-16.md#callback-trace-16a-follow-up). Package open/claim and refunds are traced with 16c. |
| **16b. Shared cart, quote and checkout** | **Coded in 0.60, not run in game.** [0.60 implementation](docs/audit/phase-16.md#060-implementation-shared-carts-checkout-and-part-sales-16b). CP-010, 017, 043–050. Bind each shop's cart, quote and delivery selection to the host order pipeline. Settle payment, stock, cart and goods together, including immediate and cable purchases. Complete when both actors' successful purchases, stale quotes, low funds and duplicate replays conserve cash and inventory. |
| **16c. Order and package lifecycle** | **Coded in 0.61, not run in game.** [0.61 implementation](docs/audit/phase-16.md#061-implementation-deliveries-packages-and-job-notes-16c), with physical job notes (owner decision). CP-009, 011, 049–051. Use the day identity from 15c and integrate with the day transaction in 17d. Implement transit, delivery, package pickup/place/open, recoverable custody and native refunds where reachable. Complete after both players can claim the same order exactly once and a carried package survives disconnect, cold Continue and rejoin without losing contents. |
| **16d. PC Bay and retail** | **Coded in 0.62, not run in game.** [0.62 implementation](docs/audit/phase-16.md#062-implementation-pc-bay-shares-shop-front-prices-and-game-made-pcs-16d), with game-made PCs and shares (owner decisions). CP-015–017, 052–054, 068. Identify offers and listings. Bind purchases and accepted sale results to funds, PC ownership, price/valuation, ledger and review facts. Complete after race, expiry, busy-PC, recovery and both actor tests pass. |

### 17. Career jobs, objectives, day flow and communications

**Purpose:** complete the actual career gameplay loop.

**Scope:** job generation/acceptance/subjobs/diagnosis/budget/deadline/results/collection, all relevant objective families and triggers, PC/note association, reward/review settlement, calendar/day changes/bills/penalties/deliveries, email/read/tag flags, notes, tutorials/onboarding/hints and workshop progression/travel. Include local/account achievement or sharing side effects only according to recorded policy and actual reachable behavior.

**Exit:** the supported full job/day loop converges on one outcome per transaction and progression event; day transitions coordinate deadlines/bills/deliveries/generation; UI follows the correct player/shared model; save/rejoin preserves the same career and operation state.

**Audit starting points:** CP job/objective/day/email/tutorial/achievement factors, including the objective-class inventory; earlier Free Build simulation/build/result events.

| Task | Work and completion condition |
| --- | --- |
| **17a. Focused jobs and day audit** | **Static pass recorded; owner questions answered November 9, 2026.** [Phase 17 audit](docs/audit/phase-17.md) ties job, day and cleaning paths to the existing pipeline, with the [job callback trace](docs/audit/phase-17.md#job-callback-trace-17b). Resolve the remaining objective bindings and day coroutine hooks in 17c–17d. |
| **17b. Job lifecycle and settlement** | **Coded in 0.63, not run in game.** [0.63 implementation](docs/audit/phase-17.md#063-implementation-shared-jobs-and-the-inbox-17b), with the live inbox, job lists and calendar (owner decision). CP-002, 004–006, 039–041, 063–067. Bind generated job and multi-job identity, customer PC/package/note references, job actions, results and rewards. Complete after both actors can accept and collect, one reward wins a race, and day/rejoin preserves job state. |
| **17c. Objectives and cleaning** | **Coded in 0.64, not run in game.** [0.64 implementation](docs/audit/phase-17.md#064-implementation-objectives-and-cleaning-17c) and the [objective trace](docs/audit/phase-17.md#objective-trace-17c): every shipped objective type reads the PC record or shared case, package and calendar data, which earlier phases share; dust was the gap. Cleaning is command 9 gesture `Clean` (each part's dust when the vacuum stops), in Free Build too. Each game keeps checking objectives; the host's result decides. CP-003–005, 062, HW-017. Dust build-up stays with the day end (17d). |
| **17d. Day transition and shop renovation** | **Coded in 0.65, not run in game.** [0.65 implementation](docs/audit/phase-17.md#065-implementation-end-day-bills-and-the-renovation-17d) and the [day and renovation trace](docs/audit/phase-17.md#day-and-renovation-trace-17d). The End Day ready check is command 22 `DayWorld`, and the host's End Day also waits for settled work. Bills and the renovation offer are `JobWorld` step Mail. The renovation is a host world change like /sync, with a fresh binding in `Stage_02_Workshop`. The day change itself stays with the host; Client reloads for the new day (owner decision). CP-012, 018, 028, 033–036, 042, 065–067. Complete after a day-edge race, interrupted day restore and both peers' arrival in the renovated workshop pass. |
| **17e. Inbox, notes, onboarding and account boundaries** | **Coded in 0.66, not run in game.** [0.66 implementation](docs/audit/phase-17.md#066-implementation-inbox-tutorials-and-achievements-17e) and the [inbox, tutorial and achievement trace](docs/audit/phase-17.md#inbox-tutorial-and-achievement-trace-17e). Inbox actions are `JobWorld` step Inbox; tutorials are command 23 `OnboardingWorld`, with the state and step either player moves; achievements are held while a game shows the other player's action, and each game checks the business milestones. The Notes app's notes aren't saved by the game and stay local. CP-019–021, 029, 061, 070. Project saved flags/tags/notes and physical references while keeping UI selection local. Wire shared onboarding from eligible actors and guard personal Steam/account effects. Include first-day onboarding, native skip where supported and reconnect in acceptance. |

### 18. Career recovery and full co-op acceptance

**Purpose:** prove the complete supported game scope and close the implementation audit.

**Scope:** re-audit all CP/SS factors and remaining shared Free Build interactions under career; verify fresh-process resume, guest rejoin, migrations, day/transaction/job interruptions, mode/workshop changes and approved external-content/account boundaries. Exercise simultaneous low-funds purchases, last-item conflicts, repeated job settlement, saves during operations and long sessions across both machines. Record any unsupported legacy/DLC/reachability case explicitly rather than infer it works.

**Exit:** the intended career loop, persistence and presentation pass the documented acceptance matrix; every audit entry has an evidence-backed disposition and any later work is explicitly scoped; sync-progress reflects actual synced/partial/not-synced status.

**Audit starting points:** all domain reports, phase-focused audits and the full verification backlog.

| Task | Work and completion condition |
| --- | --- |
| **18a. Fault and save recovery sweep** | **Coded in 0.67, not run in game.** [0.67 implementation](docs/audit/phase-18.md#067-implementation-fault-and-save-recovery-sweep-18a) and the [Career factor outcomes](docs/audit/phase-18.md#career-factor-outcomes-18a): Career fault model tests on both games, a save that waits for the client's running job actions, and an interrupted renovation's save that binds afresh. The runtime half of this row moves to 18b. CP-024–028, 055–059, SS generation/order/save factors, V-14–18. Run the [phase 18 audit](docs/audit/phase-18.md) matrix. Verify duplicate/stale requests, disconnect at irreversible boundaries, bad pairs, cold resume and old Free Build pair compatibility. |
| **18b. Full two-game loop and gap fixes** | Run the [Career checklist](docs/career-testing.md) on isolated saves with both actor roles, Direct IP and Epic, two machines, contention, busy days, Free Build regressions and performance measurements. File and retest observed gaps. Close Career only when the supported loop passes and each remaining factor has an evidence-backed disposition. |

## Coverage rule for focused subplans

The 318 audit entries are a source index for requirements, not 318 equally weighted implementation tasks. At the start of each phase, select exact factor IDs from the relevant reports and map each to a focused task or an explicit dependency/disposition. Source-index rows marked automatic-only still require investigation when their class/mutation path enters scope. Derived visuals and personal settings need explicit dispositions; they must not disappear between the broad audit and implementation.

Phase 14 retains the remaining Free Build release checks. Final Career acceptance checks the complete supported Career scope, including reuse of the Free Build mechanics. Record remaining evidence gaps against their owning phase and distinguish static evidence from runtime verification.

## Focused task format — populate after that phase's audit

For phase **N**, append headings **Na**, **Nb**, **Nc** in dependency order under that phase after its focused audit. For example, the first phase produces **1a, 1b, 1c**, and the second produces **2a, 2b, 2c**. These are naming examples, not prewritten tasks.

Each task records:

- **Status:** Not started / Auditing / Ready / Implementing / Validating / Complete / Blocked by a named decision or evidence gap.
- **Outcome and audit IDs:** the concrete behavior and exact factors addressed.
- **Dependencies and decisions:** prerequisites and relevant accepted owner choices.
- **Scope and evidence:** affected files/objects/native paths and limits of what was verified.
- **Work:** the focused implementation steps produced by the audit.
- **Acceptance:** logical and visual cases, including conflict/interruption/restore where relevant.
- **Completion evidence:** changes, checks/results, remaining gaps and tracker rows updated.

Keep the current focused subplan and its evidence beside its numbered phase. Keep detailed investigation in the linked phase audit so the roadmap remains readable.
