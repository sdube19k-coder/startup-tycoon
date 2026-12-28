Startup Tycoon — Master Game Design & Unity Implementation Document
Product brief

Startup Tycoon (working title) is an offline, single-player Android business and life simulator. The player controls a character in a small explorable city, works jobs, opens businesses and grows from a rented room to a diversified empire. The experience must feel like a game, not a CRM. Target organic Play Store discovery; no paid acquisition or dedicated server required for launch. Demand and pricing remain unvalidated.

1. Core gameplay

Explore → interact → complete a task → earn money → buy stock or equipment → serve customers → reinvest → unlock new opportunities. Start with a short playable tutorial: leave home, walk to a shop, accept a shift, stock shelves, serve customers, collect wages and save toward a stall. Every upgrade should visibly change the world. Menus supplement physical gameplay rather than replace it.

MVP: one neighborhood, one home, one employer, one player-owned shop, one supplier and one bank interface; three job tasks, five mission templates, three shop upgrades, one rival and a seven-day in-game progression arc. Expansion: restaurants, logistics, technology companies, factories, vehicles, acquisitions, international markets and multiple districts. No multiplayer, accounts, live markets or cloud sync in MVP.

2. Art direction and camera

Use stylized low-poly 3D, warm daylight, readable silhouettes, soft shadows and a cheerful contemporary town. Original art only; Clash of Clans is a camera reference, not an asset or UI reference. Orthographic camera pitched 45 degrees, yaw 45 degrees, follow player smoothly; initial orthographic size 8–12 world units, adjustable after device tests. Keep roofs removable or fade them when entering buildings. Ground plane XZ, Y up, 1 Unity unit = 1 metre. Use modular 2 m and 4 m building pieces. Palette: asphalt #59636D, grass #83B76A, walls #F0D9B5, roof #B65D48, interaction teal #168C89, warning amber #E8A23D. Avoid photorealism and dense decoration. Portrait orientation initially, landscape only if usability testing warrants it.

3. Character production specification

All characters use a common adult stylized humanoid skeleton: approximately 1.7 m tall, 4.5 heads high, rounded head, simplified nose and ears, readable eyes and eyebrows, mitten-like hands with thumb, broad shoes. Neutral A-pose; root at ground between feet, forward +Z, up +Y. Use distinct silhouettes and varied skin tones, hair and body shapes without caricature. Target 1,500–3,000 triangles per character including clothing; one shared 512 or 1024 texture atlas per character family, one opaque material where practical. These are budgets to profile, not measured limits.

Character	Appearance and silhouette	Gameplay role
Player	Customizable skin, short or tied hair, teal jacket, cream shirt, dark trousers, sneakers, small backpack	Controllable founder; clothing evolves with progression
Shopkeeper	Rounded silhouette, rolled sleeves, mustard apron, short hair	First employer and tutorial mentor
Customer	Casual tops, varied hair, bags and body shapes	Browses, queues, purchases, leaves feedback
Supplier	Sturdy silhouette, navy workwear, cap, parcel	Delivers stock and offers contracts
Employee	Neutral uniform with color variants, name badge	Stocks shelves and serves customers
Banker	Slim jacket, muted blue palette, glasses optional	Explains loans and repayment
Rival	Distinct maroon jacket, angular hair silhouette	Competes through price and service
Investor	Smart casual charcoal jacket, tablet	Later-stage funding missions
Mechanic	Olive overalls, tool belt	Later vehicle upgrades

Create front, side, rear and three-quarter views for each base model; check silhouettes at gameplay zoom. Use modular hair, tops, bottoms and accessories attached to compatible bones. Export FBX with textures, rig and animation clips; verify humanoid Avatar mapping in Unity. Procedural meshes are acceptable for prototype, but replace visually poor placeholders before release. Do not claim that a generated concept image is a rigged model.

4. Animation and controls

Animator states: Idle, Walk, Run, Interact, Carry, StockShelf, Checkout, Sit, Celebrate; later Drive and repair. Use in-place locomotion, blend tree driven by speed, transitions around 0.1–0.2 s initially. Prototype walk 2 m/s, run 4 m/s; tune with playtests. Virtual joystick left, context-sensitive interaction button right, optional tap-to-move later. Interaction radius 1.5 m; show clear prompt, prevent repeated activation while busy. Camera follows without motion sickness; no forced zoom or camera rotation. NPCs use NavMesh paths, simple idle schedules and pooled instances. Validate no wall clipping, floating feet or broken transitions.

5. World and level design

Prototype a roughly 80 × 80 m neighborhood with a loop road, pedestrian paths, home, grocery shop, vacant stall, supplier depot and bank. Each destination must have a reason to visit. Use modular building prefabs, clear signs, doors and interior interaction points. Enter via trigger plus explicit interaction; load a small interior scene or enable an interior zone and restore player exit position. Add ambient pedestrians, traffic decoration and day/night lighting; no complex traffic simulation initially. Keep routes short and provide a minimap or directional marker. Unlock additional districts through achievements rather than empty walking.

6. Economy and simulation

Use integer minor currency units and fictional money. Starting balance 100, first shift wage 50, stall lease 200, starter stock 100: provisional tuning values. Revenue = units sold × price; gross profit = revenue − cost of goods; operating profit = gross profit − wages − rent − utilities. Demand depends on price, stock, reputation, time and rival offers; cap demand by inventory and service capacity. Never sell negative inventory. Transactions update cash and inventory atomically; loans have principal, interest, repayment dates and explicit confirmation. Bankruptcy offers a recovery job and restart option. Simulate on fixed in-game ticks, not every frame. Offline earnings apply only to eligible automated businesses, capped initially at 8 hours; use saved UTC time, clamp negative elapsed time, avoid duplicate payouts and show calculation. Device clock manipulation cannot be fully prevented offline.

7. Missions and engagement

Short tasks: deliver parcels, stock shelves, serve queues, negotiate supplier prices, repair equipment and help customers. Mix skill, timing and strategic choices; no mandatory repetitive tapping. Mission data defines prerequisites, objective counters, reward, failure conditions and follow-up. Daily events use seeded randomness and meaningful choices. Progression: worker → stall owner → shop owner → manager → multi-business founder. Late-game expansion introduces competition, acquisitions, research, philanthropy and recessions rather than just bigger numbers. Difficulty modes adjust demand volatility and costs, not paid advantages. Tutorial can be skipped and replayed. Provide achievement milestones and visible property upgrades.

8. UI, audio and accessibility

HUD: cash, time, objective, minimap, joystick and interact button; keep the center clear. Phone menu: business, inventory, missions, map, settings. Show cash flow and stock only when relevant. Large touch targets (aim for 48 dp), scalable text, contrast, icons plus labels, language selector, sound/music controls, reduced motion and vibration toggle. Use original or properly licensed music and sound effects; feedback for sales, task completion and warnings. Avoid notification spam and forced permissions.

9. Unity implementation architecture

Use an installed supported Unity LTS version; inspect the existing project and package versions before modifying. URP mobile renderer, Input System, Animator, AI Navigation, TextMeshPro or compatible UI. Separate assemblies: Core, Gameplay, Economy, World, UI, Persistence, Tests. Scenes: Bootstrap, MainMenu, Neighborhood, HomeInterior, ShopInterior, TestSandbox. Prefabs: Player, NPC_Base, NPC variants, Building modules, Interactable, Checkout, Shelf, Vehicle placeholder. ScriptableObjects: ItemDefinition, BusinessDefinition, NPCDefinition, MissionDefinition, EconomyConfig, DifficultyConfig. Runtime services: GameClock, EconomyService, InventoryService, MissionService, NPCScheduler, SaveService, SceneTransitionService, AudioService. Use interfaces and dependency injection or explicit composition root; keep simulation independent of MonoBehaviour where possible. Stable IDs for persistent entities; avoid scene object references in saves. Use object pools, baked lighting where appropriate, shared materials and profiling on device.

10. Save, privacy and reliability

Local versioned save in persistentDataPath; write temp file, validate and replace with backup using platform-compatible atomic operations. Keep last known good save; checksum detects accidental corruption, not malicious tampering. Autosave after transactions, scene changes and pause; manual save and export/import with validation. Migration tests for old versions. No login, contacts, location or unnecessary permissions. Offline gameplay must work in airplane mode. Ads and purchases are optional online integrations only after the offline loop is stable; handle unavailable network, consent, pending purchases, refunds and restoration without blocking gameplay.

11. Thirty quality requirements and acceptance checks

1. Intrusive ads: no forced ads during play; optional rewards only.
2. Repetitive clicking: routine tasks can be automated; varied interactions.
3. Boring late game: milestone challenges and new mechanics.
4. Wrong offline earnings: deterministic elapsed-time tests and no duplicate payout.
5. Missing tutorial: new player completes first shift without external help.
6. Broken purchases: test pending, canceled, restored and successful purchases in sandbox.
7. Disappearing assets: save/reload preserves all owned items and balances.
8. Complicated navigation: core actions reachable within two menu taps when applicable.
9. Forced language: selectable language with fallback.
10. Misleading ads: store screenshots show real gameplay.
11. Shallow business: stock, price, wages, demand and competition affect profit.
12. Unrealistic growth: balance progression and risk through simulation tests.
13. Pay-to-win: complete progression without spending real money.
14. Limited business types: extensible business definitions; one polished type in MVP.
15. Excessive waiting: offer playable tasks during timers.
16. Meaningless choices: decisions alter finances or reputation.
17. Predictability: seeded events and varied outcomes.
18. No long-term goals: staged milestones and expansion path.
19. Useless wealth: visible property upgrades and later investment projects.
20. Poor replayability: difficulty and starting scenario variations.
21. Internet dependence: airplane-mode core loop test.
22. Save loss: backup recovery and interrupted-write tests.
23. Battery drain: profile CPU/GPU and thermal behavior; cap frame rate.
24. Clutter: readable HUD and device usability tests.
25. No difficulty: casual, standard and challenging configurations.
26. Poor movement: collision and input tests on touch devices.
27. Empty exploration: each launch location has useful interactions.
28. Noninteractive buildings: all marked enterable buildings work.
29. Boring NPCs: role-specific behavior and dialogue.
30. Repetitive missions: varied objectives, rewards and decision points.

Items 1–10 reflect previously discussed competitor-review themes; items 11–30 are preventive design requirements, not verified complaints across the market.

12. Performance and release

Provisional targets: stable 30 fps on representative lower-end Android hardware, optional 60 fps, initial download under 150 MB if practical, no persistent memory growth during a 30-minute session. Profile actual hardware; do not claim targets met until measured. Test aspect ratios, pause/resume, low storage, airplane mode, corrupted save, scene transitions and long sessions. Verify current Google Play target API, testing, data safety, billing and ad requirements before release. Use truthful store assets and relevant search terms such as offline business simulator and life simulator; no guarantee of organic installs.

13. Milestones and Codex execution instructions

Phase A: inspect project, create architecture and playable graybox (movement, camera, interaction, one shop). Phase B: first shift, inventory, sales, economy, save/reload. Phase C: modular art, character rigs, NPC behavior, tutorial, audio and UI. Phase D: balance, missions, accessibility, Android profiling and release tests. Phase E: optional billing/ads and expansion only after retention evidence. Estimate after graybox; do not assume a 3D game can ship in the earlier dashboard timeline.

Codex: inspect repository and Unity connection first. Record editor version and existing assets. Preserve existing work; use small commits. Create GDD.md, TASKS.md, asset manifest and test report in repository. Implement one vertical slice before broad asset generation. Generate or import original licensed models, verify rig and animation in editor, and capture actual screenshots. For each task report files changed, tests run, actual results, blockers and remaining work. Never mark placeholders or untested features complete. Do not purchase assets, publish, change billing or introduce paid services without approval. No backend required. This document is a proposed implementation specification, not an existing Unity build.

