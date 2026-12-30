# Personal finances, careers and business performance

The [register](../REQUIREMENTS_TRACEABILITY.md) records the scope of each result. The latest review moved 90 rows from partial to verified. Those include both new functionality and previously implemented behaviour with test evidence. Rows include headings and repeated instructions. Counts do not estimate game completion.

## Reproduction

Use Unity 6000.3.31f1. Run BuildTown.Test in the editor or use the [build commands](../README.md#build-and-run), which execute SimulationTests before packaging. The editor redirects persistence fixtures away from player data. To reproduce the screenshots run the Windows executable with `-townTest -screen-width 504 -screen-height 896 -screen-fullscreen 0`. This uses seeded gameplay and suppresses player saves.

| Suite | Observed behaviour | Limits |
|---|---|---|
| BankChecks | Moving $25 into savings reduced available cash without changing net worth. Repeated withdrawal did not create money. Company transfers preserved equity totals and did not increase sales. A $250 loan at 7% charged $18 after rounding. Payment, default, score changes and restructuring were checked. | Fictional whole-dollar currency. Savings pay no interest. Ordinary accounts can share funds unless isolated. The retail credit line uses equipment collateral. |
| BankChecks | A 30-day close assessed personal income and property tax. Late filing increased the balance. A second filing did not collect twice. Studio advances and refunds affected operating cash without creating sales. Forty seeded share trades included gains and losses. | Historical saves cannot reconstruct itemized tax returns from before the update. This check does not separately prove every corporate tax calculation. |
| ProgressionChecks | All ten training actions raised their intended skill and charged $10. Four advanced careers enforced hours and skill gates, rewarded correct work, raised pay after four successful shifts and withheld experience after errors. | The other five job fixtures use the gameplay API. Three start at task completion. Whole-device touch workflows remain open. |
| ProgressionChecks | Internal point-of-sale work cost $18 and added two visitors to capacity. A franchise opened. A ten-month depreciation parameter reduced a $200 asset to $180 at first close. A $120 sales fixture with $60 goods cost and $40 other operating costs broke even at $80. | Depreciation uses remaining book value. Break-even assumes a constant gross margin and fixed other operating costs. No estimate appears when gross profit is zero or negative. |
| LifeChecks | Clothing charged once, renting raised daily costs, buying ended rent, and fitness, recreation, sleep and hunger affected work. A five-hour night lowered work quality compared with full rest. | Clothing changes jacket colors on the existing Unity character. Character likeness, new Blender model approval, broader wardrobe and animation review are still open. |
| SimulationTests | Existing scenarios cover deposits, bonds, funds, site loans, employee departures, supplier payments, ownership changes, trading-to-retail stock transfer, liquidation, returning to employment after bankruptcy and a 15-account year. | Controlled fixtures. Coverage is limited to their assertions. |

## Player review

The Windows shift, round trip and shop walkthrough passed. The [wardrobe](../docs/simulation/Wardrobe.png) shows a preview before purchase. The [performance example](../docs/simulation/Performance.png) is a deliberately low-price retail strategy. Its $385 in sales and $582 in goods cost produce a $197 gross loss. More sales at that margin cannot cover the remaining costs. The displayed return divides period profit by cumulative purchases of fixed assets.

Review [Windows results](windows.csv), [Android target editor results](economy.csv) and [checksums](checksums.txt). Physical Galaxy S25 Ultra testing remains blocked while ADB lists no device.

Both Unity target builds passed. The Windows ZIP contained the executable, UnityPlayer and game assembly. The APK passed signature scheme v2 verification. All 32 editor scenario rows matched across build targets excluding timing. In three Unity editor processes the restart fixture progressed from 153 to 162 journal entries after four simulated offline hours. The serialized states matched, including savings, jacket selection and the sleep plan. A repeat open produced no duplicate activity.
