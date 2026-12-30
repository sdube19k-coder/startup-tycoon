# Retail, software and save acceptance checks

The [register](../REQUIREMENTS_TRACEABILITY.md) has 857 rows including headings and repeated requirements. This pass moved 84 partial rows and all 26 previously unverified rows into verified scope. The totals are 119 verified, 724 partial and 14 blocked. These are requirement rows, not a percentage of production readiness.

## Reproduction and results

Both Unity 6000.3.31f1 target builds ran the editor simulation suite. The [Windows](windows.csv) and [Android target](economy.csv) runs agreed on all 32 rows excluding execution time. These are editor results. The Windows player completed the square round trip and the owned shop check. The Android package passed apksigner v2 verification. See [SHA-256 values](checksums.txt).

| Test in Assets/Editor | What passed | Scope |
|---|---|---|
| Verification | Five products, shelf and storage limits, stock loss, expiry, three vendor quotes, delayed replenishment, customer budgets, sensitivity, preferences, timing, patience, discounts and save restoration | Ten retail contacts, seeded transactions |
| BusinessDay | Breakfast, ordering, opening, checkout, client call, training, bank loan, supplier negotiation, statements, home, payroll, rent and repayment | Gameplay API, not a physical walk. Training is not a formal performance review. |
| BusinessDay | Cash movement, sales, expenses, net and equity for 1, 7, 30 and 365 day windows. Invoice receipt, overdue credit refusal and settlement | Rolling windows on a short fixture. Ratios and category splits need independent validation. |
| StudioChecks | Eight lead sources, ten project scopes, four billing methods, revisions, review, demo, deferred income, single invoice, collection and cancellation refund | Seeded eligibility and client budget. Not all combinations or negotiation outcomes. |
| StudioChecks | Launch gate, acquisition, support costs, monthly billing, eventual loss of every subscriber without service | Seeded completed project, 31 maintained days then 60 neglected days |

Run RestartChecks.Prepare, RestartChecks.Resume and RestartChecks.Verify as separate Unity batch invocations with -executeMethod and -quit, in order. The test redirects saves to Build/Sim/RestartQA. The prepared journal held 142 entries with a client advance and supplier credit. After four simulated offline hours it matched the 150-entry reference state. A third process matched the complete serialized state without duplicating transactions or inventory and exercised recovery from a temporary file. This does not simulate an Android process kill.

## Open verification

ADB returned no attached devices. Installation, touch input, backgrounding, frame pacing, memory, heat and battery over 30 minutes are blocked. The five new screenshots are from the Windows player. [Blender review](../P0/V5/Review.html) compares supplied artwork with two iterations. Open the local HTML from a checkout. Character likeness, animation and city art remain subject to review. No replacement meshes were imported.
