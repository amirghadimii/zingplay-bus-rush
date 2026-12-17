# Bus models sharpness upgrade — QA evidence (2026-12-11)

User: «با خود اتوبوس‌ها هم مشکل دارم، نمونه خیلی همچی شارپ‌تره».
Spec: [master-prompt.md](master-prompt.md). Harness: [qa.mjs](qa.mjs)
(`PREFIX=before|after node qa/bus-models/qa.mjs`, vite preview + headless
Chromium SwiftShader). Results: qa-results-before.json /
qa-results-after.json, qa-after.log.

## Diagnosis (before screenshots)

Classic-skin roof was a cream pattern panel with a thin body-colour
frame; the white arrow sat on cream and vanished. ACES tone mapping
desaturated paint, no environment reflections for gloss, pale skin-tinted
glass washed out, lot asphalt near-black so dark buses merged into it.

## Changes (src/stationScene.ts + debug handle in src/main.ts)

- **Paint/glass:** Body/Roof/Glass → MeshPhysicalMaterial clearcoat
  (0.85/1.0); scene RoomEnvironment PMREM at intensity 0.38;
  tone mapping ACES → Neutral, exposure 1.08 → 1.12 (global change:
  whole scene slightly more saturated; landmarks untouched in code).
- **Roof read:** skin pattern inset 32 → 74 (body-colour frame
  dominates top view), roof emissiveMap glow; arrow scaled ×1.44/1.34
  with dark outline copy ×1.68/1.54 beneath.
- **Side livery panels** (canvas texture cached per capacity × colour,
  mirrored for far flank): dark navy window band, light glass segments
  with diagonal shine, body-colour pillars, chrome rails, white stripe,
  door outline, wheel-arch shading, skirt gradient. Hidden buses use a
  colour-free 'hidden' texture; covered buses hide panels (tarp read).
- **Roof-edge rim frame** (extruded ring, body-light colour) + dark
  lower skirt + tighter/darker offset contact shadow.
- **Glass** darkened toward navy (skin hue hint only); tyres near-black,
  bumpers dark slate, trim chrome; headlights 0.085 → 0.115 radius;
  '?' / curved-arrow icons 0.82/0.76 → 0.98/0.92.
- **Carrier cargo** mini-buses gained window band + light roof stripe.
- **Lot asphalt** #252C3B → #3B465E (road unchanged) for separation.
- Highlight pulse now restores paint emissive via applyBusMaterials
  (previously wiped skin emissive to 0).
- Footprints/dimensions/layout/gameplay untouched; overlays protrude
  ≤0.025 beyond body, inside existing clearances.

## Screenshots (viewed personally, iterated inset/arrow once)

before-/after- pairs: L59-412, L90-412, L8-412, L8-1080,
L34-variants-412, L67-curved-412, L59-holo-412 (legendary skin).
After: saturated body colour dominates, bold outlined arrow reads at
phone size in dense lots, dark window band on flanks, covered beige /
dark '?' / carrier badge still unmistakable, holo pattern + prism still
intentional inside the colour frame. All 9 colours present at L90
(blue, cyan, green, lime, orange, pink, purple, red, yellow) and
identifiable in the dense shot; arrow directions read instantly.

## Counts (L90, 51 buses, all 6 capacities)

| | meshes | triangles |
|---|---:|---:|
| before (GLB + shadow/lights/hitbox/decor estimate) | ~1,452 | ~90,192 |
| after (measured getBusModelDebug) | 1,671 | 104,490 |

+15% meshes / +16% triangles; detail geometries + side textures are
shared/cached (6 capacities × ≤11 colour keys). Materials are cloned
per mesh (pre-existing pattern, 1,669 instances at L90) — sharing
materials is a future optimisation, not changed here. Headless
SwiftShader frame times are not device-representative; real-device
fps/touch still outstanding.

## Gate results

- before 7/7 PASS, after 7/7 PASS.
- L8/L9/L10 won exact 406/349/497, disagreement 0/0/0 both runs.
- Framing spot sweep L10–L90 step 10: NDC bounds identical
  before/after (worst minY −0.704, maxX 0.866 at L90).
- Console/page/external errors 0; failed requests 0.
- tsc strict 0 errors; production build passes.

## Deviations

- Front/rear graphic panels from the spec were dropped in favour of
  larger headlights + dark glass/bumpers (front faces are rarely read
  at gameplay angle; GLB windshield/bumper protrude past any flat
  panel). Side panels + roof carry the sharpness read.
- Tone-mapping/environment change is global (scene-wide saturation),
  as flagged in the spec; landmark geometry/colours untouched.
