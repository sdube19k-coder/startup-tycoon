# Startup Tycoon

Start with $100 in Market Quarter. Earn a wage at SuperMart, then decide how much cash to keep for stock, payroll and living costs. You can run a shop, take software projects and trade wholesale goods at the same time.

## Following a sale

Open **CRM → Customer directory → Sales pipeline** to filter open deals, unpaid invoices, repeat buyers, complaints or due calls. Select a client for contract history, referrals and follow-up actions. Weighted sales are estimates. Invoiced balances appear separately.

| Sales pipeline | Client profile |
|---|---|
| ![Pipeline](docs/simulation/Operations85.png) | ![Profile](docs/simulation/Operations86.png) |

[CRM test results and limitations](Reports/ClientQA.md)

## Shipments, people and advertising

In **Wholesale**, open **Shipment ledger** to compare the next sale with its freight-inclusive cost and accumulated storage. The screenshot shows why a $33 sale loses $6 on a $37 shipment after two nights in storage.

In **Recruitment**, select a filled role and choose **Review**. In **Local outreach**, open **Campaigns & results** to choose an audience and track buyers. The example campaign spent $80 and reached three leads. None has purchased yet.

| Shipment ledger | Employee review | Campaign results |
|---|---|---|
| ![Shipment ledger](docs/simulation/Operations82.png) | ![Review](docs/simulation/Operations83.png) | ![Results](docs/simulation/Operations84.png) |

[Current test report and limits](Reports/MarketQA.md) · [Requirement register](REQUIREMENTS_TRACEABILITY.md)

## Running the shop and studio

Open **Operations → Supply → Purchase orders** to choose a product, vendor, reorder point and quantity. Compare cash and credit before placing the order. Use **Bills** to settle invoices. Open **Finance → Statements** to see why profit and cash changed by different amounts.

Open **Software → Project planning** to find clients, set scope, choose payment terms and review work. Deliver a project to unlock **Subscription app**. Hosting consumes cash even when nobody subscribes.

| Purchase orders | Supplier invoices | Financial statements |
|---|---|---|
| ![Orders](docs/simulation/Operations77.png) | ![Bills](docs/simulation/Operations79.png) | ![Statements](docs/simulation/Operations78.png) |

| Project planning | Subscription business |
|---|---|
| ![Planning](docs/simulation/Operations80.png) | ![Subscription](docs/simulation/Operations81.png) |

These Windows player captures show a seeded test business. See [acceptance checks](Reports/AcceptanceQA.md) and the [full register](REQUIREMENTS_TRACEABILITY.md). Open [the V5 comparison](P0/V5/Review.html) locally to compare the supplied artwork with both Blender iterations. Unity still uses the previous cast.

| City | Finance | Transactions |
|---|---|---|
| ![Market Quarter](docs/simulation/Plaza.png) | ![Accounts](docs/simulation/Operations52.png) | ![Journal](docs/simulation/Operations57.png) |

## Staff, competition and recovery

| Café service | Local competitors | Site recovery |
|---|---|---|
| ![Cook and two guests](docs/venues/CafeTeam.png) | ![Rival orders and results](docs/simulation/Operations54.png) | ![Recovery options](docs/simulation/Operations76.png) |

Hire a specialist, then visit during their scheduled hours to see them walk between stations. The second guest waits while the first is served. Use **Operations → Competition** to compare retail orders, stock, advertising and cash. A distressed site shows **Review insolvency options** under **Site accounts**. Read the estimated personal exposure before confirming closure.

See [market and recovery results](Reports/MarketQA.md) for the 365-day pricing tests and feature limits.

## Hire a specialist and finance a site

Open **Business → Other industries**, choose an operating company and select **Site staff**. A café cook uses operating funds to buy ingredients and prepare meals. The cook can attempt sales during service hours, and payroll continues on quiet days. Use **Accounts** to add capital, review debt or renew a license.

| Café specialist | Branch finance | Investments |
|---|---|---|
| ![Staff shift](docs/simulation/Operations74.png) | ![Site accounts](docs/simulation/Operations73.png) | ![Securities](docs/simulation/Operations75.png) |

**Operations → Credit & tax → Securities** opens the fictional share and bond market. **Group office → Site accounts** shows credit, transfers and the latest ownership change. See [company test results](Reports/CompanyQA.md).

## Plan sales and book clients

Open **Phone → Operations → Marketing** and choose **Stock planner** or **Calendar**.

| Plan tomorrow’s stock | Manage client calls |
|---|---|
| ![Retail stock and purchase estimate](docs/simulation/Operations71.png) | ![Client bookings and rewards](docs/simulation/Operations72.png) |

The stock planner estimates the cost of filling tomorrow’s shortages. Toggle bundles to offer a second shelf item at a $2 discount. Enable rewards to give customers up to $3 off after three qualifying orders. Both discounts can apply to one basket, so check the margin before turning them on.

Use the arrows to select a client, choose an hour and book a call. Return during the selected hour to talk. Calls take 30 game minutes. A missed call reduces satisfaction. See the [planner test report](Reports/PlanningQA.md) for tested cases and limitations.

## Walk into a workplace

Tap **Places** at the lower left and choose a destination. Sushil walks there and enters. **Enter** also appears near a workplace on the street. Tap a station to walk up to it and confirm the action. Keyboard players can move with WASD, select a nearby station with E and leave with Escape.

| Café service | Meet Meera | Repair shop |
|---|---|---|
| ![Customer at a table](docs/venues/Dining.png) | ![Counter interaction](docs/venues/Station4.png) | ![Garage](docs/venues/Venue8.png) |

Each location has its own station layout. Tap the floor to walk around fixtures or tap a label to approach the correct working side. Watch the visitor before serving them. Bank clients go to reception, while shoppers inspect goods and guests look for a table.

Try the café after 09:00. Meet Meera to open the business if needed. Buy four portions, cook a pair and wait for the guest to reach reception. Tap **Seat a guest**. A successful sale consumes one meal. Clean regularly and plan around the closing time. Food expires at night.

There are 15 new workplaces, including a [studio](docs/venues/Host11.png), [fitness centre](docs/venues/Host7.png), [depot](docs/venues/Venue12.png) and [bank](docs/venues/Venue13.png). At the depot use **Next item** to switch commodities. At a branch use **Next site**. See [workplace test coverage and visual review](Reports/InteriorsQA.md) for limits. The local café recording is Build/Sim/Interiors.mp4.

## Explore all 15 workplaces

These screenshots come from the Windows player in portrait mode. Open any image for the full view. The [walkthrough report](Reports/InteriorsQA.md) covers the café sale, navigation checks and outstanding device tests.

<details>
<summary>View the workplace gallery</summary>

| Café | Logistics | Property |
|---|---|---|
| ![Café](docs/venues/Venue1.png) | ![Logistics](docs/venues/Venue2.png) | ![Property](docs/venues/Venue3.png) |

| Factory | Construction | Fashion |
|---|---|---|
| ![Factory](docs/venues/Venue4.png) | ![Construction](docs/venues/Venue5.png) | ![Fashion](docs/venues/Venue6.png) |

| Fitness | Garage | Technology |
|---|---|---|
| ![Fitness](docs/venues/Venue7.png) | ![Garage](docs/venues/Venue8.png) | ![Technology](docs/venues/Venue9.png) |

| Hotel | Software studio | Trading depot |
|---|---|---|
| ![Hotel](docs/venues/Venue10.png) | ![Software studio](docs/venues/Venue11.png) | ![Trading depot](docs/venues/Venue12.png) |

| Bank | Retail branch | Head office |
|---|---|---|
| ![Bank](docs/venues/Venue13.png) | ![Retail branch](docs/venues/Venue14.png) | ![Head office](docs/venues/Venue15.png) |

</details>

## Expansion build

| Branch management | Wholesale offers | Café operations |
|---|---|---|
| ![Riverside](docs/simulation/Operations59.png) | ![Wholesale](docs/simulation/Operations61.png) | ![Café](docs/simulation/Operations68.png) |

- Phone → Operations → Branches opens three regions. Choose a franchise for additional reputation and a 10% royalty rounded up. A manager needs local operating cash.
- Business → Other industries opens ten sector workflows. Group office becomes useful after two sites are active. New sites share the journal and daily clock.
- Studio rows switch between concurrent briefs. CRM customer rows open a transaction history and contact controls. Trading → Buyer orders shows prices, suppliers and deadlines.
- Operations → Workforce includes interviews and promotion reviews. Credit & tax handles instalments and personal filing. Personal life includes housing, recreation and transportation.
- Find work → Career record opens four additional assignments.

See [expansion tests](Reports/ExpansionQA.md), [remaining work](KNOWN_ISSUES.md), [Sushil review](P0/V4/Sushil-review.png) and [Shyamlal review](P0/V4/Shyamlal-review.png). These Blender candidates have not replaced the Unity cast.

## Play the simulation build

Extract Build/Sim/StartupTycoon-Windows.zip and run Startup Tycoon.exe beside its data folder. Build/Sim/StartupTycoon.apk is the separate Android test package. Binaries and the Walkthrough.mp4 capture are local build outputs.

Use Go to task for the opening shift. Open Phone → Operations to inspect finances, hire staff, order stock and see competitor pricing. Phone → Startups opens the venture options. On the shop price screen try adjusting with inflation and matching the rival. Review costs after 22:00. An invoice can raise profit before it raises cash.

Use Unity 6000.3.31f1 and the Town menu for Windows or Android. BuildTown.Test runs the isolated editor checks. See [architecture](BUSINESS_ARCHITECTURE.md), [accounting](ECONOMY_DESIGN.md), [balance results](GAME_BALANCE.md), [test scope](Reports/SimulationQA.md) and [limitations](KNOWN_ISSUES.md).

## Historical first-week build

The following guide and screenshots describe the previous version. Its prices, paths, controls and timing may differ.



Run a grocery shop, build software for local clients or trade wholesale goods in a small 3D city. Start with $100, pick up work around Market Quarter and decide where to invest your first profits. The game runs locally in portrait orientation. All money, quotes and returns are fictional.

| Market Quarter | Working a café shift | Serving customers |
| --- | --- | --- |
| ![Market Quarter from above](docs/screenshots/RetailStart.png) | ![Making a long black](docs/screenshots/Cafe.png) | ![Inside the player shop](docs/screenshots/Store.png) |

These screenshots are actual Samsung Galaxy S25 Ultra captures from the retail build. The current source adds software, wholesale trading, CRM and investments. Those screens have not yet been verified on the phone.

## Play the first week

1. Leave home. Tap **Phone → Startups & CRM** to choose a business or **Phone → Find work** for paid jobs.
2. Tap the gold objective to walk automatically. You can also tap a destination or steer with the joystick. On desktop, use WASD, Shift to run, E or Space to interact and Escape to open or close the menu.
3. Earn 10 business points and $40 combined operating profit by the end of day seven. Each retail item earns one point, a completed project earns five and a sold trade lot earns two. Jobs fund the business but do not count as operating profit.
4. Check the daily report. If you miss the target, you can keep operating to recover.

| Business | Launch cost | What you manage |
| --- | ---: | --- |
| Grocery shop | $200 | Buy five types of stock from Arjun, place goods on shelves, set prices, hire staff and serve customers. |
| Software studio | $80 | Sign a web, booking or CRM project. Pay development costs each workday and collect the fee on delivery. |
| Trading desk | $50 | Buy tea, cotton and copper lots at simulated daily prices. Sell for the bid price or hold stock for a later day. |

The three businesses can run in the same save. Software and trading are managed through the phone. The shop has a walkable interior. When a shop is leased, its overhead continues on days spent doing other work.

## Jobs

| Job | Task | Gross pay |
| --- | --- | ---: |
| Shop assistant | Receive stock, fill a shelf, check out a customer | $50 |
| Courier | Deliver a parcel from Meera to Arjun | $45–55 |
| Barista | Follow three drink recipes | $60 |
| Bank auditor | Reconcile opening balances, deposits and withdrawals | $65 |
| Property agent | Match listings to area and budget requirements | $75 |

Mistakes in the last three jobs cost $5 each, capped at $30 per contract.

| Jobs board | Bank reconciliation | Property listings |
| --- | --- | --- |
| ![Five available roles](docs/screenshots/Jobs.png) | ![Balance check](docs/screenshots/Bank.png) | ![Property choices](docs/screenshots/Property.png) |

## Why a shop can lose money

Buying inventory reduces cash. Unsold products stay on the shelf or in storage. Each customer asks for one product and has a spending limit. An empty bay or excessive price loses the sale. The cost of a unit enters the income statement only when that unit sells.

**Operating profit = revenue − cost of goods sold − rent − utilities − wages**

In the phone test the owner bought ten items for $100. All six customers left on day 13 because nothing was displayed. After stocking the shelves, the owner sold six products on day 14. The $104 revenue covered $58 of goods and $6 overhead, leaving $40 profit and four units in inventory.

| Shelf plan | Day 13 · $6 loss | Day 14 · $40 profit |
| --- | --- | --- |
| ![Shelf inventory](docs/screenshots/Filled.png) | ![No sales](docs/screenshots/Loss.png) | ![Six successful sales](docs/screenshots/Profit.png) |

See the [retail guide](docs/Retail.md) and [device captures](docs/screenshots).

## CRM, growth and investments

- **Customers** tracks orders, spend and last purchase for ten accounts. A $5 follow-up raises a retail customer's budget by $4 or a studio lead's unsigned project fee by $15 for three days.
- **Growth** shows seven closing days of buyer counts, revenue and operating profit. After six days it compares the latest three days with the previous three. History starts with the first close on the new build.
- **Investments** offers a three-day $100 deposit returning $108, $90 studio tools that reduce development time and costs, and trading inventory subject to price changes. Setup costs and principal transfers affect cash separately from operating results.

## Build and run

Install Unity **6000.3.31f1** with Windows Build Support and Android Build Support including SDK, NDK and OpenJDK. Open the repository root in Unity Hub. Open `Assets/Neighborhood.unity` and press Play. The scene is assembled at runtime.

Use **Town → Windows** or **Town → Android**. The editor script uses the committed scene and runs simulation tests before packaging. Build outputs are in `Build/StudioWeek/`. For a command-line build, run from the repository root with the editor closed.

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.3.31f1\Editor\Unity.exe'
& $unity -batchmode -quit -projectPath "$PWD" -buildTarget Android -executeMethod BuildTown.Android -logFile "$PWD/android.log"
& $unity -batchmode -quit -projectPath "$PWD" -buildTarget Win64 -executeMethod BuildTown.Windows -logFile "$PWD/windows.log"
```

Use the actual Unity executable path on your machine. Android uses `com.townstudio.startuptycoon.weektest`. Update with the same signing key and `adb install -r Build/StudioWeek/StartupTycoon.apk` to retain local saves. Saves use Unity's persistent data folder with a checksum and backup. There is no cloud sync.

## Source map

| Area | Files |
| --- | --- |
| Economy and persistence | [RunState](Assets/RunState.cs), [Week](Assets/Week.cs), [Ventures](Assets/Ventures.cs) |
| Jobs, reports and CRM | [Contracts](Assets/Contracts.cs), [LedgerUI](Assets/LedgerUI.cs), [Portfolio](Assets/Portfolio.cs), [Phone](Assets/Phone.cs) |
| City and controls | [Town](Assets/Town.cs), [TownWorld](Assets/TownWorld.cs), [District](Assets/District.cs), [Stockroom](Assets/Stockroom.cs) |
| Build tests | [BuildTown](Assets/Editor/BuildTown.cs) |
| Artwork | [Source boards](SourceArt), [asset notes](ASSETS.md), [Blender V3 models and scripts](P0/V3) |

The Blender models are review assets. The Unity game still uses the runtime character rigs. Blender scripts contain local E-drive paths that need changing on another machine. [Design brief](GDD.md), [earlier audit](Market-Quarter-Audit.html), TASKS.md and TESTS.md describe design goals and earlier milestones, not current acceptance results.
