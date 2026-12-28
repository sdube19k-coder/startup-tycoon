# Art manifest

SourceArt/ref0.png and ref1.png are the supplied turnaround and supporting lineup. Import.cs extracts the front poses with a simple background key. Occasional edge pixels and loss of near-white details are possible. NPCs 0–7 are Arjun, Meera, Rohan, Kavya, Aditya, Panditji, Nisha and Shyamlal. 8–15 are courier, chef, clerk, builder, boutique owner, driver, consultant and property manager. Only 0, 1, 3, 5, 7, 10 and 12 currently appear. The boutique owner plays the customer.

SourceArt/ref2.png is the supplied UI board. SourceArt/ref3.png is the supplied empire board, source of the HUD portrait and unused store preview. SourceArt/hero.png, Assets/Resources/city.png and shop.png are generated for this project from the empire board. h0–3 are cropped player views with the left profile mirrored. To regenerate crops run the compiled Import.cs in a scratch directory containing the five SourceArt PNGs and copy the resulting crops to Assets/Resources.

These are 2D textures. No purchased assets, third-party character models or audio. Verify rights to the supplied art before distribution.

## 3D update

The builder in Citizen.cs uses articulated 3D profiles and meshes with texture regions from cast.png and support.png (copies of supplied ref0 and ref1), the h0 player view and NPC clothing crops. District.cs maps regions of city.png and shop.png to building facades, signage and shelves. Model.cs and Sun.shader implement geometry and stylized shading. The game does not require external asset downloads. The earlier sprite and background descriptions above refer to the prior build.

## Studio character and lighting update

PortraitAtlas.png and GarmentAtlas.png are generated texture sheets adapted from the three supplied boards in SourceArt (ref0, ref1, ref3). Each sheet has two rows of four cells. The first row contains Sushil, Shyamlal, Panditji and Arjun. The second contains Meera, Kavya, the clerk and the customer. Landmark positions for each head are in Citizen.cs. Portrait.cs drives the head mesh. Atelier.cs adds curved locks of hair, clothing trim and accessories. These are interpretations of the boards. There are no imported character rigs or recorded voices.

The previous sprite and cast sheets remain available for reference. The Studio build uses the new textures on the character meshes. The plaza and interior use procedural geometry, the existing facade and shop textures, a Unity directional light, real-time shadows and a custom shader for fill and rim lighting.

## Market Quarter update

Rig.cs builds and binds continuous arm and leg meshes, garments, digits and footwear at runtime. Portrait.cs remains the separate facial deformation system. Hair.cs generates swept mesh locks with strand highlights and a moving parent bone. Accessories include rigid attachments. The project does not include external FBX files or Unity Humanoid retargeting.

Avenue.cs adds original procedural street and waterfront geometry. Water motion and hair highlights run in Sun.shader. Trees and planting beds use seeded folded leaf meshes. Vehicles are scenery.
