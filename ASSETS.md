# Art manifest

SourceArt/ref0.png and ref1.png are the supplied turnaround and supporting lineup. Import.cs extracts the front poses with a simple background key. Occasional edge pixels and loss of near-white details are possible. NPCs 0–7 are Arjun, Meera, Rohan, Kavya, Aditya, Panditji, Nisha and Shyamlal. 8–15 are courier, chef, clerk, builder, boutique owner, driver, consultant and property manager. Only 0, 1, 3, 5, 7, 10 and 12 currently appear. The boutique owner plays the customer.

SourceArt/ref2.png is the supplied UI board. SourceArt/ref3.png is the supplied empire board, source of the HUD portrait and unused store preview. SourceArt/hero.png, Assets/Resources/city.png and shop.png are generated for this project from the empire board. h0–3 are cropped player views with the left profile mirrored. To regenerate crops run the compiled Import.cs in a scratch directory containing the five SourceArt PNGs and copy the resulting crops to Assets/Resources.

These are 2D textures. No purchased assets, third-party character models or audio. Verify rights to the supplied art before distribution.

## 3D update

The builder in Citizen.cs uses articulated 3D profiles and meshes with texture regions from cast.png and support.png (copies of supplied ref0 and ref1), the h0 player view and NPC clothing crops. District.cs maps regions of city.png and shop.png to building facades, signage and shelves. Model.cs and Sun.shader implement geometry and stylized shading. The game does not require external asset downloads. The earlier sprite and background descriptions above refer to the prior build.
