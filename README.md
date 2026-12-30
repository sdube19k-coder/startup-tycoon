# Startup Tycoon

Start with $100 in Market Quarter. Earn a wage at SuperMart, then decide how much cash to keep for stock, payroll and living costs. You can run a shop, take software projects and trade wholesale goods at the same time.

**Development build** · [All master prompt requirements and statuses](#master-prompt-status) · [Build and run](#build-and-run) · [Screenshots](#banking-performance-and-personal-life)

## Banking, performance and personal life

Open **Operations → Credit & tax → City Bank** to move money between checking, savings and companies. Set a monthly savings amount or inspect past tax filings. The bank skips automatic savings when available cash cannot cover the transfer, personal debt, tax and daily living costs.

Open **Operations → Finance → Statements → Performance** to see operating profit, payroll, asset purchases and break-even sales. In the example below, a low-price strategy lost $197 before operating costs. The dash means no amount of additional sales at that margin can cover the costs.

Open **Operations → Personal life** to preview a jacket on Sushil, rent a studio or plan a night of freelance work. The shorter sleep schedule trades next-day performance for cash.

| City Bank | Tax history | Performance |
|---|---|---|
| ![Bank](docs/simulation/Operations90.png) | ![Tax](docs/simulation/Operations91.png) | ![Performance](docs/simulation/Performance.png) |

| Wardrobe preview | Sleep and housing |
|---|---|
| ![Wardrobe](docs/simulation/Wardrobe.png) | ![Sleep](docs/simulation/RestPlan.png) |

[Finance, careers and life verification](Reports/FinanceLifeQA.md) · [Full audit](#master-prompt-status)

## Running the city while away

Open **Operations → Competition → Compare stores** to compare each rival’s prices, stock, ad spending and share of home-market orders. Open a café or hotel under **Other industries** to manage tables or track individual bookings. The return report breaks down sales, costs and cash movement by account.

| Competing shop | Dining room | Guest register | Offline report |
|---|---|---|---|
| ![Store comparison](docs/simulation/Rivals.png) | ![Table turnover](docs/simulation/Dining.png) | ![Guest stays](docs/simulation/Stays.png) | ![Away summary](docs/simulation/Away.png) |

[Operating rules and verification limits](Reports/OperationsQA.md)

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

Use **Town → Windows** or **Town → Android**. The editor script uses the committed scene and runs simulation tests before packaging. Build outputs are in `Build/Sim/`. For a command-line build, run from the repository root with the editor closed.

```powershell
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.3.31f1\Editor\Unity.exe'
& $unity -batchmode -quit -projectPath "$PWD" -buildTarget Android -executeMethod BuildTown.Android -logFile "$PWD/android.log"
& $unity -batchmode -quit -projectPath "$PWD" -buildTarget Win64 -executeMethod BuildTown.Windows -logFile "$PWD/windows.log"
```

Use the actual Unity executable path on your machine. Android uses `com.townstudio.startuptycoon.simulationtest`. Update with the same signing key and `adb install -r Build/Sim/StartupTycoon.apk` to retain local saves. Saves use Unity's persistent data folder with a checksum and backup. There is no cloud sync.

## Source map

| Area | Files |
| --- | --- |
| Economy and persistence | [RunState](Assets/RunState.cs), [Week](Assets/Week.cs), [Ventures](Assets/Ventures.cs) |
| Jobs, reports and CRM | [Contracts](Assets/Contracts.cs), [LedgerUI](Assets/LedgerUI.cs), [Portfolio](Assets/Portfolio.cs), [Phone](Assets/Phone.cs) |
| City and controls | [Town](Assets/Town.cs), [TownWorld](Assets/TownWorld.cs), [District](Assets/District.cs), [Stockroom](Assets/Stockroom.cs) |
| Build tests | [BuildTown](Assets/Editor/BuildTown.cs) |
| Artwork | [Source boards](SourceArt), [asset notes](ASSETS.md), [Blender V5 models and scripts](P0/V5) |

The Blender models are review assets. The Unity game still uses the runtime character rigs. Blender scripts contain local E-drive paths that need changing on another machine. [Design brief](GDD.md), [earlier audit](Market-Quarter-Audit.html), TASKS.md and TESTS.md describe design goals and earlier milestones, not current acceptance results.

<!-- MASTER-STATUS -->
## Master prompt status

This list includes every numbered audit entry, including headings, examples and repeated instructions. Counts describe audit rows. They do not measure the percentage of the game finished.

| Status | Rows | Meaning |
|---|---:|---|
| Verified | 360 | Passed the checks described in the register. |
| Partial | 483 | Some work or verification remains. |
| Blocked | 14 | Requires device access or character review. |

[Evidence, source files and limitations for each row](REQUIREMENTS_TRACEABILITY.md) · [Build and run](#build-and-run)

Expand any section below. Run `pwsh -File Tools/Update-Readme.ps1` after editing the register.

<details>
<summary><strong>1. Primary objective</strong> (0 of 9 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 1.1 | Act as a senior Unity game developer, game economist, simulation architect, game designer, UI/UX engineer and QA engineer. | Partial |
| 1.2 | Continue developing our existing Startup Tycoon project located at: | Partial |
| 1.3 | `E:/Startup Tycoon` | Partial |
| 1.4 | Do not restart the project from scratch. | Partial |
| 1.5 | Our objective is to build a deep, realistic, immersive, offline-first, character-driven entrepreneurship and business simulation game for Android and Windows. | Partial |
| 1.6 | The game must not become a collection of disconnected business mini-games or a simple money-clicking simulator. | Partial |
| 1.7 | The player should experience the complete entrepreneurial journey: | Partial |
| 1.8 | **Unemployed → Employee → Freelancer → Self-employed → Small Business Owner → Entrepreneur → Multiple Business Owner → Corporate Founder → Business Tycoon.** | Partial |
| 1.9 | Every business decision should have meaningful financial, operational, competitive and personal consequences. | Partial |

</details>

<details>
<summary><strong>2. Audit the existing project before implementation</strong> (0 of 25 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 2.1 | Inspect the entire existing Unity project, original game design document, reference images, audit reports, Git history, source files, saved games and previous builds. | Partial |
| 2.2 | Pay particular attention to: | Partial |
| 2.3 | `Assets/Week.cs` | Partial |
| 2.4 | `Assets/Ventures.cs` | Partial |
| 2.5 | Existing RunState partial classes | Partial |
| 2.6 | Existing business and financial logic | Partial |
| 2.7 | Market-Quarter-Audit.html | Partial |
| 2.8 | TASKS.md | Partial |
| 2.9 | TESTS.md | Partial |
| 2.10 | ASSETS.md | Partial |
| 2.11 | README.md | Partial |
| 2.12 | Existing Windows and Android builds | Partial |
| 2.13 | Previous Blender character models and reference boards | Partial |
| 2.14 | The previous development session stopped because the workspace ran out of credits. Some business-related changes may not have been compiled or tested. | Partial |
| 2.15 | First establish the actual current state. | Partial |
| 2.16 | Classify every requirement as: | Partial |
| 2.17 | Implemented and verified | Partial |
| 2.18 | Implemented but unverified | Partial |
| 2.19 | Partially implemented | Partial |
| 2.20 | Missing | Partial |
| 2.21 | Incorrectly implemented | Partial |
| 2.22 | Blocked | Partial |
| 2.23 | Do not assume that a feature works merely because a source file exists. | Partial |
| 2.24 | Preserve existing working functionality and saved-game compatibility wherever possible. | Partial |
| 2.25 | Create a Git checkpoint before making major architectural changes. Do not overwrite unrelated user changes. | Partial |

</details>

<details>
<summary><strong>3. Correct the existing fundamental design problems</strong> (0 of 14 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 3.1 | The current implementation contains several oversimplified mechanics. | Partial |
| 3.2 | Investigate and correct the following: | Partial |
| 3.3 | 1. Fixed investment returns, such as investing $100 and automatically receiving $108 after two days. | Partial |
| 3.4 | 2. Predefined software contracts with limited negotiation and project complexity. | Partial |
| 3.5 | 3. CRM contacts linked to product categories rather than persistent individual customers. | Partial |
| 3.6 | 4. Business activities that automatically advance an entire day. | Partial |
| 3.7 | 5. Competitor pricing driven by simple day-based formulas. | Partial |
| 3.8 | 6. Customer demand generated without sufficient individual preferences or purchasing behaviour. | Partial |
| 3.9 | 7. Limited employee management. | Partial |
| 3.10 | 8. Inadequate accounting and cash-flow management. | Partial |
| 3.11 | 9. Insufficient interaction between different businesses. | Partial |
| 3.12 | 10. Progression based primarily on accumulating money rather than developing entrepreneurial capabilities. | Partial |
| 3.13 | Replace these shortcuts with interconnected simulation systems. | Partial |
| 3.14 | Do not remove existing functionality without implementing and testing its replacement. | Partial |

</details>

<details>
<summary><strong>4. Build a centralized economic simulation engine</strong> (0 of 39 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 4.1 | Create a shared economic engine that powers every business, NPC, supplier, customer, competitor and financial institution. | Partial |
| 4.2 | Use modular, testable C# architecture. | Partial |
| 4.3 | Suggested modules: | Partial |
| 4.4 | SimulationClock | Partial |
| 4.5 | EconomyManager | Partial |
| 4.6 | MarketManager | Partial |
| 4.7 | BusinessManager | Partial |
| 4.8 | CustomerManager | Partial |
| 4.9 | EmployeeManager | Partial |
| 4.10 | SupplierManager | Partial |
| 4.11 | CompetitorManager | Partial |
| 4.12 | FinanceManager | Partial |
| 4.13 | CRMManager | Partial |
| 4.14 | ContractManager | Partial |
| 4.15 | PropertyManager | Partial |
| 4.16 | ProgressionManager | Partial |
| 4.17 | SaveManager | Partial |
| 4.18 | EventManager | Partial |
| 4.19 | Adapt these names and responsibilities to the existing architecture rather than unnecessarily duplicating systems. | Partial |
| 4.20 | Separate simulation logic from Unity rendering, UI and input. | Partial |
| 4.21 | Use stable entity identifiers, persistent state, data-driven configurations and deterministic random seeds for reproducible testing. | Partial |
| 4.22 | Use ScriptableObjects or equivalent configuration assets for static definitions and separate serializable runtime state. | Partial |
| 4.23 | Simulate: | Partial |
| 4.24 | Supply and demand | Partial |
| 4.25 | Inflation | Partial |
| 4.26 | Consumer purchasing power | Partial |
| 4.27 | Employment conditions | Partial |
| 4.28 | Seasonal demand | Partial |
| 4.29 | Interest rates | Partial |
| 4.30 | Market sentiment | Partial |
| 4.31 | Supplier costs | Partial |
| 4.32 | Local population | Partial |
| 4.33 | Commercial activity | Partial |
| 4.34 | Industry growth | Partial |
| 4.35 | Economic slowdown | Partial |
| 4.36 | Recession and recovery | Partial |
| 4.37 | Economic conditions must influence actual business operations. | Partial |
| 4.38 | For example, inflation should increase supplier costs and living expenses. Customers may become more price-sensitive, employees may demand higher wages, and businesses may need to adjust prices. | Partial |
| 4.39 | Avoid purely cosmetic economic events. | Partial |

</details>

<details>
<summary><strong>5. Implement a realistic time management system</strong> (15 of 26 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 5.1 | Replace the current one-activity-per-day structure. | Verified |
| 5.2 | Introduce an in-game clock with: | Partial |
| 5.3 | Hours and minutes | Verified |
| 5.4 | Day and night | Partial |
| 5.5 | Weekdays and weekends | Partial |
| 5.6 | Monthly cycles | Partial |
| 5.7 | Business opening hours | Verified |
| 5.8 | Employee shifts | Verified |
| 5.9 | Delivery schedules | Verified |
| 5.10 | Appointment schedules | Verified |
| 5.11 | Project deadlines | Partial |
| 5.12 | Loan repayment dates | Partial |
| 5.13 | Rent and salary payment dates | Verified |
| 5.14 | Allow players to perform multiple activities during a single day. | Verified |
| 5.15 | For example: | Partial |
| 5.16 | 7 AM: Wake up and eat breakfast. | Verified |
| 5.17 | 8 AM: Purchase inventory. | Verified |
| 5.18 | 9 AM: Open the retail shop. | Verified |
| 5.19 | 11 AM: Attend a software client meeting. | Verified |
| 5.20 | 1 PM: Review employee performance. | Partial |
| 5.21 | 3 PM: Visit the bank. | Verified |
| 5.22 | 5 PM: Negotiate with a supplier. | Verified |
| 5.23 | 8 PM: Review company finances. | Verified |
| 5.24 | 10 PM: Return home and sleep. | Partial |
| 5.25 | Businesses should continue operating while the player is elsewhere if sufficient employees and resources are available. | Partial |
| 5.26 | Use a configurable time scale. Do not make gameplay unnecessarily slow or repetitive. | Partial |

</details>

<details>
<summary><strong>6. Complete the retail business simulation</strong> (26 of 48 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 6.1 | Expand the existing retail shop into a complete business management system. | Partial |
| 6.2 | Implement: | Partial |
| 6.3 | Multiple product categories and individual SKUs | Verified |
| 6.4 | Wholesale and retail prices | Verified |
| 6.5 | Supplier-specific purchase prices | Verified |
| 6.6 | Stock availability | Verified |
| 6.7 | Warehouse capacity | Verified |
| 6.8 | Shelf capacity | Verified |
| 6.9 | Reorder thresholds | Verified |
| 6.10 | Purchase orders | Verified |
| 6.11 | Delivery delays | Verified |
| 6.12 | Expiry dates for perishable goods | Verified |
| 6.13 | Damaged and expired inventory | Verified |
| 6.14 | Inventory losses | Verified |
| 6.15 | Stock forecasting | Partial |
| 6.16 | Automated replenishment | Verified |
| 6.17 | Each product must have its own demand, cost, margin, popularity and applicable shelf life. | Partial |
| 6.18 | Customers must be persistent individual entities, not anonymous product-category counters. | Verified |
| 6.19 | Each customer should have: | Partial |
| 6.20 | Unique ID and name | Verified |
| 6.21 | Income and spending budget | Verified |
| 6.22 | Product preferences | Verified |
| 6.23 | Price sensitivity | Verified |
| 6.24 | Brand loyalty | Verified |
| 6.25 | Shopping frequency | Verified |
| 6.26 | Satisfaction | Verified |
| 6.27 | Purchase history | Verified |
| 6.28 | Waiting-time tolerance | Verified |
| 6.29 | Customers should browse, queue, purchase, abandon purchases or visit competitors. | Partial |
| 6.30 | Allow players to configure: | Partial |
| 6.31 | Individual product prices | Verified |
| 6.32 | Discounts | Verified |
| 6.33 | Promotional offers | Partial |
| 6.34 | Bundles | Partial |
| 6.35 | Clearance sales | Partial |
| 6.36 | Loyalty rewards | Partial |
| 6.37 | Higher prices may improve margins but reduce conversion. Lower prices may increase demand but create cash-flow problems. | Partial |
| 6.38 | Calculate profitability using actual costs and transaction records. | Verified |
| 6.39 | Allow players to: | Partial |
| 6.40 | Rent or purchase commercial space | Partial |
| 6.41 | Purchase shelves and equipment | Partial |
| 6.42 | Hire cashiers and stock managers | Partial |
| 6.43 | Improve store interiors | Partial |
| 6.44 | Increase operating hours | Partial |
| 6.45 | Open additional branches | Partial |
| 6.46 | Assign branch managers | Partial |
| 6.47 | Monitor individual branch performance | Partial |
| 6.48 | A larger shop must require additional investment, employees, inventory and operating expenses. | Partial |

</details>

<details>
<summary><strong>7. Build a complete software development company</strong> (39 of 73 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 7.1 | The software company must be a major playable business, not a basic contract completion button. | Partial |
| 7.2 | Generate potential clients from: | Partial |
| 7.3 | Referrals | Verified |
| 7.4 | Cold outreach | Verified |
| 7.5 | Networking | Verified |
| 7.6 | Advertising | Verified |
| 7.7 | Online marketplaces | Verified |
| 7.8 | Existing customers | Verified |
| 7.9 | Business partnerships | Verified |
| 7.10 | In-game tenders | Verified |
| 7.11 | Clients should have different budgets, industries, requirements, urgency and expectations. | Partial |
| 7.12 | Implement the complete workflow: | Partial |
| 7.13 | Lead → Qualified Lead → Discovery Meeting → Proposal → Negotiation → Contract → Development → Testing → Delivery → Payment → Maintenance. | Partial |
| 7.14 | Allow clients to accept, reject or negotiate proposals. | Partial |
| 7.15 | Support projects such as: | Partial |
| 7.16 | Websites | Verified |
| 7.17 | Mobile applications | Verified |
| 7.18 | E-commerce platforms | Verified |
| 7.19 | CRM systems | Verified |
| 7.20 | ERP systems | Verified |
| 7.21 | Custom software | Verified |
| 7.22 | AI solutions | Verified |
| 7.23 | Blockchain applications | Verified |
| 7.24 | Cloud infrastructure | Verified |
| 7.25 | Cybersecurity services | Verified |
| 7.26 | Maintenance contracts | Partial |
| 7.27 | Each project should have different resource requirements, technical complexity, development duration and profitability. | Partial |
| 7.28 | Calculate estimated effort based on: | Partial |
| 7.29 | Project complexity | Partial |
| 7.30 | Number of features | Verified |
| 7.31 | Employee skill levels | Partial |
| 7.32 | Technology expertise | Partial |
| 7.33 | Team size | Partial |
| 7.34 | Testing requirements | Partial |
| 7.35 | Technical debt | Partial |
| 7.36 | Existing reusable components | Partial |
| 7.37 | Do not use fixed project prices and durations for every client. | Partial |
| 7.38 | Implement: | Partial |
| 7.39 | Requirement gathering | Partial |
| 7.40 | Project planning | Partial |
| 7.41 | Task assignment | Partial |
| 7.42 | Development | Verified |
| 7.43 | Code review | Verified |
| 7.44 | Quality assurance | Verified |
| 7.45 | Bug fixing | Partial |
| 7.46 | Client demonstrations | Verified |
| 7.47 | Deployment | Verified |
| 7.48 | Post-delivery support | Partial |
| 7.49 | Poor project planning should create delays, additional costs and dissatisfied clients. | Partial |
| 7.50 | Support: | Partial |
| 7.51 | Fixed-price contracts | Verified |
| 7.52 | Hourly contracts | Verified |
| 7.53 | Milestone payments | Verified |
| 7.54 | Advance payments | Verified |
| 7.55 | Recurring maintenance contracts | Partial |
| 7.56 | Change requests | Verified |
| 7.57 | Late-delivery penalties | Partial |
| 7.58 | Delayed client payments | Verified |
| 7.59 | Contract cancellation | Verified |
| 7.60 | A project can be profitable on paper while creating a cash-flow shortage because payment has not yet been received. | Partial |
| 7.61 | After sufficient progression, allow players to develop their own SaaS products. | Verified |
| 7.62 | Include: | Partial |
| 7.63 | Development investment | Verified |
| 7.64 | Subscription plans | Partial |
| 7.65 | Customer acquisition cost | Partial |
| 7.66 | Monthly recurring revenue | Verified |
| 7.67 | Customer churn | Verified |
| 7.68 | Hosting expenses | Verified |
| 7.69 | Support expenses | Verified |
| 7.70 | Product updates | Partial |
| 7.71 | Marketing | Verified |
| 7.72 | Scaling costs | Partial |
| 7.73 | Software products should require continuous maintenance and should not generate guaranteed passive income. | Verified |

</details>

<details>
<summary><strong>8. Implement trading and wholesale businesses</strong> (14 of 19 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 8.1 | Expand the existing commodity trading system. | Partial |
| 8.2 | Include: | Partial |
| 8.3 | Wholesale buying and selling | Verified |
| 8.4 | Multiple suppliers | Verified |
| 8.5 | Buyer contracts | Verified |
| 8.6 | Commodity price fluctuations | Verified |
| 8.7 | Transportation costs | Verified |
| 8.8 | Storage costs | Verified |
| 8.9 | Delivery delays | Verified |
| 8.10 | Quality grades | Verified |
| 8.11 | Supply shortages | Verified |
| 8.12 | Market demand | Partial |
| 8.13 | Negotiation | Verified |
| 8.14 | Profit margins | Verified |
| 8.15 | Inventory risk | Verified |
| 8.16 | Prices should respond to economic conditions, supply, demand and market events. | Partial |
| 8.17 | Players should be able to lose money through poor purchasing decisions, excessive inventory or adverse price movements. | Verified |
| 8.18 | Provide historical price charts, market news and risk indicators. | Verified |
| 8.19 | Do not make market price movements completely predictable or guarantee profitable trades. | Partial |

</details>

<details>
<summary><strong>9. Implement advanced CRM</strong> (25 of 31 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 9.1 | Create a shared CRM platform available to all player-owned businesses. | Partial |
| 9.2 | Every customer and company must have a persistent record. | Partial |
| 9.3 | Store: | Partial |
| 9.4 | Customer ID | Verified |
| 9.5 | Name | Verified |
| 9.6 | Company | Verified |
| 9.7 | Contact details | Verified |
| 9.8 | Industry | Verified |
| 9.9 | Budget | Verified |
| 9.10 | Preferences | Verified |
| 9.11 | Relationship score | Verified |
| 9.12 | Purchase history | Verified |
| 9.13 | Communication history | Verified |
| 9.14 | Active opportunities | Verified |
| 9.15 | Previous contracts | Verified |
| 9.16 | Outstanding payments | Verified |
| 9.17 | Complaints | Verified |
| 9.18 | Follow-up schedules | Verified |
| 9.19 | Implement: | Partial |
| 9.20 | Lead management | Verified |
| 9.21 | Customer segmentation | Verified |
| 9.22 | Sales pipeline | Verified |
| 9.23 | Follow-up reminders | Verified |
| 9.24 | Conversion tracking | Verified |
| 9.25 | Customer retention | Partial |
| 9.26 | Repeat purchases | Verified |
| 9.27 | Referral tracking | Verified |
| 9.28 | Customer lifetime value | Verified |
| 9.29 | Sales forecasting | Verified |
| 9.30 | CRM actions should have meaningful outcomes based on customer relationships, communication quality, pricing and service history. | Partial |
| 9.31 | A follow-up must not automatically guarantee a sale. | Verified |

</details>

<details>
<summary><strong>10. Marketing and customer acquisition</strong> (20 of 25 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 10.1 | Implement a complete marketing system. | Partial |
| 10.2 | Support: | Partial |
| 10.3 | Local advertisements | Verified |
| 10.4 | Flyers | Verified |
| 10.5 | Social media campaigns | Verified |
| 10.6 | Digital advertisements | Verified |
| 10.7 | Search marketing | Verified |
| 10.8 | Email campaigns | Verified |
| 10.9 | Referral programs | Verified |
| 10.10 | Sponsorships | Verified |
| 10.11 | Business networking | Verified |
| 10.12 | Sales representatives | Verified |
| 10.13 | Promotional events | Verified |
| 10.14 | Each campaign should have: | Partial |
| 10.15 | Budget | Verified |
| 10.16 | Duration | Verified |
| 10.17 | Target audience | Verified |
| 10.18 | Reach | Verified |
| 10.19 | Lead generation | Verified |
| 10.20 | Conversion probability | Partial |
| 10.21 | Customer acquisition cost | Verified |
| 10.22 | Return on marketing investment | Verified |
| 10.23 | Marketing effectiveness should depend on brand reputation, product quality, customer targeting, competition and campaign execution. | Partial |
| 10.24 | Allow campaigns to fail or produce poor returns. | Verified |
| 10.25 | Customers acquired through marketing must become real entities within the customer and CRM systems. | Verified |

</details>

<details>
<summary><strong>11. Employee and human resource management</strong> (22 of 41 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 11.1 | Employees must be independent simulated characters. | Partial |
| 11.2 | Each employee should have: | Partial |
| 11.3 | Name and identity | Verified |
| 11.4 | Job role | Verified |
| 11.5 | Experience | Verified |
| 11.6 | Technical skills | Verified |
| 11.7 | Communication skills | Partial |
| 11.8 | Productivity | Verified |
| 11.9 | Salary expectations | Partial |
| 11.10 | Loyalty | Verified |
| 11.11 | Morale | Verified |
| 11.12 | Energy | Partial |
| 11.13 | Attendance | Verified |
| 11.14 | Performance history | Verified |
| 11.15 | Implement: | Partial |
| 11.16 | Recruitment | Verified |
| 11.17 | Job advertisements | Verified |
| 11.18 | Candidate interviews | Verified |
| 11.19 | Salary negotiation | Partial |
| 11.20 | Hiring | Verified |
| 11.21 | Training | Verified |
| 11.22 | Promotions | Verified |
| 11.23 | Bonuses | Verified |
| 11.24 | Performance reviews | Verified |
| 11.25 | Shift scheduling | Verified |
| 11.26 | Leave management | Verified |
| 11.27 | Resignation | Verified |
| 11.28 | Employee termination | Verified |
| 11.29 | Replacement hiring | Verified |
| 11.30 | Employees should have different skills and personalities. | Partial |
| 11.31 | Underpaid or overworked employees may become dissatisfied, perform poorly or resign. | Partial |
| 11.32 | Experienced employees should improve business performance but cost more. | Partial |
| 11.33 | Retail: | Partial |
| 11.34 | Cashiers, salespeople, stock managers, supervisors and store managers. | Partial |
| 11.35 | Software: | Partial |
| 11.36 | Frontend developers, backend developers, mobile developers, AI engineers, designers, QA engineers, DevOps engineers, sales executives and project managers. | Partial |
| 11.37 | Trading: | Partial |
| 11.38 | Purchasing agents, warehouse workers, logistics managers, sales representatives and accountants. | Partial |
| 11.39 | Management: | Partial |
| 11.40 | HR managers, finance managers, operations managers and executives. | Partial |
| 11.41 | Managers should allow the player to delegate operations and manage multiple companies. | Partial |

</details>

<details>
<summary><strong>12. Implement genuine business competition</strong> (23 of 30 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 12.1 | Replace simplistic competitor discounts with persistent AI-controlled businesses. | Partial |
| 12.2 | Each competitor should have: | Partial |
| 12.3 | Company identity | Verified |
| 12.4 | Starting capital | Verified |
| 12.5 | Business type | Verified |
| 12.6 | Location | Verified |
| 12.7 | Inventory | Verified |
| 12.8 | Employees | Verified |
| 12.9 | Pricing strategy | Verified |
| 12.10 | Marketing budget | Verified |
| 12.11 | Customer base | Verified |
| 12.12 | Reputation | Verified |
| 12.13 | Revenue | Verified |
| 12.14 | Expenses | Verified |
| 12.15 | Financial health | Verified |
| 12.16 | Competitors should operate under comparable economic constraints to the player. | Partial |
| 12.17 | They should: | Partial |
| 12.18 | Change prices | Verified |
| 12.19 | Launch promotions | Verified |
| 12.20 | Hire employees | Verified |
| 12.21 | Purchase inventory | Verified |
| 12.22 | Acquire customers | Verified |
| 12.23 | Expand operations | Verified |
| 12.24 | Improve products | Verified |
| 12.25 | Lose customers | Partial |
| 12.26 | Experience financial difficulties | Verified |
| 12.27 | Close businesses | Verified |
| 12.28 | Customers must choose between businesses based on price, quality, location, availability, reputation and service. | Partial |
| 12.29 | Implement market share tracking. | Verified |
| 12.30 | Do not give competitors unlimited money or artificial advantages simply to increase difficulty. | Partial |

</details>

<details>
<summary><strong>13. Accounting and financial management</strong> (22 of 36 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 13.1 | Implement a proper simplified accounting engine suitable for gameplay. | Partial |
| 13.2 | Separate personal finances from each business's finances. | Partial |
| 13.3 | Every financial transaction should have a unique transaction ID, date, amount, category and associated business. | Partial |
| 13.4 | Use integer minor currency units or another consistent precision-safe representation. | Partial |
| 13.5 | Generate: | Partial |
| 13.6 | Profit and loss statements | Verified |
| 13.7 | Balance sheets | Verified |
| 13.8 | Cash-flow statements | Verified |
| 13.9 | Accounts receivable | Verified |
| 13.10 | Accounts payable | Verified |
| 13.11 | Payroll reports | Partial |
| 13.12 | Inventory valuation | Verified |
| 13.13 | Tax summaries | Verified |
| 13.14 | Business valuation reports | Partial |
| 13.15 | Revenue must not be confused with profit. | Verified |
| 13.16 | Purchasing inventory reduces cash but creates an inventory asset. The cost of goods sold is recognized when inventory is sold. | Verified |
| 13.17 | Loan proceeds increase cash and liabilities, not revenue. | Verified |
| 13.18 | Loan principal repayments reduce cash and liabilities. Interest is an expense. | Verified |
| 13.19 | Owner investments and withdrawals must not be counted as business revenue or operating expenses. | Verified |
| 13.20 | Equipment purchases should create assets where appropriate, with configurable depreciation. | Verified |
| 13.21 | Avoid double-counting expenses, income or offline earnings. | Partial |
| 13.22 | Ensure the accounting equation remains valid: | Verified |
| 13.23 | **Assets = Liabilities + Equity** | Verified |
| 13.24 | Provide daily, weekly, monthly and yearly reports. | Verified |
| 13.25 | Show: | Partial |
| 13.26 | Gross margin | Verified |
| 13.27 | Operating margin | Verified |
| 13.28 | Net profit | Verified |
| 13.29 | Cash runway | Partial |
| 13.30 | Break-even point | Verified |
| 13.31 | Revenue growth | Partial |
| 13.32 | Debt levels | Verified |
| 13.33 | Return on investment | Partial |
| 13.34 | Customer acquisition cost | Verified |
| 13.35 | Employee productivity | Partial |
| 13.36 | Make reports understandable to casual players while preserving accurate underlying calculations. | Partial |

</details>

<details>
<summary><strong>14. Banking, financing and investments</strong> (15 of 20 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 14.1 | Expand the banking system. | Partial |
| 14.2 | Include: | Partial |
| 14.3 | Personal bank accounts | Verified |
| 14.4 | Business bank accounts | Verified |
| 14.5 | Savings | Verified |
| 14.6 | Fixed deposits | Verified |
| 14.7 | Business loans | Verified |
| 14.8 | Personal loans | Verified |
| 14.9 | Credit facilities | Verified |
| 14.10 | Loan interest | Verified |
| 14.11 | Repayment schedules | Verified |
| 14.12 | Creditworthiness | Verified |
| 14.13 | Collateral | Verified |
| 14.14 | Late-payment consequences | Verified |
| 14.15 | Debt restructuring | Verified |
| 14.16 | Loan eligibility should depend on income, existing debt, repayment history and business financial health. | Partial |
| 14.17 | Replace guaranteed unrealistic investment returns with a configurable financial market simulation. | Partial |
| 14.18 | Support appropriate investment categories such as deposits, bonds, shares and funds. | Verified |
| 14.19 | Riskier investments may gain or lose value. Deposits and contractual instruments should follow their defined simulated terms. | Verified |
| 14.20 | All financial mechanics use fictional in-game currency, not real-money financial services. | Partial |

</details>

<details>
<summary><strong>15. Taxation and business administration</strong> (6 of 12 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 15.1 | Implement a fictional, configurable taxation system. | Partial |
| 15.2 | Include: | Partial |
| 15.3 | Business registration | Partial |
| 15.4 | Business licenses | Verified |
| 15.5 | Sales taxes where applicable | Verified |
| 15.6 | Corporate income tax | Partial |
| 15.7 | Personal income tax | Verified |
| 15.8 | Property taxes | Verified |
| 15.9 | Filing deadlines | Verified |
| 15.10 | Late-payment penalties | Verified |
| 15.11 | Tax calculations must use appropriate accounting data. | Partial |
| 15.12 | Avoid implementing an unnecessarily complicated real-world legal system. Preserve realism without making gameplay frustrating. | Partial |

</details>

<details>
<summary><strong>16. Business failure and recovery</strong> (10 of 17 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 16.1 | The player must be able to make bad decisions and experience meaningful consequences. | Partial |
| 16.2 | Implement: | Partial |
| 16.3 | Negative cash flow | Verified |
| 16.4 | Excess inventory | Partial |
| 16.5 | Unpaid invoices | Verified |
| 16.6 | Employee resignation | Verified |
| 16.7 | Loan defaults | Verified |
| 16.8 | Declining reputation | Partial |
| 16.9 | Loss of customers | Partial |
| 16.10 | Business closure | Verified |
| 16.11 | Bankruptcy | Verified |
| 16.12 | Debt restructuring | Verified |
| 16.13 | Asset liquidation | Verified |
| 16.14 | Recovery opportunities | Verified |
| 16.15 | Bankruptcy should not automatically end the entire game. | Verified |
| 16.16 | Allow players to recover through employment, freelancing, restructuring, selling assets or starting a smaller business. | Partial |
| 16.17 | Provide warnings before major financial problems become irreversible. | Partial |

</details>

<details>
<summary><strong>17. Business expansion and corporate ownership</strong> (17 of 25 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 17.1 | Allow players to own multiple businesses simultaneously. | Verified |
| 17.2 | Every business must have independent: | Partial |
| 17.3 | Financial accounts | Verified |
| 17.4 | Employees | Partial |
| 17.5 | Inventory or project resources | Verified |
| 17.6 | Customers | Partial |
| 17.7 | Operating expenses | Verified |
| 17.8 | Management | Partial |
| 17.9 | Reputation | Partial |
| 17.10 | Location | Partial |
| 17.11 | Performance reports | Partial |
| 17.12 | Support progression through: | Partial |
| 17.13 | Single shop | Verified |
| 17.14 | Multiple branches | Verified |
| 17.15 | Independent companies | Verified |
| 17.16 | Regional expansion | Verified |
| 17.17 | Franchise operations | Verified |
| 17.18 | Company acquisitions | Verified |
| 17.19 | Subsidiaries | Verified |
| 17.20 | Holding company | Verified |
| 17.21 | Corporate headquarters | Verified |
| 17.22 | Implement consolidated financial reporting without double-counting intercompany transfers. | Verified |
| 17.23 | Allow businesses to trade with one another. | Verified |
| 17.24 | For example, the player's software company may develop an inventory management system for the player's retail chain, while the trading company supplies inventory. | Verified |
| 17.25 | Internal transactions should use consistent accounting and must not create unlimited money. | Verified |

</details>

<details>
<summary><strong>18. Additional industries</strong> (12 of 16 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 18.1 | Design the architecture to support additional industries without rewriting the entire economic engine. | Partial |
| 18.2 | Introduce additional industries in controlled phases: | Partial |
| 18.3 | Restaurants and cafés | Verified |
| 18.4 | Logistics and transportation | Verified |
| 18.5 | Real estate | Verified |
| 18.6 | Manufacturing | Verified |
| 18.7 | Construction | Verified |
| 18.8 | Fashion retail | Verified |
| 18.9 | Fitness centers | Verified |
| 18.10 | Automobile services | Verified |
| 18.11 | Technology products | Verified |
| 18.12 | Hospitality | Verified |
| 18.13 | Each industry must have distinct operating mechanics. | Verified |
| 18.14 | A restaurant should manage ingredients, food preparation, tables and hygiene. A logistics company should manage vehicles, routes, deliveries and fuel. | Verified |
| 18.15 | Do not create ten superficial businesses that behave identically. | Partial |
| 18.16 | Complete retail, software and trading as deep, fully interconnected systems before expanding the remaining industries. | Partial |

</details>

<details>
<summary><strong>19. Employment and career progression</strong> (12 of 21 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 19.1 | Preserve the existing employment activities and expand them into meaningful career paths. | Partial |
| 19.2 | Support: | Partial |
| 19.3 | Supermarket employment | Verified |
| 19.4 | Delivery and courier work | Verified |
| 19.5 | Café employment | Verified |
| 19.6 | Banking employment | Verified |
| 19.7 | Property agency work | Verified |
| 19.8 | Software development | Verified |
| 19.9 | Freelancing | Verified |
| 19.10 | Sales | Verified |
| 19.11 | Management | Verified |
| 19.12 | Each job should have: | Partial |
| 19.13 | Skill requirements | Partial |
| 19.14 | Working hours | Partial |
| 19.15 | Salary | Partial |
| 19.16 | Tasks | Partial |
| 19.17 | Performance evaluation | Verified |
| 19.18 | Experience rewards | Verified |
| 19.19 | Promotion opportunities | Verified |
| 19.20 | Players should acquire knowledge and experience that directly improve their future business operations. | Partial |
| 19.21 | A player who has worked in retail should have advantages in inventory and store management. A player with software experience should be better at project estimation and development. | Partial |

</details>

<details>
<summary><strong>20. Player skills and progression</strong> (10 of 21 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 20.1 | Implement a skill-based progression system. | Partial |
| 20.2 | Skill categories: | Partial |
| 20.3 | Sales | Verified |
| 20.4 | Negotiation | Verified |
| 20.5 | Financial management | Verified |
| 20.6 | Marketing | Verified |
| 20.7 | Leadership | Verified |
| 20.8 | Software development | Verified |
| 20.9 | Operations | Verified |
| 20.10 | Investment knowledge | Verified |
| 20.11 | Communication | Verified |
| 20.12 | Strategic planning | Verified |
| 20.13 | Skills should improve through employment, training, education and practical experience. | Partial |
| 20.14 | Progression should unlock new business opportunities based on a combination of: | Partial |
| 20.15 | Capital | Partial |
| 20.16 | Experience | Partial |
| 20.17 | Reputation | Partial |
| 20.18 | Skills | Partial |
| 20.19 | Relationships | Partial |
| 20.20 | Financial stability | Partial |
| 20.21 | Avoid progression that depends exclusively on accumulated money. | Partial |

</details>

<details>
<summary><strong>21. Life simulation</strong> (14 of 19 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 21.1 | The player must have a life outside business. | Partial |
| 21.2 | Implement: | Partial |
| 21.3 | Hunger | Verified |
| 21.4 | Energy | Verified |
| 21.5 | Health | Verified |
| 21.6 | Sleep | Verified |
| 21.7 | Stress | Verified |
| 21.8 | Fitness | Verified |
| 21.9 | Personal relationships | Partial |
| 21.10 | Personal expenses | Verified |
| 21.11 | Clothing | Verified |
| 21.12 | Housing | Verified |
| 21.13 | Transportation | Verified |
| 21.14 | Recreation | Verified |
| 21.15 | Poor sleep and excessive work should reduce productivity. | Verified |
| 21.16 | Good health, rest and training should improve performance. | Partial |
| 21.17 | Allow players to rent or purchase apartments, furnish homes, purchase vehicles and improve their lifestyle. | Verified |
| 21.18 | Personal expenses must affect personal finances, not automatically become business expenses. | Verified |
| 21.19 | Keep life simulation balanced so it supports entrepreneurship rather than becoming repetitive maintenance. | Partial |

</details>

<details>
<summary><strong>22. NPC simulation and relationships</strong> (0 of 14 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 22.1 | Implement the original NPC roster and their intended gameplay roles. | Partial |
| 22.2 | NPCs should have: | Partial |
| 22.3 | Persistent identities | Partial |
| 22.4 | Daily routines | Partial |
| 22.5 | Employment | Partial |
| 22.6 | Business relationships | Partial |
| 22.7 | Personal preferences | Partial |
| 22.8 | Reputation | Partial |
| 22.9 | Relationship history | Partial |
| 22.10 | Relevant dialogue | Partial |
| 22.11 | Individual goals | Partial |
| 22.12 | Connect NPCs to employment, businesses, suppliers, customers, competitors and service providers. | Partial |
| 22.13 | Existing characters such as Shyamlal, Meera, Arjun and Kavya should have meaningful roles rather than functioning only as static dialogue triggers. | Partial |
| 22.14 | Relationships should influence referrals, negotiations, employment opportunities and partnerships. | Partial |

</details>

<details>
<summary><strong>23. City and physical business interaction</strong> (0 of 16 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 23.1 | Continue developing the existing city rather than replacing it with a menu-only simulator. | Partial |
| 23.2 | Provide functional locations including: | Partial |
| 23.3 | Player home | Partial |
| 23.4 | Retail shops | Partial |
| 23.5 | Supermarkets | Partial |
| 23.6 | Banks | Partial |
| 23.7 | Software offices | Partial |
| 23.8 | Supplier warehouses | Partial |
| 23.9 | Cafés and restaurants | Partial |
| 23.10 | Commercial properties | Partial |
| 23.11 | Training centers | Partial |
| 23.12 | Business districts | Partial |
| 23.13 | Implement navigation, enterable interiors, NPC schedules, appropriate collision handling, day/night lighting and transport where relevant. | Partial |
| 23.14 | The city must support actual economic activity. | Partial |
| 23.15 | For example, visiting a supplier should allow negotiations and purchase orders. Visiting a bank should allow financing and repayment. Visiting an office should allow client meetings and employee management. | Partial |
| 23.16 | Use efficient navigation, object pooling and appropriate mobile performance budgets. | Partial |

</details>

<details>
<summary><strong>24. Dynamic events and meaningful decisions</strong> (0 of 16 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 24.1 | Introduce events that affect the simulation: | Partial |
| 24.2 | Supplier shortages | Partial |
| 24.3 | Employee resignation | Partial |
| 24.4 | Customer complaints | Partial |
| 24.5 | Equipment breakdown | Partial |
| 24.6 | Unexpected expenses | Partial |
| 24.7 | Large client opportunities | Partial |
| 24.8 | Competitor expansion | Partial |
| 24.9 | Seasonal sales | Partial |
| 24.10 | Economic downturn | Partial |
| 24.11 | Delayed payments | Partial |
| 24.12 | Increased rent | Partial |
| 24.13 | New market opportunities | Partial |
| 24.14 | Events should have causes, consequences and possible player responses. | Partial |
| 24.15 | Avoid arbitrary punishments that cannot be anticipated or mitigated. | Partial |
| 24.16 | Provide news, forecasts and warning indicators where appropriate. | Partial |

</details>

<details>
<summary><strong>25. Offline business simulation</strong> (15 of 19 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 25.1 | Preserve offline-first gameplay. | Partial |
| 25.2 | Businesses with sufficient employees, inventory, operating capital and management should continue limited operations while the player is away. | Verified |
| 25.3 | Calculate offline activity using the same economic rules as active gameplay. | Verified |
| 25.4 | Account for: | Partial |
| 25.5 | Business operating hours | Verified |
| 25.6 | Employee availability | Verified |
| 25.7 | Inventory consumption | Verified |
| 25.8 | Customer demand | Verified |
| 25.9 | Operating expenses | Verified |
| 25.10 | Cash availability | Verified |
| 25.11 | Pending deliveries | Verified |
| 25.12 | Use a configurable offline simulation cap to preserve game balance. | Verified |
| 25.13 | Prevent: | Partial |
| 25.14 | Duplicate offline rewards | Verified |
| 25.15 | Clock rollback exploits | Verified |
| 25.16 | Negative inventory | Verified |
| 25.17 | Repeated settlement of the same transactions | Verified |
| 25.18 | Unlimited passive income | Partial |
| 25.19 | Offline operations must not generate sales when required stock or employees are unavailable. | Verified |

</details>

<details>
<summary><strong>26. User interface and management dashboards</strong> (0 of 25 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 26.1 | Create a professional, mobile-friendly business management interface that respects the original reference boards. | Partial |
| 26.2 | Required screens include: | Partial |
| 26.3 | Player dashboard | Partial |
| 26.4 | Business portfolio | Partial |
| 26.5 | Individual business dashboard | Partial |
| 26.6 | Inventory management | Partial |
| 26.7 | Supplier management | Partial |
| 26.8 | CRM | Partial |
| 26.9 | Sales pipeline | Partial |
| 26.10 | Employee management | Partial |
| 26.11 | Project management | Partial |
| 26.12 | Financial statements | Partial |
| 26.13 | Banking | Partial |
| 26.14 | Marketing | Partial |
| 26.15 | Market analysis | Partial |
| 26.16 | Business expansion | Partial |
| 26.17 | Property management | Partial |
| 26.18 | Skills and progression | Partial |
| 26.19 | Notifications | Partial |
| 26.20 | Settings | Partial |
| 26.21 | Show charts for revenue, expenses, profit, cash flow, customer growth, inventory, market share and employee performance. | Partial |
| 26.22 | All displayed values must come from the actual simulation state. | Partial |
| 26.23 | Do not create decorative dashboards with fake statistics. | Partial |
| 26.24 | Provide clear touch targets, responsive layouts, readable typography, tooltips and confirmation for major financial decisions. | Partial |
| 26.25 | Use an appropriate production UI framework rather than extending temporary debug interfaces indefinitely. | Partial |

</details>

<details>
<summary><strong>27. Character and visual quality</strong> (0 of 18 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 27.1 | Preserve all original character reference images and visual requirements. | Partial |
| 27.2 | The previous character audit identified shortcomings in facial anatomy, hair, clothing, expressions, movement and mobile optimization. | Partial |
| 27.3 | Continue the existing Blender refinement workflow for Sushil and Shyamlal. | Partial |
| 27.4 | Requirements: | Partial |
| 27.5 | Individually designed facial anatomy | Partial |
| 27.6 | Distinct body proportions | Partial |
| 27.7 | Proper facial topology | Partial |
| 27.8 | Independent eyes and eyelids | Partial |
| 27.9 | Natural facial expressions | Partial |
| 27.10 | Realistic hair and facial hair | Partial |
| 27.11 | Appropriate clothing deformation | Partial |
| 27.12 | Professional skeletal animation | Partial |
| 27.13 | Natural walking and gestures | Partial |
| 27.14 | Mobile-optimized meshes and textures | Partial |
| 27.15 | Appropriate LODs | Partial |
| 27.16 | Provide side-by-side reference comparisons before integrating the revised characters into Unity. | Partial |
| 27.17 | Do not claim exact reference likeness without visual approval. | Partial |
| 27.18 | Do not block independent business simulation development while character approval is pending. | Partial |

</details>

<details>
<summary><strong>28. Technical architecture and performance</strong> (0 of 20 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 28.1 | Maintain compatibility with the existing Unity project version unless an upgrade is justified and approved. | Partial |
| 28.2 | Evaluate and implement appropriate production technologies, including: | Partial |
| 28.3 | Modular C# architecture | Partial |
| 28.4 | ScriptableObject-based definitions | Partial |
| 28.5 | Unity Input System | Partial |
| 28.6 | Animator controllers and blend trees | Partial |
| 28.7 | Unity Humanoid rigs where appropriate | Partial |
| 28.8 | AI Navigation | Partial |
| 28.9 | URP mobile rendering where appropriate | Partial |
| 28.10 | Prefab-based asset organization | Partial |
| 28.11 | Scene management | Partial |
| 28.12 | Object pooling | Partial |
| 28.13 | LOD systems | Partial |
| 28.14 | Texture compression | Partial |
| 28.15 | Efficient serialization | Partial |
| 28.16 | Versioned save files | Partial |
| 28.17 | Avoid unnecessary external paid services. | Partial |
| 28.18 | The game must remain playable without internet access. | Partial |
| 28.19 | Do not perform expensive simulation calculations for every NPC every rendered frame. Use scheduled simulation ticks and aggregate background operations where appropriate. | Partial |
| 28.20 | Profile actual device performance before declaring optimization complete. | Partial |

</details>

<details>
<summary><strong>29. Save system and data integrity</strong> (19 of 23 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 29.1 | Implement a robust, versioned save system. | Partial |
| 29.2 | Persist: | Partial |
| 29.3 | Player state | Verified |
| 29.4 | Personal finances | Verified |
| 29.5 | All businesses | Verified |
| 29.6 | Employees | Verified |
| 29.7 | Customers | Verified |
| 29.8 | CRM records | Verified |
| 29.9 | Inventory | Verified |
| 29.10 | Contracts | Verified |
| 29.11 | Financial transactions | Verified |
| 29.12 | Loans | Verified |
| 29.13 | Investments | Verified |
| 29.14 | Economic state | Verified |
| 29.15 | Competitors | Verified |
| 29.16 | NPC relationships | Partial |
| 29.17 | Progression | Verified |
| 29.18 | Simulation clock | Verified |
| 29.19 | Pending events | Verified |
| 29.20 | Support atomic save writes, backups, integrity checks and migration of existing saves. | Verified |
| 29.21 | Test corrupted saves, interrupted writes, application termination and unexpected restarts. | Verified |
| 29.22 | Ensure no transaction can be applied twice after loading. | Partial |
| 29.23 | Never overwrite the user's existing production save during automated testing. | Verified |

</details>

<details>
<summary><strong>30. Development phases</strong> (1 of 43 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 30.1 | Execute the following phases sequentially, with independently testable checkpoints. | Partial |
| 30.2 | Inspect the latest unfinished changes. | Partial |
| 30.3 | Resolve compilation errors. | Partial |
| 30.4 | Verify existing gameplay. | Verified |
| 30.5 | Create a baseline build. | Partial |
| 30.6 | Establish the requirement traceability matrix. | Partial |
| 30.7 | Implement the shared simulation clock. | Partial |
| 30.8 | Build the economic engine. | Partial |
| 30.9 | Implement accounting. | Partial |
| 30.10 | Introduce persistent entities. | Partial |
| 30.11 | Upgrade save architecture. | Partial |
| 30.12 | Correct artificial business logic. | Partial |
| 30.13 | Complete retail. | Partial |
| 30.14 | Complete software development company. | Partial |
| 30.15 | Complete trading and wholesale. | Partial |
| 30.16 | Integrate all three with shared finance, CRM and economy systems. | Partial |
| 30.17 | Complete marketing. | Partial |
| 30.18 | Complete HR. | Partial |
| 30.19 | Complete competitors. | Partial |
| 30.20 | Complete suppliers. | Partial |
| 30.21 | Complete banking and investments. | Partial |
| 30.22 | Implement bankruptcy and recovery. | Partial |
| 30.23 | Multiple business ownership. | Partial |
| 30.24 | Branch management. | Partial |
| 30.25 | Corporate structure. | Partial |
| 30.26 | Career progression. | Partial |
| 30.27 | Player skills. | Partial |
| 30.28 | Life simulation. | Partial |
| 30.29 | Dynamic events. | Partial |
| 30.30 | Functional city locations. | Partial |
| 30.31 | NPC routines. | Partial |
| 30.32 | Complete management UI. | Partial |
| 30.33 | Audio and feedback. | Partial |
| 30.34 | Approved character integration. | Blocked |
| 30.35 | Additional industries according to the original roadmap. | Partial |
| 30.36 | Automated tests. | Partial |
| 30.37 | Windows gameplay testing. | Partial |
| 30.38 | Android builds. | Partial |
| 30.39 | Physical device testing. | Blocked |
| 30.40 | Performance optimization. | Partial |
| 30.41 | Regression testing. | Partial |
| 30.42 | Final requirement audit. | Partial |
| 30.43 | Do not stop after producing a development plan. Implement the actual systems, integrate them into gameplay and verify them. | Partial |

</details>

<details>
<summary><strong>31. Mandatory acceptance tests</strong> (6 of 33 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 31.1 | At minimum, demonstrate the following scenarios: | Partial |
| 31.2 | Start a new game, obtain employment, earn money, develop skills, save capital and establish a first business. | Verified |
| 31.3 | Purchase stock, configure prices, attract customers, hire employees, pay expenses, calculate profit and replenish inventory. | Partial |
| 31.4 | Acquire a lead, negotiate a contract, hire developers, assign tasks, complete development, test, deliver, collect payment and obtain a maintenance contract. | Partial |
| 31.5 | Purchase inventory, negotiate with suppliers, manage transportation and storage, sell products and experience both profitable and unprofitable trades. | Partial |
| 31.6 | Operate retail, software and trading businesses simultaneously. Delegate responsibilities to managers and review consolidated finances. | Partial |
| 31.7 | Experience negative cash flow, delayed payments, debt and employee expenses. Recover through restructuring or additional employment. | Partial |
| 31.8 | Demonstrate that a competitor's pricing, marketing or service improvements affect actual customer choices and market share. | Partial |
| 31.9 | Save, terminate, reopen and verify all business state. Confirm that offline income and financial transactions are not duplicated. | Verified |
| 31.10 | Run automated simulations covering at least 7, 30, 90 and 365 in-game days using multiple deterministic seeds. | Verified |
| 31.11 | Check: | Partial |
| 31.12 | Accounting consistency | Verified |
| 31.13 | Inventory integrity | Verified |
| 31.14 | Sustainable economic behaviour | Partial |
| 31.15 | Business profitability | Partial |
| 31.16 | Competitor behaviour | Partial |
| 31.17 | Progression balance | Partial |
| 31.18 | Inflation effects | Partial |
| 31.19 | Save compatibility | Partial |
| 31.20 | Absence of unlimited money exploits | Partial |
| 31.21 | If the Samsung Galaxy S25 Ultra is connected and ADB-authorized, install a separate test build and verify: | Blocked |
| 31.22 | Touch controls | Blocked |
| 31.23 | UI responsiveness | Blocked |
| 31.24 | Business management workflows | Blocked |
| 31.25 | Save and reload | Blocked |
| 31.26 | Application backgrounding | Blocked |
| 31.27 | Offline operation | Blocked |
| 31.28 | Frame rate | Blocked |
| 31.29 | Memory consumption | Blocked |
| 31.30 | Thermal behaviour | Blocked |
| 31.31 | Battery consumption | Blocked |
| 31.32 | At least 30 minutes of continuous gameplay | Blocked |
| 31.33 | If the device is unavailable, mark hardware-dependent tests as blocked rather than passed. | Verified |

</details>

<details>
<summary><strong>32. Development discipline</strong> (0 of 17 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 32.1 | Follow these mandatory rules: | Partial |
| 32.2 | 1. Do not restart the existing project. | Partial |
| 32.3 | 2. Do not introduce disconnected features. | Partial |
| 32.4 | 3. Do not use placeholder logic as a final implementation. | Partial |
| 32.5 | 4. Do not fake financial data, screenshots or test results. | Partial |
| 32.6 | 5. Do not mark features complete merely because they compile. | Partial |
| 32.7 | 6. Do not introduce guaranteed profits or unlimited money exploits. | Partial |
| 32.8 | 7. Do not break existing working functionality. | Partial |
| 32.9 | 8. Do not overwrite existing user saves. | Partial |
| 32.10 | 9. Do not purchase assets or paid services without approval. | Partial |
| 32.11 | 10. Do not integrate unapproved character replacements. | Partial |
| 32.12 | 11. Do not silently reduce the original game scope. | Partial |
| 32.13 | 12. Do not repeatedly ask for approval for ordinary reversible engineering decisions. | Partial |
| 32.14 | 13. Document assumptions and balance parameters. | Partial |
| 32.15 | 14. Keep the project buildable at every major checkpoint. | Partial |
| 32.16 | 15. Continue implementation until the requirements are satisfied or a genuine blocker is encountered. | Partial |
| 32.17 | Maintain a persistent development checkpoint document so that work can resume correctly if the session is interrupted or workspace credits are exhausted. | Partial |

</details>

<details>
<summary><strong>33. Required deliverables</strong> (17 of 26 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 33.1 | Maintain and update: | Partial |
| 33.2 | `MASTER_IMPLEMENTATION_PLAN.md` | Verified |
| 33.3 | `REQUIREMENTS_TRACEABILITY.md` | Verified |
| 33.4 | `ECONOMY_DESIGN.md` | Verified |
| 33.5 | `BUSINESS_ARCHITECTURE.md` | Verified |
| 33.6 | `GAME_BALANCE.md` | Verified |
| 33.7 | `IMPLEMENTATION_PROGRESS.md` | Verified |
| 33.8 | `TESTS.md` | Verified |
| 33.9 | `TASKS.md` | Verified |
| 33.10 | `KNOWN_ISSUES.md` | Verified |
| 33.11 | `CHANGELOG.md` | Verified |
| 33.12 | `README.md` | Verified |
| 33.13 | Provide: | Partial |
| 33.14 | Updated Unity source code | Verified |
| 33.15 | Updated configuration assets | Partial |
| 33.16 | Automated test suite | Verified |
| 33.17 | Windows playable build | Verified |
| 33.18 | Android APK | Verified |
| 33.19 | Actual gameplay screenshots | Verified |
| 33.20 | Gameplay demonstration video | Partial |
| 33.21 | Financial simulation reports | Verified |
| 33.22 | Performance profiling results | Partial |
| 33.23 | Updated visual audit | Partial |
| 33.24 | Save migration report | Partial |
| 33.25 | Final requirement traceability report | Partial |
| 33.26 | For every requirement, document the implementation location, test case, test result and any remaining limitations. | Partial |

</details>

<details>
<summary><strong>34. Final definition of done</strong> (0 of 20 verified)</summary>

| ID | Master prompt requirement | Status |
|---|---|---|
| 34.1 | The project is not complete until the player can experience a meaningful, interconnected entrepreneurial journey from employment to owning and managing multiple companies. | Partial |
| 34.2 | The game must demonstrate: | Partial |
| 34.3 | Realistic business decision-making | Partial |
| 34.4 | Dynamic customer behaviour | Partial |
| 34.5 | Genuine competition | Partial |
| 34.6 | Financial risk and recovery | Partial |
| 34.7 | Meaningful employee management | Partial |
| 34.8 | Marketing and customer acquisition | Partial |
| 34.9 | Accurate accounting | Partial |
| 34.10 | Multiple business ownership | Partial |
| 34.11 | Skill-based progression | Partial |
| 34.12 | Life simulation | Partial |
| 34.13 | Persistent NPC relationships | Partial |
| 34.14 | Functional city interactions | Partial |
| 34.15 | Reliable offline gameplay | Partial |
| 34.16 | Stable Windows and Android builds | Partial |
| 34.17 | The player should succeed because of effective planning, execution, financial management and strategic decisions, not because the game automatically generates increasing amounts of money. | Partial |
| 34.18 | Begin immediately by auditing the current repository, recovering the unfinished implementation, establishing a verified baseline and executing Phase 1. | Partial |
| 34.19 | Continue through the remaining phases without stopping at superficial implementations. If any requirement cannot be completed, explicitly report the blocker, preserve completed work and identify the exact remaining steps. | Partial |
| 34.20 | **Our goal is not another ordinary tycoon game. Our goal is a deep, immersive entrepreneurship and business simulation where the player learns how to build, operate, grow and manage a business empire.** | Partial |

</details>
