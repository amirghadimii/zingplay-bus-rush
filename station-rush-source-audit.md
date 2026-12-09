# Station Rush — source-code audit of the Pillowfort export

Date: 2026-12-08 ~16:40 Tehran. Auditor: noor (Muse). Method: inspected the actual
exported project ZIP instead of only playing the live game.

## The export

- File: `browser-download-20261208T130610.656442524Z-0-station-rush-8e62f550-1795-4f0c-8101-7da0f9d0b828.zip`
- Size: 2,768,472 bytes (2.6 MB), 38 files, 4,544,518 bytes uncompressed.
- Extracted to: `~/workspace/zingplay/station-rush-export/`
- Top level: `index.html`, `LICENSES.txt`, `dist/bundle.js` (1,004,556 bytes),
  `src/*.ts` (8,670 lines), `assets/audio|fonts|models|textures`, `pillowfort/*.d.ts`.

## Godot verdict: NOT Godot

- No `project.godot`, no `.tscn` scene files, no `.gd` scripts, no Godot project
  structure anywhere in the ZIP.
- The export is a **web build**: `index.html` + bundled JavaScript (`dist/bundle.js`)
  with full TypeScript source in `src/`. It cannot be opened in Godot as a project.
- Reusable in Godot as-is: the assets — 9 `.glb` 3D models
  (bus, passenger, veh_car_4, veh_van_8, veh_shortbus_12, veh_bus_16, veh_longbus_20,
  veh_doublebus_40, vip_star), 11 audio files, 2 fonts, 1 texture.
- Not reusable: the game logic. It is TypeScript (main.ts, stationScene.ts, ui.ts,
  levels.ts, audio.ts, i18n.ts, landmarks.ts, platform.ts, types.ts) and would have
  to be rewritten/ported to GDScript. Pillowfort's claim that its output "works in
  Godot" is not borne out by the actual ZIP.

## Level table: code vs approved v3 table (scripted comparison)

- Compared all 90 rows of `src/levels.ts` RAW_LEVELS against
  `level-design-90/table_output_v3.txt` (difficulty, colour count, capacity mix,
  lot bus count, target, grey/green bays, specials).
- Result: **89 of 90 levels match exactly.**
- One deviation: **Level 64** — the code has `curvedArrow: 2`, the approved v3
  table has no curved-arrow buses on L64 (curved-arrow buses start at L67).
  Fix: remove curvedArrow from L64.

## The Isfahan "spawning" defect — root cause found in code

User observation: in Isfahan the lot has more buses than bays, and when a bus parks
a new one appears. Confirmed in `src/stationScene.ts`:

- The lot grid holds at most **12 visible slots** (3–4 columns × 2–3 rows).
  Isfahan lots are 11–19 buses, later zones up to 55 — far more than 12 slots.
- Overflow buses are hidden in a reserve queue (`reserveBusSpecs`; from L25 also in
  garages, max 3; carrier trucks carry 2–3 each; belt holds 3 on L88/L90).
- `onLotBusVacated` step 5: "If reserve overflow buses exist and there's no garage,
  spawn into vacated slot" — a reserve bus spawns into the exact slot a parked bus
  just left. Garage buses roll out the same way when the bus in front of them leaves.
- Win condition (`checkWinCondition`): win only when no buses remain, no garage
  queue, no reserves left, and boarded >= target. So the total IS finite and the
  level DOES end — but the visible lot never shrinks until the reserves run out,
  which is exactly what looks like endless spawning.
- This reserve system is Pillowfort's own invention; it is not in the v3 table and
  not in the reference game (Bus Fever Party shows the whole fixed lot from the
  start, visibly emptying).
- Fix sent to Pillowfort (after the Godot export): show the WHOLE lot from the
  start — expand the grid / zoom out so every bus of the level is visible from the
  beginning, no hidden reserve queue spawning into vacated slots; the visible lot
  count must decrease with every parked bus; keep lot totals exactly as in the
  v3 table. Verify live in Isfahan L11–20.

## Other verified matches (code vs v3 spec)

- L1 exact layout in code: blue front-center, 2 yellow flanking, 2 red behind.
- Boosters: VIP unlock L4 / 80 coins, Arrange L8 / 60, Jumble L13 / 60.
- Green bay costs 50 / 100 / 150. Bays always 1 VIP + grey + green = 8
  (grey 4, green 3; variant grey 5, green 2 on L26/L34/L39/L67/L90).
- Win reward `min(300, 50 + 10 × level)`. Chest every 5th level.
- VIP passengers: from L11, 10% chance per queue passenger (code `hasVip: lvl >= 11`).
- 9 colours, in order blue, yellow, red, green, purple, orange, cyan, pink, lime.
- 9 zones with Persian/English names, landmarks and 10,000-coin skins.

## Invented by Pillowfort (not in the v3 spec — not defects against the table)

- Shop pack contents: 2,500 / 7,500 / 16,000 coins for 19k / 49k / 89k Toman.
- Beginner Bundle: 3,000 coins + 2 VIP + 2 Arrange + 2 Jumble, 29,000 Toman.
- Fever Pass tiers (5 tiers) and leaderboard bots (7 bots).
- Daily rewards ladder [100, 150, 200, 250, 300, 400, 500].

## Limits of this audit

- This is a SOURCE audit. It proves what the code does; live-play verification of
  the spawning fix and of later levels is still needed in the browser task.
