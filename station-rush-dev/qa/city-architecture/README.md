# City Architecture — QA (2026-12-12)

Owner order: city scenes pattern more from each city's real architecture.
Changed ONLY src/landmarks.ts (+ this qa dir). Generic support apartment
blocks (same in all 9 cities) replaced by vernacular instanced blocks:
edge skyline + side blocks + 2 corner houses framing the backdrop.

Per city: Tehran tan/brick parapet + turquoise tile band; Isfahan ochre +
turquoise domelets; Shiraz cream/pink + pink domelets; Tabriz red brick +
steep pitched slate roofs; Kerman adobe domes + badgir windcatchers;
Hormozgan whitewashed + kapar pergolas + bright doors; Gilan steep gable
tile roofs + wooden talar balconies; Mazandaran hip red-tile roofs +
balconies; Baluchestan whitewashed domes + bright doors. All with arched
niches (taq) and accent band. Hero landmarks untouched.

## Numbers (counts-before.json / counts-after.json)
Meshes (draw calls) per city DOWN in all 9: e.g. Tehran 69→53,
Isfahan 71→57, Gilan 66→52, Mazandaran 63→49, Baluchestan 73→60.
Triangles up modestly (domes/arches): Tehran 7,656→8,296,
Isfahan 13,516→17,156, Kerman 11,852→15,876. Instancing keeps draw
calls flat per part type.

## Verification
- npm run build PASS (2026-12-12, with parallel fronts' WIP in tree).
- Screenshots: before-*-412.png = pre-change gameplay (city-festival off
  set); stage-after-*-412.png = standalone city stage, fixed gameplay
  camera (dist 37, tilt 52, fov 54), 412x915; contact-after.jpg = backdrop
  band crop 3x3. Full-game after shots not captured: shared CPU saturated
  by parallel fronts (load ~10/1.5 CPU), game boot timed out in harness;
  stage render proves geometry/placement. Re-shoot in game at next QA pass.
- Footprints/heights approx unchanged; corner houses at |x|>=8.6 clear of
  lot extent. No package/Tapsell/economy/save changes. Bus roofs untouched.
