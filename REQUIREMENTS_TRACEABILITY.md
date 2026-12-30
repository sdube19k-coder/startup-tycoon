# Requirement register

The baseline column records the provisional audit at 72281f7. Use the current column for scope. Source names refer to Assets/*.cs unless a document is named. Tests refer to [the QA report](Reports/SimulationQA.md). [Expansion evidence](Reports/ExpansionQA.md) covers the newer tests. [Interior checks](Reports/InteriorsQA.md) cover station and venue changes. A related test on a partial row covers only the listed system. Treat any behavior outside its assertions as unverified. Missing rows identify the nearest extension point. See [acceptance checks](Reports/AcceptanceQA.md) for the workday, retail, studio and restart suites. [Market checks](Reports/MarketQA.md) cover shipments, shifts and campaigns. [CRM checks](Reports/ClientQA.md) cover profiles, sales estimates and balances. [Operations tests](Reports/OperationsQA.md) cover rivals, hospitality, offline periods and save recovery. [Finance and life checks](Reports/FinanceLifeQA.md) document the latest test cases. No device results are inferred from builds.


## 1. Primary objective

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 1.1 | Act as a senior Unity game developer, game economist, simulation architect, game designer, UI/UX engineer and QA engineer. | Partially implemented | Partially implemented | Plan | A–I | Journey incomplete |
| 1.2 | Continue developing our existing Startup Tycoon project located at: | Partially implemented | Partially implemented | Plan | A–I | Journey incomplete |
| 1.3 | `E:/Startup Tycoon` | Partially implemented | Partially implemented | Plan | A–I | Journey incomplete |
| 1.4 | Do not restart the project from scratch. | Partially implemented | Partially implemented | Plan | A–I | Journey incomplete |
| 1.5 | Our objective is to build a deep, realistic, immersive, offline-first, character-driven entrepreneurship and business simulation game for Android and Windows. | Partially implemented | Partially implemented | Plan | A–I | Journey incomplete |
| 1.6 | The game must not become a collection of disconnected business mini-games or a simple money-clicking simulator. | Partially implemented | Partially implemented | Plan | A–I | Journey incomplete |
| 1.7 | The player should experience the complete entrepreneurial journey: | Partially implemented | Partially implemented | Plan | A–I | Journey incomplete |
| 1.8 | **Unemployed → Employee → Freelancer → Self-employed → Small Business Owner → Entrepreneur → Multiple Business Owner → Corporate Founder → Business Tycoon.** | Partially implemented | Partially implemented | Plan | A–I | Journey incomplete |
| 1.9 | Every business decision should have meaningful financial, operational, competitive and personal consequences. | Partially implemented | Partially implemented | Plan | A–I | Journey incomplete |

## 2. Audit the existing project before implementation

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 2.1 | Inspect the entire existing Unity project, original game design document, reference images, audit reports, Git history, source files, saved games and previous builds. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.2 | Pay particular attention to: | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.3 | `Assets/Week.cs` | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.4 | `Assets/Ventures.cs` | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.5 | Existing RunState partial classes | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.6 | Existing business and financial logic | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.7 | Market-Quarter-Audit.html | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.8 | TASKS.md | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.9 | TESTS.md | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.10 | ASSETS.md | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.11 | README.md | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.12 | Existing Windows and Android builds | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.13 | Previous Blender character models and reference boards | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.14 | The previous development session stopped because the workspace ran out of credits. Some business-related changes may not have been compiled or tested. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.15 | First establish the actual current state. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.16 | Classify every requirement as: | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.17 | Implemented and verified | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.18 | Implemented but unverified | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.19 | Partially implemented | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.20 | Missing | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.21 | Incorrectly implemented | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.22 | Blocked | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.23 | Do not assume that a feature works merely because a source file exists. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.24 | Preserve existing working functionality and saved-game compatibility wherever possible. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |
| 2.25 | Create a Git checkpoint before making major architectural changes. Do not overwrite unrelated user changes. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Baseline | Historical evidence only |

## 3. Correct the existing fundamental design problems

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 3.1 | The current implementation contains several oversimplified mechanics. | Partially implemented | Partially implemented | Week + Ventures | A–I | See system gaps below |
| 3.2 | Investigate and correct the following: | Partially implemented | Partially implemented | Week + Ventures | A–I | See system gaps below |
| 3.3 | 1. Fixed investment returns, such as investing $100 and automatically receiving $108 after two days. | Incorrectly implemented | Partially implemented | Week + Ventures | A–I | See system gaps below |
| 3.4 | 2. Predefined software contracts with limited negotiation and project complexity. | Incorrectly implemented | Partially implemented | Week + Ventures | A–I | See system gaps below |
| 3.5 | 3. CRM contacts linked to product categories rather than persistent individual customers. | Incorrectly implemented | Partially implemented | Week + Ventures | A–I | See system gaps below |
| 3.6 | 4. Business activities that automatically advance an entire day. | Incorrectly implemented | Partially implemented | Week + Ventures | A–I | See system gaps below |
| 3.7 | 5. Competitor pricing driven by simple day-based formulas. | Incorrectly implemented | Partially implemented | Week + Ventures | A–I | See system gaps below |
| 3.8 | 6. Customer demand generated without sufficient individual preferences or purchasing behaviour. | Incorrectly implemented | Partially implemented | Week + Ventures | A–I | See system gaps below |
| 3.9 | 7. Limited employee management. | Incorrectly implemented | Partially implemented | Week + Ventures | A–I | See system gaps below |
| 3.10 | 8. Inadequate accounting and cash-flow management. | Incorrectly implemented | Partially implemented | Week + Ventures | A–I | See system gaps below |
| 3.11 | 9. Insufficient interaction between different businesses. | Incorrectly implemented | Partially implemented | Week + Ventures | A–I | See system gaps below |
| 3.12 | 10. Progression based primarily on accumulating money rather than developing entrepreneurial capabilities. | Incorrectly implemented | Partially implemented | Week + Ventures | A–I | See system gaps below |
| 3.13 | Replace these shortcuts with interconnected simulation systems. | Partially implemented | Partially implemented | Week + Ventures | A–I | See system gaps below |
| 3.14 | Do not remove existing functionality without implementing and testing its replacement. | Partially implemented | Partially implemented | Week + Ventures | A–I | See system gaps below |

## 4. Build a centralized economic simulation engine

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 4.1 | Create a shared economic engine that powers every business, NPC, supplier, customer, competitor and financial institution. | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.2 | Use modular, testable C# architecture. | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.3 | Suggested modules: | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.4 | SimulationClock | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.5 | EconomyManager | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.6 | MarketManager | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.7 | BusinessManager | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.8 | CustomerManager | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.9 | EmployeeManager | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.10 | SupplierManager | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.11 | CompetitorManager | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.12 | FinanceManager | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.13 | CRMManager | Implemented but unverified | Partially implemented | Simulation | I | Local economic approximation |
| 4.14 | ContractManager | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.15 | PropertyManager | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.16 | ProgressionManager | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.17 | SaveManager | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.18 | EventManager | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.19 | Adapt these names and responsibilities to the existing architecture rather than unnecessarily duplicating systems. | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.20 | Separate simulation logic from Unity rendering, UI and input. | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.21 | Use stable entity identifiers, persistent state, data-driven configurations and deterministic random seeds for reproducible testing. | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.22 | Use ScriptableObjects or equivalent configuration assets for static definitions and separate serializable runtime state. | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.23 | Simulate: | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.24 | Supply and demand | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.25 | Inflation | Missing | Partially implemented | Simulation | I | Local economic approximation |
| 4.26 | Consumer purchasing power | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.27 | Employment conditions | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.28 | Seasonal demand | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.29 | Interest rates | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.30 | Market sentiment | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.31 | Supplier costs | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.32 | Local population | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.33 | Commercial activity | Missing | Partially implemented | Simulation | I | Local economic approximation |
| 4.34 | Industry growth | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.35 | Economic slowdown | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.36 | Recession and recovery | Missing | Partially implemented | Simulation | I | Local economic approximation |
| 4.37 | Economic conditions must influence actual business operations. | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.38 | For example, inflation should increase supplier costs and living expenses. Customers may become more price-sensitive, employees may demand higher wages, and businesses may need to adjust prices. | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |
| 4.39 | Avoid purely cosmetic economic events. | Partially implemented | Partially implemented | Simulation | I | Local economic approximation |

## 5. Implement a realistic time management system

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 5.1 | Replace the current one-activity-per-day structure. | Partially implemented | Implemented and verified | SimulationClock | A / I | Within documented test scope |
| 5.2 | Introduce an in-game clock with: | Partially implemented | Partially implemented | SimulationClock | A / I | No appointment calendar |
| 5.3 | Hours and minutes | Missing | Implemented and verified | SimulationClock | A / I | Within documented test scope |
| 5.4 | Day and night | Missing | Partially implemented | SimulationClock | A / I | No appointment calendar |
| 5.5 | Weekdays and weekends | Partially implemented | Partially implemented | SimulationClock | A / I | No appointment calendar |
| 5.6 | Monthly cycles | Partially implemented | Partially implemented | SimulationClock | A / I | No appointment calendar |
| 5.7 | Business opening hours | Partially implemented | Implemented and verified | SimulationClock + Week | BusinessDay | Simulated workday via gameplay API |
| 5.8 | Employee shifts | Missing | Implemented and verified | SimulationClock + Week | BusinessDay | Simulated workday via gameplay API |
| 5.9 | Delivery schedules | Partially implemented | Implemented and verified | SimulationClock + Week | BusinessDay | Simulated workday via gameplay API |
| 5.10 | Appointment schedules | Partially implemented | Implemented and verified | SimulationClock + Week | BusinessDay | Simulated workday via gameplay API |
| 5.11 | Project deadlines | Partially implemented | Partially implemented | SimulationClock | A / I | No appointment calendar |
| 5.12 | Loan repayment dates | Partially implemented | Partially implemented | SimulationClock | A / I | No appointment calendar |
| 5.13 | Rent and salary payment dates | Partially implemented | Implemented and verified | SimulationClock + Week | BusinessDay | Simulated workday via gameplay API |
| 5.14 | Allow players to perform multiple activities during a single day. | Partially implemented | Implemented and verified | SimulationClock + Week | BusinessDay | Simulated workday via gameplay API |
| 5.15 | For example: | Partially implemented | Partially implemented | SimulationClock | A / I | No appointment calendar |
| 5.16 | 7 AM: Wake up and eat breakfast. | Partially implemented | Implemented and verified | SimulationClock + Week | BusinessDay | Simulated workday via gameplay API |
| 5.17 | 8 AM: Purchase inventory. | Partially implemented | Implemented and verified | SimulationClock + Week | BusinessDay | Simulated workday via gameplay API |
| 5.18 | 9 AM: Open the retail shop. | Partially implemented | Implemented and verified | SimulationClock + Week | BusinessDay | Simulated workday via gameplay API |
| 5.19 | 11 AM: Attend a software client meeting. | Partially implemented | Implemented and verified | SimulationClock + Week | BusinessDay | Simulated workday via gameplay API |
| 5.20 | 1 PM: Review employee performance. | Partially implemented | Partially implemented | SimulationClock | A / I | No appointment calendar |
| 5.21 | 3 PM: Visit the bank. | Partially implemented | Implemented and verified | SimulationClock + Week | BusinessDay | Simulated workday via gameplay API |
| 5.22 | 5 PM: Negotiate with a supplier. | Partially implemented | Implemented and verified | SimulationClock + Week | BusinessDay | Simulated workday via gameplay API |
| 5.23 | 8 PM: Review company finances. | Partially implemented | Implemented and verified | SimulationClock + Week | BusinessDay | Simulated workday via gameplay API |
| 5.24 | 10 PM: Return home and sleep. | Partially implemented | Partially implemented | SimulationClock | A / I | No appointment calendar |
| 5.25 | Businesses should continue operating while the player is elsewhere if sufficient employees and resources are available. | Partially implemented | Partially implemented | SimulationClock + Week | BusinessDay | Staffing tested separately from walking away |
| 5.26 | Use a configurable time scale. Do not make gameplay unnecessarily slow or repetitive. | Partially implemented | Partially implemented | SimulationClock | A / I | No appointment calendar |

## 6. Complete the retail business simulation

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 6.1 | Expand the existing retail shop into a complete business management system. | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.2 | Implement: | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.3 | Multiple product categories and individual SKUs | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.4 | Wholesale and retail prices | Implemented and verified | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.5 | Supplier-specific purchase prices | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.6 | Stock availability | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.7 | Warehouse capacity | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.8 | Shelf capacity | Implemented and verified | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.9 | Reorder thresholds | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.10 | Purchase orders | Missing | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.11 | Delivery delays | Missing | Implemented and verified | Week + LedgerUI | Supply | Within documented test scope |
| 6.12 | Expiry dates for perishable goods | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.13 | Damaged and expired inventory | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.14 | Inventory losses | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.15 | Stock forecasting | Partially implemented | Partially implemented | Planning + PlanningUI | Daily demand roll and save | Base retail requests only, excludes add-ons and trend modelling |
| 6.16 | Automated replenishment | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.17 | Each product must have its own demand, cost, margin, popularity and applicable shelf life. | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.18 | Customers must be persistent individual entities, not anonymous product-category counters. | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.19 | Each customer should have: | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.20 | Unique ID and name | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.21 | Income and spending budget | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.22 | Product preferences | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.23 | Price sensitivity | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.24 | Brand loyalty | Missing | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.25 | Shopping frequency | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.26 | Satisfaction | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.27 | Purchase history | Partially implemented | Implemented and verified | Week + Network | CampaignChecks | SKU receipt on a single-item sale |
| 6.28 | Waiting-time tolerance | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.29 | Customers should browse, queue, purchase, abandon purchases or visit competitors. | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.30 | Allow players to configure: | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.31 | Individual product prices | Implemented and verified | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.32 | Discounts | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.33 | Promotional offers | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.34 | Bundles | Partially implemented | Partially implemented | Week + Planning | Basket settlement | Preset pairs at original store only |
| 6.35 | Clearance sales | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.36 | Loyalty rewards | Partially implemented | Partially implemented | Week + Planning | Redemption and refusal | Only stamps in original store |
| 6.37 | Higher prices may improve margins but reduce conversion. Lower prices may increase demand but create cash-flow problems. | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.38 | Calculate profitability using actual costs and transaction records. | Partially implemented | Implemented and verified | Week + Procurement | Verification + BusinessDay | Original shop with five SKUs |
| 6.39 | Allow players to: | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.40 | Rent or purchase commercial space | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.41 | Purchase shelves and equipment | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.42 | Hire cashiers and stock managers | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.43 | Improve store interiors | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.44 | Increase operating hours | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.45 | Open additional branches | Partially implemented | Partially implemented | Network.Expand + Direct | Mixed portfolio and group fixtures | Shared branch interior, skill rating instead of named manager |
| 6.46 | Assign branch managers | Partially implemented | Partially implemented | Network.Expand + Direct | Mixed portfolio and group fixtures | Shared branch interior, skill rating instead of named manager |
| 6.47 | Monitor individual branch performance | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |
| 6.48 | A larger shop must require additional investment, employees, inventory and operating expenses. | Partially implemented | Partially implemented | Week + LedgerUI | B / I | Original shop with three distributors |

## 7. Build a complete software development company

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 7.1 | The software company must be a major playable business, not a basic contract completion button. | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.2 | Generate potential clients from: | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.3 | Referrals | Partially implemented | Implemented and verified | StudioDeals | StudioChecks | Seeded eligible contacts |
| 7.4 | Cold outreach | Missing | Implemented and verified | StudioDeals | StudioChecks | Seeded eligible contacts |
| 7.5 | Networking | Partially implemented | Implemented and verified | StudioDeals | StudioChecks | Seeded eligible contacts |
| 7.6 | Advertising | Partially implemented | Implemented and verified | StudioDeals | StudioChecks | Seeded eligible contacts |
| 7.7 | Online marketplaces | Partially implemented | Implemented and verified | StudioDeals | StudioChecks | Seeded eligible contacts |
| 7.8 | Existing customers | Partially implemented | Implemented and verified | StudioDeals | StudioChecks | Seeded eligible contacts |
| 7.9 | Business partnerships | Partially implemented | Implemented and verified | StudioDeals | StudioChecks | Seeded eligible contacts |
| 7.10 | In-game tenders | Partially implemented | Implemented and verified | StudioDeals | StudioChecks | Seeded eligible contacts |
| 7.11 | Clients should have different budgets, industries, requirements, urgency and expectations. | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.12 | Implement the complete workflow: | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.13 | Lead → Qualified Lead → Discovery Meeting → Proposal → Negotiation → Contract → Development → Testing → Delivery → Payment → Maintenance. | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.14 | Allow clients to accept, reject or negotiate proposals. | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.15 | Support projects such as: | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.16 | Websites | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.17 | Mobile applications | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.18 | E-commerce platforms | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.19 | CRM systems | Implemented but unverified | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.20 | ERP systems | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.21 | Custom software | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.22 | AI solutions | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.23 | Blockchain applications | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.24 | Cloud infrastructure | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.25 | Cybersecurity services | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.26 | Maintenance contracts | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.27 | Each project should have different resource requirements, technical complexity, development duration and profitability. | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.28 | Calculate estimated effort based on: | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.29 | Project complexity | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.30 | Number of features | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.31 | Employee skill levels | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.32 | Technology expertise | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.33 | Team size | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.34 | Testing requirements | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.35 | Technical debt | Missing | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.36 | Existing reusable components | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.37 | Do not use fixed project prices and durations for every client. | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.38 | Implement: | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.39 | Requirement gathering | Partially implemented | Partially implemented | StudioDeals + Ventures | StudioChecks | Needs isolated acceptance test |
| 7.40 | Project planning | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.41 | Task assignment | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.42 | Development | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.43 | Code review | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.44 | Quality assurance | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.45 | Bug fixing | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.46 | Client demonstrations | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.47 | Deployment | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.48 | Post-delivery support | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.49 | Poor project planning should create delays, additional costs and dissatisfied clients. | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.50 | Support: | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.51 | Fixed-price contracts | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.52 | Hourly contracts | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.53 | Milestone payments | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.54 | Advance payments | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.55 | Recurring maintenance contracts | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.56 | Change requests | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.57 | Late-delivery penalties | Missing | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.58 | Delayed client payments | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.59 | Contract cancellation | Partially implemented | Implemented and verified | StudioDeals + Ventures | StudioChecks | Shared lifecycle across ten scope types |
| 7.60 | A project can be profitable on paper while creating a cash-flow shortage because payment has not yet been received. | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.61 | After sufficient progression, allow players to develop their own SaaS products. | Partially implemented | Implemented and verified | Subscription | StudioChecks | One product with seeded launch eligibility |
| 7.62 | Include: | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.63 | Development investment | Partially implemented | Implemented and verified | Subscription | StudioChecks | One product with seeded launch eligibility |
| 7.64 | Subscription plans | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.65 | Customer acquisition cost | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.66 | Monthly recurring revenue | Partially implemented | Implemented and verified | Subscription | StudioChecks | One product with seeded launch eligibility |
| 7.67 | Customer churn | Missing | Implemented and verified | Subscription | StudioChecks | One product with seeded launch eligibility |
| 7.68 | Hosting expenses | Partially implemented | Implemented and verified | Subscription | StudioChecks | One product with seeded launch eligibility |
| 7.69 | Support expenses | Partially implemented | Implemented and verified | Subscription | StudioChecks | Paid support over first billing period |
| 7.70 | Product updates | Partially implemented | Partially implemented | Subscription | StudioChecks | Support tested separately from updates |
| 7.71 | Marketing | Partially implemented | Implemented and verified | Subscription | StudioChecks | One product with seeded launch eligibility |
| 7.72 | Scaling costs | Partially implemented | Partially implemented | StudioDeals + Ventures + Subscription | StudioChecks / C | Three concurrent briefs |
| 7.73 | Software products should require continuous maintenance and should not generate guaranteed passive income. | Partially implemented | Implemented and verified | Subscription | StudioChecks | One product with seeded launch eligibility |

## 8. Implement trading and wholesale businesses

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 8.1 | Expand the existing commodity trading system. | Partially implemented | Partially implemented | Wholesale + TradeUI | Wholesale / D | One order per commodity |
| 8.2 | Include: | Partially implemented | Partially implemented | Wholesale + TradeUI | Wholesale / D | One order per commodity |
| 8.3 | Wholesale buying and selling | Partially implemented | Implemented and verified | Cargo + Wholesale + TradeUI | DeskChecks / D / Operations61,82 | Three commodities, one pending shipment per commodity |
| 8.4 | Multiple suppliers | Partially implemented | Implemented and verified | Cargo + Wholesale + TradeUI | DeskChecks / D / Operations61,82 | Three commodities, one pending shipment per commodity |
| 8.5 | Buyer contracts | Partially implemented | Implemented and verified | Cargo + Wholesale + TradeUI | DeskChecks / D / Operations61,82 | Three commodities, one pending shipment per commodity |
| 8.6 | Commodity price fluctuations | Partially implemented | Implemented and verified | Cargo + Wholesale + TradeUI | DeskChecks / D / Operations61,82 | Three commodities, one pending shipment per commodity |
| 8.7 | Transportation costs | Missing | Implemented and verified | Cargo + Wholesale + TradeUI | DeskChecks / D / Operations61,82 | Three commodities, one pending shipment per commodity |
| 8.8 | Storage costs | Missing | Implemented and verified | Cargo + Wholesale + TradeUI | DeskChecks / D / Operations61,82 | Three commodities, one pending shipment per commodity |
| 8.9 | Delivery delays | Missing | Implemented and verified | Cargo + Wholesale + TradeUI | DeskChecks / D / Operations61,82 | Three commodities, one pending shipment per commodity |
| 8.10 | Quality grades | Partially implemented | Implemented and verified | Cargo + Wholesale + TradeUI | DeskChecks / D / Operations61,82 | Three commodities, one pending shipment per commodity |
| 8.11 | Supply shortages | Partially implemented | Implemented and verified | Cargo + Wholesale + TradeUI | DeskChecks / D / Operations61,82 | Three commodities, one pending shipment per commodity |
| 8.12 | Market demand | Partially implemented | Partially implemented | Wholesale + TradeUI | Wholesale / D | One order per commodity |
| 8.13 | Negotiation | Partially implemented | Implemented and verified | Cargo + Wholesale + TradeUI | DeskChecks / D / Operations61,82 | Three commodities, one pending shipment per commodity |
| 8.14 | Profit margins | Partially implemented | Implemented and verified | Cargo + Wholesale + TradeUI | DeskChecks / D / Operations61,82 | Three commodities, one pending shipment per commodity |
| 8.15 | Inventory risk | Partially implemented | Implemented and verified | Cargo + Wholesale + TradeUI | DeskChecks / D / Operations61,82 | Three commodities, one pending shipment per commodity |
| 8.16 | Prices should respond to economic conditions, supply, demand and market events. | Partially implemented | Partially implemented | Wholesale + TradeUI | Wholesale / D | One order per commodity |
| 8.17 | Players should be able to lose money through poor purchasing decisions, excessive inventory or adverse price movements. | Partially implemented | Implemented and verified | Cargo + Wholesale + TradeUI | DeskChecks / D / Operations61,82 | Three commodities, one pending shipment per commodity |
| 8.18 | Provide historical price charts, market news and risk indicators. | Partially implemented | Implemented and verified | Cargo + Wholesale + TradeUI | DeskChecks / D / Operations61,82 | Three commodities, one pending shipment per commodity |
| 8.19 | Do not make market price movements completely predictable or guarantee profitable trades. | Partially implemented | Partially implemented | Wholesale + TradeUI | Wholesale / D | One order per commodity |

## 9. Implement advanced CRM

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 9.1 | Create a shared CRM platform available to all player-owned businesses. | Partially implemented | Partially implemented | Network + NetworkUI | CRM | No full sales forecast |
| 9.2 | Every customer and company must have a persistent record. | Partially implemented | Partially implemented | Network + NetworkUI | CRM | No full sales forecast |
| 9.3 | Store: | Partially implemented | Partially implemented | Network + NetworkUI | CRM | No full sales forecast |
| 9.4 | Customer ID | Partially implemented | Implemented and verified | Simulation + Week | Verification | Ten seeded contacts, retail preference and spending checks |
| 9.5 | Name | Partially implemented | Implemented and verified | Simulation + Week | Verification | Ten seeded contacts, retail preference and spending checks |
| 9.6 | Company | Partially implemented | Implemented and verified | ClientBook + Simulation | ClientChecks | Fictional profile data for ten named contacts |
| 9.7 | Contact details | Partially implemented | Implemented and verified | ClientBook + Simulation | ClientChecks | Fictional profile data for ten named contacts |
| 9.8 | Industry | Partially implemented | Implemented and verified | ClientBook + Simulation | ClientChecks | Fictional profile data for ten named contacts |
| 9.9 | Budget | Partially implemented | Implemented and verified | Simulation + Week | Verification | Ten seeded contacts, retail preference and spending checks |
| 9.10 | Preferences | Partially implemented | Implemented and verified | Simulation + Week | Verification | Ten seeded contacts, retail preference and spending checks |
| 9.11 | Relationship score | Partially implemented | Implemented and verified | ClientBook + Network | ClientChecks | Ten contacts, case and reminder tests |
| 9.12 | Purchase history | Partially implemented | Implemented and verified | Campaigns + Network | CampaignChecks / SimulationTests | Retail receipts and lead events, scheduled CRM contacts |
| 9.13 | Communication history | Partially implemented | Implemented and verified | Campaigns + Network | CampaignChecks / SimulationTests | Retail receipts and lead events, scheduled CRM contacts |
| 9.14 | Active opportunities | Partially implemented | Implemented and verified | ClientBook + Pipeline + Ventures | ClientChecks and StudioChecks | Stage-weighted estimates, seeded projects and wholesale orders |
| 9.15 | Previous contracts | Partially implemented | Implemented and verified | ClientBook + Pipeline + Ventures | ClientChecks and StudioChecks | Stage-weighted estimates, seeded projects and wholesale orders |
| 9.16 | Outstanding payments | Partially implemented | Implemented and verified | ClientBook + Pipeline + Ventures | ClientChecks and StudioChecks | Stage-weighted estimates, seeded projects and wholesale orders |
| 9.17 | Complaints | Partially implemented | Implemented and verified | ClientBook + Network | ClientChecks | Ten contacts, case and reminder tests |
| 9.18 | Follow-up schedules | Partially implemented | Implemented and verified | Campaigns + Network | CampaignChecks / SimulationTests | Retail receipts and lead events, scheduled CRM contacts |
| 9.19 | Implement: | Partially implemented | Partially implemented | Network + NetworkUI | CRM | No full sales forecast |
| 9.20 | Lead management | Missing | Implemented and verified | ClientBook + Network | ClientChecks | Ten contacts, case and reminder tests |
| 9.21 | Customer segmentation | Partially implemented | Implemented and verified | Campaigns + Network | CampaignChecks / SimulationTests | Retail receipts and lead events, scheduled CRM contacts |
| 9.22 | Sales pipeline | Missing | Implemented and verified | ClientBook + Pipeline + Ventures | ClientChecks and StudioChecks | Stage-weighted estimates, seeded projects and wholesale orders |
| 9.23 | Follow-up reminders | Partially implemented | Implemented and verified | ClientBook + Network | ClientChecks | Ten contacts, case and reminder tests |
| 9.24 | Conversion tracking | Partially implemented | Implemented and verified | Campaigns + Network | CampaignChecks / SimulationTests | Retail receipts and lead events, scheduled CRM contacts |
| 9.25 | Customer retention | Partially implemented | Partially implemented | Network + NetworkUI | CRM | No full sales forecast |
| 9.26 | Repeat purchases | Partially implemented | Implemented and verified | ClientBook + Ventures | ClientChecks and StudioChecks | Cumulative receipts, synthetic repeat and referral fixtures |
| 9.27 | Referral tracking | Partially implemented | Implemented and verified | ClientBook + Ventures | ClientChecks and StudioChecks | Cumulative receipts, synthetic repeat and referral fixtures |
| 9.28 | Customer lifetime value | Partially implemented | Implemented and verified | ClientBook + Ventures | ClientChecks and StudioChecks | Cumulative receipts, synthetic repeat and referral fixtures |
| 9.29 | Sales forecasting | Partially implemented | Implemented and verified | ClientBook + Pipeline + Ventures | ClientChecks and StudioChecks | Stage-weighted estimates, seeded projects and wholesale orders |
| 9.30 | CRM actions should have meaningful outcomes based on customer relationships, communication quality, pricing and service history. | Partially implemented | Partially implemented | Network + NetworkUI | CRM | No full sales forecast |
| 9.31 | A follow-up must not automatically guarantee a sale. | Partially implemented | Implemented and verified | ClientBook + Network | ClientChecks | Ten contacts, case and reminder tests |

## 10. Marketing and customer acquisition

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 10.1 | Implement a complete marketing system. | Missing | Partially implemented | Campaigns + Week | CampaignChecks | Retail attribution only |
| 10.2 | Support: | Missing | Partially implemented | Campaigns + Week | CampaignChecks | Retail attribution only |
| 10.3 | Local advertisements | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.4 | Flyers | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.5 | Social media campaigns | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.6 | Digital advertisements | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.7 | Search marketing | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.8 | Email campaigns | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.9 | Referral programs | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.10 | Sponsorships | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.11 | Business networking | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.12 | Sales representatives | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.13 | Promotional events | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.14 | Each campaign should have: | Missing | Partially implemented | Campaigns + Week | CampaignChecks | Retail attribution only |
| 10.15 | Budget | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.16 | Duration | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.17 | Target audience | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.18 | Reach | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.19 | Lead generation | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.20 | Conversion probability | Missing | Partially implemented | Campaigns + Week | CampaignChecks | Retail attribution only |
| 10.21 | Customer acquisition cost | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.22 | Return on marketing investment | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.23 | Marketing effectiveness should depend on brand reputation, product quality, customer targeting, competition and campaign execution. | Missing | Partially implemented | Campaigns + Week | CampaignChecks | Retail attribution only |
| 10.24 | Allow campaigns to fail or produce poor returns. | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |
| 10.25 | Customers acquired through marketing must become real entities within the customer and CRM systems. | Missing | Implemented and verified | Campaigns + Week + CampaignUI | CampaignChecks | Retail shop, five persistent contacts, one campaign at a time |

## 11. Employee and human resource management

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 11.1 | Employees must be independent simulated characters. | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.2 | Each employee should have: | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.3 | Name and identity | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.4 | Job role | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.5 | Experience | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.6 | Technical skills | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.7 | Communication skills | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.8 | Productivity | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.9 | Salary expectations | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.10 | Loyalty | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.11 | Morale | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.12 | Energy | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.13 | Attendance | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.14 | Performance history | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.15 | Implement: | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.16 | Recruitment | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.17 | Job advertisements | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.18 | Candidate interviews | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.19 | Salary negotiation | Missing | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.20 | Hiring | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.21 | Training | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.22 | Promotions | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.23 | Bonuses | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.24 | Performance reviews | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.25 | Shift scheduling | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.26 | Leave management | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.27 | Resignation | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.28 | Employee termination | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.29 | Replacement hiring | Partially implemented | Implemented and verified | ShiftReview + Recruitment + SimulationClock | DeskChecks / BusinessDay / SimulationTests | Core team only, one employee per role |
| 11.30 | Employees should have different skills and personalities. | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.31 | Underpaid or overworked employees may become dissatisfied, perform poorly or resign. | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.32 | Experienced employees should improve business performance but cost more. | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.33 | Retail: | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.34 | Cashiers, salespeople, stock managers, supervisors and store managers. | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.35 | Software: | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.36 | Frontend developers, backend developers, mobile developers, AI engineers, designers, QA engineers, DevOps engineers, sales executives and project managers. | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.37 | Trading: | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.38 | Purchasing agents, warehouse workers, logistics managers, sales representatives and accountants. | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.39 | Management: | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.40 | HR managers, finance managers, operations managers and executives. | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |
| 11.41 | Managers should allow the player to delegate operations and manage multiple companies. | Partially implemented | Partially implemented | Recruitment + SiteTeam | Staffing / Shift review | One specialist per industry site |

## 12. Implement genuine business competition

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 12.1 | Replace simplistic competitor discounts with persistent AI-controlled businesses. | Partially implemented | Partially implemented | RetailMarket + Week | G / I + rival failure | Three retail rivals, simplified geography |
| 12.2 | Each competitor should have: | Partially implemented | Partially implemented | RetailMarket + Week | G / I + rival failure | Three retail rivals, simplified geography |
| 12.3 | Company identity | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.4 | Starting capital | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.5 | Business type | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.6 | Location | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.7 | Inventory | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.8 | Employees | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.9 | Pricing strategy | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.10 | Marketing budget | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.11 | Customer base | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.12 | Reputation | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.13 | Revenue | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.14 | Expenses | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.15 | Financial health | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.16 | Competitors should operate under comparable economic constraints to the player. | Partially implemented | Partially implemented | RetailMarket + Week | G / I + rival failure | Three retail rivals, simplified geography |
| 12.17 | They should: | Partially implemented | Partially implemented | RetailMarket + Week | G / I + rival failure | Three retail rivals, simplified geography |
| 12.18 | Change prices | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.19 | Launch promotions | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.20 | Hire employees | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.21 | Purchase inventory | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.22 | Acquire customers | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.23 | Expand operations | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.24 | Improve products | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.25 | Lose customers | Partially implemented | Partially implemented | RetailMarket + Week | G / I + rival failure | Three retail rivals, simplified geography |
| 12.26 | Experience financial difficulties | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.27 | Close businesses | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.28 | Customers must choose between businesses based on price, quality, location, availability, reputation and service. | Partially implemented | Partially implemented | RetailMarket + Week | G / I + rival failure | Three retail rivals, simplified geography |
| 12.29 | Implement market share tracking. | Partially implemented | Implemented and verified | RetailMarket + Simulation + RivalPanel | RivalChecks + SimulationTests | Three home-market grocers, seeded expansion and failure |
| 12.30 | Do not give competitors unlimited money or artificial advantages simply to increase difficulty. | Partially implemented | Partially implemented | RetailMarket + Week | G / I + rival failure | Three retail rivals, simplified geography |

## 13. Accounting and financial management

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 13.1 | Implement a proper simplified accounting engine suitable for gameplay. | Partially implemented | Partially implemented | Simulation + OperationsUI | I / Windows | Basic accrual model |
| 13.2 | Separate personal finances from each business's finances. | Partially implemented | Partially implemented | Simulation + OperationsUI | I / Windows | Basic accrual model |
| 13.3 | Every financial transaction should have a unique transaction ID, date, amount, category and associated business. | Partially implemented | Partially implemented | Simulation + OperationsUI | I / Windows | Basic accrual model |
| 13.4 | Use integer minor currency units or another consistent precision-safe representation. | Partially implemented | Partially implemented | Simulation + OperationsUI | I / Windows | Basic accrual model |
| 13.5 | Generate: | Partially implemented | Partially implemented | Simulation + OperationsUI | I / Windows | Basic accrual model |
| 13.6 | Profit and loss statements | Partially implemented | Implemented and verified | ReportsPanel + TradeCredit + Simulation | BusinessDay + StudioChecks | Journal and account reconciliation in whole dollars |
| 13.7 | Balance sheets | Partially implemented | Implemented and verified | ReportsPanel + TradeCredit + Simulation | BusinessDay + StudioChecks | Journal and account reconciliation in whole dollars |
| 13.8 | Cash-flow statements | Partially implemented | Implemented and verified | ReportsPanel + TradeCredit + Simulation | BusinessDay + StudioChecks | Journal and account reconciliation in whole dollars |
| 13.9 | Accounts receivable | Partially implemented | Implemented and verified | ReportsPanel + TradeCredit + Simulation | BusinessDay + StudioChecks | Journal and account reconciliation in whole dollars |
| 13.10 | Accounts payable | Partially implemented | Implemented and verified | ReportsPanel + TradeCredit + Simulation | BusinessDay + StudioChecks | Journal and account reconciliation in whole dollars |
| 13.11 | Payroll reports | Missing | Partially implemented | Simulation + OperationsUI | I / Windows | Basic accrual model |
| 13.12 | Inventory valuation | Partially implemented | Implemented and verified | ReportsPanel + TradeCredit + Simulation | BusinessDay + StudioChecks | Journal and account reconciliation in whole dollars |
| 13.13 | Tax summaries | Missing | Implemented and verified | Banking + Administration + ReportsPanel | BankChecks | Savings, loans, owner transfers and personal tax returns |
| 13.14 | Business valuation reports | Missing | Partially implemented | Simulation + OperationsUI | I / Windows | Basic accrual model |
| 13.15 | Revenue must not be confused with profit. | Partially implemented | Implemented and verified | ReportsPanel + TradeCredit + Simulation | BusinessDay + StudioChecks | Journal and account reconciliation in whole dollars |
| 13.16 | Purchasing inventory reduces cash but creates an inventory asset. The cost of goods sold is recognized when inventory is sold. | Partially implemented | Implemented and verified | ReportsPanel + TradeCredit + Simulation | BusinessDay + StudioChecks | Journal and account reconciliation in whole dollars |
| 13.17 | Loan proceeds increase cash and liabilities, not revenue. | Partially implemented | Implemented and verified | ReportsPanel + TradeCredit + Simulation | BusinessDay + StudioChecks | Journal and account reconciliation in whole dollars |
| 13.18 | Loan principal repayments reduce cash and liabilities. Interest is an expense. | Partially implemented | Implemented and verified | Banking + Administration + ReportsPanel | BankChecks | Savings, loans, owner transfers and personal tax returns |
| 13.19 | Owner investments and withdrawals must not be counted as business revenue or operating expenses. | Partially implemented | Implemented and verified | Banking + Administration + ReportsPanel | BankChecks | Savings, loans, owner transfers and personal tax returns |
| 13.20 | Equipment purchases should create assets where appropriate, with configurable depreciation. | Partially implemented | Implemented and verified | SimulationClock + ReportsPanel + Performance | ProgressionChecks | Declining balance, illustrative fixed-cost calculation and seeded margin checks |
| 13.21 | Avoid double-counting expenses, income or offline earnings. | Partially implemented | Partially implemented | Simulation + OperationsUI | I / Windows | Basic accrual model |
| 13.22 | Ensure the accounting equation remains valid: | Partially implemented | Implemented and verified | ReportsPanel + TradeCredit + Simulation | BusinessDay + StudioChecks | Journal and account reconciliation in whole dollars |
| 13.23 | **Assets = Liabilities + Equity** | Partially implemented | Implemented and verified | ReportsPanel + TradeCredit + Simulation | BusinessDay + StudioChecks | Journal and account reconciliation in whole dollars |
| 13.24 | Provide daily, weekly, monthly and yearly reports. | Partially implemented | Implemented and verified | ReportsPanel + TradeCredit + Simulation | BusinessDay + StudioChecks | Journal and account reconciliation in whole dollars |
| 13.25 | Show: | Partially implemented | Partially implemented | Simulation + OperationsUI | I / Windows | Basic accrual model |
| 13.26 | Gross margin | Partially implemented | Implemented and verified | SimulationClock + ReportsPanel + Performance | ProgressionChecks | Declining balance, illustrative fixed-cost calculation and seeded margin checks |
| 13.27 | Operating margin | Partially implemented | Implemented and verified | SimulationClock + ReportsPanel + Performance | ProgressionChecks | Declining balance, illustrative fixed-cost calculation and seeded margin checks |
| 13.28 | Net profit | Partially implemented | Implemented and verified | ReportsPanel + TradeCredit + Simulation | BusinessDay + StudioChecks | Journal and account reconciliation in whole dollars |
| 13.29 | Cash runway | Partially implemented | Partially implemented | Simulation + OperationsUI | I / Windows | Basic accrual model |
| 13.30 | Break-even point | Partially implemented | Implemented and verified | SimulationClock + ReportsPanel + Performance | ProgressionChecks | Declining balance, illustrative fixed-cost calculation and seeded margin checks |
| 13.31 | Revenue growth | Partially implemented | Partially implemented | Simulation + OperationsUI | I / Windows | Basic accrual model |
| 13.32 | Debt levels | Partially implemented | Implemented and verified | ReportsPanel + TradeCredit + Simulation | BusinessDay + StudioChecks | Journal and account reconciliation in whole dollars |
| 13.33 | Return on investment | Partially implemented | Partially implemented | Simulation + OperationsUI | I / Windows | Basic accrual model |
| 13.34 | Customer acquisition cost | Partially implemented | Implemented and verified | Campaigns + CampaignUI | CampaignChecks | Original retail shop only |
| 13.35 | Employee productivity | Partially implemented | Partially implemented | Simulation + OperationsUI | I / Windows | Basic accrual model |
| 13.36 | Make reports understandable to casual players while preserving accurate underlying calculations. | Partially implemented | Partially implemented | Simulation + OperationsUI | I / Windows | Basic accrual model |

## 14. Banking, financing and investments

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 14.1 | Expand the banking system. | Partially implemented | Partially implemented | Securities + Administration + Ventures | Markets / Credit | One share issuer and one bond issue |
| 14.2 | Include: | Partially implemented | Partially implemented | Securities + Administration + Ventures | Markets / Credit | One share issuer and one bond issue |
| 14.3 | Personal bank accounts | Partially implemented | Implemented and verified | Banking + Week + BankUI | BankChecks | Personal savings and funded account transfers, configured loan and late fees |
| 14.4 | Business bank accounts | Partially implemented | Implemented and verified | Banking + Week + BankUI | BankChecks | Personal savings and funded account transfers, configured loan and late fees |
| 14.5 | Savings | Partially implemented | Implemented and verified | Banking + Week + BankUI | BankChecks | Personal savings and funded account transfers, configured loan and late fees |
| 14.6 | Fixed deposits | Partially implemented | Implemented and verified | CompanyBooks + Administration + Ventures | SimulationTests / BankChecks | Site borrowing, secured retail line and term deposit |
| 14.7 | Business loans | Partially implemented | Implemented and verified | CompanyBooks + Administration + Ventures | SimulationTests / BankChecks | Site borrowing, secured retail line and term deposit |
| 14.8 | Personal loans | Partially implemented | Implemented and verified | Banking + Week + BankUI | BankChecks | Personal savings and funded account transfers, configured loan and late fees |
| 14.9 | Credit facilities | Partially implemented | Implemented and verified | CompanyBooks + Administration + Ventures | SimulationTests / BankChecks | Site borrowing, secured retail line and term deposit |
| 14.10 | Loan interest | Partially implemented | Implemented and verified | Banking + Week + BankUI | BankChecks | Personal savings and funded account transfers, configured loan and late fees |
| 14.11 | Repayment schedules | Partially implemented | Implemented and verified | Banking + Week + BankUI | BankChecks | Personal savings and funded account transfers, configured loan and late fees |
| 14.12 | Creditworthiness | Partially implemented | Implemented and verified | Banking + Week + BankUI | BankChecks | Personal savings and funded account transfers, configured loan and late fees |
| 14.13 | Collateral | Partially implemented | Implemented and verified | CompanyBooks + Administration + Ventures | SimulationTests / BankChecks | Site borrowing, secured retail line and term deposit |
| 14.14 | Late-payment consequences | Partially implemented | Implemented and verified | Banking + Week + BankUI | BankChecks | Personal savings and funded account transfers, configured loan and late fees |
| 14.15 | Debt restructuring | Partially implemented | Implemented and verified | Banking + Week + BankUI | BankChecks | Personal savings and funded account transfers, configured loan and late fees |
| 14.16 | Loan eligibility should depend on income, existing debt, repayment history and business financial health. | Partially implemented | Partially implemented | Securities + Administration + Ventures | Markets / Credit | One share issuer and one bond issue |
| 14.17 | Replace guaranteed unrealistic investment returns with a configurable financial market simulation. | Partially implemented | Partially implemented | Securities + Administration + Ventures | Markets / Credit | One share issuer and one bond issue |
| 14.18 | Support appropriate investment categories such as deposits, bonds, shares and funds. | Partially implemented | Implemented and verified | Securities + Ventures | SimulationTests / BankChecks | Bond, share, deposit and fund fixtures |
| 14.19 | Riskier investments may gain or lose value. Deposits and contractual instruments should follow their defined simulated terms. | Partially implemented | Implemented and verified | Securities + Ventures | SimulationTests / BankChecks | Bond, share, deposit and fund fixtures |
| 14.20 | All financial mechanics use fictional in-game currency, not real-money financial services. | Partially implemented | Partially implemented | Securities + Administration + Ventures | Markets / Credit | One share issuer and one bond issue |

## 15. Taxation and business administration

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 15.1 | Implement a fictional, configurable taxation system. | Missing | Partially implemented | Administration + Securities + SimulationClock | Credit / Markets | Retail sales tax and ten industry licenses, limited filing options |
| 15.2 | Include: | Missing | Partially implemented | Administration + Securities + SimulationClock | Credit / Markets | Retail sales tax and ten industry licenses, limited filing options |
| 15.3 | Business registration | Missing | Partially implemented | Administration + Securities + SimulationClock | Credit / Markets | Retail sales tax and ten industry licenses, limited filing options |
| 15.4 | Business licenses | Missing | Implemented and verified | Securities | SimulationTests | Industry permits and retail tax |
| 15.5 | Sales taxes where applicable | Missing | Implemented and verified | Securities | SimulationTests | Industry permits and retail tax |
| 15.6 | Corporate income tax | Missing | Partially implemented | Administration + Securities + SimulationClock | Credit / Markets | Retail sales tax and ten industry licenses, limited filing options |
| 15.7 | Personal income tax | Missing | Implemented and verified | Administration + Banking | BankChecks | Personal and property assessment, deadlines and penalties |
| 15.8 | Property taxes | Missing | Implemented and verified | Administration + Banking | BankChecks | Personal and property assessment, deadlines and penalties |
| 15.9 | Filing deadlines | Missing | Implemented and verified | Administration + Banking | BankChecks | Personal and property assessment, deadlines and penalties |
| 15.10 | Late-payment penalties | Missing | Implemented and verified | Administration + Banking | BankChecks | Personal and property assessment, deadlines and penalties |
| 15.11 | Tax calculations must use appropriate accounting data. | Missing | Partially implemented | Administration + Securities + SimulationClock | Credit / Markets | Retail sales tax and ten industry licenses, limited filing options |
| 15.12 | Avoid implementing an unnecessarily complicated real-world legal system. Preserve realism without making gameplay frustrating. | Missing | Partially implemented | Administration + Securities + SimulationClock | Credit / Markets | Retail sales tax and ten industry licenses, limited filing options |

## 16. Business failure and recovery

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 16.1 | The player must be able to make bad decisions and experience meaningful consequences. | Partially implemented | Partially implemented | Receivership + Lifestyle | Bankruptcy / F | Site closure with owner guarantee, no debt discharge |
| 16.2 | Implement: | Partially implemented | Partially implemented | Receivership + Lifestyle | Bankruptcy / F | Site closure with owner guarantee, no debt discharge |
| 16.3 | Negative cash flow | Partially implemented | Implemented and verified | Banking + Administration + Operations | BankChecks / SimulationTests F | Personal loan arrears and cash shortfall |
| 16.4 | Excess inventory | Partially implemented | Partially implemented | Receivership + Lifestyle | Bankruptcy / F | Site closure with owner guarantee, no debt discharge |
| 16.5 | Unpaid invoices | Partially implemented | Implemented and verified | TradeCredit + SimulationClock | BusinessDay / DeskChecks | Overdue vendor invoice and employee resignation |
| 16.6 | Employee resignation | Partially implemented | Implemented and verified | TradeCredit + SimulationClock | BusinessDay / DeskChecks | Overdue vendor invoice and employee resignation |
| 16.7 | Loan defaults | Missing | Implemented and verified | Banking + Administration + Operations | BankChecks / SimulationTests F | Personal loan arrears and cash shortfall |
| 16.8 | Declining reputation | Partially implemented | Partially implemented | Receivership + Lifestyle | Bankruptcy / F | Site closure with owner guarantee, no debt discharge |
| 16.9 | Loss of customers | Partially implemented | Partially implemented | Receivership + Lifestyle | Bankruptcy / F | Site closure with owner guarantee, no debt discharge |
| 16.10 | Business closure | Partially implemented | Implemented and verified | Receivership + Lifestyle | SimulationTests | Site liquidation and return to employment |
| 16.11 | Bankruptcy | Missing | Implemented and verified | Receivership + Lifestyle | SimulationTests | Site liquidation and return to employment |
| 16.12 | Debt restructuring | Partially implemented | Implemented and verified | Banking + Administration + Operations | BankChecks / SimulationTests F | Personal loan arrears and cash shortfall |
| 16.13 | Asset liquidation | Missing | Implemented and verified | Receivership + Lifestyle | SimulationTests | Site liquidation and return to employment |
| 16.14 | Recovery opportunities | Partially implemented | Implemented and verified | Receivership + Lifestyle | SimulationTests | Site liquidation and return to employment |
| 16.15 | Bankruptcy should not automatically end the entire game. | Partially implemented | Implemented and verified | Receivership + Lifestyle | SimulationTests | Site liquidation and return to employment |
| 16.16 | Allow players to recover through employment, freelancing, restructuring, selling assets or starting a smaller business. | Partially implemented | Partially implemented | Receivership + Lifestyle | Bankruptcy / F | Site closure with owner guarantee, no debt discharge |
| 16.17 | Provide warnings before major financial problems become irreversible. | Partially implemented | Partially implemented | Receivership + Lifestyle | Bankruptcy / F | Site closure with owner guarantee, no debt discharge |

## 17. Business expansion and corporate ownership

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 17.1 | Allow players to own multiple businesses simultaneously. | Partially implemented | Implemented and verified | CompanyBooks + Group + Simulation | SimulationTests / BankChecks | 15-account year, acquisition, dated ownership, shared and isolated funding, transfer at cost |
| 17.2 | Every business must have independent: | Partially implemented | Partially implemented | Group + CompanyBooks + Network | Ownership / Branch | Limited to site accounts |
| 17.3 | Financial accounts | Partially implemented | Implemented and verified | CompanyBooks + Group + Simulation | SimulationTests / BankChecks | 15-account year, acquisition, dated ownership, shared and isolated funding, transfer at cost |
| 17.4 | Employees | Partially implemented | Partially implemented | Group + CompanyBooks + Network | Ownership / Branch | Limited to site accounts |
| 17.5 | Inventory or project resources | Partially implemented | Implemented and verified | CompanyBooks + Group + Simulation | SimulationTests / BankChecks | 15-account year, acquisition, dated ownership, shared and isolated funding, transfer at cost |
| 17.6 | Customers | Partially implemented | Partially implemented | Group + CompanyBooks + Network | Ownership / Branch | Limited to site accounts |
| 17.7 | Operating expenses | Partially implemented | Implemented and verified | CompanyBooks + Group + Simulation | SimulationTests / BankChecks | 15-account year, acquisition, dated ownership, shared and isolated funding, transfer at cost |
| 17.8 | Management | Partially implemented | Partially implemented | Group + CompanyBooks + Network | Ownership / Branch | Limited to site accounts |
| 17.9 | Reputation | Partially implemented | Partially implemented | Group + CompanyBooks + Network | Ownership / Branch | Limited to site accounts |
| 17.10 | Location | Partially implemented | Partially implemented | Group + CompanyBooks + Network | Ownership / Branch | Limited to site accounts |
| 17.11 | Performance reports | Partially implemented | Partially implemented | Group + CompanyBooks + Network | Ownership / Branch | Limited to site accounts |
| 17.12 | Support progression through: | Partially implemented | Partially implemented | Group + CompanyBooks + Network | Ownership / Branch | Limited to site accounts |
| 17.13 | Single shop | Partially implemented | Implemented and verified | CompanyBooks + Group + Simulation | SimulationTests / BankChecks | 15-account year, acquisition, dated ownership, shared and isolated funding, transfer at cost |
| 17.14 | Multiple branches | Partially implemented | Implemented and verified | Group + CompanyBooks + Network | Ownership / Branch | Limited to site accounts |
| 17.15 | Independent companies | Partially implemented | Implemented and verified | CompanyBooks + Group + Simulation | SimulationTests / BankChecks | 15-account year, acquisition, dated ownership, shared and isolated funding, transfer at cost |
| 17.16 | Regional expansion | Partially implemented | Implemented and verified | Group + CompanyBooks + Network | Ownership / Branch | Limited to site accounts |
| 17.17 | Franchise operations | Missing | Implemented and verified | Network + Operations | ProgressionChecks / SimulationTests | Franchise opening, internal POS and wholesale coffee transfer |
| 17.18 | Company acquisitions | Partially implemented | Implemented and verified | CompanyBooks + Group + Simulation | SimulationTests / BankChecks | 15-account year, acquisition, dated ownership, shared and isolated funding, transfer at cost |
| 17.19 | Subsidiaries | Missing | Implemented and verified | CompanyBooks + Group + Simulation | SimulationTests / BankChecks | 15-account year, acquisition, dated ownership, shared and isolated funding, transfer at cost |
| 17.20 | Holding company | Missing | Implemented and verified | CompanyBooks + Group + Simulation | SimulationTests / BankChecks | 15-account year, acquisition, dated ownership, shared and isolated funding, transfer at cost |
| 17.21 | Corporate headquarters | Missing | Implemented and verified | CompanyBooks + Group + Simulation | SimulationTests / BankChecks | 15-account year, acquisition, dated ownership, shared and isolated funding, transfer at cost |
| 17.22 | Implement consolidated financial reporting without double-counting intercompany transfers. | Partially implemented | Implemented and verified | CompanyBooks + Group + Simulation | SimulationTests / BankChecks | 15-account year, acquisition, dated ownership, shared and isolated funding, transfer at cost |
| 17.23 | Allow businesses to trade with one another. | Partially implemented | Implemented and verified | CompanyBooks + Group + Simulation | SimulationTests / BankChecks | 15-account year, acquisition, dated ownership, shared and isolated funding, transfer at cost |
| 17.24 | For example, the player's software company may develop an inventory management system for the player's retail chain, while the trading company supplies inventory. | Partially implemented | Implemented and verified | Network + Operations | ProgressionChecks / SimulationTests | Franchise opening, internal POS and wholesale coffee transfer |
| 17.25 | Internal transactions should use consistent accounting and must not create unlimited money. | Partially implemented | Implemented and verified | CompanyBooks + Group + Simulation | SimulationTests / BankChecks | 15-account year, acquisition, dated ownership, shared and isolated funding, transfer at cost |

## 18. Additional industries

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 18.1 | Design the architecture to support additional industries without rewriting the entire economic engine. | Missing | Partially implemented | Industries + SiteTeam + IndustryUI | Shifts / Industry | One optional specialist per sector |
| 18.2 | Introduce additional industries in controlled phases: | Missing | Partially implemented | Industries + SiteTeam + IndustryUI | Shifts / Industry | One optional specialist per sector |
| 18.3 | Restaurants and cafés | Missing | Implemented and verified | Industries + Hospitality + SiteTeam | HospitalityChecks + SimulationTests | Distinct operating loops, one specialist per sector |
| 18.4 | Logistics and transportation | Missing | Implemented and verified | Industries + Hospitality + SiteTeam | HospitalityChecks + SimulationTests | Distinct operating loops, one specialist per sector |
| 18.5 | Real estate | Missing | Implemented and verified | Industries + Hospitality + SiteTeam | HospitalityChecks + SimulationTests | Distinct operating loops, one specialist per sector |
| 18.6 | Manufacturing | Missing | Implemented and verified | Industries + Hospitality + SiteTeam | HospitalityChecks + SimulationTests | Distinct operating loops, one specialist per sector |
| 18.7 | Construction | Missing | Implemented and verified | Industries + Hospitality + SiteTeam | HospitalityChecks + SimulationTests | Distinct operating loops, one specialist per sector |
| 18.8 | Fashion retail | Missing | Implemented and verified | Industries + Hospitality + SiteTeam | HospitalityChecks + SimulationTests | Distinct operating loops, one specialist per sector |
| 18.9 | Fitness centers | Missing | Implemented and verified | Industries + Hospitality + SiteTeam | HospitalityChecks + SimulationTests | Distinct operating loops, one specialist per sector |
| 18.10 | Automobile services | Missing | Implemented and verified | Industries + Hospitality + SiteTeam | HospitalityChecks + SimulationTests | Distinct operating loops, one specialist per sector |
| 18.11 | Technology products | Missing | Implemented and verified | Industries + Hospitality + SiteTeam | HospitalityChecks + SimulationTests | Distinct operating loops, one specialist per sector |
| 18.12 | Hospitality | Missing | Implemented and verified | Industries + Hospitality + SiteTeam | HospitalityChecks + SimulationTests | Distinct operating loops, one specialist per sector |
| 18.13 | Each industry must have distinct operating mechanics. | Missing | Implemented and verified | Industries + Hospitality + SiteTeam | HospitalityChecks + SimulationTests | Distinct operating loops, one specialist per sector |
| 18.14 | A restaurant should manage ingredients, food preparation, tables and hygiene. A logistics company should manage vehicles, routes, deliveries and fuel. | Missing | Implemented and verified | Industries + Hospitality + SiteTeam | HospitalityChecks + SimulationTests | Distinct operating loops, one specialist per sector |
| 18.15 | Do not create ten superficial businesses that behave identically. | Missing | Partially implemented | Industries + SiteTeam + IndustryUI | Shifts / Industry | One optional specialist per sector |
| 18.16 | Complete retail, software and trading as deep, fully interconnected systems before expanding the remaining industries. | Missing | Partially implemented | Industries + SiteTeam + IndustryUI | Shifts / Industry | Expanded before all core depth was complete |

## 19. Employment and career progression

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 19.1 | Preserve the existing employment activities and expand them into meaningful career paths. | Partially implemented | Partially implemented | Lifestyle + CareerUI | Career | Only first five payouts tested |
| 19.2 | Support: | Partially implemented | Partially implemented | Lifestyle + CareerUI | Career | Only first five payouts tested |
| 19.3 | Supermarket employment | Implemented and verified | Implemented and verified | Week + SimulationClock | SimulationTests / LifeChecks | First five jobs via gameplay API, three seeded task completions |
| 19.4 | Delivery and courier work | Implemented and verified | Implemented and verified | Week + SimulationClock | SimulationTests / LifeChecks | First five jobs via gameplay API, three seeded task completions |
| 19.5 | Café employment | Implemented and verified | Implemented and verified | Week + SimulationClock | SimulationTests / LifeChecks | First five jobs via gameplay API, three seeded task completions |
| 19.6 | Banking employment | Implemented and verified | Implemented and verified | Week + SimulationClock | SimulationTests / LifeChecks | First five jobs via gameplay API, three seeded task completions |
| 19.7 | Property agency work | Implemented and verified | Implemented and verified | Week + SimulationClock | SimulationTests / LifeChecks | First five jobs via gameplay API, three seeded task completions |
| 19.8 | Software development | Partially implemented | Implemented and verified | Lifestyle + SimulationClock | ProgressionChecks | Four advanced careers with successful and failed assignments, first promotion |
| 19.9 | Freelancing | Partially implemented | Implemented and verified | Lifestyle + SimulationClock | ProgressionChecks | Four advanced careers with successful and failed assignments, first promotion |
| 19.10 | Sales | Partially implemented | Implemented and verified | Lifestyle + SimulationClock | ProgressionChecks | Four advanced careers with successful and failed assignments, first promotion |
| 19.11 | Management | Partially implemented | Implemented and verified | Lifestyle + SimulationClock | ProgressionChecks | Four advanced careers with successful and failed assignments, first promotion |
| 19.12 | Each job should have: | Partially implemented | Partially implemented | Lifestyle + CareerUI | Career | Only first five payouts tested |
| 19.13 | Skill requirements | Partially implemented | Partially implemented | Lifestyle + CareerUI | Career | Only first five payouts tested |
| 19.14 | Working hours | Partially implemented | Partially implemented | Lifestyle + CareerUI | Career | Only first five payouts tested |
| 19.15 | Salary | Partially implemented | Partially implemented | Lifestyle + CareerUI | Career | Only first five payouts tested |
| 19.16 | Tasks | Partially implemented | Partially implemented | Lifestyle + CareerUI | Career | Only first five payouts tested |
| 19.17 | Performance evaluation | Partially implemented | Implemented and verified | Lifestyle + SimulationClock | ProgressionChecks | Four advanced careers with successful and failed assignments, first promotion |
| 19.18 | Experience rewards | Partially implemented | Implemented and verified | Lifestyle + SimulationClock | ProgressionChecks | Four advanced careers with successful and failed assignments, first promotion |
| 19.19 | Promotion opportunities | Partially implemented | Implemented and verified | Lifestyle + SimulationClock | ProgressionChecks | Four advanced careers with successful and failed assignments, first promotion |
| 19.20 | Players should acquire knowledge and experience that directly improve their future business operations. | Partially implemented | Partially implemented | Lifestyle + CareerUI | Career | Only first five payouts tested |
| 19.21 | A player who has worked in retail should have advantages in inventory and store management. A player with software experience should be better at project estimation and development. | Partially implemented | Partially implemented | Lifestyle + CareerUI | Career | Only first five payouts tested |

## 20. Player skills and progression

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 20.1 | Implement a skill-based progression system. | Partially implemented | Partially implemented | Operations | A | Partial skill effects |
| 20.2 | Skill categories: | Partially implemented | Partially implemented | Operations | A | Partial skill effects |
| 20.3 | Sales | Partially implemented | Implemented and verified | Operations + OperationsUI | ProgressionChecks | Ten training actions with skill and cost assertions |
| 20.4 | Negotiation | Partially implemented | Implemented and verified | Operations + OperationsUI | ProgressionChecks | Ten training actions with skill and cost assertions |
| 20.5 | Financial management | Partially implemented | Implemented and verified | Operations + OperationsUI | ProgressionChecks | Ten training actions with skill and cost assertions |
| 20.6 | Marketing | Partially implemented | Implemented and verified | Operations + OperationsUI | ProgressionChecks | Ten training actions with skill and cost assertions |
| 20.7 | Leadership | Partially implemented | Implemented and verified | Operations + OperationsUI | ProgressionChecks | Ten training actions with skill and cost assertions |
| 20.8 | Software development | Partially implemented | Implemented and verified | Operations + OperationsUI | ProgressionChecks | Ten training actions with skill and cost assertions |
| 20.9 | Operations | Partially implemented | Implemented and verified | Operations + OperationsUI | ProgressionChecks | Ten training actions with skill and cost assertions |
| 20.10 | Investment knowledge | Implemented but unverified | Implemented and verified | Operations + OperationsUI | ProgressionChecks | Ten training actions with skill and cost assertions |
| 20.11 | Communication | Partially implemented | Implemented and verified | Operations + OperationsUI | ProgressionChecks | Ten training actions with skill and cost assertions |
| 20.12 | Strategic planning | Partially implemented | Implemented and verified | Operations + OperationsUI | ProgressionChecks | Ten training actions with skill and cost assertions |
| 20.13 | Skills should improve through employment, training, education and practical experience. | Partially implemented | Partially implemented | Operations | A | Partial skill effects |
| 20.14 | Progression should unlock new business opportunities based on a combination of: | Partially implemented | Partially implemented | Operations | A | Partial skill effects |
| 20.15 | Capital | Partially implemented | Partially implemented | Operations | A | Partial skill effects |
| 20.16 | Experience | Partially implemented | Partially implemented | Operations | A | Partial skill effects |
| 20.17 | Reputation | Partially implemented | Partially implemented | Operations | A | Partial skill effects |
| 20.18 | Skills | Partially implemented | Partially implemented | Operations | A | Partial skill effects |
| 20.19 | Relationships | Partially implemented | Partially implemented | Operations | A | Partial skill effects |
| 20.20 | Financial stability | Partially implemented | Partially implemented | Operations | A | Partial skill effects |
| 20.21 | Avoid progression that depends exclusively on accumulated money. | Partially implemented | Partially implemented | Operations | A | Partial skill effects |

## 21. Life simulation

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 21.1 | The player must have a life outside business. | Partially implemented | Partially implemented | Lifestyle + SimulationClock | Career | No clothing purchase system |
| 21.2 | Implement: | Partially implemented | Partially implemented | Lifestyle + SimulationClock | Career | No clothing purchase system |
| 21.3 | Hunger | Missing | Implemented and verified | RestPlan + Lifestyle + Wardrobe + SimulationClock | LifeChecks / SimulationTests | Apartment, studio rental, van, workout, recreation and one night of freelance work. Clothing covers jacket colors |
| 21.4 | Energy | Partially implemented | Implemented and verified | RestPlan + Lifestyle + Wardrobe + SimulationClock | LifeChecks / SimulationTests | Apartment, studio rental, van, workout, recreation and one night of freelance work. Clothing covers jacket colors |
| 21.5 | Health | Missing | Implemented and verified | RestPlan + Lifestyle + Wardrobe + SimulationClock | LifeChecks / SimulationTests | Apartment, studio rental, van, workout, recreation and one night of freelance work. Clothing covers jacket colors |
| 21.6 | Sleep | Partially implemented | Implemented and verified | RestPlan + Lifestyle + Wardrobe + SimulationClock | LifeChecks / SimulationTests | Apartment, studio rental, van, workout, recreation and one night of freelance work. Clothing covers jacket colors |
| 21.7 | Stress | Missing | Implemented and verified | RestPlan + Lifestyle + Wardrobe + SimulationClock | LifeChecks / SimulationTests | Apartment, studio rental, van, workout, recreation and one night of freelance work. Clothing covers jacket colors |
| 21.8 | Fitness | Missing | Implemented and verified | RestPlan + Lifestyle + Wardrobe + SimulationClock | LifeChecks / SimulationTests | Apartment, studio rental, van, workout, recreation and one night of freelance work. Clothing covers jacket colors |
| 21.9 | Personal relationships | Partially implemented | Partially implemented | Lifestyle + SimulationClock | Career | No clothing purchase system |
| 21.10 | Personal expenses | Partially implemented | Implemented and verified | RestPlan + Lifestyle + Wardrobe + SimulationClock | LifeChecks / SimulationTests | Apartment, studio rental, van, workout, recreation and one night of freelance work. Clothing covers jacket colors |
| 21.11 | Clothing | Partially implemented | Implemented and verified | RestPlan + Lifestyle + Wardrobe + SimulationClock | LifeChecks / SimulationTests | Apartment, studio rental, van, workout, recreation and one night of freelance work. Clothing covers jacket colors |
| 21.12 | Housing | Partially implemented | Implemented and verified | RestPlan + Lifestyle + Wardrobe + SimulationClock | LifeChecks / SimulationTests | Apartment, studio rental, van, workout, recreation and one night of freelance work. Clothing covers jacket colors |
| 21.13 | Transportation | Partially implemented | Implemented and verified | RestPlan + Lifestyle + Wardrobe + SimulationClock | LifeChecks / SimulationTests | Apartment, studio rental, van, workout, recreation and one night of freelance work. Clothing covers jacket colors |
| 21.14 | Recreation | Partially implemented | Implemented and verified | RestPlan + Lifestyle + Wardrobe + SimulationClock | LifeChecks / SimulationTests | Apartment, studio rental, van, workout, recreation and one night of freelance work. Clothing covers jacket colors |
| 21.15 | Poor sleep and excessive work should reduce productivity. | Partially implemented | Implemented and verified | RestPlan + Lifestyle + Wardrobe + SimulationClock | LifeChecks / SimulationTests | Apartment, studio rental, van, workout, recreation and one night of freelance work. Clothing covers jacket colors |
| 21.16 | Good health, rest and training should improve performance. | Partially implemented | Partially implemented | Lifestyle + SimulationClock | Career | No clothing purchase system |
| 21.17 | Allow players to rent or purchase apartments, furnish homes, purchase vehicles and improve their lifestyle. | Partially implemented | Implemented and verified | RestPlan + Lifestyle + Wardrobe + SimulationClock | LifeChecks / SimulationTests | Apartment, studio rental, van, workout, recreation and one night of freelance work. Clothing covers jacket colors |
| 21.18 | Personal expenses must affect personal finances, not automatically become business expenses. | Partially implemented | Implemented and verified | RestPlan + Lifestyle + Wardrobe + SimulationClock | LifeChecks / SimulationTests | Apartment, studio rental, van, workout, recreation and one night of freelance work. Clothing covers jacket colors |
| 21.19 | Keep life simulation balanced so it supports entrepreneurship rather than becoming repetitive maintenance. | Partially implemented | Partially implemented | Lifestyle + SimulationClock | Career | No clothing purchase system |

## 22. NPC simulation and relationships

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 22.1 | Implement the original NPC roster and their intended gameplay roles. | Partially implemented | Partially implemented | RoomCrew + VenueScene + TownWorld | Guest checkout / Desk operations | Two visitors and visible specialist shifts, no full commute |
| 22.2 | NPCs should have: | Partially implemented | Partially implemented | RoomCrew + VenueScene + TownWorld | Guest checkout / Desk operations | Two visitors and visible specialist shifts, no full commute |
| 22.3 | Persistent identities | Partially implemented | Partially implemented | RoomCrew + VenueScene + TownWorld | Guest checkout / Desk operations | Two visitors and visible specialist shifts, no full commute |
| 22.4 | Daily routines | Partially implemented | Partially implemented | RoomCrew + VenueScene + TownWorld | Guest checkout / Desk operations | Two visitors and visible specialist shifts, no full commute |
| 22.5 | Employment | Partially implemented | Partially implemented | RoomCrew + VenueScene + TownWorld | Guest checkout / Desk operations | Two visitors and visible specialist shifts, no full commute |
| 22.6 | Business relationships | Partially implemented | Partially implemented | RoomCrew + VenueScene + TownWorld | Guest checkout / Desk operations | Two visitors and visible specialist shifts, no full commute |
| 22.7 | Personal preferences | Partially implemented | Partially implemented | RoomCrew + VenueScene + TownWorld | Guest checkout / Desk operations | Two visitors and visible specialist shifts, no full commute |
| 22.8 | Reputation | Partially implemented | Partially implemented | RoomCrew + VenueScene + TownWorld | Guest checkout / Desk operations | Two visitors and visible specialist shifts, no full commute |
| 22.9 | Relationship history | Partially implemented | Partially implemented | RoomCrew + VenueScene + TownWorld | Guest checkout / Desk operations | Two visitors and visible specialist shifts, no full commute |
| 22.10 | Relevant dialogue | Partially implemented | Partially implemented | RoomCrew + VenueScene + TownWorld | Guest checkout / Desk operations | Two visitors and visible specialist shifts, no full commute |
| 22.11 | Individual goals | Partially implemented | Partially implemented | Planning + Week | Call and checkout fixtures | Current customer intentions only, no independent life plans |
| 22.12 | Connect NPCs to employment, businesses, suppliers, customers, competitors and service providers. | Partially implemented | Partially implemented | RoomCrew + VenueScene + TownWorld | Guest checkout / Desk operations | Two visitors and visible specialist shifts, no full commute |
| 22.13 | Existing characters such as Shyamlal, Meera, Arjun and Kavya should have meaningful roles rather than functioning only as static dialogue triggers. | Partially implemented | Partially implemented | RoomCrew + VenueScene + TownWorld | Guest checkout / Desk operations | Two visitors and visible specialist shifts, no full commute |
| 22.14 | Relationships should influence referrals, negotiations, employment opportunities and partnerships. | Partially implemented | Partially implemented | RoomCrew + VenueScene + TownWorld | Guest checkout / Desk operations | Two visitors and visible specialist shifts, no full commute |

## 23. City and physical business interaction

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 23.1 | Continue developing the existing city rather than replacing it with a menu-only simulator. | Partially implemented | Partially implemented | Workplace + FloorPlan + VenueWalk | Venue walkthrough | Distinct layouts inside a common shell, no crowd solver |
| 23.2 | Provide functional locations including: | Partially implemented | Partially implemented | Workplace + FloorPlan + VenueWalk | Venue walkthrough | Distinct layouts inside a common shell, no crowd solver |
| 23.3 | Player home | Partially implemented | Partially implemented | District + Stockroom + Apartment | Windows | Scripted route |
| 23.4 | Retail shops | Partially implemented | Partially implemented | District + Stockroom + Apartment | Windows | Scripted route |
| 23.5 | Supermarkets | Partially implemented | Partially implemented | District + Stockroom + Apartment | Windows | Scripted route |
| 23.6 | Banks | Partially implemented | Partially implemented | Workplace + FloorPlan + VenueWalk | Desk operations | Distinct layouts inside a common shell, no crowd solver |
| 23.7 | Software offices | Partially implemented | Partially implemented | Workplace + FloorPlan + VenueWalk | Desk operations | Distinct layouts inside a common shell, no crowd solver |
| 23.8 | Supplier warehouses | Partially implemented | Partially implemented | Workplace + FloorPlan + VenueWalk | Desk operations | Distinct layouts inside a common shell, no crowd solver |
| 23.9 | Cafés and restaurants | Partially implemented | Partially implemented | Workplace + FloorPlan + VenueWalk | Venue walkthrough | Distinct layouts inside a common shell, no crowd solver |
| 23.10 | Commercial properties | Missing | Partially implemented | Workplace + FloorPlan + VenueWalk | Venue walkthrough | Distinct layouts inside a common shell, no crowd solver |
| 23.11 | Training centers | Missing | Partially implemented | Workplace + FloorPlan + VenueWalk | Venue walkthrough | Distinct layouts inside a common shell, no crowd solver |
| 23.12 | Business districts | Partially implemented | Partially implemented | Workplace + FloorPlan + VenueWalk | Venue walkthrough | Street addresses only |
| 23.13 | Implement navigation, enterable interiors, NPC schedules, appropriate collision handling, day/night lighting and transport where relevant. | Partially implemented | Partially implemented | Workplace + FloorPlan + VenueWalk | Venue walkthrough | Distinct layouts inside a common shell, no crowd solver |
| 23.14 | The city must support actual economic activity. | Partially implemented | Partially implemented | Workplace + FloorPlan + VenueWalk | Venue walkthrough | Distinct layouts inside a common shell, no crowd solver |
| 23.15 | For example, visiting a supplier should allow negotiations and purchase orders. Visiting a bank should allow financing and repayment. Visiting an office should allow client meetings and employee management. | Partially implemented | Partially implemented | Workplace + FloorPlan + VenueWalk | Desk operations | Distinct layouts inside a common shell, no crowd solver |
| 23.16 | Use efficient navigation, object pooling and appropriate mobile performance budgets. | Partially implemented | Partially implemented | Workplace + FloorPlan + VenueWalk | Venue walkthrough | Device profiling outstanding |

## 24. Dynamic events and meaningful decisions

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 24.1 | Introduce events that affect the simulation: | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |
| 24.2 | Supplier shortages | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |
| 24.3 | Employee resignation | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |
| 24.4 | Customer complaints | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |
| 24.5 | Equipment breakdown | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |
| 24.6 | Unexpected expenses | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |
| 24.7 | Large client opportunities | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |
| 24.8 | Competitor expansion | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |
| 24.9 | Seasonal sales | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |
| 24.10 | Economic downturn | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |
| 24.11 | Delayed payments | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |
| 24.12 | Increased rent | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |
| 24.13 | New market opportunities | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |
| 24.14 | Events should have causes, consequences and possible player responses. | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |
| 24.15 | Avoid arbitrary punishments that cannot be anticipated or mitigated. | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |
| 24.16 | Provide news, forecasts and warning indicators where appropriate. | Partially implemented | Partially implemented | Simulation | I | Seeded conditions only |

## 25. Offline business simulation

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 25.1 | Preserve offline-first gameplay. | Partially implemented | Partially implemented | SimulationClock | H | No replay during interior work |
| 25.2 | Businesses with sufficient employees, inventory, operating capital and management should continue limited operations while the player is away. | Partially implemented | Implemented and verified | AwayReport + SimulationClock | AwayChecks + RestartChecks | Seeded store simulation, paused inside active jobs |
| 25.3 | Calculate offline activity using the same economic rules as active gameplay. | Partially implemented | Implemented and verified | AwayReport + SimulationClock | AwayChecks + RestartChecks | Seeded store simulation, paused inside active jobs |
| 25.4 | Account for: | Partially implemented | Partially implemented | SimulationClock | H | No replay during interior work |
| 25.5 | Business operating hours | Partially implemented | Implemented and verified | AwayReport + SimulationClock | AwayChecks + RestartChecks | Seeded store simulation, paused inside active jobs |
| 25.6 | Employee availability | Partially implemented | Implemented and verified | AwayReport + SimulationClock | AwayChecks + RestartChecks | Seeded store simulation, paused inside active jobs |
| 25.7 | Inventory consumption | Partially implemented | Implemented and verified | AwayReport + SimulationClock | AwayChecks + RestartChecks | Seeded store simulation, paused inside active jobs |
| 25.8 | Customer demand | Partially implemented | Implemented and verified | AwayReport + SimulationClock | AwayChecks + RestartChecks | Seeded store simulation, paused inside active jobs |
| 25.9 | Operating expenses | Partially implemented | Implemented and verified | AwayReport + SimulationClock | AwayChecks + RestartChecks | Seeded store simulation, paused inside active jobs |
| 25.10 | Cash availability | Partially implemented | Implemented and verified | AwayReport + SimulationClock | AwayChecks + RestartChecks | Seeded store simulation, paused inside active jobs |
| 25.11 | Pending deliveries | Partially implemented | Implemented and verified | AwayReport + SimulationClock | AwayChecks + RestartChecks | Seeded store simulation, paused inside active jobs |
| 25.12 | Use a configurable offline simulation cap to preserve game balance. | Partially implemented | Implemented and verified | AwayReport + SimulationClock | AwayChecks + RestartChecks | Seeded store simulation, paused inside active jobs |
| 25.13 | Prevent: | Partially implemented | Partially implemented | SimulationClock | H | No replay during interior work |
| 25.14 | Duplicate offline rewards | Partially implemented | Implemented and verified | AwayReport + SimulationClock | AwayChecks + RestartChecks | Seeded store simulation, paused inside active jobs |
| 25.15 | Clock rollback exploits | Partially implemented | Implemented and verified | AwayReport + SimulationClock | AwayChecks + RestartChecks | Seeded store simulation, paused inside active jobs |
| 25.16 | Negative inventory | Partially implemented | Implemented and verified | AwayReport + SimulationClock | AwayChecks + RestartChecks | Seeded store simulation, paused inside active jobs |
| 25.17 | Repeated settlement of the same transactions | Partially implemented | Implemented and verified | AwayReport + SimulationClock | AwayChecks + RestartChecks | Seeded store simulation, paused inside active jobs |
| 25.18 | Unlimited passive income | Partially implemented | Partially implemented | SimulationClock | H | No replay during interior work |
| 25.19 | Offline operations must not generate sales when required stock or employees are unavailable. | Partially implemented | Implemented and verified | AwayReport + SimulationClock | AwayChecks + RestartChecks | Seeded store simulation, paused inside active jobs |

## 26. User interface and management dashboards

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 26.1 | Create a professional, mobile-friendly business management interface that respects the original reference boards. | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.2 | Required screens include: | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.3 | Player dashboard | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.4 | Business portfolio | Implemented but unverified | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.5 | Individual business dashboard | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.6 | Inventory management | Implemented and verified | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.7 | Supplier management | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.8 | CRM | Implemented but unverified | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.9 | Sales pipeline | Missing | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.10 | Employee management | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.11 | Project management | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.12 | Financial statements | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.13 | Banking | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.14 | Marketing | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.15 | Market analysis | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.16 | Business expansion | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.17 | Property management | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.18 | Skills and progression | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.19 | Notifications | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.20 | Settings | Implemented but unverified | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.21 | Show charts for revenue, expenses, profit, cash flow, customer growth, inventory, market share and employee performance. | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.22 | All displayed values must come from the actual simulation state. | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.23 | Do not create decorative dashboards with fake statistics. | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.24 | Provide clear touch targets, responsive layouts, readable typography, tooltips and confirmation for major financial decisions. | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |
| 26.25 | Use an appropriate production UI framework rather than extending temporary debug interfaces indefinitely. | Partially implemented | Partially implemented | OperationsUI + LedgerUI | Windows | Portrait sample only |

## 27. Character and visual quality

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 27.1 | Preserve all original character reference images and visual requirements. | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.2 | The previous character audit identified shortcomings in facial anatomy, hair, clothing, expressions, movement and mobile optimization. | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.3 | Continue the existing Blender refinement workflow for Sushil and Shyamlal. | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.4 | Requirements: | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.5 | Individually designed facial anatomy | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.6 | Distinct body proportions | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.7 | Proper facial topology | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.8 | Independent eyes and eyelids | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.9 | Natural facial expressions | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.10 | Realistic hair and facial hair | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.11 | Appropriate clothing deformation | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.12 | Professional skeletal animation | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.13 | Natural walking and gestures | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.14 | Mobile-optimized meshes and textures | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.15 | Appropriate LODs | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.16 | Provide side-by-side reference comparisons before integrating the revised characters into Unity. | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.17 | Do not claim exact reference likeness without visual approval. | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |
| 27.18 | Do not block independent business simulation development while character approval is pending. | Partially implemented | Partially implemented | P0/V5/refine.py | Visual | Model approval pending |

## 28. Technical architecture and performance

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 28.1 | Maintain compatibility with the existing Unity project version unless an upgrade is justified and approved. | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.2 | Evaluate and implement appropriate production technologies, including: | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.3 | Modular C# architecture | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.4 | ScriptableObject-based definitions | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.5 | Unity Input System | Missing | Partially implemented | Simulation + RunState | I | No device profile |
| 28.6 | Animator controllers and blend trees | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.7 | Unity Humanoid rigs where appropriate | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.8 | AI Navigation | Missing | Partially implemented | Simulation + RunState | I | No device profile |
| 28.9 | URP mobile rendering where appropriate | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.10 | Prefab-based asset organization | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.11 | Scene management | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.12 | Object pooling | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.13 | LOD systems | Missing | Partially implemented | Simulation + RunState | I | No device profile |
| 28.14 | Texture compression | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.15 | Efficient serialization | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.16 | Versioned save files | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.17 | Avoid unnecessary external paid services. | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.18 | The game must remain playable without internet access. | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.19 | Do not perform expensive simulation calculations for every NPC every rendered frame. Use scheduled simulation ticks and aggregate background operations where appropriate. | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |
| 28.20 | Profile actual device performance before declaring optimization complete. | Partially implemented | Partially implemented | Simulation + RunState | I | No device profile |

## 29. Save system and data integrity

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 29.1 | Implement a robust, versioned save system. | Partially implemented | Partially implemented | RunState + Simulation | H / Mixed | Fixture coverage only |
| 29.2 | Persist: | Partially implemented | Partially implemented | RunState + Simulation | H / Mixed | Fixture coverage only |
| 29.3 | Player state | Partially implemented | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.4 | Personal finances | Partially implemented | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.5 | All businesses | Partially implemented | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.6 | Employees | Partially implemented | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.7 | Customers | Partially implemented | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.8 | CRM records | Implemented but unverified | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.9 | Inventory | Partially implemented | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.10 | Contracts | Partially implemented | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.11 | Financial transactions | Partially implemented | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.12 | Loans | Implemented but unverified | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.13 | Investments | Implemented but unverified | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.14 | Economic state | Partially implemented | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.15 | Competitors | Partially implemented | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.16 | NPC relationships | Partially implemented | Partially implemented | RunState + Simulation | H / Mixed | Fixture coverage only |
| 29.17 | Progression | Partially implemented | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.18 | Simulation clock | Partially implemented | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.19 | Pending events | Partially implemented | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |
| 29.20 | Support atomic save writes, backups, integrity checks and migration of existing saves. | Partially implemented | Implemented and verified | RunState | SimulationTests H + RestartChecks | Version 1 fixture, temporary files and separate desktop editor processes |
| 29.21 | Test corrupted saves, interrupted writes, application termination and unexpected restarts. | Partially implemented | Implemented and verified | RunState | SimulationTests H + RestartChecks | Version 1 fixture, temporary files and separate desktop editor processes |
| 29.22 | Ensure no transaction can be applied twice after loading. | Partially implemented | Partially implemented | RunState + Simulation | H / Mixed | Fixture coverage only |
| 29.23 | Never overwrite the user's existing production save during automated testing. | Partially implemented | Implemented and verified | Simulation + Week | Verification + RestartChecks | Isolated save across three Unity editor processes |

## 30. Development phases

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 30.1 | Execute the following phases sequentially, with independently testable checkpoints. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.2 | Inspect the latest unfinished changes. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.3 | Resolve compilation errors. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.4 | Verify existing gameplay. | Partially implemented | Implemented and verified | MASTER_IMPLEMENTATION_PLAN.md | A–I | Within documented test scope |
| 30.5 | Create a baseline build. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.6 | Establish the requirement traceability matrix. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.7 | Implement the shared simulation clock. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.8 | Build the economic engine. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.9 | Implement accounting. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.10 | Introduce persistent entities. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.11 | Upgrade save architecture. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.12 | Correct artificial business logic. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.13 | Complete retail. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.14 | Complete software development company. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.15 | Complete trading and wholesale. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.16 | Integrate all three with shared finance, CRM and economy systems. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.17 | Complete marketing. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.18 | Complete HR. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.19 | Complete competitors. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.20 | Complete suppliers. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.21 | Complete banking and investments. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.22 | Implement bankruptcy and recovery. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.23 | Multiple business ownership. | Implemented but unverified | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.24 | Branch management. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.25 | Corporate structure. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.26 | Career progression. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.27 | Player skills. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.28 | Life simulation. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.29 | Dynamic events. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.30 | Functional city locations. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.31 | NPC routines. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.32 | Complete management UI. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.33 | Audio and feedback. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.34 | Approved character integration. | Partially implemented | Blocked | MASTER_IMPLEMENTATION_PLAN.md | Pending | Await comparison approval |
| 30.35 | Additional industries according to the original roadmap. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.36 | Automated tests. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.37 | Windows gameplay testing. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.38 | Android builds. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.39 | Physical device testing. | Partially implemented | Blocked | MASTER_IMPLEMENTATION_PLAN.md | Pending | No ADB target |
| 30.40 | Performance optimization. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.41 | Regression testing. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.42 | Final requirement audit. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |
| 30.43 | Do not stop after producing a development plan. Implement the actual systems, integrate them into gameplay and verify them. | Partially implemented | Partially implemented | MASTER_IMPLEMENTATION_PLAN.md | A–I | Phase gates remain open |

## 31. Mandatory acceptance tests

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 31.1 | At minimum, demonstrate the following scenarios: | Partially implemented | Partially implemented | Editor/SimulationTests | QA | See scenario scope |
| 31.2 | Start a new game, obtain employment, earn money, develop skills, save capital and establish a first business. | Partially implemented | Implemented and verified | Editor/SimulationTests | A | Within documented test scope |
| 31.3 | Purchase stock, configure prices, attract customers, hire employees, pay expenses, calculate profit and replenish inventory. | Partially implemented | Partially implemented | Editor/SimulationTests | B | See scenario scope |
| 31.4 | Acquire a lead, negotiate a contract, hire developers, assign tasks, complete development, test, deliver, collect payment and obtain a maintenance contract. | Partially implemented | Partially implemented | Editor/SimulationTests | C | See scenario scope |
| 31.5 | Purchase inventory, negotiate with suppliers, manage transportation and storage, sell products and experience both profitable and unprofitable trades. | Partially implemented | Partially implemented | Editor/SimulationTests | D | See scenario scope |
| 31.6 | Operate retail, software and trading businesses simultaneously. Delegate responsibilities to managers and review consolidated finances. | Partially implemented | Partially implemented | Editor/SimulationTests | E | See scenario scope |
| 31.7 | Experience negative cash flow, delayed payments, debt and employee expenses. Recover through restructuring or additional employment. | Partially implemented | Partially implemented | Editor/SimulationTests | F | See scenario scope |
| 31.8 | Demonstrate that a competitor's pricing, marketing or service improvements affect actual customer choices and market share. | Partially implemented | Partially implemented | Editor/SimulationTests | G | See scenario scope |
| 31.9 | Save, terminate, reopen and verify all business state. Confirm that offline income and financial transactions are not duplicated. | Partially implemented | Implemented and verified | Editor/RestartChecks + Editor/SimulationTests | RestartChecks / I | Seeded simulations and desktop editor restart |
| 31.10 | Run automated simulations covering at least 7, 30, 90 and 365 in-game days using multiple deterministic seeds. | Partially implemented | Implemented and verified | Editor/SimulationTests | I | Within documented test scope |
| 31.11 | Check: | Partially implemented | Partially implemented | Editor/SimulationTests | QA | See scenario scope |
| 31.12 | Accounting consistency | Partially implemented | Implemented and verified | Editor/RestartChecks + Editor/SimulationTests | RestartChecks / I | Seeded simulations and desktop editor restart |
| 31.13 | Inventory integrity | Partially implemented | Implemented and verified | Editor/RestartChecks + Editor/SimulationTests | RestartChecks / I | Seeded simulations and desktop editor restart |
| 31.14 | Sustainable economic behaviour | Partially implemented | Partially implemented | Editor/SimulationTests | QA | See scenario scope |
| 31.15 | Business profitability | Partially implemented | Partially implemented | Editor/SimulationTests | QA | See scenario scope |
| 31.16 | Competitor behaviour | Partially implemented | Partially implemented | Editor/SimulationTests | QA | See scenario scope |
| 31.17 | Progression balance | Partially implemented | Partially implemented | Editor/SimulationTests | QA | See scenario scope |
| 31.18 | Inflation effects | Partially implemented | Partially implemented | Editor/SimulationTests | QA | See scenario scope |
| 31.19 | Save compatibility | Partially implemented | Partially implemented | Editor/SimulationTests | QA | See scenario scope |
| 31.20 | Absence of unlimited money exploits | Partially implemented | Partially implemented | Editor/SimulationTests | QA | See scenario scope |
| 31.21 | If the Samsung Galaxy S25 Ultra is connected and ADB-authorized, install a separate test build and verify: | Partially implemented | Blocked | Editor/SimulationTests | Pending | No ADB target |
| 31.22 | Touch controls | Partially implemented | Blocked | Editor/SimulationTests | Pending | No ADB target |
| 31.23 | UI responsiveness | Partially implemented | Blocked | Editor/SimulationTests | Pending | No ADB target |
| 31.24 | Business management workflows | Partially implemented | Blocked | Editor/SimulationTests | Pending | No ADB target |
| 31.25 | Save and reload | Partially implemented | Blocked | Editor/SimulationTests | Pending | No ADB target |
| 31.26 | Application backgrounding | Partially implemented | Blocked | Editor/SimulationTests | Pending | No ADB target |
| 31.27 | Offline operation | Partially implemented | Blocked | Editor/SimulationTests | Pending | No ADB target |
| 31.28 | Frame rate | Partially implemented | Blocked | Editor/SimulationTests | Pending | No ADB target |
| 31.29 | Memory consumption | Partially implemented | Blocked | Editor/SimulationTests | Pending | No ADB target |
| 31.30 | Thermal behaviour | Blocked | Blocked | Editor/SimulationTests | Pending | No ADB target |
| 31.31 | Battery consumption | Blocked | Blocked | Editor/SimulationTests | Pending | No ADB target |
| 31.32 | At least 30 minutes of continuous gameplay | Blocked | Blocked | Editor/SimulationTests | Pending | No ADB target |
| 31.33 | If the device is unavailable, mark hardware-dependent tests as blocked rather than passed. | Partially implemented | Implemented and verified | Editor/SimulationTests | ADB | Within documented test scope |

## 32. Development discipline

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 32.1 | Follow these mandatory rules: | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.2 | 1. Do not restart the existing project. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.3 | 2. Do not introduce disconnected features. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.4 | 3. Do not use placeholder logic as a final implementation. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.5 | 4. Do not fake financial data, screenshots or test results. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.6 | 5. Do not mark features complete merely because they compile. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.7 | 6. Do not introduce guaranteed profits or unlimited money exploits. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.8 | 7. Do not break existing working functionality. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.9 | 8. Do not overwrite existing user saves. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.10 | 9. Do not purchase assets or paid services without approval. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.11 | 10. Do not integrate unapproved character replacements. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.12 | 11. Do not silently reduce the original game scope. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.13 | 12. Do not repeatedly ask for approval for ordinary reversible engineering decisions. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.14 | 13. Document assumptions and balance parameters. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.15 | 14. Keep the project buildable at every major checkpoint. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.16 | 15. Continue implementation until the requirements are satisfied or a genuine blocker is encountered. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |
| 32.17 | Maintain a persistent development checkpoint document so that work can resume correctly if the session is interrupted or workspace credits are exhausted. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | Audit | Ongoing |

## 33. Required deliverables

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 33.1 | Maintain and update: | Partially implemented | Partially implemented | README.md | Reports | Device evidence absent |
| 33.2 | `MASTER_IMPLEMENTATION_PLAN.md` | Partially implemented | Implemented and verified | MASTER_IMPLEMENTATION_PLAN.md | Document and link checks | Document maintained, open gameplay items tracked separately |
| 33.3 | `REQUIREMENTS_TRACEABILITY.md` | Partially implemented | Implemented and verified | REQUIREMENTS_TRACEABILITY.md | Document and link checks | Document maintained, open gameplay items tracked separately |
| 33.4 | `ECONOMY_DESIGN.md` | Partially implemented | Implemented and verified | ECONOMY_DESIGN.md | Document and link checks | Document maintained, open gameplay items tracked separately |
| 33.5 | `BUSINESS_ARCHITECTURE.md` | Partially implemented | Implemented and verified | BUSINESS_ARCHITECTURE.md | Document and link checks | Document maintained, open gameplay items tracked separately |
| 33.6 | `GAME_BALANCE.md` | Partially implemented | Implemented and verified | GAME_BALANCE.md | Document and link checks | Document maintained, open gameplay items tracked separately |
| 33.7 | `IMPLEMENTATION_PROGRESS.md` | Partially implemented | Implemented and verified | IMPLEMENTATION_PROGRESS.md | Document and link checks | Document maintained, open gameplay items tracked separately |
| 33.8 | `TESTS.md` | Partially implemented | Implemented and verified | TESTS.md | Document and link checks | Document maintained, open gameplay items tracked separately |
| 33.9 | `TASKS.md` | Partially implemented | Implemented and verified | TASKS.md | Document and link checks | Document maintained, open gameplay items tracked separately |
| 33.10 | `KNOWN_ISSUES.md` | Partially implemented | Implemented and verified | KNOWN_ISSUES.md | Document and link checks | Document maintained, open gameplay items tracked separately |
| 33.11 | `CHANGELOG.md` | Partially implemented | Implemented and verified | CHANGELOG.md | Document and link checks | Document maintained, open gameplay items tracked separately |
| 33.12 | `README.md` | Partially implemented | Implemented and verified | README.md | Document and link checks | Document maintained, open gameplay items tracked separately |
| 33.13 | Provide: | Partially implemented | Partially implemented | README.md | Reports | Device evidence absent |
| 33.14 | Updated Unity source code | Partially implemented | Implemented and verified | Assets + Reports + docs/simulation | MarketQA | Desktop execution, Android package only |
| 33.15 | Updated configuration assets | Partially implemented | Partially implemented | README.md | Reports | Device evidence absent |
| 33.16 | Automated test suite | Partially implemented | Implemented and verified | Assets + Reports + docs/simulation | MarketQA | Desktop execution, Android package only |
| 33.17 | Windows playable build | Partially implemented | Implemented and verified | Assets + Reports + docs/simulation | MarketQA | Desktop execution, Android package only |
| 33.18 | Android APK | Partially implemented | Implemented and verified | Assets + Reports + docs/simulation | MarketQA | Desktop execution, Android package only |
| 33.19 | Actual gameplay screenshots | Partially implemented | Implemented and verified | Assets + Reports + docs/simulation | MarketQA | Desktop execution, Android package only |
| 33.20 | Gameplay demonstration video | Partially implemented | Partially implemented | README.md | Reports | Device evidence absent |
| 33.21 | Financial simulation reports | Partially implemented | Implemented and verified | Assets + Reports + docs/simulation | MarketQA | Desktop execution, Android package only |
| 33.22 | Performance profiling results | Partially implemented | Partially implemented | README.md | Reports | Device evidence absent |
| 33.23 | Updated visual audit | Partially implemented | Partially implemented | README.md | Reports | Device evidence absent |
| 33.24 | Save migration report | Partially implemented | Partially implemented | README.md | Reports | Device evidence absent |
| 33.25 | Final requirement traceability report | Partially implemented | Partially implemented | README.md | Reports | Device evidence absent |
| 33.26 | For every requirement, document the implementation location, test case, test result and any remaining limitations. | Partially implemented | Partially implemented | README.md | Reports | Device evidence absent |

## 34. Final definition of done

| ID | Requirement | Baseline | Current | Source | Evidence | Limit |
|---|---|---|---|---|---|---|
| 34.1 | The project is not complete until the player can experience a meaningful, interconnected entrepreneurial journey from employment to owning and managing multiple companies. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.2 | The game must demonstrate: | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.3 | Realistic business decision-making | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.4 | Dynamic customer behaviour | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.5 | Genuine competition | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.6 | Financial risk and recovery | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.7 | Meaningful employee management | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.8 | Marketing and customer acquisition | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.9 | Accurate accounting | Missing | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.10 | Multiple business ownership | Implemented but unverified | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.11 | Skill-based progression | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.12 | Life simulation | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.13 | Persistent NPC relationships | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.14 | Functional city interactions | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.15 | Reliable offline gameplay | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.16 | Stable Windows and Android builds | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.17 | The player should succeed because of effective planning, execution, financial management and strategic decisions, not because the game automatically generates increasing amounts of money. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.18 | Begin immediately by auditing the current repository, recovering the unfinished implementation, establishing a verified baseline and executing Phase 1. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.19 | Continue through the remaining phases without stopping at superficial implementations. If any requirement cannot be completed, explicitly report the blocker, preserve completed work and identify the exact remaining steps. | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
| 34.20 | **Our goal is not another ordinary tycoon game. Our goal is a deep, immersive entrepreneurship and business simulation where the player learns how to build, operate, grow and manage a business empire.** | Partially implemented | Partially implemented | IMPLEMENTATION_PROGRESS.md | QA | Release criteria open |
