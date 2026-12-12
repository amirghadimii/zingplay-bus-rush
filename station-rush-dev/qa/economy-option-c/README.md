# Economy rebalance — Option C scaled prices + reduced income (2026-12-11)

User decisions 2026-12-11: «گزینه C: قیمت بوستر با درآمد مرحله مقیاس
بشه» + «کلا درآمد باید به مراحل بیاد تا نیاز پیدا کنه سکه بخره ویدیو
ببینه سکه بگیره». Implemented and QA-gated: **62/62 checks PASS**
(`qa.mjs`, `qa-results.json`, 4 screenshots @412×915, all viewed).
tsc strict 0, build passes, 0 console/page/external errors.

## Calibration point implemented

Income rates (old → new): boarding 10→**4**, VIP passenger 25→**10**,
full-bus 40→**15**, win reward 50+10×L cap 300 → **25+5×L cap 150**,
milestone chest 100→**50**. Booster-free income across 90 levels:
382,245 → **152,730 (40.0%)**. Per chunk: 3,198 / 6,681 / 10,027 /
13,247 / 16,657 / 19,310 / 23,681 / 26,713 / 33,216.

Usage prices scale with expected level income (by level played,
replays included; expected = 4·target + 0.6·target if VIP + 15·buses
+ win + chest): booster Arrange/Jumble **25%**, VIP ×4/3 (old 80:60
premium), first green bay **15%** ladder 1×/2×/3×, lose-recovery =
base booster price. Round to nearest 10; floors booster 50 / green
30; booster cap 1,500. Ad alternative and free unlock charge
unchanged; save format unchanged (old save verified loading).

| Level | Expected income | Booster | VIP | Green 1/2/3 | Recovery |
|---|---:|---:|---:|---:|---:|
| L1 | 185 | 50 | 70 | 30/60/90 | 50 |
| L4 (VIP unlock) | 324 | 80 | 110 | 50/100/150 | 80 |
| L8 (Arrange unlock) | 406 | 100 | 130 | 60/120/180 | 100 |
| L13 (Jumble unlock) | 598 | 150 | 200 | 90/180/270 | 150 |
| L26 | 1,261 | 320 | 430 | 190/380/570 | 320 |
| L30 | 1,207 | 300 | 400 | 180/360/540 | 300 |
| L34 | 1,535 | 380 | 510 | 230/460/690 | 380 |
| L59 | 1,993 | 500 | 670 | 300/600/900 | 500 |
| L88 | 3,496 | 870 | 1,160 | 520/1,040/1,560 | 870 |
| L90 | 3,546 | 890 | 1,190 | 530/1,060/1,590 | 890 |

Early affordability (fresh save, no spend): balance before L4 = 663
vs VIP 110; before L8 = 1,946 vs Arrange 100; before L13 = 4,231 vs
Jumble 150; first green bay L1 = 30. No soft-lock: perfect
booster-free player completes all 90 (regression below).

## Modelled profiles (assumptions explicit)

Failure rates first attempt: Easy 5%, Medium 15%, Hard 35%, Super
Hard 60%. On failure: 50% lose-recovery, 50% retry with booster +
first green bay. Realistic also: booster pre-emptive on Hard/Super
Hard, green bay on Super Hard, booster on 20% of Medium. Heavy:
booster every level from L13, green on Hard/Super Hard, failure
rates ×1.8, retry buys two green bays. Collection variant buys
cheapest remaining sink (pool 407,000) whenever balance ≥ price+500.
Video variant: double-win rewarded video on every Hard/Super Hard win.

| Profile | Usage spend | % income | Balance L10/L30/L59/L90 | Final | Sinks bought |
|---|---:|---:|---|---:|---:|
| Perfect | 0 | 0% | 3,198/19,906/66,973/152,730 | 152,730 | 0/23 |
| Perfect + collection | 0 | 0% | 1,198/7,906/4,973/15,730 | 15,730 | 15/23 |
| Realistic | 25,262 | 16.5% | 2,682/15,710/55,145/127,468 | 127,468 | 0/23 |
| Realistic + collection | 25,262 | 16.5% | 682/3,710/3,145/5,468 | 5,468 | 14/23 |
| Realistic + collection + video | 25,262 | 16.5% | 1,910/2,583/7,350/3,080 | 3,080 | 17/23 |
| Heavy | 69,097 | 45.2% | 2,524/10,873/36,474/83,633 | 83,633 | 0/23 |
| Heavy + collection | 69,097 | 45.2% | 524/3,873/4,474/1,633 | 1,633 | 10/23, 5 shortfall levels |

Reading: usage alone no longer negligible (16.5% realistic, 45.2%
heavy vs 0.6% before); the need engine is usage + fixed collection
sinks (407,000) vs reduced income (152,730) — gap **254,270**.
A realistic player who engages with collection runs tight all game
(balance 682–5,468 at checkpoints) and hits insufficient-coins
moments where rewarded video / packs are the relief. Honest limit:
a gameplay-only player who ignores collection still accumulates —
forcing need on them would need punitive price ratios; the user can
tune pressure via the 25%/15% ratios or income rates.

## Video / pack meaningfulness (contents unchanged, undecided)

Rewarded video saves: double-win = full level income (L30 +1,205,
L90 +3,613 ≈ 4 boosters); free booster saves 300 @L30 / 890 @L90;
free green bay 180/530; free recovery 300/870.
Packs at current contents are now meaningful: 2,500 = 8.3 boosters
@L30, 2.8 @L90; 7,500 = 25.0 / 8.4; 16,000 = 53.3 / 18.0 boosters
(13.3 / 4.4 level-incomes). Recommendation for the contents decision:
keep 2,500/7,500/16,000 as the ladder (small pack is a top-up, not a
skip), or shift to 5,000/15,000/40,000 if packs should also dent the
254,270 collection gap (16,000 = 6.3% of gap). Not changed in code.
Daily (~314/day), spin (EV 100), Pass (free 2,750/paid 7,500)
overlays are now relatively larger vs level income — flagged with
the contents decision; double-win cap NOT implemented (not approved).

## QA evidence

- Displayed sub-labels at L4/8/13/26/34/59/90 = independently
  recomputed prices (v3 table file + formula), Persian digits.
- Exact charges: booster L8 100, booster L90 890, green ladder L59
  300/600/900, lose recovery L88 870 (label + charge + back to
  playing). Insufficient keeps dialog + toast; ad grants free
  (booster + green bay, balance untouched).
- Old save (12,345 coins, L42) loads intact; persistence after reload.
- Regression: L1–10 fresh won, income exactly 3,198 (L1 185, L2 221,
  L3 257, L8 406, L10 497); L81–90 won, income exactly 33,216
  (L90 3,613); disagreement 0/0/0 sampled every sim step.
  Full 90 not re-run (L1–30-equivalent coverage via L1–10 + L81–90 +
  Phase 3 90/90 on unchanged gameplay; income model recomputed from
  Phase 3 per-level data for all 90).
- Screenshots: hud-L8-zero-charge-412, hud-L90-zero-charge-412,
  buy-dialog-L90-412, lose-L88-412 — viewed, prices legible, no
  size/spacing regression.

## Still undecided (flagged, not changed)

Pack/bundle/pass/daily/spin/leaderboard contents; double-win cap;
starter coins; game name; YekanBakh licence; real-device QA.
Next step: Phase 4 packaging on user go.
