# STAGE 1 — BEFORE-ANALYSIS (MONETIZATION): Game 03 — Smash Lab / آزمایشگاه خرابکاری

**Senior Monetization / Economy Designer — Stage 1 only. No GDD was written.**
**Verdict up front: YES, BUT MORE AD-HEAVY THAN EITHER PREDECESSOR — 88–92% ads / 8–12% IAP in Week 3.** The economy below is sound, the gap is honest (1,725 coins), and the strongest rewarded moment in any ZingPlay game so far belongs to this game (Slow-Mo Replay). But the audience is the youngest and least likely to pay of the three games, and the no-repeat-sink problem is *worse* here than in Fix My Room, not better — because smash levels are shorter, a fast player finishes the collection in ~7 days. Without a signed 2-week lab/tool drop cadence, this is a ~3-week revenue game.

---

# PART A — ENGLISH

## 1. Assumptions (all stated — nothing hidden)

1. **50 levels at launch**, 5 labs × 10: Kitchen Lab (L1–10) → Garage (L11–20) → Living Room (L21–30) → Bathroom (L31–40) → Rooftop Finale (L41–50). Zone completion = 200 coins each (same as Fix My Room — deliberate, comparable).
2. **~4 levels/day for an active player** (same planning assumption as Games 01–02, so the three economies stay comparable). Sensitivity: smash levels are shorter (~20–40s vs ~25–60s repair), so 5–6 levels/day is plausible — the ad-volume section models both.
3. **NO energy system in v1.** Argued, not assumed: (a) the viral loop *is* "one more smash + share the slow-mo" — an energy gate kills the exact impulse this game sells; (b) the natural limiter already exists — the throw budget per level (see §2); (c) energy adds save-state complexity that Pillowfort has already shown it invents around. Revisit only if Day-1 data shows sessions >6 min *and* D7 falling — energy as a cure for over-play, never as a launch gate.
4. **Coins buy cosmetics only** — tool skins + lab decor. Never: lab unlocks, stars, level skips, extra throws, slow-mo.
5. **Stars are never sold.** Stars are skill only (see §2 for thresholds).
6. **Average player = 2★ per level** for all headline totals (same convention as Fix My Room). Best case (all 3★) and worst case (all 1★) are shown wherever they change a decision.
7. **One throw can smash multiple objects** via physics chains. This is load-bearing: at high levels there are more objects (8) than throws (5), so chain smashes are *required*, not lucky.
8. **All conversion-rate figures are ILLUSTRATIVE, not verified** — no ZingPlay game has live IAP conversion data yet. Every revenue illustration is labelled as such.

## 2. Sources: the coin formula (exact numbers — Pillowfort must copy these, not invent them)

**Per-level formula — the ONLY three in-level coin sources:**
- **Smashed object: +10 coins each.**
- **Win bonus: 20 + 5 × level number** (L1 = 25, L10 = 70, L25 = 145, L50 = 270).
- **Star bonus: 3★ +20 / 2★ +10 / 1★ +0.**

**Throws & stars (the mechanic the formula sits on):**
- Throw budget: L1–10 = 3 throws, L11–25 = 4 throws, L26–50 = 5 throws.
- Objects per level: L1–5 = 3, L6–15 = 4, L16–25 = 5, L26–35 = 6, L36–45 = 7, L46–50 = 8.
- Win = smash all objects before throws run out. Fail = throws run out first (fail state EXISTS in this game — unlike Fix My Room — which is what makes Continue-After-Fail a real placement, §6).
- **3★** = win with ≥1 throw unused. **2★** = win on the last throw. **1★** = win after a Continue (ad or 100 coins). No timer is involved in stars.

**Per-level table (spot values — QA must reproduce exactly these):**

| Level | Objects | Object coins (×10) | Win bonus | Base (no star) | 1★ | 2★ | 3★ |
|---|---|---|---|---|---|---|---|
| L1 | 3 | 30 | 25 | **55** | 55 | 65 | 75 |
| L2 | 3 | 30 | 30 | **60** | 60 | 70 | 80 |
| L3 | 3 | 30 | 35 | **65** | 65 | 75 | 85 |
| L5 | 3 | 30 | 45 | **75** | 75 | 85 | 95 |
| L10 | 4 | 40 | 70 | **110** | 110 | 120 | 130 |
| L15 | 4 | 40 | 95 | **135** | 135 | 145 | 155 |
| L20 | 5 | 50 | 120 | **170** | 170 | 180 | 190 |
| L25 | 5 | 50 | 145 | **195** | 195 | 205 | 215 |
| L30 | 6 | 60 | 170 | **230** | 230 | 240 | 250 |
| L40 | 7 | 70 | 220 | **290** | 290 | 300 | 310 |
| L50 | 8 | 80 | 270 | **350** | 350 | 360 | 370 |

**Level earnings 1–50, step by step:**
- Objects: L1–5: 5 × 3 = 15; L6–15: 10 × 4 = 40; L16–25: 10 × 5 = 50; L26–35: 10 × 6 = 60; L36–45: 10 × 7 = 70; L46–50: 5 × 8 = 40. Total objects = 15 + 40 + 50 + 60 + 70 + 40 = **275 objects**. Object coins = 275 × 10 = **2,750**.
- Win bonuses: Σ(20 + 5L) for L = 1 to 50 = (20 × 50) + 5 × ΣL = 1,000 + 5 × 1,275 = 1,000 + 6,375 = **7,375**. (Σ1..50 = 50 × 51 / 2 = 1,275 — verified.)
- Star bonuses at average 2★: 50 × 10 = **500**. (Ceiling, all 3★: 1,000. Floor, all 1★: 0.)
- **Level earnings total = 2,750 + 7,375 + 500 = 10,625 coins. Average = 10,625 ÷ 50 = 212.5 coins/level.**

**Daily ladder (justified, not copied):** Day 1: 100, 2: 125, 3: 175, 4: 200, 5: 250, 6: 300, 7: 350 + Lab Crate. **Week total = 100 + 125 + 175 + 200 + 250 + 300 + 350 = 1,500 coins.**
- Why 1,500 and not Bus Rush's 1,900 or Fix My Room's 1,200: Bus Rush (1,900) is the loosest ladder — it finishes its own 11,200-coin collection almost for free, which is why Bus Rush's IAP has no reason to exist. Fix My Room (1,200) deliberately cut 700/week because a cozy game must not feel like a daily job. Smash Lab sits *between* them on purpose: the audience is arcade, sessions are short, daily return needs a stronger pull than a cozy game — but copying Bus Rush's 1,900 would cut the endgame gap by 800 over two weeks (2 × 400) and leave a ~925-coin gap, i.e. a free finish for any player who also watches ads. 1,500 is the midpoint with a reason, not a compromise without one.

**Chest — "Scrap Crate / جعبه قراضه", every 5 levels (L5, L10, …, L50 = 10 chests): +75 coins + 25% chance of 1 free tool skin** (cheapest unowned skin priced ≤600 only, never prestige). 10 chests = 750 coins + expected 2.5 free skins.
- Why +75, not +100: the daily ladder is already 300/week richer than Fix My Room's; raising the chest to 100 as well would add another 250 coins over 50 levels straight off the gap. +75 is the gap-protecting choice, same reasoning as Fix My Room §8.6.
- Why 25%, deliberately not 50%: at 50%, expected free skins = 10 × 50% = 5, worth roughly 1,500+ coins of sink destroyed (the five cheapest skins are 150 + 300 + 450 + 600 + 750 = 2,250; a player who hasn't bought them yet expects ~half of that value free). At 25% the expected sink destruction is ~2.5 skins worth ~450–900 coins (only ≤600 skins eligible, and the player buys the cheap ones first, so the remaining pool shrinks as they play). The gap survives at 25%; it does not survive at 50%.

**Zone completion bonus:** 200 coins × 5 labs = **1,000**.

## 3. Sinks: the collection, priced item by item

**Main collection — Tool Skins (15 paid items, 5 free).** The 5 free skins unlock by reaching levels (not by coins). The 15 paid skins:

| # | Price (coins) | # | Price (coins) | # | Price (coins) |
|---|---|---|---|---|---|
| 1 | 150 | 6 | 900 | 11 | 1,600 ★ |
| 2 | 300 | 7 | 1,050 | 12 | 1,700 ★ |
| 3 | 450 | 8 | 1,200 | 13 | 1,800 ★ |
| 4 | 600 | 9 | 1,350 | 14 | 1,900 ★ |
| 5 | 750 | 10 | 1,500 | 15 | 2,000 ★ |

**Collection total, step by step:** 150 + 300 = 450; + 450 = 900; + 600 = 1,500; + 750 = 2,250; + 900 = 3,150; + 1,050 = 4,200; + 1,200 = 5,400; + 1,350 = 6,750; + 1,500 = 8,250; + 1,600 = 9,850; + 1,700 = 11,550; + 1,800 = 13,350; + 1,900 = 15,250; + 2,000 = **17,250 coins.**
- **Prestige (level-gated, ★):** 1,600 unlocks at L25, 1,700 at L30, 1,800 at L35, 1,900 at L40, 2,000 "Diamond Hammer / چکش الماسی" at L40. Price alone is never enough — level is also required. (Fix My Room's fix for the same weakness: a rich early player must not buy ahead and run out of goals.)
- The ladder is deliberately *steeper at the top* than Fix My Room's (which topped at 1,800): the last 3 items (1,800 + 1,900 + 2,000 = **5,700 coins**) are the Week-3–4 tail, bigger than Fix My Room's 5,100 tail, because a smash player earns faster and would otherwise finish too early.

**Second sink — Lab Decor (8 items, cosmetic only, NOT counted in collection %):** 300 / 450 / 600 / 750 / 900 / 1,050 / 1,200 / 1,350. Sum: 300 + 450 = 750; + 600 = 1,350; + 750 = 2,100; + 900 = 3,000; + 1,050 = 4,050; + 1,200 = 5,250; + 1,350 = **6,600 coins.** Lab decor changes the lab background/props only. No gameplay effect, no star effect.

**Coin drain (the only one): Continue After Fail = 100 coins** (alternative: 1 rewarded ad). Estimate ~500 coins over 50 levels at 1 fail per 10 levels. **NOT in headline totals** (same treatment as Fix My Room) — it is a leak the player chooses, not income the model promises.

**Deliberately NOT sinks:** lab unlocks, stars, level skips, extra throws for coins (extra throw is rewarded-ad only, 1×/level — selling throws for coins would be pay-to-win and would trip the <4.0 rating kill line), slow-mo (never sold — it is the game's identity, not a product).

## 4. Key math — all recomputed, step by step

**4.1 First paid item (150 coins) — best case AND worst case:**
- Best case (3★ every level): L1 75 + L2 80 = **155 ≥ 150 → affordable after 2 levels.**
- Worst case (1★ only): L1 55 + L2 60 = 115 < 150; + L3 65 = **180 ≥ 150 → affordable after 3 levels.**
- The "first spendable reward" onboarding beat is therefore **Level 3**, not Level 2 (same corrected finding as Fix My Room — its Stage 1 had also said 2, and was wrong).

**4.2 Week 1 (Levels 1–20 + full 7-day streak):**
| Source | Coins |
|---|---|
| Levels 1–20 (objects 80 × 10 = 800; win Σ(20+5L) L1–20 = 400 + 5×210 = 1,450; stars avg 2★ = 200) | 2,450 |
| Daily ladder (7 days) | 1,500 |
| Chests (4 × 75) | 300 |
| Day-7 Lab Crate | 75 |
| Zone bonuses (2 zones × 200) | 400 |
| **Week-1 total** | **4,725** |
- First 7 paid skins cost 150 + 300 + 450 + 600 + 750 + 900 + 1,050 = **4,200** → remainder **525 coins**. **Result: the player owns 7 of 15 paid skins (47%) in Week 1, with 525 left.** Generous, not finished — and slightly more generous than Fix My Room (7/15 with 75 left), which is correct: smash levels are faster, so Week-1 progress *should* feel faster.

**4.3 Grand free total (50 levels + 14 days) and the gap:**
| Source | Coins |
|---|---|
| 50 levels (avg 2★) | 10,625 |
| Daily ladder (14 days = 2 × 1,500) | 3,000 |
| Chests (10 × 75) | 750 |
| Day-7 crates (2 × 75) | 150 |
| Zone bonuses (5 × 200) | 1,000 |
| **Grand free total** | **15,525** |
| Paid collection | 17,250 |
| **Gap** | **1,725** |
- The gap is **inside the healthy band (500–3,000)** — no rebalance needed. It is deliberately *larger* than Fix My Room's corrected 1,075: this game's audience is younger and more ad-tolerant, so a bigger ad-closable gap is the right shape (see §4.4).
- **Honest caveat — the gap is a ceiling, not a floor:** chests give an expected 2.5 free skins (≤600 only), worth ~450–900 coins of sink depending on which cheap skins remain unowned. The effective gap for a typical player is therefore **~825–1,275 coins**, and 1,725 is the worst case (zero chest luck). Pack pricing is set against the ceiling so a lucky player never feels forced to pay.

**4.4 Exactly how the gap closes:**
- Average level earns 212.5 coins, so one Double-Coins rewarded ad on an average level is worth ~212.5 extra coins. **1,725 ÷ 212.5 ≈ 8.1 → ~8 rewarded Double-Coins ads close the gap.** (Early levels are worth less — ~55–110 — so a player closing the gap in Week 1 needs ~10–12 ads; a player closing it at L40+ needs ~6.)
- **Or 1 Medium coin pack (3,500)** closes it with 1,775 coins to spare.
- **Or Small pack (800) + ~5 ads:** 1,725 − 800 = 925; 925 ÷ 212.5 ≈ 4.4 → ~5 ads.
- A free player who never watches ads and never pays finishes at ~Level 55–60 equivalent — i.e. in the first lab drop, not in the launch content. That is the intended pressure: small, closable, never a wall.

## 5. IAP — Iran

**Remove Ads: 29,000 Toman (launch price). The case — my own, not Fix My Room's:**
- Fix My Room chose 29,000 because a cozy audience finds ads *less* painful (low willingness to pay). That argument does **NOT** transfer to Smash Lab — and I do not pretend it does. The smash case for 29,000 is different: (a) **the audience is the youngest and most price-sensitive of the three games** (Amir, 23, viral hunter — Bazaar IAP friction hits this segment hardest); (b) **ZingPlay price consistency** — two games at 29,000 and one at 49,000 looks arbitrary to a player who owns all three; (c) the conversion arithmetic below.
- **The counter-case, stated honestly:** smash sessions are 30-second dopamine loops, so an interstitial between levels interrupts *more* painfully than in a 60-second cozy repair — which argues willingness to pay is *higher* here, and 49,000 is defensible. I am not ignoring that; I am betting against it for launch because audience age + Bazaar friction outweigh loop-interruption in Iran.
- **Illustrative conversion math (ILLUSTRATIVE, not verified):** at 10,000 installs — 49,000 × 1% = 4,900,000 Toman; 29,000 × 2% = 5,800,000 Toman; 29,000 × 1.5% = 4,350,000 Toman. **Break-even: 29,000 wins only if conversion at 29,000 is >1.69× conversion at 49,000** (49,000 ÷ 29,000 = 1.69). If the true lift is only 1.5×, 49,000 wins. Launch at 29,000; **test 49,000 only if conversion at 29,000 exceeds 3%.**

**Coin packs (amount AND price — both must appear in the spec text; Pillowfort invents amounts from prices alone):**
| Pack | Coins | Price (Toman) | Toman/coin |
|---|---|---|---|
| Small | **800** | 19,000 | 23.75 |
| Medium | **3,500** | 49,000 | 14.0 |
| Large | **8,000** | 89,000 | 11.125 |
- Same three packs as Fix My Room (800 / 3,500 / 8,000 at 19,000 / 49,000 / 89,000) — deliberate storefront consistency across ZingPlay, and deliberate gap design: **Small (800) is BELOW the 1,725 gap on purpose** — the smallest pack never fully closes the gap, so the player needs ~5 ads or upgrades to Medium. That is the intended purchase ladder, not a pricing error.
- Toman/coin check: 19,000 ÷ 800 = 23.75; 49,000 ÷ 3,500 = 14.0; 89,000 ÷ 8,000 = 11.125.

**HERO — Golden Slipper Pack / پک دمپایی طلایی: 69,000 Toman.** Contents: 3 exclusive gold tool skins **NOT buyable with coins** (Golden Slipper / دمپایی طلایی, Golden Frying Pan / ماهیتابه طلایی, Golden Broom / جاروی طلایی) + 1,000 coins. **Priced ABOVE Remove Ads on purpose** (69,000 vs 29,000), same rule as Fix My Room's Heritage Pack — the hero must be the identity purchase, or players buy it first and never return to the shop.
- Why the slipper: it is the most Iranian, most shareable object in the game. Every Iranian recognises the slipper (دمپایی مامان) — it is funny, it is identity, it is the screenshot. Fix My Room's hero sold *heritage*; Smash Lab's hero sells *the joke every Iranian already knows*. It must never include a coin-earning boost, a throw, or a star — cosmetic only, or it trips the pay-to-win line.

**Global ($ prices):** Remove Ads **$1.99** | Small **$0.99** | Medium **$2.99** | Large **$4.99** | Golden Slipper Pack (hero) **$3.99**. (Same ladder as Fix My Room — consistency again.)

## 6. Ads

**Rewarded — 6 placements, each hard-capped:**
| Placement | Where | Cap |
|---|---|---|
| **Slow-Mo Replay + Share** — watch to replay your best smash in slow-mo and share the clip/card | Win screen, on your best smash | **1×/level** |
| Double Coins | Win screen | **1×/level** |
| Extra Throw (+1 throw mid-level) | Inside level, when throws run out | **1×/level** |
| Continue After Fail | Fail screen | **1×/level** |
| Open Crate Early | Crate popup | **1×/day** |
| Daily Lab Bonus 2× | Daily job | **1×/day** |
- **Strongest rewarded moment for THIS game: Slow-Mo Replay + Share — not Double Coins.** Double Coins is generic (every game has it). Slow-Mo Replay is the game's signature: it is emotional (it is *your* best smash), social (the share is the point — shareable levels are the roadmap's stated twist), and it monetises the exact second the player is proudest. The button copy writes itself: "Watch to replay it in slow-mo + share it." Double Coins is the reliable second.
- **Absolute bans:** rewarded never gives a skin directly, a star, a level skip, a lab unlock, or a full lab. Extra Throw is ad-only, never coins.
- **Leak guard (same as Fix My Room):** dashboard alert if average rewarded ads per DAU exceeds **3/day** — above that, players are watching ads *for* coins and coin-pack IAP is dead. Note the leak is *designed* (8 ads ≈ the gap) but must stay bounded.

**Interstitial: mirror Bus Rush exactly** — only after every 3rd level (3, 6, 9, …), **never mid-smash**, **never on the fail screen**, **none before Level 3**, never stacked with a rewarded ad in the same level.
- **Volume estimate:** at ~4 levels/day ≈ **1.3 interstitials + ~2 rewarded = ~3.3 impressions / DAU / day** (same headline as Fix My Room, same assumption). **Sensitivity:** smash levels are shorter, so if the real pace is 5–6 levels/day, that becomes ~1.7–2.0 interstitials + ~2.5–3 rewarded ≈ **4.2–5.0 impressions / DAU / day**. This is the one place Smash Lab beats Fix My Room on ad volume — shorter levels, more levels, more impressions per minute played. The 3.3 figure is the conservative planning number; 4–5 is the upside if pace holds.

## 7. Retention

| Mechanic | Rule for Smash Lab |
|---|---|
| Daily ladder | §2 amounts (1,500/week). **Miss = PAUSE, not reset — my position.** Fix My Room's locked GDD also chose pause, and I agree for a smash-specific reason on top of the cozy one: this audience is viral-casual (Amir finds the game on Instagram, plays in bursts) — punishing a missed day churns exactly the player the share loop needs. The retention driver here is the Day-7 crate + the next tool, not streak fear. The reset hook that Fix My Room's monetization senior argued for trades a small Day-7 uplift for a larger Day-2 churn in this audience; I would not take that trade in Week 3. |
| Chest cadence | Every 5 levels, 25% skin chance — deliberately not 50% (§2 math: 50% destroys ~1,500+ coins of sink). |
| Collection pressure | Last 3 skins = 5,700 coins (Week-3–4 tail) + level-gated prestige (§3). The tail is *bigger* than Fix My Room's 5,100 because the player earns faster. |
| Daily Smash Job | 1 bonus level/day, **2× coins**, gone if missed (does not roll over). **Excluded from headline totals** — it is upside, not promised income. |
| Shop rotation | 1 item at **50% off for 24h**, rotating. Guarantee: the 3 most expensive skins appear ≥1×/week. **Honest leak note:** rotation is a deliberate, bounded leak — a typical player uses it for 1–2 mid items, saving ~300–600 coins, which the 1,725 ceiling absorbs. **Dashboard alert: if >40% of purchases happen at discount, players are waiting, not buying — the gap is fictional and prices must be revisited.** |
| Next-area teaser | Next lab visible but locked (tease, don't gate) **plus next-tool silhouette** ("Coming at Level 11: the Broom!") — the tool teaser is Smash Lab's version of Fix My Room's room teaser, and it is stronger, because a new tool changes *how* you play, not just where. |
| Shareable levels | Every level's best smash produces a shareable slow-mo card/clip. This is the retention driver Bus Rush and Fix My Room both lack in video form (Fix My Room has a static Before/After card; Smash Lab has motion). The share loop is the D1→D7 bridge: a player who shares Day 1 comes back Day 2 to beat their own clip. |

**One correction vs Fix My Room, flagged for Stage 2:** Fix My Room's GDD lists a "Daily Special — 1 decor item for a fixed 100 coins" with **no gap adjustment**. If a 1,500-coin item can be bought for 100 coins, the 1,075 gap is fiction. Smash Lab does **NOT** copy this: there is no fixed-100 special here — only the 50%-off rotation with the leak guard above. Recommend the same fix be applied to Fix My Room's GDD (price the special as "cheapest unowned ≤300 for 100" or drop it).

## 8. vs Bus Rush and vs Fix My Room — honestly

| Dimension | vs Bus Rush | vs Fix My Room |
|---|---|---|
| Level earnings (50 levels) | Bus Rush ~22,000+ (loose — finishes its 11,200 collection for free). Smash 10,625 is *tighter and better designed*. | Near-identical (10,625 vs 10,375) — deliberate; the three games should feel equally generous per level. |
| Daily ladder | 1,500 vs 1,900 — tighter, better. Bus Rush's ladder is the loosest in the portfolio. | 1,500 vs 1,200 — richer, justified by arcade pace (§2). |
| Gap | Bus Rush has effectively *no* gap (collection finishes free) — no IAP reason. Smash 1,725 is a real, closable gap. | 1,725 vs 1,075 — bigger, because this audience tolerates ads better and pays less; the gap is closed by ads, not by wallet. |
| Strongest rewarded moment | Bus Rush: extra life / 2× coins (generic). Smash: **Slow-Mo Replay + Share — the best in the portfolio.** | Fix My Room: Double Coins on the Before/After reveal (strong, emotional). Smash's slow-mo beats it: motion + pride + share in one placement. |
| Viral loop | Bus Rush: none. | Fix My Room: static Before/After card. Smash: **shareable slow-mo clip — the only true video viral loop in the portfolio.** |
| Fail-state monetization | Bus Rush has lives (extra-life rewarded). Smash has throws (Continue + Extra Throw) — comparable. | Fix My Room has NO fail state, so no Continue placement at all. Smash is stronger here. |
| Collection emotion | Buses are collectible but impersonal. Tool skins are funnier but also less *personal* than a home. | **Weaker:** decorating *your home* is more emotional than owning a golden slipper. The slipper is funnier; the home is stickier. Expect lower skin attachment and lower IAP conversion than Fix My Room. |
| Audience & IAP conversion | Bus Rush skews older/female (Sara) — more willing to pay. Smash skews youngest — least willing to pay. | Fix My Room's cozy audience will pay for identity (Heritage Pack). Smash's audience will watch ads instead. **Lowest IAP conversion of the three — plan for it, don't fight it.** |
| Session driver | Bus Rush has no energy either, but lives create return tension. Smash has throw-budget tension per level, no between-session driver. | Same weakness as Fix My Room (no energy, no lives) — mitigated by daily job + ladder + tool teasers, not solved. |
| Novelty decay | Sorting stays fresh via colour/speed. Smashing decays *fastest* of the three — destruction is a thinner loop than repair+reveal. | **Weakest long-term loop in the portfolio.** The 2-week drop cadence is not optional polish here; it is the retention plan. |

## 9. The structural risk: no repeat sink — worse here than in Fix My Room

**State it plainly:** once the 15 skins (17,250) + 8 decor items (6,600) are bought, coins have nowhere to go. The collection is a one-time purchase with no repeat sink — the same structural flaw Fix My Room carries. **It is worse in Smash Lab for one reason: speed.** At 4 levels/day, 50 levels take ~12.5 days in both games — but smash levels are shorter, so a committed player at 6–8 levels/day finishes the launch collection in **~7 days**, a full week faster than Fix My Room's committed player. The revenue cliff arrives sooner.
- **Mitigation (the only real one): a new lab + tool drop every 2 weeks after launch** — each drop = 10 new levels + 1 new weird tool (free, level-unlocked) + 3 new paid skins + 2 new decor items. A drop is ~2 days of work if the pipeline holds (same tool/skin template, new numbers only). This must be a **signed content commitment before launch, not a marketing promise** — same rule Fix My Room set, more urgent here.
- **What happens without it:** coins pile up with nothing to buy → Double Coins becomes worthless (nothing to spend on) → rewarded views collapse → revenue falls to interstitial-only (~1.3/day/DAU) within a month → the game becomes a 3-week earner and Bus Rush remains the portfolio's earner. There is no pricing fix for this; only content fixes it.
- **Secondary mitigation:** the Golden Slipper Pack survives collection completion (it is NOT buyable with coins), so the hero remains sellable after the coin economy ends — the same role Fix My Room's Heritage Pack plays.

## 10. Verdict

**Can it make money in Iran in Week 3? Yes — but less from IAP than either predecessor, and almost entirely from ads. Honest split: 88–92% ads / 8–12% IAP in Week 3** (Fix My Room: 85–90 / 10–15; Bus Rush target: 70 / 30). The split is more ad-heavy for two stated reasons: the audience is the youngest/least likely to pay, and the strongest monetization moment in the game (Slow-Mo Replay) is an *ad*, not a purchase.
- **Threshold, stated before launch so nobody is surprised:** without **10,000+ installs and D1 >40%**, Week-3 revenue in Iran is **small regardless of pricing** — same rule as Fix My Room §8.11. The economy converts retained players well (~3.3 ad impressions/DAU/day, upside 4–5; a 1,725 gap closable by ~8 ads or 1 Medium pack); it does not *create* retained players. That is the retention, level-quality and drop-cadence job.
- **The one structural advantage Week 3 has over Week 2:** cross-promotion. Bus Rush + Fix My Room's installed base is a free acquisition channel no pricing decision can replace — a "Play Smash Lab" card in both games' menus at launch is worth more than any price change in this document.
- **Ship this economy if and only if:** Remove Ads launches at 29,000 (test 49,000 only above 3% conversion), Double Coins + Slow-Mo Replay are capped at 1×/level, the 2-week lab/tool drop is signed, and the Pillowfort guard sentence (§11) is pasted verbatim into the GDD. Otherwise this is a 3-week revenue game with Bus Rush remaining the earner.

## 11. Pillowfort guard — MUST be pasted verbatim into the Stage 2 GDD

> **COIN SOURCES — COMPLETE AND CLOSED LIST. The ONLY ways to earn coins are: (1) +10 coins per smashed object; (2) win bonus 20 + 5 × level number; (3) star bonus 3★ +20 / 2★ +10 / 1★ +0; (4) daily ladder 100 / 125 / 175 / 200 / 250 / 300 / 350 (+ Lab Crate +75 on Day 7); (5) Scrap Crate +75 coins every 5 levels; (6) zone-completion bonus +200 coins per lab. There is NO combo system, NO streak bonus, NO smash multiplier, NO chain-reaction bonus, NO other coin source. If a build shows coins from any other source, it is a DEFECT, not a feature.**

**Pillowfort-fragile numbers — the QA audit MUST verify each of these against the live build (Pillowfort invented every one of these categories in Games 01–02):**
1. Coin-pack amounts: **800 / 3,500 / 8,000** (Pillowfort invented 500/1,500/4,000 for Fix My Room) — amounts AND Toman prices must both appear in spec text.
2. Win-bonus formula **20 + 5 × level** (Bus Rush's invented combo paid +10/+20/+30… and broke the coin math — the win screen showed +380 while far fewer coins were added).
3. Per-object **+10** (not per-throw, not per-chain).
4. Star bonus **+20 / +10 / +0**.
5. Daily ladder amounts **100 / 125 / 175 / 200 / 250 / 300 / 350**.
6. Chest **+75 coins and 25%** skin chance (never 50%, never a prestige skin).
7. Zone bonus **+200**.
8. Hero pack contents (**3 gold skins + 1,000 coins**) and price **69,000**.
9. Remove Ads **29,000**.
10. Interstitial cadence (every 3rd level, none before Level 3) and rewarded caps (1×/level, 1×/day).
11. The closed coin-source list itself (§11 box) — any coin source not on the list is a defect.

## 12. Open questions for Stage 2 / the coordinator (not decisions — flags)

1. **Throw budget vs object count at L46–50 (8 objects, 5 throws):** chain smashes are *required*. If playtesting shows chains are too luck-dependent, the fix is +1 throw (6), not more coins — but that changes the 3★ rate and the star-bonus total, so the economy must be recomputed if throws change.
2. **Daily Smash Job 2× coins is excluded from headline totals.** If Stage 2 makes the job a *replayable* level rather than a fixed bonus level, its expected value (~212 × 2 = ~425/day) must be added to the model and the gap re-opened.
3. **Fix My Room Daily Special leak (§7):** recommend the same fix there — do not let two games ship the same unmodelled leak.
4. **Remove Ads 29,000 vs 49,000 is a bet, not a fact** (§5 break-even 1.69×). The coordinator should record the test trigger (3% conversion → test 49,000) in the GDD so it is not re-argued from memory.

---

# PART B — PERSIAN TRANSLATION / ترجمه فارسی (same content / همان محتوا)

## ۱. فرض‌ها (همه stated — هیچ چیز پنهان نیست)

۱. **۵۰ مرحله در لانچ**، ۵ آزمایشگاه × ۱۰ مرحله: آشپزخونه (۱–۱۰) ← گاراژ (۱۱–۲۰) ← اتاق نشیمن (۲۱–۳۰) ← حمام (۳۱–۴۰) ← بام نهایی (۴۱–۵۰). تکمیل هر آزمایشگاه = ۲۰۰ سکه (مثل Fix My Room — عمدی و قابل‌مقایسه).
۲. **حدود ۴ مرحله در روز برای بازیکن فعال** (همان فرض بازی‌های ۰۱ و ۰۲ تا سه اقتصاد قابل‌مقایسه بمانند). حساسیت: مرحله‌های خرابکاری کوتاه‌ترند (~۲۰–۴۰ ثانیه در برابر ~۲۵–۶۰ ثانیه تعمیر)، پس ۵–۶ مرحله در روز محتمل است — بخش تبلیغات هر دو حالت را مدل می‌کند.
۳. **بدون سیستم انرژی در نسخه ۱.** استدلال‌شده، نه فرض‌شده: (الف) حلقه وایرال دقیقاً «یه خرابکاری دیگه + اشتراک اسلوموشن» است — قفل انرژی همان انگیزه‌ای را می‌کشد که بازی می‌فروشد؛ (ب) محدودکننده طبیعی از قبل هست — بودجه پرتاب در هر مرحله (بخش ۲)؛ (ج) انرژی پیچیدگی ذخیره‌سازی اضافه می‌کند که Pillowfort قبلاً نشان داده دورش اختراع می‌کند. فقط اگر داده روز اول نشان داد سشن‌ها بالای ۶ دقیقه‌اند *و* D7 دارد می‌افتد، بازبینی می‌شود — انرژی درمان بازیِ بیش‌ازحد است، نه قفل لانچ.
۴. **سکه فقط ظاهر می‌خرد** — اسکین ابزار + دکور آزمایشگاه. هرگز: باز کردن آزمایشگاه، ستاره، رد کردن مرحله، پرتاب اضافه، اسلوموشن.
۵. **ستاره هرگز فروخته نمی‌شود.** ستاره فقط مهارت است (آستانه‌ها در بخش ۲).
۶. **بازیکن میانگین = ۲ ستاره در هر مرحله** برای همه جمع‌های اصلی (همان قرارداد Fix My Room). بهترین حالت (همه ۳ ستاره) و بدترین حالت (همه ۱ ستاره) هر جا که تصمیم را عوض می‌کند نشان داده شده است.
۷. **یک پرتاب می‌تواند چند شیء را بشکند** با زنجیره فیزیک. این فرض باربر است: در مرحله‌های بالا شیءها (۸) از پرتاب‌ها (۵) بیشترند، پس خرابکاری زنجیره‌ای *لازم* است، نه شانس.
۸. **همه اعداد نرخ تبدیل، تصویری و تاییدنشده‌اند** — هنوز هیچ بازی ZingPlay داده زنده تبدیل IAP ندارد. هر تصویر درآمدی با همین برچسب آمده است.

## ۲. منابع: فرمول سکه (اعداد دقیق — Pillowfort باید همین‌ها را کپی کند، نه اینکه اختراع کند)

**فرمول هر مرحله — تنها سه منبع سکه داخل مرحله:**
- **شیء خراب‌شده: +۱۰ سکه برای هر شیء.**
- **پاداش برد: ۲۰ + ۵ × شماره مرحله** (مرحله ۱ = ۲۵، ۱۰ = ۷۰، ۲۵ = ۱۴۵، ۵۰ = ۲۷۰).
- **پاداش ستاره: ۳ ستاره +۲۰ / ۲ ستاره +۱۰ / ۱ ستاره +۰.**

**پرتاب‌ها و ستاره‌ها (مکانیکی که فرمول رویش سوار است):**
- بودجه پرتاب: مرحله ۱–۱۰ = ۳ پرتاب، ۱۱–۲۵ = ۴ پرتاب، ۲۶–۵۰ = ۵ پرتاب.
- شیء در هر مرحله: ۱–۵ = ۳، ۶–۱۵ = ۴، ۱۶–۲۵ = ۵، ۲۶–۳۵ = ۶، ۳۶–۴۵ = ۷، ۴۶–۵۰ = ۸.
- برد = خراب کردن همه شیءها پیش از تمام‌شدن پرتاب‌ها. باخت = تمام‌شدن پرتاب‌ها قبل از آن (حالت باخت در این بازی *وجود دارد* — برخلاف Fix My Room — و همین است که «ادامه بعد از باخت» را به یک جای تبلیغ واقعی تبدیل می‌کند، بخش ۶).
- **۳ ستاره** = برد با حداقل ۱ پرتاب باقی‌مانده. **۲ ستاره** = برد با آخرین پرتاب. **۱ ستاره** = برد بعد از یک ادامه (تبلیغ یا ۱۰۰ سکه). تایمر در ستاره دخالتی ندارد.

**جدول هر مرحله (مقادیر نمونه — QA باید دقیقاً همین‌ها را بازتولید کند):**

| مرحله | شیء | سکه شیء (×۱۰) | پاداش برد | پایه (بدون ستاره) | ۱★ | ۲★ | ۳★ |
|---|---|---|---|---|---|---|---|
| ۱ | ۳ | ۳۰ | ۲۵ | **۵۵** | ۵۵ | ۶۵ | ۷۵ |
| ۲ | ۳ | ۳۰ | ۳۰ | **۶۰** | ۶۰ | ۷۰ | ۸۰ |
| ۳ | ۳ | ۳۰ | ۳۵ | **۶۵** | ۶۵ | ۷۵ | ۸۵ |
| ۵ | ۳ | ۳۰ | ۴۵ | **۷۵** | ۷۵ | ۸۵ | ۹۵ |
| ۱۰ | ۴ | ۴۰ | ۷۰ | **۱۱۰** | ۱۱۰ | ۱۲۰ | ۱۳۰ |
| ۱۵ | ۴ | ۴۰ | ۹۵ | **۱۳۵** | ۱۳۵ | ۱۴۵ | ۱۵۵ |
| ۲۰ | ۵ | ۵۰ | ۱۲۰ | **۱۷۰** | ۱۷۰ | ۱۸۰ | ۱۹۰ |
| ۲۵ | ۵ | ۵۰ | ۱۴۵ | **۱۹۵** | ۱۹۵ | ۲۰۵ | ۲۱۵ |
| ۳۰ | ۶ | ۶۰ | ۱۷۰ | **۲۳۰** | ۲۳۰ | ۲۴۰ | ۲۵۰ |
| ۴۰ | ۷ | ۷۰ | ۲۲۰ | **۲۹۰** | ۲۹۰ | ۳۰۰ | ۳۱۰ |
| ۵۰ | ۸ | ۸۰ | ۲۷۰ | **۳۵۰** | ۳۵۰ | ۳۶۰ | ۳۷۰ |

**درآمد مرحله‌های ۱–۵۰، قدم‌به‌قدم:**
- شیءها: ۱–۵: ۵ × ۳ = ۱۵؛ ۶–۱۵: ۱۰ × ۴ = ۴۰؛ ۱۶–۲۵: ۱۰ × ۵ = ۵۰؛ ۲۶–۳۵: ۱۰ × ۶ = ۶۰؛ ۳۶–۴۵: ۱۰ × ۷ = ۷۰؛ ۴۶–۵۰: ۵ × ۸ = ۴۰. جمع شیءها = ۱۵ + ۴۰ + ۵۰ + ۶۰ + ۷۰ + ۴۰ = **۲۷۵ شیء**. سکه شیء = ۲۷۵ × ۱۰ = **۲٬۷۵۰**.
- پاداش‌های برد: Σ(۲۰ + ۵L) برای L=۱ تا ۵۰ = (۲۰ × ۵۰) + ۵ × ΣL = ۱٬۰۰۰ + ۵ × ۱٬۲۷۵ = ۱٬۰۰۰ + ۶٬۳۷۵ = **۷٬۳۷۵**. (Σ۱ تا ۵۰ = ۵۰ × ۵۱ ÷ ۲ = ۱٬۲۷۵ — تاییدشده.)
- پاداش ستاره با میانگین ۲ ستاره: ۵۰ × ۱۰ = **۵۰۰**. (سقف، همه ۳ ستاره: ۱٬۰۰۰. کف، همه ۱ ستاره: ۰.)
- **جمع درآمد مرحله‌ها = ۲٬۷۵۰ + ۷٬۳۷۵ + ۵۰۰ = ۱۰٬۶۲۵ سکه. میانگین = ۱۰٬۶۲۵ ÷ ۵۰ = ۲۱۲٫۵ سکه در هر مرحله.**

**نردبان روزانه (توجیه‌شده، نه کپی‌شده):** روز ۱: ۱۰۰، ۲: ۱۲۵، ۳: ۱۷۵، ۴: ۲۰۰، ۵: ۲۵۰، ۶: ۳۰۰، ۷: ۳۵۰ + صندوق آزمایشگاه. **جمع هفته = ۱۰۰ + ۱۲۵ + ۱۷۵ + ۲۰۰ + ۲۵۰ + ۳۰۰ + ۳۵۰ = ۱٬۵۰۰ سکه.**
- چرا ۱٬۵۰۰ و نه ۱٬۹۰۰ Bus Rush یا ۱٬۲۰۰ Fix My Room: Bus Rush (۱٬۹۰۰) شل‌ترین نردبان است — کلکسیون ۱۱٬۲۰۰ سکه‌ای خودش را تقریباً مجانی تمام می‌کند، و به همین دلیل IAP آن دلیلی برای وجود ندارد. Fix My Room (۱٬۲۰۰) عمداً ۷۰۰ در هفته کم کرد چون بازی آرام نباید حس «کار روزانه» بدهد. Smash Lab عمداً *بین* آن دو می‌ایستد: مخاطب آرکید است، سشن‌ها کوتاه‌اند، برگشت روزانه کشش قوی‌تری از بازی آرام می‌خواهد — اما کپی ۱٬۹۰۰ Bus Rush شکاف پایان بازی را در دو هفته ۸۰۰ تا کم می‌کرد (۲ × ۴۰۰) و شکافی حدود ۹۲۵ سکه‌ای می‌گذاشت، یعنی تمام‌شدن مجانی برای هر بازیکنی که تبلیغ هم می‌بیند. ۱٬۵۰۰ نقطه میانیِ دلیل‌دار است، نه سازش بی‌دلیل.

**صندوق — «جعبه قراضه»، هر ۵ مرحله (۵، ۱۰، …، ۵۰ = ۱۰ صندوق): +۷۵ سکه + ۲۵٪ شانس ۱ اسکین ابزار رایگان** (فقط ارزان‌ترین اسکینِ هنوزنخریده با قیمت ≤۶۰۰، هرگز پرستیژ). ۱۰ صندوق = ۷۵۰ سکه + انتظار ۲٫۵ اسکین رایگان.
- چرا +۷۵ و نه +۱۰۰: نردبان روزانه از قبل ۳۰۰ در هفته از Fix My Room غنی‌تر است؛ بالا بردن صندوق به ۱۰۰ هم ۲۵۰ سکه دیگر مستقیم از شکاف کم می‌کرد. +۷۵ انتخابِ حافظ شکاف است، همان استدلال Fix My Room بخش ۸٫۶.
- چرا ۲۵٪ و عمداً نه ۵۰٪: در ۵۰٪، اسکین‌های رایگان موردانتظار = ۱۰ × ۵۰٪ = ۵، به ارزش حدود ۱٬۵۰۰+ سکه مخزن نابودشده (پنج اسکین ارزان‌قیمت ۱۵۰ + ۳۰۰ + ۴۵۰ + ۶۰۰ + ۷۵۰ = ۲٬۲۵۰؛ بازیکنی که هنوز آن‌ها را نخریده حدود نصف این ارزش را مجانی می‌گیرد). در ۲۵٪ نابودی موردانتظار مخزن حدود ۲٫۵ اسکین به ارزش ~۴۵۰–۹۰۰ سکه است (فقط اسکین‌های ≤۶۰۰ واجدند و بازیکن ارزان‌ها را اول می‌خرد، پس مخزن باقی‌مانده با بازی کوچک می‌شود). شکاف در ۲۵٪ زنده می‌ماند؛ در ۵۰٪ نمی‌ماند.

**پاداش تکمیل آزمایشگاه:** ۲۰۰ سکه × ۵ آزمایشگاه = **۱٬۰۰۰**.

## ۳. مصرف: کلکسیون، قلم‌به‌قلم با قیمت

**کلکسیون اصلی — اسکین ابزار (۱۵ قلم پولی، ۵ رایگان).** ۵ اسکین رایگان با رسیدن به مرحله‌ها باز می‌شوند (نه با سکه). ۱۵ اسکین پولی:

| # | قیمت (سکه) | # | قیمت (سکه) | # | قیمت (سکه) |
|---|---|---|---|---|---|
| ۱ | ۱۵۰ | ۶ | ۹۰۰ | ۱۱ | ۱٬۶۰۰ ★ |
| ۲ | ۳۰۰ | ۷ | ۱٬۰۵۰ | ۱۲ | ۱٬۷۰۰ ★ |
| ۳ | ۴۵۰ | ۸ | ۱٬۲۰۰ | ۱۳ | ۱٬۸۰۰ ★ |
| ۴ | ۶۰۰ | ۹ | ۱٬۳۵۰ | ۱۴ | ۱٬۹۰۰ ★ |
| ۵ | ۷۵۰ | ۱۰ | ۱٬۵۰۰ | ۱۵ | ۲٬۰۰۰ ★ |

**جمع کلکسیون، قدم‌به‌قدم:** ۱۵۰ + ۳۰۰ = ۴۵۰؛ + ۴۵۰ = ۹۰۰؛ + ۶۰۰ = ۱٬۵۰۰؛ + ۷۵۰ = ۲٬۲۵۰؛ + ۹۰۰ = ۳٬۱۵۰؛ + ۱٬۰۵۰ = ۴٬۲۰۰؛ + ۱٬۲۰۰ = ۵٬۴۰۰؛ + ۱٬۳۵۰ = ۶٬۷۵۰؛ + ۱٬۵۰۰ = ۸٬۲۵۰؛ + ۱٬۶۰۰ = ۹٬۸۵۰؛ + ۱٬۷۰۰ = ۱۱٬۵۵۰؛ + ۱٬۸۰۰ = ۱۳٬۳۵۰؛ + ۱٬۹۰۰ = ۱۵٬۲۵۰؛ + ۲٬۰۰۰ = **۱۷٬۲۵۰ سکه.**
- **پرستیژ (قفل سطحی، ★):** ۱٬۶۰۰ در مرحله ۲۵، ۱٬۷۰۰ در ۳۰، ۱٬۸۰۰ در ۳۵، ۱٬۹۰۰ در ۴۰، ۲٬۰۰۰ «چکش الماسی» در ۴۰ باز می‌شود. قیمت به‌تنهایی کافی نیست — مرحله هم لازم است. (همان اصلاح Fix My Room برای همان ضعف: بازیکن پولدارِ اول بازی نباید جلوتر بخرد و بی‌هدف بماند.)
- نردبان عمداً در بالا *تندتر* از Fix My Room است (که سقفش ۱٬۸۰۰ بود): سه قلم آخر (۱٬۸۰۰ + ۱٬۹۰۰ + ۲٬۰۰۰ = **۵٬۷۰۰ سکه**) دُم هفته سوم و چهارم‌اند، بزرگ‌تر از دُم ۵٬۱۰۰ Fix My Room، چون بازیکن خرابکاری سریع‌تر درآمد دارد وگرنه زود تمام می‌کند.

**مصرف دوم — دکور آزمایشگاه (۸ قلم، فقط ظاهری، در درصد تکمیل حساب نمی‌شود):** ۳۰۰ / ۴۵۰ / ۶۰۰ / ۷۵۰ / ۹۰۰ / ۱٬۰۵۰ / ۱٬۲۰۰ / ۱٬۳۵۰. جمع: ۳۰۰ + ۴۵۰ = ۷۵۰؛ + ۶۰۰ = ۱٬۳۵۰؛ + ۷۵۰ = ۲٬۱۰۰؛ + ۹۰۰ = ۳٬۰۰۰؛ + ۱٬۰۵۰ = ۴٬۰۵۰؛ + ۱٬۲۰۰ = ۵٬۲۵۰؛ + ۱٬۳۵۰ = **۶٬۶۰۰ سکه.** دکور فقط پس‌زمینه/وسایل آزمایشگاه را عوض می‌کند. هیچ اثر گیم‌پلی و ستاره‌ای ندارد.

**تخلیه سکه (تنها یکی): ادامه بعد از باخت = ۱۰۰ سکه** (جایگزین: ۱ تبلیغ جایزه‌دار). برآورد ~۵۰۰ سکه در ۵۰ مرحله با ۱ باخت در هر ۱۰ مرحله. **در جمع‌های اصلی نیست** (همان برخورد Fix My Room) — نشتیِ انتخابی بازیکن است، نه درآمدی که مدل قول می‌دهد.

**به‌عمد مصرف نیستند:** باز کردن آزمایشگاه، ستاره، رد کردن مرحله، پرتاب اضافه با سکه (پرتاب اضافه فقط با تبلیغ جایزه‌دار است، ۱ بار در هر مرحله — فروش پرتاب با سکه Pay-to-Win است و خط کشتنِ امتیاز زیر ۴٫۰ را فعال می‌کند)، اسلوموشن (هرگز فروخته نمی‌شود — هویت بازی است، نه کالا).

## ۴. ریاضی کلیدی — همه بازمحاسبه‌شده، قدم‌به‌قدم

**۴٫۱ اولین قلم پولی (۱۵۰ سکه) — بهترین حالت و بدترین حالت:**
- بهترین حالت (هر مرحله ۳ ستاره): مرحله ۱: ۷۵ + مرحله ۲: ۸۰ = **۱۵۵ ≥ ۱۵۰ → قابل‌خرید بعد از ۲ مرحله.**
- بدترین حالت (فقط ۱ ستاره): مرحله ۱: ۵۵ + مرحله ۲: ۶۰ = ۱۱۵ < ۱۵۰؛ + مرحله ۳: ۶۵ = **۱۸۰ ≥ ۱۵۰ → قابل‌خرید بعد از ۳ مرحله.**
- پس نقطه «اولین پاداش خرج‌کردنی» در آنبوردینگ **مرحله ۳** است، نه مرحله ۲ (همان یافته اصلاح‌شده Fix My Room — مرحله ۱ آن هم گفته بود ۲ و اشتباه بود).

**۴٫۲ هفته اول (مرحله‌های ۱–۲۰ + نردبان کامل ۷ روزه):**
| منبع | سکه |
|---|---|
| مرحله‌های ۱–۲۰ (شیء ۸۰ × ۱۰ = ۸۰۰؛ برد Σ(۲۰+۵L) برای ۱–۲۰ = ۴۰۰ + ۵×۲۱۰ = ۱٬۴۵۰؛ ستاره میانگین ۲★ = ۲۰۰) | ۲٬۴۵۰ |
| نردبان روزانه (۷ روز) | ۱٬۵۰۰ |
| صندوق‌ها (۴ × ۷۵) | ۳۰۰ |
| صندوق روز ۷ | ۷۵ |
| پاداش آزمایشگاه (۲ آزمایشگاه × ۲۰۰) | ۴۰۰ |
| **جمع هفته اول** | **۴٬۷۲۵** |
- ۷ اسکین پولی اول: ۱۵۰ + ۳۰۰ + ۴۵۰ + ۶۰۰ + ۷۵۰ + ۹۰۰ + ۱٬۰۵۰ = **۴٬۲۰۰** → باقی‌مانده **۵۲۵ سکه**. **نتیجه: بازیکن در هفته اول ۷ از ۱۵ اسکین پولی (۴۷٪) را دارد و ۵۲۵ سکه باقی می‌ماند.** سخاوتمندانه، نه تمام‌شده — و کمی سخاوتمندانه‌تر از Fix My Room (۷ از ۱۵ با ۷۵ باقی‌مانده)، که درست است: مرحله‌های خرابکاری سریع‌ترند، پس پیشرفت هفته اول *باید* سریع‌تر حس شود.

**۴٫۳ جمع کل رایگان (۵۰ مرحله + ۱۴ روز) و شکاف:**
| منبع | سکه |
|---|---|
| ۵۰ مرحله (میانگین ۲★) | ۱۰٬۶۲۵ |
| نردبان روزانه (۱۴ روز = ۲ × ۱٬۵۰۰) | ۳٬۰۰۰ |
| صندوق‌ها (۱۰ × ۷۵) | ۷۵۰ |
| صندوق‌های روز ۷ (۲ × ۷۵) | ۱۵۰ |
| پاداش آزمایشگاه (۵ × ۲۰۰) | ۱٬۰۰۰ |
| **جمع کل رایگان** | **۱۵٬۵۲۵** |
| کلکسیون پولی | ۱۷٬۲۵۰ |
| **شکاف** | **۱٬۷۲۵** |
- شکاف **داخل باند سالم (۵۰۰–۳٬۰۰۰)** است — نیازی به بازتعادل نیست. عمداً *بزرگ‌تر* از ۱٬۰۷۵ اصلاح‌شده Fix My Room است: مخاطب این بازی جوان‌تر و تبلیغ‌پذیرتر است، پس شکاف بزرگ‌ترِ قابل‌بستن با تبلیغ شکل درست است (بخش ۴٫۴).
- **هشدار صادقانه — شکاف سقف است، نه کف:** صندوق‌ها انتظار ۲٫۵ اسکین رایگان (فقط ≤۶۰۰) می‌دهند، به ارزش ~۴۵۰–۹۰۰ سکه مخزن بسته به اینکه کدام اسکین‌های ارزان باقی مانده‌اند. پس شکاف واقعی برای بازیکن معمولی **حدود ۸۲۵ تا ۱٬۲۷۵ سکه** است و ۱٬۷۲۵ بدترین حالت (صفر شانس صندوق) است. قیمت بسته‌های سکه روی همین سقف تنظیم شده تا بازیکن خوش‌شانس هم احساس اجبار به خرید نکند.

**۴٫۴ شکاف دقیقاً چطور بسته می‌شود:**
- میانگین هر مرحله ۲۱۲٫۵ سکه درآمد دارد، پس یک تبلیغ Double Coins روی یک مرحله میانگین ~۲۱۲٫۵ سکه اضافه می‌دهد. **۱٬۷۲۵ ÷ ۲۱۲٫۵ ≈ ۸٫۱ → حدود ۸ تبلیغ جایزه‌دار Double Coins شکاف را می‌بندد.** (مرحله‌های اول کمتر می‌ارزند — ~۵۵–۱۱۰ — پس بازیکنی که شکاف را در هفته اول می‌بندد ~۱۰–۱۲ تبلیغ لازم دارد؛ بازیکنی که در مرحله ۴۰+ می‌بندد ~۶ تبلیغ.)
- **یا ۱ بسته سکه متوسط (۳٬۵۰۰)** که با ۱٬۷۷۵ سکه اضافه شکاف را می‌بندد.
- **یا بسته کوچک (۸۰۰) + حدود ۵ تبلیغ:** ۱٬۷۲۵ − ۸۰۰ = ۹۲۵؛ ۹۲۵ ÷ ۲۱۲٫۵ ≈ ۴٫۴ → ~۵ تبلیغ.
- بازیکن رایگانی که هرگز تبلیغ نمی‌بیند و هرگز نمی‌پردازد، در معادل ~مرحله ۵۵–۶۰ تمام می‌کند — یعنی در اولین دراپ آزمایشگاه، نه در محتوای لانچ. این همان فشار موردنظر است: کوچک، قابل‌بستن، هرگز دیوار.

## ۵. خریدهای درون‌برنامه‌ای — ایران

**حذف تبلیغات: ۲۹٬۰۰۰ تومان (قیمت لانچ). استدلال — استدلال خودم، نه Fix My Room:**
- Fix My Room ۲۹٬۰۰۰ را انتخاب کرد چون مخاطب آرام تبلیغ را *کمتر* آزاردهنده می‌داند (تمایل به پرداخت پایین). آن استدلال به Smash Lab **منتقل نمی‌شود** — و وانمود نمی‌کنم که می‌شود. استدلال خرابکاری برای ۲۹٬۰۰۰ فرق می‌کند: (الف) **مخاطب جوان‌ترین و حساس‌ترین به قیمت در میان سه بازی است** (امیر، ۲۳ ساله، شکارچی وایرال — اصطکاک IAP بازار این بخش را سخت‌ترین می‌زند)؛ (ب) **سازگاری قیمت ZingPlay** — دو بازی ۲۹٬۰۰۰ و یکی ۴۹٬۰۰۰ برای بازیکنی که هر سه را دارد دلبخواهی به نظر می‌رسد؛ (ج) حساب تبدیل زیر.
- **استدلال مخالف، صادقانه گفته‌شده:** سشن‌های خرابکاری حلقه‌های دوپامین ۳۰ ثانیه‌ای‌اند، پس تبلیغ بین مرحله‌ای *دردناک‌تر* از تعمیر ۶۰ ثانیه‌ای قطع می‌کند — که می‌گوید تمایل به پرداخت اینجاست *بالاتر* است و ۴۹٬۰۰۰ قابل‌دفاع است. این را نادیده نمی‌گیرم؛ برای لانچ علیه‌اش شرط می‌بندم چون سن مخاطب + اصطکاک بازار در ایران بر قطع‌شدن حلقه می‌چربد.
- **حساب تبدیل تصویری (تصویری، تاییدنشده):** با ۱۰٬۰۰۰ نصب — ۴۹٬۰۰۰ × ۱٪ = ۴٬۹۰۰٬۰۰۰ تومان؛ ۲۹٬۰۰۰ × ۲٪ = ۵٬۸۰۰٬۰۰۰ تومان؛ ۲۹٬۰۰۰ × ۱٫۵٪ = ۴٬۳۵۰٬۰۰۰ تومان. **نقطه سر‌به‌سر: ۲۹٬۰۰۰ فقط وقتی می‌برد که تبدیل در ۲۹٬۰۰۰ بیش از ۱٫۶۹ برابر تبدیل در ۴۹٬۰۰۰ باشد** (۴۹٬۰۰۰ ÷ ۲۹٬۰۰۰ = ۱٫۶۹). اگر جهش واقعی فقط ۱٫۵ برابر باشد، ۴۹٬۰۰۰ می‌برد. لانچ با ۲۹٬۰۰۰؛ **تست ۴۹٬۰۰۰ فقط اگر تبدیل در ۲۹٬۰۰۰ از ۳٪ گذشت.**

**بسته‌های سکه (مقدار و قیمت — هر دو باید در متن مشخصات باشند؛ Pillowfort فقط از روی قیمت مقدار اختراع می‌کند):**
| بسته | سکه | قیمت (تومان) | تومان/سکه |
|---|---|---|---|
| کوچک | **۸۰۰** | ۱۹٬۰۰۰ | ۲۳٫۷۵ |
| متوسط | **۳٬۵۰۰** | ۴۹٬۰۰۰ | ۱۴٫۰ |
| بزرگ | **۸٬۰۰۰** | ۸۹٬۰۰۰ | ۱۱٫۱۲۵ |
- همان سه بسته Fix My Room (۸۰۰ / ۳٬۵۰۰ / ۸٬۰۰۰ با ۱۹٬۰۰۰ / ۴۹٬۰۰۰ / ۸۹٬۰۰۰) — سازگاری عمدی ویترین در ZingPlay، و طراحی عمدی شکاف: **بسته کوچک (۸۰۰) به‌عمد زیر شکاف ۱٬۷۲۵ است** — کوچک‌ترین بسته هرگز شکاف را کامل نمی‌بندد، پس بازیکن یا ~۵ تبلیغ می‌بیند یا به متوسط ارتقا می‌دهد. این نردبان خریدِ آگاهانه است، نه اشتباه قیمت‌گذاری.
- بررسی تومان/سکه: ۱۹٬۰۰۰ ÷ ۸۰۰ = ۲۳٫۷۵؛ ۴۹٬۰۰۰ ÷ ۳٬۵۰۰ = ۱۴٫۰؛ ۸۹٬۰۰۰ ÷ ۸٬۰۰۰ = ۱۱٫۱۲۵.

**قهرمان — پک دمپایی طلایی / Golden Slipper Pack: ۶۹٬۰۰۰ تومان.** محتوا: ۳ اسکین ابزار طلایی انحصاری که **با سکه قابل‌خرید نیستند** (دمپایی طلایی، ماهیتابه طلایی، جاروی طلایی) + ۱٬۰۰۰ سکه. **به‌عمد گران‌تر از حذف تبلیغات قیمت‌گذاری شده** (۶۹٬۰۰۰ در برابر ۲۹٬۰۰۰)، همان قانون پک میراث Fix My Room — قهرمان باید خرید هویت باشد، وگرنه بازیکن اول آن را می‌خرد و هرگز به فروشگاه برنمی‌گردد.
- چرا دمپایی: ایرانی‌ترین و قابل‌اشتراک‌ترین شیء بازی است. هر ایرانی دمپایی (دمپایی مامان) را می‌شناسد — خنده‌دار است، هویت است، اسکرین‌شات است. قهرمان Fix My Room *میراث* می‌فروخت؛ قهرمان Smash Lab *شوخی‌ای را می‌فروشد که هر ایرانی از قبل می‌داند*. هرگز نباید افزایش درآمد سکه، پرتاب یا ستاره داشته باشد — فقط ظاهری، وگرنه خط Pay-to-Win رد می‌شود.

**جهانی (دلار):** حذف تبلیغات **$۱٫۹۹** | کوچک **$۰٫۹۹** | متوسط **$۲٫۹۹** | بزرگ **$۴٫۹۹** | پک دمپایی طلایی (قهرمان) **$۳٫۹۹**. (همان نردبان Fix My Room — باز هم سازگاری.)

## ۶. تبلیغات

**تبلیغ جایزه‌دار — ۶ جایگذاری، هر کدام با سقف سخت:**
| جایزه | محل | سقف |
|---|---|---|
| **تکرار اسلوموشن + اشتراک** — تبلیغ ببین تا بهترین خرابکاری‌ات را اسلوموشن تکرار کنی و کلیپ/کارتش را به اشتراک بگذاری | صفحه برد، روی بهترین خرابکاری | **۱× در هر مرحله** |
| سکه دو برابر | صفحه برد | **۱× در هر مرحله** |
| پرتاب اضافه (+۱ پرتاب وسط مرحله) | داخل مرحله، وقتی پرتاب‌ها تمام شد | **۱× در هر مرحله** |
| ادامه بعد از باخت | صفحه باخت | **۱× در هر مرحله** |
| باز کردن زودهنگام صندوق | پاپ‌آپ صندوق | **۱× در روز** |
| جایزه کار روزانه ۲ برابر | کار روزانه | **۱× در روز** |
- **قوی‌ترین لحظه جایزه‌دار برای این بازی: تکرار اسلوموشن + اشتراک — نه سکه دو برابر.** سکه دو برابر عمومی است (هر بازی دارد). تکرار اسلوموشن امضای بازی است: احساسی است (بهترین خرابکاری *خودت* است)، اجتماعی است (اشتراک همان نکته است — مرحله‌های قابل‌اشتراک چرخش اعلام‌شده نقشه راه‌اند)، و دقیقاً همان ثانیه‌ای را پول می‌کند که بازیکن مغرورترین است. متن دکمه خودش نوشته می‌شود: «تبلیغ ببین تا اسلوموشن تکرارش کنی + به اشتراک بگذاری.» سکه دو برابر دومِ قابل‌اعتماد است.
- **ممنوعیت‌های مطلق:** تبلیغ جایزه‌دار هرگز اسکین مستقیم، ستاره، رد کردن مرحله، باز کردن آزمایشگاه یا یک آزمایشگاه کامل نمی‌دهد. پرتاب اضافه فقط با تبلیغ است، هرگز با سکه.
- **نگهبان نشت (مثل Fix My Room):** هشدار داشبورد اگر میانگین تبلیغ جایزه‌دار در روز برای هر کاربر فعال روزانه از **۳ در روز** گذشت — بالاتر از آن یعنی بازیکنان *برای* سکه تبلیغ می‌بینند و خرید سکه مرده است. توجه: نشت *طراحی‌شده* است (۸ تبلیغ ≈ شکاف) اما باید محدود بماند.

**تبلیغ بینابینی: دقیقاً مثل Bus Rush** — فقط بعد از هر سومین مرحله (۳، ۶، ۹، …)، **هرگز وسط خرابکاری**، **هرگز روی صفحه باخت**، **هرگز قبل از مرحله ۳**، هرگز در همان مرحله با یک تبلیغ جایزه‌دار روی هم انباشته نمی‌شود.
- **برآورد حجم:** با ~۴ مرحله در روز ≈ **۱٫۳ بینابینی + ~۲ جایزه‌دار = ~۳٫۳ نمایش / کاربر فعال روزانه / روز** (همان عدد اصلی Fix My Room با همان فرض). **حساسیت:** مرحله‌های خرابکاری کوتاه‌ترند، پس اگر سرعت واقعی ۵–۶ مرحله در روز باشد، می‌شود ~۱٫۷–۲٫۰ بینابینی + ~۲٫۵–۳ جایزه‌دار ≈ **۴٫۲–۵٫۰ نمایش / کاربر فعال روزانه / روز**. این تنها جایی است که Smash Lab در حجم تبلیغ Fix My Room را می‌برد — مرحله‌های کوتاه‌تر، مرحله‌های بیشتر، نمایش بیشتر در هر دقیقه بازی. عدد ۳٫۳ عدد محافظه‌کارانه برنامه‌ریزی است؛ ۴–۵ سقف خوش‌بینانه اگر سرعت حفظ شود.

## ۷. نگهداشت

| مکانیک | قانون برای Smash Lab |
|---|---|
| نردبان روزانه | مقادیر بخش ۲ (۱٬۵۰۰ در هفته). **جاافتادن = توقف، نه ریست — موضع من.** GDD قفل‌شده Fix My Room هم توقف را انتخاب کرد و من علاوه بر دلیل آرام، یک دلیل مخصوص خرابکاری هم دارم: این مخاطب وایرال-کژوال است (امیر بازی را در اینستاگرام پیدا می‌کند، مقطعی بازی می‌کند) — تنبیه یک روز غیبت دقیقاً همان بازیکنی را می‌راند که حلقه اشتراک به او نیاز دارد. محرک نگهداشت اینجا صندوق روز ۷ + ابزار بعدی است، نه ترس از دست‌دادن نردبان. قلاب ریست که متخصص درآمد Fix My Room استدلالش را کرد، یک افزایش کوچک روز ۷ را با ریزش بزرگ‌تر روز ۲ در این مخاطب عوض می‌کند؛ در هفته سوم این معامله را نمی‌کنم. |
| ریتم صندوق | هر ۵ مرحله، ۲۵٪ شانس اسکین — عمداً نه ۵۰٪ (ریاضی بخش ۲: ۵۰٪ بیش از ۱٬۵۰۰ سکه مخزن را نابود می‌کند). |
| فشار کلکسیون | ۳ اسکین آخر = ۵٬۷۰۰ سکه (دُم هفته سوم و چهارم) + پرستیژ قفل سطحی (بخش ۳). دُم *بزرگ‌تر* از ۵٬۱۰۰ Fix My Room است چون بازیکن سریع‌تر درآمد دارد. |
| کار خرابکاری روزانه | ۱ مرحله اضافه در روز، **سکه ۲ برابر**، اگر آن روز انجام نشد از بین می‌رود (منتقل نمی‌شود). **در جمع‌های اصلی نیست** — سقف خوش‌بینانه است، نه درآمد قول‌داده‌شده. |
| چرخش فروشگاه | ۱ قلم با **۵۰٪ تخفیف برای ۲۴ ساعت**، چرخان. تضمین: ۳ اسکین گران‌قیمت حداقل **۱× در هفته** در چرخش می‌آیند. **یادداشت صادقانه نشت:** چرخش یک نشت عمدی و محدود است — بازیکن معمولی آن را برای ۱–۲ قلم میانی استفاده می‌کند و ~۳۰۰–۶۰۰ سکه صرفه‌جویی می‌کند که سقف ۱٬۷۲۵ جذبش می‌کند. **هشدار داشبورد: اگر بیش از ۴۰٪ خریدها با تخفیف انجام شد، یعنی بازیکنان منتظر می‌مانند نه اینکه می‌خرند — شکاف خیالی است و قیمت‌ها باید بازبینی شوند.** |
| تیزر ناحیه بعد | آزمایشگاه بعدی دیده می‌شود اما قفل است (تیزر، نه دروازه) **به‌علاوه سیلوئت ابزار بعدی** («در مرحله ۱۱ می‌آید: جارو!») — تیزر ابزار نسخه Smash Lab تیزر اتاق Fix My Room است و قوی‌تر است، چون ابزار تازه *نحوه* بازی را عوض می‌کند، نه فقط مکان را. |
| مرحله‌های قابل‌اشتراک | بهترین خرابکاری هر مرحله یک کارت/کلیپ اسلوموشن قابل‌اشتراک می‌سازد. این محرک نگهداشتی است که Bus Rush و Fix My Room هر دو در قالب ویدیو ندارند (Fix My Room کارت ثابت قبل/بعد دارد؛ Smash Lab حرکت دارد). حلقه اشتراک پل D1 به D7 است: بازیکنی که روز اول به اشتراک گذاشت، روز دوم برمی‌گردد تا کلیپ خودش را بشکند. |

**یک اصلاح نسبت به Fix My Room، برای مرحله ۲ ثبت شود:** GDD Fix My Room یک «آیتم ویژه روزانه — ۱ قلم دکور با قیمت ثابت ۱۰۰ سکه» فهرست می‌کند با **هیچ تعدیل شکافی**. اگر یک قلم ۱٬۵۰۰ سکه‌ای را بتوان با ۱۰۰ سکه خرید، شکاف ۱٬۰۷۵ خیالی است. Smash Lab این را کپی **نمی‌کند**: هیچ ویژه ثابت ۱۰۰ سکه‌ای اینجا نیست — فقط چرخش ۵۰٪ با نگهبان نشت بالا. توصیه می‌شود همان اصلاح روی GDD Fix My Room هم اعمال شود (ویژه را «ارزان‌ترین نخریده ≤۳۰۰ با قیمت ۱۰۰» قیمت‌گذاری کنید یا حذفش کنید).

## ۸. در برابر Bus Rush و در برابر Fix My Room — صادقانه

| بُعد | در برابر Bus Rush | در برابر Fix My Room |
|---|---|---|
| درآمد مرحله (۵۰ مرحله) | Bus Rush ~۲۲٬۰۰۰+ (شل — کلکسیون ۱۱٬۲۰۰ خودش را مجانی تمام می‌کند). Smash با ۱۰٬۶۲۵ *سفت‌تر و بهتر طراحی‌شده* است. | تقریباً یکسان (۱۰٬۶۲۵ در برابر ۱۰٬۳۷۵) — عمدی؛ سه بازی باید در هر مرحله به یک اندازه سخاوتمند حس شوند. |
| نردبان روزانه | ۱٬۵۰۰ در برابر ۱٬۹۰۰ — سفت‌تر، بهتر. نردبان Bus Rush شل‌ترینِ مجموعه است. | ۱٬۵۰۰ در برابر ۱٬۲۰۰ — غنی‌تر، توجیه‌شده با سرعت آرکید (بخش ۲). |
| شکاف | Bus Rush عملاً شکاف *ندارد* (کلکسیون مجانی تمام می‌شود) — دلیلی برای IAP نیست. Smash با ۱٬۷۲۵ یک شکاف واقعی و قابل‌بستن دارد. | ۱٬۷۲۵ در برابر ۱٬۰۷۵ — بزرگ‌تر، چون این مخاطب تبلیغ را بیشتر تحمل می‌کند و کمتر می‌پردازد؛ شکاف با تبلیغ بسته می‌شود، نه با کیف پول. |
| قوی‌ترین لحظه جایزه‌دار | Bus Rush: جان اضافه / سکه ۲ برابر (عمومی). Smash: **تکرار اسلوموشن + اشتراک — بهترین در کل مجموعه.** | Fix My Room: سکه دو برابر روی نمایش قبل/بعد (قوی، احساسی). اسلوموشن Smash بهتر است: حرکت + غرور + اشتراک در یک جایگذاری. |
| حلقه وایرال | Bus Rush: هیچ. | Fix My Room: کارت ثابت قبل/بعد. Smash: **کلیپ اسلوموشن قابل‌اشتراک — تنها حلقه وایرال ویدیویی واقعی در مجموعه.** |
| درآمد از حالت باخت | Bus Rush جان دارد (تبلیغ جان اضافه). Smash پرتاب دارد (ادامه + پرتاب اضافه) — قابل‌مقایسه. | Fix My Room اصلاً حالت باخت ندارد، پس جای ادامه هم ندارد. Smash اینجا قوی‌تر است. |
| حس کلکسیون | اتوبوس‌ها کلکسیونی‌اند اما غیرشخصی. اسکین ابزار خنده‌دارتر است اما کمتر *شخصی* از یک خانه. | **ضعیف‌تر:** تزئین *خانه خودت* احساسی‌تر از داشتن یک دمپایی طلایی است. دمپایی خنده‌دارتر است؛ خانه چسبنده‌تر است. انتظار دلبستگی کمتر به اسکین و تبدیل IAP کمتر از Fix My Room را داشته باشید. |
| مخاطب و تبدیل IAP | Bus Rush مسن‌تر/زنانه‌تر است (سارا) — بیشتر حاضر به پرداخت. Smash جوان‌ترین است — کمترین تمایل به پرداخت. | مخاطب آرام Fix My Room برای هویت می‌پردازد (پک میراث). مخاطب Smash به‌جای آن تبلیغ می‌بیند. **کمترین تبدیل IAP در میان سه بازی — برایش برنامه‌ریزی کنید، با آن نجنگید.** |
| محرک سشن | Bus Rush هم انرژی ندارد، اما جان‌ها تنش برگشت می‌سازند. Smash تنش بودجه پرتاب در هر مرحله دارد، اما محرک بین‌سشنی ندارد. | همان ضعف Fix My Room (بدون انرژی، بدون جان) — با کار روزانه + نردبان + تیزر ابزار کم شده، نه حل‌شده. |
| فرسایش تازگی | مرتب‌سازی با رنگ/سرعت تازه می‌ماند. خرابکاری *سریع‌ترین* فرسایش را در میان سه بازی دارد — تخریب حلقه نازک‌تری از تعمیر+نمایش است. | **ضعیف‌ترین حلقه بلندمدت در مجموعه.** ریتم دراپ ۲ هفته‌ای اینجا پولیش اختیاری نیست؛ خودِ برنامه نگهداشت است. |

## ۹. ریسک ساختاری: نبود مصرف تکراری — اینجا بدتر از Fix My Room است

**صاف بگویم:** وقتی ۱۵ اسکین (۱۷٬۲۵۰) + ۸ قلم دکور (۶٬۶۰۰) خریده شد، سکه جایی برای رفتن ندارد. کلکسیون یک خرید یک‌باره بدون مصرف تکراری است — همان نقص ساختاری Fix My Room. **در Smash Lab به یک دلیل بدتر است: سرعت.** با ۴ مرحله در روز، ۵۰ مرحله در هر دو بازی ~۱۲٫۵ روز طول می‌کشد — اما مرحله‌های خرابکاری کوتاه‌ترند، پس بازیکن جدی با ۶–۸ مرحله در روز کلکسیون لانچ را در **~۷ روز** تمام می‌کند، یک هفته کامل سریع‌تر از بازیکن جدی Fix My Room. پرتگاه درآمد زودتر می‌رسد.
- **راه‌حل (تنها راه‌حل واقعی): دراپ آزمایشگاه + ابزار تازه هر ۲ هفته پس از عرضه** — هر دراپ = ۱۰ مرحله تازه + ۱ ابزار عجیب تازه (رایگان، قفل سطحی) + ۳ اسکین پولی تازه + ۲ قلم دکور تازه. اگر خط لوله حفظ شود، هر دراپ ~۲ روز کار است (همان قالب ابزار/اسکین، فقط اعداد تازه). این باید **تعهد محتوایی امضاشده پیش از لانچ باشد، نه وعده بازاریابی** — همان قانون Fix My Room، اینجا فوری‌تر.
- **بدون آن چه می‌شود:** سکه‌ها بی‌مصرف انباشته می‌شوند ← سکه دو برابر بی‌ارزش می‌شود (چیزی برای خرج کردن نیست) ← بازدید تبلیغ جایزه‌دار فرو می‌ریزد ← درآمد ظرف یک ماه فقط به بینابینی می‌رسد (~۱٫۳ در روز برای هر کاربر فعال روزانه) ← بازی به یک بازی درآمدی ۳ هفته‌ای تبدیل می‌شود و Bus Rush درآمدزای مجموعه باقی می‌ماند. هیچ اصلاح قیمتی برای این نیست؛ فقط محتوا درستش می‌کند.
- **کاهش‌دهنده ثانویه:** پک دمپایی طلایی بعد از تکمیل کلکسیون هم زنده می‌ماند (با سکه قابل‌خرید نیست)، پس قهرمان بعد از پایان اقتصاد سکه هم فروختنی می‌ماند — همان نقشی که پک میراث در Fix My Room دارد.

## ۱۰. رای نهایی

**آیا در هفته سوم در ایران پول می‌سازد؟ بله — اما از IAP کمتر از هر دو بازی قبلی، و تقریباً کاملاً از تبلیغات. تقسیم صادقانه: ۸۸–۹۲٪ تبلیغات / ۸–۱۲٪ خرید درون‌برنامه‌ای در هفته سوم** (Fix My Room: ۸۵–۹۰ / ۱۰–۱۵؛ هدف Bus Rush: ۷۰ / ۳۰). تقسیم تبلیغاتی‌تر است به دو دلیلِ گفته‌شده: مخاطب جوان‌ترین/کم‌پرداخت‌ترین است، و قوی‌ترین لحظه درآمدی بازی (تکرار اسلوموشن) یک *تبلیغ* است، نه یک خرید.
- **آستانه، پیش از لانچ گفته‌شده تا کسی غافلگیر نشود:** بدون **۱۰٬۰۰۰+ نصب و D1 بالای ۴۰٪**، درآمد هفته سوم در ایران **کم خواهد بود صرف‌نظر از قیمت** — همان قانون بخش ۸٫۱۱ Fix My Room. اقتصاد بازیکنِ مانده را خوب تبدیل می‌کند (~۳٫۳ نمایش تبلیغ در روز برای هر کاربر فعال روزانه، سقف خوش‌بینانه ۴–۵؛ شکاف ۱٬۷۲۵ که با ~۸ تبلیغ یا ۱ بسته متوسط بسته می‌شود)؛ اما بازیکنِ مانده را *نمی‌سازد*. آن کارِ نگهداشت، کیفیت مرحله‌ها و ریتم دراپ است.
- **تنها برتری ساختاری هفته سوم نسبت به هفته دوم:** تبلیغ متقابل. پایگاه نصب‌شده Bus Rush + Fix My Room یک کانال جذب رایگان است که هیچ تصمیم قیمتی جایگزینش نمی‌شود — یک کارت «Smash Lab را بازی کن» در منوی هر دو بازی در زمان لانچ، بیش از هر تغییر قیمت در این سند می‌ارزد.
- **این اقتصاد را فقط در صورتی عرضه کنید که:** حذف تبلیغات با ۲۹٬۰۰۰ لانچ شود (تست ۴۹٬۰۰۰ فقط بالای ۳٪ تبدیل)، سکه دو برابر + تکرار اسلوموشن با سقف ۱× در هر مرحله باشند، دراپ آزمایشگاه/ابزار ۲ هفته‌ای امضا شده باشد، و جمله نگهبان Pillowfort (بخش ۱۱) کلمه‌به‌کلمه در GDD چسبانده شده باشد. در غیر این صورت این یک بازی درآمدی ۳ هفته‌ای است و Bus Rush درآمدزای مجموعه باقی می‌ماند.

## ۱۱. نگهبان Pillowfort — باید کلمه‌به‌کلمه در GDD مرحله ۲ چسبانده شود

> **منابع سکه — فهرست کامل و بسته. تنها راه‌های کسب سکه این‌ها هستند: (۱) +۱۰ سکه برای هر شیء خراب‌شده؛ (۲) پاداش برد ۲۰ + ۵ × شماره مرحله؛ (۳) پاداش ستاره ۳★ +۲۰ / ۲★ +۱۰ / ۱★ +۰؛ (۴) نردبان روزانه ۱۰۰ / ۱۲۵ / ۱۷۵ / ۲۰۰ / ۲۵۰ / ۳۰۰ / ۳۵۰ (+ صندوق آزمایشگاه +۷۵ در روز ۷)؛ (۵) جعبه قراضه +۷۵ سکه هر ۵ مرحله؛ (۶) پاداش تکمیل آزمایشگاه +۲۰۰ سکه برای هر آزمایشگاه. هیچ سیستم کمبو، هیچ پاداش رگبار (Streak)، هیچ ضریب خرابکاری، هیچ پاداش واکنش زنجیره‌ای، هیچ منبع سکه دیگری وجود ندارد. اگر بیلدی سکه را از منبع دیگری نشان داد، نقص است، نه ویژگی.**

**اعداد شکننده در برابر Pillowfort — ممیزی QA باید تک‌تک آن‌ها را با بیلد زنده چک کند (Pillowfort هر یک از این دسته‌ها را در بازی‌های ۰۱–۰۲ اختراع کرد):**
۱. مقادیر بسته سکه: **۸۰۰ / ۳٬۵۰۰ / ۸٬۰۰۰** (Pillowfort برای Fix My Room ۵۰۰/۱٬۵۰۰/۴٬۰۰۰ اختراع کرد) — مقدار و قیمت تومانی هر دو باید در متن مشخصات باشند.
۲. فرمول پاداش برد **۲۰ + ۵ × مرحله** (کمبوی اختراع‌شده Bus Rush +۱۰/+۲۰/+۳۰… می‌پرداخت و ریاضی سکه را شکست — صفحه برد +۳۸۰ نشان می‌داد در حالی که سکه بسیار کمتری اضافه شد).
۳. **+۱۰** برای هر شیء (نه برای هر پرتاب، نه برای هر زنجیره).
۴. پاداش ستاره **+۲۰ / +۱۰ / +۰**.
۵. مقادیر نردبان روزانه **۱۰۰ / ۱۲۵ / ۱۷۵ / ۲۰۰ / ۲۵۰ / ۳۰۰ / ۳۵۰**.
۶. صندوق **+۷۵ سکه و ۲۵٪** شانس اسکین (هرگز ۵۰٪، هرگز اسکین پرستیژ).
۷. پاداش آزمایشگاه **+۲۰۰**.
۸. محتوای پک قهرمان (**۳ اسکین طلایی + ۱٬۰۰۰ سکه**) و قیمت **۶۹٬۰۰۰**.
۹. حذف تبلیغات **۲۹٬۰۰۰**.
۱۰. ریتم بینابینی (هر سومین مرحله، هیچ‌کدام پیش از مرحله ۳) و سقف‌های تبلیغ جایزه‌دار (۱× در هر مرحله، ۱× در روز).
۱۱. خودِ فهرست بسته منابع سکه (جعبه بخش ۱۱) — هر منبع سکه‌ای که در فهرست نیست، نقص است.

## ۱۲. سوال‌های باز برای مرحله ۲ / هماهنگ‌کننده (تصمیم نیستند — پرچم‌اند)

۱. **بودجه پرتاب در برابر تعداد شیء در مرحله‌های ۴۶–۵۰ (۸ شیء، ۵ پرتاب):** خرابکاری زنجیره‌ای *لازم* است. اگر تست بازی نشان داد زنجیره‌ها بیش‌ازحد به شانس وابسته‌اند، اصلاح +۱ پرتاب (۶) است، نه سکه بیشتر — اما آن تغییر نرخ ۳ ستاره و جمع پاداش ستاره را عوض می‌کند، پس اقتصاد باید دوباره محاسبه شود.
۲. **کار خرابکاری روزانه با سکه ۲ برابر در جمع‌های اصلی نیست.** اگر مرحله ۲ کار را به‌جای یک مرحله جایزه ثابت، یک مرحله *قابل‌تکرار* کرد، ارزش موردانتظارش (~۲۱۲ × ۲ = ~۴۲۵ در روز) باید به مدل اضافه و شکاف دوباره باز شود.
۳. **نشت ویژه روزانه Fix My Room (بخش ۷):** همان اصلاح را آنجا هم توصیه می‌کنم — نگذارید دو بازی یک نشت مدل‌نشده را عرضه کنند.
۴. **حذف تبلیغات ۲۹٬۰۰۰ در برابر ۴۹٬۰۰۰ یک شرط است، نه یک واقعیت** (نقطه سر‌به‌سر ۱٫۶۹ برابر در بخش ۵). هماهنگ‌کننده باید ماشه تست (۳٪ تبدیل ← تست ۴۹٬۰۰۰) را در GDD ثبت کند تا از روی حافظه دوباره بحث نشود.

---

*End of Stage 1 monetization analysis — Game 03 Smash Lab. No GDD written. All sums recomputed by the author with a script (275 objects, win Σ 7,375, level total 10,625, ladder 1,500/week, Week-1 4,725, grand free 15,525, collection 17,250, gap 1,725). Conversion figures illustrative, not verified.*
