# City-scene redesign — QA evidence

User order (2026-12-11): «بریم برای بهتر کردن scene هر شهر، نمادها اصلاً
معلوم نیستن برای اون شهرن». Design spec: `master-prompt.md`. Harness:
`qa.mjs` (MODE=before / MODE=after), geometry counts: `count.mjs`.

## What changed

`src/landmarks.ts` rewritten around one panoramic hero landmark per city
spanning the backdrop (z ≈ −9.6, rising above the queue ring, silhouette
visible on both sides of the head-colour HUD sign), identity terrain across
the full backdrop width, and generic buildings demoted to a low, desaturated
support layer at the far edges. Procedural Three.js only; extruded shapes
with arch holes for Azadi and Si-o-se-pol; instanced props (promenade,
forest, houses, crenellations, strata) with shared materials. City-skin
festive lanterns preserved; clouds kept clear of the hero; backdrop pieces
no longer cast shadows onto the queue/lot. No gameplay, camera, economy or
packaging files touched.

## Per-city hero + recognisability self-test (412×915, no label)

| City | Hero landmark | Palette / terrain | Why it reads without a label |
|---|---|---|---|
| Tehran L1 | Azadi Tower extruded inverted-Y arch + Milad Tower | Alborz snow ridge, cream/turquoise | Open central arch with splayed legs is unique to Azadi; Milad pod+needle at right |
| Isfahan L11 | Si-o-se-pol full-width two-level arched bridge + Shah Mosque dome/minarets | Zayanderud band, sand brick, turquoise/cobalt | Eleven repeated pointed arches across the whole backdrop plus turquoise dome |
| Shiraz L21 | Hafez Tomb domed canopy on 8 tall columns + Persepolis column wings | Garden bands, cypresses, orange trees, rose/turquoise | Open columned dome pavilion flanked by Persepolis columns |
| Tabriz L31 | El Gölü octagonal island pavilion in a lake + Blue Mosque dome + Arg brick wall | Sahand snow ridge, cobalt, brick red | Octagonal pavilion on a lake island with causeway |
| Kerman L41 | Arg-e Bam panoramic adobe citadel, towers, gate, stepped houses, governor's citadel | Dunes, kalut fins, palms, ochre adobe | Entire backdrop is a mud-brick fortress city |
| Hormozgan L51 | Hormuz rainbow banded mountains + Portuguese castle + lenj boats | Red beach, turquoise sea, palms | Red/violet/ochre strata meeting the sea with lenj sails |
| Gilan L61 | Masuleh houses stacked up a green slope + Rasht clock tower | Tea-green hills, ochre houses, pitched roofs | Terraced houses where each roof is the yard above |
| Mazandaran L71 | Damavand snow cone + Hyrcanian forest + rice paddies + Caspian edge | Deep forest green, rice green/water, snow white | Giant solitary snow cone above forest and paddies |
| Baluchestan L81 | Makran layered cliffs + domed mud-brick houses + Lipar pink lagoon | Grey-tan cliffs, turquoise sea, palms, pink lagoon | Sculpted coastal cliffs with domed houses and pink lagoon |

Before/after contact sheets: `before-contact.jpg`, `after-contact.jpg`
(top-of-screen crops). Full screenshots: `before-<city>-L<first>-412.png`,
`after-<city>-L<first>-412.png`, `after-<city>-L<first>-1080.png`,
dense late level per city `after-<city>-dense-L<last>-412.png`.
L1 shots are taken after the real first dispatch dismisses the transient
tutorial bubble (same method before/after).

## Geometry counts (actual geometry, `count.mjs`)

Normal (no city skin). Skin-active adds one instanced lantern mesh
(+7 spheres); see `counts-before.json` / `counts-after.json`.

| City | Meshes before → after | Triangles before → after | Materials before → after |
|---|---:|---:|---:|
| Tehran | 218 → 69 | 15,416 → 3,356 | 181 → 29 |
| Isfahan | 225 → 72 | 18,646 → 7,840 | 182 → 29 |
| Shiraz | 224 → 79 | 18,234 → 4,624 | 189 → 30 |
| Tabriz | 211 → 77 | 15,608 → 4,010 | 177 → 33 |
| Kerman | 212 → 79 | 17,920 → 5,724 | 181 → 29 |
| Hormozgan | 209 → 80 | 15,276 → 3,426 | 180 → 34 |
| Gilan | 220 → 66 | 15,986 → 2,988 | 189 → 30 |
| Mazandaran | 220 → 63 | 15,388 → 2,802 | 191 → 29 |
| Baluchestan | 204 → 73 | 15,152 → 3,604 | 176 → 30 |

## QA gate

- Screenshots viewed personally: before/after first level per city at
  412×915, after at 1080×1920, dense late level per city
  (L10/L20/L30/L40/L50/L60/L70/L80/L90). Every hero reads without the
  city label; generic buildings no longer dominate. Iterations after
  first viewing: Shiraz columns thickened/darkened, Gilan house bodies
  raised/roofs flattened, Damavand moved right and snow cap enlarged
  (cap cone must be steeper than the mountain cone or it is swallowed),
  Baluchestan pink lagoon moved left/forward.
- Dense late levels: all 9 in frame and clear of the booster bar
  (worst yMin −0.704 vs bar top −0.75, clearance 0.046 NDC).
- All-90 framing sweep: PASS, bad=none, worst NDC
  minX −0.89 / maxX 0.866 / minY −0.704 (identical to the layout-
  compression gate; landmarks do not affect lot bounds).
- One fixed camera across sweep: 37/54/1 PASS.
- Regression plays L8/L9/L10: won 44/44, 36/36, 48/48; disagreement
  0/0/0 and flickers 0 on all three (1,042 / 881 / 1,087 samples);
  rewards exact 406 / 349 / 497 (L10 includes the 50-coin milestone
  chest; seed leaves L8–L10 uncleared and the L10 chest unclaimed).
- Errors: console 0, page 0, failed requests none, external 0.
- `tsc --noEmit` strict: 0 errors. Production build: PASS.
- Checks: 20/20 PASS (`qa-results.json`).

## Deviations / notes

- Play/QA uses `tapMatchingBus()` + `sim()` fast-forward under SwiftShader
  (real-device touch/fps still outstanding, as before).
- Phase 4 packaging was running in parallel in the same repo; only
  `src/landmarks.ts` and `qa/city-scenes/*` were staged/committed here.
  The QA build therefore also contained Phase 4 work-in-progress files;
  scene regression numbers above are from that combined build.
