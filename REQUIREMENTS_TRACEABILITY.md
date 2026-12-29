# Requirement register

Phase 0 assessment at 72281f7. Each line references the numbered master brief. Historical evidence is scoped to the build tested. Rows without a dedicated test remain open. The detailed current results below supersede baseline labels where specified.


## 1. Primary objective

| ID | Requirement | Baseline |
|---|---|---|
| 1.1 | Act as a senior Unity game developer, game economist, simulation architect, game designer, UI/UX engineer and QA engineer. | Partially implemented |
| 1.2 | Continue developing our existing Startup Tycoon project located at: | Partially implemented |
| 1.3 | `E:/Startup Tycoon` | Partially implemented |
| 1.4 | Do not restart the project from scratch. | Partially implemented |
| 1.5 | Our objective is to build a deep, realistic, immersive, offline-first, character-driven entrepreneurship and business simulation game for Android and Windows. | Partially implemented |
| 1.6 | The game must not become a collection of disconnected business mini-games or a simple money-clicking simulator. | Partially implemented |
| 1.7 | The player should experience the complete entrepreneurial journey: | Partially implemented |
| 1.8 | **Unemployed → Employee → Freelancer → Self-employed → Small Business Owner → Entrepreneur → Multiple Business Owner → Corporate Founder → Business Tycoon.** | Partially implemented |
| 1.9 | Every business decision should have meaningful financial, operational, competitive and personal consequences. | Partially implemented |

## 2. Audit the existing project before implementation

| ID | Requirement | Baseline |
|---|---|---|
| 2.1 | Inspect the entire existing Unity project, original game design document, reference images, audit reports, Git history, source files, saved games and previous builds. | Partially implemented |
| 2.2 | Pay particular attention to: | Partially implemented |
| 2.3 | `Assets/Week.cs` | Partially implemented |
| 2.4 | `Assets/Ventures.cs` | Partially implemented |
| 2.5 | Existing RunState partial classes | Partially implemented |
| 2.6 | Existing business and financial logic | Partially implemented |
| 2.7 | Market-Quarter-Audit.html | Partially implemented |
| 2.8 | TASKS.md | Partially implemented |
| 2.9 | TESTS.md | Partially implemented |
| 2.10 | ASSETS.md | Partially implemented |
| 2.11 | README.md | Partially implemented |
| 2.12 | Existing Windows and Android builds | Partially implemented |
| 2.13 | Previous Blender character models and reference boards | Partially implemented |
| 2.14 | The previous development session stopped because the workspace ran out of credits. Some business-related changes may not have been compiled or tested. | Partially implemented |
| 2.15 | First establish the actual current state. | Partially implemented |
| 2.16 | Classify every requirement as: | Partially implemented |
| 2.17 | Implemented and verified | Partially implemented |
| 2.18 | Implemented but unverified | Partially implemented |
| 2.19 | Partially implemented | Partially implemented |
| 2.20 | Missing | Partially implemented |
| 2.21 | Incorrectly implemented | Partially implemented |
| 2.22 | Blocked | Partially implemented |
| 2.23 | Do not assume that a feature works merely because a source file exists. | Partially implemented |
| 2.24 | Preserve existing working functionality and saved-game compatibility wherever possible. | Partially implemented |
| 2.25 | Create a Git checkpoint before making major architectural changes. Do not overwrite unrelated user changes. | Partially implemented |

## 3. Correct the existing fundamental design problems

| ID | Requirement | Baseline |
|---|---|---|
| 3.1 | The current implementation contains several oversimplified mechanics. | Partially implemented |
| 3.2 | Investigate and correct the following: | Partially implemented |
| 3.3 | 1. Fixed investment returns, such as investing $100 and automatically receiving $108 after two days. | Incorrectly implemented |
| 3.4 | 2. Predefined software contracts with limited negotiation and project complexity. | Incorrectly implemented |
| 3.5 | 3. CRM contacts linked to product categories rather than persistent individual customers. | Incorrectly implemented |
| 3.6 | 4. Business activities that automatically advance an entire day. | Incorrectly implemented |
| 3.7 | 5. Competitor pricing driven by simple day-based formulas. | Incorrectly implemented |
| 3.8 | 6. Customer demand generated without sufficient individual preferences or purchasing behaviour. | Incorrectly implemented |
| 3.9 | 7. Limited employee management. | Incorrectly implemented |
| 3.10 | 8. Inadequate accounting and cash-flow management. | Incorrectly implemented |
| 3.11 | 9. Insufficient interaction between different businesses. | Incorrectly implemented |
| 3.12 | 10. Progression based primarily on accumulating money rather than developing entrepreneurial capabilities. | Incorrectly implemented |
| 3.13 | Replace these shortcuts with interconnected simulation systems. | Partially implemented |
| 3.14 | Do not remove existing functionality without implementing and testing its replacement. | Partially implemented |

## 4. Build a centralized economic simulation engine

| ID | Requirement | Baseline |
|---|---|---|
| 4.1 | Create a shared economic engine that powers every business, NPC, supplier, customer, competitor and financial institution. | Partially implemented |
| 4.2 | Use modular, testable C# architecture. | Partially implemented |
| 4.3 | Suggested modules: | Partially implemented |
| 4.4 | SimulationClock | Partially implemented |
| 4.5 | EconomyManager | Partially implemented |
| 4.6 | MarketManager | Partially implemented |
| 4.7 | BusinessManager | Partially implemented |
| 4.8 | CustomerManager | Partially implemented |
| 4.9 | EmployeeManager | Partially implemented |
| 4.10 | SupplierManager | Partially implemented |
| 4.11 | CompetitorManager | Partially implemented |
| 4.12 | FinanceManager | Partially implemented |
| 4.13 | CRMManager | Implemented but unverified |
| 4.14 | ContractManager | Partially implemented |
| 4.15 | PropertyManager | Partially implemented |
| 4.16 | ProgressionManager | Partially implemented |
| 4.17 | SaveManager | Partially implemented |
| 4.18 | EventManager | Partially implemented |
| 4.19 | Adapt these names and responsibilities to the existing architecture rather than unnecessarily duplicating systems. | Partially implemented |
| 4.20 | Separate simulation logic from Unity rendering, UI and input. | Partially implemented |
| 4.21 | Use stable entity identifiers, persistent state, data-driven configurations and deterministic random seeds for reproducible testing. | Partially implemented |
| 4.22 | Use ScriptableObjects or equivalent configuration assets for static definitions and separate serializable runtime state. | Partially implemented |
| 4.23 | Simulate: | Partially implemented |
| 4.24 | Supply and demand | Partially implemented |
| 4.25 | Inflation | Missing |
| 4.26 | Consumer purchasing power | Partially implemented |
| 4.27 | Employment conditions | Partially implemented |
| 4.28 | Seasonal demand | Partially implemented |
| 4.29 | Interest rates | Partially implemented |
| 4.30 | Market sentiment | Partially implemented |
| 4.31 | Supplier costs | Partially implemented |
| 4.32 | Local population | Partially implemented |
| 4.33 | Commercial activity | Missing |
| 4.34 | Industry growth | Partially implemented |
| 4.35 | Economic slowdown | Partially implemented |
| 4.36 | Recession and recovery | Missing |
| 4.37 | Economic conditions must influence actual business operations. | Partially implemented |
| 4.38 | For example, inflation should increase supplier costs and living expenses. Customers may become more price-sensitive, employees may demand higher wages, and businesses may need to adjust prices. | Partially implemented |
| 4.39 | Avoid purely cosmetic economic events. | Partially implemented |

## 5. Implement a realistic time management system

| ID | Requirement | Baseline |
|---|---|---|
| 5.1 | Replace the current one-activity-per-day structure. | Partially implemented |
| 5.2 | Introduce an in-game clock with: | Partially implemented |
| 5.3 | Hours and minutes | Missing |
| 5.4 | Day and night | Missing |
| 5.5 | Weekdays and weekends | Partially implemented |
| 5.6 | Monthly cycles | Partially implemented |
| 5.7 | Business opening hours | Partially implemented |
| 5.8 | Employee shifts | Missing |
| 5.9 | Delivery schedules | Partially implemented |
| 5.10 | Appointment schedules | Partially implemented |
| 5.11 | Project deadlines | Partially implemented |
| 5.12 | Loan repayment dates | Partially implemented |
| 5.13 | Rent and salary payment dates | Partially implemented |
| 5.14 | Allow players to perform multiple activities during a single day. | Partially implemented |
| 5.15 | For example: | Partially implemented |
| 5.16 | 7 AM: Wake up and eat breakfast. | Partially implemented |
| 5.17 | 8 AM: Purchase inventory. | Partially implemented |
| 5.18 | 9 AM: Open the retail shop. | Partially implemented |
| 5.19 | 11 AM: Attend a software client meeting. | Partially implemented |
| 5.20 | 1 PM: Review employee performance. | Partially implemented |
| 5.21 | 3 PM: Visit the bank. | Partially implemented |
| 5.22 | 5 PM: Negotiate with a supplier. | Partially implemented |
| 5.23 | 8 PM: Review company finances. | Partially implemented |
| 5.24 | 10 PM: Return home and sleep. | Partially implemented |
| 5.25 | Businesses should continue operating while the player is elsewhere if sufficient employees and resources are available. | Partially implemented |
| 5.26 | Use a configurable time scale. Do not make gameplay unnecessarily slow or repetitive. | Partially implemented |

## 6. Complete the retail business simulation

| ID | Requirement | Baseline |
|---|---|---|
| 6.1 | Expand the existing retail shop into a complete business management system. | Partially implemented |
| 6.2 | Implement: | Partially implemented |
| 6.3 | Multiple product categories and individual SKUs | Partially implemented |
| 6.4 | Wholesale and retail prices | Implemented and verified |
| 6.5 | Supplier-specific purchase prices | Partially implemented |
| 6.6 | Stock availability | Partially implemented |
| 6.7 | Warehouse capacity | Partially implemented |
| 6.8 | Shelf capacity | Implemented and verified |
| 6.9 | Reorder thresholds | Partially implemented |
| 6.10 | Purchase orders | Missing |
| 6.11 | Delivery delays | Missing |
| 6.12 | Expiry dates for perishable goods | Partially implemented |
| 6.13 | Damaged and expired inventory | Partially implemented |
| 6.14 | Inventory losses | Partially implemented |
| 6.15 | Stock forecasting | Partially implemented |
| 6.16 | Automated replenishment | Partially implemented |
| 6.17 | Each product must have its own demand, cost, margin, popularity and applicable shelf life. | Partially implemented |
| 6.18 | Customers must be persistent individual entities, not anonymous product-category counters. | Partially implemented |
| 6.19 | Each customer should have: | Partially implemented |
| 6.20 | Unique ID and name | Partially implemented |
| 6.21 | Income and spending budget | Partially implemented |
| 6.22 | Product preferences | Partially implemented |
| 6.23 | Price sensitivity | Partially implemented |
| 6.24 | Brand loyalty | Missing |
| 6.25 | Shopping frequency | Partially implemented |
| 6.26 | Satisfaction | Partially implemented |
| 6.27 | Purchase history | Partially implemented |
| 6.28 | Waiting-time tolerance | Partially implemented |
| 6.29 | Customers should browse, queue, purchase, abandon purchases or visit competitors. | Partially implemented |
| 6.30 | Allow players to configure: | Partially implemented |
| 6.31 | Individual product prices | Implemented and verified |
| 6.32 | Discounts | Partially implemented |
| 6.33 | Promotional offers | Partially implemented |
| 6.34 | Bundles | Partially implemented |
| 6.35 | Clearance sales | Partially implemented |
| 6.36 | Loyalty rewards | Partially implemented |
| 6.37 | Higher prices may improve margins but reduce conversion. Lower prices may increase demand but create cash-flow problems. | Partially implemented |
| 6.38 | Calculate profitability using actual costs and transaction records. | Partially implemented |
| 6.39 | Allow players to: | Partially implemented |
| 6.40 | Rent or purchase commercial space | Partially implemented |
| 6.41 | Purchase shelves and equipment | Partially implemented |
| 6.42 | Hire cashiers and stock managers | Partially implemented |
| 6.43 | Improve store interiors | Partially implemented |
| 6.44 | Increase operating hours | Partially implemented |
| 6.45 | Open additional branches | Partially implemented |
| 6.46 | Assign branch managers | Partially implemented |
| 6.47 | Monitor individual branch performance | Partially implemented |
| 6.48 | A larger shop must require additional investment, employees, inventory and operating expenses. | Partially implemented |

## 7. Build a complete software development company

| ID | Requirement | Baseline |
|---|---|---|
| 7.1 | The software company must be a major playable business, not a basic contract completion button. | Partially implemented |
| 7.2 | Generate potential clients from: | Partially implemented |
| 7.3 | Referrals | Partially implemented |
| 7.4 | Cold outreach | Missing |
| 7.5 | Networking | Partially implemented |
| 7.6 | Advertising | Partially implemented |
| 7.7 | Online marketplaces | Partially implemented |
| 7.8 | Existing customers | Partially implemented |
| 7.9 | Business partnerships | Partially implemented |
| 7.10 | In-game tenders | Partially implemented |
| 7.11 | Clients should have different budgets, industries, requirements, urgency and expectations. | Partially implemented |
| 7.12 | Implement the complete workflow: | Partially implemented |
| 7.13 | Lead → Qualified Lead → Discovery Meeting → Proposal → Negotiation → Contract → Development → Testing → Delivery → Payment → Maintenance. | Partially implemented |
| 7.14 | Allow clients to accept, reject or negotiate proposals. | Partially implemented |
| 7.15 | Support projects such as: | Partially implemented |
| 7.16 | Websites | Partially implemented |
| 7.17 | Mobile applications | Partially implemented |
| 7.18 | E-commerce platforms | Partially implemented |
| 7.19 | CRM systems | Implemented but unverified |
| 7.20 | ERP systems | Partially implemented |
| 7.21 | Custom software | Partially implemented |
| 7.22 | AI solutions | Partially implemented |
| 7.23 | Blockchain applications | Partially implemented |
| 7.24 | Cloud infrastructure | Partially implemented |
| 7.25 | Cybersecurity services | Partially implemented |
| 7.26 | Maintenance contracts | Partially implemented |
| 7.27 | Each project should have different resource requirements, technical complexity, development duration and profitability. | Partially implemented |
| 7.28 | Calculate estimated effort based on: | Partially implemented |
| 7.29 | Project complexity | Partially implemented |
| 7.30 | Number of features | Partially implemented |
| 7.31 | Employee skill levels | Partially implemented |
| 7.32 | Technology expertise | Partially implemented |
| 7.33 | Team size | Partially implemented |
| 7.34 | Testing requirements | Partially implemented |
| 7.35 | Technical debt | Missing |
| 7.36 | Existing reusable components | Partially implemented |
| 7.37 | Do not use fixed project prices and durations for every client. | Partially implemented |
| 7.38 | Implement: | Partially implemented |
| 7.39 | Requirement gathering | Partially implemented |
| 7.40 | Project planning | Partially implemented |
| 7.41 | Task assignment | Partially implemented |
| 7.42 | Development | Partially implemented |
| 7.43 | Code review | Partially implemented |
| 7.44 | Quality assurance | Partially implemented |
| 7.45 | Bug fixing | Partially implemented |
| 7.46 | Client demonstrations | Partially implemented |
| 7.47 | Deployment | Partially implemented |
| 7.48 | Post-delivery support | Partially implemented |
| 7.49 | Poor project planning should create delays, additional costs and dissatisfied clients. | Partially implemented |
| 7.50 | Support: | Partially implemented |
| 7.51 | Fixed-price contracts | Partially implemented |
| 7.52 | Hourly contracts | Partially implemented |
| 7.53 | Milestone payments | Partially implemented |
| 7.54 | Advance payments | Partially implemented |
| 7.55 | Recurring maintenance contracts | Partially implemented |
| 7.56 | Change requests | Partially implemented |
| 7.57 | Late-delivery penalties | Missing |
| 7.58 | Delayed client payments | Partially implemented |
| 7.59 | Contract cancellation | Partially implemented |
| 7.60 | A project can be profitable on paper while creating a cash-flow shortage because payment has not yet been received. | Partially implemented |
| 7.61 | After sufficient progression, allow players to develop their own SaaS products. | Partially implemented |
| 7.62 | Include: | Partially implemented |
| 7.63 | Development investment | Partially implemented |
| 7.64 | Subscription plans | Partially implemented |
| 7.65 | Customer acquisition cost | Partially implemented |
| 7.66 | Monthly recurring revenue | Partially implemented |
| 7.67 | Customer churn | Missing |
| 7.68 | Hosting expenses | Partially implemented |
| 7.69 | Support expenses | Partially implemented |
| 7.70 | Product updates | Partially implemented |
| 7.71 | Marketing | Partially implemented |
| 7.72 | Scaling costs | Partially implemented |
| 7.73 | Software products should require continuous maintenance and should not generate guaranteed passive income. | Partially implemented |

## 8. Implement trading and wholesale businesses

| ID | Requirement | Baseline |
|---|---|---|
| 8.1 | Expand the existing commodity trading system. | Partially implemented |
| 8.2 | Include: | Partially implemented |
| 8.3 | Wholesale buying and selling | Partially implemented |
| 8.4 | Multiple suppliers | Partially implemented |
| 8.5 | Buyer contracts | Partially implemented |
| 8.6 | Commodity price fluctuations | Partially implemented |
| 8.7 | Transportation costs | Missing |
| 8.8 | Storage costs | Missing |
| 8.9 | Delivery delays | Missing |
| 8.10 | Quality grades | Partially implemented |
| 8.11 | Supply shortages | Partially implemented |
| 8.12 | Market demand | Partially implemented |
| 8.13 | Negotiation | Partially implemented |
| 8.14 | Profit margins | Partially implemented |
| 8.15 | Inventory risk | Partially implemented |
| 8.16 | Prices should respond to economic conditions, supply, demand and market events. | Partially implemented |
| 8.17 | Players should be able to lose money through poor purchasing decisions, excessive inventory or adverse price movements. | Partially implemented |
| 8.18 | Provide historical price charts, market news and risk indicators. | Partially implemented |
| 8.19 | Do not make market price movements completely predictable or guarantee profitable trades. | Partially implemented |

## 9. Implement advanced CRM

| ID | Requirement | Baseline |
|---|---|---|
| 9.1 | Create a shared CRM platform available to all player-owned businesses. | Partially implemented |
| 9.2 | Every customer and company must have a persistent record. | Partially implemented |
| 9.3 | Store: | Partially implemented |
| 9.4 | Customer ID | Partially implemented |
| 9.5 | Name | Partially implemented |
| 9.6 | Company | Partially implemented |
| 9.7 | Contact details | Partially implemented |
| 9.8 | Industry | Partially implemented |
| 9.9 | Budget | Partially implemented |
| 9.10 | Preferences | Partially implemented |
| 9.11 | Relationship score | Partially implemented |
| 9.12 | Purchase history | Partially implemented |
| 9.13 | Communication history | Partially implemented |
| 9.14 | Active opportunities | Partially implemented |
| 9.15 | Previous contracts | Partially implemented |
| 9.16 | Outstanding payments | Partially implemented |
| 9.17 | Complaints | Partially implemented |
| 9.18 | Follow-up schedules | Partially implemented |
| 9.19 | Implement: | Partially implemented |
| 9.20 | Lead management | Missing |
| 9.21 | Customer segmentation | Partially implemented |
| 9.22 | Sales pipeline | Missing |
| 9.23 | Follow-up reminders | Partially implemented |
| 9.24 | Conversion tracking | Partially implemented |
| 9.25 | Customer retention | Partially implemented |
| 9.26 | Repeat purchases | Partially implemented |
| 9.27 | Referral tracking | Partially implemented |
| 9.28 | Customer lifetime value | Partially implemented |
| 9.29 | Sales forecasting | Partially implemented |
| 9.30 | CRM actions should have meaningful outcomes based on customer relationships, communication quality, pricing and service history. | Partially implemented |
| 9.31 | A follow-up must not automatically guarantee a sale. | Partially implemented |

## 10. Marketing and customer acquisition

| ID | Requirement | Baseline |
|---|---|---|
| 10.1 | Implement a complete marketing system. | Missing |
| 10.2 | Support: | Missing |
| 10.3 | Local advertisements | Missing |
| 10.4 | Flyers | Missing |
| 10.5 | Social media campaigns | Missing |
| 10.6 | Digital advertisements | Missing |
| 10.7 | Search marketing | Missing |
| 10.8 | Email campaigns | Missing |
| 10.9 | Referral programs | Missing |
| 10.10 | Sponsorships | Missing |
| 10.11 | Business networking | Missing |
| 10.12 | Sales representatives | Missing |
| 10.13 | Promotional events | Missing |
| 10.14 | Each campaign should have: | Missing |
| 10.15 | Budget | Missing |
| 10.16 | Duration | Missing |
| 10.17 | Target audience | Missing |
| 10.18 | Reach | Missing |
| 10.19 | Lead generation | Missing |
| 10.20 | Conversion probability | Missing |
| 10.21 | Customer acquisition cost | Missing |
| 10.22 | Return on marketing investment | Missing |
| 10.23 | Marketing effectiveness should depend on brand reputation, product quality, customer targeting, competition and campaign execution. | Missing |
| 10.24 | Allow campaigns to fail or produce poor returns. | Missing |
| 10.25 | Customers acquired through marketing must become real entities within the customer and CRM systems. | Missing |

## 11. Employee and human resource management

| ID | Requirement | Baseline |
|---|---|---|
| 11.1 | Employees must be independent simulated characters. | Partially implemented |
| 11.2 | Each employee should have: | Partially implemented |
| 11.3 | Name and identity | Partially implemented |
| 11.4 | Job role | Partially implemented |
| 11.5 | Experience | Partially implemented |
| 11.6 | Technical skills | Partially implemented |
| 11.7 | Communication skills | Partially implemented |
| 11.8 | Productivity | Partially implemented |
| 11.9 | Salary expectations | Partially implemented |
| 11.10 | Loyalty | Partially implemented |
| 11.11 | Morale | Partially implemented |
| 11.12 | Energy | Partially implemented |
| 11.13 | Attendance | Partially implemented |
| 11.14 | Performance history | Partially implemented |
| 11.15 | Implement: | Partially implemented |
| 11.16 | Recruitment | Partially implemented |
| 11.17 | Job advertisements | Partially implemented |
| 11.18 | Candidate interviews | Partially implemented |
| 11.19 | Salary negotiation | Missing |
| 11.20 | Hiring | Partially implemented |
| 11.21 | Training | Partially implemented |
| 11.22 | Promotions | Partially implemented |
| 11.23 | Bonuses | Partially implemented |
| 11.24 | Performance reviews | Partially implemented |
| 11.25 | Shift scheduling | Partially implemented |
| 11.26 | Leave management | Partially implemented |
| 11.27 | Resignation | Partially implemented |
| 11.28 | Employee termination | Partially implemented |
| 11.29 | Replacement hiring | Partially implemented |
| 11.30 | Employees should have different skills and personalities. | Partially implemented |
| 11.31 | Underpaid or overworked employees may become dissatisfied, perform poorly or resign. | Partially implemented |
| 11.32 | Experienced employees should improve business performance but cost more. | Partially implemented |
| 11.33 | Retail: | Partially implemented |
| 11.34 | Cashiers, salespeople, stock managers, supervisors and store managers. | Partially implemented |
| 11.35 | Software: | Partially implemented |
| 11.36 | Frontend developers, backend developers, mobile developers, AI engineers, designers, QA engineers, DevOps engineers, sales executives and project managers. | Partially implemented |
| 11.37 | Trading: | Partially implemented |
| 11.38 | Purchasing agents, warehouse workers, logistics managers, sales representatives and accountants. | Partially implemented |
| 11.39 | Management: | Partially implemented |
| 11.40 | HR managers, finance managers, operations managers and executives. | Partially implemented |
| 11.41 | Managers should allow the player to delegate operations and manage multiple companies. | Partially implemented |

## 12. Implement genuine business competition

| ID | Requirement | Baseline |
|---|---|---|
| 12.1 | Replace simplistic competitor discounts with persistent AI-controlled businesses. | Partially implemented |
| 12.2 | Each competitor should have: | Partially implemented |
| 12.3 | Company identity | Partially implemented |
| 12.4 | Starting capital | Partially implemented |
| 12.5 | Business type | Partially implemented |
| 12.6 | Location | Partially implemented |
| 12.7 | Inventory | Partially implemented |
| 12.8 | Employees | Partially implemented |
| 12.9 | Pricing strategy | Partially implemented |
| 12.10 | Marketing budget | Partially implemented |
| 12.11 | Customer base | Partially implemented |
| 12.12 | Reputation | Partially implemented |
| 12.13 | Revenue | Partially implemented |
| 12.14 | Expenses | Partially implemented |
| 12.15 | Financial health | Partially implemented |
| 12.16 | Competitors should operate under comparable economic constraints to the player. | Partially implemented |
| 12.17 | They should: | Partially implemented |
| 12.18 | Change prices | Partially implemented |
| 12.19 | Launch promotions | Partially implemented |
| 12.20 | Hire employees | Partially implemented |
| 12.21 | Purchase inventory | Partially implemented |
| 12.22 | Acquire customers | Partially implemented |
| 12.23 | Expand operations | Partially implemented |
| 12.24 | Improve products | Partially implemented |
| 12.25 | Lose customers | Partially implemented |
| 12.26 | Experience financial difficulties | Partially implemented |
| 12.27 | Close businesses | Partially implemented |
| 12.28 | Customers must choose between businesses based on price, quality, location, availability, reputation and service. | Partially implemented |
| 12.29 | Implement market share tracking. | Partially implemented |
| 12.30 | Do not give competitors unlimited money or artificial advantages simply to increase difficulty. | Partially implemented |

## 13. Accounting and financial management

| ID | Requirement | Baseline |
|---|---|---|
| 13.1 | Implement a proper simplified accounting engine suitable for gameplay. | Partially implemented |
| 13.2 | Separate personal finances from each business's finances. | Partially implemented |
| 13.3 | Every financial transaction should have a unique transaction ID, date, amount, category and associated business. | Partially implemented |
| 13.4 | Use integer minor currency units or another consistent precision-safe representation. | Partially implemented |
| 13.5 | Generate: | Partially implemented |
| 13.6 | Profit and loss statements | Partially implemented |
| 13.7 | Balance sheets | Partially implemented |
| 13.8 | Cash-flow statements | Partially implemented |
| 13.9 | Accounts receivable | Partially implemented |
| 13.10 | Accounts payable | Partially implemented |
| 13.11 | Payroll reports | Missing |
| 13.12 | Inventory valuation | Partially implemented |
| 13.13 | Tax summaries | Missing |
| 13.14 | Business valuation reports | Missing |
| 13.15 | Revenue must not be confused with profit. | Partially implemented |
| 13.16 | Purchasing inventory reduces cash but creates an inventory asset. The cost of goods sold is recognized when inventory is sold. | Partially implemented |
| 13.17 | Loan proceeds increase cash and liabilities, not revenue. | Partially implemented |
| 13.18 | Loan principal repayments reduce cash and liabilities. Interest is an expense. | Partially implemented |
| 13.19 | Owner investments and withdrawals must not be counted as business revenue or operating expenses. | Partially implemented |
| 13.20 | Equipment purchases should create assets where appropriate, with configurable depreciation. | Partially implemented |
| 13.21 | Avoid double-counting expenses, income or offline earnings. | Partially implemented |
| 13.22 | Ensure the accounting equation remains valid: | Partially implemented |
| 13.23 | **Assets = Liabilities + Equity** | Partially implemented |
| 13.24 | Provide daily, weekly, monthly and yearly reports. | Partially implemented |
| 13.25 | Show: | Partially implemented |
| 13.26 | Gross margin | Partially implemented |
| 13.27 | Operating margin | Partially implemented |
| 13.28 | Net profit | Partially implemented |
| 13.29 | Cash runway | Partially implemented |
| 13.30 | Break-even point | Partially implemented |
| 13.31 | Revenue growth | Partially implemented |
| 13.32 | Debt levels | Partially implemented |
| 13.33 | Return on investment | Partially implemented |
| 13.34 | Customer acquisition cost | Partially implemented |
| 13.35 | Employee productivity | Partially implemented |
| 13.36 | Make reports understandable to casual players while preserving accurate underlying calculations. | Partially implemented |

## 14. Banking, financing and investments

| ID | Requirement | Baseline |
|---|---|---|
| 14.1 | Expand the banking system. | Partially implemented |
| 14.2 | Include: | Partially implemented |
| 14.3 | Personal bank accounts | Partially implemented |
| 14.4 | Business bank accounts | Partially implemented |
| 14.5 | Savings | Partially implemented |
| 14.6 | Fixed deposits | Partially implemented |
| 14.7 | Business loans | Partially implemented |
| 14.8 | Personal loans | Partially implemented |
| 14.9 | Credit facilities | Partially implemented |
| 14.10 | Loan interest | Partially implemented |
| 14.11 | Repayment schedules | Partially implemented |
| 14.12 | Creditworthiness | Partially implemented |
| 14.13 | Collateral | Partially implemented |
| 14.14 | Late-payment consequences | Partially implemented |
| 14.15 | Debt restructuring | Partially implemented |
| 14.16 | Loan eligibility should depend on income, existing debt, repayment history and business financial health. | Partially implemented |
| 14.17 | Replace guaranteed unrealistic investment returns with a configurable financial market simulation. | Partially implemented |
| 14.18 | Support appropriate investment categories such as deposits, bonds, shares and funds. | Partially implemented |
| 14.19 | Riskier investments may gain or lose value. Deposits and contractual instruments should follow their defined simulated terms. | Partially implemented |
| 14.20 | All financial mechanics use fictional in-game currency, not real-money financial services. | Partially implemented |

## 15. Taxation and business administration

| ID | Requirement | Baseline |
|---|---|---|
| 15.1 | Implement a fictional, configurable taxation system. | Missing |
| 15.2 | Include: | Missing |
| 15.3 | Business registration | Missing |
| 15.4 | Business licenses | Missing |
| 15.5 | Sales taxes where applicable | Missing |
| 15.6 | Corporate income tax | Missing |
| 15.7 | Personal income tax | Missing |
| 15.8 | Property taxes | Missing |
| 15.9 | Filing deadlines | Missing |
| 15.10 | Late-payment penalties | Missing |
| 15.11 | Tax calculations must use appropriate accounting data. | Missing |
| 15.12 | Avoid implementing an unnecessarily complicated real-world legal system. Preserve realism without making gameplay frustrating. | Missing |

## 16. Business failure and recovery

| ID | Requirement | Baseline |
|---|---|---|
| 16.1 | The player must be able to make bad decisions and experience meaningful consequences. | Partially implemented |
| 16.2 | Implement: | Partially implemented |
| 16.3 | Negative cash flow | Partially implemented |
| 16.4 | Excess inventory | Partially implemented |
| 16.5 | Unpaid invoices | Partially implemented |
| 16.6 | Employee resignation | Partially implemented |
| 16.7 | Loan defaults | Missing |
| 16.8 | Declining reputation | Partially implemented |
| 16.9 | Loss of customers | Partially implemented |
| 16.10 | Business closure | Partially implemented |
| 16.11 | Bankruptcy | Missing |
| 16.12 | Debt restructuring | Partially implemented |
| 16.13 | Asset liquidation | Missing |
| 16.14 | Recovery opportunities | Partially implemented |
| 16.15 | Bankruptcy should not automatically end the entire game. | Partially implemented |
| 16.16 | Allow players to recover through employment, freelancing, restructuring, selling assets or starting a smaller business. | Partially implemented |
| 16.17 | Provide warnings before major financial problems become irreversible. | Partially implemented |

## 17. Business expansion and corporate ownership

| ID | Requirement | Baseline |
|---|---|---|
| 17.1 | Allow players to own multiple businesses simultaneously. | Partially implemented |
| 17.2 | Every business must have independent: | Partially implemented |
| 17.3 | Financial accounts | Partially implemented |
| 17.4 | Employees | Partially implemented |
| 17.5 | Inventory or project resources | Partially implemented |
| 17.6 | Customers | Partially implemented |
| 17.7 | Operating expenses | Partially implemented |
| 17.8 | Management | Partially implemented |
| 17.9 | Reputation | Partially implemented |
| 17.10 | Location | Partially implemented |
| 17.11 | Performance reports | Partially implemented |
| 17.12 | Support progression through: | Partially implemented |
| 17.13 | Single shop | Partially implemented |
| 17.14 | Multiple branches | Partially implemented |
| 17.15 | Independent companies | Partially implemented |
| 17.16 | Regional expansion | Partially implemented |
| 17.17 | Franchise operations | Missing |
| 17.18 | Company acquisitions | Partially implemented |
| 17.19 | Subsidiaries | Missing |
| 17.20 | Holding company | Missing |
| 17.21 | Corporate headquarters | Missing |
| 17.22 | Implement consolidated financial reporting without double-counting intercompany transfers. | Partially implemented |
| 17.23 | Allow businesses to trade with one another. | Partially implemented |
| 17.24 | For example, the player's software company may develop an inventory management system for the player's retail chain, while the trading company supplies inventory. | Partially implemented |
| 17.25 | Internal transactions should use consistent accounting and must not create unlimited money. | Partially implemented |

## 18. Additional industries

| ID | Requirement | Baseline |
|---|---|---|
| 18.1 | Design the architecture to support additional industries without rewriting the entire economic engine. | Missing |
| 18.2 | Introduce additional industries in controlled phases: | Missing |
| 18.3 | Restaurants and cafés | Missing |
| 18.4 | Logistics and transportation | Missing |
| 18.5 | Real estate | Missing |
| 18.6 | Manufacturing | Missing |
| 18.7 | Construction | Missing |
| 18.8 | Fashion retail | Missing |
| 18.9 | Fitness centers | Missing |
| 18.10 | Automobile services | Missing |
| 18.11 | Technology products | Missing |
| 18.12 | Hospitality | Missing |
| 18.13 | Each industry must have distinct operating mechanics. | Missing |
| 18.14 | A restaurant should manage ingredients, food preparation, tables and hygiene. A logistics company should manage vehicles, routes, deliveries and fuel. | Missing |
| 18.15 | Do not create ten superficial businesses that behave identically. | Missing |
| 18.16 | Complete retail, software and trading as deep, fully interconnected systems before expanding the remaining industries. | Missing |

## 19. Employment and career progression

| ID | Requirement | Baseline |
|---|---|---|
| 19.1 | Preserve the existing employment activities and expand them into meaningful career paths. | Partially implemented |
| 19.2 | Support: | Partially implemented |
| 19.3 | Supermarket employment | Implemented and verified |
| 19.4 | Delivery and courier work | Implemented and verified |
| 19.5 | Café employment | Implemented and verified |
| 19.6 | Banking employment | Implemented and verified |
| 19.7 | Property agency work | Implemented and verified |
| 19.8 | Software development | Partially implemented |
| 19.9 | Freelancing | Partially implemented |
| 19.10 | Sales | Partially implemented |
| 19.11 | Management | Partially implemented |
| 19.12 | Each job should have: | Partially implemented |
| 19.13 | Skill requirements | Partially implemented |
| 19.14 | Working hours | Partially implemented |
| 19.15 | Salary | Partially implemented |
| 19.16 | Tasks | Partially implemented |
| 19.17 | Performance evaluation | Partially implemented |
| 19.18 | Experience rewards | Partially implemented |
| 19.19 | Promotion opportunities | Partially implemented |
| 19.20 | Players should acquire knowledge and experience that directly improve their future business operations. | Partially implemented |
| 19.21 | A player who has worked in retail should have advantages in inventory and store management. A player with software experience should be better at project estimation and development. | Partially implemented |

## 20. Player skills and progression

| ID | Requirement | Baseline |
|---|---|---|
| 20.1 | Implement a skill-based progression system. | Partially implemented |
| 20.2 | Skill categories: | Partially implemented |
| 20.3 | Sales | Partially implemented |
| 20.4 | Negotiation | Partially implemented |
| 20.5 | Financial management | Partially implemented |
| 20.6 | Marketing | Partially implemented |
| 20.7 | Leadership | Partially implemented |
| 20.8 | Software development | Partially implemented |
| 20.9 | Operations | Partially implemented |
| 20.10 | Investment knowledge | Implemented but unverified |
| 20.11 | Communication | Partially implemented |
| 20.12 | Strategic planning | Partially implemented |
| 20.13 | Skills should improve through employment, training, education and practical experience. | Partially implemented |
| 20.14 | Progression should unlock new business opportunities based on a combination of: | Partially implemented |
| 20.15 | Capital | Partially implemented |
| 20.16 | Experience | Partially implemented |
| 20.17 | Reputation | Partially implemented |
| 20.18 | Skills | Partially implemented |
| 20.19 | Relationships | Partially implemented |
| 20.20 | Financial stability | Partially implemented |
| 20.21 | Avoid progression that depends exclusively on accumulated money. | Partially implemented |

## 21. Life simulation

| ID | Requirement | Baseline |
|---|---|---|
| 21.1 | The player must have a life outside business. | Partially implemented |
| 21.2 | Implement: | Partially implemented |
| 21.3 | Hunger | Missing |
| 21.4 | Energy | Partially implemented |
| 21.5 | Health | Missing |
| 21.6 | Sleep | Partially implemented |
| 21.7 | Stress | Missing |
| 21.8 | Fitness | Missing |
| 21.9 | Personal relationships | Partially implemented |
| 21.10 | Personal expenses | Partially implemented |
| 21.11 | Clothing | Partially implemented |
| 21.12 | Housing | Partially implemented |
| 21.13 | Transportation | Partially implemented |
| 21.14 | Recreation | Partially implemented |
| 21.15 | Poor sleep and excessive work should reduce productivity. | Partially implemented |
| 21.16 | Good health, rest and training should improve performance. | Partially implemented |
| 21.17 | Allow players to rent or purchase apartments, furnish homes, purchase vehicles and improve their lifestyle. | Partially implemented |
| 21.18 | Personal expenses must affect personal finances, not automatically become business expenses. | Partially implemented |
| 21.19 | Keep life simulation balanced so it supports entrepreneurship rather than becoming repetitive maintenance. | Partially implemented |

## 22. NPC simulation and relationships

| ID | Requirement | Baseline |
|---|---|---|
| 22.1 | Implement the original NPC roster and their intended gameplay roles. | Partially implemented |
| 22.2 | NPCs should have: | Partially implemented |
| 22.3 | Persistent identities | Partially implemented |
| 22.4 | Daily routines | Partially implemented |
| 22.5 | Employment | Partially implemented |
| 22.6 | Business relationships | Partially implemented |
| 22.7 | Personal preferences | Partially implemented |
| 22.8 | Reputation | Partially implemented |
| 22.9 | Relationship history | Partially implemented |
| 22.10 | Relevant dialogue | Partially implemented |
| 22.11 | Individual goals | Partially implemented |
| 22.12 | Connect NPCs to employment, businesses, suppliers, customers, competitors and service providers. | Partially implemented |
| 22.13 | Existing characters such as Shyamlal, Meera, Arjun and Kavya should have meaningful roles rather than functioning only as static dialogue triggers. | Partially implemented |
| 22.14 | Relationships should influence referrals, negotiations, employment opportunities and partnerships. | Partially implemented |

## 23. City and physical business interaction

| ID | Requirement | Baseline |
|---|---|---|
| 23.1 | Continue developing the existing city rather than replacing it with a menu-only simulator. | Partially implemented |
| 23.2 | Provide functional locations including: | Partially implemented |
| 23.3 | Player home | Partially implemented |
| 23.4 | Retail shops | Partially implemented |
| 23.5 | Supermarkets | Partially implemented |
| 23.6 | Banks | Partially implemented |
| 23.7 | Software offices | Partially implemented |
| 23.8 | Supplier warehouses | Partially implemented |
| 23.9 | Cafés and restaurants | Partially implemented |
| 23.10 | Commercial properties | Missing |
| 23.11 | Training centers | Missing |
| 23.12 | Business districts | Partially implemented |
| 23.13 | Implement navigation, enterable interiors, NPC schedules, appropriate collision handling, day/night lighting and transport where relevant. | Partially implemented |
| 23.14 | The city must support actual economic activity. | Partially implemented |
| 23.15 | For example, visiting a supplier should allow negotiations and purchase orders. Visiting a bank should allow financing and repayment. Visiting an office should allow client meetings and employee management. | Partially implemented |
| 23.16 | Use efficient navigation, object pooling and appropriate mobile performance budgets. | Partially implemented |

## 24. Dynamic events and meaningful decisions

| ID | Requirement | Baseline |
|---|---|---|
| 24.1 | Introduce events that affect the simulation: | Partially implemented |
| 24.2 | Supplier shortages | Partially implemented |
| 24.3 | Employee resignation | Partially implemented |
| 24.4 | Customer complaints | Partially implemented |
| 24.5 | Equipment breakdown | Partially implemented |
| 24.6 | Unexpected expenses | Partially implemented |
| 24.7 | Large client opportunities | Partially implemented |
| 24.8 | Competitor expansion | Partially implemented |
| 24.9 | Seasonal sales | Partially implemented |
| 24.10 | Economic downturn | Partially implemented |
| 24.11 | Delayed payments | Partially implemented |
| 24.12 | Increased rent | Partially implemented |
| 24.13 | New market opportunities | Partially implemented |
| 24.14 | Events should have causes, consequences and possible player responses. | Partially implemented |
| 24.15 | Avoid arbitrary punishments that cannot be anticipated or mitigated. | Partially implemented |
| 24.16 | Provide news, forecasts and warning indicators where appropriate. | Partially implemented |

## 25. Offline business simulation

| ID | Requirement | Baseline |
|---|---|---|
| 25.1 | Preserve offline-first gameplay. | Partially implemented |
| 25.2 | Businesses with sufficient employees, inventory, operating capital and management should continue limited operations while the player is away. | Partially implemented |
| 25.3 | Calculate offline activity using the same economic rules as active gameplay. | Partially implemented |
| 25.4 | Account for: | Partially implemented |
| 25.5 | Business operating hours | Partially implemented |
| 25.6 | Employee availability | Partially implemented |
| 25.7 | Inventory consumption | Partially implemented |
| 25.8 | Customer demand | Partially implemented |
| 25.9 | Operating expenses | Partially implemented |
| 25.10 | Cash availability | Partially implemented |
| 25.11 | Pending deliveries | Partially implemented |
| 25.12 | Use a configurable offline simulation cap to preserve game balance. | Partially implemented |
| 25.13 | Prevent: | Partially implemented |
| 25.14 | Duplicate offline rewards | Partially implemented |
| 25.15 | Clock rollback exploits | Partially implemented |
| 25.16 | Negative inventory | Partially implemented |
| 25.17 | Repeated settlement of the same transactions | Partially implemented |
| 25.18 | Unlimited passive income | Partially implemented |
| 25.19 | Offline operations must not generate sales when required stock or employees are unavailable. | Partially implemented |

## 26. User interface and management dashboards

| ID | Requirement | Baseline |
|---|---|---|
| 26.1 | Create a professional, mobile-friendly business management interface that respects the original reference boards. | Partially implemented |
| 26.2 | Required screens include: | Partially implemented |
| 26.3 | Player dashboard | Partially implemented |
| 26.4 | Business portfolio | Implemented but unverified |
| 26.5 | Individual business dashboard | Partially implemented |
| 26.6 | Inventory management | Implemented and verified |
| 26.7 | Supplier management | Partially implemented |
| 26.8 | CRM | Implemented but unverified |
| 26.9 | Sales pipeline | Missing |
| 26.10 | Employee management | Partially implemented |
| 26.11 | Project management | Partially implemented |
| 26.12 | Financial statements | Partially implemented |
| 26.13 | Banking | Partially implemented |
| 26.14 | Marketing | Partially implemented |
| 26.15 | Market analysis | Partially implemented |
| 26.16 | Business expansion | Partially implemented |
| 26.17 | Property management | Partially implemented |
| 26.18 | Skills and progression | Partially implemented |
| 26.19 | Notifications | Partially implemented |
| 26.20 | Settings | Implemented but unverified |
| 26.21 | Show charts for revenue, expenses, profit, cash flow, customer growth, inventory, market share and employee performance. | Partially implemented |
| 26.22 | All displayed values must come from the actual simulation state. | Partially implemented |
| 26.23 | Do not create decorative dashboards with fake statistics. | Partially implemented |
| 26.24 | Provide clear touch targets, responsive layouts, readable typography, tooltips and confirmation for major financial decisions. | Partially implemented |
| 26.25 | Use an appropriate production UI framework rather than extending temporary debug interfaces indefinitely. | Partially implemented |

## 27. Character and visual quality

| ID | Requirement | Baseline |
|---|---|---|
| 27.1 | Preserve all original character reference images and visual requirements. | Partially implemented |
| 27.2 | The previous character audit identified shortcomings in facial anatomy, hair, clothing, expressions, movement and mobile optimization. | Partially implemented |
| 27.3 | Continue the existing Blender refinement workflow for Sushil and Shyamlal. | Partially implemented |
| 27.4 | Requirements: | Partially implemented |
| 27.5 | Individually designed facial anatomy | Partially implemented |
| 27.6 | Distinct body proportions | Partially implemented |
| 27.7 | Proper facial topology | Partially implemented |
| 27.8 | Independent eyes and eyelids | Partially implemented |
| 27.9 | Natural facial expressions | Partially implemented |
| 27.10 | Realistic hair and facial hair | Partially implemented |
| 27.11 | Appropriate clothing deformation | Partially implemented |
| 27.12 | Professional skeletal animation | Partially implemented |
| 27.13 | Natural walking and gestures | Partially implemented |
| 27.14 | Mobile-optimized meshes and textures | Partially implemented |
| 27.15 | Appropriate LODs | Partially implemented |
| 27.16 | Provide side-by-side reference comparisons before integrating the revised characters into Unity. | Partially implemented |
| 27.17 | Do not claim exact reference likeness without visual approval. | Partially implemented |
| 27.18 | Do not block independent business simulation development while character approval is pending. | Partially implemented |

## 28. Technical architecture and performance

| ID | Requirement | Baseline |
|---|---|---|
| 28.1 | Maintain compatibility with the existing Unity project version unless an upgrade is justified and approved. | Partially implemented |
| 28.2 | Evaluate and implement appropriate production technologies, including: | Partially implemented |
| 28.3 | Modular C# architecture | Partially implemented |
| 28.4 | ScriptableObject-based definitions | Partially implemented |
| 28.5 | Unity Input System | Missing |
| 28.6 | Animator controllers and blend trees | Partially implemented |
| 28.7 | Unity Humanoid rigs where appropriate | Partially implemented |
| 28.8 | AI Navigation | Missing |
| 28.9 | URP mobile rendering where appropriate | Partially implemented |
| 28.10 | Prefab-based asset organization | Partially implemented |
| 28.11 | Scene management | Partially implemented |
| 28.12 | Object pooling | Partially implemented |
| 28.13 | LOD systems | Missing |
| 28.14 | Texture compression | Partially implemented |
| 28.15 | Efficient serialization | Partially implemented |
| 28.16 | Versioned save files | Partially implemented |
| 28.17 | Avoid unnecessary external paid services. | Partially implemented |
| 28.18 | The game must remain playable without internet access. | Partially implemented |
| 28.19 | Do not perform expensive simulation calculations for every NPC every rendered frame. Use scheduled simulation ticks and aggregate background operations where appropriate. | Partially implemented |
| 28.20 | Profile actual device performance before declaring optimization complete. | Partially implemented |

## 29. Save system and data integrity

| ID | Requirement | Baseline |
|---|---|---|
| 29.1 | Implement a robust, versioned save system. | Partially implemented |
| 29.2 | Persist: | Partially implemented |
| 29.3 | Player state | Partially implemented |
| 29.4 | Personal finances | Partially implemented |
| 29.5 | All businesses | Partially implemented |
| 29.6 | Employees | Partially implemented |
| 29.7 | Customers | Partially implemented |
| 29.8 | CRM records | Implemented but unverified |
| 29.9 | Inventory | Partially implemented |
| 29.10 | Contracts | Partially implemented |
| 29.11 | Financial transactions | Partially implemented |
| 29.12 | Loans | Implemented but unverified |
| 29.13 | Investments | Implemented but unverified |
| 29.14 | Economic state | Partially implemented |
| 29.15 | Competitors | Partially implemented |
| 29.16 | NPC relationships | Partially implemented |
| 29.17 | Progression | Partially implemented |
| 29.18 | Simulation clock | Partially implemented |
| 29.19 | Pending events | Partially implemented |
| 29.20 | Support atomic save writes, backups, integrity checks and migration of existing saves. | Partially implemented |
| 29.21 | Test corrupted saves, interrupted writes, application termination and unexpected restarts. | Partially implemented |
| 29.22 | Ensure no transaction can be applied twice after loading. | Partially implemented |
| 29.23 | Never overwrite the user's existing production save during automated testing. | Partially implemented |

## 30. Development phases

| ID | Requirement | Baseline |
|---|---|---|
| 30.1 | Execute the following phases sequentially, with independently testable checkpoints. | Partially implemented |
| 30.2 | Inspect the latest unfinished changes. | Partially implemented |
| 30.3 | Resolve compilation errors. | Partially implemented |
| 30.4 | Verify existing gameplay. | Partially implemented |
| 30.5 | Create a baseline build. | Partially implemented |
| 30.6 | Establish the requirement traceability matrix. | Partially implemented |
| 30.7 | Implement the shared simulation clock. | Partially implemented |
| 30.8 | Build the economic engine. | Partially implemented |
| 30.9 | Implement accounting. | Partially implemented |
| 30.10 | Introduce persistent entities. | Partially implemented |
| 30.11 | Upgrade save architecture. | Partially implemented |
| 30.12 | Correct artificial business logic. | Partially implemented |
| 30.13 | Complete retail. | Partially implemented |
| 30.14 | Complete software development company. | Partially implemented |
| 30.15 | Complete trading and wholesale. | Partially implemented |
| 30.16 | Integrate all three with shared finance, CRM and economy systems. | Partially implemented |
| 30.17 | Complete marketing. | Partially implemented |
| 30.18 | Complete HR. | Partially implemented |
| 30.19 | Complete competitors. | Partially implemented |
| 30.20 | Complete suppliers. | Partially implemented |
| 30.21 | Complete banking and investments. | Partially implemented |
| 30.22 | Implement bankruptcy and recovery. | Partially implemented |
| 30.23 | Multiple business ownership. | Implemented but unverified |
| 30.24 | Branch management. | Partially implemented |
| 30.25 | Corporate structure. | Partially implemented |
| 30.26 | Career progression. | Partially implemented |
| 30.27 | Player skills. | Partially implemented |
| 30.28 | Life simulation. | Partially implemented |
| 30.29 | Dynamic events. | Partially implemented |
| 30.30 | Functional city locations. | Partially implemented |
| 30.31 | NPC routines. | Partially implemented |
| 30.32 | Complete management UI. | Partially implemented |
| 30.33 | Audio and feedback. | Partially implemented |
| 30.34 | Approved character integration. | Partially implemented |
| 30.35 | Additional industries according to the original roadmap. | Partially implemented |
| 30.36 | Automated tests. | Partially implemented |
| 30.37 | Windows gameplay testing. | Partially implemented |
| 30.38 | Android builds. | Partially implemented |
| 30.39 | Physical device testing. | Partially implemented |
| 30.40 | Performance optimization. | Partially implemented |
| 30.41 | Regression testing. | Partially implemented |
| 30.42 | Final requirement audit. | Partially implemented |
| 30.43 | Do not stop after producing a development plan. Implement the actual systems, integrate them into gameplay and verify them. | Partially implemented |

## 31. Mandatory acceptance tests

| ID | Requirement | Baseline |
|---|---|---|
| 31.1 | At minimum, demonstrate the following scenarios: | Partially implemented |
| 31.2 | Start a new game, obtain employment, earn money, develop skills, save capital and establish a first business. | Partially implemented |
| 31.3 | Purchase stock, configure prices, attract customers, hire employees, pay expenses, calculate profit and replenish inventory. | Partially implemented |
| 31.4 | Acquire a lead, negotiate a contract, hire developers, assign tasks, complete development, test, deliver, collect payment and obtain a maintenance contract. | Partially implemented |
| 31.5 | Purchase inventory, negotiate with suppliers, manage transportation and storage, sell products and experience both profitable and unprofitable trades. | Partially implemented |
| 31.6 | Operate retail, software and trading businesses simultaneously. Delegate responsibilities to managers and review consolidated finances. | Partially implemented |
| 31.7 | Experience negative cash flow, delayed payments, debt and employee expenses. Recover through restructuring or additional employment. | Partially implemented |
| 31.8 | Demonstrate that a competitor's pricing, marketing or service improvements affect actual customer choices and market share. | Partially implemented |
| 31.9 | Save, terminate, reopen and verify all business state. Confirm that offline income and financial transactions are not duplicated. | Partially implemented |
| 31.10 | Run automated simulations covering at least 7, 30, 90 and 365 in-game days using multiple deterministic seeds. | Partially implemented |
| 31.11 | Check: | Partially implemented |
| 31.12 | Accounting consistency | Partially implemented |
| 31.13 | Inventory integrity | Partially implemented |
| 31.14 | Sustainable economic behaviour | Partially implemented |
| 31.15 | Business profitability | Partially implemented |
| 31.16 | Competitor behaviour | Partially implemented |
| 31.17 | Progression balance | Partially implemented |
| 31.18 | Inflation effects | Partially implemented |
| 31.19 | Save compatibility | Partially implemented |
| 31.20 | Absence of unlimited money exploits | Partially implemented |
| 31.21 | If the Samsung Galaxy S25 Ultra is connected and ADB-authorized, install a separate test build and verify: | Partially implemented |
| 31.22 | Touch controls | Partially implemented |
| 31.23 | UI responsiveness | Partially implemented |
| 31.24 | Business management workflows | Partially implemented |
| 31.25 | Save and reload | Partially implemented |
| 31.26 | Application backgrounding | Partially implemented |
| 31.27 | Offline operation | Partially implemented |
| 31.28 | Frame rate | Partially implemented |
| 31.29 | Memory consumption | Partially implemented |
| 31.30 | Thermal behaviour | Blocked |
| 31.31 | Battery consumption | Blocked |
| 31.32 | At least 30 minutes of continuous gameplay | Blocked |
| 31.33 | If the device is unavailable, mark hardware-dependent tests as blocked rather than passed. | Partially implemented |

## 32. Development discipline

| ID | Requirement | Baseline |
|---|---|---|
| 32.1 | Follow these mandatory rules: | Partially implemented |
| 32.2 | 1. Do not restart the existing project. | Partially implemented |
| 32.3 | 2. Do not introduce disconnected features. | Partially implemented |
| 32.4 | 3. Do not use placeholder logic as a final implementation. | Partially implemented |
| 32.5 | 4. Do not fake financial data, screenshots or test results. | Partially implemented |
| 32.6 | 5. Do not mark features complete merely because they compile. | Partially implemented |
| 32.7 | 6. Do not introduce guaranteed profits or unlimited money exploits. | Partially implemented |
| 32.8 | 7. Do not break existing working functionality. | Partially implemented |
| 32.9 | 8. Do not overwrite existing user saves. | Partially implemented |
| 32.10 | 9. Do not purchase assets or paid services without approval. | Partially implemented |
| 32.11 | 10. Do not integrate unapproved character replacements. | Partially implemented |
| 32.12 | 11. Do not silently reduce the original game scope. | Partially implemented |
| 32.13 | 12. Do not repeatedly ask for approval for ordinary reversible engineering decisions. | Partially implemented |
| 32.14 | 13. Document assumptions and balance parameters. | Partially implemented |
| 32.15 | 14. Keep the project buildable at every major checkpoint. | Partially implemented |
| 32.16 | 15. Continue implementation until the requirements are satisfied or a genuine blocker is encountered. | Partially implemented |
| 32.17 | Maintain a persistent development checkpoint document so that work can resume correctly if the session is interrupted or workspace credits are exhausted. | Partially implemented |

## 33. Required deliverables

| ID | Requirement | Baseline |
|---|---|---|
| 33.1 | Maintain and update: | Partially implemented |
| 33.2 | `MASTER_IMPLEMENTATION_PLAN.md` | Partially implemented |
| 33.3 | `REQUIREMENTS_TRACEABILITY.md` | Partially implemented |
| 33.4 | `ECONOMY_DESIGN.md` | Partially implemented |
| 33.5 | `BUSINESS_ARCHITECTURE.md` | Partially implemented |
| 33.6 | `GAME_BALANCE.md` | Partially implemented |
| 33.7 | `IMPLEMENTATION_PROGRESS.md` | Partially implemented |
| 33.8 | `TESTS.md` | Partially implemented |
| 33.9 | `TASKS.md` | Partially implemented |
| 33.10 | `KNOWN_ISSUES.md` | Partially implemented |
| 33.11 | `CHANGELOG.md` | Partially implemented |
| 33.12 | `README.md` | Partially implemented |
| 33.13 | Provide: | Partially implemented |
| 33.14 | Updated Unity source code | Partially implemented |
| 33.15 | Updated configuration assets | Partially implemented |
| 33.16 | Automated test suite | Partially implemented |
| 33.17 | Windows playable build | Partially implemented |
| 33.18 | Android APK | Partially implemented |
| 33.19 | Actual gameplay screenshots | Partially implemented |
| 33.20 | Gameplay demonstration video | Partially implemented |
| 33.21 | Financial simulation reports | Partially implemented |
| 33.22 | Performance profiling results | Partially implemented |
| 33.23 | Updated visual audit | Partially implemented |
| 33.24 | Save migration report | Partially implemented |
| 33.25 | Final requirement traceability report | Partially implemented |
| 33.26 | For every requirement, document the implementation location, test case, test result and any remaining limitations. | Partially implemented |

## 34. Final definition of done

| ID | Requirement | Baseline |
|---|---|---|
| 34.1 | The project is not complete until the player can experience a meaningful, interconnected entrepreneurial journey from employment to owning and managing multiple companies. | Partially implemented |
| 34.2 | The game must demonstrate: | Partially implemented |
| 34.3 | Realistic business decision-making | Partially implemented |
| 34.4 | Dynamic customer behaviour | Partially implemented |
| 34.5 | Genuine competition | Partially implemented |
| 34.6 | Financial risk and recovery | Partially implemented |
| 34.7 | Meaningful employee management | Partially implemented |
| 34.8 | Marketing and customer acquisition | Partially implemented |
| 34.9 | Accurate accounting | Missing |
| 34.10 | Multiple business ownership | Implemented but unverified |
| 34.11 | Skill-based progression | Partially implemented |
| 34.12 | Life simulation | Partially implemented |
| 34.13 | Persistent NPC relationships | Partially implemented |
| 34.14 | Functional city interactions | Partially implemented |
| 34.15 | Reliable offline gameplay | Partially implemented |
| 34.16 | Stable Windows and Android builds | Partially implemented |
| 34.17 | The player should succeed because of effective planning, execution, financial management and strategic decisions, not because the game automatically generates increasing amounts of money. | Partially implemented |
| 34.18 | Begin immediately by auditing the current repository, recovering the unfinished implementation, establishing a verified baseline and executing Phase 1. | Partially implemented |
| 34.19 | Continue through the remaining phases without stopping at superficial implementations. If any requirement cannot be completed, explicitly report the blocker, preserve completed work and identify the exact remaining steps. | Partially implemented |
| 34.20 | **Our goal is not another ordinary tycoon game. Our goal is a deep, immersive entrepreneurship and business simulation where the player learns how to build, operate, grow and manage a business empire.** | Partially implemented |
