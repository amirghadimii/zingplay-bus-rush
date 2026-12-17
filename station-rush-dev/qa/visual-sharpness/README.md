# Visual sharpness pass — evidence

Spec: `master-prompt.md` (reference breakdown, adopt/adapt/reject).
Harness: `qa.mjs` (`PREFIX=before|after node qa/visual-sharpness/qa.mjs`;
`SHOTS_ONLY=1` skips framing + regression). Screenshots are real renders
(headless Chromium, SwiftShader) at 412×915 and 1080×1920.

## What changed

- **Ground/lot**: flat pastel fields, no textures. Lot pale lavender-grey
  `0xb7bcd4`, roads/apron/ring medium grey `0x7e8496`, white curb/outline
  linework (inner+outer ring curbs, bay slot white outlines, gold VIP
  outline), island flat pastel green, foreground pale-green sidewalk +
  flat lavender-grey street. Plaza-tile and asphalt-speckle textures and
  the dead prop builders (shelter/booth/sign/benches/bins/lamps) deleted;
  midground clutter removed (fountain, flowers, stanchions, tactile
  strip, bollards, zebra). Per-city ground tints moved to a pastel-green
  family (Kerman/Hormozgan/Baluchestan keep warm sand identity);
  landmark facade windows lightened, promenade lawn pastel, fence white.
- **Buses**: `BUS_TALL = 1.22` Y-stretch of the GLB clone (wheels
  counter-scaled round/grounded), roof heights raised in
  `getVehicleDimensions` (footprints unchanged), clearcoat 1,
  envMapIntensity 1.1, paint roughness ≤0.12, emissive floor 0.15,
  arrow 1.5/1.4 with thinner outline, larger/softer contact shadow,
  exposure 1.12→1.04. Classic skin roof is now clean body colour +
  small hatch (white arrow sits on saturated colour); other skins'
  pattern panel inset deepened 74→84.
- **Passengers**: procedural glossy colour-blobs replace the GLB figure
  (sphere body + head in queue colour, clearcoat; VIP gold belt + star
  and sad sprite kept; passenger.glb no longer loaded). 2 meshes per
  passenger (+shadow; +2 VIP) vs 9 GLB meshes + shadow (+hat) before.
- **UI**: cream tutorial bubble with brown ink; locked booster = big
  centred gold padlock (144 design px), icon dimmed, slab full colour.

Net diff: 5 files, +183/−568.

## Numbers (measured, qa-results-*.json)

- L90 buses: 51 buses, 1,671 meshes, 104,490 triangles — identical
  before/after (no bus geometry added).
- L90 colours: all 9 present (blue, cyan, green, lime, orange, pink,
  purple, red, yellow).
- HUD coverage @412 (visible-element-box method): L8 14.91%, L59
  15.05%. The before run used a full-width-container method (17.87%/
  17.81%) and overstates; element boxes did not change size in this
  pass (lock/bubble restyle inside existing boxes), so coverage is
  unchanged by the pass. L59 sits 0.05pt over the 15% target under this
  method — flagged, not fudged.
- Regression/framing: see `qa-results-after.json` (L8/L9/L10 exact
  406/349/497, disagreement 0; framing sweep L10–L90).
- `npx tsc --noEmit` clean; `npm run build` passes; console/page/
  external errors 0.

## Screenshots

before-/after- pairs: `L1-tutorial-412`, `L8-412`, `L59-412`,
`L11-isfahan-412`, `L8-1080`.

## Deviations / open

- Foreground street band remains large negative space on small levels
  (fixed camera); softened to pale lavender-grey rather than removed.
- Hormozgan landmark mountains stay saturated orange (city identity).
- Real-device fps/touch QA still outstanding (SwiftShader only).
