# Career co-op acceptance checklist

How far a Career can be played in co-op, mission by mission, and the system cases that apply throughout.

> **Played through:** the opening tutorial and the first virus job (day 0, level 1), on builds up to 0.113.
>
> **Next:** the three showcase jobs, renaming the business and the first End Day.
>
> **Tasks:** 30 of 520 passed, 4 partial. **Missions:** 0 of 171 complete, 3 started.
>
> 0.114 changed how the first virus job ends and has not been played. 0.115 changed the co-op save format, so older test saves don't load and the next run starts a new Career.

| Status | Meaning |
|---|---|
| ✅ | Passed in a two-game session. |
| 🟡 | Partly passed, or fixed since and not played again. |
| ❌ | Failed. |
| ⬜ | Not tested. |

**What counts as passed.** Either player did it in a two-game session and the other game showed the same result. The evidence column names the run and, where recorded, the player who did it. A row passes only on a written record: an [audit](audit/phase-18.md) entry or a [CHANGELOG](../CHANGELOG.md) line. Testing each step from both roles belongs to the system cases in part B.

**Probe.** Runs marked *probe* used the test probe's shortcut for a click or hold, such as picking up a boxed PC or choosing a cable end. The game's own code ran on both games, but those steps have not all been played with ordinary mouse and keyboard input. The owner's runs (0.107–0.113) used ordinary input.

**Order.** Story jobs unlock by level and once their earlier jobs are finished, and the game chooses each day's jobs from the unlocked ones, so missions within a level can come in any order. *After M##* names the missions that must come first. *Same PC as M##* means the customer brings back the PC from that mission. *Can expire* jobs can also be rejected. Every job's tasks, rewards and customer PC are in the [Career job reference](research/career-jobs.md).

**How to record a result.** Use a disposable co-op save. Note the mod build, game build, who hosted, how you connected (Epic invite code or Direct IP), what both games showed, and the save. Mark the row and link the record.

[Roadmap](../plan.md#career-implementation-and-testing-order)

## Part A. Campaign

### Day 0: opening

The new Career starts in the starting workshop with Uncle Tim's tutorial (`NewStartOnboarding`). It ends when the virus job is selected.

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M01** | **Opening tutorial** | 🟡 | |
| M01-01 | Host Career starts a new Career; the guest joins the same snapshot (day 0, cash −15, same tutorial and items) | ✅ | [0.74 sweep](audit/phase-18.md#076-autonomous-career-sweep-18b) |
| M01-02 | The opening intro plays; the first co-op save waits for it to end | ✅ | [owner, 0.107](../CHANGELOG.md#0108-november-30-2026) |
| M01-03 | Read Uncle Tim's note; it goes away on both games | ✅ | [0.70 run](audit/phase-18.md#070-fixes-from-the-third-in-game-sweep-run-18b), [0.76 sweep](audit/phase-18.md#076-autonomous-career-sweep-18b) (guest) |
| M01-04 | Tutorial cards come up once, for both players | ✅ | [owner, 0.108](../CHANGELOG.md#0109-november-30-2026) |
| M01-05 | Collect the GPU, then the PC, from the delivery area | ✅ | [0.76 sweep](audit/phase-18.md#076-autonomous-career-sweep-18b) (guest) |
| M01-06 | Take the PC to the workbench and start work | ✅ | [0.76 sweep](audit/phase-18.md#076-autonomous-career-sweep-18b) (guest) |
| M01-07 | Remove the side panel and its four screws | ✅ | [0.72 run](audit/phase-18.md#073-fixes-from-the-sixth-in-game-sweep-run-18b), [0.76 sweep](audit/phase-18.md#076-autonomous-career-sweep-18b) (guest) |
| M01-08 | Remove the PCI lock and both PCI covers | ✅ | [0.72 run](audit/phase-18.md#073-fixes-from-the-sixth-in-game-sweep-run-18b) |
| M01-09 | Install the GPU; the power adapter fits itself | ✅ | [0.76 sweep](audit/phase-18.md#076-autonomous-career-sweep-18b) probe, [owner, 0.108](../CHANGELOG.md#0109-november-30-2026) |
| M01-10 | Refit the PCI lock | ✅ | [0.79–0.80 sweep](audit/phase-18.md#079-slow-panel-fitting-18b) probe, [0.72 run](audit/phase-18.md#073-fixes-from-the-sixth-in-game-sweep-run-18b) |
| M01-11 | Plug the three GPU power leads | ✅ | [0.80 sweep](audit/phase-18.md#080081-avatar-shader-and-cabling-18b) probe |
| M01-12 | Refit the side panel and turn its four screws | ✅ | [0.80 sweep](audit/phase-18.md#080081-avatar-shader-and-cabling-18b) probe |
| M01-13 | Leave the workbench (neither player stuck in work mode) | ✅ | [owner, 0.109](../CHANGELOG.md#0110-november-30-2026) |
| M01-14 | Put the PC under the desk and power it on; the office PC boots | ✅ | [0.82 sweep](audit/phase-18.md#082-walking-input-and-career-evidence-18b) probe |
| M01-15 | Open e-mail and the inbox on the office monitor; both games list the same e-mails | ✅ | [0.83 sweep](audit/phase-18.md#083084-opening-tutorial-and-usb-transfer-failure-18b), [owner, 0.110](../CHANGELOG.md#0111-november-30-2026) |
| M01-16 | Select and accept Paint It Red | ✅ | [0.83 sweep](audit/phase-18.md#083084-opening-tutorial-and-usb-transfer-failure-18b) (host) |
| M01-17 | Open the accepted tab, select the virus job and press Go to PC; the tutorial finishes on both games | ✅ | [0.83 sweep](audit/phase-18.md#083084-opening-tutorial-and-usb-transfer-failure-18b) (host) |
| M01-18 | Save, cold Continue and guest join at the end of the tutorial | ✅ | [0.83 sweep](audit/phase-18.md#083084-opening-tutorial-and-usb-transfer-failure-18b) |
| M01-19 | Tutorial pointers and yellow outlines follow the other player's step | 🟡 | [owner, 0.109](../CHANGELOG.md#0110-november-30-2026); outlines missing after one load in [0.116](../CHANGELOG.md#0116-december-3-2026) |

| **M02** | **Help needed with virus** · `START_B_1`, G. Aubin · first-day tutorial | 🟡 | |
| M02-01 | The job is accepted by itself and shows on both games | ✅ | [0.83 sweep](audit/phase-18.md#083084-opening-tutorial-and-usb-transfer-failure-18b) |
| M02-02 | Pick up the job PC from the delivery area | ✅ | [0.85–0.91 sweep](audit/phase-18.md#085091-usb-transfers-and-first-virus-job-18b) probe (host), [owner, 0.112](../CHANGELOG.md#0113-december-1-2026) (host) |
| M02-03 | Take it to a workbench and start work | ✅ | [0.85–0.91 sweep](audit/phase-18.md#085091-usb-transfers-and-first-virus-job-18b) probe |
| M02-04 | Install the USB tool | ✅ | [0.85–0.91 sweep](audit/phase-18.md#085091-usb-transfers-and-first-virus-job-18b) |
| M02-05 | Plug the mouse, keyboard, monitor and power | ✅ | [0.85–0.91 sweep](audit/phase-18.md#085091-usb-transfers-and-first-virus-job-18b) probe |
| M02-06 | Power on and open the Virus Scanner | ✅ | [0.85–0.91 sweep](audit/phase-18.md#085091-usb-transfers-and-first-virus-job-18b) |
| M02-07 | Remove viruses (`Scan`): 715 files scanned and cleaned | ✅ | [0.85–0.91 sweep](audit/phase-18.md#085091-usb-transfers-and-first-virus-job-18b) (host) |
| M02-08 | The scan runs at the same speed and finds the same files on both games | 🟡 | fixed in [0.114](../CHANGELOG.md#0114-december-1-2026), not run |
| M02-09 | Leave the bench, carry the PC back and hand it in | ✅ | [0.85–0.91 sweep](audit/phase-18.md#085091-usb-transfers-and-first-virus-job-18b) probe (host) |
| M02-10 | The guest picks up the PC with the USB device in it | 🟡 | fixed in 0.90 and [owner, 0.112](../CHANGELOG.md#0113-december-1-2026), not run |
| M02-11 | The player who carried it back collects the pay: one payment, the PC is removed, the first-day tutorial finishes | ✅ | [0.93–0.95 sweep](audit/phase-18.md#092095-first-job-settlement-and-recovery-18b) |
| M02-12 | The other player also sees Collect, not Go to PC | 🟡 | fixed in [0.114](../CHANGELOG.md#0114-december-1-2026), not run |
| M02-13 | Save and cold Continue after collecting | ✅ | [0.93–0.95 sweep](audit/phase-18.md#092095-first-job-settlement-and-recovery-18b) |
| M02-14 | The guest drops out and comes back through the Rejoin button | ✅ | [0.98 run](audit/phase-18.md#096099-guest-menu-return-and-visible-rejoin-18b) (hash check after rejoin not collected) |

| **M03** | **My GPU needs water cooling** · `WC_GPU_SHOWCASE_1` · showcase job, no XP | ⬜ | |
| M03-01 | The job is accepted by itself and shows on both games | ⬜ |  |
| M03-02 | Custom water-cool GPU (`CWC_GPU`) | ⬜ |  |
| M03-03 | Tutorial guide (CWCGpuOnboardings) shows and advances on both games | ⬜ |  |
| M03-04 | The job finishes once on both games | ⬜ |  |
| **M04** | **Whipping the CPU into shape** · `OC_CPU_SHOWCASE_1` · showcase job, no XP | ⬜ | |
| M04-01 | The job is accepted by itself and shows on both games | ⬜ |  |
| M04-02 | Overclock the CPU (EASY) (`OverclockCPUEasy`) | ⬜ |  |
| M04-03 | Tutorial guide (OverclockingCPUOnboarding) shows and advances on both games | ⬜ |  |
| M04-04 | The job finishes once on both games | ⬜ |  |
| **M05** | **Rainbow Lights?** · `LED_SHOWCASE_1` · showcase job, no XP | ⬜ | |
| M05-01 | The job is accepted by itself and shows on both games | ⬜ |  |
| M05-02 | All RGB lights Green:RAINBOW:Walk (`Install_Rainbow_All_Walk`) | ⬜ |  |
| M05-03 | Tutorial guide (LightingAppOnboarding) shows and advances on both games | ⬜ |  |
| M05-04 | The job finishes once on both games | ⬜ |  |

| **M06** | **Rename the business** · milestone | ⬜ | |
| M06-01 | The rename tutorial (`RenameBusinessOnboarding`) starts after the showcase jobs | ⬜ |  |
| M06-02 | The new name shows on both games and survives save and Continue | ⬜ |  |
| **M07** | **End day 0** · milestone | ⬜ | |
| M07-01 | The guest marks ready; only the host can end the day | ⬜ | model tests only |
| M07-02 | One day change on both games: day 1, deadlines, new e-mails and jobs | ⬜ |  |
| M07-03 | Save and Continue before and after the day change | ⬜ |  |

### Day events

These come with the calendar, not with a level.

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M08** | **The tablet arrives (day 1)** · milestone | ⬜ | |
| M08-01 | Uncle Tim's e-mail and the tablet arrive once | ⬜ |  |
| M08-02 | The tablet tutorial (`TabletOnboarding`, with Paint It Red) shows on both games | ⬜ |  |
| M08-03 | Each player opens their own tablet; its e-mail and shop match the office PC | ⬜ |  |
| **M09** | **Rent, electricity and bank** · milestone | ⬜ | |
| M09-01 | Rent and electricity bills arrive once on both games | ⬜ |  |
| M09-02 | Either player pays a bill; the money goes once | ⬜ |  |
| M09-03 | An overdraft fee and a frozen account show the same on both games | ⬜ |  |
| **M10** | **Decorator (day 7)** · milestone | ⬜ | |
| M10-01 | The decorator tablet app opens on day 7 | ⬜ |  |
| M10-02 | Uncle Tim's free 500 decorator credit is granted once | ⬜ |  |
| M10-03 | Big Bob's and Regency discount e-mails arrive (level 6 and later) | ⬜ |  |
| M10-04 | Buying and placing decorations shows on both games | ⬜ |  |

### Level 1

From 100 XP. 2 story jobs. [Job details](research/career-jobs.md)

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M11** | **Paint It Red** · `CASE_BORED_1` | 🟡 | |
| M11-01 | Accepted in the opening tutorial (M01-16) | ✅ | [0.83 sweep](audit/phase-18.md#083084-opening-tutorial-and-usb-transfer-failure-18b) |
| M11-02 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M11-03 | Paint the case Red (`PaintCaseRed`) | ⬜ |  |
| M11-04 | Tutorial guide (PaintCaseOnboarding, TabletOnboarding) shows and advances on both games | ⬜ |  |
| M11-05 | Reply e-mail “Re: Paint It Red” arrives once on both games | ⬜ |  |
| **M12** | **BROKEN COOLER!!!** · `START_C_1` | ⬜ | |
| M12-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M12-02 | Replace the Air Cooler (`ReplaceCooler`) | ⬜ |  |
| M12-03 | Tutorial guide (AirCoolerOnboardings) shows and advances on both games | ⬜ |  |

### Level 2

From 295 XP. 6 story jobs. [Job details](research/career-jobs.md)

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M13** | **Level-up e-mails and new shop parts** · milestone | ⬜ | |
| M13-01 | The level-up e-mail arrives once and both shops list the new parts | ⬜ |  |
| **M14** | **Extra workbenches** · milestone | ⬜ | |
| M14-01 | Buy and place a second workbench; both players can use it | ⬜ |  |
| **M15** | **Calamity!** · `START_D_2` · after M02 · same PC as M02 | ⬜ | |
| M15-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M15-02 | Replace the HDD (`ReplaceHDD`) | ⬜ |  |
| M15-03 | Tutorial guide (InstallOSOnboarding) shows and advances on both games | ⬜ |  |
| **M16** | **PARTY TIME YES MATE** · `CASE_MATCHMY_1` | ⬜ | |
| M16-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M16-02 | Paint the case Green (`PaintCaseGreenNoGlass`) | ⬜ |  |
| M16-03 | Don't customise the glass (`DoNotCustomiseGlass`) | ⬜ |  |
| **M17** | **New CPU Needed** · `START_C_3` | ⬜ | |
| M17-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M17-02 | Replace the CPU (`ReplaceCPU`) | ⬜ |  |
| **M18** | **graphics upgrade?** · `START_D_1` | ⬜ | |
| M18-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M18-02 | Install any GeForce GTX 970 (`Install_970_GPU`) | ⬜ |  |
| **M19** | **Need a nice case** · `TEEN_1` | ⬜ | |
| M19-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M19-02 | Paint the case Yellow (`PaintCaseYellow`) | ⬜ |  |
| M19-03 | Don't customise the glass (`DoNotCustomiseGlass`) | ⬜ |  |
| **M20** | **Power... POWWEEERRRR!** · `START_D_3` | ⬜ | |
| M20-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M20-02 | Install ADATA XPG Core Reactor 650W (PSU_Adata_1) (`Install_600W_PSU`) | ⬜ |  |

### Level 3

From 1095 XP. 2 story jobs. [Job details](research/career-jobs.md)

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M21** | **Shop renovation** · milestone | ⬜ | |
| M21-01 | The renovation offer arrives at level 3 | ⬜ |  |
| M21-02 | Either player accepts; the cost is charged once | ⬜ |  |
| M21-03 | At the day's end the host's game renovates; both players arrive in the renovated workshop with the same PCs, storage and jobs | ⬜ |  |
| M21-04 | Save, Continue and guest join in the renovated workshop | ⬜ |  |
| **M22** | **PC Bay and Retail** · milestone | ⬜ | |
| M22-01 | The PC Bay (Spares'N'Repairs) and Retail apps open after the renovation, with their tutorials | ⬜ |  |
| M22-02 | Buy a PC Bay offer and sell a PC from the shop front; one sale, one payment | ⬜ |  |
| **M23** | **Sticking point** · `CASE_BORED_2` · after M11 · same PC as M11 | ⬜ | |
| M23-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M23-02 | Apply 6 stickers from Emojis (`ApplyStickersEmoji`) | ⬜ |  |
| M23-03 | Tutorial guide (ApplyStickerOnboarding) shows and advances on both games | ⬜ |  |
| M23-04 | Reply e-mail “Re: Sticking point” arrives once on both games | ⬜ |  |
| **M24** | **Assistance is required** · `START_B_2` | ⬜ | |
| M24-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M24-02 | Install ADATA Ultimate SU650 960GB (SSD_ADATA_8) (`Install_ADATA_Ultimate_SU650_960GB`) | ⬜ |  |

### Level 4

From 1495 XP. 5 story jobs. [Job details](research/career-jobs.md)

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M25** | **need upgrade to get content for my channel** · `START_C_2` | ⬜ | |
| M25-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M25-02 | PC can run fortnite_min (`PlayFortnite_min`) | ⬜ |  |
| M25-03 | Tutorial guide (WillItRunOnboardings) shows and advances on both games | ⬜ |  |
| **M26** | **ram?** · `TEEN_2` · after M19 · same PC as M19 | ⬜ | |
| M26-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M26-02 | 16 GB RAM or more (`16gigRAM`) | ⬜ |  |
| M26-03 | Remove viruses (`Scan`) | ⬜ |  |
| **M27** | **Arrrr!!** · `MMO_PLAYER_1` | ⬜ | |
| M27-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M27-02 | Install any GeForce GTX 1060-6GB (`Install_1060_GPU`) | ⬜ |  |
| **M28** | **Slap me with a burger...** · `BURGERBILL_1` | ⬜ | |
| M28-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M28-02 | Apply 1 x sticker Emoji_Burger (`ApplyStickerBurger`) | ⬜ |  |
| M28-03 | Apply 5 stickers from Foods (`ApplyStickersFood`) | ⬜ |  |
| **M29** | **Exciting sighting** · `BIRDMAN_1` | ⬜ | |
| M29-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M29-02 | 2000 GB storage or more (`Upgrade_2250gb`) | ⬜ |  |

### Level 5

From 2095 XP. 4 story jobs. [Job details](research/career-jobs.md)

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M30** | **I need a new SSD drive.** · `OS_CLONE_1` | ⬜ | |
| M30-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M30-02 | Install ADATA Ultimate SU650 480GB (SSD_ADATA_7) (`Install_ADATA_Ultimate_SU650_480GB`) | ⬜ |  |
| M30-03 | Clone the OS to the SSD (`CloneOS_SSD`) | ⬜ |  |
| M30-04 | Tutorial guide (CloneOSOnboarding) shows and advances on both games | ⬜ |  |
| **M31** | **upgrade needed please** · `ANIMALGIRL_1` | ⬜ | |
| M31-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M31-02 | 3DMark Time Spy score 2000 or more (`Benchmark2000`) | ⬜ |  |
| M31-03 | Tutorial guide (BenchmarkOnboarding) shows and advances on both games | ⬜ |  |
| **M32** | **Water fowl-up** · `BIRDMAN_2` · after M29 · same PC as M29 | ⬜ | |
| M32-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M32-02 | Replace the Motherboard (`ReplaceMotherboard`) | ⬜ |  |
| M32-03 | Replace the PSU (`ReplacePSU`) | ⬜ |  |
| **M33** | **We need a cuter computer!** · `HAIR_SALON_1` | ⬜ | |
| M33-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M33-02 | Paint the case Purple (`PaintCasePurple_WithStickers`) | ⬜ |  |
| M33-03 | Apply 4 x sticker Emoji_Heart (`ApplyStickersHeart`) | ⬜ |  |
| M33-04 | Don't customise the glass (`DoNotCustomiseGlass`) | ⬜ |  |

### Level 6

From 3495 XP. 5 story jobs. [Job details](research/career-jobs.md)

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M34** | **Generated jobs start** · milestone | ⬜ | |
| M34-01 | Generated jobs start to arrive; see [Generated jobs](#generated-jobs) | ⬜ |  |
| **M35** | **Camo Case…** · `BIRDMAN_3` · after M32 · same PC as M29 | ⬜ | |
| M35-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M35-02 | Apply case theme Camo_Green (`ApplyThemeCamo`) | ⬜ |  |
| M35-03 | Tutorial guide (ApplyThemeOnboarding) shows and advances on both games | ⬜ |  |
| **M36** | **There is more than my ovens getting hot in here....** · `USE_TABLET_1` | ⬜ | |
| M36-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M36-02 | Replace the faulty RAM (`ReplaceFaultyRAM`) | ⬜ |  |
| M36-03 | Faults hidden: diagnose (`Diagnose`) | ⬜ |  |
| M36-04 | Tutorial guide (ThermalAppOnboarding) shows and advances on both games | ⬜ |  |
| **M37** | **Need speed for thesis data set (urgent)** · `PHSYICS_STUDENT_1` · can expire | ⬜ | |
| M37-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M37-02 | Install Intel Core i7-6700K (CPU_Intel_34) (`Install_i7_6700K`) | ⬜ |  |
| **M38** | **NEW IDEA FROM DJ COMPUTER LOL** · `CASE_MATCHMY_2` · after M16 · same PC as M16 | ⬜ | |
| M38-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M38-02 | Cable colour Any,Green (`Cables_green`) | ⬜ |  |
| M38-03 | Tutorial guide (CustomCablesOnboardings) shows and advances on both games | ⬜ |  |
| **M39** | **From one IT pro to another...** · `ZOO_MAN_1` | ⬜ | |
| M39-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M39-02 | Install any Ryzen 5 Six Core 1600X (`Install_Ryzen5_1600X`) | ⬜ |  |

### Level 7

From 5090 XP. 12 story jobs. [Job details](research/career-jobs.md)

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M40** | **Old but still "lit"!** · `PERSON_7` · can expire | ⬜ | |
| M40-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M40-02 | All RGB lights Blue:MUSIC:All (`Install_Blue_Music`) | ⬜ |  |
| **M41** | **Custom Cable This Computer** · `CRAZY_CABLER_1` · after M38 | ⬜ | |
| M41-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M41-02 | Custom cables Red/Green/Blue (`Custom_cables_red_blue_green`) | ⬜ |  |
| **M42** | **big cat pattern** · `ANIMALGIRL_2` · after M31, M35 · same PC as M31 · can expire | ⬜ | |
| M42-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M42-02 | Apply case theme Leopard (`ApplyThemeLeopard`) | ⬜ |  |
| **M43** | **More heat** · `USE_TABLET_2` · after M36 · same PC as M36 · can expire | ⬜ | |
| M43-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M43-02 | Replace the faulty GPU (`ReplaceFaultyGPU`) | ⬜ |  |
| M43-03 | Faults hidden: diagnose (`Diagnose`) | ⬜ |  |
| **M44** | **Can't play my game...** · `DECKYDAN_1` · can expire | ⬜ | |
| M44-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M44-02 | PC can run tanks_rec (`PlayTanks_rec`) | ⬜ |  |
| **M45** | **Be my angel investor?** · `START_D_4` · can expire | ⬜ | |
| M45-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M45-02 | PC can run microsoft_office_rec (`PlayOffice_rec`) | ⬜ |  |
| M45-03 | Spend less than 600 (`Spend600`) | ⬜ |  |
| M45-04 | Reply e-mail “Re: Be my angel investor?” arrives once on both games | ⬜ |  |
| **M46** | **Is this working... what goes here...** · `MUMCASE_1` · can expire | ⬜ | |
| M46-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M46-02 | Paint the case Black (`PaintCaseBlack_WithSticker`) | ⬜ |  |
| M46-03 | Apply 1 x sticker Emoji_Heart (`ApplyStickerHeart`) | ⬜ |  |
| **M47** | **Can you help me out, kidderino?** · `PERSON_8` · can expire | ⬜ | |
| M47-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M47-02 | 512 GB M.2 or more (`Upgrade_512gb_m2`) | ⬜ |  |
| M47-03 | Install GIGABYTE GA-B250M-Gaming 5 (Motherboard_GIGABYTE_16) (`Install_Gigabyte_B250M_Gaming_5`) | ⬜ |  |
| M47-04 | Spend less than 450 (`Spend450`) | ⬜ |  |
| **M48** | **DJ computer wants something else??** · `CASE_MATCHMY_3` · after M38 · same PC as M16 · can expire | ⬜ | |
| M48-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M48-02 | Cable colour Any,Blue (`Cables_blue`) | ⬜ |  |
| M48-03 | Reply e-mail “Re: DJ computer wants something else??” arrives once on both games | ⬜ |  |
| **M49** | **I'm on the verge of throwing it in the ovens...** · `USE_TABLET_3` · after M43 · same PC as M36 · can expire | ⬜ | |
| M49-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M49-02 | Replace the faulty Motherboard (`ReplaceFaultyMotherboard`) | ⬜ |  |
| M49-03 | Faults hidden: diagnose (`Diagnose`) | ⬜ |  |
| **M50** | **what the ****** · `MUMCASE_2` · after M46 · same PC as M46 · can expire | ⬜ | |
| M50-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M50-02 | Paint the case Red (`PaintCaseRed_WithStickers`) | ⬜ |  |
| M50-03 | Apply 5 stickers from WarningSigns (`ApplyStickersWarningSigns`) | ⬜ |  |
| **M51** | **Earn Ya Stripez** · `UPCOMING_RAPPER_1` · can expire | ⬜ | |
| M51-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M51-02 | Cable colour Any,Black/Orange (`Cables_black_orange`) | ⬜ |  |

### Level 8

From 5695 XP. 1 story jobs. [Job details](research/career-jobs.md)

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M52** | **Pete's big green machine** · `HAIR_SALON_2` · after M33 | ⬜ | |
| M52-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M52-02 | Apply case theme Sky_Blue (`ApplyThemeClouds`) | ⬜ |  |

### Level 9

From 7302 XP. 3 story jobs. [Job details](research/career-jobs.md)

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M53** | **Disco diva seeking bright lights in the big city!** · `DISCO_DIVA_1` · can expire | ⬜ | |
| M53-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M53-02 | All RGB lights Green:RAINBOW:All (`Install_Rainbow_All`) | ⬜ |  |
| **M54** | **hairy situation** · `HAIR_SALON_3` · after M52 · same PC as M33 | ⬜ | |
| M54-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M54-02 | Clean the dust (`Clean_Up`) | ⬜ |  |
| M54-03 | Replace the faulty Case Fan (`ReplaceFaultyCaseFan`) | ⬜ |  |
| **M55** | **Two PCs needed for new business** · `COMPANY_MAN_1` · 2 PCs · can expire | ⬜ | |
| M55-01 | Accept, return every PC and collect the pay once on both games | ⬜ |  |
| M55-02 | PC A: Take the PC to a bench and return it to the delivery area | ⬜ |  |
| M55-03 | PC A: Install any GeForce GTX 980 (`Install_980_GPU`) | ⬜ |  |
| M55-04 | PC A: 16 GB RAM or more (`16gigRAM`) | ⬜ |  |
| M55-05 | PC A: Install GIGABYTE GA-B250M-Gaming 5 (Motherboard_GIGABYTE_16) (`Install_Motherboard_GIGABYTE_16`) | ⬜ |  |
| M55-06 | PC A: Finish within 2 working days (`2WorkingDays`) | ⬜ |  |
| M55-07 | PC B: Take the PC to a bench and return it to the delivery area | ⬜ |  |
| M55-08 | PC B: Install any GeForce GTX 970 (`Install_970_GPU`) | ⬜ |  |
| M55-09 | PC B: 8 GB RAM or more (`8gigRAM`) | ⬜ |  |
| M55-10 | PC B: Install GIGABYTE GA-B250M-Gaming 5 (Motherboard_GIGABYTE_16) (`Install_Motherboard_GIGABYTE_16`) | ⬜ |  |
| M55-11 | PC B: Finish within 2 working days (`2WorkingDays`) | ⬜ |  |

### Level 10

From 9365 XP. 63 story jobs. [Job details](research/career-jobs.md)

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M56** | **Water cooling parts and Uncle Tim's share offers** · milestone | ⬜ | |
| M56-01 | Water cooling parts appear in the shop | ⬜ |  |
| M56-02 | Uncle Tim's share offer (levels 10, 15, 20, 24, 27, 30) is paid once | ⬜ |  |
| **M57** | **Need some liquid running through my GPU** · `WC_INTRO_1` | ⬜ | |
| M57-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M57-02 | Custom water-cool GPU (`CWC_GPU`) | ⬜ |  |
| M57-03 | Tutorial guide (WaterCooledGPUOnboardings) shows and advances on both games | ⬜ |  |
| **M58** | **NEED 4 SPEED** · `PERSON_3` · after M57 | ⬜ | |
| M58-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M58-02 | Custom water-cool CPU (`CWC_CPU`) | ⬜ |  |
| M58-03 | Tutorial guide (CWCCpuOnboardings) shows and advances on both games | ⬜ |  |
| **M59** | **The ice man cometh!** · `ICEMAN_1` · after M58 | ⬜ | |
| M59-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M59-02 | Custom water-cool MOBO (`CWC_Motherboard`) | ⬜ |  |
| M59-03 | Tutorial guide (CWCMoboOnboardings) shows and advances on both games | ⬜ |  |
| **M60** | **Hydro Charge my RAM** · `WC_INTRO_2` · after M57 · same PC as M57 | ⬜ | |
| M60-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M60-02 | Custom water-cool RAM (`CWC_RAM`) | ⬜ |  |
| M60-03 | Tutorial guide (CWCRamOnboardings) shows and advances on both games | ⬜ |  |
| **M61** | **A chilling prospect...** · `ICEMAN_2` · after M59 · same PC as M59 | ⬜ | |
| M61-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M61-02 | Custom water-cool GPU (`CWC_GPU`) | ⬜ |  |
| M61-03 | Tutorial guide (CWCGpuOnboardings) shows and advances on both games | ⬜ |  |
| **M62** | **My Brother has a faster PC...** · `DYNAMICDUO_1` | ⬜ | |
| M62-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M62-02 | Cinebench multi-core score 1500 or more (`Cinebench_Benchmark1500`) | ⬜ |  |
| M62-03 | Tutorial guide (CinebenchOnboardings) shows and advances on both games | ⬜ |  |
| **M63** | **Carnal cabling causing confusion** · `GREENLADY_1` · after M61 | ⬜ | |
| M63-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M63-02 | Cable colour Any,Green (`Cables_green`) | ⬜ |  |
| **M64** | **Doing God's work** · `HOLY_MAN_1` · after M61 · can expire | ⬜ | |
| M64-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M64-02 | Custom water-cool GPU + MOBO (`CWC_GPU_MOBO`) | ⬜ |  |
| **M65** | **Green, give me strength!** · `GREENLADY_2` · after M63 · same PC as M63 | ⬜ | |
| M65-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M65-02 | Loop colour Green (`LoopColour_Green`) | ⬜ |  |
| M65-03 | Reply e-mail “Preserving my modesty” arrives once on both games | ⬜ |  |
| **M66** | **Beware the corrupted coolant!** · `HOLY_MAN_2` · after M64 · same PC as M64 · can expire | ⬜ | |
| M66-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M66-02 | Replace the coolant (`ReplaceCoolant`) | ⬜ |  |
| **M67** | **Who am I gonna call?** · `HAUNTED_LIBRARIAN_1` | ⬜ | |
| M67-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M67-02 | All fans Eco (`FanMode_Eco`) | ⬜ |  |
| M67-03 | Tutorial guide (FanAppOnboarding) shows and advances on both games | ⬜ |  |
| **M68** | **A grave decision** · `COUNT_VLAD_1` · can expire | ⬜ | |
| M68-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M68-02 | 32 GB RAM or more (`32gigRAM`) | ⬜ |  |
| M68-03 | 2 GPUs (`DoubleGPU`) | ⬜ |  |
| **M69** | **Can your magma PC run cooler?** · `PERSON_1` · can expire | ⬜ | |
| M69-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M69-02 | Install NZXT Kraken Z63 (Liquid_Cooler_NZXT_6) (`Install_AIO_Cooler`) | ⬜ |  |
| M69-03 | Spend less than 270 (`Spend270`) | ⬜ |  |
| M69-04 | Reply e-mail “Re: Can your magma PC run cooler?” arrives once on both games | ⬜ |  |
| **M70** | **Employee envy** · `COMPANY_MAN_2` · after M55 · same PC as `COMPANY_MAN_1_B` · can expire | ⬜ | |
| M70-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M70-02 | Install any GeForce GTX 980 (`Install_980_GPU`) | ⬜ |  |
| M70-03 | 16 GB RAM or more (`16gigRAM`) | ⬜ |  |
| **M71** | **Disco dog disaster** · `DISCO_DIVA_2` · after M53 · same PC as M53 · can expire | ⬜ | |
| M71-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M71-02 | Install Team Group T-Force Delta II RGB Series (Black) (RAM_TeamGroup_22) (`Install_Ram_T-Force_Delta_II_RGB_Series_(Black)`) | ⬜ |  |
| M71-03 | Install Cooler Master Hyper 212 LED Turbo (Air_Cooler_Cooler_Master_2) (`Install_Cooler_Master_Hyper_212_LED_Turbo`) | ⬜ |  |
| M71-04 | Reply e-mail “Thanks for helping add some pizzazz!” arrives once on both games | ⬜ |  |
| **M72** | **It's sundown for crime!** · `COMPANY_MAN_3` · after M70 · same PC as `COMPANY_MAN_1_A` · can expire | ⬜ | |
| M72-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M72-02 | Apply case theme Sky_Sunset (`ApplyThemeSunset`) | ⬜ |  |
| **M73** | **Holding out on me?** · `HAIR_SALON_4` · after M54 · same PC as M33 · can expire | ⬜ | |
| M73-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M73-02 | 5 RGB parts lit Purple (`Install_Purple`) | ⬜ |  |
| **M74** | **Creating data at greater rates!** · `COMPANY_MAN_4` · after M72 · can expire | ⬜ | |
| M74-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M74-02 | Install Patriot Scorch M.2 512GB (M2_PATRIOT_3) (`Install_M.2_512GB`) | ⬜ |  |
| M74-03 | Reply e-mail “Ortan is all gone” arrives once on both games | ⬜ |  |
| **M75** | **NEED HELP FOR SPEEDRUN PC** · `STREAMER_GUY_1` · can expire | ⬜ | |
| M75-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M75-02 | Install any Core i7-7700K (`Install_Intel_1_CPU`) | ⬜ |  |
| **M76** | **Color Job** · `GIN_SHOP_3` · can expire | ⬜ | |
| M76-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M76-02 | Paint the case Red (`PaintCaseRed`) | ⬜ |  |
| **M77** | **Case Colorz** · `UPCOMING_RAPPER_2` · after M51 · same PC as M51 · can expire | ⬜ | |
| M77-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M77-02 | Paint the case Orange (`PaintCaseOrange_WithStickers`) | ⬜ |  |
| M77-03 | Apply 1 x sticker Bumpers_Boosted (`ApplyStickerBoosted`) | ⬜ |  |
| M77-04 | Apply 1 x sticker Bumpers_BadManners (`ApplyStickerBadManners`) | ⬜ |  |
| M77-05 | Reply e-mail “Big Thankz” arrives once on both games | ⬜ |  |
| **M78** | **MASTER HERBROLOJIST AT WORK!!** · `HERBOLOGIST_1` · can expire | ⬜ | |
| M78-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M78-02 | 4 RGB parts lit Green:BREATHE (`Install_Green_Breath_4`) | ⬜ |  |
| **M79** | **Spooky shade of blue** · `HAUNTED_LIBRARIAN_2` · after M67 · same PC as M67 · can expire | ⬜ | |
| M79-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M79-02 | Paint the case Blue (`PaintCaseBlue`) | ⬜ |  |
| M79-03 | Don't customise the glass (`DoNotCustomiseGlass`) | ⬜ |  |
| **M80** | **I need you...** · `SPEED_DATER_1` · can expire | ⬜ | |
| M80-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M80-02 | 1500 GB storage or more (`Upgrade_1500gb`) | ⬜ |  |
| M80-03 | Remove viruses (`Scan`) | ⬜ |  |
| **M81** | **URGENT!! confidential** · `CONSPIRACY_GUY_1` · can expire | ⬜ | |
| M81-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M81-02 | Faults hidden: diagnose (`Diagnose`) | ⬜ |  |
| M81-03 | Replace the faulty Motherboard (`ReplaceFaultyMotherboard`) | ⬜ |  |
| M81-04 | Replace the faulty RAM (`ReplaceFaultyRAM`) | ⬜ |  |
| M81-05 | Replace the PSU (`ReplacePSU`) | ⬜ |  |
| **M82** | **Too hot in the kitchen??** · `WEB_CHEF_1` · can expire | ⬜ | |
| M82-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M82-02 | Faults hidden: diagnose (`Diagnose`) | ⬜ |  |
| M82-03 | Apply thermal paste (`ApplyThermalPaste`) | ⬜ |  |
| M82-04 | Replace the faulty RAM (`ReplaceFaultyRAM`) | ⬜ |  |
| M82-05 | Replace the faulty Air Cooler (`ReplaceFaultyCooler`) | ⬜ |  |
| M82-06 | Clean the dust (`Clean_Up`) | ⬜ |  |
| **M83** | **We got... slimed?** · `HAUNTED_LIBRARIAN_3` · after M79 · same PC as M67 · can expire | ⬜ | |
| M83-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M83-02 | 5 RGB parts lit Blue (`Install_Blue`) | ⬜ |  |
| M83-03 | Reply e-mail “Busted...” arrives once on both games | ⬜ |  |
| **M84** | **Have we met before?** · `PERSON_5` · can expire | ⬜ | |
| M84-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M84-02 | Custom water-cool RAM (`CWC_RAM`) | ⬜ |  |
| M84-03 | Loop colour Cyan (`LoopColour_Cyan`) | ⬜ |  |
| M84-04 | Reply e-mail “Re: Have we met before?” arrives once on both games | ⬜ |  |
| **M85** | **Body temperature** · `MORGUE_WORKER_1` · can expire | ⬜ | |
| M85-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M85-02 | Faults hidden: diagnose (`Diagnose`) | ⬜ |  |
| M85-03 | Replace the faulty RAM (`ReplaceFaultyRAM`) | ⬜ |  |
| M85-04 | Replace the faulty GPU (`ReplaceFaultyGPU`) | ⬜ |  |
| M85-05 | Clean the dust (`Clean_Up`) | ⬜ |  |
| **M86** | **GP ewe down...** · `SHEEP_LOVER_1` · can expire | ⬜ | |
| M86-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M86-02 | Faults hidden: diagnose (`Diagnose`) | ⬜ |  |
| M86-03 | Replace the faulty GPU (`ReplaceFaultyGPU`) | ⬜ |  |
| M86-04 | Remove viruses (`Scan`) | ⬜ |  |
| **M87** | **I can hardly keep up...!** · `SPEED_DATER_2` · after M80 · 2 PCs · can expire | ⬜ | |
| M87-01 | Accept, return every PC and collect the pay once on both games | ⬜ |  |
| M87-02 | PC A: Take the PC to a bench and return it to the delivery area | ⬜ |  |
| M87-03 | PC A: PC can run microsoft_office_rec (`PlayOffice_rec`) | ⬜ |  |
| M87-04 | PC A: Finish within 4 working days (`4WorkingDays`) | ⬜ |  |
| M87-05 | PC A: Spend less than 450 (`Spend450`) | ⬜ |  |
| M87-06 | PC B: Take the PC to a bench and return it to the delivery area | ⬜ |  |
| M87-07 | PC B: PC can run adobe_premiere_rec (`PlayPremiere_rec`) | ⬜ |  |
| M87-08 | PC B: Finish within 4 working days (`4WorkingDays`) | ⬜ |  |
| M87-09 | PC B: Spend less than 800 (`Spend800`) | ⬜ |  |
| M87-10 | Reply e-mail “A happy ending at last!” arrives once on both games | ⬜ |  |
| **M88** | **Always look on the bright side!** · `MORGUE_WORKER_2` · after M85 · same PC as M85 · can expire | ⬜ | |
| M88-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M88-02 | Paint the case Yellow (`PaintCaseYellow`) | ⬜ |  |
| M88-03 | Don't customise the glass (`DoNotCustomiseGlass`) | ⬜ |  |
| **M89** | **Gone fishing** · `WEB_CHEF_2` · after M82 · same PC as M82 · can expire | ⬜ | |
| M89-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M89-02 | Apply case theme Jellybeans (`ApplyThemeJellybean`) | ⬜ |  |
| **M90** | **Buying a new computer at eighty-two!** · `GANGSTER_GRANNY_1` · can expire | ⬜ | |
| M90-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M90-02 | Install any Radeon RX VEGA 56 (`Install_RX_VEGA_56`) | ⬜ |  |
| M90-03 | Finish within 2 working days (`2WorkingDays`) | ⬜ |  |
| **M91** | **Writing my last ticket outta here!** · `TRAFFIC_WARDEN_1` · can expire | ⬜ | |
| M91-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M91-02 | 3DMark Time Spy score 4200 or more (`Benchmark4200`) | ⬜ |  |
| M91-03 | Spend less than 1500 (`Spend1500`) | ⬜ |  |
| **M92** | **Fearless Fanny rides again!** · `GANGSTER_GRANNY_2` · after M90 · same PC as M90 · can expire | ⬜ | |
| M92-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M92-02 | Apply 5 stickers from WarningSigns (`ApplyStickersWarningSigns`) | ⬜ |  |
| M92-03 | Paint the case Pink (`PaintCasePink_WithStickers`) | ⬜ |  |
| M92-04 | 5 RGB parts lit Pink (`Install_Pink`) | ⬜ |  |
| M92-05 | Don't customise the glass (`DoNotCustomiseGlass`) | ⬜ |  |
| M92-06 | Reply e-mail “Fearless Fanny v Battlin' Betty” arrives once on both games | ⬜ |  |
| **M93** | **Feeling sheepish** · `SHEEP_LOVER_2` · after M86 · same PC as M86 · can expire | ⬜ | |
| M93-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M93-02 | 4000 GB storage or more (`Upgrade_4000gb`) | ⬜ |  |
| M93-03 | Reply e-mail “Missing ewe” arrives once on both games | ⬜ |  |
| **M94** | **Apologies - failure outside my control** · `ZOO_MAN_2` · after M39 · same PC as M39 · can expire | ⬜ | |
| M94-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M94-02 | Install any Radeon RX VEGA 56 (`Install_RX_VEGA_56`) | ⬜ |  |
| **M95** | **Namestay...** · `TRAFFIC_WARDEN_2` · after M91 · same PC as M91 · can expire | ⬜ | |
| M95-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M95-02 | Apply case theme Leaves_Green (`ApplyThemeLeavesGreen`) | ⬜ |  |
| M95-03 | Reply e-mail “Ommmmmmmmmmm” arrives once on both games | ⬜ |  |
| **M96** | **love is in the air** · `KID_IN_LOVE_1` · can expire | ⬜ | |
| M96-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M96-02 | PC can run gtav_rec (`PlayGTAV_rec`) | ⬜ |  |
| **M97** | **We Are Spiral Taps** · `TRIBUTE_BAND_1` · can expire | ⬜ | |
| M97-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M97-02 | PC can run rock_band_vr_rec (`PlayRockBandVR_rec`) | ⬜ |  |
| M97-03 | 3DMark Time Spy score 3000 or more (`Benchmark3000`) | ⬜ |  |
| **M98** | **Dead pretty** · `MORGUE_WORKER_3` · after M88 · same PC as M85 · can expire | ⬜ | |
| M98-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M98-02 | Cable colour Any,Yellow (`Cables_yellow`) | ⬜ |  |
| **M99** | **Little build for a little boat** · `NARROW_BOAT_1` · can expire | ⬜ | |
| M99-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M99-02 | Use case SilverStone RVZ03 (White) (Case_SilverStone_49) (`UseCase_SilverStone_RVZ03_(White)`) | ⬜ |  |
| M99-03 | 16 GB RAM or more (`16gigRAM`) | ⬜ |  |
| M99-04 | 3DMark Time Spy score 2000 or more (`Benchmark2000`) | ⬜ |  |
| **M100** | **This is unacceptable!** · `SOCCER_MUM_1` · can expire | ⬜ | |
| M100-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M100-02 | Faults hidden: diagnose (`Diagnose`) | ⬜ |  |
| M100-03 | Replace the GPU (`ReplaceGPU`) | ⬜ |  |
| M100-04 | Replace the HDD (`ReplaceHDD`) | ⬜ |  |
| M100-05 | Replace the RAM (`ReplaceRAM`) | ⬜ |  |
| M100-06 | Reply e-mail “” arrives once on both games | ⬜ |  |
| **M101** | **Shark meet** · `WEB_CHEF_3` · after M89 · same PC as M82 · can expire | ⬜ | |
| M101-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M101-02 | 4000 GB storage or more (`Upgrade_4000gb`) | ⬜ |  |
| M101-03 | 32 GB RAM or more (`32gigRAM`) | ⬜ |  |
| **M102** | **!! URGENT -- theyknowiknow** · `CONSPIRACY_GUY_2` · after M81 · same PC as M81 · can expire | ⬜ | |
| M102-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M102-02 | Apply case theme Camo_Green (`ApplyThemeCamo`) | ⬜ |  |
| **M103** | **Shocking weather lately, no?** · `WEATHER_GIRL_1` · can expire | ⬜ | |
| M103-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M103-02 | Faults hidden: diagnose (`Diagnose`) | ⬜ |  |
| M103-03 | Replace the GPU (`ReplaceGPU`) | ⬜ |  |
| M103-04 | Replace the PSU (`ReplacePSU`) | ⬜ |  |
| M103-05 | Replace the faulty Motherboard (`ReplaceFaultyMotherboard`) | ⬜ |  |
| **M104** | **Meet Moggy!** · `PC_GREMILNS_BOY_1` · can expire | ⬜ | |
| M104-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M104-02 | Faults hidden: diagnose (`Diagnose`) | ⬜ |  |
| M104-03 | Replace the PSU (`ReplacePSU`) | ⬜ |  |
| M104-04 | Replace the Air Cooler (`ReplaceCooler`) | ⬜ |  |
| **M105** | **Let there be light!** · `HOLY_MAN_3` · after M66 · same PC as M64 · can expire | ⬜ | |
| M105-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M105-02 | 5 RGB parts lit White (`Install_White`) | ⬜ |  |
| M105-03 | Paint the case White (`PaintCaseWhite`) | ⬜ |  |
| M105-04 | Don't customise the glass (`DoNotCustomiseGlass`) | ⬜ |  |
| M105-05 | Reply e-mail “A thousand blessings” arrives once on both games | ⬜ |  |
| **M106** | **Hello?** · `SUBJECT_N170_1` · can expire | ⬜ | |
| M106-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M106-02 | Install Intel Core i9-9900K (CPU_Intel_49) (`Install_Core_i9-9900K`) | ⬜ |  |
| M106-03 | Install Antec Mercury120 RGB (Liquid_Cooler_Antec_3) (`Install_Liquid_Cooler_Antec_3`) | ⬜ |  |
| M106-04 | Finish within 3 working days (`3WorkingDays`) | ⬜ |  |
| **M107** | **I need help** · `SUBJECT_N170_2` · after M106 · same PC as M106 · can expire | ⬜ | |
| M107-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M107-02 | 64 GB RAM or more (`64gigRAM`) | ⬜ |  |
| **M108** | **The first test at last!** · `CLONE_GUY_1` · can expire | ⬜ | |
| M108-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M108-02 | 3DMark Time Spy score 14000 or more (`Benchmark14000`) | ⬜ |  |
| M108-03 | 4 GPUs (`QuadGPU`) | ⬜ |  |
| M108-04 | 64 GB RAM or more (`64gigRAM`) | ⬜ |  |
| **M109** | **NO MORE MISTER NICE GUY** · `TATTOO_GUY_1` · can expire | ⬜ | |
| M109-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M109-02 | Faults hidden: diagnose (`Diagnose`) | ⬜ |  |
| M109-03 | Replace the HDD (`ReplaceHDD`) | ⬜ |  |
| M109-04 | Replace the faulty GPU (`ReplaceFaultyGPU`) | ⬜ |  |
| M109-05 | Replace the faulty Air Cooler (`ReplaceFaultyCooler`) | ⬜ |  |
| M109-06 | Reply e-mail “Can't wait to meet Pete!” arrives once on both games | ⬜ |  |
| **M110** | **Giddy up for crypto!** · `BITCOINBOB_1` · can expire | ⬜ | |
| M110-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M110-02 | Install Intel Core i7-9700K (CPU_Intel_50) (`Install_Core_i7-9700K`) | ⬜ |  |
| **M111** | **Settin up a gold mine** · `BITCOINBOB_2` · after M110 · same PC as M110 · can expire | ⬜ | |
| M111-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M111-02 | Install any Radeon RX VEGA 56 (`Install_RX_VEGA_56`) | ⬜ |  |
| **M112** | **Is she still airworthy?** · `FLIGHTSIM_1` · can expire | ⬜ | |
| M112-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M112-02 | 3DMark Time Spy score 8500 or more (`Benchmark8500`) | ⬜ |  |
| M112-03 | Spend less than 850 (`Spend850`) | ⬜ |  |
| **M113** | **Pre-flight checks** · `FLIGHTSIM_2` · after M112 · same PC as M112 · can expire | ⬜ | |
| M113-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M113-02 | Install GIGABYTE SSD 1TB (SSD_GIGABYTE_7) (`Install_SSD_1TB`) | ⬜ |  |
| **M114** | **Another BILLION?!** · `BITCOINBOB_3` · after M111 · same PC as M110 · can expire | ⬜ | |
| M114-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M114-02 | 2 GPUs (`DoubleGPU`) | ⬜ |  |
| M114-03 | Reply e-mail “I done Fluctu-ed up” arrives once on both games | ⬜ |  |
| **M115** | **NUMBER ONE, DAWG** · `HIGH_SCORE_GUY_1` · can expire | ⬜ | |
| M115-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M115-02 | 3DMark Time Spy score 20000 or more (`Benchmark20000`) | ⬜ |  |
| **M116** | **URGENT: Book Errata Submission** · `ZOO_MAN_3` · after M94 | ⬜ | |
| M116-01 | The e-mail arrives once on both games | ⬜ |  |
| **M117** | **RE: URGENT: Book Errata Submission** · `ZOO_MAN_4` · after M116 | ⬜ | |
| M117-01 | The e-mail arrives once on both games | ⬜ |  |
| **M118** | **Storage capacity issue** · `ZOO_MAN_5` · after M117 · same PC as M39 · can expire | ⬜ | |
| M118-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M118-02 | Install ADATA XPG SX6000 M.2 1TB (M2_ADATA_7) (`Install_M.2_1TB`) | ⬜ |  |
| M118-03 | Reply e-mail “Please add me to your LikedIn network” arrives once on both games | ⬜ |  |
| **M119** | **Sorry about that!** · `SUBJECT_N170_3` · after M107 | ⬜ | |
| M119-01 | The e-mail arrives once on both games | ⬜ |  |

### Level 11

From 12530 XP. 4 story jobs. [Job details](research/career-jobs.md)

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M120** | **Delidding** · milestone | ⬜ | |
| M120-01 | The delid tools unlock | ⬜ |  |
| **M121** | **Extra Delidding Work** · `DELID_JOB` | ⬜ | |
| M121-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M121-02 | Delid the CPU (`DelidCPU`) | ⬜ |  |
| **M122** | **Can you overclock my GPU** · `OVERCLOCKER_GEEK_1` | ⬜ | |
| M122-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M122-02 | Overclock the GPU (EASY) (`OverclockGPUEasy_Onboarding`) | ⬜ |  |
| M122-03 | Tutorial guide (OverclockingGPUOnboarding) shows and advances on both games | ⬜ |  |
| **M123** | **Overclocking my CPU... can you do it?** · `OVERCLOCKER_GEEK_2` · after M122 · same PC as M122 | ⬜ | |
| M123-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M123-02 | Overclock the CPU (EASY) (`OverclockCPUEasy_Onboarding`) | ⬜ |  |
| M123-03 | Tutorial guide (OverclockingCPUOnboarding) shows and advances on both games | ⬜ |  |
| **M124** | **Finally... overclock my RAM and we'll be there...** · `OVERCLOCKER_GEEK_3` · after M123 · same PC as M122 | ⬜ | |
| M124-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M124-02 | RAM CAS latency -1 (`Lower_CASLatency_by_1`) | ⬜ |  |
| M124-03 | Tutorial guide (RamWizzOnboarding) shows and advances on both games | ⬜ |  |

### Level 12

From 15386 XP. 23 story jobs. [Job details](research/career-jobs.md)

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M125** | **Make or break** · `PERSON_9` | ⬜ | |
| M125-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M125-02 | PC can run league_rec (`PlayLeague_rec`) | ⬜ |  |
| M125-03 | Custom water-cool CPU + GPU (`CWC_CPU_GPU`) | ⬜ |  |
| M125-04 | 4 RGB parts lit Red (`Install_Red_4`) | ⬜ |  |
| M125-05 | Spend less than 2000 (`Spend2000`) | ⬜ |  |
| **M126** | **Playing catch-up** · `PERSON_2` · can expire | ⬜ | |
| M126-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M126-02 | Custom water-cool CPU + GPU (`CWC_CPU_GPU`) | ⬜ |  |
| **M127** | **A breakthrough at last!** · `ICEMAN_3` · after M61 · same PC as M59 | ⬜ | |
| M127-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M127-02 | Custom water-cool RAM (`CWC_RAM`) | ⬜ |  |
| M127-03 | Reply e-mail “A red letter day” arrives once on both games | ⬜ |  |
| **M128** | **A noble task lies ahead!** · `MOVIE_BUFF_1` · can expire | ⬜ | |
| M128-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M128-02 | Custom water-cool CPU + GPU (`CWC_CPU_GPU`) | ⬜ |  |
| M128-03 | Remove viruses (`Scan`) | ⬜ |  |
| M128-04 | Replace the faulty PSU (`ReplaceFaultyPSU`) | ⬜ |  |
| **M129** | **CRISIS!!** · `COOL_DUDE_1` · can expire | ⬜ | |
| M129-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M129-02 | Custom water-cool CPU + GPU (`CWC_CPU_GPU`) | ⬜ |  |
| **M130** | **Could be cooler...?** · `COOL_DUDE_2` · after M129 · same PC as M129 · can expire | ⬜ | |
| M130-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M130-02 | Custom water-cool RAM (`CWC_RAM`) | ⬜ |  |
| **M131** | **keep it down...** · `HERBOLOGIST_2` · after M78 · same PC as M78 · can expire | ⬜ | |
| M131-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M131-02 | Custom water-cool GPU + MOBO (`CWC_GPU_MOBO`) | ⬜ |  |
| M131-03 | Reply e-mail “cheers BUD” arrives once on both games | ⬜ |  |
| **M132** | **Thinking about Pattie again...** · `COOL_DUDE_3` · after M130 · same PC as M129 · can expire | ⬜ | |
| M132-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M132-02 | Custom water-cool MOBO (`CWC_Motherboard`) | ⬜ |  |
| M132-03 | Reply e-mail “Very cool :)” arrives once on both games | ⬜ |  |
| **M133** | **Gene genie** · `WATERCOOLER_DUDE_1` · same PC as `WATERCOOLING_DUDE_1` | ⬜ | |
| M133-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M133-02 | Custom water-cool CPU + GPU (`CWC_CPU_GPU`) | ⬜ |  |
| **M134** | **Smart serum?** · `WATERCOOLER_DUDE_2` · after M133 · same PC as `WATERCOOLING_DUDE_1` · can expire | ⬜ | |
| M134-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M134-02 | Custom water-cool MOBO (`CWC_Motherboard`) | ⬜ |  |
| M134-03 | Loop colour Red (`LoopColour_Red`) | ⬜ |  |
| **M135** | **Protein power** · `WATERCOOLER_DUDE_3` · after M134 · same PC as `WATERCOOLING_DUDE_1` · can expire | ⬜ | |
| M135-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M135-02 | Custom water-cool RAM (`CWC_RAM`) | ⬜ |  |
| M135-03 | Loop colour Blue (`LoopColour_Blue`) | ⬜ |  |
| M135-04 | Reply e-mail “This NEVER happened.” arrives once on both games | ⬜ |  |
| **M136** | **Pipe dreams** · `TRIBUTE_BAND_2` · after M97 · same PC as M97 · can expire | ⬜ | |
| M136-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M136-02 | Custom water-cool CPU + GPU (`CWC_CPU_GPU`) | ⬜ |  |
| M136-03 | Spend less than 1000 (`Spend1000`) | ⬜ |  |
| **M137** | **subject** · `KID_IN_LOVE_3` · after M96 · same PC as M96 · can expire | ⬜ | |
| M137-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M137-02 | Custom water-cool CPU + GPU (`CWC_CPU_GPU`) | ⬜ |  |
| **M138** | **CAPTAIN CRUNK needs YOU!** · `SUPER_HERO_1` · can expire | ⬜ | |
| M138-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M138-02 | 3DMark Time Spy score 12500 or more (`Benchmark12500`) | ⬜ |  |
| M138-03 | 4 GPUs (`QuadGPU`) | ⬜ |  |
| M138-04 | Custom water-cool CPU + GPU (`CWC_CPU_GPU`) | ⬜ |  |
| M138-05 | 64 GB RAM or more (`64gigRAM`) | ⬜ |  |
| **M139** | **lets dive right in!** · `PERSON_4` · can expire | ⬜ | |
| M139-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M139-02 | Custom water-cool GPU + RAM + MOBO (`CWC_GPU_RAM_MOBO`) | ⬜ |  |
| M139-03 | Spend less than 1700 (`Spend1700`) | ⬜ |  |
| M139-04 | Reply e-mail “Re: lets dive right in!” arrives once on both games | ⬜ |  |
| **M140** | **More Moggy Mayhem!** · `PC_GREMILNS_BOY_2` · after M104 · same PC as M104 · can expire | ⬜ | |
| M140-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M140-02 | Custom water-cool GPU + RAM + MOBO (`CWC_GPU_RAM_MOBO`) | ⬜ |  |
| **M141** | **Something's messing with my flow** · `RADMAN_1` · can expire | ⬜ | |
| M141-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M141-02 | Replace the PumpReservoir (`ReplacePumpReservoir`) | ⬜ |  |
| **M142** | **Groovy kind of love** · `RADMAN_2` · after M141 · same PC as M141 · can expire | ⬜ | |
| M142-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M142-02 | All RGB lights Green:RAINBOW:All (`Install_Rainbow_All`) | ⬜ |  |
| **M143** | **Remembering Ava Boyd** · `BERIEVED_NEPHEW_1` · after M101 · can expire | ⬜ | |
| M143-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M143-02 | 3 GPUs (`TripleGPU`) | ⬜ |  |
| M143-03 | Custom water-cool CPU + GPU (`CWC_CPU_GPU`) | ⬜ |  |
| M143-04 | Spend less than 3500 (`Spend3500`) | ⬜ |  |
| **M144** | **Let's get wild** · `BERIEVED_NEPHEW_2` · after M143 · same PC as M143 · can expire | ⬜ | |
| M144-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M144-02 | Apply case theme Zebra_Black (`ApplyThemeZebra`) | ⬜ |  |
| M144-03 | Reply e-mail “Aunt Ava would be proud” arrives once on both games | ⬜ |  |
| **M145** | **Seeing colours...** · `RADMAN_3` · after M142 · same PC as M141 · can expire | ⬜ | |
| M145-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M145-02 | Cable colour Any,Purple (`Cables_purple`) | ⬜ |  |
| **M146** | **Mod cons** · `FLIGHTSIM_3` · after M113 · same PC as M112 · can expire | ⬜ | |
| M146-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M146-02 | Custom water-cool CPU + GPU + RAM (`CWC_CPU_GPU_RAM`) | ⬜ |  |
| **M147** | **The art of flying** · `FLIGHTSIM_4` · after M146 · same PC as M112 · can expire | ⬜ | |
| M147-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M147-02 | Paint the case SkyBlue (`PaintCaseSkyBlue`) | ⬜ |  |
| M147-03 | Reply e-mail “Spreading our wings” arrives once on both games | ⬜ |  |

### Level 14

From 21808 XP. 10 story jobs. [Job details](research/career-jobs.md)

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M148** | **Help with media PC** · `QUIET_BUILD_1` · can expire | ⬜ | |
| M148-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M148-02 | RAM CAS latency -1 (`Lower_CASLatency_by_1`) | ⬜ |  |
| **M149** | **The Cobblemire case...** · `FANCY_DRESS_SHOP_1` · can expire | ⬜ | |
| M149-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M149-02 | Overclock the CPU (MEDIUM) (`OverclockCPUMedium`) | ⬜ |  |
| M149-03 | RAM CAS latency -2 (`Lower_CASLatency_by_2`) | ⬜ |  |
| **M150** | **What a horrible, ghastly, spine-chilling night...** · `FANCY_DRESS_SHOP_3` · after M149 · same PC as M149 · can expire | ⬜ | |
| M150-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M150-02 | Install any GeForce GTX 1080 Ti (`Install_GTX_1080ti_or_better`) | ⬜ |  |
| M150-03 | 2 GPUs (`DoubleGPU`) | ⬜ |  |
| M150-04 | Reply e-mail “Regarding Mr Crankie (CASE REF: 4436475-329-B)” arrives once on both games | ⬜ |  |
| **M151** | **A message from another world???** · `CROP_CIRCLE_GUY_1` · can expire | ⬜ | |
| M151-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M151-02 | Overclock the CPU (EASY) (`OverclockCPUEasy`) | ⬜ |  |
| M151-03 | Overclock the GPU (EASY) (`OverclockGPUEasy`) | ⬜ |  |
| M151-04 | RAM CAS latency -2 (`Lower_CASLatency_by_2`) | ⬜ |  |
| **M152** | **Sorry, need more help** · `QUIET_BUILD_2` · after M148 · same PC as M148 · can expire | ⬜ | |
| M152-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M152-02 | All fans Eco (`FanMode_Eco`) | ⬜ |  |
| **M153** | **An unexpected helper** · `CROP_CIRCLE_GUY_2` · after M151 · same PC as M151 · can expire | ⬜ | |
| M153-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M153-02 | Install any Ryzen 7 Eight Core 1800X (`Install_Ryzen_7_Eight_Core_1800X`) | ⬜ |  |
| M153-03 | Finish within 3 working days (`3WorkingDays`) | ⬜ |  |
| **M154** | **Impressing our otherworldly visitors** · `CROP_CIRCLE_GUY_3` · after M153 · same PC as M151 · can expire | ⬜ | |
| M154-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M154-02 | Apply case theme Geometric_Pattern_01 (`ApplyThemeGeometricPattern1`) | ⬜ |  |
| M154-03 | Reply e-mail “NUTSO not so credible now...” arrives once on both games | ⬜ |  |
| **M155** | **We're having a blast!** · `WEATHER_GIRL_2` · after M103 · same PC as M103 · can expire | ⬜ | |
| M155-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M155-02 | 32 GB RAM or more (`32gigRAM`) | ⬜ |  |
| M155-03 | RAM CAS latency -2 (`Lower_CASLatency_by_2`) | ⬜ |  |
| **M156** | **A COLD-hearted VILLAIN!** · `SUPER_HERO_3` · after M138 · same PC as M138 · can expire | ⬜ | |
| M156-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M156-02 | RAM CAS latency -3 (`Lower_CASLatency_by_3`) | ⬜ |  |
| M156-03 | Overclock the CPU (MEDIUM) (`OverclockCPUMedium`) | ⬜ |  |
| M156-04 | Overclock the GPU (MEDIUM) (`OverclockGPUMedium`) | ⬜ |  |
| M156-05 | Reply e-mail “COMING SOON: CRUNK MAX” arrives once on both games | ⬜ |  |
| **M157** | **Got lots of ideas!!** · `QUIET_BUILD_3` · after M152 · same PC as M148 · can expire | ⬜ | |
| M157-01 | Accept, take the PC to a bench, return it to the delivery area and collect the pay once on both games | ⬜ |  |
| M157-02 | Custom water-cool CPU + GPU (`CWC_CPU_GPU`) | ⬜ |  |

### Level 15

From 25434 XP. No new story jobs. [Job details](research/career-jobs.md)

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M158** | **Workshop upgrade** · milestone | ⬜ | |
| M158-01 | Workshop upgrade offers arrive; one charge and the new rent | ⬜ |  |
| M158-02 | Both players arrive in the upgraded workshop with the same PCs and jobs | ⬜ |  |

### Level 30

From 114053 XP. No new story jobs. [Job details](research/career-jobs.md)

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M159** | **Level 30** · milestone | ⬜ | |
| M159-01 | The end-game e-mail “Business is BOOMING” arrives once | ⬜ |  |

### Generated jobs

From level 6 the game also writes random jobs from 174 templates, so each Career gets different ones. One row per job type; any template of that type passes it.

| ID | Mission / task | Status | Evidence |
|---|---|---|---|
| **M160** | **Upgrade jobs** · from level 6 | ⬜ | |
| M160-01 | Finish one generated UPGRADE job (upgrade parts, storage, RAM, multi-GPU, benchmark or “can it run” targets, cleaning, loop colour); one payment on both games | ⬜ |  |
| **M161** | **Fix jobs** · from level 6 | ⬜ | |
| M161-01 | Finish one generated FIX job (replace faulty or named parts, fix a water loop, replace coolant); one payment on both games | ⬜ |  |
| **M162** | **Customise jobs** · from level 6 | ⬜ | |
| M162-01 | Finish one generated CUSTOMISE job (stickers, themes, paint, custom cables, lights); one payment on both games | ⬜ |  |
| **M163** | **Scan jobs** · from level 6 | ⬜ | |
| M163-01 | Finish one generated SCAN job (remove viruses); one payment on both games | ⬜ |  |
| **M164** | **Clone jobs** · from level 8 | ⬜ | |
| M164-01 | Finish one generated CLONE job (clone the OS to a new drive); one payment on both games | ⬜ |  |
| **M165** | **Software jobs** · from level 8 | ⬜ | |
| M165-01 | Finish one generated SOFTWARE job (install software); one payment on both games | ⬜ |  |
| **M166** | **Build jobs** · from level 9 | ⬜ | |
| M166-01 | Finish one generated BUILD job (build a PC to a budget, with benchmark, water cooling, overclock or lighting targets); one payment on both games | ⬜ |  |
| **M167** | **Fan jobs** · from level 10 | ⬜ | |
| M167-01 | Finish one generated FAN job (set fan mode); one payment on both games | ⬜ |  |
| **M168** | **Watercool jobs** · from level 11 | ⬜ | |
| M168-01 | Finish one generated WATERCOOL job (custom water-cool CPU, GPU, RAM or motherboard); one payment on both games | ⬜ |  |
| **M169** | **Delid jobs** · from level 11 | ⬜ | |
| M169-01 | Finish one generated DELID job (delid the CPU); one payment on both games | ⬜ |  |
| **M170** | **Overclock jobs** · from level 14 | ⬜ | |
| M170-01 | Finish one generated OVERCLOCK job (overclock CPU or GPU, lower RAM timings); one payment on both games | ⬜ |  |
| **M171** | **Job limits** · added to generated jobs | ⬜ | |
| M171-01 | A time limit or a spend limit decides the job the same way on both games | ⬜ |  |
| M171-02 | A skippable job expires or is rejected once on both games | ⬜ |  |

## Uncategorized

Items whose place in the campaign isn't confirmed.

| ID | Item | Why it's here | Status |
|---|---|---|---|
| U-01 | `WORKSHOP_1` “A Big Welcome from Big Bob's!” and `WORKSHOP_2` “Greetings from Regency Supplies” | Job e-mail text exists but no job row; may be older copies of the decorator discount e-mails. | ⬜ |
| U-02 | Junk-file tasks (`DeleteJunk_START_C_3`, `DeleteJunk_TEEN_1`, `DeleteJunk_TEEN_2`) | In the task table, but no job uses them. The junk-removal tutorial may start another way. | ⬜ |
| U-03 | Tutorials with no job: `DustRemovalOnboarding`, `RepairPCOnboarding`, `InstallM2` | Their trigger is not traced. | ⬜ |
| U-04 | New Game Plus | The game has New Game Plus values (2-day job expiry, start cash 100). Whether co-op should support it is not decided. | ⬜ |

Probably cut, so not listed: 31 job e-mails with text but no job row, two jobs marked Leave Out (`PERSON_6`, `TOOHOT_1`) and three replies whose job has no row. The [job reference](research/career-jobs.md#3f-text-only-job-keys) lists them.

## Part B. System cases

Cases that apply across the campaign. Each lists what has passed so far; a case is ✅ only when all of it has passed.

### 15. Start, save and join

| ID | Case | Status | Evidence so far |
|---|---|---|---|
| C15-01 | **Menu.** Open Co-op from the game's main menu. Host Career, Host Free Build, Join a Friend (Join by Code, Epic Friends, Join by IP), Co-op Options and Back fit with the title, extras and side card at 16:9, ultrawide and a small supported window. Hover, controller/keyboard focus, resize, cancel and Esc keep the expected row/card selected and clickable. | ⬜ | Host Career and joining are used in every run; the layout and input cases have not been run. |
| C15-02 | **Save selection.** Test no saves, only one mode's saves, and both modes with identically named saves. New, Continue, Load, delete confirmation and backup recovery stay in the selected mode. Solo Career and Free Build saves remain byte-identical. | 🟡 | Career worlds stay in `Saves\Coop\Career` and the owner's 41 solo saves stayed byte-identical in every sweep ([0.76](audit/phase-18.md#076-autonomous-career-sweep-18b)). The menu cases have not been run. |
| C15-03 | **Career start.** Start one standard Career from Host Career. Confirm the native starting workshop, onboarding/day, cash, owned items and stable campaign ID. A guest joins the same Career snapshot and sees the same world with independent input. Join a Friend also admits a Free Build guest through the same entry. | 🟡 | Career start and guest join passed ([0.74](audit/phase-18.md#076-autonomous-career-sweep-18b), M01-01). A Free Build guest through the same entry is not recorded. |
| C15-04 | **Exact restore.** Save two named Career states. Load each exact file, cold Continue the newest readable pair, `/sync` and rejoin. Compare campaign ID, mode, scene, day, ledger, progression, inventory and native PC identities on both games. Interrupted load returns to a usable menu with a reason. | 🟡 | Cold Continue and guest join passed at several tutorial steps and after the first job ([0.78](audit/phase-18.md#078-cold-restore-with-removed-panels-18b), [0.81](audit/phase-18.md#080081-avatar-shader-and-cabling-18b), [0.84](audit/phase-18.md#083084-opening-tutorial-and-usb-transfer-failure-18b), [0.95](audit/phase-18.md#092095-first-job-settlement-and-recovery-18b)). Loading two named saves and an interrupted load have not been run. |
| C15-05 | **Compatibility.** Reject mismatched mode/run/scene, bad or wrong sidecar, a save from another save format and unavailable required content. Check the Free Build menu and save paths after adding Career. | ⬜ | |
| C15-06 | **Owned-item reuse.** Both players install/remove parts and use wiring, peripheral and tool paths. Two identical SKUs with different provenance or condition stay distinct. Race for the last item from different PCs and verify one outcome. A missing reserved item cannot turn into a new item. A job-owned PC keeps its customer relationship across movement and restore. | 🟡 | All 360 owned items matched through the tutorial, restores and rejoin ([0.98](audit/phase-18.md#096099-guest-menu-return-and-visible-rejoin-18b)). Races and identical SKUs have not been run. |

### 16. Shop, delivery and sale

| ID | Case | Status | Evidence so far |
|---|---|---|---|
| C16-01 | **Cart and checkout.** Both actors update shared carts in reachable shops and buy immediate and scheduled items, including custom cables. Verify exactly one debit/order, correct stock/quote/discount/delivery fee, and exact goods. Search and scroll stay personal. | ⬜ | |
| C16-02 | **Races and refusal.** Contest one checkout, the last stock item and insufficient funds. Change a cart or quote after confirmation opens and verify the old intent is refused. Retry the same operation. Check no extra charge, grant, order or silent substitution. | ⬜ | |
| C16-03 | **Delivery.** Advance to the due day. Collect a scheduled order, carry and place the package, open it and check contents, condition and job references. Race to collect/open, and disconnect while carrying. Both peers see one package or one grant. The returned package remains reachable from shared staging. | 🟡 | Only the tutorial's delivery boxes and the first job PC have been collected (M01, M02). |
| C16-04 | **Recovery.** Disconnect and rejoin or cold Continue with an unpaid cart, paid transit order, arrived package and settled order. Where native returns/refunds are reachable, test both actors, a duplicate attempt and restore after the reversal. | ⬜ | |
| C16-05 | **PC Bay and retail.** Buy a current offer and refuse a stale or sold offer. List and sell an eligible owned PC from both roles, refuse a move or sale of a PC in active use, and compare exact money, inventory, PC custody and sale/review records after rejoin. | ⬜ | Opens after the shop renovation (level 3). |

### 17. Jobs, day and communications

| ID | Case | Status | Evidence so far |
|---|---|---|---|
| C17-01 | **Job loop.** Both players accept and collect eligible jobs. Test accept contention, decline, abandon and expiry where reachable. Tie the PC, note and package to the correct customer through pickup, storage, handoff and rejoin. | 🟡 | Paint It Red and the virus job were accepted; the virus job was collected ([0.95](audit/phase-18.md#092095-first-job-settlement-and-recovery-18b)). Contention, decline, abandon and expiry have not been run. |
| C17-02 | **Task coverage.** Cover each task type in Part A at least once: builds and repairs, cleaning, paste and cooling, boot, software and diagnosis, benchmark and tuning, customization, budget and deadline, and multi-PC jobs, including failed and optional tasks. | 🟡 | Boot and virus removal only. |
| C17-03 | **Settlement.** Both players attempt to collect one finished job. Compare one cash/XP award, review and unlocked progression. Cold Continue and rejoin preserve the result. A failed or expired job awards exactly its native result. | 🟡 | One payment for the virus job, kept through restore ([0.95](audit/phase-18.md#092095-first-job-settlement-and-recovery-18b)). Collect by the other player is fixed in [0.114](../CHANGELOG.md#0114-december-1-2026) and not played; failed and expired jobs have not been run. |
| C17-04 | **End Day.** The guest cannot advance the day. The host waits for accepted edits and transactions to finish. Verify one next-day outcome with its deadlines, bills/charges, due deliveries, generated offers/jobs, email and dust. Resume from a pre-day and a post-day pair. Interrupt the transition and verify one coherent restored day. | ⬜ | Model tests only. The first End Day comes after the showcase jobs and the business rename (M06–M07). |
| C17-05 | **Onboarding.** Each role completes a required step in a disposable Career. Both see shared progress, keep personal prompts/input and resume correctly. Test host skip and scene transition where the starting flow exposes them. | 🟡 | Both games followed the opening and first-day tutorials, with steps done by each role ([0.76](audit/phase-18.md#076-autonomous-career-sweep-18b), [0.83](audit/phase-18.md#083084-opening-tutorial-and-usb-transfer-failure-18b), [owner 0.108–0.109](../CHANGELOG.md#0110-november-30-2026)). Outlines after a load ([0.116](../CHANGELOG.md#0116-december-3-2026)), host skip and scene transition are open. |
| C17-06 | **Inbox and notes.** Both players see the same flags, tags and notes while selection, focus and scroll remain local. Move and recover a physical note with its job relation intact. Save and rejoin without duplicate or lost mail, notes or job actions. | 🟡 | E-mail lists and screens match ([owner 0.110–0.111](../CHANGELOG.md#0112-november-30-2026)); Uncle Tim's note follows the other player ([0.70](audit/phase-18.md#070-fixes-from-the-third-in-game-sweep-run-18b)). Flags, tags and deletes have not been run. |
| C17-07 | **Account effects.** The game's achievements and external upload actions stay with the player who earned or started them. Replication, snapshot load and rejoin never repeat an account write on the other player. | ⬜ | |
| C17-08 | **Shop renovation.** Trigger the native renovation with the host, confirm one charge and the intended day change, and verify both players arrive in the renovated workshop of the same campaign. Cold Continue, guest rejoin and an interrupted renovation preserve an intact pair, inventory and job links. | ⬜ | Offered from level 3. |

### 18. Recovery and full acceptance

| ID | Case | Status | Evidence so far |
|---|---|---|---|
| C18-01 | **Fault injection.** Repeat checkout, delivery, sale, collect, day and PC editing with dropped/reordered packets, duplicate/stale operations and disconnect before acceptance, during native work and after settlement. Verify release of abandoned resources and exactly one durable result. | ⬜ | Model tests only ([0.67](audit/phase-18.md#067-implementation-fault-and-save-recovery-sweep-18a)). |
| C18-02 | **Save recovery.** Interrupt native save/sidecar replacement, reject a corrupted or wrong-mode pair, and recover the last valid matching pair. Resume on a fresh host process, then rejoin. Compare balances, day, jobs, PC/part identities, claims, delivery state and hashes. | ⬜ | Model tests only. |
| C18-03 | **Two machines.** Run fresh and continued Career with both actor roles over Direct IP and an Epic invite code. Exercise ordinary work across multiple busy days, content mismatch behavior, recovery and guest rejoin. Record bandwidth, frame time and snapshot size and investigate observed regressions. | ⬜ | All runs so far used two games on one PC. |
| C18-04 | **Free Build regression.** Recheck menu/hosting, paired saves, building, owned-item paths, cabling and `/sync` after the shared code changes. Record the evidence separately from the skipped Free Build release phase. | 🟡 | Screw sharing was played in Free Build on 0.115–0.120 ([Free Build checklist](needs_testing.md)). The full recheck has not been run. |
| C18-05 | **Coverage and gaps.** Record a disposition for each Career-relevant audit factor and task type. Recheck observed gaps and document intentionally deferred modes, workshops, content and runtime-only variants. Close only when the supported two-player loop and its recovery pass. | ⬜ | |
