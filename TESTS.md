# Simulation build tests

See [test assertions, migration, profiling and visual review](Reports/SimulationQA.md). All 32 non-timing rows agreed between Windows and Android editor runs. Local logs are in Build/Sim. The device gate is blocked. Run BuildTown.Test, then each build separately and use -townTest -townClip with the Windows player and an existing Build/Sim/Frames directory.

## Previous build records

# Verification

Unity 6000.3.31f1 on Windows. The project began in an empty directory.

BuildTown.Test passed four shifts, duplicate wage prevention, lease and stock costs, inventory caps, repayment and upgrade checks.

Windows -townTest reached each station and completed pickup, stocking, checkout and payday. The log reported cash 150, day 2, phase 0. Dialogue choices were called directly. This bypasses saves and does not check manual button taps. Build/Plaza.png and Build/Shift0.png through Shift4.png came from the Windows game window. Hidden windows skipped rendering.

Android APK compiled. Device installation, touch, profiling, save restoration, storage failures and long sessions remain untested. Build/Test is a diagnostic copy only. Use Build/Windows for play.

## 3D phase

The final Windows player completed the scripted first shift in a rendered 504 x 896 window. The shift assertion passed with cash 150, day 2 and phase 0. The economy suite passed in both build targets. Movement uses a distance-driven procedural gait with two-link leg bending. Visual checks covered the plaza, walking, stocking and conversation views. The test directly invokes dialogue actions. It does not measure foot sliding or check manual input.

The 3D screenshot set is in Build/3D. Plaza and Walking show the street. Shift0, Shift3 and Shift4 cover employer, checkout and payday. Handling1 and Handling2 show the reach animation. Meet5 through Meet9 are staged conversation checks for the other roles. No Android hardware tests were run.

## Studio visual update

Windows and Android builds succeeded in Unity 6000.3.31f1. BuildTown.Test passed on both targets. The scripted Windows shift ended at 150 cash on day 2 in phase 0. The Windows archive contains 142 files matching the build folder count. Android apksigner verified the v2 signature. Android hardware performance, shadows and input remain untested.

The silent Street.mp4 clip was encoded from 120 consecutive Unity frames and decoded successfully at 24 fps over five seconds. Windows screenshots and video are in Build/Studio. The walkthrough uses scripted movement and actions without save writes. Visual review found improvements in face alignment, clothing clarity and shadows. Hair, shoulder seams, glasses during blinks and background texture resolution still differ from the concept art. Expressions use timed animation rather than voice tracks.

## Market Quarter verification

The Windows standalone test checked bind pose counts, bone indices and normalized weights for the founder and all seven active NPC designs. Each instance passed with 19 to 28 skinned sections and at least 3,239 blended vertices. The first shift ended on day 2 with 150 cash and phase 0. Automatic routing reached Fountain Square and returned to the bank. A second capture confirmed the foreground tree and bollard no longer obstruct the plaza and fountain.

Build/Quarter/FirstShift.mp4 decoded to 380 frames at 24 fps. The Windows archive contains 142 files matching the source folder count. The automated walkthrough bypasses save writes and invokes dialogue actions directly. Manual controls, unusual route choices, every outfit pose, sustained frame rate and Android hardware remain unverified.

Current expansion coverage and limits are in [Expansion QA](Reports/ExpansionQA.md). Hardware remains untested.
See [interior QA](Reports/InteriorsQA.md) for the funded café player run, the fourteen-day customer fixture and the new office, depot, banking and save checks. The original Windows shift, square crossing and owned shop regressions passed again.

## Workplace layouts and routines

SimulationTests checks all 75 approaches and 375 ordered station pairs. VenueTests checks a seated customer and sale. See [capture instructions](Reports/InteriorsQA.md).

## Stock planning and client calls

SimulationTests covers planner restoration, checkout and refusal, appointment collisions, a missed call during offline progression, cancellation and demand history. [Test details](Reports/PlanningQA.md).

## Company operations and markets

Company fixtures check ownership changes, transfers, principal, maturity, site closure guards, payroll, leave, inventory cost basis, license renewal, tax and securities. See [results](Reports/CompanyQA.md).

## Competition, shifts and recovery

SimulationTests checks rival totals, persistence, failure, restructuring, personal guarantees and employment after bankruptcy. VenueTests waits for a new customer, a waiting shopper and the hired employee. See [results](Reports/MarketQA.md).

## Retail and studio update

See [acceptance checks](Reports/AcceptanceQA.md) for Verification, BusinessDay, StudioChecks and the three independent RestartChecks editor sessions.

## Shipments, reviews and marketing

DeskChecks and CampaignChecks run with SimulationTests. RestartChecks now includes live cargo and marketing. See [market QA](Reports/MarketQA.md).

## Client records and pipeline

ClientChecks, StudioChecks and RestartChecks cover client records and recovery. See [test evidence](Reports/ClientQA.md).

## Offline and store operations

AwayChecks, HospitalityChecks and RivalChecks run with SimulationTests. See [verification limits](Reports/OperationsQA.md).

## Finance and personal life

BankChecks, ProgressionChecks and LifeChecks run as part of SimulationTests. See [test fixtures](Reports/FinanceLifeQA.md).
