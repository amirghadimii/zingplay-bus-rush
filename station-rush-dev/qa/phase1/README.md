# Phase 1 QA report — the three stuck defects, fixed in code

Date: 2026-12-10/11. Spec: `~/workspace/zingplay/station-rush-dev-master-prompt.md` §Phase 1.
Harness: `qa/phase1/qa.mjs` (production build, headless Chromium 412×915,
SwiftShader; rAF loop stopped, game driven via `tapMatchingBus()` + `sim()`
at 60 steps/sim-second, HUD sampled after **every** simulated step).
Evidence: `qa-results.json` + `cam-*.png` + `induced-stall-after.png`.

## Root causes found in the v21 code

The v21 export already *claimed* all three fixes in comments. The actual
remaining defects were in the seams:

**1a Counter/label.** (i) `sharedHudState` was one mutable object updated
in place; any read outside the publish call could see a half-updated mix.
(ii) `renderUI()` refreshed the shared state, rebuilt the DOM from it, then
refreshed+published a second time — two chances to build displays from
different values. (iii) `getHudSnapshot()` was a second refresh path that
could diverge from what was on screen. (iv) `sim()` fast-forward changed
boarded/head for up to 180 steps without publishing, leaving DOM/sprite/
state stale. (v) The head-label lock (`activeBoardingBusId`) was only set
when a passenger started walking, so the label could advance while the
head-colour bus was still in transit; `performAutoDeadlockRecovery()`
cleared the lock unconditionally (flicker/revert source).

**1b Camera.** Position was nominally fixed (dist 26.5) but FOV switched by
aspect band (54 vs 42), and dist 26.5 cropped large lots: at L59/L90 the
rear rows sat below the booster bar / off-screen (L90 lot bounds z to 23.5,
projected NDC y −1.28). Perceived "pull-back" also came from lot layout
scaling (cols/xStep/row spacing change with lot size) under a too-close
camera.

**1c Recovery.** The 10 s timer existed, but the in-transit guard reset it
to 9.9 **forever** — a bus stuck in transit or a lock that never released
disabled recovery permanently (how multi-minute freezes survived the
banner). Duplicate-colour prevention only counted *parked* buses that had
reserved a seat or matched the head, and covered/dark buses bypassed it
entirely, so a second same-colour bus could enter a bay while the first
was in transit — the historical two-same-colour-buses freeze setup. Stall
clock also started at load begin, eating load time into the 10 s.

## Changes

- `src/stationScene.ts`: immutable frozen `HudSnapshot` built fresh per
  publish; `getHudSnapshot()` read-only; head-label lock from dispatch
  (in-transit included) until departure or queue-group exhaustion;
  recovery keeps a genuinely-boarding lock; bounded 3 s transit grace on
  the 10 s timer; stall clock reset when level is ready;
  `hasActiveBayBusOfColor` counts driving/flying/parked bay-assigned
  buses with seats to fill; covered/dark revealed before the duplicate
  check; VIP dispatch duplicate-checked + locked; ONE fixed camera
  constants (dist 37.0, targetZ 3.2, tilt 52°, FOV 54, zoom 1) for all
  levels/viewports; QA debug (`getSpriteLabelDebug`, `getFramingDebug`,
  `tapLotBusOfColor`).
- `src/main.ts`: `renderUI()` publishes once and builds DOM from that
  frozen snapshot; `sim()` publishes after every step (`render` flag for
  QA fast-forward); debug state fields (counter text, sprite label,
  framing bounds/NDC at ~2 Hz).
- `src/types.ts`: debug state fields + `sim(seconds, render?)`.
- No table/target/mix/bay/economy/branding changes.

## Verification (real numbers)

HUD disagreement sampling, every simulated step, DOM yellow counter pill
vs state, DOM head pill vs state, 3D centre sprite vs state:

| Level | Target | Lot | Colours | Bays | Samples | Counter dis. | Label dis. | Sprite dis. | Flickers | Coins Δ |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 20 | 5/5 | 3 | 1V+4G+3+ | 416 | 0 | 0 | 0 | 0 | +460 |
| 2 | 24 | 6/6 | 4 | 1V+4G+3+ | 554 | 0 | 0 | 0 | 0 | +550 |
| 3 | 28 | 7/7 | 4 | 1V+4G+3+ | 650 | 0 | 0 | 0 | 0 | +640 |
| 8 | 44 | 11/11 | 5 | 1V+4G+3+ | 1,040 | 0 | 0 | 0 | 0 | +1,010 |
| 9 | 36 | 9/9 | 5 | 1V+4G+3+ | 881 | 0 | 0 | 0 | 0 | +860 |
| 10 | 48 | 12/12 | 5 | 1V+4G+3+ | 1,096 | 0 | 0 | 0 | 0 | +1,210 |
| 11 | 56 | 11/11 | 5 | 1V+4G+3+ | 1,133 | 0 | 0 | 0 | 0 | +1,280 |
| 12 | 56 | 11/11 | 5 | 1V+4G+3+ | 1,056 | 0 | 0 | 0 | 0 | +1,275 |
| 13 | 68 | 13/13 | 5 | 1V+4G+3+ | 1,309 | 0 | 0 | 0 | 0 | +1,470 |
| 14 | 72 | 14/14 | 5 | 1V+4G+3+ | 1,365 | 0 | 0 | 0 | 0 | +1,635 |
| 15 | 100 | 19/19 | 5 | 1V+4G+3+ | 1,870 | 0 | 0 | 0 | 0 | +2,210 |

All 11 levels won at exactly target. L8/L9/L10 disagreements **0/0/0**
vs v21 baselines 13/11/13. L8 +1,010, L9 +860, L10 +1,210 (incl. +100
milestone) match v3 exactly; L1–L3 +460/+550/+640 exact. L11–15 coin
totals include VIP-passenger variance (and L15 +100 chest). No natural
freeze in L11–15 (max counter stall 1.25 sim-s in every level, the
initial dispatch/boarding delay); recovery count 0 in all playthroughs —
so the induced test below is the recovery evidence, stated plainly.

**Camera:** transform identical in every sample of every level:
`dist 37 / FOV 54 / zoom 1 / pos (0, 29.1564, 25.9795)`. Screenshots
start/mid/late for L1 (`cam-L1-*.png`), L8, L10; start for L59/L90.
L59 (lot 37) fits whole: bounds x ±5.72, z 1.88–15.44, rear NDC
(±0.846, −0.642) — above the booster bar, buses readable.
**Trade-off escalation:** L90 (lot 55 + belt + garages) does **not** fit
this framing — bounds x −6.26…8.08, z 1.88–23.51, rear NDC
(−1.114, −1.282)/(1.438, −1.282): rear rows and belt are cropped
(`cam-L90-start.png`). Fitting L90 whole would need dist ≈50, making
early-level buses ~half current size. Options for the user: (a) accept
late-level crop until a layout-compression pass, (b) compress large-lot
layout (row spacing/vehicle scale by cols) under the same camera,
(c) per-zone camera distances (reintroduces framing changes the spec
forbids silently). Not decided here.

**Recovery induced stall (L11, no taps):** head قرمز/red frozen at 0/56;
skip fired at **9.97 sim-seconds**, banner «🔄 بازیابی خودکار: گروه
مسدودشده رد شد — نوبت رنگ بنفش!», head genuinely advanced red→purple
(no revert), tap after skip dispatched and counter moved to 1.
Screenshot `induced-stall-after.png`.

**Duplicate prevention (L8):** first head-colour (red) dispatch `true`,
immediate second same-colour dispatch `false` with toast
«این رنگ در حال سوار شدنه», bays occupied 1.

**Regression:** `npx tsc --noEmit` strict 0 errors; `npm run build`
passes; Phase 0 smoke re-run passes (L1–L3 exact, reload persistence,
corrupt-save recovery, legacy migration); Phase 1 harness persistence
coins 22,610 before/after reload, cleared 1–15 retained;
**0 console errors, 0 page errors, 0 failed requests,
0 external requests** in both harnesses.

## Deviations / notes

- Play uses `tapMatchingBus()` + `sim()` (headless SwiftShader);
  screenshots are real renders. Real-device/touch QA remains later.
- Flicker metric: A→B→A with B <1 sim-second and no boarded change.
  Legit colour-group repeats over a level are not counted.
- Recovery also fires on a merely idle player (counter unmoved 10 s at
  level start) — literal spec behaviour, kept; flag if unwanted.
- Phase 0 evidence files were regenerated by the smoke re-run under the
  new fixed camera.

## Gate verdict

Phase 1 acceptance met for 1a (0/0/0 vs 13/11/13) and 1c (9.97 s induced
skip + duplicate prevention). 1b met for L1–L59 framing with the L90
trade-off escalated above — user decision needed before Phase 3's
90-level QA reaches the largest lots. Next: Phase 2 (not started).
