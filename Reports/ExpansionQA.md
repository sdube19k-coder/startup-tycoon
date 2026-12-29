# Expansion checkpoint

Unity 6000.3.31f1. Tests run through Assets/Editor/SimulationTests.cs on both pre-build paths. These are editor tests. Use BuildTown.Test to rerun. See [original assertions](SimulationQA.md) for the scope of A–I. The following checks extend that suite.

## Test evidence

| ID | Fixture and observed result | Coverage boundary |
|---|---|---|
| Branch | Three regions and one franchise over 90 closures. Each sold goods. Consolidated net reconciled to retail plus site results. Reload restored customer event count and locations. Liquidation cleared plant. | One staffing model per location |
| Group | A $50 upstream transfer increased HQ cash by $50 without changing group cash flow, revenue, expenses, contributed capital or personal net worth. A second immediate acquisition did not add another company. | Only site accounts participate. Group membership uses current ownership for the displayed 30 days. |
| Contracts | Signed all three studio agreements before completing any. Verified each reached invoice, then each collected once and outstanding receivables reached zero. | Test fixes quotes to budget and gives each a seven-day deadline. |
| Wholesale | Co-op, two shipments, negotiated buyer order, sale, zero remaining quantity and cleared obligation. | No comprehensive price or default sweep |
| CRM | Buyer call clears scheduled reminder and updates follow-up window. Branch history survives reload. | Complaint and referral paths need separate play tests |
| Staffing | Job advertisement, interview, accepted offer, eight closes and one promotion. | High salary fixture |
| Credit | Draw and scheduled repayment, monthly apartment levy, filing and balanced accounts. | Protection and repeated delinquency need full scenarios |
| Career | Original five completion paths each credited one experience point. Purchased housing, furnishings and vehicle and sold vehicle. | Completion state injected for three task panels. Four advanced assignments need interactive validation. |
| Mixed | Started $45,000, three main companies, ten additional sectors and a managed site. Simulated 365 closes with 15 accounts. Ended with $6,996 and 18,228 entries. Restored site count, journal count and cash. | Most sites left idle after initial operations. This tests persistence and accounting under costs. |
| Visual | Blender 5.2.2 produced separate V4 scenes and face, body and expression renders. Eye opening, gaze, eyebrows, jaw proportions, moustache and hair changed. | The faces remain stylized with smooth skin and sculpted locks. Review is pending. No replacement in Unity. |

## Industry test

For each industry the test opens eight independent $5,000 fixtures, confirms no automatic sale on launch, executes the listed actions, checks accounting after each action, closes a day and liquidates. The count is runs with positive sales revenue. It does not imply profitability. First pass exposed identical demand draws across all industries. The rerun includes industry-specific draws and demand modifiers.

| Industry | Path | Runs with sales |
|---|---|---:|
| Café | Buy ingredients, prepare, seat | 6/8 |
| Logistics | Refuel, load, drive | 6/8 |
| Property | Purchase unit, list, collect | 5/8 |
| Manufacturing | Source metal, manufacture, ship | 5/8 |
| Construction | Buy supplies, bid, four milestones | 6/8 |
| Fashion | Buy basics, sell at current trend | 7/8 |
| Fitness | Advertise, class, renewal | 8/8 |
| Garage | Buy parts, diagnose, repair twice, return | 6/8 |
| Technology | Develop, debug twice, release | 6/8 |
| Hospitality | Clean, book, night close, checkout | 6/8 |

## Migration and profiling

The new fields extend the v2 JSON envelope. Older active invoices without a per-contract amount inherit the previous aggregate receivable. The legacy v1 fixture and generated v2 records passed. An actual user save, full process termination and mobile storage interruption remain unverified. Retain backups. The journal and customer history still grow without compaction.

[Windows editor timings](windows.csv) and [Android pre-build timings](economy.csv) are cumulative milliseconds including audit checks. The mixed-company fixture is separate. The player capture uses a scripted shift and a separate funded portfolio fixture for screen inspection. Hardware scenario J is blocked by an empty ADB device list.
