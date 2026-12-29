# Runtime map

The existing Neighborhood scene owns Town. Its partial classes render the district, take input and display the phone. OperationsUI, LedgerUI and Portfolio read RunState and submit actions. Rules live in Assets/Resources/Economy.json. Other product definitions and behavioral constants still live in C#.

| RunState source under Assets | Responsibility |
|---|---|
| Simulation.cs | Seeded market, bootstrap, accounts, transaction IDs, equity and stock checks |
| SimulationClock.cs | Action intervals, deliveries, hourly work, payroll, overnight close, offline replay |
| Week.cs | Retail lots, shelves, shopper selection, price comparisons and service |
| Ventures.cs | Contract pipeline, payment terms, commodities and investments |
| Operations.cs | Hiring decisions, training, advertising, transfers and liquidation |
| RunState.cs | Versioned envelope and recovery |

An action can cross multiple hour boundaries. One clock drives foreground and away work. Save validation reopens the temporary envelope before promotion. Never read UI totals back into balances. Add a new operation with a journal posting, a failure path and a deterministic fixture in Assets/Editor/SimulationTests.cs. The current partial classes share mutable state. Business IDs are fixed account indices, so opening several locations in one industry still requires a schema change.
