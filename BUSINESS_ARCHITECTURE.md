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

An action can cross multiple hour boundaries. One clock drives foreground and away work. Save validation reopens the temporary envelope before promotion. Never read UI totals back into balances. Add a new operation with a journal posting, a failure path and a deterministic fixture in Assets/Editor/SimulationTests.cs. The current partial classes share mutable state. Accounts 0–3 retain their original meaning. Additional locations append stable slots that survive closure.


## Expansion source map

Network and NetworkUI own branch stock, service and CRM interactions. Group owns HQ transfers and acquisition limits. Industries and IndustryUI handle sector-specific actions and closing. Pipeline holds concurrent agreements and collections. Wholesale and TradeUI handle tender terms and seven-day quotes. Lifestyle and CareerUI drive personal and employment actions. Recruitment and Administration share the Office controls in AdministrationUI. All are part of the existing RunState or Town.

The shared clock calls settlement and operating routines. Resources/Economy.json defines tax and market defaults. Industry and role constants remain in code. The production transition to prefab workflows, animator graphs, navigation, asynchronous persistence and measured mobile memory limits is unfinished.

## Workplace execution

Town routes street navigation through VenueWalk. Placement is independent of player save coordinates. Entering stores the venue ID and the selection. A fresh visit restores the room at its entrance. Two inactive room models can remain cached. Workplace and Furnishings batch static objects. VenueScene reuses actors, applies distance-driven gait, hand and sitting poses, and transitions to the counter camera. VenueEconomy calls the same business commands as the management panels. A temporary customer override is cleared after each operation. It is never serialized.

## Workplace layouts and routines

FloorPlan owns station positions, directions and walking clearance. Workplace creates fixtures from it. VenueWalk and VenueScene use the same paths. A visitor approaching a counter never posts a sale on arrival. AtStation resolves the economic action.

## Stock planning and client calls

Planning stores a rolling 35-value array on RunState. ContactCard stores an absolute meeting minute, misses, stamps and goals met. Advance checks bookings even during offline simulation. Serve posts each lot separately and records the combined basket once in CRM.

## Company operations and markets

Record stores the controlling account on each journal entry. GroupResult filters posted ownership. Specialist work calls ProcessSite through the hourly clock without recursively advancing time. Customer demand and resource checks still apply.

## Competition, shifts and recovery

RetailMarket prepares per-product costs and quantities from aggregate balances on first load. RoomCrew uses physical positions for one waiting customer and one assigned employee. Only the simulation posts economic actions. Receivership clears site assets and moves the remaining guaranteed debt to the player.

## Retail and studio update

Procurement and TradeCredit manage orders and bills on RunState. StudioDeals handles scoped projects, Subscription runs nightly service and billing, and ReportsPanel groups the existing journal into rolling windows. These use the shared simulation save.

## Shipments, reviews and marketing

Cargo is a FIFO subledger reconciled to quantity, grade and book value. Employee records retain shift snapshots. Campaigns maintain unique retail contact masks and track checkout margins.

## Client records and pipeline

ClientBook projects retail, software and wholesale opportunities from existing simulation data. Agreements, referrals and cases persist in RunState.

## Offline and store operations

AwayReport uses the same clock and journal as active play. Outlet stores stay rates, guest identities, current contract customer and table release times.

## Finance and personal life

Banking stores personal reserves at book value and keeps itemized tax filings. RestPlan applies overnight recovery before assessment. Wardrobe uses per-renderer properties on the existing Unity player.
