# Phase 3 QA — full 90-level playthrough, economy, YekanBakh, meta

Date: 2026-12-11 (Asia/Tehran). Production build, headless Chromium
412×915, SwiftShader, `requestAnimationFrame` stopped, game driven by a
sensible-player dispatch policy (head-colour match first, then
blocker-chain clearing, carrier, lot-opening only with spare bays) via
`tapLotBusById()` + `sim()` at 60 steps/sim-second. HUD sampled after
every simulated step. Fresh save (Level 1, 0 coins, ads on), levels
played in order 1→90, **booster-free, no green-bay purchases, no ads
watched, no coin spend of any kind**.

Harnesses: `qa.mjs` (90-level playthrough + font + perf), `qa-meta.mjs`
(post-90 meta, targeted mechanics, SFX, corrupt-save, frame sample),
`analyze.py` (recomputes coin exactness / table compare / economy from
raw fields + the v3 table file). Results: `qa-results.json`,
`qa-meta-results.json`, `analysis.json`, `qa-run.log`, PNGs in this
folder.

Note on coin fields: the first playthrough run's in-harness
`expectedCoins` double-counted VIP passengers (assumed 10+15). The code
model is passengerCoins = 10 × non-VIP, vipCoins = 25 × VIP (VIP pays
25 total). `analyze.py` recomputes exactness from the raw fields;
`qa.mjs` has been corrected for future runs.

## Gate verdict: PASS (with economy + font decisions flagged for user)

- **90/90 levels won booster-free**, boarded = target exactly on every
  level (21,420 passengers, 2,748 departures = table totals).
- **Table compare 90/90 exact, 0 mismatches**: target, lot buses,
  colours, grey/green bays, difficulty, capacity mix, covered, dark,
  carriers, garages, head-to-head pairs, curved arrows, belt, total bus
  count (incl. carrier payload + garage queues) — every start vs
  `table_output_v3.txt`.
- **Coins exact on all 90** under the code model (see economy below).
- **622,718 per-step samples: counter/label/sprite disagreements
  0/0/0, flickers 0**, boarded rollback 0, coin rollback 0,
  lot-remaining increases 0, «مسیر» labels 0, last-bus label seen in
  90/90 levels, VIP-bay occupied samples 0, locked-green occupied
  samples 0, empty-departure attempts 0, min passengers at departure 4,
  one camera transform throughout (37/54/1).
- Console errors 0, page errors 0, external requests 0. One local
  request aborted (`assets/audio/bus_depart.wav net::ERR_ABORTED`,
  known headless horn-fallback quirk, also seen in Phase 2/R4/R6).
- `npx tsc --noEmit` 0 errors; `npm run build` passes.

## Per-chunk results

| Chunk | City | Won | Coins earned | Cumulative | Recoveries | Samples | Sim s |
|---|---|---:|---:|---:|---:|---:|---:|
| L1–10 | Tehran | 10/10 | 7,890 | 7,890 | 1 | 9,167 | 152.8 |
| L11–20 | Isfahan | 10/10 | 16,500 | 24,390 | 4 | 17,600 | 293.3 |
| L21–30 | Shiraz | 10/10 | 24,790 | 49,180 | 31 | 38,836 | 647.3 |
| L31–40 | Tabriz | 10/10 | 32,965 | 82,145 | 28 | 44,430 | 740.7 |
| L41–50 | Kerman | 10/10 | 41,600 | 123,745 | 59 | 67,697 | 1,128.5 |
| L51–60 | Hormozgan | 10/10 | 48,370 | 172,115 | 79 | 84,751 | 1,412.6 |
| L61–70 | Gilan | 10/10 | 59,435 | 231,550 | 90 | 98,371 | 1,639.6 |
| L71–80 | Mazandaran | 10/10 | 67,150 | 298,700 | 120 | 120,728 | 2,012.3 |
| L81–90 | Baluchestan | 10/10 | 83,545 | 382,245 | 138 | 141,138 | 2,352.7 |
| **Total** | | **90/90** | **382,245** | | **550** | **622,718** | **10,379.8** |

Start screenshots (first + hardest of each chunk): `L1/L10`, `L11/L15`,
`L21/L26`, `L31/L34`, `L41/L50`, `L51/L60`, `L61/L70`, `L71/L80`,
`L81/L90` `-start.png`. No defect levels; no retry was needed (policy
won every level first attempt; `hiddenDispatch` = 0 — the policy never
used covered/dark colour information a human player cannot see).

### Stall recoveries — read this before judging the number

550 recovery skips fired across the playthrough, rising with level
size. This is **largely a strategy artifact, measured**: the QA policy
only dispatches when useful and otherwise waits, so the 10-second
no-boarding timer fires while a cautious player would be pre-positioning
buses into free bays. Greedy pre-positioning (`tapMatchingBus`) on the
same levels: L58 recoveries 4 vs policy 12 (sim 108.3s vs 185.2s),
L90 recoveries 3 vs policy 14 (143.5s vs 244.9s); layout-phase greedy
L71/L81/L90 = 0/17/3. Solvability does not depend on recovery (greedy
also wins), but a cautious human player will see the skip banner often
in late levels. Whether recovery should also fire for a merely idle
player remains the open design question flagged in Phase 1.

## Mechanics coverage matrix

| Mechanic | Levels exercised | Verdict | Evidence |
|---|---|---|---|
| Covered buses | L11+ per table (counts exact at every start) | PASS | table compare 0 mismatches; won through |
| Carrier trucks | L20, Hard L44+ (x1 each per table) | PASS | payload carriedCount=1, totalBusCount=lotBuses at L20/L44/L90 targeted check; won through |
| Garages + dark '?' | L25+ per table (exact counts) | PASS | table compare; garage queues in total count; won through, hiddenDispatch=0 |
| L20 carrier split | L20 | PASS | carrier payload enters lot (Phase 2 dispatch evidence + Phase 3 count) |
| Head-to-head pairs | Hard L34+ per table (exact pair counts) | PASS | table compare; resolved booster-free in playthrough |
| Curved arrows | L67+ Medium/Hard (x2) | PASS | exact counts L67–L90; won through |
| Belt | L88, L90 | PASS | 3 belt buses at start both levels; won booster-free |
| 16/20/40 capacity | L41+/L61+/L81+ | PASS | capacity mix exact all 90; departures=lot, min departure 4 |
| Pink 8th / lime 9th colour | L51+ / L71+ | PASS | colour count exact all 90 |
| Variant bays 1V+5G+2+ | L26/L34/L39/L67/L90 | PASS | bay composition exact; locked-green samples 0 |
| Duplicate-colour prevention | targeted L10 | PASS | second same-colour tap refused, toast «این رنگ در حال سوار شدنه», bus stays in lot |
| Path-block honesty | targeted L34 | PASS | blocked tap stays + «مسیر این خودرو بسته است!»; unblocked tap dispatches |
| Last-bus state | all 90 | PASS | «آخرین» label seen 90/90 |
| Persian head label | all 90 | PASS | «مسیر» labels 0 in 622,718 samples |
| Spike solvability | L15/L26/L34/L39/L90 | PASS | all won booster-free, no green bay, no ad |

## Economy report (measured; no rates changed)

Booster-free income over 90 levels, fresh save, no daily/spin/pass/ads:

| Stream | Measured | v3 model |
|---|---:|---:|
| Boarding 10 × non-VIP (19,265 pax) | 192,650 | — |
| VIP 25 × VIP (2,155 pax, L11+) | 53,875 | — |
| Boarding total | 246,525 | 214,200 + ~31,632 VIP extra = 245,832 |
| Full-bus 40 × 2,748 | 109,920 | 109,920 |
| Win reward capped | 24,000 | 24,000 |
| Milestone chests 18 × 100 | 1,800 | 1,800 |
| **Total** | **382,245** | **381,552** |

Measured VIP count 2,155 (10.2% of L11+ passengers) vs v3 assumption
~2,108; total +693 (+0.18%) vs model. The v3 model is accurate; the
problem is not model error, it is price scale:

- Fixed sinks in code match v3 exactly: buses 170,000
  (0/0/5k/10k/20k/30k/45k/60k) + drivers 147,000
  (0/0/2k/5k/10k/15k/20k/25k/30k/40k) + 9 zone skins × 10,000 =
  **407,000**. Income/sink gap −24,755 (−6.1%): collection is almost
  fully free-earnable by L90, as designed.
- Cumulative income: L10 7,890 · L20 24,390 · L30 49,180 · L40 82,145 ·
  L50 123,745 · **L59 166,750** (clean-progression equivalent of the
  user's observed 166,510 — confirms his reading) · L60 172,115 ·
  L70 231,550 · L80 298,700 · L90 382,245.
- Affordability: first 10,000 skin at L12; all 9 skins (90,000) at
  L43; all buses (170,000) at L60; buses+drivers (317,000) at L83;
  everything (407,000) never quite (382,245 at L90).
- **Usage sinks are negligible**: booster 60 = 5.9% of L8 income,
  0.66% of L90 income. Realistic spend (1 booster per Hard/SuperHard
  level + first green bay on SuperHard) = **2,350 coins over 90
  levels (0.6% of income)**. Heavy spend (booster every level from
  L13 + green bay every Hard) = 6,570 (1.7%). The player never needs
  to watch an ad or pay for gameplay help — user complaint confirmed
  with clean numbers.
- Income per level grows 789 avg (L1–10) → 8,355 avg (L81–90), 10.6×,
  while every price is flat. That mismatch is the root cause.
- Coin packs vs income: 2,500 coins (19,000 T) = 0.3 late levels;
  7,500 (49,000 T) = 0.9 late levels; 16,000 (89,000 T) = 1.9 late
  levels. Packs are worthless as priced/contented (contents still
  unapproved Pillowfort inventions).
- Other income overlays: daily ladder avg ~314/day (incl. Day-7
  +300 chest), spin coin EV 100/spin (+3 booster segments), Pass free
  2,750 + paid 7,500 coins over 25 levels, double-win ad worth a full
  level's income (L90: +9,070) — the strongest ad, and it makes the
  generosity worse.

### Rebalance options (for user decision; nothing changed in code)

**A. Cut rates, cut sinks.** Boarding 10→5, VIP 25→12, full-bus
40→20: income 382,245 → ~202,945. Halve collection ladders
(407,000 → ~203,500) to keep the same −6% completion gap. Pack value
doubles relative to income; booster 60 becomes 11.8% of L8 / 1.3% of
L90 income — still cheap late. Feels like a pay cut to existing
players; simplest to implement (constants + ladders).

**B. Keep rates, raise prices.** Boosters 60/80 → 600/800, green bays
50/100/150 → 500/1,000/1,500, collection ladders ×1.5 (610,500):
realistic usage spend 2,350 → 23,500 (6.1% of income); completion gap
widens to −228,255 (collection becomes ad/IAP-driven). Risk: early
game prices bite hard (booster 600 = 59% of L8 income) before income
scales.

**C. Scale usage prices with level income (recommended to model
further).** Booster ≈ 15% of the level's expected income (L8 ~150,
L34 ~590, L90 ~1,360), green bay ≈ 10% for the first bay; collection
sinks unchanged. Realistic spend ≈ 19,746 + 2,246 ≈ 21,992 (5.8% of
income) with no early-game shock and no income cut. Needs UI price
display per level and a decision on replay pricing. Optionally pair
with capping double-win bonus (e.g. double the win reward only, or
cap +1,000) so the ad stops injecting a full level of income.

Any option also needs the pack/bundle/pass contents decision
(unapproved inventions) repriced against the new scale.

## YekanBakh verification

**Not present, not bundled, not licensed — Vazirmatn fallback is what
renders.** Evidence (loaded-font check, not eyeballing):
`document.fonts.check('900 40px YekanBakh')` = false; the YekanBakh
@font-face (local() only, `index.html`) reports status `error`;
canvas probe width for YekanBakh = Tahoma fallback width (646.49)
vs Vazirmatn 622.88; `--sr-font-fa` computed stack starts with
Vazirmatn; Vazirmatn 800/900 load on demand (`fonts.load` → loaded,
check true after load), Baloo 2 loaded; no tofu (load with Persian
probe returns the face). No YekanBakh file exists anywhere in the
project.

Licence research (2026-12-11): YekanBakh is a **commercial** font by
Reza Bakhtiari Fard, sold via Fontchi
(https://fontchi.com/fonts/yekan-bakh/): v5, 8 weights + variable,
TTF/OTF/WOFF/WOFF2, listed 4,980,000–8,980,000 Rial
(498,000–898,000 Toman) by package. The product page markets web/
mobile-font use but does not state APK-embedding scope; **before
bundling, the licence must be bought and app-embedding rights
confirmed with the seller/designer**. Until then Vazirmatn (OFL,
bundled locally) remains the declared fallback and renders correctly
at both weights used. Decision + purchase are the user's; no font was
downloaded or embedded.

## Meta verification (post-90 save)

- Journey map: «۹۰ از ۹۰ مرحله», all 9 cities 10/10, crowns on
  finales, «فینال» on L90 (`meta-map-post90.png`).
- Home/Map/Collection (3 tabs)/Shop/Daily/Spin/Leaderboard/Pass/
  Settings all open on the progressed save (screenshots `meta-*.png`);
  daily claimable tag present.
- Chest cadence: claimedChests = [5,10,…,90], 18/18, +100 each in
  win coins exact.
- Interstitial cadence in-flow: Next after wins 3,6,…,87 showed
  «استراحت کوتاه» every time (29/29; L90 has no Next). Suppression by
  remove-ads was proven in R6.
- Settings: sound toggle flips and persists across reload.
- Save integrity: 1,104 bytes after 90 levels; reload keeps
  382,245 coins / 90 cleared / 18 chests; corrupt primary restored
  from backup with corrupt blob preserved under
  `station_rush_save_v1.corrupt.*`.
- Boosters after playthrough: 1/1/1 free charges untouched (granted
  at unlocks L4/L8/L13, never spent — booster-free proof).
- SFX re-verify: 21 sounds, pools 3–5; core 15 sounds × 30 plays,
  0 immediate repeats (first meta run, sound on). Second meta run
  re-ran muted after the settings test and logged 0 plays — mute gate
  evidence. Full audit was R5.

## Performance / size (headless-relative)

dist 6,634,799 B; JS 880,392 B; CSS 70,166 B; UI sprites 34 files /
1,579,986 B; fonts 1,095,112 B; models 624,812 B; audio 949,646 B.
Headless SwiftShader frame sample on L59: avg ~1,416 ms/frame —
software WebGL on this VM, **not** a device figure; real-device
fps/touch remains unverified (user device / BlueStacks).

## Deviations / findings

1. Recovery-skip frequency for cautious play (above) — design
   question carried from Phase 1, now quantified.
2. L90 top-bar level text truncates with ellipsis
   («… ۹۰ - بلوچستان 👑 فینال») in the centre zone — cosmetic,
   visible in `L90-start.png`, not fixed in this phase.
3. Economy generosity + pack worthlessness quantified above;
   rebalance options presented, none applied.
4. YekanBakh absent/unlicensed; Vazirmatn fallback verified.
5. No code defects found in this phase; no gameplay/economy/branding
   changes made. Harness-only fixes: coin-model formula in `qa.mjs`,
   meta navigation/duplicate-test setup in `qa-meta.mjs`.

**Exact next step:** Phase 4 packaging (Capacitor APK, Bazaar IAP +
Tapsell bridges) per takeover spec — gated on user decisions: economy
rebalance option, pack/bundle/pass contents, game name, starter
coins, YekanBakh licence purchase, real-device play test.
