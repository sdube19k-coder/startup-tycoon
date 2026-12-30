# Offline, industry and market checks

The [register](../REQUIREMENTS_TRACEABILITY.md) defines the scope of each status. Rebuild the README with `pwsh -File Tools/Update-Readme.ps1`. The script checks for 857 unique IDs across 34 sections. The audit includes headings, delivery instructions and repeated examples.

## Checks in Assets/Editor

| Suite | Results | Scope |
|---|---|---|
| AwayChecks | Active and offline simulation state matched for 430 minutes over 12 seeds, including 32 paid baskets. The tests covered time rollback, repeated calls, the cap, short sessions, deliveries, overnight rent, leave, missing staff, cash and stock. | The configurable default is eight simulated hours. Active jobs suspend away progress. |
| HospitalityChecks | Tested 32 seeds. Tables freed after 90 minutes, poor hygiene blocked seating and cleaning restored service. Two guests retained separate rates and settled once. The late route charged the original buyer and used fuel. | The hotel settles eligible stays together. Historical aggregate stays have no recoverable per-guest record. |
| SimulationTests | Each of ten industries earned revenue in at least five of eight seeded runs. Specialist output, time, leave and payroll checks passed. | One specialist per sector. This verifies operating loops, not production-level art or complete industry depth. |
| RivalChecks | Three firms shared five units without duplicating stock. The player negotiation skill did not affect their costs. Seeded expansion, hiring, quality investment, advertising, capital, share and accounting checks passed. | Home-market sales only. Competitors use simplified staffing and regional demand. |
| SimulationTests H | Recovered a temporary Windows file lock, a valid temporary save and a backup. Migrated a version 1 fixture. | Windows editor, disposable save. |

The Windows player passed its opening shift, square round trip and owned shop walkthrough. The README shows Windows captures at 504 × 896. The hotel sample shows two $35 bookings. The subsequent away report shows $70 in hotel sales and $36 in costs.

These checks do not verify the S25 Ultra, production character likeness, natural animation or every remaining gameplay requirement. See [open issues](../KNOWN_ISSUES.md).

Both Unity builds completed. APK signature verification passed with v2. The Win64 and Android editor reports agreed on all 32 scenario rows excluding elapsed time. The three restart sessions matched 151 initial journal entries and 160 after four offline hours, without duplication. See [package hashes](checksums.txt).

The README was checked against the register for exact ID, requirement and status agreement, then fetched from the public repository without credentials. It contains 857 rows in 34 sections. Of 270 verified rows, eleven concern maintaining the project documents. There are 573 partial and 14 blocked rows.
