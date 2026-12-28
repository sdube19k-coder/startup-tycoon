# Startup Tycoon • 3D neighborhood

Open Assets/Neighborhood.unity in Unity 6000.3.31f1 and press Play. Town constructs the neighborhood and articulated characters at runtime. Use the Town menu to build for the selected platform. Builds go into Build/3D. Earlier builds in Build/Windows and Build/StartupTycoon.apk share the same save format and application identifier.

## Play

Tap a character, use Go to task or use the joystick. WASD moves on desktop. E interacts or walks toward the task. Esc opens the pause and save menu. Follow Shyamlal through delivery pickup, stocking, checkout and payday. Four shifts cover a $200 stall and $100 in starter supplies. Lease from Panditji, buy stock from Arjun and return to the stall to trade.

## Where to edit

District.cs constructs the street, shops, stall and market. Model.cs builds geometry and texture coordinates. Citizen.cs defines the joint hierarchy and gait. TownWorld.cs handles projection, actors, camera and conversations. Town.cs handles UI and task progression. RunState.cs handles balances, inventory and saves.

The test mode -townTest runs a scripted first shift in a normal Windows game window, bypasses saves, writes images under Build/3D and exits. Keep the executable beside its data folders.
