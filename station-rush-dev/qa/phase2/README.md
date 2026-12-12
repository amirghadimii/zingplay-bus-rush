# Phase 2 QA — v12–v21 landed-fix verification

Date: 2026-12-11 (Asia/Tehran). Production build, headless Chromium 412×915,
SwiftShader, `requestAnimationFrame` stopped, game driven via
`tapMatchingBus()` / `tapLotBusById()` / real pointer clicks + `sim()` at
60 steps/sim-second. Seeded save: Persian, 100,000 coins, unlocked 90,
boosters 5/5/5.

Harnesses: `qa.mjs` (full pass), `qa-targeted.mjs` (table re-compare, tap
tests, green-bay sequence, VIP booster, head-to-head, L10 red, departure),
`qa-smoke.mjs` (departure smoke timing). Results:
`qa-results.json`, `qa-targeted-results.json`, `qa-smoke-results.json` +
PNGs in this folder.

Scope adjustments applied (user, 2026-12-11):

- **L90 camera**: user chose large-lot layout compression, camera stays
  fixed (dist 37.0, targetZ 3.2, tilt 52°, FOV 54, zoom 1). Compression is
  a separate step after Phase 2 — not implemented here. L90 rear-row crop
  treated as known/accepted pending that step, not a new defect.
- **Row 16 UI defects**: superseded by the ordered full UI redesign
  (own phase after Phase 2, spec-first). Current state recorded precisely
  below as redesign input; no old-UI cosmetic fixes made.

## Summary numbers

- 14 levels won in full pass (L2, L3 via Next button, L8, L9, L10, L11,
  L15, L20, L25, L26, L38, L58, L63, L65), all boarded = target exactly,
  departures = lot buses exactly, boosters untouched (5/5/5 after every
  playthrough — no forced booster/ad/purchase anywhere).
- 38,107 per-step samples across 13 instrumented playthroughs:
  boarded rollback 0, coin rollback 0, lot-remaining increases 0,
  «مسیر» labels 0, VIP-bay occupied samples 0, locked-green occupied
  samples 0, conservation violations 0, empty-departure attempts 0,
  coin-popup/head-pill overlaps 0, last-bus label seen in every level.
- Table compare: **90/90 exact** (see row 13).
- Console errors 0, page errors 0, external requests 0 in every harness.
  One local request aborted in the full pass
  (`assets/audio/bus_depart.wav net::ERR_ABORTED` — horn fallback element
  load interrupted; targeted/smoke runs: 0 failed requests).
- Persistence: coins 135,735 before/after reload, cleared
  [2,3,8,9,10,11,15,20,25,26,38,58,63,65] retained, unlocked 90 retained.
- Regression: Phase 0 smoke re-run PASS (L1–L3 +460/+550/+640, reload,
  corrupt recovery, legacy migration, 0 errors). Phase 1 harness re-run
  PASS (11 levels, counter/label/sprite disagreements 0/0/0, flickers 0,
  identical camera transform, induced stall skip at 9.97 sim-seconds,
  duplicate prevention, persistence 22,610, 0 errors). Phase 0/1 evidence
  files restored to committed state after the regression runs.
- `npx tsc --noEmit`: 0 errors. `npm run build`: passes (known font-url
  runtime warnings + large-chunk warning only).

## Per-row verdicts

### 1. House fix / road clear — PASS
Screenshots `home.png`, `L65-start.png` (target 336 confirmed),
`L61/L62/L64/L66/L67/L68/L69/L70-start.png` (Gilan spot checks): horizontal
road strip and drive path clear on both sides with visible pavement gap in
every view; buildings sit behind the queue ring / at the sides, none on or
overlapping the road. Home preview road likewise clear (right side shows
the known L90-lot crop, pending compression).

### 2. Richer scene — PASS
Home + one start per zone band (`L1/L21/L31/L41/L51/L61/L71/L81-start.png`):
roundabout garden with fountain, trees, ticket booth, benches, lamps, road
markings, crosswalk, per-city landmarks/backdrops and skyline, saturated
colours. Present in our code as landed in v16+.

### 3. Green distinct — PASS
`L65-start.png`, `L51-start.png`, `L71-start.png`, `L81-start.png` at play
size: saturated emerald green (#009E44) clearly distinct from yellow
(#FFCC00); cyan (#00D4E8) distinct from blue (#165DFF); pink (#FF2E93)
distinct from red (#FF1F4B); lime (L71+) distinct from green.

### 4. Bay composition — PASS
Normal 1 VIP + 4 grey + 3 green "+" on all normal starts; variant
1 VIP + 5 grey + 2 green "+" confirmed in config + live bays on
L26/L34/L39/L67/L90 (screenshots `L26-start.png`, `L67-start.png`).
Normal taps never used the VIP bay (0 occupied samples / 38,107) and never
a locked green bay (0 samples). VIP booster is the only VIP filler:
targeted test filled bay 0 via booster + pointer tap, VIP count 5→4
(`L8-vip-booster.png`). Green bays bought per level by real pointer clicks
on the locked bay: 50 → 100 → 150 coins charged exactly, modal offers
coin buy or rewarded video («🎬 تماشای ویدیو (رایگان)»), reset to locked
on next level (L8→L9 unlocked 3→0). Screenshot `ui-green-bay-buy-fixed.png`.
Note for redesign: variant bay 5 (grey) has no number overlay (numbers
only on bays 1–4) — cosmetic, recorded, not fixed.

### 5. No false path-block — PASS
Independent geometric audit at L8–L15 starts: 100 lot buses, code
blocked-flag vs geometric column check disagreements **0** in every level.
Deliberate blocked tap (L8 green, blocker blue): bump 0.36 + toast
«مسیر این خودرو بسته است!»; free tap dispatched. L10 red-bus test: initial
reds at (3.75, 4.49) unblocked and (3.75, 6.38) blocked by the front red;
front red dispatched cleanly (no toast), rear red dispatched cleanly at
boarded 20/48 with head red (no toast). No path-block toast appeared in
any L8–L15 playthrough (only the bays-full hint).

### 6. No empty departures — PASS
Empty-departure attempts 0 across all 14 wins; minimum passengers at
departure 4 (= smallest capacity) in every instrumented level;
departures = lot buses exactly (e.g. L65 40/40, L63 40/40, L26 25/25).

### 7. No silent tap no-ops — FIXED (garage tap)
Blocked bus: bump + toast. Free bus: dispatch. Covered bus (L11) and dark
"?" bus (L25) tapped while blocked: bump 0.36 + path-block toast (reveal
happens on dispatch; both specials cleared during play and levels won).
Carrier (L20) tapped while blocked: bump + toast; dispatched cleanly once
unblocked (carried 1, lot 16→16, total 17→16, carrier gone, boarded +4).
Locked green bay: buy modal. **Garage tap was the defect**: no garage
pointer handler existed, so a tap on the garage body fell through to the
generous screen-space bus fallback and bumped/toasted a bus in front of it
(first harness run: garage click → «مسیر این خودرو بسته است!»).
Fix: garage hit check in `handlePointerDown` after exact bus hits, before
the fallback — sparkle + `bus_tap` sound + haptic + toast
«🏠 گاراژ: ۲ اتوبوس مانده — بعدی سبز است و با خالی‌شدن جلو، خودش بیرون می‌آید.»
(new i18n `garageTapHint`/`garageEmptyHint`). Re-test: real pointer click
on L25 garage → garage toast, bays occupied 0, bumped buses 0
(`L25-garage-tap-fixed.png`); full-pass rerun confirms same.

### 8. No spawning / no rearrangement — PASS
Lot-remaining increases 0 and conservation violations 0 in 38,107 samples
(`totalBusCount + gone = lotBuses` checked every 15 steps). Start totals
equal table on every start snapshot (visible + garage queues + carrier
payload = lot; e.g. L26 19 visible + 6 garage = 25, L90 51 + 4 = 55).
Departed = start count in every win. No extra game-spawned bay buses
(bay occupants only from taps/booster; VIP/locked-green occupancy 0 under
normal taps). Old 12-slot + reserve path: no evidence of it — whole lot
present at start subject to the known large-lot crop (row 1 note).

### 9. Persian head label + last bus — PASS
«مسیر» labels 0 / 38,107 samples; head labels always Persian colour words
(قرمز، آبی، بنفش، زرد، سبز، نارنجی، فیروزه‌ای، صورتی). Last-bus state
«… • آخرین اتوبوس» seen in every instrumented level.

### 10. v3 win rewards exact — PASS
Boarding +10, VIP passenger +25, full-bus departure +40, win reward
`min(300, 50 + 10×level)`, milestone chest +100 every 5th — verified from
earnings counters + win breakdown DOM:
L8 +1,010 (440 + 440 + 130), L9 +860 (360 + 360 + 140),
L10 +1,210 (480 + 480 + 150 + 100 chest) — all exact vs reference.
L11 +1,280 (480 + 200 VIP + 440 + 160): 48 normal ×10 + 8 VIP ×25.
L15 +2,210, L20 +2,015, L25 +2,160, L26 +3,230, L38 +3,355,
L58 +5,205, L63 +5,680, L65 +5,900 — each recomputes exactly from
passenger/VIP/departure counters + capped reward + chest where due.

### 11. Duplicate-colour prevention — PASS (regression)
L8: first head-colour (red) dispatch true, immediate second same-colour
false + toast «این رنگ در حال سوار شدنه»; different-colour unblocked bus
(yellow) dispatched true — no false positive. Phase 1 harness re-run also
passes its duplicate test.

### 12. Garages and carrier — PASS (one allocation deviation noted)
Garage counts live and decrement to 0: L25 2,2 → 0,0; L26 2,2,2 → 0,0,0;
L58 2,2 → 0,0; L63 2 → 0; buses roll out and levels complete with exact
totals. Carrier present where table lists it (L20/L58/L64/L68/L70/L90
starts), label «حمل» visible (`L20-carrier-label.png`), dispatch spawns
carried bus with conservation intact (row 7). Deviation: L26 garage
allocation is 2,2,2 (19 visible + 6 = 25) vs Pillowfort-observed 2,1,2
(20 + 5 = 25). Table specifies garages ×3 and lot 25 only; total exact,
counts decrement to 0. Recorded, not changed (behaviour-preserving rule).

### 13. Lot counts and specials exact — PASS
Scripted `getLevelConfig(1..90)` vs `table_output_v3.txt`: **90/90 exact**
on difficulty, colours, lot, grey/green bays, capacity mix, target,
covered, carrier, garages, dark, head-to-head, curved-arrow, belt.
Totals 2,748 buses / 21,420 target. L64 curved-arrow 0, L67 curved-arrow
2 (Dec 8 audit's single deviation is gone). Live specials match config on
every start snapshot (covered/dark/carriers/garages/head-to-head/curved).

### 14. No rollback; seat accounting exact — PASS
Boarded and coin rollback 0 / 38,107 samples, including L63 (336/336,
+5,680; historical 164→148 rollback does not recur). Boarded = target
exactly in all 14 wins; passenger/VIP/departure coin counters recompute
the coin delta exactly in every level (row 10), so counter adds exactly
the boarded count and buses board exactly to capacity (min departure
load 4, departures = lot, no overfill/underfill evidence).

### 15. Head-to-head — PASS
L38 and L58 each start with 1 mutual pair (L38 blue↔orange, L58
green↔orange). Targeted tap on a pair member at start: path-block toast
(upward lane still occupied); after ~2 sim-seconds of normal play the
next pair tap auto-resolved the pair (pairs 1→0, both rotated upright;
dispatch itself then refused only because regular bays were full).
No booster consumed. Full playthroughs of L38 (172/172) and L58 (292/292)
won with boosters untouched. Note: the naive `tapMatchingBus` strategy
triggered auto-recovery 2× in L38, 4× in L58, 10× in L63 (it fills bays
with non-head colours); recovery is free, no purchase forced, wins exact.

### 16. Stage 2 UI defects — SUPERSEDED-BY-REDESIGN (current state recorded)
Per user order 2026-12-11 these are redesign input, not Phase 2 fixes.
Measured at 412×915 (`ui-shop.png`, `ui-collection-buses/drivers/zones.png`,
`ui-daily.png`, `L8-start.png`, `L8-smoke-plus3-crop.png`):
- **Shop grid**: 3 pack cards in 3 columns, 0 empty cells, card widths
  114.3/114.3/114.3 px. Prices all one format («۴۹٬۰۰۰ تومان» etc.,
  format-consistent). Buy buttons: 2 row buttons 88 px vs 3 pack buttons
  92.3 px (same classes, width differs by context). Modal body
  scrollW 373 vs clientW 366 (+7 px horizontal overflow, no element
  culprit found — likely shadow/scrollbar), no vertical overflow.
- **Collection**: modal body scrollW 424 vs clientW 366 (+58 px) on all
  three tabs; culprit is the tab row — «🏙️ پوسته شهرها (۹)» tab clipped
  at the left edge in screenshots. Drivers tab scrolls vertically
  (941 vs 748). City skins are **not** identical: 9/9 distinct zone
  previews (distinct SVG content, lengths 616–787).
- **Daily Reward**: 7 cards all 78.5 px wide incl. Day 7, 2 rows (4+3),
  no overflow. Day 7 card is taller (extra «+ صندوق روز ۲» line), not wider.
- **"+10" pills**: max 1 popup at a time, popup Y range 305–333 px,
  head-pill overlaps 0 / 38,107 samples. Screenshot still shows the
  departure coin pill + coin burst overlapping the queue-ring edge
  (`L8-smoke-plus3-crop.png`) — redesign must keep pills off buses/queue.
- **VIP bay placeholder**: flat dashed-gold-outline carpet with star +
  "VIP" text on the pavement (`L8-start.png`); does not look like a bus.
  Redesign input: keep it unmistakably a placeholder, not a vehicle.

### 17. Departure smoke/horn — FIXED (smoke visibility)
Horn: `hornPlayCount` delta equals departures in every playthrough
(L8 11/11 … L65 40/40; +1 extra where a carrier departs: L20 18/17,
L58 39/38), sound enabled. Headless cannot prove human audibility —
stated plainly; code path + counter verified. Smoke was the defect:
puff existed (particles active 32 at departure) but was not visible in
screenshots — small (radius 0.11–0.18), 0.5 opacity, spawned under/behind
the departing bus. Fix: bold puff radius 0.20–0.30, opacity 0.72, life
0.55–0.80 s, departure count 4→7 spawned at the rear-left of the bus,
exhaust trail 1→2 per emit. Re-test: grey puff clearly visible at the
departing bus's rear (`L8-smoke-plus3-crop.png`, `L8-smoke-plus6-crop.png`).

### 18. Ad-break timing — PASS
Real Next-button flow: win L2 → Next → L3, no interstitial; win L3 →
Next → interstitial shown (level still 3 behind it,
`ui-interstitial.png`: «تبلیغ کوتاه پس از هر ۳ مرحله…»), Continue → L4
playing. Code: interstitial only from win screen, cleared level % 3 == 0,
once per level per session, `adsRemoved` respected; never mid-game.
No real ads (Phase 4).

## Files changed

- `src/stationScene.ts` — QA debug surface (`getLotDebug`,
  `tapLotBusById`, `getGarageDebug`, `getBayDebug`), garage tap feedback,
  departure smoke strengthening.
- `src/main.ts` — debug surface wiring, `onGarageTap` toast, earnings
  counters in state.
- `src/types.ts` — `LotBusDebug`, bay/garage debug types, earnings fields.
- `src/i18n.ts` — `garageTapHint`, `garageEmptyHint`.
- `qa/phase2/` — harnesses, results JSON, screenshots, this README.

No changes to the 90-level table, targets, capacity mixes, bay
compositions, economy rates, branding, or Phase 1 fixes.

## Deviations / blockers

- Row 16 superseded by redesign (user order) — evidence recorded above.
- L90 (and large-lot L71/L81 rear rows partially behind the booster bar)
  crop: known, accepted pending the post-Phase-2 layout-compression step;
  camera unchanged. Compression scope should include L71+ rear rows, not
  only L90.
- L26 garage allocation 2,2,2 vs Pillowfort 2,1,2 (total exact) — row 12.
- Auto-recovery fired during naive-strategy playthroughs (L38 2×, L58 4×,
  L63 10×); free, no forced purchase, wins exact — row 15.
- One local `bus_depart.wav` request aborted in the full harness run;
  0 console/page/external errors; targeted runs clean.
- Horn audibility not human-verified (headless counter + code path only).
- Real-device/touch QA still outstanding (later phase).

## Gate verdict

**PASS** — every row PASS, FIXED-and-reverified (rows 7, 17), or
explicitly superseded with user visibility (row 16). No silent
carry-overs.

## Exact next step

Post-Phase-2 steps in user order: (1) large-lot layout compression under
the fixed camera (L71+ rear rows through L90), then (2) spec-first full
UI redesign using row 16 measurements as input requirements. Phase 3
(full 90-level QA) after those, per parent direction. Not started here.
