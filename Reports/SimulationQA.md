# Simulation checkpoint QA

Unity 6000.3.31f1. Run BuildTown.Test for isolated Editor assertions. Both BuildTown.Windows and BuildTown.Android run these first. The latter also compiles IL2CPP. Editor assertions are common to both builds. The output CSV records elapsed time separately from the deterministic data.

| Test | Passed assertions | Coverage still needed |
|---|---|---|
| A | $100 to $150 by 11:00, second wage and lease, skill credit | Full career |
| B | Unshelved goods remain, excessive prices divert demand, low prices allow losses with staff | Branches |
| C | Counteroffer, development, receivable, collection and support | Concurrent contracts and defaults |
| D | Shipment starts undelivered. Across 60 seeds trading has both signs | Supplier negotiation |
| E | All three ventures coexist with two employees and balanced books | Independent managers |
| F | Borrow, lease, enter negative cash, recover through work | Formal insolvency |
| G | Changing only rival markup changes 25 of 40 first shopper outcomes | Other industries |
| H | Save, five hours away, reload, repeated timestamp, rollback, portfolio restore, recovery files and v1 import | Process kill and real legacy files |
| I | Eight 365-day runs with daily balance and quantity checks, 32 checkpoints | Further economic tuning |
| Supply | Delayed case, arrival, liquidation | Multiple suppliers |
| Campaign and HR | Repeat campaign blocked, leave suppresses work, dismissal clears staff | Attribution and career paths |
| Bank | Double deposit rejected, fund cannot redeem twice, term pays at 30th close | Multi-year portfolio |

**J is blocked.** ADB returned an empty device list. Install the isolated simulationtest package only on the authorized S25 Ultra. Run 30 minutes covering touch, five jobs, sales and losses, all three ventures, save, background and offline resume. Record FPS, memory, thermal status and battery before and after.

## Windows player and visual audit

The -townTest -townClip run uses a disposable state, automatic travel and some direct actions and repositioning. It verifies the shift payment, crossing and return, shelf access, checkout and balance. The clip covers the opening job. It does not demonstrate all later screens. See [plaza](../docs/simulation/Plaza.png), [checkout](../docs/simulation/Queue.png), [ledger](../docs/simulation/Report.png), [finance](../docs/simulation/Operations52.png) and [journal](../docs/simulation/Operations57.png).

The 504 × 896 plaza has a readable objective, overhead camera, red jacket, striped storefronts and prominent touch targets. The cropped shop sign, simplified foliage, faces and fabrics differ from the reference. The ledger separates posted results from future costs. The journal needed shorter transfer labels. No character approval is implied.

## Save migration report

RunState.Load checks temporary, primary and backup v2 files before consulting town-v1.json and its backup. The legacy fixture had day 4, $137, eight units and a lease. The test checks version, cash, quantity, lease and accounting. Bootstrapping reconstructs stock basis and opening equity. It cannot recover earlier transactions. The portfolio fixture verifies three ownership flags, cash, team count and journal length. A broken primary was tested with a valid temporary file and then a backup. No user save was used. Checksum validation detects accidental corruption. It does not establish authenticity.

## Profiling

[Timed run](profile.csv) recorded 54–62 ms per 365 simulated days including daily assertions and checkpoint writes in the editor. The initial Windows capture process sampled 587,030,528 bytes resident and 594,419,712 bytes peak so far. This includes frame capture. Frame pacing is forced to 24 fps for recording. These measurements do not establish real-time frame rates, device budgets or steady-state allocations. [Windows rerun](windows.csv) and [Android pre-build rerun](economy.csv) keep timing alongside economic outcomes.
