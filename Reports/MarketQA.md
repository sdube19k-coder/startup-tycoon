# Competition, recovery and staffing

## What the fixtures check

- Retail rivals track quantities and book values by product. Checks sum both after simulated days. The failure fixture removes cash and staff, then checks closure. The persistence fixture reloads accounts after a trading day. Earlier saves distribute aggregate inventory across the five products on first load.
- A missed site payment can be restructured for 14 days. The fixture goes overdue again, liquidates the site, checks that debt and site cash clear, reconciles net worth to liquidation losses and then completes a paid shift. A guarantee transfers unpaid principal to the owner. Bankruptcy cannot remove a liability for free.
- The staffing fixture checks a daily bonus cap and resignation after poor morale and fatigue. The café walkthrough serves a guest, hires the cook and waits for a new front customer and a second person in line. Staff movement does not generate additional revenue.
- The Windows capture uses 874 frames at 24 fps. [Café team](../docs/venues/CafeTeam.png) shows the worker in teal, Meera and two visitors. The active character models are procedural. Adjacent actors can still overlap and a specialist may inspect an idle station while waiting for the next simulation hour.

## Retail results after 365 days

| Seed | Match profit | Rival sales | Indexed profit | Rival sales |
|---|---:|---:|---:|---:|
| 7 | $5,970 | 97 | −$7,472 | 1,713 |
| 73 | $2,975 | 809 | −$8,577 | 1,865 |
| 741 | $10,015 | 179 | −$3,775 | 1,527 |
| 1019 | $9,142 | 189 | −$2,094 | 1,361 |

The [Windows](windows.csv) and [Android target](economy.csv) editor simulations matched across 32 non-timing checkpoints. Both scenarios use automatic ordering and can work for wages to replenish cash. Personal wages do not count as retail profit. The outcomes show a strong strategy bias. More diverse pricing and competitor survival tests are needed.

The competition share is based on orders at the original shop and three rivals. It excludes additional branches. Bankruptcy is limited to site accounts. It does not implement multiple creditor classes or personal debt discharge. Physical Android tests remain outstanding.
