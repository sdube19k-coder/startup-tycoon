# Shipments, reviews and retail marketing

The [register](../REQUIREMENTS_TRACEABILITY.md) counts 191 verified, 652 partial and 14 blocked rows. The 72 newly verified rows include implementation, tests of existing behaviour and six deliverable checks. These counts include headings and overlapping requirements.

## Acceptance evidence

Unity 6000.3.31f1 ran BuildTown.Windows and BuildTown.Android. Both builds succeeded. BuildTown.Test repeated the Win64 editor suite. The 32 [Windows](windows.csv) and [Android target](economy.csv) scenarios agree except for elapsed time. The Windows executable ran with -townTest at 504 by 896. It earned $50, returned from the square and passed the owned shop check. Android APK v2 verification passed. [Checksums](checksums.txt) cover both packages. The videos are from earlier builds.

| Suite | Observed result | Limit |
|---|---|---|
| DeskChecks and SimulationTests D | Landed cost matched cash debit. Pending grade did not alter settled value. Earliest purchase sold first. Storage reduced margin. Zero supply blocked buying. Negotiation changed a bid and the contract paid the sum of two grades. Separate seeds produced profit and loss. | One pending purchase per commodity. Negotiation here is with a buyer. Supplier negotiation in the example workday concerns retail. |
| DeskChecks and Verification | Migrated aggregate cargo reconciled, and stock transferred into retail. Customers had unique names and IDs. Discounts, preferences and spending affected checkout. | Aggregate saves retain total cost and grade but cannot recover original supplier, historical freight or exact lot ordering. Legacy rows identify those shipments. |
| DeskChecks, BusinessDay and SimulationTests | Reviewed buyer output and pay, changed shifts, recognised work, prevented duplicate reviews, charged for coaching, paid bonus, granted leave, terminated, replaced and observed resignation. Other fixtures covered posting, interviewing, hiring, promotion and training. | Three core roles. Branch staffing is separate. The review shows seven recent shifts out of 28 recorded. |
| CampaignChecks | Four seeded runs per channel across eleven channels, including eligible repeat customers. Verified exclusive scheduling, charges, duration, reach, CRM events and losing campaigns. Email to prospects returned −100%. Separate sales tests checked receipts, cost per new buyer, conversion and exclusion of unrelated orders. | One original retail shop and five addressable contacts. Lead attribution is not proof the promotion caused the sale. Costs per new buyer round up. No new population is generated. |
| RestartChecks | Three processes matched the complete serialized state including an active campaign and shipment. Four offline hours changed 151 entries to 160. A second reopen preserved the result and temporary file recovery passed. | Isolated Unity editor save, not Android lifecycle testing. |

## Visual review and outstanding work

Reviewed [market](../docs/simulation/Operations61.png), [shipment](../docs/simulation/Operations82.png), [review](../docs/simulation/Operations83.png) and [campaign](../docs/simulation/Operations84.png) tables in the portrait Windows player. The samples show two vendors, a negative shipment margin, two payroll records and an unconverted campaign. Phone readability, touch, battery and thermal behaviour remain untested because adb devices -l listed no devices.

The [Blender comparison](../P0/V5/Review.html) remains outside Unity pending visual review. Outstanding work includes character likeness, animation and environment quality, cross-company CRM and staffing, deeper supplier negotiation, industry-specific operations and hardware testing. See each partial or blocked row in the register for scope.
