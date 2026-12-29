# Retail planning and appointments

## Economic checks

The editor uses a disposable seeded shop and sets prices to $6. A shopper with three stamps pays $3 for the first item and $4 for the paired item. Cash rises by $7, two stock units leave the shop, one order is recorded and stamps reset. Both lot costs are expensed. The fixture checks inventory and balance sheet consistency. The $7 represents revenue. This offer can lose money.

A second shopper facing a $100 price refuses the sale. Ten units and three stamps remain. The order count stays at zero. Another check closes the store and verifies that tomorrow’s forecast includes demand. Forecast accuracy over a season has not been measured.

## Calendar and persistence

The tests reject a duplicate 09:00 slot and complete the booked call. Advancing through the next booking in offline mode records one miss. The save fixture restores a noon booking, two stamps, promotion flags and one day of demand. Cancellation prevents a later miss. Existing migration and recovery tests use generated fixtures. Archived player saves and abrupt device shutdown remain untested.

## Scope

- Estimates use the ceiling of mean daily primary requests over up to seven days, including potential demand when the shop was not open. The opening estimate divides expected traffic evenly. Expiring lots are excluded. Shortage cost uses immediate unit costs and assumes supply is available.
- Clients have changing commercial needs driven by complaints, account type, preferences and rewards. These do not model independent long-term goals or city travel. The calendar has ten contacts, one outstanding booking per contact and a one-hour arrival window.
- The screenshots use seeded bookings and stamps in the Windows player. Calendar and planner screens are opened programmatically. Android touch, accessibility, thermal and frame-time tests require a connected phone.
- The existing café video demonstrates workplace gameplay from the earlier workplace checkpoint. It does not demonstrate the planner.
