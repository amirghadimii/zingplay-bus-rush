# UI R4 — Modals & Meta Screens QA

Date: 2026-12-11 (Asia/Tehran). Base commit `4baf900`. Harness: `qa.mjs`
(headless Chromium/SwiftShader, seeded saves), raw data `qa-results.json`,
full log `qa-run.log`. Screenshots at 1080×1920 and 412×915 for every screen
(39 PNGs in this folder), each viewed personally; fixes from viewing are
listed under Deviations/fixes.

## Verdict

**PASS — 248/248 checks.** 0 console errors, 0 page errors, 0 external
requests. 7 failed requests, all the known headless quirk
`assets/audio/bus_depart.wav net::ERR_ABORTED` (local file, reported, not
hidden). `npm run typecheck` (TS strict) 0 errors; `npm run build` passes
(JS 871.13 kB / gzip 229.14 kB; pre-existing font-resolve and chunk-size
warnings unchanged).

All modal/meta screens rebuilt on the fixed design system; no legacy modal
classes remain in `src/` (harness asserts `legacy=0` on every screen).
Legacy CSS still exists unused in `index.html` — not claimed removed.
No gameplay, level-table, economy-rate, branding, or save-format changes.
HUD/Home/Map untouched except toast surface placement.

## Per-screen verdicts

- **Win** (`win-{1080,412}.png`, `win-milestone-*.png`): extruded one-line
  GREAT JOB! (108 design px), trophy + hero bus + coin pile + stars, exact
  breakdown, dominant Next 912×192, Double 600×190.2, Home 288×190.2.
  L8 rows 440+440+130 = **1010**; L10 milestone 480+480+150+100 = **1210**;
  rows recomputed from `data-value` and summed by harness. Double grants the
  total again (delta 1010) and disables; Next starts L9; Home returns to
  title. Confetti hook present (full juice is R5).
- **Lose / Out-of-Spots** (`lose-*.png`): reached for real on L88 — all
  8 bays parked (3 green bought 50+100+150, 7 distinct non-head buses,
  VIP lift of the 8th), screen `gameover`, bays 8, VIP occupied. Visual
  explanation, waiting-colour pill, deadlock text, recovery card
  (100 coins / rewarded test video), free Retry dominant, Home secondary.
  Retry restarts L88 boarded 0; coin recovery charges exactly 100
  (1300 seed − 300 green − 100 = 900) and returns to playing. No dead end.
- **Pause + Settings** (`pause-*.png`, `settings-*.png`, `settings-en-412.png`):
  chunky switches 252×144 touch, track 216×96, knob 84, state text never
  under the knob; Music/Sound/Vibration wired (music off + vibration on
  verified in save), language FA/EN segmented with `dir=ltr` in English,
  all persist after reload. Pause progress card, Resume hero, Restart
  (L8 boarded 0), Home, Restore Purchases link.
- **Shop** (`shop-*.png`): Remove Ads coral hero 49,000 Toman, Beginner
  Bundle 29,000, exactly 3 coin-pack cards in one row (zero empty cells),
  price buttons 228×144 grid / 252×180 hero, Pass entry with progress
  (56% at 14 cleared), restore link. Stub purchases verified: remove-ads
  sets flag, bundle grants contents, 19k pack +2,500, restore toast.
  **Contents flagged undecided below.**
- **Collection** (`collection-{buses,drivers,zones}-*.png`): sticky tabs
  (287.2/268.3/319.5×144), 2-column grid, rendered bus sprites, shaded
  driver portraits (no black outlines), 9 distinct city dioramas, equipped
  yellow ring + green check, gold padlocks, city skins 10,000, scroll cue,
  no horizontal overflow. Buy+equip verified: Royal bus 5,000
  (50,000→45,000), Reza driver 2,000 (→43,000), Isfahan skin 10,000
  (→33,000), all persist after reload; locked driver tap toasts unlock
  level (39); insufficient coins (100) leaves balance unchanged + toast.
- **Daily** (`daily-*.png`): 7-day ladder, Day 7 intentional double-width
  featured card (+800 = 500 + 300 chest), claimed/today/upcoming states.
  Claim grants day-3 reward +200 (12,390→12,590), advances day, disables,
  persists after reload.
- **Spin** (`spin-*.png`): conic wheel, real DOM labels, pegs, pointer,
  hub coin stack. Spin granted +150 coins (12,390→12,540), spun-today
  state disables. Rewards/odds unchanged, flagged below.
- **Leaderboard** (`leaderboard-*.png`): podium 2-1-3, medal discs, rows
  4–8, current player rank 6 highlighted with yellow ring (`data-me`),
  honest «جدول محلی این دستگاه» local-table note. Bot rows flagged below.
- **Rush Pass** (`pass-*.png`): teal hero, progress 14/25 = 56%, tier
  nodes, buy price button labelled فعال‌سازی پاس فصلی 59,000 Toman,
  free/premium reward cards, claim states. Verified: paid claim locked
  before owning, free tier-2 claim +300, buy stub owns pass, paid tier-1
  claim +500 and +1 VIP (total coin delta +800). Tiers flagged below.
- **Buy dialogs** (`buy-booster-*.png`, `buy-green-bay-*.png`): compact
  shell, balance/cost tags, coin vs rewarded-test-video options, cancel
  always present. Verified: insufficient coins keeps dialog + toast (both
  dialogs), ad path grants Arrange charge / unlocks green bay, coin path
  charges exactly 50 (1,000→950).
- **Interstitial** (`interstitial-412.png`): test-labelled placeholder
  («جای تبلیغ · نسخه آزمایشی») after L3 win; Continue starts L4. It stacks
  over the win modal (existing logic) — noted as deviation, not a fake ad.
- **Toasts**: locked-level toast restyled and repositioned to safe-bottom
  on Map — measured toastTop 1756.3 vs railBottom 492.6 at 1080
  (852.6 vs 187.8 at 412), no rail overlap. R3 deviation closed.

## Measurements (design px, from qa-results.json)

- Every page modal: x 48, w **984**; h 1824 at 1080×1920, 2302.5 at
  412×915. Compact buy dialogs w 984, h ≈1294–1345.
- Title font 84 page / 60 compact / 108 win; smallest text **33** on every
  screen; touch targets ≥144 everywhere (close visual 96 with 144 hit
  expansion); no horizontal overflow (document or modal body) either
  viewport; legacy classes 0.
- Home regression: Play 984×216, meta rail 984×264, no h-overflow.
  Map regression: node 172.8×180, city card 984×788.8, 90 nodes.
  HUD regression (412): head sign 621.6×156, pause 132×132, coin pill
  303.1×108, boosters 304×240 ×3, camera `37/54/1`.

## Regression

L1 +460, L2 +550, L3 +640, L8 +1010, L9 +860, L10 +1210 — all exact.
Counter/label/sprite disagreements **0/0/0** and flickers 0 on every level
(426–1087 samples each, 4640 total). Persistence intact after reload
(14,730 → 14,730).

## Flagged undecided (kept as in-code, NOT decided here)

1. Coin-pack contents 2,500 / 7,500 / 16,000 (prices 19k/49k/89k Toman).
2. Beginner Bundle contents (3,000 coins +2/+2/+2 boosters) and 29,000 price.
3. Remove Ads scope (49,000 Toman; interstitials only vs rewarded conversion).
4. Daily ladder 100/150/200/250/300/400/500 + Day-7 chest 300.
5. Spin rewards/odds (50/100/200/300/150 coins, 1× each booster).
6. Leaderboard bot rows (7 invented names/scores) — UI labels table local.
7. Rush Pass tiers/rewards and 59,000 Toman price.
8. Game name/logo (Station Rush vs PulsePlay vs new), starter coins,
   economy rebalance (coins too generous), YekanBakh font (Vazirmatn
   fallback), SFX variants, mascot — all still open from earlier phases.
9. Real-device/touch QA outstanding (headless SwiftShader only).

## Deviations / fixes from screenshot viewing

- Modal body cards no longer flex-shrink below content (shop/pass clipping).
- Header grid centres title; shop hero title 54 so it fits one line;
  hero sub 36; pass buy button carries its action label; pass subtitle
  shortened, cleared count moved into hero.
- Coral bus skin uses `bus-red.png` (pink sprite has a baked crown).
- Win title one line at 108, hero/breakdown compacted so milestone total
  is visible without scrolling; Home button widened to 288 (label clipped).
- Toggle track widened 180→216 so روشن/خاموش never hides under the knob.
- Daily/Spin/Settings bodies centred (sparse page screens).
- Pause progress count forced LTR numerals (۰/۴۴ reads correctly in RTL).
- Driver portraits shaded with ears/nose/cap/long-hair variants.
- Lose visual shows 5 bay slots (VIP + 4 grey) as a representation while
  the rule/text cover all 8 bays.
- Interstitial stacks over the win modal instead of replacing it.
- Spin title wraps to two lines (گردونه / شانس) — intentional stack.

## Next step

R5 juice (confetti/coin flight/SFX variation/screen transitions), then
R6 final QA. Do not start Phase 3/4 packaging yet.
