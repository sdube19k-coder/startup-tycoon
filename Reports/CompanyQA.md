# Companies, work shifts and finance

## Tested scenarios

| Fixture | Expected and observed in the Unity editor |
|---|---|
| Ownership | An acquired business is registered. After joining a group a shop and HQ incur $18 combined daily costs. Releasing the shop preserves those costs. A later day adds only the $12 headquarters charge. The saved register and group costs survive reload. |
| Financing | A $25 draw and repayment leave net worth unchanged. Outstanding debt blocks closure. A funded site also settles at maturity. |
| Internal supply | A settled coffee lot moves from trading into an empty branch shelf. The branch pays its recorded cost. Consolidated cash is unchanged. |
| Ten sectors | Each hired worker completes at least one task during six simulated hours. Paid leave stops output. Each site posts a separate wage. The property fixture buys a unit and adds $100 of operating funds before hiring. |
| Markets | Share and bond purchases preserve book net worth. A higher rate reduces the early bond bid. Selling the final share clears cost basis. The bond pays the configured coupon at maturity. |
| Permits and tax | Expired café operations are blocked until renewal. A staffed retailer pays positive sales tax over 30 days. |
| Long run | Four seeds, two pricing policies and four checkpoints yield 32 rows per target. See [Windows](windows.csv) and [Android target editor](economy.csv). |

## Limits and migration

Journal entries retain the controlling account at posting. Prior v2 saves have no historical control dates. Migration uses the owner at load for older entries and records that assumption as an opening balance. Existing industry sites receive their first permit on initialization. The save tests use fixtures. Archived saves from physical devices remain untested.

The specialist runs eligible tasks on the hourly clock. Tasks can fail or lose a buyer. Assignment does not spawn an additional physical character. Current sites share wallet-based affordability checks in parts of the economy. Cash isolation suppresses automatic transfers. It does not provide a separate insolvency process. The issuer and the city bond are fictional.

Tests run in the editor for both build targets. The Windows player uses scripted display navigation. No Android hardware, touch, battery, thermal or prolonged frame-time result is implied.
