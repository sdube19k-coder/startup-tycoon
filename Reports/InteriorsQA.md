# Physical workplace checkpoint

## What was exercised

| Test | Evidence | Scope |
|---|---|---|
| Venue walkthrough | City path into the café, ingredients, prep, customer, host and exit passed. The player loaded the remaining 14 rooms and wrote screenshots. | A funded test fixture selects destinations and confirms actions programmatically. Additional rooms were entered directly. This does not exercise every touch hitbox. |
| Guest checkout | Seed 309, day 3. Starting balance $19,391. Four portions cost $20. Cooking used two. The guest paid $16. One prepared meal and two ingredients remained at $19,387. | A $4 cash decrease before overhead. Remaining food is consumed or discarded by close. |
| Customer decisions | In an independent 14-day fixture, low hygiene prevented preparation. Cleaning restored service. 13 purchases and one refusal. The suite checks guest balances on payment and no revenue on rejection. | One repeat buyer and one price. No claim of general balance. |
| Desk operations | Registered a studio, hired its developer, prevented a duplicate daily supplier negotiation, borrowed at the bank. | Simulation handlers. No device UI automation. |
| Venue save | Reloaded venue 11, selected item 2 and rapport 8 from a generated envelope. Existing v1, portfolio and offline fixtures retained. | Room positions, active visitors and unfinished gestures restart on load. |
| Performance | After visiting all locations the Windows player reported 8,531,968 managed bytes and 178,334,320 Unity allocated bytes.  | Different memory measures. The recording uses a 24 fps capture clock. No measured sustained fps or Android performance result. |

The simulation tests live in Assets/Editor/SimulationTests.cs. BuildTown.Windows and BuildTown.Android run them before packaging. For the player walkthrough prepare Build/Sim/MarketFrames and run the Windows executable with -townTest -venueTest -townClip -screen-fullscreen 0 -screen-width 504 -screen-height 896. Test mode suppresses user saves. Build/Sim/MarketShift.mp4 encodes the 874 captured frames at 24 fps. The graphics backend logged D3D12 timing and diagnostics warnings.

## Routes and routines

The editor checked 75 station approaches from the entrance, all 375 ordered pairs including self routes and all 75 station-to-reception paths. It sampled each station-to-station segment for fixture collisions. The player also waited for the seated pose before capturing the café guest. Other rooms have screenshot coverage. Their complete guest cycles were not timed.

[Café](../docs/venues/Venue1.png) · [Logistics](../docs/venues/Venue2.png) · [Property](../docs/venues/Venue3.png) · [Factory](../docs/venues/Venue4.png) · [Builder](../docs/venues/Venue5.png) · [Fashion](../docs/venues/Venue6.png) · [Fitness](../docs/venues/Venue7.png) · [Garage](../docs/venues/Venue8.png) · [Tech](../docs/venues/Venue9.png) · [Hotel](../docs/venues/Venue10.png) · [Studio](../docs/venues/Venue11.png) · [Depot](../docs/venues/Venue12.png) · [Bank](../docs/venues/Venue13.png) · [Branch](../docs/venues/Venue14.png) · [Head office](../docs/venues/Venue15.png)

## Visual review

[Dining](../docs/venues/Dining.png) and [Meera](../docs/venues/Station4.png) show the table and counter sequence. The earlier overhead sign overlapped the HUD, the round table had an open top and a marker covered the guest. The revised captures show the raised header clearance, capped table and repositioned prompt. Ambient shading, accent lights, room trim and the separate counter camera make the stations easier to distinguish.

[Studio](../docs/venues/Venue11.png), [depot](../docs/venues/Venue12.png), [bank](../docs/venues/Venue13.png), [fitness](../docs/venues/Host7.png) and [garage](../docs/venues/Host8.png) use the same shell with room-specific fittings. The figures use procedural rigs and the supplied board artwork. Close-ups still show simplified facial geometry, smooth rigid hair masses, repeated gestures and limited cloth response. The V4 approval gate remains open.

## Implementation boundaries

- The directory navigates to defined street points. The Enter shortcut appears within walking range. Some points share an existing block. There is no seamless door animation or distinct street facade for every tenant.
- Staff availability follows business hours. Guests enter, approach, wait, leave or dine. One active guest and a second waiting guest can share the room with a specialist. These actors do not maintain independent city-wide households, commutes or long-term goals. Adjacent characters may overlap in tight turns.
- The route planner checks station footprints with pedestrian clearance. The last step to a café chair uses a dedicated seating path. No full navigation mesh, dynamic crowd solver or seated animation for every role.
- The café, office, bank and depot have direct economic tests. Other businesses share the sector-specific simulation commands. Full recruiting, advanced contract and investment controls remain in the phone. Price and purchase decisions remain actionable through dashboards.
- Physical Android scenario J is still blocked until an authorized device appears in ADB.

Both Unity batch builds exited successfully. All 32 editor simulation rows matched across targets after excluding elapsed time. The Windows player passed shift, square round trip and owned shop checks. The ZIP contains the executable, UnityPlayer.dll and Assembly-CSharp.dll. Android build tools verified the APK v2 signature. ADB returned no device. Hardware acceptance is open.
