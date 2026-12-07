# PCBS2 Career job reference

Every Career job in game 1.17.02 with its tasks, rewards and customer PC, how jobs unlock, and what each level opens. Read from the game's files on December 7, 2026; nothing here was run in the game. The [Career checklist](../career-testing.md) uses this list.

Regenerate the tables after a game update with `python -I tools/career-data/extract_career_jobs.py --game <GameDir>` (needs `pip install UnityPy`). It writes the raw sheets, `career-jobs.json`, `story-table.md`, `random-jobs.md` and `replies.md` to `artiffacts/career-data/` (git-ignored). The prose sections need a manual check.

Evidence tags: **[A]** read from the game's data files, **[C]** inferred from the decompiled code, **[K]** guessed from a text key name.

## 0. Where the data comes from (all [A])

The job definitions are NOT ScriptableObjects. They are spreadsheet HTML exports stored as plain `TextAsset`s (UnityPy reads them fine, no type tree needed). `CareerDescNewReferenceContainer` (stub fields `m_storyJobData`, `m_randomJobData`, `m_objectiveData`, `m_randomObjectiveData`, `m_preBuildData`, `m_programRequirementsData`, `m_furnitureData`, `m_jobTypeData`) points at them and `CareerDescNew` parses them with the `JobDesc.ImportProp` column names (the constant names `"Career - Jobs.html"`, `"Level XP Balance.html"`, `"Constants.html"` are in `CareerDescNew.cs`).

| TextAsset name | Container file | What it holds |
|---|---|---|
| `Career - Jobs` | `sharedassets1.assets` | 241 story rows (see section 2/3) |
| `Career - Objectives` | `sharedassets1.assets` | 369 rows: objective id -> type/target/param (all story objective ids resolve here) |
| `Career - Random Jobs` | `sharedassets1.assets` | 174 random job templates (section 3b) |
| `Career - Random Objectives` | `sharedassets1.assets` | ~95 random objective templates, ids start `_` |
| `Career - PreBuild` | `sharedassets1.assets` | 130 customer-PC specs (part ids); many rows are `Serialized=Yes` meaning the PC is a `localPC-<ID>_CPB` blob |
| `Career - Program Requirements` | `sharedassets1.assets` | "Will it RUN?" profiles used by `CAN_PLAY` objectives |
| `Career - Furniture`, `Career - Job Types` | `sharedassets1.assets` | workbenches/shop fittings with min level+cost; job-type spawn rates |
| `Level XP Balance`, `Constants`, part sheets (`GPU`, `CPU`, ...) | `sharedassets0.assets` | level thresholds, `CareerConstants.*`, per-part unlock `Level` |
| `workshops` | `sharedassets1.assets` | JSON listing 3 workshop scenes |
| `localPC-*_CPB` / `_LSPPC` | `resources.assets` | serialized customer PCs (.NET BinaryFormatter `LocalPcSave`; NOT decoded, see section 6) |
| English text (`Job/<ID>_SUBJECT/_FROM/_BODY`, `Email/*`, `Objectives/*`) | `resources.assets` (I2 Localization source, English = first language) | read by the extraction script (11,145 keys incl. 818 `Job/` keys) |

The extraction script writes these sheets to `artiffacts/career-data/sheets/`.

## 1. How campaign progression works

### 1.1 Kudos (= XP) and levels [A]+[C]
- Kudos and XP are the same number. `CareerStatus.AddKudos` adds XP; `LevelProgression.GetLevel` = (number of thresholds `<= kudos`) + 1, capped at 30 [C: ISIL of `GetZeroIndexedLevel`]. Starting kudos `s_startingKudos = 100` [A] so a new career is level 1; level 2 needs 295 kudos.
- Thresholds (`Level XP Balance` sheet). "Reach level N+1 when kudos >= XP End of level N". `Max pending` = max unaccepted jobs the inbox may hold per day for that level; `Day budget` = XP budget per day fed to the generator.

| Level | XP End | Max pending in inbox | Per-day XP budget |
|---|---|---|---|
| 1 | 295 | 2 | 1250 |
| 2 | 1095 | 2 | 1250 |
| 3 | 1495 | 2 | 1250 |
| 4 | 2095 | 3 | 1250 |
| 5 | 3495 | 2 | 1250 |
| 6 | 5090 | 2 | 1250 |
| 7 | 5695 | 2 | 1500 |
| 8 | 7302 | 2 | 1500 |
| 9 | 9365 | 2 | 1500 |
| 10 | 12530 | 2 | 1500 |
| 11 | 15386 | 2 | 1500 |
| 12 | 18470 | 2 | 1750 |
| 13 | 21808 | 2 | 1750 |
| 14 | 25434 | 3 | 1750 |
| 15 | 29386 | 3 | 2000 |
| 16 | 33712 | 3 | 2000 |
| 17 | 38466 | 3 | 2000 |
| 18 | 43716 | 3 | 2000 |
| 19 | 49542 | 3 | 2000 |
| 20 | 56079 | 3 | 2000 |
| 21 | 62520 | 3 | 2250 |
| 22 | 68962 | 3 | 2250 |
| 23 | 75404 | 3 | 2500 |
| 24 | 81845 | 3 | 2500 |
| 25 | 88287 | 3 | 2500 |
| 26 | 94728 | 3 | 2500 |
| 27 | 101170 | 3 | 2500 |
| 28 | 107612 | 3 | 3000 |
| 29 | 114053 | 3 | 3000 |
| 30 | 120495 | 3 | 3000 |

- `s_maximumLevel = 30` [A]. Reaching level 30 triggers the `EndGameEmail` ("Business is BOOMING", from Uncle Tim, `Email/ALL_JOBS_COMPLETE*`), once [C: `AddKudos` compares level to `CareerConstants.s_maximumLevel`; the e-mail text says "finished all the story missions" but the trigger is max level, not story completion].
- On every level-up `AddKudos` creates a `LevelUpMessage` e-mail ("Levelled Up!", `Email/NEW_LEVEL_*`: lists newly unlocked components, current shop items and a teaser for the next milestone), calls `Achievements.OnLevel`, `Tutorial.OnLevelUp`, and checks hard-mode unlock (`Achievements.IsHardModeUnlocked`, e-mail `Email/UNLOCK_HARDMODE_*`) [C].
- The first time the `BONGLE` part/feature is unlocked a "I'm in Asia!" e-mail (`Email/BONGLE_*`, from `FROM_WELLWISHER` = Uncle Tim) is added [C]. Share offers (`Email/SHARE_OFFER_*`, Uncle Tim begging for money) are tied to levels per `s_shareOffers = 10:10:5000,15:10:7500,20:10:10000,24:21:15000,27:24:20000,30:25:30000` (level:percent:cost) [A].

### 1.2 Story jobs vs random jobs [A]+[C]
- Every row of `Career - Jobs` is a "story" job (`JobDesc.m_isStory`). Each has: `Min level`, `Prerequisite` (comma list of job ids that must be in the completed list, `CareerDescNew.AllPrerequisitesMet`), optional `Multi Master ID` / `Is Multi Master`, `Type`, `Skippable`, `AutoAccept`, `Leave Out`, `Parts Provided`, cash (`Cash Labour` = labour pay, `Cash Parts` = parts budget), `Star Rating` (always 5), `PreBuild Id` (customer PC from `Career - PreBuild`), `Persist PC Id` (job reuses the PC left by an earlier job of the same customer), up to 5 `Objective/Limit` ids, `Band Cost`, `Percentage Penalty` (meaning of last two not verified: UNSURE).
- **Min level is only a floor.** 37 prerequisite links point at a job with a higher min level than the dependent job (e.g. `FANCY_DRESS_SHOP_3` L10 needs `FANCY_DRESS_SHOP_1` L14; all `*_REPLY` messages are L1), so the real gate is the prerequisite chain, and the "eff." level in the table is max(own level, level of prerequisites).
- Random jobs (`Career - Random Jobs`) are templates with `Min/Max level` (first at **L6**), `Prereq Rating`/`Prereq Max Rating` (Bongle star rating of the player, `Email/PREREQ_RATING`), `Budget %`, `Min/Max Cash Reward`, `XP Reward`, objective templates (`_ReplaceEasy`, `_RamHard`, ... in `Career - Random Objectives`) and optional objectives. All are `Delivery Type = Workshop` [A].
- Daily spawn [C]: `CareerDescNew.PerformJobSearch` -> `FindJobDescs(parameters, XPBudgetLeft, JobAmount)`. Limits: `LevelProgression.GetMaxPendingJobsPerDayForLevel` and `CareerStatus.GetTotalPendingJobsInInbox` (the table's "Max pending" column), daily XP budget, `s_minJobsPerDay=3`, `s_maxJobsPerDay=4` [A]. `s_chanceStoryJob = 100` [A] (story jobs are always preferred when one is eligible [K/C: not fully traced]). Random jobs fill remaining slots through `SelectRandomJobProportional` with `JobTypeAppearedRecently` / `AnyObjectiveTypesAppearedRecently` anti-repeat (`s_jobTypeCheckLimit = 3`) and `Job Types` spawn rates (only `BUILD` has a positive spawn rate 0.09; others -1 = not random-spawned) [A].
- Random jobs may use **pregenerated** PCs: `PregeneratedJobCollections/PregenJobCollection_{0}_{1}`, `PregeneratedJobCode/JobPregenAsset_{0}_{1}`, `PregeneratedPCBayCollections/...` (`TryGetPregeneratedJobData`, `PregenJob`) [A: path constants in `CareerDescNew.cs`]. These live in addressables (not searched). Modifier objectives are appended at generation (`AddModifierObjectives`; `s_modifierObjectives = _TimeWeek,_TimeDays_,TimeTomorrow,_CustomiseOnGlass,_SpendLessThan,_Diagnose` with spawn chances `50,50,50,30,35,50`) [A].
- Job lifecycle [C]: `Job.Init` appends a `BootToOS` objective when `RequireBootToOS` and a `ReturnPC` objective when none exists (so every job ends with "Place in the Delivery Area"). **Skippable** jobs expire after `s_jobExpiry = 5` working days (`s_NGPJobExpiry = 2`) and show a Reject button; **non-skippable** jobs never expire and cannot be rejected (`Job.CheckExpiry` and `GetNegativeAction` test `JobDesc.m_isSkippable`). `AutoAccept` jobs are accepted automatically (`OnAccept`).
- `Leave Out = Yes` rows (`PERSON_6`, `TOOHOT_1`) are excluded [C inferred from field name `m_leaveOut`; seen in a Compare in `FindNewJobDesc`].
- Multi-jobs (`MultiJob`): parent row `Is Multi Master=Yes` with children rows naming it in `Multi Master ID`. Parent has no objectives; each child is a separate PC with its own objectives (`COMPANY_MAN_1` -> `_A`,`_B`; `SPEED_DATER_2` -> `_A`,`_B`) [A].
- Reply e-mails (`*_REPLY`, type MESSAGE) and chain messages (`ZOO_MAN_3`, `ZOO_MAN_4`, `SUBJECT_N170_3`, `TIM_SHENANIGANS_*`) are jobs of type MESSAGE: no PC, no objectives, just an e-mail [A].
- Approx. total story XP in the sheet (non-message, not leave-out, parents only): about 69,400 [A computed], i.e. story alone reaches roughly level 21; levels 22-30 are purely random-job driven [C/guess].

### 1.3 What unlocks per level
- **Components** [A]: each part row in the part sheets has a `Level`. Count of newly unlocked rows per level (all sheets; level 1 = starter catalogue incl. all peripherals/cables): 
  - L0 {'Misc': 1}
  - L1 {'CPU': 11, 'Cables': 52, 'Case Fans': 23, 'Cases': 13, 'Coolers': 3, 'Decoration': 2, 'GPU': 14, 'Headsets': 43, 'Keyboards': 63, 'Mice': 72, 'Microphones': 11, 'Misc': 38, 'Monitors': 21, 'Motherboard': 7, 'Mousepads': 58, 'PSU': 4, 'Pipes': 2, 'PowerSplitter': 9, 'RAM': 9, 'Storage': 5, 'Water Coolants': 1}
  - L2 {'CPU': 16, 'Case Fans': 5, 'Cases': 6, 'Coolers': 5, 'GPU': 5, 'Motherboard': 2, 'PSU': 4, 'RAM': 8, 'Storage': 5}
  - L3 {'CPU': 14, 'Cables': 8, 'Case Fans': 6, 'Cases': 13, 'Coolers': 5, 'GPU': 6, 'Misc': 2, 'Motherboard': 9, 'PSU': 6, 'RAM': 8}
  - L4 {'CPU': 4, 'Case Fans': 6, 'Cases': 14, 'Coolers': 3, 'GPU': 7, 'Misc': 3, 'Motherboard': 3, 'PSU': 5, 'RAM': 8, 'Storage': 2}
  - L5 {'CPU': 6, 'Cables': 8, 'Case Fans': 6, 'Cases': 9, 'Coolers': 8, 'GPU': 7, 'LEDStrip': 4, 'Misc': 11, 'Motherboard': 4, 'PSU': 5, 'RAM': 12}
  - L6 {'CPU': 8, 'Cables': 8, 'Case Fans': 6, 'Cases': 11, 'Coolers': 14, 'GPU': 10, 'Misc': 4, 'Motherboard': 16, 'PSU': 9, 'RAM': 19, 'Storage': 5}
  - L7 {'CPU': 11, 'Cables': 4, 'Case Fans': 5, 'Cases': 17, 'Coolers': 7, 'GPU': 10, 'Motherboard': 11, 'PSU': 3, 'RAM': 12}
  - L8 {'CPU': 7, 'Cables': 6, 'Case Fans': 18, 'Cases': 22, 'Coolers': 14, 'GPU': 7, 'Misc': 3, 'Motherboard': 20, 'PSU': 5, 'RAM': 10, 'Storage': 9}
  - L9 {'CPU': 6, 'Cables': 6, 'Case Fans': 10, 'Cases': 22, 'Coolers': 9, 'GPU': 11, 'Misc': 1, 'Motherboard': 14, 'PSU': 5, 'RAM': 14, 'Storage': 1}
  - L10 {'CPU': 5, 'Cables': 10, 'Case Fans': 10, 'Cases': 21, 'Coolers': 9, 'GPU': 14, 'Motherboard': 13, 'PSU': 7, 'Pipes': 43, 'RAM': 26, 'Storage': 12, 'Water Coolants': 11, 'Water Cooled GPU': 8, 'Water Cooling': 110}
  - L11 {'CPU': 6, 'Cables': 6, 'Case Fans': 8, 'Cases': 21, 'Coolers': 12, 'GPU': 10, 'Misc': 1, 'Motherboard': 3, 'PSU': 5, 'RAM': 17, 'Storage': 4, 'Water Cooled GPU': 5}
  - L12 {'CPU': 6, 'Cables': 6, 'Case Fans': 11, 'Cases': 34, 'Coolers': 10, 'GPU': 16, 'Motherboard': 5, 'PSU': 3, 'RAM': 11, 'Storage': 9, 'Water Cooled GPU': 5, 'Water Cooling': 12}
  - L13 {'CPU': 5, 'Cables': 6, 'Case Fans': 6, 'Cases': 37, 'Coolers': 6, 'GPU': 14, 'Motherboard': 2, 'PSU': 4, 'RAM': 16, 'Storage': 3, 'Water Cooled GPU': 4}
  - L14 {'CPU': 10, 'Cables': 4, 'Case Fans': 8, 'Cases': 19, 'Coolers': 7, 'GPU': 20, 'Motherboard': 12, 'PSU': 2, 'RAM': 16, 'Storage': 5, 'Water Coolants': 4, 'Water Cooled GPU': 2}
  - L15 {'CPU': 10, 'Cables': 4, 'Case Fans': 4, 'Cases': 20, 'Coolers': 13, 'GPU': 18, 'Motherboard': 4, 'PSU': 8, 'RAM': 16, 'Storage': 11, 'Water Cooled GPU': 1, 'Water Cooling': 13}
  - L16 {'CPU': 2, 'Cables': 4, 'Case Fans': 5, 'Cases': 13, 'Coolers': 17, 'GPU': 16, 'Motherboard': 4, 'PSU': 2, 'RAM': 23, 'Storage': 7, 'Water Cooled GPU': 4}
  - L17 {'CPU': 7, 'Cables': 3, 'Case Fans': 4, 'Cases': 11, 'Coolers': 11, 'GPU': 14, 'Motherboard': 6, 'PSU': 2, 'RAM': 18, 'Water Coolants': 6, 'Water Cooled GPU': 6}
  - L18 {'CPU': 12, 'Cables': 5, 'Case Fans': 6, 'Cases': 9, 'Coolers': 7, 'GPU': 11, 'Motherboard': 7, 'PSU': 3, 'RAM': 7, 'Storage': 3, 'Water Cooled GPU': 4, 'Water Cooling': 5}
  - L19 {'CPU': 2, 'Cables': 3, 'Case Fans': 10, 'Cases': 14, 'Coolers': 5, 'GPU': 10, 'Motherboard': 4, 'PSU': 2, 'RAM': 2, 'Water Coolants': 4, 'Water Cooled GPU': 2}
  - L20 {'CPU': 31, 'Cables': 8, 'Case Fans': 11, 'Cases': 8, 'Coolers': 11, 'GPU': 7, 'Motherboard': 3, 'PSU': 4, 'RAM': 2, 'Storage': 4, 'Water Cooled GPU': 2, 'Water Cooling': 5}
  - L21 {'Cables': 5, 'Case Fans': 16, 'Cases': 5, 'Coolers': 5, 'GPU': 2, 'Motherboard': 2, 'PSU': 2, 'Water Coolants': 6, 'Water Cooling': 3}
  - L22 {'Cables': 3, 'Case Fans': 15, 'Cases': 9, 'Coolers': 3, 'GPU': 8, 'Motherboard': 2}
  - L23 {'Case Fans': 16, 'Cases': 9, 'Coolers': 9, 'GPU': 4, 'Motherboard': 2, 'Water Coolants': 4}
  - L24 {'Cables': 4, 'Case Fans': 4, 'Cases': 4, 'Coolers': 1, 'GPU': 4, 'Motherboard': 2}
  - L25 {'Case Fans': 3, 'Cases': 4, 'Coolers': 2, 'GPU': 13, 'Motherboard': 2, 'Storage': 3, 'Water Coolants': 4}
  - L26 {'Cables': 4, 'Case Fans': 8, 'Cases': 5, 'Motherboard': 1}
  - L27 {'Cases': 4, 'Water Coolants': 2}
  - L28 {'Cables': 4, 'Case Fans': 5, 'Cases': 3}
  - L29 {'Cases': 4, 'Misc': 1, 'Water Coolants': 2}
  - L30 {'Cables': 2, 'Case Fans': 2, 'Cases': 1, 'Misc': 1, 'Motherboard': 1}

  Notable: water cooling parts (`Pipes`, `Water Cooling`, `Water Coolants`, `Water Cooled GPU`) first appear at **L10**; LED strips at L5; GPU/CPU catalogue grows every level. [A]
- **Features** [A: `CareerConstants`]: `s_binningUnlockLevel = 5` (binning), `s_deliddingUnlockLevel = 11` (delid; story `DELID_JOB` is L11), `s_peripheralsUnlockLevel = 8`, `s_caseModUnlockLevel = 1`, `s_workOnPcUnlockLevel = 1`, `s_waterCoolingUnlockLevel = 1` (the feature; the parts come at L10), `s_minLevelShopRenovationOffers = 3`, `s_minLevelWorkshopUpgradeOffers = 15`, `s_decoratorEmailMinLevel = 6`, `s_decoratorUnlockDay = 7`, `s_tabletUnlockDay = 1`. Hard mode unlock level `s_unlockHardModeLevel` is a code constant (value not in the sheet).
- **Furniture** [A: `Career - Furniture` = MinLevel/Cost]: `WORKBENCH_2..6` L2 cost 100 each; `SHOP_DISPLAY_1..4` L9/L14/L16/L18 cost 50; `CUPBOARD` L12 cost 50; `SHOP` L9 cost 500.
- **Shop renovation / workshop upgrades** [A+C]: at level 3 (`s_minLevelShopRenovationOffers`) `AddKudos` calls `GenerateShopUpgradeEmail` -> `ShopUpgradeEmail` ("WHY WAIT? EXPAND TODAY!", from sales@growur.biz, `Email/SHOP_RENNOVATION_*`). `UpgradeShop` / `PostShopRennovation` load scene `Stage_02_Workshop_Shop_Rundown` (the third entry of the `workshops` JSON; the other two are `Stage_02_Workshop` and `Stage_00_ANewStart`). `s_unlockInNewShop = PCBAY,RETAILAPP`: renovating unlocks the PC Bay (Spares'N'Repairs) and Retail apps. From level 15, workshop-upgrade offers arrive (`Email/WORKSHOP_UPGRADE_OFFER_FORMAT_1..3`: growur.biz, Neutron Industries, Mike@NolanIndependentTradesman; base price 400, `s_upgradeWorkshopRentIncrease` 100, utility +60).
- **Big Bob's / Regency Supplies decorator mails** [A+C]: `Email/DECORATOR_DISCOUNT_OFFER_{FROM,SUBJECT,BODY}_1` = offers@bigbobs.biz "HUGE DISCOUNTS INSIDE!" (Big Bob's Business Barn), `_2` = customer-outreach@regencysupplies.co.uk "Greetings from Regency Supplies". Decorator tablet app unlocks on day 7 (`s_decoratorUnlockDay`), discount mails need level >= 6, spawn chance 0.6, discount 10-35%. Uncle Tim's `DECORATOR_CREDIT_OFFER` "Free stuff!" gives a 500 credit (`s_decoratorCreditOffer`). Theme-sale mails (`Email/PA_THEME_*`, `LTT_THEME_*`, `MSI_THEME_*`, `AMD_THEME_*`; class `NewThemeEmail`). **UNSURE**: the keys `Job/WORKSHOP_1_*` ("A Big Welcome from Big Bob's!", sender field text "ONE TIME DEAL.So don't miss out.") and `Job/WORKSHOP_2_*` (Regency) exist in localization but have no row in `Career - Jobs` and no native getter references -> look like an older version of the same offers.
- **Tablet** [A+C]: Uncle Tim's `Email/TABLET_ARRIVAL_*` ("Your shiny new tablet!") after the first day; `WELCOME` e-mail says a gift arrives tomorrow. `TabletOnboarding` is keyed to job `CASE_BORED_1` [C]. Default career tablet apps `EMAIL,SHOP,MUSICPLAYER,CABLEAPP,RAMWIZZ,RANK`; apps installed on unlock `DECORATOR,THERMAL,CABLEAPP,GIFAPP` [A].
- **Rent/utilities/bank** [A]: `s_startingRent = 400`, rent/UniCo electricity e-mails (`Email/RENT_*`, `ELECTRICITY_*`), MegaCorp bank overdraft mails (free overdraft 1000, max 3000, hard limit 4000, 10/day fee, frozen account), `s_startingCash = -15` (100 for NGP).
- **Sticker pack gating by completed jobs** [C]: `CareerStatus.AllowStickerUnlock` checks completion of `CASE_BORED_1`, `CASE_BORED_2`, `HAIR_SALON_1`, `BURGERBILL_1`, `MUMCASE_1`, `UPCOMING_RAPPER_2`, `GANGSTER_GRANNY_2` (matches the sticker objectives of those jobs).

### 1.4 Tutorials / onboarding [A: enums, C: wiring]
- Career first session = scene `Stage_00_ANewStart`, driven by `NewStartOnboarding` (enum `NewStartEnum`, 28 steps): `LOAD_WORKSHOP, SETUP_PLAYER, SHOW_INTRO, READ_NOTE, COLLECT_GPU, COLLECT_PC, GO_TO_DESK, REMOVE_PANEL, REMOVE_PCI, REMOVE_PCI_COVER_00, REMOVE_PCI_COVER_01, INSTALL_GPU, INSTALL_PCI(lock), CABLE_GPU, INSTALL_SIDE_PANEL, EXIT_WORKBENCH, PLACE_UNDER_DESK, BOOT_PC, OPEN_EMAIL, SELECT_INBOX, SELECT_PAINT_CASE, ACCEPT_PAINT_CASE, SELECT_ACCEPTED_TAB, SELECT_VIRUS_SCAN, GO_TO_VIRUS_SCAN, FINISHED, COMPLETE`. The GPU installed is `GPU_NVIDIA_11` (GeForce RTX 3080, "Your Dream PC" mail `ANEWSTART_DREAMPC`). Job id **`START_A`** is the dream-PC "job" (prebuild `START_A`, loc text literally "(PLACEHOLDER) Clean my PC"); it has NO row in the jobs sheet and is only compared in `Tutorial.OnEnterWorkState` [C]. The first inbox then offers `CASE_BORED_1` (Paint It Red, accepted in-tutorial) and `START_B_1` (virus) [A+C]. Uncle Tim's `WELCOME` e-mail ("A lucky escape!") is added by `CareerStatus.WaitForModeDetermination` when the first jobs are spawned.
- First work day for `START_B_1` = `FirstDayProgressionOnboardings` (`FirstDayActionsEnum`): `PICKUP_DELIVERY, TAKE_TO_WORKBENCH, ENTER_WORKBENCH, INSTALL_USB, CONNECT_CABLES, POWER_PC, OPEN_APP, RUN_SCAN, CLEAR_VIRUS, EXIT_WORKBENCH, PICKUP_PC, TAKE_TO_DELIVERY, HAND_IN_JOB, SELECT_EMAIL, COLLECT_REWARD, FINISH, COMPLETE`. `JobTutorial` step enum has 712 entries (VIRUSSCAN_*, FIRSTDAY_*, CASE_BORED_1_SPRAY_*, CABLES_*, WCCPU_*, WCRAM_*, WCMOBO_*, DELID_*, CPUOC_*, GPUOC_*, RAM_WIZZ_*, CLONEOS_*, BENCHMARK_*, CINEBENCH_*, SHOP_*, ... plus `_CONTROLLER` variants) in `PCBS2/JobTutorial.cs`.
- Job -> onboarding class registration (`JobTutorialHintUi.SetupOnboardingClasses`) [C]. A job listed here triggers a guided tutorial the first time:

| Job id | Onboarding class (what is taught) |
|---|---|
| `START_B_1` | `NewStartOnboarding` (+ `FirstDayProgressionOnboardings`: virus scan, USB tools, remove junk) |
| `CASE_BORED_1` | `PaintCaseOnboarding` (+ `TabletOnboarding`) |
| `CASE_BORED_2` | `ApplyStickerOnboarding` |
| `START_C_1` | `AirCoolerOnboardings` (apply paste / swap cooler) |
| `START_C_2` | `WillItRunOnboardings` (Will it RUN app, Fortnite min) |
| `START_D_2` | `InstallOSOnboarding` (new SSD, `SSD_ADATA_1`) |
| `ANIMALGIRL_1` | `BenchmarkOnboarding` (3DMark, Rank app) |
| `BIRDMAN_3` | `ApplyThemeOnboarding` |
| `CASE_MATCHMY_2` | `CustomCablesOnboardings` |
| `OS_CLONE_1` | `CloneOSOnboarding` (clone OS to `SSD_ADATA_7`) |
| `USE_TABLET_1` | `ThermalAppOnboarding` |
| `WC_INTRO_1` | `WaterCooledGPUOnboardings` (EKWB_WC_GPU_1) |
| `WC_INTRO_2` | `CWCRamOnboardings` |
| `ICEMAN_1` | `CWCMoboOnboardings` (EKWB pump/radiator) |
| `ICEMAN_2` / `WC_GPU_SHOWCASE_1` | `CWCGpuOnboardings` (job ids seen in class) |
| `PERSON_3` | `CWCCpuOnboardings` |
| `DYNAMICDUO_1` | `CinebenchOnboardings` |
| `HAUNTED_LIBRARIAN_1` | `FanAppOnboarding` |
| `OVERCLOCKER_GEEK_1` | `OverclockingGPUOnboarding` (GPUTuner, OCCT) |
| `OVERCLOCKER_GEEK_2` / `OC_CPU_SHOWCASE_1` | `OverclockingCPUOnboarding` (BIOS OC) |
| `OVERCLOCKER_GEEK_3` | `RamWizzOnboarding` |
| `LED_SHOWCASE_1` | `LightingAppOnboarding` |
| (no job) | `RenameBusinessOnboarding`, `SparesNRepairsOnboarding` (`PCBAY`, `STOREFRONT_PC_1`), `RepairPCOnboarding`, `InstallM2`, `DustRemovalOnboarding`, `ShopFrontOnboardings` (`RETAILAPP`) |

The `DELID_JOB` tutorial (`DELID_*` steps) lives in the delid state classes, not this registry [C: not traced].

## 2. Ordered story jobs (recommended acceptance order)

**Order caveat [C+guess]**: the game does not enforce a single order. A job becomes eligible when kudos >= `Min level` threshold AND every prerequisite is completed; the daily generator then picks among eligible jobs under the pending/XP caps. The sheet is not strictly ordered, so the table is sorted by *effective level* (max of own and prerequisite levels), ties by sheet row order, with prerequisites always first. Items within the same effective level are interchangeable. Multi-job children are shown as `n.A`, `n.B`.

Column notes: "Reward" = `XP Reward`; `labour` = cash paid for labour; `parts` = parts budget (customer-funded purchases) [A]. `Type` is the sheet type. Each task shows the sheet id and the decoded `Career - Objectives` row. Every job also gets auto `BootToOS`/`ReturnPC` objectives [C]. `DoNotCustomiseGlass` and `Spend...`/`...WorkingDays` are constraints/limits. Hidden objectives: none are listed for story jobs; `DIAGNOSE` jobs hide REPLACE_PART/CLEAN/SCAN/PASTE objectives and PC status by design (objective comment in sheet) [A]. Customer PC: `prebuild X` = row of `Career - PreBuild`; `same PC as X` = the PC carried over from job X's customer. 141 top-level rows (plus 4 multi children) are in the table.

| # | Job | Subject | From | Level | After | Type | Tasks | Reward | Flags | Customer PC |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | `START_B_1` | Help needed with virus | g.aubin@cricketnet.com | L1 | - | SCAN | `Scan` remove viruses | 150 XP; labour 120; parts 0 | auto-accept, non-skippable | prebuild START_B_1; kept for later jobs |
| 2 | `CASE_BORED_1` | Paint It Red | kasante@kasante-visions.uk | L1 | - | CUSTOMISE | `PaintCaseRed` paint the case Red | 150 XP; labour 120; parts 0 | non-skippable | prebuild CASE_BORED_1; kept for later jobs |
| 3 | `START_C_1` | BROKEN COOLER!!! | dasurfzone96@memeail.com | L1 | - | FIX | `ReplaceCooler` replace the Air Cooler | 200 XP; labour 170; parts 50 | non-skippable | prebuild START_C_1 |
| 4 | `START_D_2` | Calamity! | g.aubin@cricketnet.com | L2 | START_B_1 | FIX | `ReplaceHDD` replace the HDD | 200 XP; labour 170; parts 130 | non-skippable | same PC as START_B_1 |
| 5 | `CASE_MATCHMY_1` | PARTY TIME YES MATE | bigjaypartyman@ravenation-forever.uk | L2 | - | CUSTOMISE | `PaintCaseGreenNoGlass` paint the case Green; `DoNotCustomiseGlass` don't customise the glass | 200 XP; labour 180; parts 20 | non-skippable | prebuild CASE_MATCHMY_1; kept for later jobs |
| 6 | `START_C_3` | New CPU Needed | marty.logg@wahu.com | L2 | - | FIX | `ReplaceCPU` replace the CPU | 200 XP; labour 170; parts 140 | non-skippable | prebuild START_C_3 |
| 7 | `START_D_1` | graphics upgrade? | elbelle07@beyondmail.com | L2 | - | UPGRADE | `Install_970_GPU` install any GeForce GTX 970 | 200 XP; labour 170; parts 650 | non-skippable | prebuild START_D_1 |
| 8 | `TEEN_1` | Need a nice case | coolkid@streetlit.com | L2 | - | CUSTOMISE | `PaintCaseYellow` paint the case Yellow; `DoNotCustomiseGlass` don't customise the glass | 200 XP; labour 180; parts 0 | non-skippable | prebuild TEEN_1; kept for later jobs |
| 9 | `START_D_3` | Power... POWWEEERRRR! | edmund.vile@ioav.org | L2 | - | UPGRADE | `Install_600W_PSU` install ADATA XPG Core Reactor 650W (PSU_Adata_1) | 200 XP; labour 170; parts 250 | non-skippable | prebuild START_D_3 |
| 10 | `CASE_BORED_2` | Sticking point | kasante@kasante-visions.uk | L3 | CASE_BORED_1 | CUSTOMISE | `ApplyStickersEmoji` apply 6 stickers from Emojis | 100 XP; labour 120; parts 20 | non-skippable | same PC as CASE_BORED_1 |
| 11 | `START_B_2` | Assistance is required | darby.tarquin@mullington.org.uk | L3 | - | UPGRADE | `Install_ADATA_Ultimate_SU650_960GB` install ADATA Ultimate SU650 960GB (SSD_ADATA_8) | 200 XP; labour 170; parts 350 | non-skippable | prebuild START_B_2; kept for later jobs |
| 12 | `START_C_2` | need upgrade to get content for my channel | joshimon469@borenet.com | L4 | - | UPGRADE | `PlayFortnite_min` PC can run fortnite_min | 300 XP; labour 220; parts 200 | non-skippable | prebuild START_C_2 |
| 13 | `TEEN_2` | ram? | coolkid@streetlit.com | L4 | TEEN_1 | UPGRADE | `16gigRAM` 16 GB RAM or more; `Scan` remove viruses | 300 XP; labour 230; parts 100 | non-skippable | same PC as TEEN_1 |
| 14 | `MMO_PLAYER_1` | Arrrr!! | capncod98@saltydogs.uk | L4 | - | UPGRADE | `Install_1060_GPU` install any GeForce GTX 1060-6GB | 200 XP; labour 170; parts 550 | non-skippable | prebuild MMOPLAYER_1 |
| 15 | `BURGERBILL_1` | Slap me with a burger... | ManagerJill@burgerbills.com | L4 | - | CUSTOMISE | `ApplyStickerBurger` apply 1 x sticker Emoji_Burger; `ApplyStickersFood` apply 5 stickers from Foods | 200 XP; labour 180; parts 20 | non-skippable | prebuild BURGERBILL_1; kept for later jobs |
| 16 | `BIRDMAN_1` | Exciting sighting | r.milworm@rcos.org.uk | L4 | - | UPGRADE | `Upgrade_2250gb` 2000 GB storage or more | 200 XP; labour 170; parts 250 | non-skippable | prebuild BIRDMAN_1; kept for later jobs |
| 17 | `OS_CLONE_1` | I need a new SSD drive. | chuckswood@wouldchuckwood.com | L5 | - | CLONE | `Install_ADATA_Ultimate_SU650_480GB` install ADATA Ultimate SU650 480GB (SSD_ADATA_7); `CloneOS_SSD` clone the OS to the SSD | 400 XP; labour 280; parts 200 | non-skippable | prebuild OS_CLONE_1 |
| 18 | `ANIMALGIRL_1` | upgrade needed please | aiden.maccarthy@rsapc.org.uk | L5 | - | UPGRADE | `Benchmark2000` 3DMark Time Spy score 2000 or more | 300 XP; labour 220; parts 400 | non-skippable | prebuild ANIMALGIRL_1; kept for later jobs |
| 19 | `BIRDMAN_2` | Water fowl-up | r.milworm@rcos.org.uk | L5 | BIRDMAN_1 | FIX | `ReplaceMotherboard` replace the Motherboard; `ReplacePSU` replace the PSU | 400 XP; labour 280; parts 300 | non-skippable | same PC as BIRDMAN_1 |
| 20 | `HAIR_SALON_1` | We need a cuter computer! | frances@qtcuts.uk | L5 | - | CUSTOMISE | `PaintCasePurple_WithStickers` paint the case Purple; `ApplyStickersHeart` apply 4 x sticker Emoji_Heart; `DoNotCustomiseGlass` don't customise the glass | 300 XP; labour 240; parts 0 | non-skippable | prebuild HAIR_SALON_1; kept for later jobs |
| 21 | `BIRDMAN_3` | Camo Case… | r.milworm@rcos.org.uk | L6 | BIRDMAN_2 | CUSTOMISE | `ApplyThemeCamo` apply case theme Camo_Green | 100 XP; labour 120; parts 20 | non-skippable | same PC as BIRDMAN_1 |
| 22 | `USE_TABLET_1` | There is more than my ovens getting hot in here.... | Bakerboyjoe@cupcakeconjurers.com | L6 | - | DIAGNOSE | `ReplaceFaultyRAM` replace the faulty RAM; `Diagnose` faults hidden: diagnose | 400 XP; labour 280; parts 60 | non-skippable | prebuild USE_TABLET_1; kept for later jobs |
| 23 | `PHSYICS_STUDENT_1` | Need speed for thesis data set (urgent) | csagen@scammshire.ac.uk | L6 | - | UPGRADE | `Install_i7_6700K` install Intel Core i7-6700K (CPU_Intel_34) | 200 XP; labour 170; parts 300 | skippable | prebuild PHYSICS_STUDENT_1 |
| 24 | `CASE_MATCHMY_2` | NEW IDEA FROM DJ COMPUTER LOL | bigjaypartyman@ravenation-forever.uk | L6 | CASE_MATCHMY_1 | CUSTOMISE | `Cables_green` cable colour Any,Green | 200 XP; labour 170; parts 10 | non-skippable | same PC as CASE_MATCHMY_1 |
| 25 | `ZOO_MAN_1` | From one IT pro to another... | management@newtonzoo.org | L6 | - | UPGRADE | `Install_Ryzen5_1600X` install any Ryzen 5 Six Core 1600X | 200 XP; labour 170; parts 300 | non-skippable | prebuild ZOO_MAN_1; kept for later jobs |
| 26 | `PERSON_7` | Old but still "lit"! | rgbabelutte@krikiweb.com | L7 | - | UPGRADE | `Install_Blue_Music` all RGB lights Blue:MUSIC:All | 300 XP; labour 220; parts 200 | skippable | prebuild PERSON_7 |
| 27 | `CRAZY_CABLER_1` | Custom Cable This Computer | clivethecableguy@cablemytv.net | L7 | CASE_MATCHMY_2 | CUSTOMISE | `Custom_cables_red_blue_green` custom cables Red/Green/Blue | 200 XP; labour 200; parts 50 | non-skippable | prebuild CRAZY_CABLER_1 |
| 28 | `ANIMALGIRL_2` | big cat pattern | aiden.maccarthy@rsapc.org.uk | L7 | ANIMALGIRL_1, BIRDMAN_3 | CUSTOMISE | `ApplyThemeLeopard` apply case theme Leopard | 100 XP; labour 120; parts 10 | skippable | same PC as ANIMALGIRL_1 |
| 29 | `USE_TABLET_2` | More heat | Bakerboyjoe@cupcakesupreme.com | L7 | USE_TABLET_1 | DIAGNOSE | `ReplaceFaultyGPU` replace the faulty GPU; `Diagnose` faults hidden: diagnose | 400 XP; labour 280; parts 570 | skippable | same PC as USE_TABLET_1 |
| 30 | `DECKYDAN_1` | Can't play my game... | deckydan@paintitup.com | L7 | - | UPGRADE | `PlayTanks_rec` PC can run tanks_rec | 300 XP; labour 220; parts 350 | skippable | prebuild DECKYDAN_1; kept for later jobs |
| 31 | `START_D_4` | Be my angel investor? | pshart442@freemail.uk | L7 | - | BUILD | `PlayOffice_rec` PC can run microsoft_office_rec; `Spend600` spend less than 600 | 1100 XP; labour 370; parts 600 | skippable | - |
| 32 | `MUMCASE_1` | Is this working... what goes here... | Dylansmum@inlook.com | L7 | - | CUSTOMISE | `PaintCaseBlack_WithSticker` paint the case Black; `ApplyStickerHeart` apply 1 x sticker Emoji_Heart | 200 XP; labour 180; parts 100 | skippable | prebuild MUMCASE_1; kept for later jobs |
| 33 | `PERSON_8` | Can you help me out, kidderino? | bubsy@quickclownhire.uk | L7 | - | UPGRADE | `Upgrade_512gb_m2` 512 GB M.2 or more; `Install_Gigabyte_B250M_Gaming_5` install GIGABYTE GA-B250M-Gaming 5 (Motherboard_GIGABYTE_16); `Spend450` spend less than 450 | 900 XP; labour 510; parts 450 | skippable | prebuild PERSON_8 |
| 34 | `CASE_MATCHMY_3` | DJ computer wants something else?? | bigjaypartyman@ravenation-forever.uk | L7 | CASE_MATCHMY_2 | CUSTOMISE | `Cables_blue` cable colour Any,Blue | 200 XP; labour 170; parts 10 | skippable | same PC as CASE_MATCHMY_1 |
| 35 | `USE_TABLET_3` | I'm on the verge of throwing it in the ovens... | Bakerboyjoe@cupcakesupreme.com | L7 | USE_TABLET_2 | DIAGNOSE | `ReplaceFaultyMotherboard` replace the faulty Motherboard; `Diagnose` faults hidden: diagnose | 400 XP; labour 280; parts 240 | skippable | same PC as USE_TABLET_1 |
| 36 | `MUMCASE_2` | what the **** | Dylansmum@inlook.com | L7 | MUMCASE_1 | CUSTOMISE | `PaintCaseRed_WithStickers` paint the case Red; `ApplyStickersWarningSigns` apply 5 stickers from WarningSigns | 200 XP; labour 180; parts 0 | skippable | same PC as MUMCASE_1 |
| 37 | `UPCOMING_RAPPER_1` | Earn Ya Stripez | lil-bigbeats@users.tunelagoon.com | L7 | - | CUSTOMISE | `Cables_black_orange` cable colour Any,Black/Orange | 200 XP; labour 170; parts 150 | skippable | prebuild UPCOMING_RAPPER_1; kept for later jobs |
| 38 | `HAIR_SALON_2` | Pete's big green machine | frances@qtcuts.uk | L8 | HAIR_SALON_1 | CUSTOMISE | `ApplyThemeClouds` apply case theme Sky_Blue | 100 XP; labour 120; parts 0 | non-skippable | prebuild HAIR_SALON_2 |
| 39 | `DISCO_DIVA_1` | Disco diva seeking bright lights in the big city! | dusty@ruffntumble.rk | L9 | - | CUSTOMISE | `Install_Rainbow_All` all RGB lights Green:RAINBOW:All | 300 XP; labour 220; parts 0 | skippable | prebuild DISCO_DIVA_1; kept for later jobs |
| 40 | `HAIR_SALON_3` | hairy situation | mike@qtcuts.uk | L9 | HAIR_SALON_2 | FIX | `Clean_Up` clean the dust; `ReplaceFaultyCaseFan` replace the faulty Case Fan | 300 XP; labour 230; parts 200 | non-skippable | same PC as HAIR_SALON_1 |
| 41 | `COMPANY_MAN_1` | Two PCs needed for new business | portia.laperta@ortan.com | L9 | - | BUILD | - | 1200 XP; labour 840; parts 3400 | skippable | - |
| 41.A | `COMPANY_MAN_1_A` | - | - | L9 | - | BUILD | `Install_980_GPU` install any GeForce GTX 980; `16gigRAM` 16 GB RAM or more; `Install_Motherboard_GIGABYTE_16` install GIGABYTE GA-B250M-Gaming 5 (Motherboard_GIGABYTE_16); `2WorkingDays` finish within 2 working days | 1200 XP; labour 420; parts 0 | skippable, part of COMPANY_MAN_1 | kept for later jobs |
| 41.B | `COMPANY_MAN_1_B` | - | - | L9 | - | BUILD | `Install_970_GPU` install any GeForce GTX 970; `8gigRAM` 8 GB RAM or more; `Install_Motherboard_GIGABYTE_16` install GIGABYTE GA-B250M-Gaming 5 (Motherboard_GIGABYTE_16); `2WorkingDays` finish within 2 working days | 1200 XP; labour 420; parts 0 | skippable, part of COMPANY_MAN_1 | kept for later jobs |
| 42 | `WC_INTRO_1` | Need some liquid running through my GPU | C.Borris@SpiralRacing.co.uk | L10 | - | WATERCOOL | `CWC_GPU` custom water-cool GPU | 600 XP; labour 270; parts 480 | non-skippable | prebuild WC_INTRO_1; kept for later jobs |
| 43 | `PERSON_3` | NEED 4 SPEED | ddddd@zippymail.uk | L10 | WC_INTRO_1 | WATERCOOL | `CWC_CPU` custom water-cool CPU | 500 XP; labour 220; parts 800 | non-skippable | prebuild PERSON_3 |
| 44 | `ICEMAN_1` | The ice man cometh! | dr.rost@chillabs.inc | L10 | PERSON_3 | WATERCOOL | `CWC_Motherboard` custom water-cool MOBO | 600 XP; labour 270; parts 630 | non-skippable | prebuild ICEMAN_1; kept for later jobs |
| 45 | `WC_INTRO_2` | Hydro Charge my RAM | C.Borris@SpiralRacing.co.uk | L10 | WC_INTRO_1 | WATERCOOL | `CWC_RAM` custom water-cool RAM | 600 XP; labour 270; parts 200 | non-skippable | same PC as WC_INTRO_1 |
| 46 | `ICEMAN_2` | A chilling prospect... | dr.rost@chillabs.inc | L10 | ICEMAN_1 | WATERCOOL | `CWC_GPU` custom water-cool GPU | 600 XP; labour 270; parts 100 | non-skippable | same PC as ICEMAN_1 |
| 47 | `DYNAMICDUO_1` | My Brother has a faster PC... | TwinJosh@gamerchallenge.com | L10 | - | UPGRADE | `Cinebench_Benchmark1500` Cinebench multi-core score 1500 or more | 300 XP; labour 220; parts 90 | non-skippable | prebuild DYNAMICDUO_1; kept for later jobs |
| 48 | `GREENLADY_1` | Carnal cabling causing confusion | manager@greenesgardencentre.co.uk | L10 | ICEMAN_2 | CUSTOMISE | `Cables_green` cable colour Any,Green | 200 XP; labour 170; parts 200 | non-skippable | prebuild GREENLADY_1; kept for later jobs |
| 49 | `HOLY_MAN_1` | Doing God's work | chap.lain-priestley@stdibleysrigham.co.uk | L10 | ICEMAN_2 | WATERCOOL | `CWC_GPU_MOBO` custom water-cool GPU + MOBO | 600 XP; labour 270; parts 800 | skippable | prebuild HOLY_MAN_1; kept for later jobs |
| 50 | `GREENLADY_2` | Green, give me strength! | manager@greenesgardencentre.co.uk | L10 | GREENLADY_1 | CUSTOMISE | `LoopColour_Green` loop colour Green | 200 XP; labour 170; parts 300 | non-skippable | same PC as GREENLADY_1 |
| 51 | `HOLY_MAN_2` | Beware the corrupted coolant! | chap.lain-priestley@stdibleysrigham.co.uk | L10 | HOLY_MAN_1 | FIX | `ReplaceCoolant` replace the coolant | 200 XP; labour 170; parts 200 | skippable | same PC as HOLY_MAN_1 |
| 52 | `HAUNTED_LIBRARIAN_1` | Who am I gonna call? | amy@criquaycommunitylibrary.org.uk | L10 | - | UPGRADE | `FanMode_Eco` all fans Eco | 200 XP; labour 170; parts 0 | non-skippable | prebuild HAUNTED_LIBRARIAN_1; kept for later jobs |
| 53 | `COUNT_VLAD_1` | A grave decision | count.vlad@castletours.ro | L10 | - | BUILD | `32gigRAM` 32 GB RAM or more; `DoubleGPU` 2 GPUs | 1100 XP; labour 370; parts 1200 | skippable | - |
| 54 | `PERSON_1` | Can your magma PC run cooler? | m.pippin@hephaestuslabs.org | L10 | - | UPGRADE | `Install_AIO_Cooler` install NZXT Kraken Z63 (Liquid_Cooler_NZXT_6); `Spend270` spend less than 270 | 500 XP; labour 330; parts 270 | skippable | prebuild PERSON_1 |
| 55 | `COMPANY_MAN_2` | Employee envy | portia.laperta@ortan.com | L10 | COMPANY_MAN_1 | UPGRADE | `Install_980_GPU` install any GeForce GTX 980; `16gigRAM` 16 GB RAM or more | 400 XP; labour 280; parts 540 | skippable | same PC as COMPANY_MAN_1_B |
| 56 | `DISCO_DIVA_2` | Disco dog disaster | dusty@ruffntumble.rk | L10 | DISCO_DIVA_1 | UPGRADE | `Install_Ram_T-Force_Delta_II_RGB_Series_(Black)` install Team Group T-Force Delta II RGB Series (Black) (RAM_TeamGroup_22); `Install_Cooler_Master_Hyper_212_LED_Turbo` install Cooler Master Hyper 212 LED Turbo (Air_Cooler_Cooler_Master_2) | 400 XP; labour 280; parts 270 | skippable | same PC as DISCO_DIVA_1 |
| 57 | `COMPANY_MAN_3` | It's sundown for crime! | portia.laperta@ortan.com | L10 | COMPANY_MAN_2 | CUSTOMISE | `ApplyThemeSunset` apply case theme Sky_Sunset | 100 XP; labour 120; parts 0 | skippable | same PC as COMPANY_MAN_1_A |
| 58 | `HAIR_SALON_4` | Holding out on me? | frances@qtcuts.uk | L10 | HAIR_SALON_3 | CUSTOMISE | `Install_Purple` 5 RGB parts lit Purple | 300 XP; labour 220; parts 50 | skippable | same PC as HAIR_SALON_1 |
| 59 | `COMPANY_MAN_4` | Creating data at greater rates! | portia.laperta@ortan.com | L10 | COMPANY_MAN_3 | UPGRADE | `Install_M.2_512GB` install Patriot Scorch M.2 512GB (M2_PATRIOT_3) | 200 XP; labour 170; parts 240 | skippable | prebuild COMPANY_MAN_4 |
| 60 | `STREAMER_GUY_1` | NEED HELP FOR SPEEDRUN PC | bluehairsamarai09@elitegamerz.nl | L10 | - | UPGRADE | `Install_Intel_1_CPU` install any Core i7-7700K | 200 XP; labour 170; parts 250 | skippable | prebuild STREAMER_GUY |
| 61 | `GIN_SHOP_3` | Color Job | pam.pimms@ginandwine.com | L10 | - | CUSTOMISE | `PaintCaseRed` paint the case Red | 100 XP; labour 120; parts 0 | skippable | prebuild GIN_SHOP_1 |
| 62 | `UPCOMING_RAPPER_2` | Case Colorz | lil-bigbeats@users.tunelagoon.com | L10 | UPCOMING_RAPPER_1 | CUSTOMISE | `PaintCaseOrange_WithStickers` paint the case Orange; `ApplyStickerBoosted` apply 1 x sticker Bumpers_Boosted; `ApplyStickerBadManners` apply 1 x sticker Bumpers_BadManners | 300 XP; labour 240; parts 0 | skippable | same PC as UPCOMING_RAPPER_1 |
| 63 | `HERBOLOGIST_1` | MASTER HERBROLOJIST AT WORK!! | shaundadoobiebruvva@kushnet.nl | L10 | - | CUSTOMISE | `Install_Green_Breath_4` 4 RGB parts lit Green:BREATHE | 300 XP; labour 220; parts 120 | skippable | prebuild HERBOLOGIST_1; kept for later jobs |
| 64 | `HAUNTED_LIBRARIAN_2` | Spooky shade of blue | amy@criquaycommunitylibrary.org.uk | L10 | HAUNTED_LIBRARIAN_1 | CUSTOMISE | `PaintCaseBlue` paint the case Blue; `DoNotCustomiseGlass` don't customise the glass | 200 XP; labour 180; parts 0 | skippable | same PC as HAUNTED_LIBRARIAN_1 |
| 65 | `SPEED_DATER_1` | I need you... | divinity@falling4u.com | L10 | - | UPGRADE | `Upgrade_1500gb` 1500 GB storage or more; `Scan` remove viruses | 300 XP; labour 230; parts 200 | skippable | prebuild SPEED_DATER_1 |
| 66 | `CONSPIRACY_GUY_1` | URGENT!! confidential | anagnorisis756@flatearththeories.ok | L10 | - | FIX | `Diagnose` faults hidden: diagnose; `ReplaceFaultyMotherboard` replace the faulty Motherboard; `ReplaceFaultyRAM` replace the faulty RAM; `ReplacePSU` replace the PSU | 800 XP; labour 460; parts 430 | skippable | prebuild CONSPIRACY_GUY_1; kept for later jobs |
| 67 | `WEB_CHEF_1` | Too hot in the kitchen?? | ava.boyd@thecrocpot.com | L10 | - | DIAGNOSE | `Diagnose` faults hidden: diagnose; `ApplyThermalPaste` apply thermal paste; `ReplaceFaultyRAM` replace the faulty RAM; `ReplaceFaultyCooler` replace the faulty Air Cooler; `Clean_Up` clean the dust | 800 XP; labour 450; parts 200 | skippable | prebuild WEB_CHEF_1; kept for later jobs |
| 68 | `HAUNTED_LIBRARIAN_3` | We got... slimed? | amy@criquaycommunitylibrary.org.uk | L10 | HAUNTED_LIBRARIAN_2 | CUSTOMISE | `Install_Blue` 5 RGB parts lit Blue | 300 XP; labour 220; parts 120 | skippable | same PC as HAUNTED_LIBRARIAN_1 |
| 69 | `PERSON_5` | Have we met before? | w.hedy@letheinstitute.org | L10 | - | WATERCOOL | `CWC_RAM` custom water-cool RAM; `LoopColour_Cyan` loop colour Cyan | 800 XP; labour 370; parts 110 | skippable | prebuild PERSON_5 |
| 70 | `MORGUE_WORKER_1` | Body temperature | steph.cf@.flytrappe.org.uk | L10 | - | DIAGNOSE | `Diagnose` faults hidden: diagnose; `ReplaceFaultyRAM` replace the faulty RAM; `ReplaceFaultyGPU` replace the faulty GPU; `Clean_Up` clean the dust | 700 XP; labour 420; parts 570 | skippable | prebuild MORGUE_WORKER_1; kept for later jobs |
| 71 | `SHEEP_LOVER_1` | GP ewe down... | ivorlongbottom@shearaudacity.ag | L10 | - | DIAGNOSE | `Diagnose` faults hidden: diagnose; `ReplaceFaultyGPU` replace the faulty GPU; `Scan` remove viruses | 500 XP; labour 330; parts 430 | skippable | prebuild SHEEP_LOVER_1; kept for later jobs |
| 72 | `SPEED_DATER_2` | I can hardly keep up...! | divinity@falling4u.com | L10 | SPEED_DATER_1 | BUILD | - | 1200 XP; labour 880; parts 1250 | skippable | - |
| 72.A | `SPEED_DATER_2_A` | - | - | L10 | - | BUILD | `PlayOffice_rec` PC can run microsoft_office_rec; `4WorkingDays` finish within 4 working days; `Spend450` spend less than 450 | 1200 XP; labour 440; parts 450 | skippable, part of SPEED_DATER_2 | - |
| 72.B | `SPEED_DATER_2_B` | - | - | L10 | - | BUILD | `PlayPremiere_rec` PC can run adobe_premiere_rec; `4WorkingDays` finish within 4 working days; `Spend800` spend less than 800 | 1200 XP; labour 440; parts 800 | skippable, part of SPEED_DATER_2 | - |
| 73 | `MORGUE_WORKER_2` | Always look on the bright side! | steph.cf@.flytrappe.org.uk | L10 | MORGUE_WORKER_1 | CUSTOMISE | `PaintCaseYellow` paint the case Yellow; `DoNotCustomiseGlass` don't customise the glass | 200 XP; labour 180; parts 0 | skippable | same PC as MORGUE_WORKER_1 |
| 74 | `WEB_CHEF_2` | Gone fishing | ava.boyd@thecrocpot.com | L10 | WEB_CHEF_1 | CUSTOMISE | `ApplyThemeJellybean` apply case theme Jellybeans | 100 XP; labour 120; parts 0 | skippable | same PC as WEB_CHEF_1 |
| 75 | `GANGSTER_GRANNY_1` | Buying a new computer at eighty-two! | fearlessfanny@oldienet.co.uk | L10 | - | UPGRADE | `Install_RX_VEGA_56` install any Radeon RX VEGA 56; `2WorkingDays` finish within 2 working days | 300 XP; labour 230; parts 630 | skippable | prebuild GANGSTER_GRANNY_1; kept for later jobs |
| 76 | `TRAFFIC_WARDEN_1` | Writing my last ticket outta here! | doubleyellowdavina@homewire.net | L10 | - | BUILD | `Benchmark4200` 3DMark Time Spy score 4200 or more; `Spend1500` spend less than 1500 | 1100 XP; labour 390; parts 1500 | skippable | kept for later jobs |
| 77 | `GANGSTER_GRANNY_2` | Fearless Fanny rides again! | fearlessfanny@oldienet.co.uk | L10 | GANGSTER_GRANNY_1 | CUSTOMISE | `ApplyStickersWarningSigns` apply 5 stickers from WarningSigns; `PaintCasePink_WithStickers` paint the case Pink; `Install_Pink` 5 RGB parts lit Pink; `DoNotCustomiseGlass` don't customise the glass | 600 XP; labour 370; parts 175 | skippable | same PC as GANGSTER_GRANNY_1 |
| 78 | `SHEEP_LOVER_2` | Feeling sheepish | ivorlongbottom@shearaudacity.ag | L10 | SHEEP_LOVER_1 | UPGRADE | `Upgrade_4000gb` 4000 GB storage or more | 200 XP; labour 170; parts 200 | skippable | same PC as SHEEP_LOVER_1 |
| 79 | `ZOO_MAN_2` | Apologies - failure outside my control | management@newtonzoo.org | L10 | ZOO_MAN_1 | UPGRADE | `Install_RX_VEGA_56` install any Radeon RX VEGA 56 | 200 XP; labour 170; parts 630 | skippable | same PC as ZOO_MAN_1 |
| 80 | `TRAFFIC_WARDEN_2` | Namestay... | doubleyellowdavina@homewire.net | L10 | TRAFFIC_WARDEN_1 | CUSTOMISE | `ApplyThemeLeavesGreen` apply case theme Leaves_Green | 100 XP; labour 120; parts 0 | skippable | same PC as TRAFFIC_WARDEN_1 |
| 81 | `KID_IN_LOVE_1` | love is in the air | dan_the_epic442@homenet.com | L10 | - | BUILD | `PlayGTAV_rec` PC can run gtav_rec | 800 XP; labour 220; parts 1400 | skippable | kept for later jobs |
| 82 | `TRIBUTE_BAND_1` | We Are Spiral Taps | viciousvix666@metalworld.net | L10 | - | UPGRADE | `PlayRockBandVR_rec` PC can run rock_band_vr_rec; `Benchmark3000` 3DMark Time Spy score 3000 or more | 600 XP; labour 370; parts 300 | skippable | prebuild TRIBUTE_BAND_1; kept for later jobs |
| 83 | `MORGUE_WORKER_3` | Dead pretty | steph.cf@.flytrappe.org.uk | L10 | MORGUE_WORKER_2 | CUSTOMISE | `Cables_yellow` cable colour Any,Yellow | 200 XP; labour 170; parts 200 | skippable | same PC as MORGUE_WORKER_1 |
| 84 | `NARROW_BOAT_1` | Little build for a little boat | boatbuoy4000@tidee.net | L10 | - | BUILD | `UseCase_SilverStone_RVZ03_(White)` use case SilverStone RVZ03 (White) (Case_SilverStone_49); `16gigRAM` 16 GB RAM or more; `Benchmark2000` 3DMark Time Spy score 2000 or more | 1400 XP; labour 510; parts 900 | skippable | - |
| 85 | `SOCCER_MUM_1` | This is unacceptable! | katherine.privet@tyrade.edu | L10 | - | FIX | `Diagnose` faults hidden: diagnose; `ReplaceGPU` replace the GPU; `ReplaceHDD` replace the HDD; `ReplaceRAM` replace the RAM | 800 XP; labour 460; parts 700 | skippable | prebuild SOCCER_MUM_1 |
| 86 | `WEB_CHEF_3` | Shark meet | ava.boyd@thecrocpot.com | L10 | WEB_CHEF_2 | UPGRADE | `Upgrade_4000gb` 4000 GB storage or more; `32gigRAM` 32 GB RAM or more | 400 XP; labour 280; parts 400 | skippable | same PC as WEB_CHEF_1 |
| 87 | `CONSPIRACY_GUY_2` | !! URGENT -- theyknowiknow | anagnorisis756@flatearththeories.ok | L10 | CONSPIRACY_GUY_1 | CUSTOMISE | `ApplyThemeCamo` apply case theme Camo_Green | 100 XP; labour 120; parts 0 | skippable | same PC as CONSPIRACY_GUY_1 |
| 88 | `WEATHER_GIRL_1` | Shocking weather lately, no? | hailey.tempest@ccbnews.co.uk | L10 | - | DIAGNOSE | `Diagnose` faults hidden: diagnose; `ReplaceGPU` replace the GPU; `ReplacePSU` replace the PSU; `ReplaceFaultyMotherboard` replace the faulty Motherboard | 800 XP; labour 460; parts 900 | skippable | prebuild WEATHER_GIRL_1; kept for later jobs |
| 89 | `PC_GREMILNS_BOY_1` | Meet Moggy! | zach-attack@colorfulchaosfans.net | L10 | - | DIAGNOSE | `Diagnose` faults hidden: diagnose; `ReplacePSU` replace the PSU; `ReplaceCooler` replace the Air Cooler | 600 XP; labour 370; parts 225 | skippable | prebuild PC_GREMLINS_BOY_1; kept for later jobs |
| 90 | `HOLY_MAN_3` | Let there be light! | chap.lain-priestley@stdibleysrigham.co.uk | L10 | HOLY_MAN_2 | CUSTOMISE | `Install_White` 5 RGB parts lit White; `PaintCaseWhite` paint the case White; `DoNotCustomiseGlass` don't customise the glass | 500 XP; labour 340; parts 200 | skippable | same PC as HOLY_MAN_1 |
| 91 | `SUBJECT_N170_1` | Hello? | admin@interplanetarysanctuary.org | L10 | - | UPGRADE | `Install_Core_i9-9900K` install Intel Core i9-9900K (CPU_Intel_49); `Install_Liquid_Cooler_Antec_3` install Antec Mercury120 RGB (Liquid_Cooler_Antec_3); `3WorkingDays` finish within 3 working days | 500 XP; labour 330; parts 850 | skippable | prebuild SUBJECT_N170_1; kept for later jobs |
| 92 | `SUBJECT_N170_2` | I need help | admin@interplanetarysanctuary.org | L10 | SUBJECT_N170_1 | UPGRADE | `64gigRAM` 64 GB RAM or more | 200 XP; labour 170; parts 900 | skippable | same PC as SUBJECT_N170_1 |
| 93 | `CLONE_GUY_1` | The first test at last! | m.coppi@exemplariarc.org | L10 | - | BUILD | `Benchmark14000` 3DMark Time Spy score 14000 or more; `QuadGPU` 4 GPUs; `64gigRAM` 64 GB RAM or more | 1400 XP; labour 510; parts 4700 | skippable | kept for later jobs |
| 94 | `TATTOO_GUY_1` | NO MORE MISTER NICE GUY | temp19@palinweedytempagency.com | L10 | - | DIAGNOSE | `Diagnose` faults hidden: diagnose; `ReplaceHDD` replace the HDD; `ReplaceFaultyGPU` replace the faulty GPU; `ReplaceFaultyCooler` replace the faulty Air Cooler | 800 XP; labour 460; parts 730 | skippable | prebuild TATTOO_GUY_1 |
| 95 | `BITCOINBOB_1` | Giddy up for crypto! | colton.cassidy@cryptoscoincabin.com | L10 | - | UPGRADE | `Install_Core_i7-9700K` install Intel Core i7-9700K (CPU_Intel_50) | 200 XP; labour 170; parts 450 | skippable | prebuild BITCOINBOB_1; kept for later jobs |
| 96 | `BITCOINBOB_2` | Settin up a gold mine | colton.cassidy@cryptoscoincabin.com | L10 | BITCOINBOB_1 | UPGRADE | `Install_RX_VEGA_56` install any Radeon RX VEGA 56 | 200 XP; labour 170; parts 630 | skippable | same PC as BITCOINBOB_1 |
| 97 | `FLIGHTSIM_1` | Is she still airworthy? | captainben@wingsofsteel.world | L10 | - | UPGRADE | `Benchmark8500` 3DMark Time Spy score 8500 or more; `Spend850` spend less than 850 | 600 XP; labour 370; parts 850 | skippable | prebuild FLIGHTSIM_1; kept for later jobs |
| 98 | `FLIGHTSIM_2` | Pre-flight checks | captainben@wingsofsteel.world | L10 | FLIGHTSIM_1 | UPGRADE | `Install_SSD_1TB` install GIGABYTE SSD 1TB (SSD_GIGABYTE_7) | 200 XP; labour 170; parts 200 | skippable | same PC as FLIGHTSIM_1 |
| 99 | `BITCOINBOB_3` | Another BILLION?! | colton.cassidy@cryptoscoincabin.com | L10 | BITCOINBOB_2 | UPGRADE | `DoubleGPU` 2 GPUs | 400 XP; labour 270; parts 630 | skippable | same PC as BITCOINBOB_1 |
| 100 | `HIGH_SCORE_GUY_1` | NUMBER ONE, DAWG | bosconiator1p@scorescene.com | L10 | - | BUILD | `Benchmark20000` 3DMark Time Spy score 20000 or more | 800 XP; labour 220; parts 5000 | skippable | - |
| 101 | `ZOO_MAN_3` | URGENT: Book Errata Submission | management@newtonzoo.org | L1 (eff. L10) | ZOO_MAN_2 | MESSAGE | - | 0 XP; labour -; parts - | skippable | - |
| 102 | `ZOO_MAN_4` | RE: URGENT: Book Errata Submission | management@newtonzoo.org | L1 (eff. L10) | ZOO_MAN_3 | MESSAGE | - | 0 XP; labour -; parts - | skippable | - |
| 103 | `ZOO_MAN_5` | Storage capacity issue | management@newtonzoo.org | L10 | ZOO_MAN_4 | UPGRADE | `Install_M.2_1TB` install ADATA XPG SX6000 M.2 1TB (M2_ADATA_7) | 200 XP; labour 170; parts 400 | skippable | same PC as ZOO_MAN_1 |
| 104 | `SUBJECT_N170_3` | Sorry about that! | admin@interplanetarysanctuary.org | L1 (eff. L10) | SUBJECT_N170_2 | MESSAGE | - | 0 XP; labour -; parts - | skippable | - |
| 105 | `DELID_JOB` | Extra Delidding Work | poppingtoppete@toppoppers.org | L11 | - | DELID | `DelidCPU` delid the CPU | 800 XP; labour 200; parts 10 | non-skippable | prebuild DELID_JOB_1 |
| 106 | `OVERCLOCKER_GEEK_1` | Can you overclock my GPU | melonrusk@Yspace.org | L11 | - | OVERCLOCK | `OverclockGPUEasy_Onboarding` overclock the GPU (EASY) | 800 XP; labour 320; parts 0 | non-skippable | prebuild OVERCLOCKER_GEEK_1; kept for later jobs |
| 107 | `OVERCLOCKER_GEEK_2` | Overclocking my CPU... can you do it? | melonrusk@Yspace.org | L11 | OVERCLOCKER_GEEK_1 | OVERCLOCK | `OverclockCPUEasy_Onboarding` overclock the CPU (EASY) | 800 XP; labour 320; parts 0 | non-skippable | same PC as OVERCLOCKER_GEEK_1 |
| 108 | `OVERCLOCKER_GEEK_3` | Finally... overclock my RAM and we'll be there... | melonrusk@Yspace.org | L11 | OVERCLOCKER_GEEK_2 | OVERCLOCK | `Lower_CASLatency_by_1` RAM CAS latency -1 | 800 XP; labour 320; parts 0 | non-skippable | same PC as OVERCLOCKER_GEEK_1 |
| 109 | `PERSON_9` | Make or break | kemikal01@leagueup.gg | L12 | - | BUILD | `PlayLeague_rec` PC can run league_rec; `CWC_CPU_GPU` custom water-cool CPU + GPU; `Install_Red_4` 4 RGB parts lit Red; `Spend2000` spend less than 2000 | 1800 XP; labour 670; parts 2000 | non-skippable | - |
| 110 | `PERSON_2` | Playing catch-up | b8nswitch@dab8shop.com | L12 | - | WATERCOOL | `CWC_CPU_GPU` custom water-cool CPU + GPU | 600 XP; labour 270; parts 450 | skippable | prebuild PERSON_2 |
| 111 | `ICEMAN_3` | A breakthrough at last! | dr.rost@chillabs.inc | L12 | ICEMAN_2 | WATERCOOL | `CWC_RAM` custom water-cool RAM | 600 XP; labour 270; parts 250 | non-skippable | same PC as ICEMAN_1 |
| 112 | `MOVIE_BUFF_1` | A noble task lies ahead! | william.beau@webmail.nerdcon.com | L12 | - | WATERCOOL | `CWC_CPU_GPU` custom water-cool CPU + GPU; `Scan` remove viruses; `ReplaceFaultyPSU` replace the faulty PSU | 900 XP; labour 420; parts 600 | skippable | prebuild MOVIE_BUFF_1; kept for later jobs |
| 113 | `COOL_DUDE_1` | CRISIS!! | hippiepete32@qualnetz.bm | L12 | - | WATERCOOL | `CWC_CPU_GPU` custom water-cool CPU + GPU | 600 XP; labour 270; parts 600 | skippable | prebuild COOL_DUDE_1; kept for later jobs |
| 114 | `COOL_DUDE_2` | Could be cooler...? | hippiepete32@qualnetz.bm | L12 | COOL_DUDE_1 | WATERCOOL | `CWC_RAM` custom water-cool RAM | 600 XP; labour 270; parts 200 | skippable | same PC as COOL_DUDE_1 |
| 115 | `HERBOLOGIST_2` | keep it down... | shaundadoobiebruvva@kushnet.nl | L12 | HERBOLOGIST_1 | WATERCOOL | `CWC_GPU_MOBO` custom water-cool GPU + MOBO | 600 XP; labour 270; parts 750 | skippable | same PC as HERBOLOGIST_1 |
| 116 | `COOL_DUDE_3` | Thinking about Pattie again... | hippiepete32@qualnetz.bm | L12 | COOL_DUDE_2 | WATERCOOL | `CWC_Motherboard` custom water-cool MOBO | 600 XP; labour 270; parts 200 | skippable | same PC as COOL_DUDE_1 |
| 117 | `WATERCOOLER_DUDE_1` | Gene genie | tcarver@genomedecon.org | L12 | - | WATERCOOL | `CWC_CPU_GPU` custom water-cool CPU + GPU | 600 XP; labour 270; parts 1100 | non-skippable | prebuild WATERCOOLING_DUDE_1; same PC as WATERCOOLING_DUDE_1 |
| 118 | `WATERCOOLER_DUDE_2` | Smart serum? | tcarver@genomedecon.org | L12 | WATERCOOLER_DUDE_1 | WATERCOOL | `CWC_Motherboard` custom water-cool MOBO; `LoopColour_Red` loop colour Red | 800 XP; labour 370; parts 200 | skippable | same PC as WATERCOOLING_DUDE_1 |
| 119 | `WATERCOOLER_DUDE_3` | Protein power | tcarver@genomedecon.org | L12 | WATERCOOLER_DUDE_2 | WATERCOOL | `CWC_RAM` custom water-cool RAM; `LoopColour_Blue` loop colour Blue | 800 XP; labour 370; parts 200 | skippable | same PC as WATERCOOLING_DUDE_1 |
| 120 | `TRIBUTE_BAND_2` | Pipe dreams | viciousvix666@metalworld.net | L12 | TRIBUTE_BAND_1 | WATERCOOL | `CWC_CPU_GPU` custom water-cool CPU + GPU; `Spend1000` spend less than 1000 | 900 XP; labour 420; parts 1000 | skippable | same PC as TRIBUTE_BAND_1 |
| 121 | `KID_IN_LOVE_3` | subject | dan_the_epic442@homenet.com | L12 | KID_IN_LOVE_1 | WATERCOOL | `CWC_CPU_GPU` custom water-cool CPU + GPU | 600 XP; labour 270; parts 1200 | skippable | same PC as KID_IN_LOVE_1 |
| 122 | `SUPER_HERO_1` | CAPTAIN CRUNK needs YOU! | captaincrunk@thecrunkcave.com | L12 | - | BUILD | `Benchmark12500` 3DMark Time Spy score 12500 or more; `QuadGPU` 4 GPUs; `CWC_CPU_GPU` custom water-cool CPU + GPU; `64gigRAM` 64 GB RAM or more | 1800 XP; labour 670; parts 9000 | skippable | kept for later jobs |
| 123 | `PERSON_4` | lets dive right in! | charlesb91@wahu.com | L12 | - | BUILD | `CWC_GPU_RAM_MOBO` custom water-cool GPU + RAM + MOBO; `Spend1700` spend less than 1700 | 1300 XP; labour 470; parts 1700 | skippable | - |
| 124 | `PC_GREMILNS_BOY_2` | More Moggy Mayhem! | zach-attack@colorfulchaosfans.net | L12 | PC_GREMILNS_BOY_1 | WATERCOOL | `CWC_GPU_RAM_MOBO` custom water-cool GPU + RAM + MOBO | 700 XP; labour 320; parts 1400 | skippable | same PC as PC_GREMILNS_BOY_1 |
| 125 | `RADMAN_1` | Something's messing with my flow | karma68@karmakustoms.com | L12 | - | FIX | `ReplacePumpReservoir` replace the PumpReservoir | 200 XP; labour 170; parts 200 | skippable | prebuild RADMAN_1; kept for later jobs |
| 126 | `RADMAN_2` | Groovy kind of love | karma68@karmakustoms.com | L10 (eff. L12) | RADMAN_1 | CUSTOMISE | `Install_Rainbow_All` all RGB lights Green:RAINBOW:All | 300 XP; labour 220; parts 0 | skippable | same PC as RADMAN_1 |
| 127 | `BERIEVED_NEPHEW_1` | Remembering Ava Boyd | dboyd02@cosinet.net | L12 | WEB_CHEF_3 | BUILD | `TripleGPU` 3 GPUs; `CWC_CPU_GPU` custom water-cool CPU + GPU; `Spend3500` spend less than 3500 | 1600 XP; labour 600; parts 3500 | skippable | kept for later jobs |
| 128 | `BERIEVED_NEPHEW_2` | Let's get wild | dboyd02@cosinet.net | L10 (eff. L12) | BERIEVED_NEPHEW_1 | CUSTOMISE | `ApplyThemeZebra` apply case theme Zebra_Black | 100 XP; labour 120; parts 0 | skippable | same PC as BERIEVED_NEPHEW_1 |
| 129 | `RADMAN_3` | Seeing colours... | karma68@karmakustoms.com | L10 (eff. L12) | RADMAN_2 | CUSTOMISE | `Cables_purple` cable colour Any,Purple | 200 XP; labour 170; parts 100 | skippable | same PC as RADMAN_1 |
| 130 | `FLIGHTSIM_3` | Mod cons | captainben@wingsofsteel.world | L12 | FLIGHTSIM_2 | WATERCOOL | `CWC_CPU_GPU_RAM` custom water-cool CPU + GPU + RAM | 700 XP; labour 320; parts 1150 | skippable | same PC as FLIGHTSIM_1 |
| 131 | `FLIGHTSIM_4` | The art of flying | captainben@wingsofsteel.world | L10 (eff. L12) | FLIGHTSIM_3 | CUSTOMISE | `PaintCaseSkyBlue` paint the case SkyBlue | 100 XP; labour 120; parts 0 | skippable | same PC as FLIGHTSIM_1 |
| 132 | `QUIET_BUILD_1` | Help with media PC | dizzydex92@ndworld.com | L14 | - | OVERCLOCK | `Lower_CASLatency_by_1` RAM CAS latency -1 | 800 XP; labour 320; parts 0 | skippable | prebuild QUIET_BUILD_1; kept for later jobs |
| 133 | `FANCY_DRESS_SHOP_1` | The Cobblemire case... | ccrankie@crankiesfancydress.co.uk | L14 | - | OVERCLOCK | `OverclockCPUMedium` overclock the CPU (MEDIUM); `Lower_CASLatency_by_2` RAM CAS latency -2 | 1300 XP; labour 560; parts 0 | skippable | prebuild FANCY_DRESS_SHOP_1; kept for later jobs |
| 134 | `FANCY_DRESS_SHOP_3` | What a horrible, ghastly, spine-chilling night... | ccrankie@crankiesfancydress.co.uk | L10 (eff. L14) | FANCY_DRESS_SHOP_1 | UPGRADE | `Install_GTX_1080ti_or_better` install any GeForce GTX 1080 Ti; `DoubleGPU` 2 GPUs | 600 XP; labour 370; parts 1700 | skippable | same PC as FANCY_DRESS_SHOP_1 |
| 135 | `CROP_CIRCLE_GUY_1` | A message from another world??? | s.feynott@nutso.co.uk | L14 | - | OVERCLOCK | `OverclockCPUEasy` overclock the CPU (EASY); `OverclockGPUEasy` overclock the GPU (EASY); `Lower_CASLatency_by_2` RAM CAS latency -2 | 1800 XP; labour 780; parts 0 | skippable | prebuild CROP_CIRCLE_GUY_1; kept for later jobs |
| 136 | `QUIET_BUILD_2` | Sorry, need more help | dizzydex92@ndworld.com | L10 (eff. L14) | QUIET_BUILD_1 | FAN | `FanMode_Eco` all fans Eco | 200 XP; labour 170; parts 200 | skippable | same PC as QUIET_BUILD_1 |
| 137 | `CROP_CIRCLE_GUY_2` | An unexpected helper | s.feynott@nutso.co.uk | L10 (eff. L14) | CROP_CIRCLE_GUY_1 | UPGRADE | `Install_Ryzen_7_Eight_Core_1800X` install any Ryzen 7 Eight Core 1800X; `3WorkingDays` finish within 3 working days | 300 XP; labour 230; parts 380 | skippable | same PC as CROP_CIRCLE_GUY_1 |
| 138 | `CROP_CIRCLE_GUY_3` | Impressing our otherworldly visitors | s.feynott@nutso.co.uk | L10 (eff. L14) | CROP_CIRCLE_GUY_2 | CUSTOMISE | `ApplyThemeGeometricPattern1` apply case theme Geometric_Pattern_01 | 100 XP; labour 120; parts 0 | skippable | same PC as CROP_CIRCLE_GUY_1 |
| 139 | `WEATHER_GIRL_2` | We're having a blast! | hailey.tempest@ccbnews.co.uk | L14 | WEATHER_GIRL_1 | OVERCLOCK | `32gigRAM` 32 GB RAM or more; `Lower_CASLatency_by_2` RAM CAS latency -2 | 1000 XP; labour 420; parts 350 | skippable | same PC as WEATHER_GIRL_1 |
| 140 | `SUPER_HERO_3` | A COLD-hearted VILLAIN! | captaincrunk@thecrunkcave.com | L14 | SUPER_HERO_1 | OVERCLOCK | `Lower_CASLatency_by_3` RAM CAS latency -3; `OverclockCPUMedium` overclock the CPU (MEDIUM); `OverclockGPUMedium` overclock the GPU (MEDIUM) | 1800 XP; labour 780; parts 0 | skippable | same PC as SUPER_HERO_1 |
| 141 | `QUIET_BUILD_3` | Got lots of ideas!! | dizzydex92@ndworld.com | L12 (eff. L14) | QUIET_BUILD_2 | WATERCOOL | `CWC_CPU_GPU` custom water-cool CPU + GPU | 600 XP; labour 270; parts 550 | skippable | same PC as QUIET_BUILD_1 |

### 2.1 Customer chains (job ids grouped by customer, in effective order)
- START_B: START_B_1 -> START_B_2
- CASE_BORED: CASE_BORED_1 -> CASE_BORED_2
- START_C: START_C_1 -> START_C_3 -> START_C_2
- START_D: START_D_2 -> START_D_1 -> START_D_3 -> START_D_4
- CASE_MATCHMY: CASE_MATCHMY_1 -> CASE_MATCHMY_2 -> CASE_MATCHMY_3
- TEEN: TEEN_1 -> TEEN_2
- MMO_PLAYER: MMO_PLAYER_1
- BURGERBILL: BURGERBILL_1
- BIRDMAN: BIRDMAN_1 -> BIRDMAN_2 -> BIRDMAN_3
- OS_CLONE: OS_CLONE_1
- ANIMALGIRL: ANIMALGIRL_1 -> ANIMALGIRL_2
- HAIR_SALON: HAIR_SALON_1 -> HAIR_SALON_2 -> HAIR_SALON_3 -> HAIR_SALON_4
- USE_TABLET: USE_TABLET_1 -> USE_TABLET_2 -> USE_TABLET_3
- PHSYICS_STUDENT: PHSYICS_STUDENT_1
- ZOO_MAN: ZOO_MAN_1 -> ZOO_MAN_2 -> ZOO_MAN_3 -> ZOO_MAN_4 -> ZOO_MAN_5
- PERSON: PERSON_7 -> PERSON_8 -> PERSON_3 -> PERSON_1 -> PERSON_5 -> PERSON_9 -> PERSON_2 -> PERSON_4
- CRAZY_CABLER: CRAZY_CABLER_1
- DECKYDAN: DECKYDAN_1
- MUMCASE: MUMCASE_1 -> MUMCASE_2
- UPCOMING_RAPPER: UPCOMING_RAPPER_1 -> UPCOMING_RAPPER_2
- DISCO_DIVA: DISCO_DIVA_1 -> DISCO_DIVA_2
- COMPANY_MAN: COMPANY_MAN_1 -> COMPANY_MAN_2 -> COMPANY_MAN_3 -> COMPANY_MAN_4
- WC_INTRO: WC_INTRO_1 -> WC_INTRO_2
- ICEMAN: ICEMAN_1 -> ICEMAN_2 -> ICEMAN_3
- DYNAMICDUO: DYNAMICDUO_1
- GREENLADY: GREENLADY_1 -> GREENLADY_2
- HOLY_MAN: HOLY_MAN_1 -> HOLY_MAN_2 -> HOLY_MAN_3
- HAUNTED_LIBRARIAN: HAUNTED_LIBRARIAN_1 -> HAUNTED_LIBRARIAN_2 -> HAUNTED_LIBRARIAN_3
- COUNT_VLAD: COUNT_VLAD_1
- STREAMER_GUY: STREAMER_GUY_1
- GIN_SHOP: GIN_SHOP_3
- HERBOLOGIST: HERBOLOGIST_1 -> HERBOLOGIST_2
- SPEED_DATER: SPEED_DATER_1 -> SPEED_DATER_2
- CONSPIRACY_GUY: CONSPIRACY_GUY_1 -> CONSPIRACY_GUY_2
- WEB_CHEF: WEB_CHEF_1 -> WEB_CHEF_2 -> WEB_CHEF_3
- MORGUE_WORKER: MORGUE_WORKER_1 -> MORGUE_WORKER_2 -> MORGUE_WORKER_3
- SHEEP_LOVER: SHEEP_LOVER_1 -> SHEEP_LOVER_2
- GANGSTER_GRANNY: GANGSTER_GRANNY_1 -> GANGSTER_GRANNY_2
- TRAFFIC_WARDEN: TRAFFIC_WARDEN_1 -> TRAFFIC_WARDEN_2
- KID_IN_LOVE: KID_IN_LOVE_1 -> KID_IN_LOVE_3
- TRIBUTE_BAND: TRIBUTE_BAND_1 -> TRIBUTE_BAND_2
- NARROW_BOAT: NARROW_BOAT_1
- SOCCER_MUM: SOCCER_MUM_1
- WEATHER_GIRL: WEATHER_GIRL_1 -> WEATHER_GIRL_2
- PC_GREMILNS_BOY: PC_GREMILNS_BOY_1 -> PC_GREMILNS_BOY_2
- SUBJECT_N170: SUBJECT_N170_1 -> SUBJECT_N170_2 -> SUBJECT_N170_3
- CLONE_GUY: CLONE_GUY_1
- TATTOO_GUY: TATTOO_GUY_1
- BITCOINBOB: BITCOINBOB_1 -> BITCOINBOB_2 -> BITCOINBOB_3
- FLIGHTSIM: FLIGHTSIM_1 -> FLIGHTSIM_2 -> FLIGHTSIM_3 -> FLIGHTSIM_4
- HIGH_SCORE_GUY: HIGH_SCORE_GUY_1
- DELID_JOB: DELID_JOB
- OVERCLOCKER_GEEK: OVERCLOCKER_GEEK_1 -> OVERCLOCKER_GEEK_2 -> OVERCLOCKER_GEEK_3
- MOVIE_BUFF: MOVIE_BUFF_1
- COOL_DUDE: COOL_DUDE_1 -> COOL_DUDE_2 -> COOL_DUDE_3
- WATERCOOLER_DUDE: WATERCOOLER_DUDE_1 -> WATERCOOLER_DUDE_2 -> WATERCOOLER_DUDE_3
- SUPER_HERO: SUPER_HERO_1 -> SUPER_HERO_3
- RADMAN: RADMAN_1 -> RADMAN_2 -> RADMAN_3
- BERIEVED_NEPHEW: BERIEVED_NEPHEW_1 -> BERIEVED_NEPHEW_2
- QUIET_BUILD: QUIET_BUILD_1 -> QUIET_BUILD_2 -> QUIET_BUILD_3
- FANCY_DRESS_SHOP: FANCY_DRESS_SHOP_1 -> FANCY_DRESS_SHOP_3
- CROP_CIRCLE_GUY: CROP_CIRCLE_GUY_1 -> CROP_CIRCLE_GUY_2 -> CROP_CIRCLE_GUY_3

## 3. Other lists

### 3a. Story rows excluded from the ordered table
| Id | Why | Evidence |
|---|---|---|
| `WC_GPU_SHOWCASE_1` ("My GPU needs water cooling", donna@vulcansmithy.com; objective `CWC_GPU`, labour 270, parts provided), `OC_CPU_SHOWCASE_1` ("Whipping the CPU into shape"; `OverclockCPUEasy`, labour 320), `LED_SHOWCASE_1` ("Rainbow Lights?", ShaunyD@MrBin.com; `Install_Rainbow_All_Walk`, labour 220) | L1, no prerequisite, auto-accept, **0 XP**, own prebuilds+persist PCs, `BenchSlot.GetInteractions` special-cases `LED_SHOWCASE_1`/`OC_CPU_SHOWCASE_1`, and they have tutorials. The spawning code is not traced, but the 0.95 co-op run saw all three as jobs 2–4 on day 0 after the virus job, before the business rename that opens End Day ([phase 18 audit](../audit/phase-18.md#092095-first-job-settlement-and-recovery-18b)). The checklist lists them as M03–M05. | [A]+[C]; placement from a game run |
| `PERSON_6` ("Threadripper 1900X + X399 upgrade", labour 280, parts 975), `TOOHOT_1` (diagnose, labour 460) | `Leave Out = Yes` | [A]; exclusion semantics [C inferred] |

### 3b. Random (generated) job templates (`Career - Random Jobs`, 174 rows) [A]
Columns: template id | level range | type | objective templates | optional/extra objective templates | min/max cash reward | XP | required Bongle rating range. `Leave Out=Yes` rows: `BUILD_CWC_GPU`, `BUILD_CWC_RAM` (marked). Rewards are labour cash; parts budget is derived from `Budget %` of the day's budget.

| Template | Levels | Type | Objectives | Extra objectives | Cash | XP | Rating | Flag |
|---|---|---|---|---|---|---|---|---|
| `BENCHMARK_CPU` | L6-30 | UPGRADE | _BenchmarkCPU | - | 210/210 | 300 | 3-4 |  |
| `BENCHMARK_GPU` | L6-30 | UPGRADE | _BenchmarkGPU | - | 210/210 | 300 | 3-4 |  |
| `CUSTOMISE_APPLYSTICKERS` | L6-30 | CUSTOMISE | _ApplyStickers | - | 120/120 | 100 | 2-2 |  |
| `CUSTOMISE_APPLYSPECIFICSTICKERS` | L6-30 | CUSTOMISE | _ApplySpecificStickers | - | 120/120 | 100 | 2-2 |  |
| `CUSTOMISE_APPLYTHEME` | L6-30 | CUSTOMISE | _ApplyTheme | - | 120/120 | 100 | 3-4 |  |
| `CUSTOMISE_PAINTCASE_EASY` | L6-30 | CUSTOMISE | _PaintCase | - | 120/120 | 100 | 1-2 |  |
| `FIX_SIMPLE_2` | L6-30 | FIX | _ReplaceEasy, _ReplaceEasy | - | 280/280 | 400 | 2-3 |  |
| `SCAN` | L6-30 | SCAN | _Scan | - | 120/120 | 100 | 1-3 |  |
| `UPGRADE_CAN_PLAY_EASY` | L6-30 | UPGRADE | _CanPlay_Easy | - | 220/220 | 300 | 2-3 |  |
| `UPGRADE_CAN_PLAY_HARD` | L6-30 | UPGRADE | _CanPlay_Hard | - | 220/220 | 300 | 2-4 |  |
| `UPGRADE_FREE_BENCHMARK_SIMPLE` | L6-30 | UPGRADE | _BenchmarkFreeEasy | - | 210/210 | 300 | 3-4 |  |
| `UPGRADE_RAM_SIMPLE` | L6-30 | UPGRADE | _RamEasy | - | 170/170 | 200 | 1-3 |  |
| `UPGRADE_RAM_SIMPLE_CLEAN` | L6-30 | UPGRADE | _RamEasy, _Clean | - | 230/230 | 300 | 1-1 |  |
| `FIX_SIMPLE_1` | L7-30 | FIX | _ReplaceEasy | - | 170/170 | 200 | 1-3 |  |
| `UPGRADE_FREE_BENCHMARK_HARD` | L7-30 | UPGRADE | _BenchmarkFreeHard | - | 210/210 | 300 | 2-4 |  |
| `UPGRADE_GPU` | L7-30 | UPGRADE | _UpgradeGPU | - | 170/170 | 200 | 2-2 |  |
| `UPGRADE_GPU_RAM` | L7-30 | UPGRADE | _UpgradeGPU, _RamHard | - | 280/280 | 400 | 1-3 |  |
| `UPGRADE_GPU_RAM_CLEAN` | L7-30 | UPGRADE | _UpgradeGPU, _RamHard | _Clean | 330/330 | 500 | 2-3 |  |
| `UPGRADE_RAM_HARD` | L7-30 | UPGRADE | _RamHard | - | 170/170 | 200 | 2-3 |  |
| `UPGRADE_STORAGE` | L7-30 | UPGRADE | _Storage | - | 170/170 | 200 | 2-3 |  |
| `UPGRADE_STORAGEHDD` | L7-30 | UPGRADE | _StorageHDD | - | 220/220 | 300 | 2-3 |  |
| `UPGRADE_STORAGESSD` | L7-30 | UPGRADE | _StorageSSD | - | 220/220 | 300 | 2-3 |  |
| `UPGRADE_STORAGEM2` | L7-30 | UPGRADE | _StorageM2 | - | 270/270 | 400 | 2-3 |  |
| `SCAN_CLONE` | L8-30 | CLONE | _CloneOS | - | 170/170 | 200 | 1-3 |  |
| `SOFTWARE_EASY` | L8-30 | SOFTWARE | _InstallSoftwareEasy | - | 170/170 | 200 | 2-3 |  |
| `UPGRADE_CINEBENCH` | L8-30 | UPGRADE | _Cinebench | - | 220/220 | 300 | 4-4 |  |
| `UPGRADE_CPU` | L8-30 | UPGRADE | _UpgradeCPU | - | 170/170 | 200 | 2-2 |  |
| `UPGRADE_CPU_RAM` | L8-30 | UPGRADE | _UpgradeCPU, _RamHard | - | 280/280 | 400 | 3-3 |  |
| `UPGRADE_CPU_RAM_CLEAN` | L8-30 | UPGRADE | _UpgradeCPU, _RamHard | _Clean | 330/330 | 500 | 3-3 |  |
| `BENCHMARK_CPU_RAM` | L9-30 | UPGRADE | _BenchmarkCPU, _RamHard | - | 330/330 | 500 | 4-4 |  |
| `BENCHMARK_GPU_RAM` | L9-30 | UPGRADE | _BenchmarkGPU, _RamHard | - | 310/310 | 500 | 4-4 |  |
| `BUILD_CAN_PLAY_EASY` | L9-30 | BUILD | _CanPlay_Easy | - | 220/220 | 800 | 3-4 |  |
| `FIX_HARD_1` | L9-30 | FIX | _ReplaceHard | - | 160/160 | 200 | 4-4 |  |
| `FIX_HARD_2` | L9-30 | FIX | _ReplaceHard, _ReplaceHardExt | - | 280/280 | 400 | 5-5 |  |
| `FIX_SIMPLE_4` | L9-30 | FIX | _ReplaceFaultyEasy | - | 160/160 | 200 | 3-3 |  |
| `BENCHMARK_BOTH` | L10-30 | UPGRADE | _BenchmarkGPU, _RamHard | - | 330/330 | 500 | 5-5 |  |
| `BENCHMARK_BOTH_RAM` | L10-30 | UPGRADE | _BenchmarkGPU, _RamHard | - | 310/310 | 500 | 5-5 |  |
| `FIX_SIMPLE_3` | L10-30 | FIX | _ReplaceFaultyEasy | - | 150/150 | 200 | 3-3 |  |
| `SCAN_FAN_MODE` | L10-30 | FAN | _ChangeFanMode | - | 170/170 | 200 | 1-3 |  |
| `BENCHMARK_GPU_DUAL` | L11-30 | UPGRADE | _BenchmarkGPU, _DoubleGPU | - | 420/420 | 700 | 4-4 |  |
| `BENCHMARK_GPU_RAM_DUAL` | L11-30 | UPGRADE | _BenchmarkGPU, _RamHard | _DoubleGPU | 510/510 | 900 | 4-4 |  |
| `BUILD_CAN_PLAY_HARD_LIGHTS` | L11-30 | BUILD | _CanPlay_Hard, _Lights | - | 370/370 | 1100 | 4-5 |  |
| `BUILD_CAN_PLAY_HARD_LIGHTS_ALL` | L11-30 | BUILD | _CanPlay_Hard, _SetLights | - | 370/370 | 1100 | 4-5 |  |
| `BUILD_CAN_PLAY_HARD` | L11-30 | BUILD | _CanPlay_Hard | - | 220/220 | 800 | 4-5 |  |
| `BUILD_FREE_BENCHMARK_SIMPLE` | L11-30 | BUILD | _BenchmarkFreeEasy | - | 210/210 | 800 | 3-4 |  |
| `BUILD_FREE_BENCHMARK_SIMPLE_DUAL` | L11-30 | BUILD | _BenchmarkFreeEasy, _DoubleGPU | - | 420/420 | 1200 | 4-5 |  |
| `UPGRADE_FREE_BENCHMARK_HARD_DUAL` | L11-30 | UPGRADE | _BenchmarkFreeHard, _DoubleGPU | - | 420/420 | 700 | 4-4 |  |
| `UPGRADE_FREE_BENCHMARK_SIMPLE_DUAL` | L11-30 | UPGRADE | _BenchmarkFreeEasy, _DoubleGPU | - | 420/420 | 700 | 4-4 |  |
| `UPGRADE_GPU_DUAL` | L11-30 | UPGRADE | _UpgradeGPU, _DoubleGPU | - | 370/370 | 600 | 4-4 |  |
| `UPGRADE_GPU_DUAL_RAM` | L11-30 | UPGRADE | _UpgradeGPU, _RamHard | _DoubleGPU | 460/460 | 800 | 4-4 |  |
| `BENCHMARK_GPU_DUAL_WATER` | L12-30 | UPGRADE | _BenchmarkGPU, _DoubleGPU | _WaterCooled | 550/550 | 1000 | 5-5 |  |
| `BENCHMARK_GPU_RAM_DUAL_WATER` | L12-30 | UPGRADE | _BenchmarkGPU, _RamHard | _DoubleGPU, _WaterCooled | 630/630 | 1200 | 5-5 |  |
| `BENCHMARK_GPU_RAM_WATER` | L12-30 | UPGRADE | _BenchmarkGPU, _RamHard | _WaterCooled | 460/460 | 800 | 4-4 |  |
| `BENCHMARK_GPU_WATER` | L12-30 | UPGRADE | _BenchmarkGPU, _WaterCooled | - | 370/370 | 600 | 4-4 |  |
| `BUILD_FREE_BENCHMARK_SIMPLE_DUAL_WATER` | L12-30 | BUILD | _BenchmarkFreeEasy, _DoubleGPU | _WaterCooled | 550/550 | 1500 | 5-5 |  |
| `BUILD_FREE_BENCHMARK_SIMPLE_WATER` | L12-30 | BUILD | _BenchmarkFreeEasy, _WaterCooled | - | 370/370 | 1100 | 4-5 |  |
| `FIX_HARD_3` | L12-30 | FIX | _ReplaceFaultyHard | - | 150/150 | 200 | 4-4 |  |
| `FIX_HARD_4` | L12-30 | FIX | _ReplaceFaultyHard, _ReplaceFaultyEasy | - | 250/250 | 400 | 5-5 |  |
| `UPGRADE_FREE_BENCHMARK_HARD_DUAL_WATER` | L12-30 | UPGRADE | _BenchmarkFreeHard, _DoubleGPU | _WaterCooled | 550/550 | 1000 | 5-5 |  |
| `UPGRADE_FREE_BENCHMARK_HARD_WATER` | L12-30 | UPGRADE | _BenchmarkFreeHard, _WaterCooled | - | 370/370 | 600 | 4-4 |  |
| `UPGRADE_FREE_BENCHMARK_SIMPLE_DUAL_WATER` | L12-30 | UPGRADE | _BenchmarkFreeEasy, _DoubleGPU | _WaterCooled | 550/550 | 1000 | 5-5 |  |
| `UPGRADE_FREE_BENCHMARK_SIMPLE_WATER` | L12-30 | UPGRADE | _BenchmarkFreeEasy, _WaterCooled | - | 370/370 | 600 | 4-4 |  |
| `UPGRADE_GPU_DUAL_WATER` | L12-30 | UPGRADE | _UpgradeGPU, _DoubleGPU | _WaterCooled | 510/510 | 900 | 5-5 |  |
| `UPGRADE_GPU_WATER` | L12-30 | UPGRADE | _UpgradeGPU, _WaterCooled | - | 330/330 | 500 | 4-4 |  |
| `UPGRADE_GPU_WATER_RAM` | L12-30 | UPGRADE | _UpgradeGPU, _RamHard | _WaterCooled | 420/420 | 700 | 4-4 |  |
| `BENCHMARK_OVERCLOCKCPU` | L14-30 | BUILD | _BenchmarkCPU, _OverclockCPUEasy | - | 470/470 | 1300 | 4-4 |  |
| `BUILD_OVERCLOCKCPU` | L14-30 | BUILD | _OverclockCPUEasy | - | 320/320 | 1000 | 4-4 |  |
| `UPGRADE_LOWERTIMING` | L14-30 | OVERCLOCK | _LowerTimingsEasy | - | 280/280 | 800 | 3-4 |  |
| `UPGRADE_OVERCLOCKCPU` | L14-30 | OVERCLOCK | _OverclockCPUEasy | - | 320/320 | 800 | 3-4 |  |
| `BUILD_FREE_BENCHMARK_HARD` | L15-30 | BUILD | _BenchmarkFreeHard | - | 210/210 | 800 | 4-5 |  |
| `BUILD_FREE_BENCHMARK_HARD_DUAL` | L15-30 | BUILD | _BenchmarkFreeHard, _DoubleGPU | - | 420/420 | 1200 | 4-5 |  |
| `BUILD_FREE_BENCHMARK_HARD_DUAL_WATER` | L15-30 | BUILD | _BenchmarkFreeHard, _DoubleGPU | _WaterCooled | 550/550 | 1500 | 5-5 |  |
| `BUILD_FREE_BENCHMARK_HARD_WATER` | L15-30 | BUILD | _BenchmarkFreeHard, _WaterCooled | - | 370/370 | 1100 | 4-5 |  |
| `BENCHMARK_GPU_RAM_TRIPLE` | L16-30 | UPGRADE | _BenchmarkGPU, _RamHard | _TripleGPU | 480/480 | 900 | 4-4 |  |
| `BENCHMARK_GPU_RAM_TRIPLE_WATER` | L16-30 | UPGRADE | _BenchmarkGPU, _RamHard | _TripleGPU, _WaterCooled | 630/630 | 1200 | 5-5 |  |
| `BENCHMARK_GPU_TRIPLE` | L16-30 | UPGRADE | _BenchmarkGPU, _TripleGPU | - | 380/380 | 700 | 4-4 |  |
| `BENCHMARK_GPU_TRIPLE_WATER` | L16-30 | UPGRADE | _BenchmarkGPU, _TripleGPU | _WaterCooled | 530/530 | 1000 | 5-5 |  |
| `BUILD_FREE_BENCHMARK_SIMPLE_TRIPLE` | L16-30 | BUILD | _BenchmarkFreeEasy, _TripleGPU | - | 380/380 | 1200 | 4-5 |  |
| `BUILD_FREE_BENCHMARK_SIMPLE_TRIPLE_WATER` | L16-30 | BUILD | _BenchmarkFreeEasy, _TripleGPU | _WaterCooled | 530/530 | 1500 | 5-5 |  |
| `SOFTWARE_MEDIUM` | L16-30 | SOFTWARE | _InstallSoftwareMedium | - | 170/170 | 200 | 2-3 |  |
| `UPGRADE_FREE_BENCHMARK_HARD_TRIPLE` | L16-30 | UPGRADE | _BenchmarkFreeHard, _TripleGPU | - | 380/380 | 700 | 4-4 |  |
| `UPGRADE_FREE_BENCHMARK_HARD_TRIPLE_WATER` | L16-30 | UPGRADE | _BenchmarkFreeHard, _TripleGPU | _WaterCooled | 530/530 | 1000 | 5-5 |  |
| `UPGRADE_FREE_BENCHMARK_SIMPLE_TRIPLE` | L16-30 | UPGRADE | _BenchmarkFreeEasy, _TripleGPU | - | 380/380 | 700 | 4-4 |  |
| `UPGRADE_FREE_BENCHMARK_SIMPLE_TRIPLE_WATER` | L16-30 | UPGRADE | _BenchmarkFreeEasy, _TripleGPU | _WaterCooled | 530/530 | 1000 | 5-5 |  |
| `UPGRADE_GPU_TRIPLE` | L16-30 | UPGRADE | _UpgradeGPU, _TripleGPU | - | 340/340 | 600 | 4-4 |  |
| `UPGRADE_GPU_TRIPLE_RAM` | L16-30 | UPGRADE | _UpgradeGPU, _RamHard | _TripleGPU | 440/440 | 800 | 4-4 |  |
| `UPGRADE_GPU_TRIPLE_WATER` | L16-30 | UPGRADE | _UpgradeGPU, _TripleGPU | _WaterCooled | 480/480 | 900 | 5-5 |  |
| `UPGRADE_OVERCLOCKGPU` | L14-30 | OVERCLOCK | _OverclockGPUEasy | - | 320/320 | 800 | 3-4 |  |
| `BENCHMARK_OVERCLOCKGPU` | L15-30 | BUILD | _BenchmarkGPU, _OverclockGPUEasy | - | 470/470 | 1300 | 4-4 |  |
| `BUILD_OVERCLOCKGPU` | L14-30 | BUILD | _OverclockGPUEasy | - | 320/320 | 1000 | 4-4 |  |
| `UPGRADE_OVERCLOCKBOTH` | L14-30 | OVERCLOCK | _OverclockCPUEasy, _OverclockGPUEasy | - | 560/560 | 1300 | 3-4 |  |
| `BENCHMARK_OVERCLOCKBOTH` | L15-30 | BUILD | _BenchmarkBOTH, _OverclockCPUMedium | _OverclockGPUMedium | 690/690 | 1800 | 4-5 |  |
| `BUILD_LOOPCOLOUR` | L19-30 | BUILD | _LoopColour | - | 170/170 | 700 | 3-3 |  |
| `BUILD_OVERCLOCKBOTH` | L16-30 | BUILD | _OverclockCPUMedium, _OverclockGPUMedium | - | 560/560 | 1500 | 4-5 |  |
| `FIX_FIXLOOP_ONE` | L19-30 | FIX | _FixLoop | - | 170/170 | 200 | 2-3 |  |
| `FIX_FIXLOOP_TWO` | L19-30 | FIX | _FixLoop, _FixLoop | - | 280/280 | 400 | 2-3 |  |
| `FIX_REPLACECOOLANT` | L19-30 | FIX | _ReplaceCoolant | - | 170/170 | 200 | 3-3 |  |
| `SOFTWARE_HARD` | L25-30 | SOFTWARE | _InstallSoftwareHard | - | 170/170 | 200 | 2-3 |  |
| `UPGRADE_REPLACECOOLANT_LOOPCOLOUR` | L19-30 | UPGRADE | _ReplaceCoolant, _LoopColour | - | 280/280 | 400 | 2-2 |  |
| `UPGRADE_FREE_BENCHMARK_SIMPLE_QUAD` | L24-30 | UPGRADE | _BenchmarkFreeEasy, _QuadGPU | - | 380/380 | 700 | 4-4 |  |
| `UPGRADE_FREE_BENCHMARK_HARD_QUAD` | L25-30 | UPGRADE | _BenchmarkFreeHard, _QuadGPU | - | 380/380 | 700 | 4-4 |  |
| `BENCHMARK_GPU_QUAD` | L26-30 | UPGRADE | _BenchmarkGPU, _QuadGPU | - | 380/380 | 700 | 4-4 |  |
| `WC_CPU` | L11-30 | WATERCOOL | _CWC_CPU | - | 220/220 | 500 | 1-5 |  |
| `WC_GPU` | L12-30 | WATERCOOL | _CWC_GPU | - | 270/270 | 600 | 1-5 |  |
| `WC_MOBO` | L13-30 | WATERCOOL | _CWC_Motherboard | - | 270/270 | 600 | 1-5 |  |
| `WC_RAM` | L14-30 | WATERCOOL | _CWC_RAM | - | 270/270 | 600 | 1-5 |  |
| `BUILD_CWC_CPU` | L11-30 | BUILD | _CWC_CPU | - | 220/220 | 800 | 4-4 |  |
| `BUILD_CWC_GPU` | L12-30 | BUILD | _CWC_GPU | - | 270/270 | 900 | 4-4 | LEAVE-OUT |
| `BUILD_CWC_MOBO` | L13-30 | BUILD | _CWC_Motherboard | - | 240/240 | 900 | 4-4 |  |
| `BUILD_CWC_RAM` | L14-30 | BUILD | _CWC_RAM | - | 240/240 | 900 | 4-4 | LEAVE-OUT |
| `BUILD_CWC_CPU_GPU` | L16-30 | BUILD | _CWC_CPU_GPU | - | 270/270 | 900 | 4-5 |  |
| `BENCHMARK_GPU_RAM_QUAD` | L26-30 | UPGRADE | _BenchmarkGPU, _RamHard | _QuadGPU | 480/480 | 900 | 4-4 |  |
| `UPGRADE_FREE_BENCHMARK_SIMPLE_QUAD_WATER` | L24-30 | UPGRADE | _BenchmarkFreeEasy, _QuadGPU | _WaterCooled | 530/530 | 1000 | 5-5 |  |
| `UPGRADE_FREE_BENCHMARK_HARD_QUAD_WATER` | L25-30 | UPGRADE | _BenchmarkFreeHard, _QuadGPU | _WaterCooled | 530/530 | 1000 | 5-5 |  |
| `BENCHMARK_GPU_QUAD_WATER` | L26-30 | UPGRADE | _BenchmarkGPU, _QuadGPU | _WaterCooled | 530/530 | 1000 | 5-5 |  |
| `UPGRADE_CWC_CPU` | L14-30 | OVERCLOCK | _CWC_CPU, _OverclockCPUMedium | - | 470/470 | 1100 | 3-4 |  |
| `BENCHMARK_CWC_CPU` | L11-30 | BUILD | _BenchmarkCPU, _CWC_CPU | - | 370/370 | 1100 | 4-4 |  |
| `UPGRADE_CUSTOMWATERCOOL_OC_CPU` | L19-30 | OVERCLOCK | _CWC_CPU, _OverclockCPUHard | - | 470/470 | 1100 | 4-5 |  |
| `UPGRADE_CUSTOMWATERCOOL_LT` | L14-30 | OVERCLOCK | _CWC_CPU, _LowerTimingsHard | - | 420/420 | 1100 | 4-5 |  |
| `UPGRADE_CWC_GPU` | L17-30 | OVERCLOCK | _CWC_GPU, _OverclockGPUMedium | - | 520/520 | 1200 | 3-4 |  |
| `BUILD_FREE_BENCHMARK_HARD_TRIPLE` | L20-30 | BUILD | _BenchmarkFreeHard, _TripleGPU | - | 380/380 | 1200 | 4-5 |  |
| `BENCHMARK_CWC_GPU` | L13-30 | BUILD | _BenchmarkGPU, _CWC_GPU | - | 420/420 | 1200 | 4-4 |  |
| `UPGRADE_CUSTOMWATERCOOL_OC_GPU` | L17-30 | OVERCLOCK | _CWC_GPU, _OverclockGPUHard | - | 520/520 | 1200 | 4-5 |  |
| `UPGRADE_CUSTOMWATERCOOL_OC_MOBO` | L18-30 | OVERCLOCK | _CWC_Motherboard, _OverclockCPUHard | - | 470/470 | 1200 | 4-5 |  |
| `UPGRADE_CUSTOMWATERCOOL_OC_RAM` | L16-30 | OVERCLOCK | _CWC_RAM, _OverclockCPUHard | - | 470/470 | 1200 | 4-5 |  |
| `BENCHMARK_CWC_CPU_GPU` | L18-30 | BUILD | _BenchmarkBOTH, _CWC_CPU_GPU | - | 420/420 | 1200 | 4-5 |  |
| `BUILD_FREE_BENCHMARK_SIMPLE_QUAD` | L24-30 | BUILD | _BenchmarkFreeEasy, _QuadGPU | - | 380/380 | 1200 | 4-5 |  |
| `BENCHMARK_GPU_RAM_QUAD_WATER` | L26-30 | UPGRADE | _BenchmarkGPU, _RamHard | _QuadGPU, _WaterCooled | 630/630 | 1200 | 5-5 |  |
| `UPGRADE_CUSTOMWATERCOOL_RAM_LT` | L14-30 | OVERCLOCK | _CWC_RAM, _LowerTimingsHard | - | 470/470 | 1200 | 4-5 |  |
| `BUILD_CUSTOMWATERCOOL_OC_CPU` | L17-30 | BUILD | _CWC_CPU, _OverclockCPUHard | - | 470/470 | 1300 | 5-5 |  |
| `BUILD_CUSTOMWATERCOOL_OC_GPU` | L18-30 | BUILD | _CWC_GPU, _OverclockGPUHard | - | 520/520 | 1400 | 5-5 |  |
| `BUILD_CUSTOMWATERCOOL_OC_MOBO` | L20-30 | BUILD | _CWC_Motherboard, _OverclockCPUHard | - | 470/470 | 1400 | 5-5 |  |
| `BUILD_CUSTOMWATERCOOL_OC_RAM` | L19-30 | BUILD | _CWC_RAM, _OverclockCPUHard | - | 470/470 | 1400 | 5-5 |  |
| `BUILD_FREE_BENCHMARK_HARD_TRIPLE_WATER` | L20-30 | BUILD | _BenchmarkFreeHard, _TripleGPU | _WaterCooled | 530/530 | 1500 | 5-5 |  |
| `BUILD_FREE_BENCHMARK_SIMPLE_QUAD_WATER` | L24-30 | BUILD | _BenchmarkFreeEasy, _QuadGPU | _WaterCooled | 530/530 | 1500 | 5-5 |  |
| `BENCHMARK_CUSTOMWATERCOOL_OC_CPU` | L21-30 | BUILD | _BenchmarkCPU, _CWC_CPU | _OverclockCPUHard | 600/600 | 1600 | 5-5 |  |
| `BENCHMARK_CUSTOMWATERCOOL_OC_GPU` | L22-30 | BUILD | _BenchmarkGPU, _CWC_GPU | _OverclockGPUHard | 640/640 | 1700 | 5-5 |  |
| `BENCHMARK_CUSTOMWATERCOOL_OC_MOBO` | L23-30 | BUILD | _BenchmarkCPU, _CWC_Motherboard | _OverclockCPUHard | 610/610 | 1700 | 5-5 |  |
| `BENCHMARK_CUSTOMWATERCOOL_OC_RAM` | L22-30 | BUILD | _BenchmarkCPU, _CWC_RAM | _OverclockCPUHard | 610/610 | 1700 | 5-5 |  |
| `UPGRADE_CWC_CPU_GPU` | L19-30 | OVERCLOCK | _CWC_CPU, _OverclockCPUMedium | _CWC_GPU, _OverclockGPUEasy | 840/840 | 2000 | 3-4 |  |
| `UPGRADE_CUSTOMWATERCOOL_OC_BOTH` | L24-30 | OVERCLOCK | _CWC_CPU, _OverclockCPUHard | _CWC_GPU, _OverclockGPUHard | 840/840 | 2000 | 4-5 |  |
| `BENCHMARK_CUSTOMWATERCOOL_OC_BOTH` | L27-30 | BUILD | _BenchmarkBOTH, _CWC_CPU_GPU | _OverclockCPUHard, _OverclockGPUHard | 840/840 | 2200 | 5-5 |  |
| `BUILD_CUSTOMWATERCOOL_OC_BOTH` | L27-30 | BUILD | _CWC_CPU, _OverclockCPUHard | _CWC_GPU, _OverclockGPUHard | 840/840 | 2200 | 5-5 |  |
| `BUILD_FREE_BENCHMARK_HARD_QUAD_WATER` | L30-30 | BUILD | _BenchmarkFreeHard, _QuadGPU | _WaterCooled | 530/530 | 1500 | 5-5 |  |
| `CUSTOMISE_LIGHTS` | L11-30 | CUSTOMISE | _Lights | - | 220/220 | 300 | 1-5 |  |
| `CUSTOMISE_SETLIGHTS` | L11-30 | CUSTOMISE | _SetLights | - | 220/220 | 300 | 1-5 |  |
| `FIX_JOB_1` | L6-30 | FIX | _ReplaceFaultyEasy, _ReplaceHard | - | 280/280 | 400 | 1-5 |  |
| `FIX_JOB_3` | L6-30 | FIX | _ReplaceFaultyHard, _ReplaceEasy | - | 280/280 | 400 | 1-5 |  |
| `FIX_JOB_4` | L6-30 | FIX | _ReplaceFaultyHard, _ReplaceNonHDD | - | 280/280 | 400 | 1-5 |  |
| `FIX_JOB_5` | L6-30 | FIX | _ReplaceFaultyHard, _ReplaceFaultyHard | - | 280/280 | 400 | 1-5 |  |
| `FIX_JOB_7` | L14-30 | FIX | _ReplaceCoolant, _ReplaceFaultyHard | _ReplaceHard | 370/370 | 600 | 1-5 |  |
| `FIX_JOB_8` | L14-30 | FIX | _ReplaceEasy, _ReplaceEasy | _ReplaceNonHDD | 370/370 | 600 | 1-5 |  |
| `FIX_JOB_11` | L14-30 | FIX | _ReplaceEasy, _ReplaceFaultyHard | _ReplaceFaultyHard | 370/370 | 600 | 1-5 |  |
| `FIX_JOB_12` | L14-30 | FIX | _ReplaceCoolant, _ReplaceNonHDD | _ReplaceHard | 370/370 | 600 | 1-5 |  |
| `FIX_JOB_13` | L14-30 | FIX | _ReplaceHard, _ReplaceFaultyEasy | _ReplaceEasy | 370/370 | 600 | 1-5 |  |
| `FIX_JOB_14` | L14-30 | FIX | _ReplaceCoolant, _ReplaceHardExt | _ReplaceHardExt | 370/370 | 600 | 1-5 |  |
| `FIX_JOB_15` | L14-30 | FIX | _ReplaceHardExt, _ReplaceHard | _ReplaceNonHDD | 370/370 | 600 | 1-5 |  |
| `FIX_JOB_17` | L14-30 | FIX | _ReplaceHardExt, _ReplaceFaultyEasy | _ReplaceFaultyEasy | 370/370 | 600 | 1-5 |  |
| `FIX_JOB_18` | L14-30 | FIX | _FixLoop, _ReplaceCoolant | _ReplaceNonHDD | 370/370 | 600 | 1-5 |  |
| `FIX_JOB_19` | L14-30 | FIX | _ReplaceNonHDD, _ReplaceFaultyHard | _ReplaceEasy | 370/370 | 600 | 1-5 |  |
| `FIX_JOB_23` | L14-30 | FIX | _ReplaceCoolant, _ReplaceFaultyEasy | _ReplaceFaultyEasy | 370/370 | 600 | 1-5 |  |
| `FIX_JOB_24` | L14-30 | FIX | _ReplaceCoolant, _ReplaceFaultyHard | _ReplaceHard | 370/370 | 600 | 1-5 |  |
| `FIX_JOB_25` | L14-30 | FIX | _ReplaceFaultyHard, _ReplaceHard | _ReplaceHardExt | 370/370 | 600 | 1-5 |  |
| `FIX_JOB_26` | L14-30 | FIX | _ReplaceFaultyHard, _ReplaceNonHDD | _ReplaceNonHDD | 370/370 | 600 | 1-5 |  |
| `FIX_JOB_29` | L14-30 | FIX | _ReplaceEasy, _ReplaceHardExt | _ReplaceNonHDD, _ReplaceHard | 460/460 | 800 | 1-5 |  |
| `FIX_JOB_30` | L22-30 | FIX | _ReplaceCoolant, _ReplaceFaultyEasy | _ReplaceEasy, _ReplaceFaultyEasy | 460/460 | 800 | 1-5 |  |
| `FIX_JOB_31` | L22-30 | FIX | _ReplaceHard, _ReplaceEasy | _ReplaceHardExt, _ReplaceNonHDD | 460/460 | 800 | 1-5 |  |
| `FIX_JOB_32` | L22-30 | FIX | _ReplaceHard, _ReplaceHard | _ReplaceFaultyEasy, _ReplaceFaultyEasy | 460/460 | 800 | 1-5 |  |
| `FIX_JOB_34` | L22-30 | FIX | _ReplaceHard, _ReplaceFaultyEasy | _ReplaceFaultyEasy, _ReplaceHard | 460/460 | 800 | 1-5 |  |
| `FIX_JOB_35` | L22-30 | FIX | _ReplaceHardExt, _ReplaceHardExt | _ReplaceHard, _ReplaceHard | 460/460 | 800 | 1-5 |  |
| `FIX_JOB_39` | L22-30 | FIX | _ReplaceFaultyEasy, _ReplaceHard | _ReplaceHard, _ReplaceFaultyEasy | 460/460 | 800 | 1-5 |  |
| `FIX_JOB_40` | L22-30 | FIX | _ReplaceFaultyEasy, _ReplaceFaultyEasy | _ReplaceHard, _ReplaceHard | 460/460 | 800 | 1-5 |  |
| `CUSTOM_CABLES` | L7-30 | CUSTOMISE | _CustomCables | - | 240/240 | 200 | 1-5 |  |
| `DELID_CPU` | L11-30 | DELID | _Delid | - | 240/240 | 500 | 1-5 |  |

Random objective templates (`Career - Random Objectives`, ids start with `_`; full table: the `Career - Random Objectives` sheet) cover: `_Scan`, `_Clean`, `_Diagnose`, `_ReplaceEasy/Hard/HardExt/NonHDD`, `_ReplaceFaultyEasy/Hard`, `_FixLoop`, `_ReplaceCoolant`, `_RamEasy/Hard`, `_UpgradeGPU/CPU`, `_Storage/HDD/SSD/M2`, `_BenchmarkFreeEasy/FreeHard/GPU/CPU/BOTH`, `_Cinebench`, `_CanPlay_Easy/Hard`, `_OverclockCPU/GPU Easy/Medium/Hard`, `_LowerTimingsEasy/Hard`, `_Adjust{CPU,GPU,RAM}Voltage*`, `_LowerNoiseHard`, `_ChangeFanMode`, `_CWC_*` (11 water-cooling combos), `_WaterCooled` (AIO), `_DoubleGPU/TripleGPU/QuadGPU`, `_UseCaseAny`, `_Lights`, `_SetLights`, `_LoopColour(Primary)`, `_PaintCase`, `_ApplyStickers(Hidden)`, `_ApplySpecificStickers(Hidden)`, `_ApplyTheme`, `_CustomiseOnGlass`, `_CustomCables`, `_Cables`, `_Delid`, `_CloneOS`, `_InstallSoftware(Hidden/Easy/Medium/Hard)`, `_DeleteJunkFiles(Hidden/Easy/Medium/Hard)`, `_ProcureParts`, `_MeetBudget`, `_SpendLessThan`, `_Stable`, `_NoThermalThrottle`, `_CaseTemp`, `_UseBrand`, `_Time{Week,Days,Tomorrow}`, `_RunBenchmark`. Hidden-by-default (always appended, not shown as tasks; `s_hiddenObjectives`): `_Scan,_TimeDays,_Clean,_Cables,All_New,_ChangeFanMode,_InstallSoftwareHidden,_ApplyStickersHidden,_ApplySpecificStickersHidden,_ApplyTheme,_PaintCase`; Build variant `_TimeDays,All_New,_UseCaseAny,...`; `s_outrightFailObjectives = _Stable,ApplyThermalPaste`; `s_budgetGracePercentage = 10`; `s_chanceOfHiddenSuccessReview = 66`; install-software ids `PDF,TYPO,SELLOUT,FLIPSIDE,HR,FINANCE,DATA,PHOTOSHOP,VIDEO,UNITY,GAME4,FALLGUYS` [A].

### 3c. Reply e-mails (type MESSAGE, appear after the named prerequisite is completed) [A]
| Id | Prereq | Subject (EN) |
|---|---|---|
| `CASE_BORED_1_REPLY` | prereq CASE_BORED_1 | Re: Paint It Red |
| `CASE_BORED_2_REPLY` | prereq CASE_BORED_2 | Re: Sticking point |
| `CASE_MATCHMY_3_REPLY` | prereq CASE_MATCHMY_3 | Re: DJ computer wants something else?? |
| `START_D_4_REPLY` | prereq START_D_4 | Re: Be my angel investor? |
| `PERSON_1_REPLY` | prereq PERSON_1 | Re: Can your magma PC run cooler? |
| `PERSON_5_REPLY` | prereq PERSON_5 | Re: Have we met before? |
| `DISCO_DIVA_2_REPLY` | prereq DISCO_DIVA_2 | Thanks for helping add some pizzazz! |
| `COMPANY_MAN_4_REPLY` | prereq COMPANY_MAN_4 | Ortan is all gone |
| `ICEMAN_3_REPLY` | prereq ICEMAN_3 | A red letter day |
| `UPCOMING_RAPPER_2_REPLY` | prereq UPCOMING_RAPPER_2 | Big Thankz |
| `MOVIE_BUFF_2_REPLY` | prereq MOVIE_BUFF_2 | Back to the real world |
| `HERBOLOGIST_2_REPLY` | prereq HERBOLOGIST_2 | cheers BUD |
| `HAUNTED_LIBRARIAN_3_REPLY` | prereq HAUNTED_LIBRARIAN_3 | Busted... |
| `SHEEP_LOVER_2_REPLY` | prereq SHEEP_LOVER_2 | Missing ewe |
| `COOL_DUDE_3_REPLY` | prereq COOL_DUDE_3 | Very cool :) |
| `HOLY_MAN_3_REPLY` | prereq HOLY_MAN_3 | A thousand blessings |
| `SPEED_DATER_2_REPLY` | prereq SPEED_DATER_2 | A happy ending at last! |
| `BERIEVED_NEPHEW_2_REPLY` | prereq BERIEVED_NEPHEW_2 | Aunt Ava would be proud |
| `TRAFFIC_WARDEN_2_REPLY` | prereq TRAFFIC_WARDEN_2 | Ommmmmmmmmmm |
| `GANGSTER_GRANNY_2_REPLY` | prereq GANGSTER_GRANNY_2 | Fearless Fanny v Battlin' Betty |
| `ZOO_MAN_5_REPLY` | prereq ZOO_MAN_5 | Please add me to your LikedIn network |
| `WATERCOOLER_DUDE_3_REPLY` | prereq WATERCOOLER_DUDE_3 | This NEVER happened. |
| `SOCCER_MUM_1_REPLY` | prereq SOCCER_MUM_1 |  |
| `SOCCER_MUM_2_REPLY` | prereq SOCCER_MUM_2 | I AM CONTACTING THE POLICE |
| `CROP_CIRCLE_GUY_3_REPLY` | prereq CROP_CIRCLE_GUY_3 | NUTSO not so credible now... |
| `FANCY_DRESS_SHOP_3_REPLY` | prereq FANCY_DRESS_SHOP_3 | Regarding Mr Crankie (CASE REF: 4436475-329-B) |
| `SUPER_HERO_3_REPLY` | prereq SUPER_HERO_3 | COMING SOON: CRUNK MAX |
| `PERSON_4_REPLY` | prereq PERSON_4 | Re: lets dive right in! |
| `SUBJECT_N170_3_REPLY` | prereq SUBJECT_N170_3 | I am free |
| `TATTOO_GUY_1_REPLY` | prereq TATTOO_GUY_1 | Can't wait to meet Pete! |
| `BITCOINBOB_3_REPLY` | prereq BITCOINBOB_3 | I done Fluctu-ed up |
| `LIGHTLADY_2_REPLY` | prereq LIGHTLADY_2 | Hello darkness |
| `FLIGHTSIM_4_REPLY` | prereq FLIGHTSIM_4 | Spreading our wings |
| `GREENLADY_2_REPLY` | prereq GREENLADY_2 | Preserving my modesty |

Dangling prerequisites (reply row exists but the parent job has no sheet row; reply likely never fires) [A]: `MOVIE_BUFF_2_REPLY`->`MOVIE_BUFF_2`, `SOCCER_MUM_2_REPLY`->`SOCCER_MUM_2`, `LIGHTLADY_2_REPLY`->`LIGHTLADY_2`. `SOCCER_MUM_1_REPLY` has an empty EN subject (loc key typo `SOCCER_MUM_1_REPLY_`). Also loc `Job/TEEN_1_BODY_REPLY`, `Job/OVERCLOCKER_GEEK_4_REPLY`, `Job/CASE_BORED_*_REPLY_BODY_2` exist (extra reply bodies; `CASE_BORED_*_REPLY_BODY_2` likely the "failed the optional objective" variant [K]).

### 3d. Uncle Tim storyline messages and spam (MESSAGE rows with only a level gate) [A]
`TIM_SHENANIGANS_1_*` chain (6 mails) starts at L9; each next mail needs the previous one. Others are standalone at the level shown. Spam rows are generic junk mail unlocking by level.

| Id | Level | Prereq | Subject | From |
|---|---|---|---|---|
| `TIM_SHENANIGANS_1_1` | L9 | - | Are you free to discuss a claim? | claims@grayfarrs.co.uk |
| `TIM_SHENANIGANS_1_2` | L9 | TIM_SHENANIGANS_1_1 | Say nothing! | timbo2000@supermail.com |
| `TIM_SHENANIGANS_1_3` | L9 | TIM_SHENANIGANS_1_2 | RE: Say nothing! | claims@grayfarrs.co.uk |
| `TIM_SHENANIGANS_1_4` | L9 | TIM_SHENANIGANS_1_3 | RE: RE: Say nothing! | timbo2000@supermail.com |
| `TIM_SHENANIGANS_1_5` | L9 | TIM_SHENANIGANS_1_4 | RE: RE: RE: Say nothing! | claims@grayfarrs.co.uk |
| `TIM_SHENANIGANS_1_6` | L9 | TIM_SHENANIGANS_1_5 | RE: RE: RE: RE: Say nothing! | timbo2000@supermail.com |
| `TIM_SHENANIGANS_2_1` | L15 | - | J'aller to Paris for le petite business! | timbo2000@supermail.com |
| `TIM_SHENANIGANS_2_2` | L15 | TIM_SHENANIGANS_2_1 | YOUR BOOKING - REF: UBWRNG | noreply@bryenair.com |
| `TIM_SHENANIGANS_2_3` | L15 | TIM_SHENANIGANS_2_2 | Lost in the Lone Star State | timbo2000@supermail.com |
| `TIM_SHENANIGANS_3` | L18 | - | Death and taxes | timbo2000@supermail.com |
| `TIM_SHENANIGANS_4` | L21 | - | URGENT message (from a stranger) | timbo2000@supermail.com |
| `TIM_SHENANIGANS_5` | L23 | - | Great new idea(?) | timbo2000@supermail.com |
| `TIM_SHENANIGANS_6` | L24 | - | Parking fine, or fine parking? | timbo2000@supermail.com |
| `TIM_SHENANIGANS_7` | L25 | - | Maui wowee! | timbo2000@supermail.com |
| `TIM_SHENANIGANS_8` | L26 | - | Feeling a bit exposed | timbo2000@supermail.com |
| `TIM_SHENANIGANS_9` | L27 | - | Something special for you | timbo2000@supermail.com |
| `TIM_SHENANIGANS_10` | L27 | - | We can always rely on each other | timbo2000@supermail.com |
| `TIM_SHENANIGANS_11` | L28 | - | Trying to find Tim | bill@defreudandpartners.co.uk |
| `TIM_SHENANIGANS_12` | L28 | - | Gift grift | bill@defreudandpartners.co.uk |
| `TIM_SHENANIGANS_13` | L29 | - | Let's talk business, Tim! | cmeaton@smarterinvestments.com |
| `TIM_SHENANIGANS_14` | L29 | - | Bum bung | bill@defreudandpartners.co.uk |
| `TIM_SHENANIGANS_15` | L30 | - | Confidential notes | timbo2000@supermail.com |
| `SPAM_1` | L4 | - | Got brains? | acquisitions@reanimatedsystems.com |
| `SPAM_2` | L8 | - | You name it, we'll LIQUIDATE it! | sales@theliquidators.biz |
| `SPAM_3` | L11 | - | Have you read The Great Big Book of Everything? | contact@eldritchhouse.com |
| `SPAM_4` | L13 | - | Guaranteed delivery by Tomorrow! Interested? | no-reply@tomorrow.com |
| `SPAM_5` | L15 | - | KILLER ROBOTS available in YOUR area! | mailer@killerrobots.uk |
| `SPAM_6` | L17 | - | SERVICE ANNOUNCEMENT: RealCommute 5 | info@mortisegames.com |
| `SPAM_7` | L18 | - | SERVICE DELAY: RealCommute 5 | info@mortisegames.com |
| `SPAM_8` | L19 | - | SERVICE CANCELLATION: RealCommute 5 | info@mortisegames.com |
| `SPAM_9` | L20 | - | Finally, a dietary supplement that won't let you down! | noreply@revitalies.biz |
| `SPAM_10` | L21 | - | SATISFY YOUR SWEET TOOTH | promo@syds-syrup.co.uk |
| `SPAM_11` | L22 | - | Don't delay, invest today with STOKKO | info@stokko.net |
| `SPAM_12` | L23 | - | Join Splatt today! | noreply@splatt.com |
| `SPAM_13` | L23 | - | IMPORTANT LEGAL NOTICE | legal@redledlabs.com |
| `SPAM_14` | L24 | - | RifRaf? What's THAT??? | datacrawler@rifraf.gov.kp |
| `SPAM_15` | L25 | - | After 14 years, it's time to return... | info@novelnewsnetwork.net |
| `SPAM_16` | L25 | - | Are you listening carefully? | info@evedrupp.net |
| `SPAM_17` | L25 | - | The best thing since sliced bread! | sales@homeslice.co.uk |
| `SPAM_18` | L26 | - | Feeling the weight of the world? Meet Tipp! | info@tippthescales.com |
| `SPAM_19` | L26 | - | Choose to be yourself | sales@veriteparfum.fr |
| `SPAM_20` | L26 | - | STOP! Don't buy that electric vehicle! | sales@gasolean.com |
| `SPAM_21` | L27 | - | Actualise your potential | invitations@arcadiareborn.net |
| `SPAM_22` | L27 | - | GET BASSY WIV IT | bigbob@bassboutique.co.uk |
| `SPAM_23` | L27 | - | Feeling left behind? It's time to enter... THE PARMAZONE. | noreply@rdc.it |
| `SPAM_24` | L28 | - | E-petition requires your help!! | help@actionnow.org |
| `SPAM_25` | L28 | - | *** MUG MUGS *** EXCLUSIVE DISCOUNT *** | noreply@mugmugs.uk |
| `SPAM_26` | L28 | - | Wish YOU could last longer? Now you can! | sales@medusatech.com |
| `SPAM_27` | L28 | - | You could totally find out your future, isn't that cute? | meg@sosotarot.co.uk |
| `SPAM_28` | L28 | - | BittaBrew: A message to all our customers, past, present, and future | press@bittabrew.co.uk |
| `SPAM_29` | L29 | - | HAMMER | hammer@hammer.co.uk |
| `SPAM_30` | L29 | - | LOTTERY WINNER | a3463gb376uu5@uvanu.bundleofferexclusive.com |
| `SPAM_31` | L29 | - | A prediction for you... | anon@unknown.error |
| `SPAM_32` | L29 | - | I have a prediction for you... | anon@unknown.error |
| `SPAM_33` | L29 | - | Your prediction awaits... | anon@unknown.error |
| `SPAM_34` | L29 | - | I have made a prediction for you... | anon@unknown.error |
| `SPAM_35` | L30 | - | An urgent message to all upstanding countrymen | todd_da_king@freemail.co.uk |

### 3e. System e-mails that are not jobs [A: texts; C: triggers]
- Bank (MegaCorp Banking): account overdrawn / free overdraft / frozen / unfrozen / penalty charges. Landlord: rent due/fail/taken. UniCo: electricity due/fail/taken (NGP variants `RENT_DUE_NGP`, `ELECTRICITY_DUE_NGP`). Postal Service: `MISSED_DELIVERY` (delivery area full). Bits'n'PCs: `NEW_PARTS` ("New parts available!").
- PC Building Simulator 2 Team: `NEW_LEVEL` (level up), `UNLOCK_HARDMODE`. Uncle Tim (`FROM_WELLWISHER`, timbo2000@supermail.com): `WELCOME` (A lucky escape!), `ANEWSTART_DREAMPC`, `TABLET_ARRIVAL`, `BONGLE` (I'm in Asia!), six `SHARE_OFFER_1..6` (+ `SHARES_OWNED`), `DECORATOR_CREDIT_OFFER`, `ALL_JOBS_COMPLETE` (end-game, level 30).
- Shop/workshop sales: `SHOP_RENNOVATION` and `WORKSHOP_UPGRADE_OFFER_FORMAT_1..3`, Big Bob's/Regency decorator discounts, theme sale mails.
- Spares'N'Repairs (PC Bay, baz.sparesnrepairs@supermail.com): `PCBayEmail` daily deals (`PCBayEmail/Subject_1..11`, market trend lines), `PC_REPAIR_MAIL` (after buying a broken PC).
- Spam rows: section 3d.

### 3f. Text-only job keys

Job e-mail text exists but `Career - Jobs` has no row, so the game never offers them [A: keys, K: role]. Probably cut content.
Pattern suggests dropped peripheral/package jobs (`Procure_*` PROCURE_PARTS objectives still exist in the objective sheet, `PACKAGE` job type exists, `s_peripheralsUnlockLevel = 8`) and dropped story chains. No native code references their `Job.get_<ID>_*` getters (checked for `START_A`, `WORKSHOP_1/2`, `UNCLE_TIM_3/4`, `COPY_CAT`).

| Id | Subject (EN) | From |
|---|---|---|
| `AUTO_CORRECT_1` | Nerd a new keyboards! | tyler.poe@nunya.biz |
| `BUILDER_1` | WHY WAIT? EXPAND TODAY! | sales@growur.biz |
| `BUILDER_2` | The science is clear: it's time to grow your business! | outreach@neutronindustries.co.uk |
| `CLONE_GUY_2` | RE: RE: RE: RE: Creation | m.coppi@exemplariarc.org |
| `COMPETITION_SPEED_1` | Your entry to QBCom | admissions@qbcom.org |
| `COPY_CAT_01` | Need new SSD... (the game's subject and sender keys hold swapped text) | - |
| `COUNT_VLAD_2` | Ze doctor vill bleed me dry... | count.vlad@castletours.ro |
| `ELVEN_PRINCESS_1` | A most urgent missive! | elvenbeauty7437@wizzard.net |
| `ELVEN_PRINCESS_2` | Legends say there is another... | elvenbeauty7437@wizzard.net |
| `FANCY_DRESS_SHOP_2` | Will this torment never end? | ccrankie@crankiesfancydress.co.uk |
| `GIN_SHOP_1` | Computer Display | pam.pimms@ginandwine.com |
| `GIN_SHOP_2` | Keyboard Order | pam.pimms@ginandwine.com |
| `HAIR_SALON_5` | Nd a nw kyboard | frances@qtcuts.uk |
| `IRATE_GAMER_1` | need a new kb | reginald.kwitt@homenet.com |
| `IRATE_GAMER_2` | smashed it mate | reginald.kwitt@homenet.com |
| `IRATE_GAMER_3` | swear down.. | reginald.kwitt@homenet.com |
| `KID_IN_LOVE_2` | need 2 rankup FAST | dan_the_epic442@homenet.com |
| `LIGHTLADY_1` | URGENTLY NEED LIGHT | nonaclair@taperwick.net |
| `LIGHTLADY_2` | I can see! | nonaclair@taperwick.net |
| `MOVIE_BUFF_2` | A new frontier... | william.beau@webmail.nerdcon.com |
| `NARROW_BOAT_2` | Bad time to drift off | boatbuoy4000@tidee.net |
| `OVERCLOCKER_GEEK_4` | Launch Party | melonrusk@Yspace.org |
| `PC_GREMILNS_BOY_3` | Moggy Makes a Move | zach-attack@colorfulchaosfans.net |
| `RACING_SIM_GUY_1` | READY to RACE! | martyracefan1@poleposition.net |
| `SOCCER_MUM_1_REPLY_` | RE: This is unacceptable! |  |
| `SOCCER_MUM_2` | A simple request | katherine.privet@tyrade.edu |
| `START_A` | (PLACEHOLDER) Clean my PC | timbo2000@supermail.com |
| `SUPER_HERO_2` | EVILDOERS, BEWARE! | captaincrunk@thecrunkcave.com |
| `UNCLE_TIM_3` |  | timbo2000@supermail.com |
| `UNCLE_TIM_4` |  | timbo2000@supermail.com |
| `WEATHER_GIRL_3` | Lovely weather for a dive! | hailey.tempest@ccbnews.co.uk |
| `WHITE_THEME_1` | AAAAAAHHH!!! CRISIS!!!!!! | greg.and.maida@longlast.co.uk |
| `WORKSHOP_1` | A Big Welcome from Big Bob's! | ONE TIME DEAL.So don't miss out. |
| `WORKSHOP_2` | Greetings from Regency Supplies | customer-outreach@regencysupplies.co.uk |

### 3g. Other UNSURE items
- **Real daily order**: eligibility is known, the exact pick among eligible rows needs a runtime trace (`FindNewJobDesc` uses `FirstOrDefault` and `SelectRandomJobProportional`; not fully traced) [C].
- **`Band Cost` / `Percentage Penalty`** meaning (likely difficulty band for XP cost and a failure penalty fraction): UNSURE [K].
- **Customer PC faults/specs**: the `Career - PreBuild` rows give part ids for non-serialized PCs (`START_*`, `CASE_BORED_1`, `WC_INTRO_1`, etc.). Serialized PCs (`localPC-<ID>_CPB`, `_LSPPC` post-job states in `resources.assets`) hold exact parts/faults/dust/viruses and were NOT decoded (.NET BinaryFormatter; see section 6).
- `START_C_2` etc. objectives `PlayFortnite_min`, `PlayTanks_rec`, ... reference `Career - Program Requirements` ids (CPU/GPU/RAM/storage minimums per game): not expanded here.
- Whether `DELID_JOB` (L11, no prerequisite, `DelidCPU`) has a tutorial: not found in the onboarding registry.
- Hard Mode: unlock level constant and its exact changed job values (`s_hardModeRewardPenalty = 70`, `s_hardModeBudgetPenalty = 90`) known; hard-mode-specific job rows not looked for.

## 4. Objective type reference ([A] `Career - Objectives` comments + `Objectives/*` UI text)
`BOOT_TO_OS`, `BENCHMARK_SCORE` (3DMark Time Spy, target = score), `CINEBENCH_SCORE` (multi-core), `CAN_PLAY` (program id from Will-it-RUN sheet), `SPEND_LESS_THAN` (target = cost), `TIME_LIMIT` (target = working days from e-mail), `RAM` (GB), `STORAGE`/`_HDD`/`_SSD`/`_M2` (GB), `UPGRADE_PART`, `INSTALL_PART` (part id; "better" parts accepted; target = count), `REPLACE_PART`, `REPLACE_FAULTY_PART`, `RETURN_PC`, `INSTALL_LIGHTS` (n parts lit, colour:effect), `INSTALL_LIGHTS_ALL`, `ALL_NEW_PARTS`, `CLEAN`, `OPEN_CASE`, `APPLY_THERMAL_PASTE`, `RUN_BENCHMARK`, `RUN_SCAN` (remove viruses), `DIAGNOSE`, `MULTI_GPU` (2/3/4), `AIO_WATER_COOLED`, `CABLES`/`CUSTOM_CABLES`, `USE_BRAND`, `STABLE`, `CASE_TEMP`, `NO_THERMAL_THROTTLE`, `CWC_CPU/GPU/RAM/MOBO` combos (custom water cooling), `LOOP_COLOUR`, `REPLACE_COOLANT`, `OVERCLOCK_CPU/GPU` (EASY/MEDIUM/HARD) and `_ONBOARD`, `ADJUST_RAM_TIMINGS` (CAS delta), `ADJUST_CPU/GPU/RAM_VOLTAGE`, `LOWER_NOISE`, `SET_FAN_MODE` (Eco/Performance), `DELETE_JUNK_FILES` (junk group id e.g. `START_C_3_Junk`, `TEEN_1_Junk`, `TEEN_2_Junk`), `DELID_CPU`, `CUSTOMISE_ON_GLASS` (constraint "Do Not Customise Glass"), `PAINT_CASE` (colour, coverage target/max in per-mille, hue/sat/value allowances in `CareerConstants.s_paintCase*`), `APPLY_STICKERS` / `APPLY_SPECIFIC_STICKER` (count, group/sticker id), `APPLY_THEME` (theme id), `USE_CASE`/`SWAP_CASE` (case id), `CLONE_OS` (SSD/M2), `INSTALL_SOFTWARE`, `PROCURE_PARTS` (peripherals), `MEET_BUDGET`. The `Objective` subclass inventory is in `docs/audit/career-economy-and-persistence.md`.
Note: `DELETE_JUNK_FILES` objectives `DeleteJunk_START_C_3`, `DeleteJunk_TEEN_1`, `DeleteJunk_TEEN_2` exist in the objective sheet but are **not referenced** by any story job row (so the junk-removal tutorial steps `JUNKREMOVAL_*` are triggered some other way or by START_B_1's virus files) [A: not referenced; role UNSURE].

## 5. Limits
- Fully decoded: all sheet-based data (jobs, objectives, random templates, level table, constants, part unlock levels, furniture, English text).
- Not decoded: `localPC-*` serialized customer PCs (exact faulty parts, dust amount, virus/junk files) are .NET BinaryFormatter blobs of `LocalPcSave/ComputerSave`; they would need a custom BinaryFormatter reader (feasible but out of scope). Pregenerated random-job seed assets (`JobPregenAsset_*`, `PregenJobCollection_*`) live in addressables and were not searched. Exact per-day pick among eligible story jobs and the spawn trigger of the three `*_SHOWCASE_1` jobs were not traced in native code.
- Part ids in objective text map to in-game (obfuscated) names via `partmap.json`; names such as "Shean GeForce GTX 970 GAMER" are the game's own placeholders.
