# Startup Tycoon • 3D neighborhood

Open Assets/Neighborhood.unity in Unity 6000.3.31f1 and press Play. Town constructs the neighborhood and articulated characters at runtime. Use the Town menu to build for the selected platform. Builds go into Build/Quarter. Earlier builds in Build/Studio, Build/3D, Build/Windows and Build/StartupTycoon.apk share the same save format and application identifier.

## Play

Tap a character, use Go to task or use the joystick. WASD moves on desktop. E interacts or walks toward the task. Esc opens the pause and save menu. Follow Shyamlal through delivery pickup, stocking, checkout and payday. Four shifts cover a $200 stall and $100 in starter supplies. Lease from Panditji, buy stock from Arjun and return to the stall to trade.

## Where to edit

District.cs constructs the street, shops, stall and market. Model.cs builds geometry and texture coordinates. Citizen.cs defines the joint hierarchy and gait. Portrait.cs deforms the face mesh. Atelier.cs creates hair and garment details. TownWorld.cs handles projection, actors, camera and conversations. Town.cs handles UI and task progression. RunState.cs handles balances, inventory and saves.

The test mode -townTest runs a scripted first shift in a normal Windows game window, bypasses saves, writes images under Build/Quarter and exits. Keep the executable beside its data folders.

Outside, open the menu and choose Visit Fountain Square to cross the road. Track current task takes you back to the mission. Hold left Shift while using WASD to move faster.

Rig.cs creates the weighted skeleton and joint bending. Hair.cs builds curved locks. Avenue.cs creates the fountain, planting, promenade, vehicles and furniture. Promenade.cs handles the street crossing.

The silent FirstShift.mp4 preview shows the Windows player running a scripted shift. To record again, create a clean Frames directory under Build/Quarter and run the player with -townTest -townClip. The capture uses 24 fps simulation time. It does not measure device performance.
