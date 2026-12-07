# Four-player co-op architecture plan

Accepted December 3, 2026. Audit baseline `d69de6e`, mod 0.114, game build `92d05e5a`. The owner observed shared screw motion and side-panel removal in two local games on 0.115. Full two-player acceptance remains open.

Keep the host-authoritative world model, stable object IDs, ordered changes, and snapshot/replay recovery. Extend the session to one host and three guests. Replace whole-PC reservations where the game can safely support simultaneous screw work. Keep the native game responsible for part installation, jobs, commerce, and app behavior, with the host deciding shared outcomes.

The acceptance target is four players turning four distinct screws on the same panel at the same time. Each player sees all four screws move. Two players reaching for one screw contend for that screw, and the panel can move only after every required screw and native dependency is ready. The same screw implementation must serve GPU mounts, case panels, screw-held latches, and other supported screw types in Free Build and Career.

## One screw implementation

Use the existing PC and assembly resource IDs for each bound screw. Share one implementation for acquiring a screw, turning it, publishing visible progress, confirming a tight or loose endpoint, and releasing it. Bind a screw to the work that requires it so the host can validate the current assembly, direction, dependencies, and actor. Audit generated hardware against the existing identity rules. In particular, PCI bracket screws and screws under a fitted PCI lock are currently excluded from the manifest. Verify stable identities through remove, refit, and reload before enabling those paths. [Assembly binding](../src/PCBS2Coop.Plugin/NativeAssembly.cs#L489)

Scope the native adapter to the current action. The traced standard install, simple screw, and water-cooling states all reach `Screw.Tighten`. The call changes one screw and returns its completion. The surrounding state chooses the screw, tracks pending and finished screws, and advances the part or tool. Those workflows can share the turn implementation while each supplies its required screw set and completion behavior. Distinguish player-driven manual or automatic turns from setup, load, and projection calls so an applied turn cannot submit itself again. [Native action research](research/action-replay.md) · [Standard edit replay](../src/PCBS2Coop.Plugin/NativeEditReplay.cs)

| Shared action | Host decision and native result |
| --- | --- |
| Start a turn | Validate the actor, work state, screw binding, direction, and blockers. Grant one actor the screw while compatible turns on other screws may proceed. |
| Show a turn | Send progress associated with the accepted turn. Project it into the bound native screw on each game. Drop stale progress after the claim ends or the screw is rebound. |
| Finish a turn | Confirm the endpoint in host order and advance the relevant native pending/completed bookkeeping. Duplicate or late reports must leave the same result. |
| Finish the panel or part | Check all required endpoints and remaining blockers. Order one native completion, then verify the host's settled topology. A single player's last local turn cannot complete the part early. |
| Run auto-screw | Use the same claims and completion rules. An automatic turn cannot take a screw from someone actively turning it. |

Use individual screw claims where dependencies allow. Keep PC movement and operations that can rebuild or replace the same assembly exclusive while work is active. A parent operation that would remove or invalidate a screw conflicts with work on that screw. The current resource conflict model is a starting point. Whole-case cleanup such as cable reconnection and slot rebuilding must settle without overwriting a different player's work before overlapping part edits are enabled. [Resource claims](../src/PCBS2Coop.Network/AssemblyResources.cs#L109) · [Panel claims](../src/PCBS2Coop.Network/CasePanels.cs#L95) · [Native cleanup risks](research/action-replay.md#two-players-on-one-pc)

### Extend coverage by native workflow

Move the common turn lifecycle out of the panel command so the standard part-edit path can use it. The adapter for `InstallingPartState` should take its actual screw list and map each required fastener to the existing assembly IDs. The shared module owns turns, claims, progress, and confirmed endpoints. The native state owns what happens next, including cables, inventory, blockers, placement, and completion. A GPU, PSU, fan, or other part using that state can qualify with the same adapter once its bindings are stable. Generated PCI bracket screws and standoffs need binding evidence before they qualify.

Prove ordinary hardware with the same adapter on both install and removal. Use one GPU with cables and an adapter, one standard mounted part, and a motherboard with standoffs to exercise distinct dependencies. Add separate adapters for `SimpleScrewState` and water-cooling workflows when those native states own different completion logic. Keep the existing single-editor path available when a required screw has no reliable binding. Check the early-completion gate, native changes on both games, and save/rejoin once for each distinct workflow and binding family. [Action replay research](research/action-replay.md)

### Interrupted work and saves

- Releasing the action button partway through a turn leaves the screw at its current position while the work remains valid. Keep that behavior so either player can continue it. On cancellation or departure, restore that screw to its last confirmed endpoint and release the abandoned claim. Keep completed turns by every player, including the departing player, and let other players continue work that is still valid.
- Include confirmed screw endpoints in the state used for joins and saves. Reapply them to the native bindings before the PC becomes interactive, and verify both the screw pose and the native completion gate. A phase 4 probe found that a directly moved screw reset during reload, so native save bytes alone cannot establish this behavior. [Reload evidence](audit/phase-4.md#subsequent-native-evidence)
- At a native attachment or removal boundary, capture a coherent native record and sidecar together. Prove the path for saving with only some screws complete, as well as cold Continue, guest rejoin, and a late join while turns are active. The partial turn of a disconnected actor does not become a saved endpoint.
- Follow the existing sidecar version rule. If the new state requires a format bump, the owner accepts that older co-op worlds will require a fresh start. Explain the cutoff in the changelog and load refusal. Use the existing exact-format loader and keep solo saves outside co-op. [Versioning](../AGENTS.md#versioning) · [Paired saves](../src/PCBS2Coop.Network/CoopSavePair.cs)

## Extend the session to four players

Keep one host revision stream. Give each peer an authenticated actor assignment, request sequence, acknowledgement state, snapshot transfer, and admission status. Route outcomes to the submitting peer and send accepted world changes to each applicable peer. A slow joiner must catch up from its own snapshot mark while admitted players keep working. Generalize actor identity and routing across direct IP, Steam, and Epic, including their lobby and connection limits. [Transport interface](../src/PCBS2Coop.Network/ISessionTransport.cs) · [Session](../src/PCBS2Coop.Network/CoopSession.cs) · [World ordering](../src/PCBS2Coop.Network/WorldSync.cs)

Move guest-specific state to the corresponding actor or connection. This includes activity and claims, avatars and pointers, carried PCs and packages, and Career readiness. On departure, recover custody and release only that actor's resources. Preserve the other players' activity and their place in the world stream. Audit End Day against multiple ready marks and test joining, leaving, and new work during the check. Host departure still ends the session. [Activity](../src/PCBS2Coop.Network/ActorActivity.cs) · [Career readiness](../src/PCBS2Coop.Network/DayWorld.cs)

When the host's world is healthy, repair one guest by giving it a fresh snapshot and replaying accepted changes from that snapshot's position. The host and other guests keep playing in the same generation. Keep whole-world `/sync` available for faults that require the host to settle and reload its own world. [Current resync flow](../src/PCBS2Coop.Plugin/CoopSync.cs)

## Keep native domain hooks and desktop mirroring

Keep host-validated actions at native boundaries for jobs, payments, checkout, and BIOS settings. Keep desktop mirroring for clicks, pointers, typing, and window motion where players need to see them. Suppress repeated business effects from injected events. Use the virus job as a focused check of this boundary. Native scan animation can run locally, while a confirmed cleanup outcome should remain correct even if one player misses a mirrored click or looks at a different window. Verify guest-started cleanup and simultaneous Collect before changing that path. [Desktop behavior](audit/phase-6.md#mirrored-desktop-input-019-november-1-2026) · [Jobs and objectives](audit/phase-17.md) · [Career recovery evidence](audit/phase-18.md)

## Implementation order and acceptance

| Step | Completion evidence |
| --- | --- |
| **1. Prove two-player shared screws** | Two players turn different screws on one panel, compete for one screw, and see each other's work. The panel waits for every required screw and completes once. Repeat with roles swapped, both turn directions, a released hold, an interrupted turn, auto-screw, and a save with some screws complete. Demonstrate the same implementation with a GPU and a screw-held latch before expanding the session. |
| **2. Expand the session and guest repair** | Exercise one host and three guests with independent admissions, a delayed snapshot, stale requests, and a departure during active work or while carrying an object. Demonstrate guest-only repair while other players keep editing. Recheck readiness and recovery with one guest loading or absent. Validate the affected transport paths using the existing compatibility rules. |
| **3. Verify four-player shared work** | Four players turn four screws on the same panel concurrently and see all four move. Repeat with a same-screw race, manual and automatic tools, early panel removal, interrupted work, late join, cold Continue, and guest-only repair. Cover native variants including PCI locks, standoffs, and reachable water-cooling screw paths before claiming those are supported. Run Free Build and Career regressions, including a first-virus-job payout and save/rejoin. |

Record model-test, native-trace, and visible-game evidence separately. The audit reran 1,032 automated checks and matched the deployed DLLs to 0.114, but added no new game run. Previous runs verified two-player manual screw completion and one Career payout. The four-player interaction, save/reload of confirmed screw endpoints, and 0.114 scanner pacing still need live verification. Record implementation and runtime results in the [sync tracker](sync-progress.md), [gameplay checklist](needs_testing.md), and [Career checklist](career-testing.md).
