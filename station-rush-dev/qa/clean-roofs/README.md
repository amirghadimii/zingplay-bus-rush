# Clean roofs (2026-12-11)

User order: «سقف ماشین‌ها چیزی نباشه تا دیده بشه قشنگ چه رنگیه»
(nothing on the bus roofs so the colour reads clearly).

## What changed
- **Roof material**: clean solid body colour on every bus, every
  capacity, every skin (`applyBusMaterials` Roof branch unified;
  carrier keeps its orange roof identity, covered/dark unchanged).
  Only the white direction arrow (dark outline copy beneath) sits on
  the roof. Pattern inset panel + classic hatch texture deleted
  (`skinRoofTexture` removed).
- **Roof ornaments removed**: dome/gold dome, crown, star+ring,
  prism+ring, neon lightbar, ice shards, flames, sunflower, finial,
  classic rails — `buildSkinDecor` now builds underglow only.
- **Roof-edge rim frame removed** from `buildBusDetail` (light frame
  around the roof diluted the colour read).
- **Skin identity moved to the flank**: skin pattern now tiles as a
  livery band on the side panel between window band and skirt,
  framed by trim pinstripes (`busSideTexture` keyed by skin).
  Trim/glass/wheel colours, underglow, sparkle + departure effects,
  perks/economy untouched. `ornament`/`roofHex` fields dropped from
  `BusSkinItem`; roof-mentioning taglines rewritten to flank wording.
- **Collection previews regenerated**: both sprite sheets re-edited
  (clean solid roofs, side identity kept), re-sliced/chroma-keyed
  into `public/assets/ui/skin-*.png` (11 sprites). Raw sheets in
  `sprites-raw/`.

## Screenshots (viewed personally)
- `before-L8-412.png` / `after-L8-412.png`
- `before-L59-412.png` / `after-L59-412.png` (dense, classic)
- `before-L59-holo-412.png` / `after-L59-holo-412.png` (legendary:
  before = holo pattern panel + prism on every roof; after = clean
  colour roofs, pink trim/underglow + holo side band still visible)
- `before-L8-1080.png` / `after-L8-1080.png`
After shots: roofs clean solid colour, white arrow crisp, all 9
colours identifiable in dense L59.

## Counts (busModelDebug, before → after)
| Scene | Buses | Meshes | Triangles |
|---|---|---|---|
| L59 classic | 37 | 1,153 → 1,042 (−111) | 71,360 → 69,288 |
| L59 holo | 37 | 1,227 → 1,079 (−148) | 89,490 → 69,362 |
| L90 classic | 51 | 1,671 → 1,518 (−153) | 104,490 → 101,634 |

## QA
Harness `qa.mjs` (PREFIX=before|after; SKIP_SHOTS / ONLY=regression
for partial reruns). Results `qa-results-before.json`,
`qa-results-after.json`.
- L90 all 9 colours present: PASS (both runs)
- Framing spot sweep L10–L90: PASS, worst ndcBounds.minY −0.704
  (L60–L90), clear of booster bar (identical to prior gates)
- Regression L8/L9/L10 exact 406/349/497, disagreement 0/0/0: PASS
- After checks total: 8/8 PASS
- Console/page/external errors 0; `tsc --noEmit` strict clean;
  production build passes.
Note: two after-runs were interrupted (runtime restart; SwiftShader
page-load timeouts) — screenshots/counts from the completed sections,
framing+regression from the ONLY=regression rerun, merged into
qa-results-after.json.
