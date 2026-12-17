# Large-lot layout compression — QA gate

User decision (2026-12-11 00:16): «چیدمان لول‌های بزرگ رو فشرده کن، دوربین ثابت بمونه»
— compress the large-lot layout, camera stays fixed.

**Verdict: PASS.** Every level L1–L90 now fits wholly inside the fixed
camera frame at 412×915 (narrower aspect than 1080×1920), clear of the
booster bar; L71/L81/L88/L90 also verified at 1080×1920. Camera constants
unchanged. L71, L81 and L90 played and won booster-free with exact v3
rewards and zero HUD disagreement.

## Design

Compression is fit-computed per level from the actual row composition, not
a blanket shrink:

1. **Columns.** The existing column thresholds are kept through 37 visible
   vehicles (≤9: 3, ≤16: 4, ≤25: 5, ≤36: 6, 37: 7), so L59 (lot 37) keeps
   its exact previous 7-column, scale-1 layout. Above 37 visible vehicles
   the lot uses **8 columns** at `xStep 1.38` (was 7 columns at 1.72), so
   large lots gain width instead of depth: L71 43 vehicles 7×7 → 8×6,
   L81 49 vehicles 8×7, L90 48 visible 8×6.
2. **Depth fit.** Unscaled depth is computed from the real per-row maximum
   vehicle half-lengths plus row gaps plus the garage strip. If it exceeds
   the frame budget (lot/garage/belt bottom at world `z ≤ 16.35`, NDC
   y ≈ −0.704 at 412×915, booster-button top at NDC y −0.799), the lot
   footprint scales anisotropically: `scaleZ` = fit ratio clamped to
   0.70–1.00, `scaleX` 0.90 (8-column) or 0.94 (depth-only), `scaleY` the
   mean. Compressed lots also start at front edge z 1.70 instead of 1.88.
   Observed `scaleZ`: L71 1.000 (columns alone sufficed), L81 0.804,
   L88 0.812, L90 0.787; worst level L84 0.716. Mid levels whose rear rows
   previously sat behind the booster badges (L53/54/57/58/60/63/66) get
   mild depth-only compression (scaleZ 0.926–0.995); small lots are
   untouched (scale 1, same grid).
3. **Vehicles** spawn at lot scale; stored half-width/half-length are the
   scaled footprint, so path-block geometry, tap hit areas and framing all
   use the same compressed footprint. Buses grow smoothly back to full
   scale while driving/flying to a bay (parked buses are always full
   scale); carrier trucks grow while departing; out-of-spots recovery
   returns buses to lot scale. Grid adjacency, bay/queue geometry,
   garage/carrier/belt logic, head-to-head pairs and curved-arrow buses
   are unchanged.
4. **Belt** becomes one integrated extra column one `xStep` right of the
   grid (belt X 5.86 on L88/L90, was 7.24 outside the lot); belt levels
   shift the lot centre to x −0.35 so lot+belt centre as one footprint.
   Belt track/posts and garages scale with the lot footprint; lot pad,
   curbs, bollards and lane dividers follow the offset centre.
5. **Debug:** `window.game.state.layout` exposes cols/rows/xStep/scales/
   frontEdgeZ/lotCenterX/beltX; `getFramingDebug()` now projects every
   entity's rotated footprint corners plus garage and belt bounds and
   reports true `ndcBounds` (the old AABB-corner method invented a worst
   corner on belt levels).

No level-table, target, capacity-mix, bay-composition, economy or
branding changes. House/road rule preserved: screenshots show buildings
behind the queue ring / at the sides, road and drive path clear.

## Bounds before/after (412×915, seeded save, level start)

Booster-button top: NDC y −0.799. Before = old AABB-corner debug
(`before.json`, `before-all.json`); after = true per-entity `ndcBounds`
(`qa-results.json` boundsSweep412). Before the fix, 31 levels
(L53–L90 subset) had rear rows below NDC y −0.739, i.e. behind the
booster badges or off-frame.

| Level | Before world bounds | Before rear NDC | After world bounds | After NDC bounds | Layout |
|---|---|---|---|---|---|
| L59 | x −5.72…5.72, z 1.88…15.44 | x ±0.846, y −0.642 | x −6.06…5.88, z 1.88…15.44 | x −0.792…0.806, y −0.642…0.054 | 7×6, scale 1 (unchanged) |
| L71 | x −5.68…5.72, z 1.88…18.48 | x −0.897…0.904, y −0.856 | x −5.55…5.73, z 1.70…16.14 | x −0.759…0.751, y −0.689…0.061 | 8×6, scaleX .900, scaleZ 1.000 |
| L81 | x −5.72…5.73, z 1.88…20.68 | x −0.950…0.952, y −1.030 | x −5.55…5.41, z 1.70…16.35 | x −0.804…0.783, y −0.704…0.061 | 8×7, scaleX .900, scaleZ .804 |
| L88 | x −6.26…8.12, z 1.88…22.45 | x −1.085…1.407, y −1.184 | x −5.91…6.74, z 1.70…16.35 | x −0.890…0.860, y −0.704…0.061 | 8×6 + belt 5.86, scaleZ .812 |
| L90 | x −6.26…8.08, z 1.88…23.51 | x −1.114…1.438, y −1.282 | x −5.90…6.74, z 1.70…16.35 | x −0.890…0.866, y −0.704…0.061 | 8×6 + belt 5.86, scaleZ .787 |

L59's world-bound difference is the debug-method change (rotated
sideways-bus corners now measured); its layout is byte-identical
(7 cols, xStep 1.72, front edge 1.88, maxZ 15.44, scale 1).

**All-90 sweep after:** worst NDC x −0.890…0.866, worst minY −0.704 —
every level inside frame with ≥0.095 NDC side margin and ≥0.095 NDC
clearance above the booster buttons. One camera transform in all 90
samples: `37/54/1/0,29.1564,25.9795` (dist 37.0, FOV 54, zoom 1).

**1080×1920** (booster top NDC y −0.904): L71 x −0.608…0.601,
y −0.689…0.061; L81 x −0.644…0.626, y −0.704…0.061;
L88 x −0.712…0.688, y −0.704…0.061; L90 x −0.712…0.693,
y −0.704…0.061. All wholly inside with large margins.

## Playthroughs (seeded save, booster-free, per-step HUD sampling)

| Level | Boarded | Coins Δ (expected) | Samples | Counter/label/sprite disagreement | Recoveries | Empty departures | Lot increases |
|---|---|---|---|---|---|---|---|
| L71 | 360/360 | 6,235 (6,235 exact: 3,190 normal + 1,025 VIP + 1,720 departure + 300 win) | 5,156 | 0/0/0 | 0 | 0 | 0 |
| L81 | 492/492 | 7,840 (7,840 exact: 4,480 + 1,100 + 1,960 + 300) | 15,200 | 0/0/0 | 17 | 0 | 0 |
| L90 | 548/548 | 9,070 (9,070 exact: 4,820 + 1,650 + 2,200 + 300 + 100 chest) | 8,657 | 0/0/0 | 3 | 0 | 0 |

Boosters stayed 5/5/5 after every playthrough (none used). Recoveries on
L81/L90 are the known naive-`tapMatchingBus` strategy filling bays; the
free auto-recovery resolved them, no purchase forced. Departures equal
lot buses (43/49/55), minimum departure load 4.

**Real pointer taps on L90** (`taps-results.json`, fresh level per tap,
clicking the exact projected centre): rear-most bus, leftmost bus and
rightmost lot bus each produced the blocked toast «مسیر این خودرو بسته
است!» for that exact bus; belt bus 0 dispatched to bay 1. Hit areas do
not overlap-break dispatch at compressed size.

## Regression

- L1/L8/L9/L10 won, coins exact (460 / 1,010 / 860 / 1,210),
  disagreement 0/0/0 in 416–1,087 samples each — Phase 1 gate holds
  (L8/L9/L10 0/0/0 vs v21 Pillowfort 13/11/13).
- Induced stall L11: recovery fired at 9.87 sim-seconds, banner
  «🔄 بازیابی خودکار: گروه مسدودشده رد شد — نوبت رنگ بنفش!», head
  red → purple, no revert.
- L1–L3 exact rewards also re-verified by Phase 0 smoke re-run
  (460/550/640, cumulative 1,650; reload retained L4/1,650/cleared
  [1,2,3]; corrupt-backup and legacy migration exact; 0 errors).
  Phase 0 evidence files were restored after the re-run.
- Persistence in this harness: coins 126,685 and cleared
  [1,8,9,10,71,81,90] identical before/after reload.
- `npx tsc --noEmit` strict: 0 errors. `npm run build`: passes.
- Console/page/external errors: 0. Two local `bus_depart.wav`
  ERR_ABORTED requests in the harness (known headless audio abort, also
  seen in Phase 2; no external requests).

## Screenshots

`L71-start/mid/late.png`, `L81-start/mid/late.png`,
`L90-start/mid/late.png`, `L88-start.png`, `L59-start.png`,
`L1-start.png` (412×915), `L90-1080-start.png` (1080×1920).
Visually inspected: whole lot + belt + garages inside frame, rear rows
clear of the booster bar, buses individually readable/countable, road
clear of buildings.

## Deviations / notes

- Play used `tapMatchingBus()` + `sim()` fast-forward (SwiftShader is
  far below real time); pointer-tap checks used real mouse clicks.
  Real-device touch QA remains a later phase.
- The first harness run's coin formula omitted the separate VIP coin
  counter and its persistence check reseeded on reload; both harness
  bugs were fixed and the full gate re-run clean (numbers above are
  from the clean re-run).
- Compressed buses are up to ~28% shorter in depth (L84 scaleZ 0.716)
  and 10% narrower; they return to full size in bays. Whether that
  reads well enough on a real phone is a user judgement call — the
  alternative (camera move) was explicitly ruled out by the user.

## Evidence files

- `qa.mjs` — gate harness (`ONLY=taps` for pointer-tap subset)
- `qa-results.json` — bounds sweep (all 90), plays, taps, stall,
  persistence, 1080 bounds, errors
- `taps-results.json` — pointer-tap subset run
- `measure.mjs`, `before.json`, `before-all.json`, `after.json` —
  before/after measurement passes
- Screenshots listed above
