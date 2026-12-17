# R6 — Final UI QA gate (verification + fix)

Gate verdict: **PASS** — 354/354 checks, 60 screenshots, 0 console/page/
external errors. Harness `qa.mjs` (reuses R4/R5/audit-fix patterns),
raw data `qa-results.json`, run log `qa-run.log`. Baseline run before
fixes: 352/352 (`qa-results-baseline.json`, `qa-run-baseline.log`);
final run after fixes: 354/354 (2 added top-bar checks). Measurement
diff baseline→final: **only** the pause-button fix below; legacy-CSS
removal changed zero measurements.

All 60 screenshots viewed personally (contact sheets + individual HUD).
No overflow/clipping/alignment breaks found beyond the one defect fixed.

## 1. Screenshot matrix — PASS

FA both viewports (1080×1920 + 412×915), 25 screens each in `fa/`:
home, map-top, map-bottom, map-locked-toast, shop, pass, collection
buses/drivers/zones, daily, spin, leaderboard, settings, hud-L1-tutorial,
hud-L8, hud-L59, hud-L8-locked-zero, hud-vip-prompt, pause, buy-booster,
buy-green-bay, win, win-milestone, interstitial, lose.
EN spot matrix both viewports, 5 screens each in `en/`: home, shop,
settings, hud-L8, win — LTR verified (dir=ltr, mirrored dock order
VIP/Arrange/Jumble, English labels/prices).

## 2. Size/spacing re-verification — PASS (1 defect found + fixed)

Measured design px, identical at both viewports unless noted:

| Item | Spec/audit | Measured |
|---|---|---|
| Screen margin | 48 | modal x48 w984 margins 48/48; home Play x48; map card x48; dock 48/48 |
| Dock math | 3×304 + 2×36 + 2×48 = 1080 | gaps 36/36, bottom 60 |
| Icon optical sizes | crown ~96, buses ~128 tall | crown 119.5×96, arrange 129.4×128, jumble 131.5×128 |
| Icon→label gap | ≥12 | 63.9 / 12.9 / 31.9 |
| Badge anchor | centre on slab top | offset 0 on all three |
| Lock anchor | slab-top corner, ~72 tall | offset <1.5 (locked-zero shots) |
| Caption floor | ≥33 | smallest text on all 60 screens = 33 design (12.6 CSS px @412) |
| Type hierarchy | head 54, counter 48, level/label/coin 42 | exact |
| Head sign | gap 24, bus overflow ~30 | gap 24, overflow 30, sign 621.6×156 (L8) |
| Top bar | pause x54, level centred, coin margin 48, one optical centreline | **was pause x150.8 — FIXED, now 54/540/48, centrelines 102/102/102** |
| HUD coverage @412 | 12–15% | L8 14.61%, L59 14.68% (18.26% @1080, known width-scaled bbox effect) |
| H-overflow | none | none on any screen/viewport/language (doc + modal body) |
| Touch targets | ≥144 design (≥48dp) | see Deviations |

### Defect found + fixed: pause button displaced (R4 regression)

R4 changed `.sr-hud-top` grid to `1fr auto 1fr` (to screen-centre the
level text) while `.sr-pause-btn` kept `justify-self: center`, centring
pause in its zone: x=150.8 design (L8), 132.1 (L59), 153.9 (L1),
142.8 (EN) vs audit-fix gate x=54 — breaking the 48 margin system
(coin margin stayed 48). Fix in `src/ui-system.css`: pause
`justify-self: start` + `margin-inline-start: var(--sr-space-0)` (6),
restoring x=54 while level text stays centred at 540. Proven by new
harness checks (both viewports) + baseline/final measurement diff
(24 diffs, all pause x) + final `fa/hud-L8-412.png` viewed.

## 3. Functional sweep — PASS

Fresh save (no seed): Home, 0 coins → Play → L1 → win (+460) → Next L2,
no interstitial. Interstitial cadence proven: wins 1/2 no ad, win 3 ad
(`[false,false,true]`), Continue → L4; `adsRemoved` suppresses it.
Map node tap starts L15; locked node toast clear of rail; map close →
Home. Every modal open/close/back path exercised in matrix flow
(shop→pass→close, collection tabs, daily, spin, leaderboard, settings,
pause resume/restart/home, buy-dialog cancel). Shop stubs: remove-ads,
bundle (+2/+2/+2 boosters, +3,000), pack_19k +2,500, restore toast.
Collection buy/equip all tabs (royal 5,000 / reza 2,000 / Isfahan skin
10,000; 50,000→33,000), locked-driver toast, insufficient-coins safe,
equip persists after reload. Daily claim +200 (day 2→3). Spin grants
(booster +1 this run). Pass: paid locked pre-own, free +300, buy stub,
paid +500/+1 VIP. Settings toggles + FA/EN persist after reload.
Lose reached for real on L88 both viewports; free Retry; coin recovery
−100 exact (1,300−300 green bays−100=900) back to playing.
Buy dialogs: insufficient keeps dialog + toast (booster + green bay),
ad grants, coin purchase 50 exact (1,000→950), cancel returns to play.
Win Double grants total again (delta 1,010), Next → L9, Home → title.

## 4. Regression core — PASS

Exact rewards vs v3 table targets (20/24/28/44/36/48):
L1 +460, L2 +550, L3 +640, L8 +1,010, L9 +860, L10 +1,210.
Zero disagreement: counter/label/sprite 0/0/0, flickers 0, samples
426/554/650/1,042/881/1,087. Win breakdown rows sum to totals
(440+440+130=1,010; 480+480+150+100=1,210) FA + EN.
Induced stall recovery fired at 8.12+1.47≈9.6 sim-s with banner.
Duplicate-colour prevention: first dispatch true, second false +
«این رنگ در حال سوار شدنه», other colour dispatches (no false positive).
Persistence intact after reload (coins + cleared levels; settings;
collection). Corrupt-save: corrupt primary restored from backup
(coins 7,777) with corrupt blob preserved under
`station_rush_save_v1.corrupt.*`; corrupt both → fresh default
(title, 0 coins). Fixed camera 37/54/1 identical across all levels.
tsc strict 0 errors; build passes; 0 console/page/external requests;
zero Pillowfort references in `dist/` (src: comments only, re legacy
save migration). 4 failed requests = known headless `bus_depart.wav`
ERR_ABORTED, no other failures.

## 5. Legacy cleanup — PASS (removed, proven)

Legacy classes in `src/`: **none** (word-boundary grep; earlier hits
were `sr-` substrings). `index.html` held 1,123 lines of pre-redesign
CSS (114 classes, 88 unused anywhere). Removed: index.html
1,140→111 lines (−1,039 net). Kept: 6 @font-face (LilitaOne/VarelaRound
still used by 3D canvas textures; YekanBakh local-only; Vazirmatn;
Baloo2), base layout, `.hidden`. `.tutorial-hand` + `handTap` moved
verbatim to `src/ui-system.css` (+ reduced-motion gate it previously
escaped). Dual QA-hook classes (pill-target, head-color-hud-pill,
booster-btn/bar, toast-warning, recovery-banner, coin-float,
flying-coin) now styled solely by the sr- system. Proof: full
60-screenshot matrix re-shot after removal, 354/354 PASS, measurement
diff vs baseline = pause fix only.

## 6. Performance sanity — PASS (headless-relative)

dist 6.5 MB total; JS 880,392 B; CSS 70,166 B; dist/index.html 2,195 B
(legacy inline CSS gone). Sprites: 34 files, 1.6 MB in
`public/assets/ui/`; fonts 1.1 MB; audio 952 KB. First load: 31
requests, all local (JS/CSS, 3 fonts, 7 GLB models, 15 UI sprites,
texture, favicon). Caps intact: confetti ≤152 (win shots), 3D
particles max 68 sampled (cap 220), flying coins max 10 (cap 10).
**Real-device fps/touch remains unverified** (headless SwiftShader);
60 fps target cannot be proven on this VM.

## 7. Open-decisions register (flagged, not decided)

Current in-code values; all await the user:
- **Game name/logo**: "Station Rush" title + PULSEPLAY eyebrow,
  swap-safe. EN slogan in code "One Tap, Pure Joy" vs brand
  "One Tap. Instant Joy." — copy mismatch to resolve with naming.
- **Starter coins**: fresh save = Level 1 / 0 coins.
- **Economy rebalance**: not done (coins too generous per 2026-12-09);
  Phase 3 measured report first.
- **Coin packs**: 2,500/19,000 T, 7,500/49,000 T, 16,000/89,000 T.
- **Beginner Bundle**: 3,000 coins + 2/2/2 boosters, 29,000 T.
- **Remove Ads**: 49,000 T, scope (interstitial only vs all) undecided.
- **Rush Pass**: 59,000 T; 5 tiers (req 2/5/10/15/25 levels; free
  200/300/500/750/1,000; paid 500+VIP / 800+Arrange / 1,200+Jumble /
  2,000+VIP / Tehran skin+3,000).
- **Daily ladder**: [100,150,200,250,300,400,500] + Day-7 chest +300.
- **Spin rewards**: 50/100/200/300/150 coins + 1× each booster, equal
  slices (odds unapproved); spin duration 2.4 s vs spec 3.2–4.0 s.
- **Leaderboard**: 7 local bots (64/52/41/29/18/9/3 pts), honest
  local-table note shown.
- **YekanBakh**: not bundled (licence/availability unverified);
  Vazirmatn fallback in use, YekanBakh local() only.
- **Mascot / cartoon intensity / home density / dark mode / scene
  restyle / VIP metaphor**: per spec §10, R0 v2 direction implemented
  (crown VIP, Pass/Spin/Leaderboard on Map rail, light only).
- **Idle-player recovery**: 10 s recovery also fires for a merely idle
  player (literal spec; flagged Phase 1, unobjected).
- **Real-device QA**: user plays build (spec R6 acceptance) — touch,
  fps, SFX audibility, YekanBakh on device all outstanding.

## Deviations

- Touch targets below 144 design px: modal close 96×96 (audit P2
  design decision; 36.6 CSS px @412, under 48dp spec line), home coin
  pill h120 (45.8 CSS px), language/gear buttons h132 (50.4 CSS px,
  above 48dp). Flagged, not resized — sizes are user-judged and were
  approved in R3/R4; resize only on user order.
- Interstitial stacks over win modal (existing logic, R4 deviation).
- Lose visual shows 5 slots (VIP+4 grey) representing all 8 bays.
- Spin title wraps two lines; spin 2.4 s vs spec 3.2–4.0 s.
- Tutorial hand fixed 56 CSS px (not --u-scaled; values preserved
  verbatim in the move).
- HUD coverage 18.26% @1080×1920 (width-scaled canvas bbox effect;
  12–15% band met at phone size).
- No rolling coin count-up (R5 deviation, zero-desync gate).

## Next step

Takeover Phase 3 (full 90-level QA in 10-level chunks, measured
economy report, SFX variation already done in R5, YekanBakh
verification, meta verification), then Phase 4 packaging. Not started.
