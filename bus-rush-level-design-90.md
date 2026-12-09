# Bus Rush — Level Design 90 (E,E,M,H Cycle) — Consolidated Design Document

**Game:** Bus Rush (ZingPlay Game 01) · **Date:** 2026-12-06
**Coordinator:** Muse (noor) — senior-team coordinator
**Sources:** GDD v1.1 (`~/workspace/zingplay/gdd-bus-rush.md`), UI-PACK.md (`~/workspace/zingplay/art-pack-bus-rush/UI-PACK.md`, city zones), Pillowfort playbook (`~/workspace/custom-skills/pillowfort_game_build/SKILL.md`)
**Build target:** Pillowfort ONLY — existing project https://labs.google.com/pillowfort/game/3ef14964-071e-461c-bab5-382f6d9d9ffb. No Unity, no APK, no code. Nothing in this document has been sent to Pillowfort.

## Verdict: DESIGN LOCKED (pending user decisions on the economy + 4 open items)

The user's order — **repeating 4-level cycle 2 Easy, 1 Medium, 1 Hard (E,E,M,H)** — is implemented as a complete, script-computed 90-level table. All four seniors delivered (Game Designer, Tech/Pillowfort Lead, Monetization, Art Director). Every number in this document was recomputed by script and independently re-verified by the coordinator (see Audit Appendix, §B7).

## The locked design at a glance

| Item | Locked value |
|---|---|
| Levels | 90 = 9 zones × 10 (Tehran 1–10, Isfahan 11–20, Shiraz 21–30, Tabriz 31–40, Kerman 41–50, Hormozgan 51–60, Gilan 61–70, Mazandaran 71–80, Baluchestan 81–90 finale) |
| Cycle | **RESET at every zone boundary**: per zone E,E,M,H,E,E,M,H,E,H — position 10 is the zone-boss Hard |
| Tier counts | Easy 45, Medium 18, Hard 27 |
| Zone openers (1, 11, …, 81) | Always Easy |
| Zone finales (10, 20, …, 90) | Always Hard (boss) |
| Targets (GDD §5, NOT varied by tier) | 8 (L1–10), 12 (L11–25), 16 (L26–90) |
| Colours | 2 (L1–10), 3 (L11–25), 4 (L26–90) |
| Spawn | base max(0.7, 1.6 − 0.02×level), ×1.15 E / ×1.00 M / ×0.85 H, floored at 0.7s absolute |
| VIP | Only L11+, tier rate E 8–10% / M 12% / H 16–18% (mean 12.3% ≈ GDD ~12%), pays +25 |
| Timer | Only L26+: Easy 75s / Medium 60s / Hard 40s (35s from L51) |
| Hurried | Only L11+: E 5% / M 20–25% / H 35–45% |
| Max on screen | E 4–5 / M 5–6 / H 6–8 (GDD §12 default 6 must become per-level, up to 8) |
| Calibration (model) | Band C Hard: 37% 3★ / 92% win (8% fail). Band A Hard cannot fail (P(win) 100%) — accepted limit. All 90 levels pass timer-fairness. |
| Economy (canonical, both +10 and +40 apply) | Free total 75,446 vs collection 11,200 → gap **−64,246**. Rebalance package recommended (needs user approval): cap win reward at 300 from L26 + new bus ladder 31,500 + 9 zone skins × 1,500 → free 53,996 vs sink 45,000 → gap −8,996; buses complete L57, all sinks L77 |
| Difficulty signal (visual) | Ink-only: Medium = 4dp rim + 1 flame; Hard = double rim + 2 flames (LevelSelect + HUD). Finale = 70dp + crown + halo; L90 = 80dp + «فینال» |
| Delivery to Pillowfort | ONE conversational edit AFTER browser task 200bb071 finishes, in 3 parts (L1–30 / L31–60 / L61–90), row-level confirmation per part, 11 acceptance checks |

## خلاصه تصمیم‌ها (فارسی)

چرخه سختی **در مرز هر شهر از اول شروع می‌شود**: هر منطقه ۱۰ مرحله‌ای با الگوی **آسان، آسان، متوسط، سخت، آسان، آسان، متوسط، سخت، آسان، سخت** پیش می‌رود؛ مرحله دهم هر منطقه (باس) همیشه سخت است و مرحله اول هر منطقه همیشه آسان. هدف مراحل (۸/۱۲/۱۶) طبق GDD ثابت می‌ماند و با درجه عوض نمی‌شود؛ سختی از سرعت اسپاون، اندازه صف، مسافر عجول و تایمر می‌آید. تایمر فقط از مرحله ۲۶ و بر اساس درجه: آسان ۷۵، متوسط ۶۰، سخت ۴۰ ثانیه (۳۵ ثانیه از مرحله ۵۱). VIP فقط از مرحله ۱۱ و بیشتر در مرحله‌های سخت است (چون پاداش است، نه اهرم سختی). اقتصاد ۹۰ مرحله‌ای با همان قیمت‌های قبلی **۶۴٬۲۴۶ سکه مازاد** می‌دهد — حتی اقتصاد ۵۰ مرحله‌ای هم متعادل نبود (شکاف ‎−۱۹٬۲۹۴)؛ بسته بازطراحی پیشنهادی (سقف جایزه برد ۳۰۰ از مرحله ۲۶ + نردبان قیمت جدید + ۹ اسکین منطقه‌ای) شکاف را به ‎−۸٬۹۹۶ می‌رساند ولی نیاز به تایید کاربر دارد. نشان سختی فقط با حاشیه و شعله جوهری است؛ فینال هر منطقه بزرگ‌تر با تاج و هاله. تحویل به Pillowfort یک ویرایش محاوره‌ای در سه بخش، بعد از تمام‌شدن تسک فعلی UI است.

## How to read this document

- **Part A** — the four senior analyses in full, verbatim (English with faithful Persian alongside): Game Designer, Tech/Pillowfort Lead, Monetization, Art Director.
- **Part B** — the coordinator synthesis: reconciliations of every disagreement between seniors (with the resolution and what it supersedes), the corrected acceptance checks, the canonical economy, the decisions still needed from the user, and the audit appendix (what was re-verified, what errors were found and corrected in the senior files).
- Where a senior's section conflicts with the synthesis, **Part B governs** — the correction is stated explicitly with the reason.

# Part A — Senior Analyses (verbatim)

---

## A1. Senior Game Designer

# Bus Rush — 90-Level Design (Senior Game Designer)

**Game:** Bus Rush (ZingPlay Game 01) · **Date:** 2026-12-06
**Sources:** `~/workspace/zingplay/gdd-bus-rush.md` (GDD v1.1), `~/workspace/zingplay/art-pack-bus-rush/UI-PACK.md` (city zones)
**Method:** every number in this file was computed by `build_table.py` in this folder (Poisson wrong-tap model, stated assumptions in §2.4). No hand arithmetic. Re-run the script after any parameter change and paste the fresh table.

---

## 0. Verdict (decision summary)

| Decision | Choice |
|---|---|
| Cycle alignment | **RESET at every zone boundary**, per-zone pattern **E, E, M, H, E, E, M, H, E, H** |
| Zone finale (L10/20/…/90) | **Always Hard** — position 10 is overridden from E to H (zone boss) |
| Targets | **NOT varied by tier.** GDD §5 targets stand: 8 (L1–10), 12 (L11–25), 16 (L26–90) |
| Timer (Band C) | Tier-varied: Easy 75 s, Medium 60 s (the locked base value), Hard 40 s (L26–50) / 35 s (L51–90) |
| Spawn floor | **Absolute 0.7 s** — applies after the tier multiplier, so Hard loses its spawn advantage from L46 |
| Late escalation (L51–90) | Hurried +5 pts and Hard timer −5 s vs L26–50, because spawn cannot get faster |
| GDD amendments proposed | **None.** Two honest limitations are accepted instead (see §3) |

**Tier counts:** Easy 45, Medium 18, Hard 27 (of 90).
**Hard levels:** 4, 8, 10, 14, 18, 20, 24, 28, 30, 34, 38, 40, 44, 48, 50, 54, 58, 60, 64, 68, 70, 74, 78, 80, 84, 88, 90.

**Calibration headline (model means, §2.5):** Band A — Easy 95% 3★ / 100% win, Hard 87% / 100%. Band B — Easy 86% / 100%, Medium 73% / 100%, Hard 58% / 98%. Band C — Easy 71% / 99%, Medium 53% / 97%, Hard 37% / 92% (8% fail). The tiers are real difficulty differences from Band B onward; in Band A they are deliberately compressed (onboarding).

> **Persian — خلاصه تصمیم‌ها:** چرخه سختی در مرز هر شهر **از اول شروع می‌شود (Reset)** با الگوی هر منطقه: **آسان، آسان، متوسط، سخت، آسان، آسان، متوسط، سخت، آسان، سخت**. مرحله پایانی هر منطقه (۱۰، ۲۰، …، ۹۰) همیشه **سخت** است (باس منطقه). هدف هر مرحله (۸/۱۲/۱۶) طبق GDD ثابت می‌ماند و با درجه سختی عوض نمی‌شود. تایمر از مرحله ۲۶: آسان ۷۵ ثانیه، متوسط ۶۰ ثانیه، سخت ۴۰ ثانیه (و ۳۵ ثانیه از مرحله ۵۱). کف سرعت اسپاون ۰٫۷ ثانیه مطلق است. هیچ اصلاحیه‌ای برای GDD پیشنهاد نمی‌شود؛ دو محدودیت صادقانه پذیرفته شده است (بخش ۳).

---

## 1. Cycle alignment: RESET at each zone boundary

### 1.1 The decision

**The 4-level cycle resets at every zone boundary.** Each 10-level zone runs:

```
position: 1  2  3  4  5  6  7  8  9  10
tier:     E  E  M  H  E  E  M  H  E  H*
```

\* Position 10 is overridden from E to H: the **zone finale / boss level** (§1.4).

A continuous cycle (E,E,M,H repeating across zone boundaries) was rejected. With 10 levels per zone, a continuous cycle would put zone openers on different tiers: zone 2 would open **M, H** (L11 = M, L12 = H), zone 4 would open M, zone 6 would open H — inconsistent, and the worst case lands exactly on L11, the first 3-colour / VIP / hurried level, which must be Easy.

### 1.2 Why reset — retention theory

1. **Zone opener = onboarding.** Every zone introduces a new city, a new landmark card on the LevelSelect path, and (for zones 2–3) new mechanics. The first two levels of a zone must be safe by construction, so the player learns the new place while winning. Reset guarantees L1, L11, L21, …, L81 are all Easy. A continuous cycle guarantees nothing — it would eventually open a zone on Hard.
2. **Predictable rhythm lowers cognitive load.** After one zone, the player has learned the grammar: *two safe levels, a ramp, a peak, two safe levels, a ramp, a peak, a breather, a boss.* Predictability is not boredom here — it is the contract that lets the player trust the game enough to attempt the Hard levels. Hyper-casual retention is built on trust that the next level is survivable.
3. **Relief after Hard is structural, not accidental.** Every Hard level is followed by two Easies (positions 5–6 after the position-4 Hard; positions 1–2 of the next zone after the position-10 boss). The player never faces two Hards in a row and never opens a session on a Hard level unless they deliberately replay one. This is the single most important churn defence in the design: the fail state is always followed by a guaranteed-feeling win.
4. **Zone-finale feel needs a boss, not a shrug.** A 10-level chapter that ends on Easy ends on nothing. The chest (+100 coins, every 5 levels) lands on L10 right after the boss — reward follows effort, which is the correct order.

### 1.3 The alternative, stated honestly

A **continuous cycle** has one real virtue: variety. Zone openers would differ (M, E, H…), so a veteran player could not predict the rhythm, and the game would feel slightly less mechanical over 90 levels. It also keeps the pure 2:1:1 tier ratio (45 E / 22–23 M / 22–23 H) instead of my 45 / 18 / 27. But the cost is exactly wrong: it sacrifices the two properties that matter most for retention — safe zone openers and guaranteed relief after Hard — for a variety the target audience (casual, 2–5 minute sessions) does not ask for. If playtesting ever shows the rhythm feels too predictable, the cheaper fix is to vary *parameters inside* tiers (e.g. alternate which colour is skewed), not to break the cycle alignment.

### 1.4 The zone-finale override (position 10 = Hard)

A pure reset gives `E,E,M,H,E,E,M,H,E,E` — the zone ends on Easy. I override position 10 to Hard. Consequences, stated plainly:

- The per-zone tier mix becomes E5 / M2 / H3 instead of E5 / M2 / H2. Over 90 levels: 27 Hard levels (30%) instead of 18 (20%).
- Position 9 (Easy) becomes the **breather before the boss** — one calm level, then the finale. The two-Easy relief still exists: it is positions 1–2 of the *next* zone.
- L90, the game finale, is Hard by construction — as it must be.
- The chest at every L10 (+100 coins) now rewards beating a boss, and the driver unlocks at L10 / L20 / … coincide with boss wins (GDD §7: drivers unlock at levels 5, 10, 15, …).

> **Persian — بخش ۱: تراز چرخه سختی:** چرخه ۴مرحله‌ای در مرز هر شهر از اول شروع می‌شود. دلیل: (۱) شروع هر منطقه باید امن باشد تا بازیکن شهر و مکانیک جدید را بدون استرس یاد بگیرد؛ چرخه پیوسته باعث می‌شد بعضی مناطق با متوسط یا سخت شروع شوند — بدترین حالت دقیقاً مرحله ۱۱ بود که اولین مرحله ۳رنگ/VIP/عجول است. (۲) ریتم قابل‌پیش‌بینی اعتماد می‌سازد؛ بازیکن می‌داند بعد از هر مرحله سخت، دو مرحله آسان می‌آید. (۳) پایان هر منطقه باید باس داشته باشد، نه یک مرحله آسان بی‌اثر. جایگزین (چرخه پیوسته) فقط یک مزیت دارد — تنوع بیشتر — ولی دو چیزی را قربانی می‌کند که برای ماندگاری مهم‌ترند: شروع امن مناطق و استراحت تضمینی بعد از سختی. مرحله دهم هر منطقه به‌عنوان باس، سخت در نظر گرفته شده؛ مرحله نهم آسان، تنفس قبل از باس است و دو مرحله آسانِ ابتدای منطقه بعد، جبران آن است.

---

## 2. Tier definitions — exact parameters

### 2.1 What "difficulty" means in Bus Rush

There are only three ways a level can hurt the player, because the GDD fixes everything else:

1. **Wrong taps → lost lives.** 3 lives; 3 wrong taps = lose. Anything that raises the misclick rate is a difficulty lever.
2. **Hurried passengers leaving.** A hurried passenger that leaves untapped does **not** cost a life (GDD-literal reading — see open question in §7), but it wastes a spawn: the target takes longer, which matters under a timer.
3. **Timer expiry (L26+).** Running out of time = lose, regardless of lives.

So a tier is defined by how much it raises misclick pressure, wastes spawns, and squeezes time. VIP rate is **not** a difficulty lever — a VIP pays +25 instead of +10, so VIPs help the player. Hard levels carry a *higher* VIP rate as risk/reward compensation: the hardest levels also pay the best.

### 2.2 Tier parameters by band

**Band A — L1–10:** 2 colours, target 8, no VIP, no timer, no hurried (GDD).

| Tier | Spawn mult. | Max on screen | Hurried | VIP | Timer | Colour mix |
|---|---|---|---|---|---|---|
| Easy | ×1.15 | 4 | 0% | — | — | balanced |
| Medium | ×1.00 | 5 | 0% | — | — | mild skew |
| Hard | ×0.85 | 6 | 0% | — | — | strong skew / runs |

**Band B — L11–25:** 3 colours, target 12, no timer (GDD).

| Tier | Spawn mult. | Max on screen | Hurried | VIP | Timer | Colour mix |
|---|---|---|---|---|---|---|
| Easy | ×1.15 | 5 | 5% | 8% | — | balanced |
| Medium | ×1.00 | 6 | 20% | 12% | — | mild skew |
| Hard | ×0.85 | 7 | 35% | 16% | — | strong skew / runs |

**Band C early — L26–50:** 4 colours, target 16, timer (GDD).

| Tier | Spawn mult. | Max on screen | Hurried | VIP | Timer | Colour mix |
|---|---|---|---|---|---|---|
| Easy | ×1.15 | 5 | 5% | 10% | 75 s | balanced |
| Medium | ×1.00 | 6 | 20% | 12% | 60 s | mild skew |
| Hard | ×0.85 | 8 | 40% | 16% | 40 s | strong skew / runs |

**Band C late — L51–90:** 4 colours, target 16, timer. Spawn is floored, so hurried and timer escalate instead (§3d).

| Tier | Spawn mult. | Max on screen | Hurried | VIP | Timer | Colour mix |
|---|---|---|---|---|---|---|
| Easy | ×1.15 | 5 | 5% | 10% | 75 s | balanced |
| Medium | ×1.00 | 6 | 25% | 12% | 60 s | mild skew |
| Hard | ×0.85 | 8 | 45% | 18% | 35 s | strong skew / runs |

**Spawn base formula (GDD §5, all tiers):** `spawn = max(0.7, 1.6 − 0.02 × level)` seconds, then × tier multiplier, then floored at 0.7 s absolute. So Easy at L1 spawns every 1.82 s; Medium/Hard at L51+ spawn every 0.70 s (floor).
**Colour mix (definition):** *balanced* = colours spawn in ~equal shares. *Mild skew* = one colour ~40%, the rest share 60%. *Strong skew / runs* = one colour 55–60%, arriving in runs of 3–4 same-colour spawns, then switching. Effect: the favoured colour's bus fills and departs often (bus-swap churn), the rare colour's passengers pile up on screen (queue pressure), and the player must wait and plan instead of tapping everything.

### 2.3 Why these numbers make the tiers real

Worked reasoning, per lever:

- **Spawn speed.** At ×0.85 the Hard spawn is ~15% faster than Medium. Faster spawns shorten the decision window per passenger and fill the queue faster; the queue then blocks further spawns, so a slow player falls behind the spawn curve. At L1 the difference is 1.82 s (Easy) vs 1.29 s (Hard) — a beginner feels it immediately.
- **Max on screen.** Each extra passenger on screen adds one more tap target the player must *not* hit by mistake. Going 4 → 6 → 8 roughly doubles the visual decision load. It also interacts with the bus-swap window: with 8 on screen, the chance that one of them belongs to a bus that just departed is materially higher.
- **Hurried rate.** A hurried passenger leaves after ~4 s if untapped. At 40–45% hurried, roughly every second spawn is on a clock; the player cannot dawdle, and every missed hurried passenger adds one more spawn (and ~1 s) to the level. Under a 35–40 s Hard timer, 2–3 missed hurried passengers are the difference between winning and timing out.
- **Timer.** The timer is a *soft* lever by design: a normal-speed player finishes a Hard level in ~17 s and a slow player (1.5 s/tap) in ~30 s, against a 35–40 s Hard timer. It punishes dawdling and hesitation, not competence. It is the only lever that can make a player lose with 3 lives still intact — and that is exactly why it exists.
- **VIP rate as compensation.** Hard 16–18% vs Easy 8–10%: a Hard level pays roughly +30–60 more coins in expectation than an Easy level of the same band (VIP pays +15 over a normal passenger). The player is paid for the risk.

### 2.4 The model (assumptions, stated so QA can challenge them)

- Each boarding needs ~1 tap. A hurried passenger is missed with probability 0.5; each miss wastes one spawn, so `taps = target × (1 + 0.5 × hurried)`.
- Misclick probability per tap: `p = 0.006 + 0.002×(colours−2) + 0.002×max(0, onScreen−4) + 0.04×hurried + 0.005×max(0, 1.30−spawn)/0.30 + skew`, skew = 0 / 0.003 / 0.006 for E / M / H.
- Wrong taps ~ Poisson(expected wrong taps). Win iff wrong taps ≤ 2 (3 lives). P(3★) = P(0 wrong).
- Duration: `taps × max(tap_time, spawn) + 1.0 s per wrong tap`, tap_time = 0.8 s (normal) / 1.5 s (slow). A level is fairly winnable iff the *slow* duration fits inside the timer.
- **Known simplification:** the model does not simulate bus-departure timing or the exact wrong-tap trigger (see §7). It is a calibration tool, not a playtest replacement. The numbers below must be re-measured against real playtest data.

### 2.5 Calibration results (script output — verify by re-running)

Mean values per band × tier:

| Band × Tier | n | E[wrong taps] | P(3★) | P(win) | P(lose) | Dur. normal | Dur. slow |
|---|---:|---:|---:|---:|---:|---:|---:|
| A Easy | 5 | 0.05 | 95% | 100% | 0% | 14 s | 14 s |
| A Medium | 2 | 0.09 | 92% | 100% | 0% | 12 s | 12 s |
| A Hard | 3 | 0.14 | 87% | 100% | 0% | 10 s | 12 s |
| B Easy | 8 | 0.15 | 86% | 100% | 0% | 18 s | 19 s |
| B Medium | 3 | 0.32 | 73% | 100% | 0% | 17 s | 20 s |
| B Hard | 4 | 0.54 | 58% | 98% | 2% | 15 s | 22 s |
| C Easy | 32 | 0.35 | 71% | 99% | 1% | 15 s | 25 s |
| C Medium | 13 | 0.63 | 53% | 97% | 3% | 16 s | 27 s |
| C Hard | 20 | 0.99 | 37% | 92% | 8% | 17 s | 30 s |

Reading: **Easy** = winnable by a new player on first try (P(win) ≥ 99% in every band; 3★ is common but not guaranteed once 4 colours arrive). **Medium** = usually wins, usually costs a life in Band C (53% 3★). **Hard** = genuinely threatens the 3 lives in Band C (expected ~1 wrong tap, 8% fail, only 37% 3★). In Bands A–B the tiers are compressed — that is the honest limit of those bands under GDD-locked targets (§3a), not a calibration error.

**Key levels (spot checks):** L1 Easy: E[wrong] 0.05, 3★ 95%. L4 Hard: 0.13, 3★ 88%. L10 Hard (zone boss): 0.14, 3★ 87%. L11 Easy (first 3-colour/VIP): 0.15, 3★ 86%. L14 Hard: 0.52, 3★ 59%, win 98%. L26 Easy (first timer/4-colour): 0.25, 3★ 78%, slow duration 25 s vs 75 s timer. L30 Hard: 0.91, 3★ 40%, win 94%. L90 Hard (finale): 1.02, 3★ 36%, win 92%, slow duration 30 s vs 35 s timer. **All 90 levels pass the timer-fairness check** (slow-player duration < timer wherever a timer exists).

> **Persian — بخش ۲: تعریف دقیق درجه‌ها:** سختی در این بازی فقط از سه راه به بازیکن آسیب می‌زند: تپ اشتباه (از دست دادن جان)، رفتن مسافر عجول (هدر رفتن اسپاون و طولانی‌شدن مرحله)، و تمام‌شدن تایمر. پس درجه سختی یعنی: چقدر احتمال تپ اشتباه بالا می‌رود، چقدر اسپاون هدر می‌رود، و چقدر زمان تنگ می‌شود. نرخ VIP اهرم سختی نیست — چون VIP سکه بیشتری می‌دهد، به بازیکن کمک می‌کند؛ به همین دلیل مرحله‌های سخت VIP بیشتری دارند تا ریسک جبران شود. جدول‌های بالا پارامتر دقیق هر درجه در هر باند را نشان می‌دهند. نتیجه کالیبراسیون (مدل پواسون): آسان تقریباً همیشه برد (۹۹٪+)، متوسط معمولاً برد ولی در باند C معمولاً یک جان می‌گیرد، سخت در باند C واقعاً جان‌ها را تهدید می‌کند (۸٪ باخت، فقط ۳۷٪ سه‌ستاره). در باندهای A و B درجه‌ها فشرده‌ترند — این محدودیت صادقانه باندهای ابتدایی است، نه خطای محاسبه (بخش ۳).

---

## 3. Conflicts — resolved honestly

### (a) Band targets are fixed, but Hard needs to be harder

**Conflict:** GDD §5 fixes targets at 8 (L1–10), 12 (L11–25), 16 (L26–90). A Hard level with target 8 and 2 colours cannot be made to threaten 3 lives by any lever the GDD allows in that band.

**Resolution: targets are NOT varied by tier.** Hard in early bands uses only spawn speed, queue size, and colour-mix skew. The consequence is accepted and measured: Band A Hard has E[wrong] 0.14 and P(win) ~100% — it costs a beginner a life sometimes, but it cannot fail them. Band B Hard reaches E[wrong] 0.54 / P(win) 98%. Only Band C Hard is a true life-threat (E[wrong] ~1.0, P(lose) 8%).

**GDD amendment option (NOT recommended for launch):** allow Hard levels to raise the target by +2 within a band (10 / 14 / 18). Modelled effect in Band A: E[wrong] 0.14 → ~0.18 — barely moves the needle, because the binding constraint is 2 colours and no timer, not the target. The gain is too small to justify changing a GDD-locked number. **Recommendation: keep targets fixed; if playtesting shows Band A/B Hard levels feel flat, raise hurried rates first (see §6 knobs), not targets.**

### (b) Timer and hurried passengers do not exist in early bands — what does Hard use there?

**Band A Hard (L4, L8, L10)** has exactly two levers: spawn ×0.85 (1.29 s at L4, 1.19 s at L10) and max-on-screen 6 with strong colour skew. No timer, no hurried, no VIP. That is all the GDD permits, and it is why Band A Hard is soft by design (§2.5).

**Band B Hard (L14, L18, L20, L24)** adds hurried 35% and queue 7 — the first band where Hard can actually waste the player's spawns and force rushed decisions.

**Band C Hard** adds the timer (40 s / 35 s late) on top. This is the first band where all four levers stack, which is why Hard only becomes a genuine life-threat from L26.

### (c) VIPs only from L11 — Hard levels before L11 have no VIP lever

Correct, and it does not matter: VIP rate is a **reward** lever, not a difficulty lever (§2.1). Band A Hard levels lose nothing by having no VIPs. The only consequence is economic, not difficulty: early Hard levels pay the same as early Easy levels, which is fine — the player is still learning and the coin amounts are small.

### (d) Spawn is floored at 0.7 s from L46 — what makes L51–90 Hard levels harder?

**The floor binds at L45/46** (base = 1.6 − 0.02×45 = 0.70 s; L46 base would be 0.68 s → floored). **Ruling: the 0.7 s floor is absolute** — it applies after the tier multiplier, so from L46, Medium and Hard both spawn at exactly 0.70 s and Easy at 0.80 s. The spawn lever is dead for Hard in the last 45 levels.

**Late Hard differentiation therefore uses the other three levers, escalated in two steps at L51:**

| Lever | L26–50 Hard | L51–90 Hard |
|---|---|---|
| Hurried | 40% | **45%** |
| Timer | 40 s | **35 s** |
| Max on screen | 8 | 8 (unchanged — already at the cap) |
| VIP (compensation) | 16% | **18%** |

Net effect is small but real: L90 Hard E[wrong] 1.02 vs L30 Hard 0.91; L90 3★ 36% vs L30 40%. The honest statement is that **L51–90 are not much harder than L26–50 in raw parameters** — the zones differ by theme, landmark, and a slightly tighter screw, not by a new difficulty band. If the game needs a steeper late climb, the correct move is a *new* lever (e.g. a second hurried tier, or "double-spawn rush waves"), not pretending the spawn floor can go lower. That is a design decision for a future tuning pass, flagged here rather than smuggled in.

> **Persian — بخش ۳: تعارض‌ها:** (الف) هدف مراحل طبق GDD ثابت است (۸/۱۲/۱۶) و با درجه سختی عوض نمی‌شود؛ پس مرحله سخت در باند A فقط با سرعت اسپاون، اندازه صف و چیدمان رنگ سخت‌تر می‌شود — و به همین دلیل نمی‌تواند بازیکن را ببازاند؛ این محدودیت پذیرفته شده و اندازه‌گیری شده است. افزایش هدف به‌عنوان اصلاحیه GDD پیشنهاد نمی‌شود چون اثرش ناچیز است. (ب) در باند A مرحله سخت فقط دو اهرم دارد (سرعت و صف)؛ عجول و تایمر از باند B و C اضافه می‌شوند؛ به همین دلیل سختی واقعی از مرحله ۲۶ شروع می‌شود. (ج) نبود VIP قبل از مرحله ۱۱ مهم نیست، چون VIP پاداش است نه اهرم سختی. (د) کف اسپاون ۰٫۷ ثانیه از مرحله ۴۶ مطلق است؛ پس مرحله‌های سخت ۵۱ تا ۹۰ با عجول بیشتر (۴۵٪) و تایمر تنگ‌تر (۳۵ ثانیه) سخت‌تر می‌شوند، نه با اسپاون سریع‌تر.

---

## 4. Complete 90-level table

Generated by `build_table.py`. Columns: level | zone | tier (E/M/H) | colours | target (GDD-fixed) | spawn interval in seconds (base formula × tier multiplier, floored at 0.70) | VIP rate | timer in seconds | hurried rate | max passengers on screen. Notes: every zone follows E,E,M,H,E,E,M,H,E,H; position 10 is the zone-boss Hard; L51+ uses the late escalation (§3d).

| Lvl | Zone | Tier | Colours | Target | Spawn (s) | VIP | Timer (s) | Hurried | Max on screen |
|---:|---|---|---:|---:|---:|---:|---:|---:|---:|
| 1 | Tehran | E | 2 | 8 | 1.82 | — | — | 0% | 4 |
| 2 | Tehran | E | 2 | 8 | 1.79 | — | — | 0% | 4 |
| 3 | Tehran | M | 2 | 8 | 1.54 | — | — | 0% | 5 |
| 4 | Tehran | H | 2 | 8 | 1.29 | — | — | 0% | 6 |
| 5 | Tehran | E | 2 | 8 | 1.72 | — | — | 0% | 4 |
| 6 | Tehran | E | 2 | 8 | 1.70 | — | — | 0% | 4 |
| 7 | Tehran | M | 2 | 8 | 1.46 | — | — | 0% | 5 |
| 8 | Tehran | H | 2 | 8 | 1.22 | — | — | 0% | 6 |
| 9 | Tehran | E | 2 | 8 | 1.63 | — | — | 0% | 4 |
| 10 | Tehran | H | 2 | 8 | 1.19 | — | — | 0% | 6 |
| 11 | Isfahan | E | 3 | 12 | 1.59 | 8% | — | 5% | 5 |
| 12 | Isfahan | E | 3 | 12 | 1.56 | 8% | — | 5% | 5 |
| 13 | Isfahan | M | 3 | 12 | 1.34 | 12% | — | 20% | 6 |
| 14 | Isfahan | H | 3 | 12 | 1.12 | 16% | — | 35% | 7 |
| 15 | Isfahan | E | 3 | 12 | 1.49 | 8% | — | 5% | 5 |
| 16 | Isfahan | E | 3 | 12 | 1.47 | 8% | — | 5% | 5 |
| 17 | Isfahan | M | 3 | 12 | 1.26 | 12% | — | 20% | 6 |
| 18 | Isfahan | H | 3 | 12 | 1.05 | 16% | — | 35% | 7 |
| 19 | Isfahan | E | 3 | 12 | 1.40 | 8% | — | 5% | 5 |
| 20 | Isfahan | H | 3 | 12 | 1.02 | 16% | — | 35% | 7 |
| 21 | Shiraz | E | 3 | 12 | 1.36 | 8% | — | 5% | 5 |
| 22 | Shiraz | E | 3 | 12 | 1.33 | 8% | — | 5% | 5 |
| 23 | Shiraz | M | 3 | 12 | 1.14 | 12% | — | 20% | 6 |
| 24 | Shiraz | H | 3 | 12 | 0.95 | 16% | — | 35% | 7 |
| 25 | Shiraz | E | 3 | 12 | 1.26 | 8% | — | 5% | 5 |
| 26 | Shiraz | E | 4 | 16 | 1.24 | 10% | 75 | 5% | 5 |
| 27 | Shiraz | M | 4 | 16 | 1.06 | 12% | 60 | 20% | 6 |
| 28 | Shiraz | H | 4 | 16 | 0.88 | 16% | 40 | 40% | 8 |
| 29 | Shiraz | E | 4 | 16 | 1.17 | 10% | 75 | 5% | 5 |
| 30 | Shiraz | H | 4 | 16 | 0.85 | 16% | 40 | 40% | 8 |
| 31 | Tabriz | E | 4 | 16 | 1.13 | 10% | 75 | 5% | 5 |
| 32 | Tabriz | E | 4 | 16 | 1.10 | 10% | 75 | 5% | 5 |
| 33 | Tabriz | M | 4 | 16 | 0.94 | 12% | 60 | 20% | 6 |
| 34 | Tabriz | H | 4 | 16 | 0.78 | 16% | 40 | 40% | 8 |
| 35 | Tabriz | E | 4 | 16 | 1.03 | 10% | 75 | 5% | 5 |
| 36 | Tabriz | E | 4 | 16 | 1.01 | 10% | 75 | 5% | 5 |
| 37 | Tabriz | M | 4 | 16 | 0.86 | 12% | 60 | 20% | 6 |
| 38 | Tabriz | H | 4 | 16 | 0.71 | 16% | 40 | 40% | 8 |
| 39 | Tabriz | E | 4 | 16 | 0.94 | 10% | 75 | 5% | 5 |
| 40 | Tabriz | H | 4 | 16 | 0.70 | 16% | 40 | 40% | 8 |
| 41 | Kerman | E | 4 | 16 | 0.90 | 10% | 75 | 5% | 5 |
| 42 | Kerman | E | 4 | 16 | 0.87 | 10% | 75 | 5% | 5 |
| 43 | Kerman | M | 4 | 16 | 0.74 | 12% | 60 | 20% | 6 |
| 44 | Kerman | H | 4 | 16 | 0.70 | 16% | 40 | 40% | 8 |
| 45 | Kerman | E | 4 | 16 | 0.81 | 10% | 75 | 5% | 5 |
| 46 | Kerman | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 47 | Kerman | M | 4 | 16 | 0.70 | 12% | 60 | 20% | 6 |
| 48 | Kerman | H | 4 | 16 | 0.70 | 16% | 40 | 40% | 8 |
| 49 | Kerman | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 50 | Kerman | H | 4 | 16 | 0.70 | 16% | 40 | 40% | 8 |
| 51 | Hormozgan | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 52 | Hormozgan | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 53 | Hormozgan | M | 4 | 16 | 0.70 | 12% | 60 | 25% | 6 |
| 54 | Hormozgan | H | 4 | 16 | 0.70 | 18% | 35 | 45% | 8 |
| 55 | Hormozgan | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 56 | Hormozgan | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 57 | Hormozgan | M | 4 | 16 | 0.70 | 12% | 60 | 25% | 6 |
| 58 | Hormozgan | H | 4 | 16 | 0.70 | 18% | 35 | 45% | 8 |
| 59 | Hormozgan | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 60 | Hormozgan | H | 4 | 16 | 0.70 | 18% | 35 | 45% | 8 |
| 61 | Gilan | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 62 | Gilan | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 63 | Gilan | M | 4 | 16 | 0.70 | 12% | 60 | 25% | 6 |
| 64 | Gilan | H | 4 | 16 | 0.70 | 18% | 35 | 45% | 8 |
| 65 | Gilan | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 66 | Gilan | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 67 | Gilan | M | 4 | 16 | 0.70 | 12% | 60 | 25% | 6 |
| 68 | Gilan | H | 4 | 16 | 0.70 | 18% | 35 | 45% | 8 |
| 69 | Gilan | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 70 | Gilan | H | 4 | 16 | 0.70 | 18% | 35 | 45% | 8 |
| 71 | Mazandaran | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 72 | Mazandaran | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 73 | Mazandaran | M | 4 | 16 | 0.70 | 12% | 60 | 25% | 6 |
| 74 | Mazandaran | H | 4 | 16 | 0.70 | 18% | 35 | 45% | 8 |
| 75 | Mazandaran | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 76 | Mazandaran | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 77 | Mazandaran | M | 4 | 16 | 0.70 | 12% | 60 | 25% | 6 |
| 78 | Mazandaran | H | 4 | 16 | 0.70 | 18% | 35 | 45% | 8 |
| 79 | Mazandaran | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 80 | Mazandaran | H | 4 | 16 | 0.70 | 18% | 35 | 45% | 8 |
| 81 | Baluchestan | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 82 | Baluchestan | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 83 | Baluchestan | M | 4 | 16 | 0.70 | 12% | 60 | 25% | 6 |
| 84 | Baluchestan | H | 4 | 16 | 0.70 | 18% | 35 | 45% | 8 |
| 85 | Baluchestan | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 86 | Baluchestan | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 87 | Baluchestan | M | 4 | 16 | 0.70 | 12% | 60 | 25% | 6 |
| 88 | Baluchestan | H | 4 | 16 | 0.70 | 18% | 35 | 45% | 8 |
| 89 | Baluchestan | E | 4 | 16 | 0.80 | 10% | 75 | 5% | 5 |
| 90 | Baluchestan | H | 4 | 16 | 0.70 | 18% | 35 | 45% | 8 |

> **Persian — بخش ۴:** جدول کامل ۹۰ مرحله در بالا آمده است؛ همه اعداد با اسکریپت محاسبه شده‌اند. هر منطقه از الگوی آسان، آسان، متوسط، سخت، آسان، آسان، متوسط، سخت، آسان، سخت پیروی می‌کند و مرحله دهم هر منطقه باس آن منطقه است.

---

## 5. Retention analysis — why E,E,M,H

### 5.1 Why not E,M,H

Hard every 3rd level = 33% Hard density. In a 6-level session the player hits two Hard levels with only one Easy between them. Fail events cluster: failing L4, winning L5, failing L6 is the exact shape of a churn session — the player remembers the *last* fail, not the win in between. Two Easies are the minimum recovery buffer: the first Easy after a Hard is relief ("I can still win"), the second is confidence ("I'm good at this") before the next ramp. E,M,H also makes the *first* Hard arrive at L3 — too early; the player has had one Easy level of practice and no win streak to protect.

### 5.2 Why not E,E,E,H

Three Easies in a row is a boredom trough. A 4–6 level session can contain **zero** Hard levels — no peak, no memorable moment, no reason to retry for 3★, and no story to tell. It also wastes the session: the player spends 75% of their time on levels that teach nothing and threaten nothing. The Medium level matters precisely because it is the bridge — it re-introduces tension after the two Easies so the Hard does not feel like a jump scare.

### 5.3 Session shape

Pure gameplay per level is 10–17 s (model, §2.5). With win screens, chest popups, and navigation, effective time is ~25–30 s per level. A 2–5 minute session is therefore **4–8 levels = 1–2 full cycles = 1–2 Hard peaks per session**. That is the design working as intended: every session contains at least one peak, and every peak is followed by relief before the session ends.

This is the **peak–end rule** applied deliberately: people remember the most intense moment and the final moment. Here the Hard level is the peak and the Easy level(s) after it are the end — the player quits on a win, remembering a challenge overcome. A session that ends *on* a Hard fail is the churn case; the E,E after every H exists to make that case rare.

### 5.4 Where the player should feel the Hard level

- **Inside a session:** near the end, not the start. A player who opens the app should win twice before being challenged. The cycle guarantees this for any session that starts at a zone/cycle boundary, which is the common case (players resume at their current level).
- **Inside a zone:** positions 4 and 8 are the mid-zone peaks; position 10 is the boss. The player should feel the zone *escalate*: E,E (warm-up) → M (ramp) → H (peak) → E,E (recovery) → M (ramp) → H (peak) → E (breather) → H (boss).
- **Across the game:** the first Hard (L4) should feel like a *surprise* ("oh, this one is faster") and be won anyway; the first Band C Hard (L28) should feel like a *wall* the player has to respect; the finale (L90) should feel like a *test* the player has earned the right to take.

### 5.5 Zone-finale rule

**Yes — L10/20/…/90 are Hard.** Justification: (1) a chapter needs a climax; (2) the +100 chest and driver unlocks land immediately after the boss, so reward follows effort; (3) the two Easies opening the next zone are the relief *and* the onboarding for the new city. The alternative (finale = Easy, pure cycle) would make every zone end on a shrug and waste the chest timing. The cost — 27 Hard levels instead of 18 — is acceptable because Hard in Bands A–B is soft (§2.5); the player is not being asked to beat 27 walls, only 20 genuinely hard ones (Band C) plus 7 gentle ones.

> **Persian — بخش ۵: چرا آسان، آسان، متوسط، سخت:** اگر چرخه آسان، متوسط، سخت بود، مرحله سخت هر ۳ مرحله یک‌بار می‌آمد و باخت‌ها پشت سر هم می‌افتادند — دقیقاً همان شکلی که بازیکن را فراری می‌دهد. اگر آسان، آسان، آسان، سخت بود، جلسه بازی ممکن بود هیچ مرحله سختی نداشته باشد؛ یعنی بدون اوج، بدون خاطره، بدون دلیل برای برگشتن. دو مرحله آسان بعد از هر سخت، جبران و اعتمادبه‌نفس می‌سازند. یک چرخه کامل حدود یک دقیقه گیم‌پلی خالص است؛ یک جلسه ۲ تا ۵ دقیقه‌ای یعنی ۱ تا ۲ چرخه کامل و ۱ تا ۲ اوج سختی در هر جلسه. طبق قانون «اوج و پایان»، بازیکن باید جلسه را با برد تمام کند و اوج سختی را به یاد داشته باشد. مرحله پایانی هر منطقه سخت است چون هر فصل نیاز به اوج دارد و صندوق و آنلاک راننده دقیقاً بعد از باس می‌رسند.

---

## 6. Risks and what to measure

### 6.1 Levels that will kill retention if mistuned

| Level(s) | Why it matters | Target metric (playtest) | If it misses |
|---|---|---|---|
| **L1–4 (first session)** | Decides D1 retention. L1 must be trivially winnable; L4 is the first Hard and must not fail a new player. | L1 completion ≥ 98%, L1 3★ ≥ 90%; L4 P(win) ≥ 98% | Slow Easy spawn further (×1.25) or cut L4 queue to 5 |
| **L11 (first VIP / 3-colour / hurried)** | First mechanic jump *and* first zone opener. Must stay Easy. | P(win) ≥ 98%, VIP noticed (tap rate on VIPs ≈ tap rate on normals) | Drop hurried to 0% on L11–12 only |
| **L26 (first timer / 4-colour)** | Two new pressures at once (timer + 4th colour). Easy by design (75 s timer). | Timer-expiry rate ≤ 3% | Raise Easy timer to 90 s |
| **L90 (finale)** | The last impression. Must be the hardest level, but winnable. | P(win) 85–92%, P(3★) 30–40% | If P(win) < 80%: hurried 45% → 40% or timer 35 s → 40 s |
| **All Band C Hard** | The fail engine of the game. Too easy = boring; too hard = churn. | P(lose) 5–10% | See knobs below |

### 6.2 The killer metric

**Quit-after-fail rate:** the % of players who close the game within 60 seconds of failing a Hard level. This single number decides whether the Hard tier is tuned right. Target: < 15%. If it is higher, the problem is almost never the Hard level itself — it is that the player *arrived* at it frustrated (too few Easies before it) or that the fail felt unfair (timer expiry with lives remaining, or a hurried passenger leaving with no warning). Measure it per Hard level, not in aggregate.

### 6.3 Per-level telemetry to log (for the tuning pass)

Attempts-to-pass distribution, fail rate, lives lost per attempt, 3★ rate, timer-expiry rate, hurried-passenger miss rate, and quit-after-fail rate. Minimum sample before tuning any level: 200 attempts.

### 6.4 Calibration knobs, in priority order

1. **Hurried rate ±5 pts** — the most surgical knob; affects pressure without touching the clock.
2. **Timer ±5 s** — second knob; only in Band C.
3. **Max on screen ±1** — affects misclick pressure directly.
4. **Spawn multiplier ±0.05** — coarse; avoid below the 0.7 s floor (it does nothing there).
5. **Do NOT touch targets (8/12/16)** without a GDD amendment — they are locked, and §3a shows the gain would be small anyway.

> **Persian — بخش ۶: ریسک‌ها و چیزی که باید اندازه گرفت:** خطرناک‌ترین مرحله‌ها: ۱ تا ۴ (جلسه اول، ماندگاری روز اول را تعیین می‌کند؛ مرحله ۱ باید تقریباً همیشه برده شود)، ۱۱ (اولین VIP و ۳ رنگ — باید آسان بماند)، ۲۶ (اولین تایمر و ۴ رنگ — نرخ تمام‌شدن تایمر زیر ۳٪)، ۹۰ (فینال — سخت‌ترین مرحله ولی بردنی، برد ۸۵ تا ۹۲٪)، و همه مرحله‌های سخت باند C (نرخ باخت ۵ تا ۱۰٪). مهم‌ترین معیار: درصد بازیکنانی که تا ۶۰ ثانیه بعد از باخت در یک مرحله سخت، بازی را می‌بندند — هدف زیر ۱۵٪. دستگیره‌های تنظیم به ترتیب اولویت: نرخ عجول، تایمر، اندازه صف، ضریب اسپاون؛ هدف مراحل هرگز بدون اصلاحیه GDD عوض نمی‌شود.

---

## 7. Disagreements, open questions, and implementation notes

### 7.1 Disagreements with locked inputs

1. **"60 s timer" for L26–90 (UI-PACK) vs tier-varied timer (75/60/40/35).** The GDD sets *no* timer duration — 60 s was the builder's choice. I treat 60 s as the Medium/base value and vary it by tier. This reinterprets the UI-PACK line rather than contradicting the GDD. If the coordinator wants the literal reading (60 s on every Band C level), the Hard tier loses its only clock lever and Band C Hard P(lose) falls from ~8% to ~5% — the tier still works, but is softer.
2. **Spawn floor.** I rule the 0.7 s floor **absolute** (after the tier multiplier). The alternative — floor applies to the base formula only, letting Hard reach 0.595 s — was rejected because UI-PACK states late levels are "at the 0.7 s floor". If the builder prefers the alternative, L51–90 Hard gains ~0.1 s faster spawns and the late escalation in §3d becomes unnecessary.
3. **No GDD amendment for targets.** Deliberate (§3a). The coordinator may overrule this if playtesting demands it, but the modelled gain is small.

### 7.2 Open questions for the builder / QA (must be answered before implementation)

1. **What exactly counts as a wrong tap?** GDD §5 says a wrong tap costs 1 life but never defines the trigger in a tap-passenger-to-matching-bus game. My model assumes (a) fat-finger misclicks and (b) taps on a passenger whose bus is full/departing. The builder must confirm the trigger; if (b) is not a wrong tap, Hard levels are slightly easier than modelled.
2. **Does a hurried passenger leaving cost a life?** GDD-literal reading: no (only wrong taps cost lives). If the builder implements "leaving = angry = −1 life", Hard hurried rates must come down ~10 pts across the board — recompute before shipping.
3. **maxOnScreen:** GDD §12 Inspector default is 6. This table needs up to 8 (Band C Hard). Make it a per-level parameter, not a global.
4. **Bus +40 coins:** GDD §5 lists both "+40 per full bus departure" and "+10 per passenger". If both apply, boarding coins double. The economy senior must resolve this — my economy note below uses the passenger-only reading.
5. **Hurried passenger dwell time:** I assume ~4 s on screen before leaving. The builder should expose this as a tunable; if it is 3 s, Hard hurried rates are effectively +5 pts harder.

### 7.3 Economy flag for the economy senior (not my decision — flagging only)

Extending 50 → 90 levels roughly **2.6× the free coins from level play** (script-computed, passenger model, before Daily Reward / chests beyond L50):

| | 50 levels | 90 levels |
|---|---:|---:|
| Win rewards (50 + 10×L) | 15,250 | 45,450 |
| Chests (+100 every 5) | 1,000 | 1,800 |
| Boarding (target × 10) | 6,600 | 13,000 |
| VIP extra (+15 each) | 1,034 | 2,263 |
| **Total** | **23,884** | **62,513** |

The 50-level economy (collection total 15,750) is broken by this extension: the full collection becomes affordable ~2.6× faster, and the 2,075-coin collection gap disappears entirely. The economy senior must re-balance — options include raising collection prices, adding coin sinks, or flattening the win-reward curve after L50. **I do not decide this; I flag it as the largest cross-team consequence of the 90-level order.** (If the +40-per-bus reading applies, add a further ~13,000 coins at 90 levels.)

> **Persian — بخش ۷: اختلاف‌نظرها و سؤال‌های باز:** (۱) تایمر ۶۰ ثانیه‌ای قفل‌شده به‌عنوان مقدار پایه متوسط در نظر گرفته شده و بر اساس درجه تغییر می‌کند؛ GDD مدتی تعیین نکرده است. (۲) کف اسپاون ۰٫۷ ثانیه مطلق فرض شده است. (۳) هیچ اصلاحیه‌ای برای هدف مراحل پیشنهاد نمی‌شود. سؤال‌های باز برای سازنده: تپ اشتباه دقیقاً چیست؟ آیا رفتن مسافر عجول جان کم می‌کند؟ سقف مسافر روی صفحه (۶ در GDD) باید تا ۸ برسد. ابهام سکه +۴۰ اتوبوس پر باید حل شود. هشدار اقتصادی: ۹۰ مرحله به‌جای ۵۰ مرحله، حدود ۲٫۶ برابر سکه رایگان می‌دهد (۶۲٬۵۱۳ در برابر ۲۳٬۸۸۴) و اقتصاد ۵۰مرحله‌ای را به هم می‌زند — اقتصاددان تیم باید دوباره بالانس کند.

---

## 8. Pillowfort handover (for the coordinator)

Send as a conversational edit to the running Pillowfort task (do not start a new project):

1. **The pattern rule:** every 10-level city zone follows E,E,M,H,E,E,M,H,E,H. Zone openers (L1, 11, 21, …, 81) are always Easy; zone finales (L10, 20, …, 90) are always Hard (boss).
2. **The full table in §4** as the per-level parameters (colours, target, spawn, VIP, timer, hurried, max on screen). Pillowfort must store these per level, not compute difficulty from the level number alone.
3. **Mechanics to confirm in the build:** hurried passengers leave after ~4 s if untapped and cost no life; VIP passengers pay 25; timer only from L26 (75/60/40/35 by tier); max on screen up to 8 on Band C Hard.
4. **Acceptance:** L1 winnable with no instructions (GDD §4 golden rule); L4 Hard wins but costs a life sometimes; L26 shows a 75 s timer; L90 is the hardest level and shows a 35 s timer.

**Files:** this analysis (`senior-designer.md`) + generator (`build_table.py`) + script output (`table_output.txt`), all in `~/workspace/zingplay/level-design-90/`.

> **Persian — بخش ۸: تحویل به Pillowfort:** به‌صورت ویرایش مکالمه‌ای (نه پروژه جدید) ارسال شود: (۱) قانون الگو: هر منطقه ۱۰مرحله‌ای آسان، آسان، متوسط، سخت، آسان، آسان، متوسط، سخت، آسان، سخت است؛ شروع منطقه همیشه آسان و پایان آن همیشه سخت (باس). (۲) جدول کامل بخش ۴ به‌عنوان پارامتر هر مرحله. (۳) مسافر عجول بعد از حدود ۴ ثانیه می‌رود و جان کم نمی‌کند؛ تایمر فقط از مرحله ۲۶؛ سقف صفحه تا ۸ نفر در سخت باند C. (۴) پذیرش: مرحله ۱ بدون آموزش بردنی باشد؛ مرحله ۴ سخت ولی بردنی؛ مرحله ۲۶ تایمر ۷۵ ثانیه‌ای نشان دهد؛ مرحله ۹۰ سخت‌ترین مرحله با تایمر ۳۵ ثانیه‌ای باشد.

---

## A2. Senior Technical / Pillowfort Lead

# Bus Rush — Level Design 90: Senior Technical / Pillowfort Lead Analysis

**Role:** Senior Technical / Pillowfort Lead (ZingPlay senior team)
**Scope:** Game 01 — Bus Rush, 90-level structure. This section covers SPEC FORMAT, DELIVERY PLAN, ACCEPTANCE CHECKS, PILLOWFORT RISKS, and DONE DEFINITION.
**Companion sections (parallel seniors):** Game Designer defines the exact tier parameters (E/M/H numbers) and the complete 90-level table. This section is written to be consistent with a table-driven spec — it specifies the FORMAT and the DELIVERY METHOD, using the locked band parameters as working examples.
**Status of numbers in this document:** Band parameters below are LOCKED (from GDD §5–§6 + user decisions). Tier parameters (what makes an E level different from an M or H level inside a band) are marked **[PENDING — Game Designer]** wherever they appear. Do NOT fill them in from taste; the table that goes to Pillowfort must carry the designer's final numbers.
**Do NOT send anything to Pillowfort from this document. Do NOT write code.**

---

# تحلیل فنی ارشد / لید پیلوفورت — طراحی مرحله‌های ۹۰ تایی بازی Bus Rush

**نقش:** لید فنی ارشد / پیلوفورت (تیم ارشد زینگ‌پلی)
**دامنه:** بازی ۰۱ — Bus Rush، ساختار ۹۰ مرحله‌ای. این بخش قالب مشخصات، طرح تحویل، چک‌های پذیرش، ریسک‌های پیلوفورت و تعریف «تمام‌شده» را پوشش می‌دهد.
**بخش‌های همراه (ارشدهای موازی):** طراح بازی پارامترهای دقیق هر درجه سختی (اعداد E/M/H) و جدول کامل ۹۰ مرحله را تعریف می‌کند. این بخش با یک مشخصات جدول‌محور سازگار نوشته شده — قالب و روش تحویل را مشخص می‌کند و از پارامترهای قفل‌شدهٔ باند به‌عنوان مثال‌های کاری استفاده می‌کند.
**وضعیت اعداد این سند:** پارامترهای باند زیر قفل‌شده‌اند (از GDD بخش ۵–۶ + تصمیم‌های کاربر). پارامترهای درجه سختی (تفاوت مرحلهٔ آسان با متوسط و سخت درون یک باند) هرجا آمده با برچسب **[در انتظار — طراح بازی]** مشخص شده‌اند. آن‌ها را از روی سلیقه پر نکنید؛ جدولی که به پیلوفورت می‌رسد باید اعداد نهایی طراح را داشته باشد.
**از روی این سند چیزی به پیلوفورت نفرستید. کد ننویسید.**

---

## 0. Locked inputs this section is built on / ورودی‌های قفل‌شده

| Item / مورد | Locked value / مقدار قفل‌شده |
|---|---|
| Total levels / تعداد مراحل | 90 = 9 zones × 10 |
| Zones / منطقه‌ها | Tehran 1–10, Isfahan 11–20, Shiraz 21–30, Tabriz 31–40, Kerman 41–50, Hormozgan 51–60, Gilan 61–70, Mazandaran 71–80, Baluchestan 81–90 (finale) |
| Difficulty cycle / چرخه سختی | Repeating 4-level cycle E, E, M, H — cycle position = (level − 1) mod 4: 0=E, 1=E, 2=M, 3=H. So L1=E, L2=E, L3=M, L4=H, L5=E … L11=M, L14=E, L26=E, L27=M, L50=E, L90=E |
| Band L1–10 | 2 colours, target 8, no VIP, no timer, no hurried passengers |
| Band L11–25 | 3 colours, target 12, VIP from L11 (~12% spawn, +25 coins), hurried passengers |
| Band L26–90 | 4 colours, target 16, 60s timer, spawn interval 1.6s − 0.02/level, floor 0.7s |
| Core rules / قوانین اصلی | Tap-only; bus capacity 4, departs at 4 (+40 coins); normal passenger +10, VIP +25; win reward 50 + 10×level; 3 lives, wrong tap −1 life; stars by lives remaining (3/2/1); chest every 5 levels (+100 coins) |
| Build target / هدف ساخت | Existing Pillowfort project https://labs.google.com/pillowfort/game/3ef14964-071e-461c-bab5-382f6d9d9ffb — conversational edits ONLY, never a new prompt |

**Spawn interval — formula locked here (see §6 disagreement note):** spawn(level) = max(0.7, 1.6 − 0.02 × (level − 1)) seconds. Worked values: L1=1.60, L11=1.40, L26=1.10, L46=0.70 (floor reached), L47–90=0.70. The GDD wording ("1.6s start, 0.02 less per level") is ambiguous between (level−1) and (level); this document fixes (level−1) so L1 is exactly 1.60s. If the designer intended the other reading, the table governs — but the table must then be regenerated, not hand-edited in Pillowfort.

**فرمول فاصله اسپاون — در اینجا قفل می‌شود (نکته اختلاف در بخش ۶ را ببینید):** spawn(level) = max(0.7, 1.6 − 0.02 × (level − 1)) ثانیه. مقادیر نمونه: L1=1.60، L11=1.40، L26=1.10، L46=0.70 (رسیدن به کف)، L47 تا 90 = 0.70. عبارت GDD («از ۱٫۶ ثانیه شروع، هر مرحله ۰٫۰۲ کمتر») بین (level−1) و (level) مبهم است؛ این سند (level−1) را ثابت می‌کند تا L1 دقیقاً ۱٫۶۰ ثانیه باشد. اگر طراح خوانش دیگر را می‌خواست، جدول حاکم است — اما جدول باید دوباره ساخته شود، نه اینکه در پیلوفورت دستی اصلاح شود.

---

## 1. SPEC FORMAT — How the 90-level table must be written for Pillowfort
## ۱. قالب مشخصات — جدول ۹۰ مرحله باید چگونه برای پیلوفورت نوشته شود

### 1.1 The rule: data, not prose / قانون: داده، نه نثر

Pillowfort is a generative builder. A prose description ("difficulty rises gradually", "later levels are harder", "VIPs appear sometimes") WILL be invented around — it has already done exactly this twice (combo system invented; VIPs in Level 1). The level design must therefore reach Pillowfort as **a strict data table that the builder implements row by row**, plus guard clauses that are repeated verbatim in every part. No sentence in the spec may describe difficulty in words. Every difficulty claim must be a number in a table cell.

پیلوفورت یک سازندهٔ مولد است. توصیف نثری («سختی به‌تدریج بالا می‌رود»، «مراحل بعدی سخت‌ترند»، «VIPها گاهی ظاهر می‌شوند») حتماً دور زده می‌شود — این کار را دقیقاً دو بار کرده است (سیستم کمبو اختراع شد؛ VIP در مرحله ۱ آمد). پس طراحی مرحله باید به‌صورت **جدول دادهٔ سخت‌گیرانه که سازنده سطر‌به‌سطر پیاده می‌کند** به پیلوفورت برسد، به‌علاوهٔ بندهای محافظ که در هر بخش عیناً تکرار می‌شوند. هیچ جمله‌ای در مشخصات نباید سختی را با کلمات توصیف کند. هر ادعای سختی باید یک عدد در یک سلول جدول باشد.

### 1.2 The table schema (exact columns, exact order) / طرح جدول (ستون‌ها و ترتیب دقیق)

Every row has exactly these 9 columns, in this order. No extra columns, no merged cells, no footnotes inside the table.

| # | Column / ستون | Format / قالب | Example / مثال |
|---|---|---|---|
| 1 | `level` | Integer 1–90 | `26` |
| 2 | `zone` | Zone name, English | `Kerman` |
| 3 | `difficulty` | One letter only: `E`, `M`, or `H` | `E` |
| 4 | `colours` | Integer: 2, 3, or 4 | `4` |
| 5 | `target` | Integer passengers to win | `16` |
| 6 | `spawn_s` | Seconds, 2 decimals | `1.10` |
| 7 | `vip` | `NO` or `YES 12%` | `YES 12%` |
| 8 | `timer_s` | `NO` or integer seconds | `60` |
| 9 | `hurried` | `NO` or `YES` | `YES` |

**Tier-parameter columns — [PENDING — Game Designer]:** The designer defines what E/M/H changes *inside* a band. If the designer's tier definition needs extra numbers (e.g. hurried-passenger share, queue size, VIP share per tier, wrong-tap tolerance), they are added as extra columns **at the end** of the schema (columns 10+), never by redefining columns 1–9, and every row must carry a value in every column — no blanks, no "same as above", no dashes. If the designer decides E/M/H differs only by target/spawn (i.e. the tier IS the numbers in columns 5–6), then no extra columns are added and this paragraph is struck from the delivery text.

**ستون‌های پارامتر درجه سختی — [در انتظار — طراح بازی]:** طراح تعریف می‌کند E/M/H *درون* یک باند چه چیزی را تغییر می‌دهد. اگر تعریف درجه به اعداد اضافه نیاز داشت (مثلاً سهم مسافر عجول، اندازه صف، سهم VIP در هر درجه، تحمل تپ اشتباه)، آن‌ها به‌عنوان ستون‌های اضافه **در انتهای** طرح اضافه می‌شوند (ستون ۱۰ به بعد)، هرگز با بازتعریف ستون‌های ۱ تا ۹، و هر سطر باید در هر ستون مقداری داشته باشد — بدون خانه خالی، بدون «مثل بالا»، بدون خط تیره. اگر طراح تصمیم گرفت E/M/H فقط با هدف/اسپاون تفاوت دارد (یعنی خود درجه همان اعداد ستون‌های ۵–۶ است)، ستون اضافه‌ای نمی‌آید و این پاراگراف از متن تحویل حذف می‌شود.

**Worked example rows (band parameters only — tier numbers pending):**

```
level | zone     | difficulty | colours | target | spawn_s | vip      | timer_s | hurried
1     | Tehran   | E          | 2       | 8      | 1.60    | NO       | NO      | NO
2     | Tehran   | E          | 2       | 8      | 1.58    | NO       | NO      | NO
3     | Tehran   | M          | 2       | 8      | 1.56    | NO       | NO      | NO   <- tier cols [PENDING]
4     | Tehran   | H          | 2       | 8      | 1.54    | NO       | NO      | NO   <- tier cols [PENDING]
11    | Isfahan  | M          | 3       | 12     | 1.40    | YES 12%  | NO      | YES
26    | Shiraz   | E          | 4       | 16     | 1.10    | YES 12%  | 60      | YES
90    | Baluchestan | E     | 4       | 16     | 0.70    | YES 12%  | 60      | YES
```

Note L3/L4 differ from L1/L2 ONLY in the `difficulty` letter until the designer supplies tier numbers — that is precisely why the tier columns must exist before delivery. A table where E/M/H rows are identical in every numeric column is a table Pillowfort will "smooth" into a flat curve. **Do not deliver the table until every E/M/H row differs from its neighbours in at least one numeric column.**

توجه: L3/L4 تا وقتی طراح اعداد درجه را نداده، فقط در حرف `difficulty` با L1/L2 تفاوت دارند — دقیقاً به همین دلیل ستون‌های درجه باید پیش از تحویل وجود داشته باشند. جدولی که سطرهای E/M/H آن در همهٔ ستون‌های عددی یکسان باشند، جدولی است که پیلوفورت آن را به یک منحنی تخت «هموار» می‌کند. **جدول را تا وقتی هر سطر E/M/H دست‌کم در یک ستون عددی با همسایه‌هایش تفاوت ندارد، تحویل ندهید.**

### 1.3 The DO NOT ADD list (read verbatim into every part) / فهرست «اضافه نکن» (در هر بخش عیناً خوانده شود)

This list is pasted at the top of EVERY delivery part (§2). It exists because Pillowfort has already invented each of these categories once.

- NO combo system. The combo system was invented in the first build and is being REMOVED in the current UI edit — do not re-add it, in any form, under any name (no streak bonus, no multiplier, no chain reward).
- NO new currencies. Coins only. No gems-as-currency, no tickets, no energy, no keys.
- NO changed prices. Shop prices, bus prices, Remove Ads 49,000 Toman, coin packs — exactly as in UI-PACK.md. Do not "rebalance" them.
- NO renamed title. The game is "Bus Rush", brand "ZingPlay". Not "Tehran Transit Jam" or any other name.
- NO new features. No new power-ups, no new game modes, no new screens, no new mechanics. This edit changes ONLY the level table (90 rows) and nothing else.
- NO changed core rules. Bus capacity stays 4, depart reward stays +40, normal +10, VIP +25, win reward 50 + 10×level, 3 lives, wrong tap −1 life, stars by lives remaining, chest every 5 levels +100 coins.
- NO "smoothing". Do not average, interpolate, or round the table values. Implement each row exactly as written, including rows that look "too easy" or "too hard" next to their neighbours — the E,E,M,H cycle is intentional.

این فهرست در بالای **هر** بخش تحویل (§۲) چسبانده می‌شود. دلیل وجودش این است که پیلوفورت هر یک از این دسته‌ها را یک بار اختراع کرده است.

- بدون سیستم کمبو. سیستم کمبو در ساخت اول اختراع شد و در ویرایش فعلی UI در حال حذف است — آن را به هیچ شکل و با هیچ نامی دوباره اضافه نکنید (بدون پاداش زنجیره‌ای، بدون ضریب، بدون پاداش متوالی).
- بدون ارز جدید. فقط سکه. بدون جم به‌عنوان ارز، بدون بلیت، بدون انرژی، بدون کلید.
- بدون تغییر قیمت. قیمت‌های فروشگاه، قیمت اتوبوس‌ها، حذف تبلیغات ۴۹٬۰۰۰ تومان، بسته‌های سکه — دقیقاً مطابق UI-PACK.md. آن‌ها را «متعادل» نکنید.
- بدون تغییر نام. بازی «Bus Rush» است، برند «ZingPlay». نه «Tehran Transit Jam» و نه هیچ نام دیگر.
- بدون ویژگی جدید. بدون پاورآپ جدید، بدون حالت بازی جدید، بدون صفحه جدید، بدون مکانیک جدید. این ویرایش فقط جدول مراحل (۹۰ سطر) را تغییر می‌دهد و هیچ چیز دیگر را نه.
- بدون تغییر قوانین اصلی. ظرفیت اتوبوس ۴ می‌ماند، پاداش حرکت +۴۰، عادی +۱۰، VIP +۲۵، پاداش برد 50 + 10×level، ۳ جان، تپ اشتباه −۱ جان، ستاره بر اساس جان باقی‌مانده، صندوق هر ۵ مرحله +۱۰۰ سکه.
- بدون «هموارسازی». مقادیر جدول را میانگین نگیرید، درون‌یابی نکنید، گرد نکنید. هر سطر را دقیقاً همان‌طور که نوشته شده پیاده کنید، حتی سطرهایی که کنار همسایه‌هایشان «خیلی آسان» یا «خیلی سخت» به نظر می‌رسند — چرخهٔ E,E,M,H عمدی است.

### 1.4 Verbatim guard clauses (feature gating — repeat in every part) / بندهای محافظ عین‌به‌عین (درب‌های ویژگی — در هر بخش تکرار شود)

Paste these four lines verbatim at the top of every delivery part, after the DO NOT ADD list. They are the gating rules that already failed once (VIPs in Level 1) and must be checkable per level in acceptance (§3).

1. `VIP passengers appear ONLY in levels 11–90. Levels 1–10 have ZERO VIP passengers. VIP pays +25 coins and spawns ~12% of the time in levels 11–90.`
2. `The countdown timer appears ONLY in levels 26–90, and is ALWAYS 60 seconds. Levels 1–25 have NO timer.`
3. `The 4th passenger colour (yellow) appears ONLY in levels 26–90. Levels 1–10 use 2 colours (red, blue). Levels 11–25 use 3 colours (red, blue, green).`
4. `Hurried passengers (passengers who walk faster and leave sooner) appear ONLY in levels 11–90. Levels 1–10 have NO hurried passengers.`

این چهار خط را عیناً در بالای هر بخش تحویل، بعد از فهرست «اضافه نکن» بچسبانید. این‌ها قوانین درب ویژگی هستند که یک بار شکست خورده‌اند (VIP در مرحله ۱) و باید در پذیرش (§۳) برای هر مرحله قابل‌بررسی باشند.

1. «مسافران VIP فقط در مراحل ۱۱ تا ۹۰ ظاهر می‌شوند. مراحل ۱ تا ۱۰ هیچ مسافر VIP ندارند. VIP ‏+۲۵ سکه می‌دهد و در مراحل ۱۱ تا ۹۰ حدود ۱۲٪ اسپاون می‌شود.»
2. «تایمر شمارش معکوس فقط در مراحل ۲۶ تا ۹۰ ظاهر می‌شود و همیشه ۶۰ ثانیه است. مراحل ۱ تا ۲۵ تایمر ندارند.»
3. «رنگ چهارم مسافر (زرد) فقط در مراحل ۲۶ تا ۹۰ ظاهر می‌شود. مراحل ۱ تا ۱۰ دو رنگ (قرمز، آبی) دارند. مراحل ۱۱ تا ۲۵ سه رنگ (قرمز، آبی، سبز) دارند.»
4. «مسافران عجول (مسافرانی که سریع‌تر راه می‌روند و زودتر می‌روند) فقط در مراحل ۱۱ تا ۹۰ ظاهر می‌شوند. مراحل ۱ تا ۱۰ مسافر عجول ندارند.»

---

## 2. DELIVERY PLAN — How the table reaches Pillowfort
## ۲. طرح تحویل — جدول چگونه به پیلوفورت می‌رسد

### 2.1 Sequencing rule (non-negotiable) / قانون ترتیب (غیرقابل مذاکره)

1. **This edit goes AFTER browser task 200bb071 finishes.** That task is mid-flight doing (1) UI rebuild from the art pack, (2) in-game art + broken-image fixes, (3) VIP L11+ only + remove combo + exact coin math, plus the full-page redesign and the 9-zone/90-level structure. Do NOT interleave the level-table edit with it — two concurrent conversational edits to the same project risk one overwriting the other, and Pillowfort gives no merge or diff.
2. **ONE separate conversational edit** in the existing project https://labs.google.com/pillowfort/game/3ef14964-071e-461c-bab5-382f6d9d9ffb — using the conversational edit box. **NEVER a new prompt.** A new prompt REPLACES the current game; the whole UI rebuild would be lost.
3. **Split into 3 parts** (the 90-row table is too long for one paste): Part A = zones 1–3 (levels 1–30, Tehran/Isfahan/Shiraz), Part B = zones 4–6 (levels 31–60, Tabriz/Kerman/Hormozgan), Part C = zones 7–9 (levels 61–90, Gilan/Mazandaran/Baluchestan). After EACH part, the browser waits for Pillowfort's confirmation reply and confirms the part was accepted before sending the next part (per the skill: "send the full GDD as pasted text in parts when one paste is too long and confirm each part was accepted").
4. **Prerequisite:** the Game Designer's final 90-row table (with tier numbers filled in) must be in hand before Part A is sent. If the table is not final, send NOTHING — a partial table invites Pillowfort to invent the rest.
5. **Record the exact edit text sent** for each part (per the skill) in the coordinator's delivery log, so a later audit can tell what was asked vs. what was built.

۱. **این ویرایش بعد از تمام‌شدن تسک مرورگر 200bb071 انجام می‌شود.** آن تسک در حال انجام است: (۱) بازسازی UI از پک آرت، (۲) آرت داخل بازی + رفع تصاویر خراب، (۳) VIP فقط از L11 + حذف کمبو + ریاضی دقیق سکه، به‌علاوهٔ بازطراحی کامل صفحات و ساختار ۹ منطقه/۹۰ مرحله. ویرایش جدول مرحله را با آن قاطی نکنید — دو ویرایش هم‌زمان روی یک پروژه ریسک بازنویسی یکدیگر را دارد و پیلوفورت merge یا diff ندارد.
۲. **یک ویرایش جداگانهٔ محاوره‌ای** در پروژهٔ موجود https://labs.google.com/pillowfort/game/3ef14964-071e-461c-bab5-382f6d9d9ffb — با جعبهٔ ویرایش محاوره‌ای. **هرگز پرامپت جدید ندهید.** پرامپت جدید بازی فعلی را جایگزین می‌کند؛ کل بازسازی UI از دست می‌رود.
۳. **تقسیم به ۳ بخش** (جدول ۹۰ سطری برای یک paste خیلی طولانی است): بخش A = منطقه‌های ۱ تا ۳ (مراحل ۱ تا ۳۰، تهران/اصفهان/شیراز)، بخش B = منطقه‌های ۴ تا ۶ (مراحل ۳۱ تا ۶۰، تبریز/کرمان/هرمزگان)، بخش C = منطقه‌های ۷ تا ۹ (مراحل ۶۱ تا ۹۰، گیلان/مازندران/بلوچستان). بعد از **هر** بخش، مرورگر منتظر پاسخ تأیید پیلوفورت می‌ماند و پیش از فرستادن بخش بعد، پذیرش آن بخش را تأیید می‌کند (طبق اسکیل: «وقتی یک paste خیلی طولانی است، GDD کامل را به‌صورت متن در بخش‌هایی بفرستید و پذیرش هر بخش را تأیید کنید»).
۴. **پیش‌نیاز:** جدول نهایی ۹۰ سطری طراح بازی (با اعداد درجه پر شده) باید پیش از فرستادن بخش A در دست باشد. اگر جدول نهایی نیست، هیچ چیز نفرستید — جدول ناقص پیلوفورت را دعوت می‌کند بقیه را اختراع کند.
۵. **متن دقیق ویرایش فرستاده‌شده** برای هر بخش را در لاگ تحویل هماهنگ‌کننده ثبت کنید (طبق اسکیل)، تا ممیزی بعدی بتواند بگوید چه چیزی خواسته شد و چه چیزی ساخته شد.

### 2.2 Exact edit text — Part A (levels 1–30) / متن دقیق ویرایش — بخش A (مراحل ۱ تا ۳۰)

> **Edit — Level table Part A (levels 1–30 of 90). This is part 1 of 3. Implement EXACTLY the table below. Do not change any other part of the game.**
>
> DO NOT ADD: no combo system (no streak bonus, no multiplier, no chain reward — the combo system is being removed, never re-add it); no new currencies (coins only); no changed prices; do not rename the game (it is "Bus Rush", brand "ZingPlay"); no new features, power-ups, modes, screens or mechanics; no changed core rules (bus capacity 4, depart +40 coins, normal passenger +10, VIP +25, win reward 50 + 10×level, 3 lives, wrong tap −1 life, stars by lives remaining, chest every 5 levels +100 coins); do not smooth, average, interpolate or round the table — implement each row exactly, including rows that look too easy or too hard next to their neighbours. The E,E,M,H cycle is intentional.
>
> FEATURE GATING (exact rules, no exceptions):
> 1. VIP passengers appear ONLY in levels 11–90. Levels 1–10 have ZERO VIP passengers. VIP pays +25 coins and spawns ~12% of the time in levels 11–90.
> 2. The countdown timer appears ONLY in levels 26–90, and is ALWAYS 60 seconds. Levels 1–25 have NO timer.
> 3. The 4th passenger colour (yellow) appears ONLY in levels 26–90. Levels 1–10 use 2 colours (red, blue). Levels 11–25 use 3 colours (red, blue, green).
> 4. Hurried passengers appear ONLY in levels 11–90. Levels 1–10 have NO hurried passengers.
>
> LEVEL TABLE — PART A (levels 1–30). Columns: level | zone | difficulty | colours | target | spawn_s | vip | timer_s | hurried. [TIER COLUMNS PENDING — Game Designer: append tier columns here before sending; see coordinator file bus-rush-level-design-90.md]
>
> [PASTE ROWS 1–30 HERE from the designer's final table]
>
> After implementing Part A, reply confirming: (a) all 30 rows are implemented exactly as written, (b) no combo system exists anywhere in the game, (c) levels 1–10 have no VIP, no timer, no hurried passengers and only 2 colours. Then wait — I will send Part B next. Do NOT invent levels 31–90 yourself.

### 2.3 Exact edit text — Part B (levels 31–60) / متن دقیق ویرایش — بخش B (مراحل ۳۱ تا ۶۰)

> **Edit — Level table Part B (levels 31–60 of 90). This is part 2 of 3. Part A (levels 1–30) is already implemented — do not change it. Implement EXACTLY the table below. Do not change any other part of the game.**
>
> [Repeat the DO NOT ADD list and the 4 FEATURE GATING lines verbatim from Part A.]
>
> LEVEL TABLE — PART B (levels 31–60). Columns: level | zone | difficulty | colours | target | spawn_s | vip | timer_s | hurried. [TIER COLUMNS as in Part A]
>
> [PASTE ROWS 31–60 HERE from the designer's final table]
>
> After implementing Part B, reply confirming: (a) all 30 rows are implemented exactly as written, (b) levels 31–60 keep 4 colours, target 16, 60s timer, VIP ~12% and hurried passengers, (c) Part A rows are unchanged. Then wait — I will send Part C next. Do NOT invent levels 61–90 yourself.

### 2.4 Exact edit text — Part C (levels 61–90) / متن دقیق ویرایش — بخش C (مراحل ۶۱ تا ۹۰)

> **Edit — Level table Part C (levels 61–90 of 90). This is part 3 of 3 — the final part. Parts A and B are already implemented — do not change them. Implement EXACTLY the table below. Do not change any other part of the game.**
>
> [Repeat the DO NOT ADD list and the 4 FEATURE GATING lines verbatim from Part A.]
>
> LEVEL TABLE — PART C (levels 61–90). Columns: level | zone | difficulty | colours | target | spawn_s | vip | timer_s | hurried. [TIER COLUMNS as in Part A]
>
> [PASTE ROWS 61–90 HERE from the designer's final table]
>
> Level 90 is the FINALE (Baluchestan — Lipar pink beach, Martian mountains). It must be the hardest-feeling level in the game within the locked band (4 colours, target 16, 60s timer, spawn 0.70s) — implement its tier as H with the designer's hardest tier numbers. After implementing Part C, reply confirming: (a) all 30 rows are implemented exactly as written, (b) all 90 levels now exist in the LevelSelect (9 zones × 10 levels, winding path, zone landmark cards: Tehran Milad+Azadi, Isfahan Si-o-se-pol, Shiraz Persepolis, Tabriz Blue Mosque, Kerman Arg-e Bam, Hormozgan Portuguese Castle, Gilan Masouleh, Mazandaran Caspian, Baluchestan Lipar/Martian mountains), (c) no combo system exists anywhere in the game. Then the level table is complete — do not add anything further.

### 2.5 Confirmation step after each part / مرحلهٔ تأیید بعد از هر بخش

After sending a part, the browser does NOT send the next part until Pillowfort's reply is read and it contains an explicit confirmation of that part's rows. If Pillowfort's reply is vague ("Done!", "Updated!") with no row confirmation, the browser asks once: *"Please confirm the exact rows you implemented for levels X–Y: list each level's colours, target, spawn, VIP, timer and hurried values."* If Pillowfort still cannot list them, the part is treated as NOT accepted — do not proceed; report back to the coordinator. A vague confirmation is not a confirmation.

بعد از فرستادن هر بخش، مرورگر بخش بعد را نمی‌فرستد تا پاسخ پیلوفورت خوانده شود و تأیید صریح سطرهای آن بخش را داشته باشد. اگر پاسخ پیلوفورت مبهم بود («انجام شد!»، «به‌روز شد!») بدون تأیید سطرها، مرورگر یک بار می‌پرسد: «لطفاً سطرهای دقیق پیاده‌شده برای مراحل X تا Y را تأیید کنید: برای هر مرحله رنگ‌ها، هدف، اسپاون، VIP، تایمر و مقادیر عجول را فهرست کنید.» اگر پیلوفورت هنوز نتوانست آن‌ها را فهرست کند، آن بخش «پذیرفته‌نشده» تلقی می‌شود — ادامه ندهید؛ به هماهنگ‌کننده گزارش دهید. تأیید مبهم، تأیید نیست.

---

## 3. ACCEPTANCE CHECKS — Exact spot-check list for the browser after the edit
## ۳. چک‌های پذیرش — فهرست دقیق بررسی نقطه‌ای برای مرورگر بعد از ویرایش

**Failure rule (applies to every check below): if ANY spot check mismatches the table, the edit is NOT accepted.** The browser reports the mismatch (level, expected value, observed value) to the coordinator; the coordinator sends ONE correction edit naming the exact rows. Do not accept "close enough" — a 3-colour L11 or a 45-second timer is a fail, not a rounding error. Levels not played are reported as UNVERIFIED, never as passed.

**قانون شکست (برای همهٔ چک‌های زیر اعمال می‌شود): اگر هر بررسی نقطه‌ای با جدول مغایرت داشت، ویرایش پذیرفته نیست.** مرورگر مغایرت را (مرحله، مقدار مورد انتظار، مقدار مشاهده‌شده) به هماهنگ‌کننده گزارش می‌دهد؛ هماهنگ‌کننده یک ویرایش اصلاحی می‌فرستد که سطرهای دقیق را نام می‌برد. «به‌اندازهٔ کافی نزدیک» را قبول نکنید — L11 سه‌رنگه یا تایمر ۴۵ ثانیه‌ای شکست است، نه خطای گرد کردن. مراحلی که بازی نشده‌اند «تأییدنشده» گزارش می‌شوند، هرگز «گذشته» نه.

**How to check spawn pace:** spawn pace cannot be read off a single screenshot. The browser times it: count seconds between two consecutive passenger arrivals on screen (or count arrivals in a 10-second window and divide). Record the measured value next to the table value. A difference of more than ±0.15s is a mismatch. If the level ends before a clean measurement is possible, note "spawn not measurable in this play" and treat that single observable as unverified — the rest of the level's checks still apply.

**چگونه سرعت اسپاون را بررسی کنیم:** سرعت اسپاون را نمی‌توان از یک اسکرین‌شات خواند. مرورگر زمان می‌گیرد: ثانیه‌های بین دو ورود متوالی مسافر را بشمارد (یا ورودها را در یک پنجرهٔ ۱۰ ثانیه‌ای بشمارد و تقسیم کند). مقدار اندازه‌گیری‌شده را کنار مقدار جدول ثبت کند. اختلاف بیش از ±۰٫۱۵ ثانیه مغایرت است. اگر مرحله پیش از اندازه‌گیری تمیز تمام شد، بنویسد «اسپاون در این بازی قابل‌اندازه‌گیری نبود» و آن یک مشاهده را تأییدنشده تلقی کند — بقیهٔ چک‌های آن مرحله همچنان اعمال می‌شوند.

**How to check hurried passengers:** hurried = a passenger who visibly walks faster / leaves the queue sooner than normal passengers in the same level. Play at least 20 seconds of the level and watch for a faster-walking passenger. In L1–10 the expected observation is NONE — any faster passenger there is a gating fail.

**چگونه مسافر عجول را بررسی کنیم:** عجول = مسافری که در همان مرحله آشکارا سریع‌تر راه می‌رود / زودتر از صف می‌رود. دست‌کم ۲۰ ثانیه از مرحله را بازی کنید و مراقب مسافر سریع‌تر باشید. در L1 تا 10 مشاهدهٔ مورد انتظار «هیچ» است — هر مسافر سریع‌تر در آنجا شکست درب ویژگی است.

| # | Level to play / مرحله | What it proves / چه چیزی را اثبات می‌کند | Verify against table (observable) / بر اساس جدول بررسی کنید (قابل‌مشاهده) |
|---|---|---|---|
| 1 | **L1** (Tehran, E) | Baseline easy; onboarding level | HUD target shows **0/8**. Only **red + blue** passengers and buses on screen. **No VIP** (no larger passenger, no +25). **No timer** visible. **No hurried** passenger in 20s. Spawn ≈ **1.60s**. Win reward **60** coins (50+10×1) + bus departs +40 each. 3 stars if no life lost. |
| 2 | **L3** (Tehran, M) | First MEDIUM — tier difference must be visible | Same band as L1 (2 colours, target 8, no VIP/timer/hurried) BUT tier-M numbers differ from L1/L2 per designer's table — **[PENDING tier values]**. Verify the M-tier observable the designer defined (e.g. hurried share / queue size / spawn). If L3 plays identically to L1 in every observable, the tier is NOT implemented — FAIL. |
| 3 | **L4** (Tehran, H) | First HARD — hardest in zone 1 | Same band, tier-H numbers per designer — **[PENDING tier values]**. Must be observably harder than L3 (the designer's H observable). If L4 feels identical to L3, FAIL. |
| 4 | **L11** (Isfahan, M) | First VIP / first 3-colour / first hurried level — the gating boundary | HUD target **0/12**. **3 colours** (red, blue, green) — no yellow. **VIP appears** (larger passenger; tapping it to the matching bus pays **+25**). **No timer**. **Hurried passenger appears** within 20–30s. Spawn ≈ **1.40s**. Zone changes to Isfahan (Si-o-se-pol landmark on LevelSelect). |
| 5 | **L14** (Isfahan, E) | Easy level INSIDE the VIP band — gating must hold on an easy row | HUD target **0/12**, 3 colours, VIP present (~12%), hurried present, **no timer**. Proves VIP/hurried are band-gated, not difficulty-gated. Spawn ≈ **1.34s**. |
| 6 | **L26** (Shiraz, E) | First timer / first 4-colour level — the second gating boundary | HUD target **0/16**. **4 colours** (yellow appears). **Timer visible counting down from 60s**. VIP present, hurried present. Spawn ≈ **1.10s**. Losing by timeout must be possible (let the timer run out once and confirm the Lose screen). Zone changes to Shiraz (Persepolis landmark). |
| 7 | **L27** (Shiraz, M) | Medium level inside the full band | Target 16, 4 colours, **60s timer**, VIP, hurried, tier-M numbers per designer — **[PENDING]**. Spawn ≈ **1.08s**. Must be observably different from L26 (E) per the tier definition. |
| 8 | **L50** (Kerman, E) | Zone boundary (end of Kerman, last level before Hormozgan); spawn floor check | Target 16, 4 colours, 60s timer, VIP, hurried. Spawn ≈ **0.70s** (floor reached at L46 — verify the pace is at its fastest and does not go below the floor). LevelSelect shows Kerman landmark (Arg-e Bam) and the next zone (Hormozgan) locked/unlocked correctly. |
| 9 | **L90** (Baluchestan, E-cycle / finale) | Finale — must exist, must be winnable, must feel final | Target 16, 4 colours, 60s timer, VIP, hurried, spawn **0.70s**. LevelSelect shows the Baluchestan finale landmark (Lipar pink beach / Martian mountains). Win screen shows the finale state (no "next level" into a missing L91 — the Next button must lead to LevelSelect or a completion state, NOT a broken/empty level). Note: L90 is E in the E,E,M,H cycle — its "finale" weight comes from the designer's tier numbers for the final zone, NOT from breaking the cycle. If the designer instead assigns H-tier numbers to L90, the table governs and this check uses those numbers. |
| 10 | **Coin-math spot check (during L1 + L11 plays)** | Exact coin math — the previously invented-around area | After L1 win: coin balance increases by EXACTLY (bus departs × 40) + (normal boardings × 10) + (VIP boardings × 25) + win reward (50 + 10×level) + chest +100 if level is a multiple of 5. No combo bonus line anywhere on the Win screen. Win screen's shown reward MUST equal the balance increase — the earlier defect was Win showing +380 while fewer coins were added. Check both numbers every time. |
| 11 | **LevelSelect structure check** | 90 levels exist | Count/verify: 9 zones × 10 level buttons on the winding path, zone landmark cards present for all 9 zones, locked levels greyed with lock, current level violet, completed levels checked. If any zone is missing or levels stop before 90, FAIL even if played levels pass. |

**Minimum play set:** checks 1–9 + 10 + 11. That is the acceptance set. Additional levels (e.g. L2, L5, L30, L60, L80) are bonus evidence, not substitutes — playing L30 does not excuse skipping L26.

**حداقل مجموعهٔ بازی:** چک‌های ۱ تا ۹ + ۱۰ + ۱۱. این مجموعهٔ پذیرش است. مراحل اضافه (مثلاً L2، L5، L30، L60، L80) شواهد تکمیلی‌اند، نه جایگزین — بازی‌کردن L30 جای بازی‌نکردن L26 را نمی‌گیرد.

---

## 4. PILLOWFORT RISKS specific to level design / ریسک‌های پیلوفورت ویژهٔ طراحی مرحله

### (a) Exact coin math was already invented around / (الف) ریاضی دقیق سکه قبلاً دور زده شد

**Evidence:** the first build invented a combo system (extra coins outside the GDD formula) and the Win screen showed +380 while the balance increased by a different amount. Coin math is the single most-invented-around area in this project.
**Guard:** (i) the table edit changes ONLY level parameters — it does not touch coin code, and the DO NOT ADD list forbids any new bonus system in the same edit; (ii) acceptance check #10 verifies the Win-screen number against the actual balance increase on two different levels (L1 and L11) — a mismatch fails the whole edit even if every level parameter is right; (iii) the correction edit for a coin mismatch names the exact formula (bus +40, normal +10, VIP +25, win 50+10×level, chest +100 per 5 levels) and asks Pillowfort to show the arithmetic on the Win screen.
**Residual risk:** Pillowfort may implement the table correctly and still keep a hidden multiplier somewhere. The balance check is the only detector. It must be run on every acceptance round, not just once.

**شواهد:** ساخت اول یک سیستم کمبو اختراع کرد (سکه‌های اضافه بیرون از فرمول GDD) و صفحهٔ برد +۳۸۰ نشان داد درحالی‌که موجودی به مقدار دیگری افزایش یافت. ریاضی سکه بیشترین ناحیهٔ دورزده‌شده در این پروژه است.
**محافظ:** (۱) ویرایش جدول فقط پارامترهای مرحله را تغییر می‌دهد — به کد سکه دست نمی‌زند، و فهرست «اضافه نکن» هر سیستم پاداش جدید را در همان ویرایش ممنوع می‌کند؛ (۲) چک پذیرش شمارهٔ ۱۰ عدد صفحهٔ برد را با افزایش واقعی موجودی در دو مرحلهٔ متفاوت (L1 و L11) مقایسه می‌کند — مغایرت کل ویرایش را مردود می‌کند حتی اگر همهٔ پارامترهای مرحله درست باشند؛ (۳) ویرایش اصلاحی برای مغایرت سکه فرمول دقیق را نام می‌برد (اتوبوس +۴۰، عادی +۱۰، VIP +۲۵، برد 50+10×level، صندوق +۱۰۰ هر ۵ مرحله) و از پیلوفورت می‌خواهد محاسبه را روی صفحهٔ برد نشان دهد.
**ریسک باقی‌مانده:** پیلوفورت ممکن است جدول را درست پیاده کند و همچنان جایی یک ضریب پنهان نگه دارد. چک موجودی تنها آشکارساز است. باید در هر دور پذیرش اجرا شود، نه فقط یک بار.

### (b) Feature gating already failed once (VIPs in Level 1) / (ب) درب ویژگی یک بار شکست خورده است (VIP در مرحله ۱)

**Evidence:** the first build showed VIP passengers in Level 1 although the GDD gates VIP from L11. Gating is a per-level boolean, and Pillowfort treats "VIP exists in the game" as "VIP exists everywhere" unless told otherwise per level.
**Guard:** (i) the four verbatim guard clauses (§1.4) are repeated in every delivery part — not summarised, not paraphrased; (ii) the table itself carries a `vip`/`timer_s`/`hurried` value on EVERY row, so there is no row where gating is left to inference; (iii) acceptance checks #1 (L1: no VIP/timer/hurried), #4 (L11: first appearance) and #6 (L26: first timer/4th colour) test BOTH sides of each boundary — absence below the gate AND presence above it. Testing only presence would miss the original defect.
**How to verify gating per level:** for each played level, record a 4-cell gating row — VIP seen? (Y/N), timer seen? (Y/N + seconds), colours counted on screen (2/3/4), hurried seen? (Y/N) — and compare all four cells to the table row. A single wrong cell fails that level.

**شواهد:** ساخت اول مسافران VIP را در مرحلهٔ ۱ نشان داد با اینکه GDD ‏VIP را از L11 درب‌بندی می‌کند. درب‌بندی یک بولین برای هر مرحله است و پیلوفورت «VIP در بازی وجود دارد» را «VIP همه‌جا وجود دارد» می‌فهمد مگر اینکه برای هر مرحله خلافش گفته شود.
**محافظ:** (۱) چهار بند محافظ عین‌به‌عین (§۱٫۴) در هر بخش تحویل تکرار می‌شوند — نه خلاصه، نه بازنویسی؛ (۲) خود جدول در **هر** سطر مقدار `vip`/`timer_s`/`hurried` دارد، پس هیچ سطری نیست که درب‌بندی‌اش به استنتاج سپرده شده باشد؛ (۳) چک‌های پذیرش شمارهٔ ۱ (L1: بدون VIP/تایمر/عجول)، ۴ (L11: نخستین ظهور) و ۶ (L26: نخستین تایمر/رنگ چهارم) **هر دو طرف** هر مرز را آزمایش می‌کنند — نبود زیر درب و وجود بالای آن. آزمایش فقط وجود، نقص اصلی را از دست می‌داد.
**چگونه درب‌بندی هر مرحله را بررسی کنیم:** برای هر مرحلهٔ بازی‌شده، یک سطر درب‌بندی ۴ خانه‌ای ثبت کنید — VIP دیده شد؟ (بله/خیر)، تایمر دیده شد؟ (بله/خیر + ثانیه)، رنگ‌های شمرده‌شده روی صفحه (۲/۳/۴)، عجول دیده شد؟ (بله/خیر) — و هر چهار خانه را با سطر جدول مقایسه کنید. یک خانهٔ اشتباه آن مرحله را مردود می‌کند.

### (c) Pillowfort may "smooth" the curve or rename tiers / (ج) پیلوفورت ممکن است منحنی را «هموار» کند یا درجه‌ها را تغییر نام دهد

**The risk:** a generative builder prefers smooth gradients. It may average the E/M/H rows into a gentle slope, rename E/M/H to "Easy/Normal/Hard" with its own numbers, or make H levels only cosmetically harder (more passengers on screen, same target). The E,E,M,H cycle with two easies in a row looks "wrong" to a model that expects monotonic difficulty — it is the most likely thing to be silently "fixed".
**How the table + spot checks catch it:** (i) the table forbids smoothing in the DO NOT ADD list ("do not smooth, average, interpolate or round — the E,E,M,H cycle is intentional"); (ii) the tier columns (§1.2) force every E/M/H row to differ numerically from its neighbours — if Pillowfort smooths, the numbers won't match the table and check #2/#3/#7 catch it, because L3 must play differently from L1 and L4 differently from L3; (iii) tier names are single letters E/M/H in the table — if the game UI shows different tier words, that is cosmetic and acceptable ONLY if the numbers match the table; if the numbers also changed, it is a fail. **The table is the contract, not the labels.**
**Detection test the browser can run without playing:** open LevelSelect and read the target number shown on (or under) the level buttons for L1, L3, L4, L11, L26, L90. If the game displays targets, they must match the table exactly. If it doesn't display targets, play is the only check — do not infer from the path layout.

**ریسک:** یک سازندهٔ مولد گرادیان هموار را ترجیح می‌دهد. ممکن است سطرهای E/M/H را به یک شیب ملایم میانگین کند، E/M/H را به «Easy/Normal/Hard» با اعداد خودش تغییر نام دهد، یا مراحل H را فقط ظاهری سخت‌تر کند (مسافر بیشتر روی صفحه، همان هدف). چرخهٔ E,E,M,H با دو مرحلهٔ آسان پشت سر هم برای مدلی که سختی یکنواخت انتظار دارد «غلط» به نظر می‌رسد — محتمل‌ترین چیزی است که بی‌صدا «اصلاح» می‌شود.
**جدول + بررسی نقطه‌ای چگونه آن را می‌گیرند:** (۱) جدول در فهرست «اضافه نکن» هموارسازی را ممنوع می‌کند («هموار نکنید، میانگین نگیرید، درون‌یابی نکنید، گرد نکنید — چرخهٔ E,E,M,H عمدی است»)؛ (۲) ستون‌های درجه (§۱٫۲) مجبور می‌کنند هر سطر E/M/H از نظر عددی با همسایه‌هایش تفاوت داشته باشد — اگر پیلوفورت هموار کند، اعداد با جدول نمی‌خوانند و چک‌های ۲/۳/۷ آن را می‌گیرند، چون L3 باید متفاوت از L1 بازی شود و L4 متفاوت از L3؛ (۳) نام درجه‌ها در جدول تک‌حرفی E/M/H هستند — اگر UI بازی کلمات دیگری نشان داد، ظاهری است و فقط وقتی قابل‌قبول است که اعداد با جدول بخوانند؛ اگر اعداد هم عوض شده باشند، شکست است. **جدول قرارداد است، نه برچسب‌ها.**
**تست تشخیصی که مرورگر بدون بازی می‌تواند اجرا کند:** LevelSelect را باز کنید و عدد هدف نمایش‌داده‌شده روی (یا زیر) دکمه‌های L1، L3، L4، L11، L26، L90 را بخوانید. اگر بازی هدف‌ها را نمایش می‌دهد، باید دقیقاً با جدول بخوانند. اگر نمایش نمی‌دهد، بازی تنها چک است — از چیدمان مسیر استنتاج نکنید.

### (d) 90 levels is a large build — truncation, partial zones, "too long" / (د) ۹۰ مرحله ساخت بزرگی است — برش، منطقه‌های ناقص، «خیلی طولانی»

**What can happen:** Pillowfort implements only some zones, stops at 50 levels (its earlier context), generates placeholder levels with identical parameters, or replies that the table is too long.
**Response order (do these in order, do not skip ahead):**
1. **Split first, never shrink the table.** The 3-part delivery (§2) already exists for this. If a single part is rejected as too long, split that part in half (e.g. Part A1 = L1–15, A2 = L16–30) with the same confirmation step. Splitting is always the first answer.
2. **If Pillowfort truncates (e.g. builds 50 levels and stops):** send one correction edit naming the missing range exactly ("Levels 51–90 are missing. Implement rows 51–90 from the table below exactly.") and re-paste ONLY the missing rows. Do not re-paste the whole table — re-pasting risks overwriting correct rows.
3. **If Pillowfort generates placeholder/identical levels:** this is the smoothing failure (§4c). Send the correction edit with the exact rows that are wrong and the exact values they must have. One correction edit per contiguous wrong range.
4. **If Pillowfort says the table is too long even split:** reduce the PASTE size, never the GAME size — send 10-row parts (one zone at a time). 9 parts of 10 rows is acceptable; it is slower, not worse.
5. **What to cut first — and what NEVER to cut:** if forced to choose, cut (in this order) zone landmark art variety (one shared background accent per zone instead of distinct art), then LevelSelect path decoration. NEVER cut: the E,E,M,H cycle, the gating rules (§1.4), the finale (L90 must exist and be the Baluchestan finale), the exact coin math, or any level count (90 stays 90). Cutting a zone or merging two zones into one is NOT permitted — the user ordered 9 zones × 10.
6. **If Pillowfort cannot do 90 levels at all:** STOP. Report back to the coordinator with the exact failure (what Pillowfort said, how many levels it built). Do not accept a 50-level game as "good enough" and do not invent a reduced structure. The coordinator decides with the user whether to split the game, wait, or change approach.

**چه اتفاقی ممکن است بیفتد:** پیلوفورت فقط بعضی منطقه‌ها را پیاده کند، در ۵۰ مرحله متوقف شود (زمینهٔ قبلی‌اش)، مراحل جای‌نشان با پارامترهای یکسان بسازد، یا بگوید جدول خیلی طولانی است.
**ترتیب واکنش (به ترتیب انجام دهید، جلوتر نپرید):**
۱. **اول تقسیم کنید، هرگز جدول را کوچک نکنید.** تحویل ۳ بخشی (§۲) همین حالا برای این وجود دارد. اگر یک بخش به‌عنوان «خیلی طولانی» رد شد، آن بخش را نصف کنید (مثلاً A1 = ‏L1 تا ۱۵، A2 = ‏L16 تا ۳۰) با همان مرحلهٔ تأیید. تقسیم همیشه اولین پاسخ است.
۲. **اگر پیلوفورت برش زد (مثلاً ۵۰ مرحله ساخت و ایستاد):** یک ویرایش اصلاحی بفرستید که بازهٔ گمشده را دقیق نام ببرد («مراحل ۵۱ تا ۹۰ گم شده‌اند. سطرهای ۵۱ تا ۹۰ را دقیقاً از جدول زیر پیاده کنید.») و فقط سطرهای گمشده را دوباره بچسبانید. کل جدول را دوباره نچسبانید — چسباندن دوباره ریسک بازنویسی سطرهای درست را دارد.
۳. **اگر پیلوفورت مراحل جای‌نشان/یکسان ساخت:** این شکست هموارسازی است (§۴ج). ویرایش اصلاحی را با سطرهای دقیقاً اشتباه و مقادیر دقیقی که باید داشته باشند بفرستید. یک ویرایش اصلاحی برای هر بازهٔ پیوستهٔ اشتباه.
۴. **اگر پیلوفورت حتی تقسیم‌شده هم گفت جدول خیلی طولانی است:** اندازهٔ PASTE را کم کنید، هرگز اندازهٔ بازی را نه — بخش‌های ۱۰ سطری بفرستید (هر بار یک منطقه). ۹ بخش ۱۰ سطری قابل‌قبول است؛ کندتر است، نه بدتر.
۵. **اول چه چیزی را حذف کنیم — و چه چیزی را هرگز حذف نکنیم:** اگر مجبور به انتخاب شدید، به این ترتیب حذف کنید: تنوع آرت نشانهٔ منطقه (یک پس‌زمینهٔ مشترک برای هر منطقه به‌جای آرت متمایز)، بعد تزئینات مسیر LevelSelect. هرگز حذف نکنید: چرخهٔ E,E,M,H، قوانین درب (§۱٫۴)، فینال (L90 باید وجود داشته باشد و فینال بلوچستان باشد)، ریاضی دقیق سکه، یا هیچ تعداد مرحله‌ای (۹۰ همان ۹۰ می‌ماند). حذف یک منطقه یا ادغام دو منطقه در یکدیگر مجاز نیست — کاربر ۹ منطقه × ۱۰ دستور داده است.
۶. **اگر پیلوفورت اصلاً نتوانست ۹۰ مرحله بسازد:** توقف. با شکست دقیق (پیلوفورت چه گفت، چند مرحله ساخت) به هماهنگ‌کننده گزارش دهید. بازی ۵۰ مرحله‌ای را به‌عنوان «به‌اندازهٔ کافی خوب» قبول نکنید و ساختار کاهش‌یافته اختراع نکنید. هماهنگ‌کننده با کاربر تصمیم می‌گیرد بازی تقسیم شود، صبر شود، یا رویکرد عوض شود.

---

## 5. DONE DEFINITION for this edit (replaces the Unity T1–T5 batch tests)
## ۵. تعریف «تمام‌شده» برای این ویرایش (جایگزین تست‌های دسته‌ای T1 تا T5 یونیتی)

All of the following must be TRUE before the coordinator reports the level design as implemented. A single false item means the edit is not done.

همهٔ موارد زیر باید درست باشند پیش از اینکه هماهنگ‌کننده طراحی مرحله را «پیاده‌شده» گزارش کند. یک مورد غلط یعنی ویرایش تمام نشده است.

- [ ] **D1 — Table delivered:** Parts A, B, C all sent as conversational edits (never a new prompt) with the exact edit texts from §2, each confirmed by Pillowfort with row-level confirmation (§2.5). Exact texts recorded in the delivery log.
- [ ] **D2 — 90 levels exist:** LevelSelect shows 9 zones × 10 levels (buttons 1–90), with all 9 zone landmark cards. No zone missing, no level missing.
- [ ] **D3 — Band parameters exact:** spot checks #1 (L1), #4 (L11), #6 (L26), #8 (L50), #9 (L90) all match the table on colours, target, spawn, VIP, timer, hurried.
- [ ] **D4 — Cycle visible:** L3 (M) plays observably differently from L1/L2 (E), and L4 (H) observably differently from L3, per the designer's tier numbers. Same for L27 (M) vs L26 (E). The E,E,M,H cycle is not smoothed away.
- [ ] **D5 — Gating holds both ways:** L1–10 show zero VIP, zero timer, zero hurried, 2 colours only. L11+ show VIP + hurried. L26+ show 60s timer + 4th colour. Verified by the 4-cell gating row (§4b) on every played level.
- [ ] **D6 — Coin math exact:** Win-screen reward equals the actual balance increase on L1 and L11 (check #10). No combo/streak/multiplier line anywhere in the game. Chest +100 on every 5th level.
- [ ] **D7 — No invented systems:** no combo system, no new currency, no new feature, no renamed title, no changed prices anywhere in the build. (Re-verify after this edit — the edit must not reintroduce anything the UI edit removed.)
- [ ] **D8 — Finale intact:** L90 exists as the Baluchestan finale, is winnable, and its Win screen does not lead to a broken L91.
- [ ] **D9 — Nothing else broke:** the 9 pages from the UI rebuild still work (MainMenu, LevelSelect, Collection, Shop, Settings, Gameplay, Win, Lose, DailyReward) — a level-table edit must not regress them. One quick pass per page, not a full re-audit.
- [ ] **D10 — Unverified list published:** every level not played is named as UNVERIFIED in the report (levels 2, 5–10, 12–13, 15–25, 28–49, 51–89 except spot-checked ones). The edit is "done per spot checks", not "all 90 levels verified" — the user must see the difference.

- [ ] **D1 — جدول تحویل شد:** بخش‌های A، B، C همه به‌صورت ویرایش محاوره‌ای (هرگز پرامپت جدید) با متن‌های دقیق §۲ فرستاده شدند و هر یک با تأیید سطر‌به‌سطر پیلوفورت (§۲٫۵) تأیید شد. متن‌های دقیق در لاگ تحویل ثبت شدند.
- [ ] **D2 — نود مرحله وجود دارند:** LevelSelect ‏۹ منطقه × ۱۰ مرحله (دکمه‌های ۱ تا ۹۰) را نشان می‌دهد، با هر ۹ کارت نشانهٔ منطقه. هیچ منطقه و مرحله‌ای گم نشده است.
- [ ] **D3 — پارامترهای باند دقیق‌اند:** بررسی‌های نقطه‌ای ۱ (L1)، ۴ (L11)، ۶ (L26)، ۸ (L50)، ۹ (L90) همه در رنگ‌ها، هدف، اسپاون، VIP، تایمر، عجول با جدول می‌خوانند.
- [ ] **D4 — چرخه دیده می‌شود:** L3 ‏(M) به‌طور محسوس متفاوت از L1/L2 ‏(E) بازی می‌شود و L4 ‏(H) متفاوت از L3، بر اساس اعداد درجهٔ طراح. همین‌طور L27 ‏(M) در برابر L26 ‏(E). چرخهٔ E,E,M,H هموار نشده است.
- [ ] **D5 — درب‌بندی دوطرفه برقرار است:** L1 تا 10 صفر VIP، صفر تایمر، صفر عجول، فقط ۲ رنگ نشان می‌دهند. L11 به بعد VIP + عجول نشان می‌دهند. L26 به بعد تایمر ۶۰ ثانیه‌ای + رنگ چهارم نشان می‌دهند. با سطر درب‌بندی ۴ خانه‌ای (§۴ب) در هر مرحلهٔ بازی‌شده بررسی شده است.
- [ ] **D6 — ریاضی سکه دقیق است:** پاداش صفحهٔ برد با افزایش واقعی موجودی در L1 و L11 برابر است (چک ۱۰). هیچ خط کمبو/زنجیره/ضریب در هیچ‌جای بازی نیست. صندوق +۱۰۰ در هر مرحلهٔ پنجم.
- [ ] **D7 — سیستم اختراع‌شده‌ای نیست:** هیچ سیستم کمبو، ارز جدید، ویژگی جدید، تغییر نام، یا تغییر قیمت در هیچ‌جای ساخت نیست. (بعد از این ویرایش دوباره بررسی شود — ویرایش نباید چیزی را که ویرایش UI حذف کرد برگرداند.)
- [ ] **D8 — فینال سالم است:** L90 به‌عنوان فینال بلوچستان وجود دارد، قابل‌برد است، و صفحهٔ برد آن به L91 خراب نمی‌رسد.
- [ ] **D9 — چیز دیگری خراب نشده است:** ۹ صفحهٔ بازسازی UI هنوز کار می‌کنند (MainMenu، LevelSelect، Collection، Shop، Settings، Gameplay، Win، Lose، DailyReward) — ویرایش جدول مرحله نباید آن‌ها را پسرفت دهد. یک عبور سریع از هر صفحه، نه ممیزی کامل.
- [ ] **D10 — فهرست تأییدنشده منتشر شد:** هر مرحله‌ای که بازی نشده به‌عنوان «تأییدنشده» در گزارش نام برده شده است (مراحل ۲، ۵ تا ۱۰، ۱۲ تا ۱۳، ۱۵ تا ۲۵، ۲۸ تا ۴۹، ۵۱ تا ۸۹ به‌جز بررسی‌شده‌ها). ویرایش «بر اساس بررسی نقطه‌ای تمام‌شده» است، نه «هر ۹۰ مرحله بررسی شد» — کاربر باید تفاوت را ببیند.

---

## 6. DISAGREEMENTS / CLARIFICATIONS (do not silently adjust — coordinator to resolve)
## ۶. اختلاف‌نظرها / شفاف‌سازی‌ها (بی‌صدا اصلاح نکنید — هماهنگ‌کننده حل کند)

1. **Spawn-interval formula ambiguity (minor — needs a one-line ruling):** GDD §5 says spawn starts at 1.6s and drops 0.02 per level, floor 0.7s. It does not say whether L1 is 1.60s (formula 1.6 − 0.02×(level−1), floor reached at L46) or 1.58s (formula 1.6 − 0.02×level, floor reached at L45). This document locks the (level−1) reading so that L1 = 1.60s exactly, because the GDD calls 1.6s the *starting* value. If the Game Designer intended the other reading, the table must be regenerated with that formula — the difference is 0.02s per level, below the ±0.15s acceptance tolerance, so either reading passes acceptance; but the TABLE must pick one and be internally consistent. I flag it rather than silently choosing, per instructions.

2. **L90's tier vs. the cycle (minor — designer's call, table governs):** the E,E,M,H cycle puts L90 on E ((90−1) mod 4 = 1). A finale on an E row is unusual — finales are normally H. Two honest options: (a) keep the cycle pure and let the finale's weight come from the final-zone tier numbers / presentation (landmark, music, Win screen), or (b) break the cycle once and make L90 H. I do NOT recommend (b) silently: breaking the cycle for one row makes the cycle unverifiable ("the cycle holds except when it doesn't"). If the designer wants L90 to be H, the cycle definition itself must be amended in the coordinator file to "E,E,M,H, except L90=H" and the acceptance check #9 updated. My recommendation: (a) — keep the cycle pure; make the finale feel final through zone presentation, not by breaking the rule.

3. **No disagreement with the locked structure.** The 9 zones × 10 levels, the band curve, the E,E,M,H cycle, and the core rules are accepted as given. Nothing else in the locked inputs is disputed.

۱. **ابهام فرمول فاصلهٔ اسپاون (جزئی — نیاز به یک حکم یک‌خطی دارد):** GDD بخش ۵ می‌گوید اسپاون از ۱٫۶ ثانیه شروع می‌شود و هر مرحله ۰٫۰۲ کم می‌شود، کف ۰٫۷ ثانیه. نمی‌گوید L1 برابر ۱٫۶۰ ثانیه است (فرمول 1.6 − 0.02×(level−1)، رسیدن به کف در L46) یا ۱٫۵۸ ثانیه (فرمول 1.6 − 0.02×level، رسیدن به کف در L45). این سند خوانش (level−1) را قفل می‌کند تا L1 دقیقاً ۱٫۶۰ ثانیه باشد، چون GDD ‏۱٫۶ ثانیه را مقدار *شروع* می‌نامد. اگر طراح بازی خوانش دیگر را می‌خواست، جدول باید با آن فرمول بازسازی شود — تفاوت ۰٫۰۲ ثانیه در هر مرحله است، زیر تلرانس پذیرش ±۰٫۱۵ ثانیه، پس هر دو خوانش پذیرش را می‌گذرانند؛ اما جدول باید یکی را انتخاب کند و درونی سازگار باشد. طبق دستور، آن را پرچم می‌زنم تا بی‌صدا انتخاب نکنم.

۲. **درجهٔ L90 در برابر چرخه (جزئی — تصمیم طراح، جدول حاکم است):** چرخهٔ E,E,M,H ‏L90 را روی E می‌گذارد ((90−1) mod 4 = 1). فینال روی سطر E غیرمعمول است — فینال‌ها معمولاً H هستند. دو گزینهٔ صادقانه: (الف) چرخه خالص بماند و وزن فینال از اعداد درجهٔ منطقهٔ نهایی / ارائه (نشانه، موسیقی، صفحهٔ برد) بیاید، یا (ب) چرخه یک بار شکسته شود و L90 ‏H شود. (ب) را بی‌صدا توصیه نمی‌کنم: شکستن چرخه برای یک سطر، چرخه را غیرقابل‌بررسی می‌کند («چرخه برقرار است مگر وقتی که نیست»). اگر طراح می‌خواهد L90 ‏H باشد، خود تعریف چرخه باید در فایل هماهنگ‌کننده به «E,E,M,H، به‌جز L90=H» اصلاح شود و چک پذیرش ۹ به‌روز شود. توصیهٔ من: (الف) — چرخه خالص بماند؛ فینال از راه ارائهٔ منطقه حس پایانی بگیرد، نه با شکستن قانون.

۳. **با ساختار قفل‌شده اختلافی نیست.** ۹ منطقه × ۱۰ مرحله، منحنی باند، چرخهٔ E,E,M,H و قوانین اصلی همان‌طور که داده شده‌اند پذیرفته می‌شوند. هیچ مورد دیگری در ورودی‌های قفل‌شده مورد اختلاف نیست.

---

## Sources / منابع

- GDD v1.1 — `~/workspace/zingplay/gdd-bus-rush.md` (§5 mechanics, §6 50-level curve)
- UI-PACK.md — `~/workspace/zingplay/art-pack-bus-rush/UI-PACK.md` (city zones §, 9 zones / 90 levels, prices, coin math)
- Pillowfort build playbook — `~/workspace/custom-skills/pillowfort_game_build/SKILL.md` (fresh project per game, conversational edits only, part-split delivery, play-verify L1, audit vs GDD)
- Live build — https://labs.google.com/pillowfort/game/3ef14964-071e-461c-bab5-382f6d9d9ffb
- In-flight browser task 200bb071 — UI rebuild + city zones (this edit goes AFTER it)

---

## A3. Senior Monetization / Economy

# Senior Monetization / Economy Analysis — Bus Rush 90-Level Design
**Game:** Bus Rush (ZingPlay Game 01) | **Analyst:** Senior Monetization / Economy
**Date:** 2026-12-06 | **Sources:** GDD v1.1 (§5 mechanics, §7 meta, §8 economy), UI-PACK.md (city zones)
**Method:** all figures recomputed by script (`economy_calc.py` + `final_pkg.py` in this folder). No hand arithmetic.
**Scope:** coin economy only. No Pillowfort edits, no code.

---

## 0. ERRORS FOUND IN THE BRIEF / LOCKED INPUTS — READ FIRST

### 0.1 The "collection cost 15,750" figure is WRONG — do not use it
The coordinator's brief mentioned a collection cost of **15,750**. That number belongs to **Game 02 (Fix My Room)**. Bus Rush's collection cost, recomputed from GDD §7 bus prices, is:

> **0 + 0 + 200 + 500 + 1,000 + 1,500 + 3,000 + 5,000 = 11,200 coins**

Every gap figure in this analysis uses **11,200**. The 15,750 figure must not appear in the assembled design doc except as this correction.

### 0.2 The 50-level economy was NOT balanced either — the brief's premise is wrong
The task states "the 50-level economy was balanced for 50 levels". Recomputed under the same model, the 50-level economy already pays **30,494 free coins against an 11,200 collection cost — a gap of −19,294** (i.e. the player finishes L1–50 with ~19k surplus coins and nothing left to buy). The collection completes at **level 27** even in the 50-level design. The 90-level extension does not *create* the imbalance; it roughly **triples** an existing one (gap −19,294 → −64,246). Any rebalance must fix the base economy, not just the extra 40 levels.

### 0.3 Disagreement (marked, per instructions)
I disagree with importing the Fix My Room "positive gap" target wholesale into Bus Rush. FMR is a collection-driven game where the gap *is* the grind. Bus Rush is a hyper-casual sort game: its 8-bus collection is cosmetic, its per-level payouts are large by design (a single level pays 220–1,299 coins), and passenger + departure coins alone over 90 levels (26,000) already exceed the whole collection cost (11,200) by 2.3×. A positive end-game gap would require ~5× collection prices, which would make early buses unaffordable and break the collection's purpose (quick early wins). **My healthy-target definition for Bus Rush is therefore different (see §5): collection completes at ~60–70% of the level set, with a zone-skin chase extending to ~L77, and a modest end-game surplus as spendable balance — not a positive gap.** If the user wants a strict FMR-style positive gap, the only honest route is the ~55,500 total sink stated in §5.4, and that needs an explicit user decision.

---

## 1. PER-LEVEL EARNINGS MODEL (exact, as used by the script)

Per level, for a player who **wins** the level (all target passengers boarded):

| Component | Formula | Notes |
|---|---|---|
| Passenger coins | target × 10 | Normal passenger +10 (GDD §5) |
| Departure coins | (target ÷ 4) × 40 = target × 10 | Bus capacity 4, +40 per departure (GDD §5); target is always divisible by 4 (8/12/16) |
| Win reward | 50 + 10 × level | GDD §5, uncapped in the base model |
| Expected VIP bonus | 0.12 × target × 15 | VIP from L11, ~12% spawn, pays 25 vs normal 10 → +15 extra per VIP; expected value, not guaranteed |
| **Level total** | **passenger + departure + win + VIP-exp** | |

Band parameters (locked):
- **L1–10:** target 8, no VIP, no timer → base 160 + win reward
- **L11–25:** target 12, VIP 12% → base 240 + win reward + 21.6 VIP-exp
- **L26–90:** target 16, VIP 12%, 60s timer → base 320 + win reward + 28.8 VIP-exp

Chests: **+100 coins every 5 levels** (L5, L10, …, L90 = 18 chests = 1,800). The 25% skin chance is a non-coin reward and is excluded from coin totals.
Daily ladder: **100/150/200/250/300/400/500 = 1,900/week**, shown separately and **NOT** included in the "free total" (per the FMR/Smash Lab convention).

### Star assumption (stated explicitly)
**The win reward does NOT depend on stars.** GDD §5 fixes the win reward at 50 + 10×level and §7 defines stars only by remaining lives (1–3 stars). There is therefore **no 1★ vs 3★ difference in coins earned** — a 1★ win pays exactly the same as a 3★ win. "First paid item timing" in §4 is computed on cumulative earnings, which are identical at any star level. If the designer later ties rewards to stars, all totals in this doc must be recomputed.

### Sample per-level earnings (base model)
| Level | Target | Passenger | Departure | Win | VIP-exp | **Total** |
|---|---|---|---|---|---|---|
| L1 | 8 | 80 | 80 | 60 | 0 | **220.0** |
| L5 | 8 | 80 | 80 | 100 | 0 | **260.0** |
| L10 | 8 | 80 | 80 | 150 | 0 | **310.0** |
| L11 | 12 | 120 | 120 | 160 | 21.6 | **421.6** |
| L15 | 12 | 120 | 120 | 200 | 21.6 | **461.6** |
| L25 | 12 | 120 | 120 | 300 | 21.6 | **561.6** |
| L26 | 16 | 160 | 160 | 310 | 28.8 | **658.8** |
| L50 | 16 | 160 | 160 | 550 | 28.8 | **898.8** |
| L51 | 16 | 160 | 160 | 560 | 28.8 | **908.8** |
| L90 | 16 | 160 | 160 | 950 | 28.8 | **1,298.8** |

Key observation: **the win reward is the dominant and fastest-growing component.** Win-reward sum L1–90 = **45,450** (62% of all level earnings). At L90 a single win pays 950 — more than the entire L1–10 band's win rewards combined (1,050). This unbounded linear growth is the structural cause of the surplus.

---

## 2. TOTALS BY ZONE AND BY BAND (script output)

### 2.1 By zone (level earnings; chests shown separately)

| Zone | Levels | Passenger | Departure | Win | VIP-exp | **Earnings** | Chests | **Zone total** |
|---|---|---|---|---|---|---|---|---|
| Tehran | 1–10 | 800 | 800 | 1,050 | 0 | 2,650.0 | 200 | 2,850.0 |
| Isfahan | 11–20 | 1,200 | 1,200 | 2,050 | 216.0 | 4,666.0 | 200 | 4,866.0 |
| Shiraz | 21–30 | 1,400 | 1,400 | 3,050 | 252.0 | 6,102.0 | 200 | 6,302.0 |
| Tabriz | 31–40 | 1,600 | 1,600 | 4,050 | 288.0 | 7,538.0 | 200 | 7,738.0 |
| Kerman | 41–50 | 1,600 | 1,600 | 5,050 | 288.0 | 8,538.0 | 200 | 8,738.0 |
| Hormozgan | 51–60 | 1,600 | 1,600 | 6,050 | 288.0 | 9,538.0 | 200 | 9,738.0 |
| Gilan | 61–70 | 1,600 | 1,600 | 7,050 | 288.0 | 10,538.0 | 200 | 10,738.0 |
| Mazandaran | 71–80 | 1,600 | 1,600 | 8,050 | 288.0 | 11,538.0 | 200 | 11,738.0 |
| Baluchestan | 81–90 | 1,600 | 1,600 | 9,050 | 288.0 | 12,538.0 | 200 | 12,738.0 |
| **TOTAL** | **1–90** | **13,000** | **13,000** | **45,450** | **2,196.0** | **73,646.0** | **1,800** | **75,446.0** |

### 2.2 By band

| Band | Level earnings | Chests | **Total** |
|---|---|---|---|
| L1–10 (2 colours) | 2,650.0 | 200 | 2,850.0 |
| L11–25 (3 colours + VIP) | 7,374.0 | 300 | 7,674.0 |
| L26–90 (4 colours + timer) | 63,622.0 | 1,300 | 64,922.0 |
| **L1–50 (old design)** | **29,494.0** | **1,000** | **30,494.0** |
| **L51–90 (new levels)** | **44,152.0** | **800** | **44,952.0** |
| **L1–90 (new design)** | **73,646.0** | **1,800** | **75,446.0** |

### 2.3 Week-1 comparison
First 10 levels (Tehran zone): earnings 2,650 + 200 chest = **2,850 coins**. This is unchanged from the 50-level design (the first 10 levels are identical) — the extension changes nothing in week 1; all of the extra payout lands from L51 onward.

---

## 3. COLLECTION COST, FREE TOTAL AND GAP

| | 50-level design | 90-level design | Change |
|---|---|---|---|
| Level earnings | 29,494.0 | 73,646.0 | +44,152.0 |
| Chest bonuses | 1,000 | 1,800 | +800 |
| **Free total (level + chest)** | **30,494.0** | **75,446.0** | **+44,952.0** |
| Daily ladder (separate, 1 week) | 1,900 | 1,900 | 0 |
| Collection cost (buses) | 11,200 | 11,200 | 0 |
| **Gap (cost − free)** | **−19,294.0** | **−64,246.0** | **−44,952.0** |

**The 90-level gap is −64,246 coins.** The player ends L90 with ~64k surplus coins and nothing to spend them on. The extra 40 levels moved the gap by exactly **−44,952** (their full free payout), because the collection cost did not change.

**Assumption stated:** "free total" = level earnings + chest bonuses only, per the FMR/Smash Lab convention. If the daily ladder were included, the surplus would be larger still (each week of daily logins adds 1,900; a player finishing 90 levels over ~3 weeks adds ~5,700 more).

**Sensitivity — VIP rate:** the VIP expected value is a small component (2,196 of 73,646, ~3%). At 0% VIP the 90-level earnings would be 71,450; at 20% spawn they would be 75,110. The gap conclusion does not depend on the VIP assumption.

**Sensitivity — tier variants (Game Designer, parallel work):** these totals use BAND parameters. If the designer raises targets per tier, each +4 target on a level adds +40 passenger + 40 departure = **+80 coins** on that level. Indicative magnitudes for L26–90 (65 levels, ~16 H-tier levels in the E,E,M,H cycle): raising H-tier target 16→20 adds **~+1,280**; raising M-tier target 16→18 adds **~+640**. Tier variants move the free total by ~1–2k — material for pacing, immaterial to the −64k gap. The coordinator should re-run the script with the designer's final tier table before locking numbers.

---

## 4. FIRST PAID ITEM TIMING — GREEN BUS (200 coins, GDD price)

Cumulative earnings (level + chests as they fall):

| After level | Cumulative coins | Affords green bus (200)? |
|---|---|---|
| L1 | 220.0 | **YES — after the very first level** |
| L2 | 450.0 | Yes |
| L5 (incl. chest) | 1,300.0 | Yes |

**The green bus is affordable after Level 1 alone (220 ≥ 200).** The first paid purchase is not a goal — it is an accident of finishing the tutorial level. This is true in the 50-level design too, not a product of the extension. There is no 1★/3★ distinction (see §1 star assumption).

Under my recommended rebalance (§5, green bus repriced to 1,000): affordable **after Level 5** (cumulative 1,300) — a genuine first-session goal, still inside week 1.

---

## 5. REBALANCE RECOMMENDATION

### 5.1 Healthy-gap target for Bus Rush (my definition — see disagreement §0.3)
- **Collection completes at ~60–70% of the level set** (around L55–65), not at L27.
- **A second chase (zone skins) extends to ~L75–80**, so the finale zone still has something to earn.
- **End-game surplus stays modest** (under ~10k), not 64k.
- Rationale: hyper-casual players should feel progression every session; a collection that completes in the first third of the game kills the meta loop, while a strict positive gap would require prices so high the early game feels unrewarding.

### 5.2 Options evaluated (all numbers from script)

| Option | What changes | Free total | Total sink | Gap | Collection completes |
|---|---|---|---|---|---|
| (d) Do nothing | — | 75,446 | 11,200 | −64,246 | **L27** |
| (a) Raise prices only — ladder 0/0/300/800/1,500/2,500/5,000/8,000 = 18,100 | Prices | 75,446 | 18,100 | −57,346 | L36 |
| (b) Cap win reward only — flat 300 from L26 (see §5.3) | Win reward | 53,996 | 11,200 | −42,796 | L27 (unchanged — early levels untouched) |
| (b-variant) Halve win growth after L50 (550 + 5/level) | Win reward | 71,346 | 11,200 | −60,146 | L27 |
| (c) New sink only — 9 zone skins @ 1,000 | +9,000 sink | 75,446 | 20,200 | −55,246 | L27 (collection); skins later |
| (c-variant) 9 zone skins @ 1,500 | +13,500 sink | 75,446 | 24,700 | −50,746 | L27 |
| **PRIMARY (a)+(b)+(c) combined** | **Cap + new ladder + zone skins** | **53,996** | **45,000** | **−8,996** | **L57 (buses); L77 (all)** |

**Finding: no single option works.** Option (a) alone barely moves the gap (−57k) because the payout, not the prices, is the problem. Option (b) alone leaves the collection completing at L27 because it only touches late levels. Only the combination gets the gap into single-digit thousands.

### 5.3 PRIMARY RECOMMENDATION — combined package (exact numbers)

1. **(b) Cap the win reward: 50 + 10×level up to L25, then flat 300 from L26 onward.**
   - L26–90 per-level earnings become a constant 648.8 (160 + 160 + 300 + 28.8 VIP-exp).
   - Free total falls 75,446 → **53,996** (−21,450). This is the single largest lever and it fixes the structural defect (unbounded linear win growth). It does not touch L1–25, so early-game feel and week-1 pacing are unchanged.
   - Alternatives tested and rejected: capping at 250 from L21 (free 50,596 — slightly stronger, but cuts L21–25 which are still the "new content" band); halving slope after L50 (free 71,346 — too weak, saves only 4,100).
2. **(a) Raise the bus price ladder — keep the first two free and the ladder shape:**
   - Old: 0 / 0 / 200 / 500 / 1,000 / 1,500 / 3,000 / 5,000 = 11,200
   - **New: 0 / 0 / 1,000 / 2,000 / 3,500 / 5,000 / 8,000 / 12,000 = 31,500**
   - Green bus 1,000 → first purchase after L5 (§4). Rainbow bus 12,000 becomes a genuine late-game prize instead of a mid-game freebie.
3. **(c) Add a new sink — one zone-themed bus skin per zone, 1,500 coins each:**
   - 9 skins × 1,500 = **13,500**. Total sink = 31,500 + 13,500 = **45,000**.
   - Each skin unlocks for purchase only when its zone is completed (thematic tie-in; also paces spending). E.g. Tehran skin after L10, …, Baluchestan skin after L90.
   - Driver outfits were considered as an alternative sink but rejected: GDD §7 unlocks drivers by reaching levels, not by coins — converting them to a coin sink would contradict the GDD and needs a separate user decision.

**Result of the package:** free total 53,996 vs sink 45,000 → **gap −8,996**; buses complete at **L57**, all sinks at **L77** (Baluchestan finale still has 13 levels of earning after the last purchase — acceptable; the surplus is spendable balance, and daily rewards add 1,900/week on top).

### 5.4 What a strict FMR-style positive gap would actually require (for the user's decision)
With the (b) cap in place (free 53,996), a **+1,500 positive gap needs a total sink of 55,496** — i.e. ~10,500 more than my package (e.g. zone skins at ~2,650 each, or rainbow bus at 20,000+). I do **not** recommend this without user approval: it pushes the rainbow bus and zone skins into price territory that will feel unattainable in a hyper-casual session economy.

### 5.5 Needs the user's decision
1. Approve the win-reward cap (flat 300 from L26)? This changes GDD §5 — it is a design change, not a tuning tweak.
2. Approve the new bus ladder (31,500) and 9 zone skins at 1,500 (45,000 total sink)?
3. Accept the residual −8,996 surplus (my recommendation), or demand a strict positive gap (~55,500 sink)?
4. Should the daily ladder (1,900/week) count toward the free total in future revisions? (I kept it separate per convention; including it would make every gap ~2–6k worse.)

---

## 6. ZONE-COMPLETION BONUS — RECOMMENDATION: AGAINST (for now)

Proposal considered: +200 coins per zone completed (9 zones = +1,800).

| | Free total | Gap (vs old collection) | Gap (vs recommended package sink 45,000) |
|---|---|---|---|
| Without zone bonus | 75,446 (base) / 53,996 (capped) | −64,246 / −42,796 | −8,996 (capped) |
| With +200/zone | 77,246 / 55,796 | −66,046 / −44,596 | −10,796 (capped) |

**Recommendation: DO NOT add it.** The economy is already over-paying by tens of thousands; a zone bonus pays the player extra for progress they are already rewarded for (win rewards + chests). It moves the gap the wrong way by 1,800 and adds nothing the chest every 5 levels does not already provide. **Do not silently add it to any totals — the figures in §§2–3 exclude it.**
Revisit only if a future rebalance creates a genuine positive gap and a zone bonus is needed as a catch-up mechanic — not now.

---

## 7. PILLOWFORT / PLAYTEST NOTE

This build is **web-only**. Shop prices (49,000 / 19,000 / 49,000 / 29,000 Toman) are **display-only**; there is no real IAP and no Tapsell/AdMob. The economy's job in this build is therefore:
- (a) **correct in-game coin flow and collection pacing for the playtest** — coins earned must equal coins shown, purchases must deduct exactly, and the collection must unlock on the §5 schedule; and
- (b) **the locked numbers for any future Bazaar build** — the §5 package (cap + ladder + zone skins) is the number set to carry forward, not the GDD's original 11,200 ladder.

**Browser audit must check (explicit checklist):**
1. Win-screen total = passenger coins + departure coins + win reward + VIP bonus, reconciled against the coin balance actually added. The combo-system failure in the current build proved this is **not** automatic — Pillowfort has silently added systems before (combo) and silently recreated images; it can equally silently mis-add coins.
2. Chest every 5 levels adds exactly +100 (and the 25% skin chance, if implemented, is a separate roll, not extra coins).
3. Green bus costs exactly the locked price (1,000 under the recommendation; 200 under the old GDD) and deducts exactly that amount; balance never goes negative.
4. VIP passengers pay 25, not 10 — verify on a L11+ win screen, not just in code.
5. Daily-reward ladder pays 100/150/200/250/300/400/500 + day-7 chest (mockup's day-7 "1000" is illustrative and wrong).
6. No combo-system coins, no other unlisted income source — any coin source not in §1 of this doc is a defect.
7. Interstitial cadence (after every 3rd level) does not gate or double coin awards.

**Numbers to lock for the future Bazaar build:** win-reward cap 300 from L26; bus ladder 0/0/1,000/2,000/3,500/5,000/8,000/12,000; zone skins 9 × 1,500; chest +100/5 levels; daily ladder 1,900/week. Shop Toman prices unchanged (display-only in this build).

---

## 8. SCRIPT & REPRODUCIBILITY
- `economy_calc.py` — base model, zone/band breakdowns, collection completion, option (a)/(b)/(c) spot-checks, VIP sensitivity.
- `final_pkg.py` — recommended package verification (cap + ladder + skins, completion levels L57/L77, first-purchase timing).
- Re-run either script after the Game Designer's tier table lands; the only inputs to change are the per-level target/VIP values.

---

# ترجمه فارسی — تحلیل اقتصاد / درآمدزایی (بازطراحی ۹۰ مرحله‌ای اتوبوس‌رانی)

## ۰. خطاهای موجود در بریف / ورودی‌های قفل‌شده — اول بخوانید

### ۰.۱ عدد «هزینه کالکشن ۱۵٬۷۵۰» اشتباه است — استفاده نکنید
عدد ۱۵٬۷۵۰ متعلق به **بازی دوم (تعمیر خونه من)** است. هزینه کالکشن اتوبوس‌رانی طبق قیمت‌های §۷ سند طراحی بازی (GDD):

> **۰ + ۰ + ۲۰۰ + ۵۰۰ + ۱٬۰۰۰ + ۱٬۵۰۰ + ۳٬۰۰۰ + ۵٬۰۰۰ = ۱۱٬۲۰۰ سکه**

همه اعداد این تحلیل با **۱۱٬۲۰۰** محاسبه شده‌اند.

### ۰.۲ اقتصاد ۵۰ مرحله‌ای هم متعادل نبود — پیش‌فرض بریف اشتباه است
اقتصاد ۵۰ مرحله‌ای با همان مدل، **۳۰٬۴۹۴ سکه رایگان** در برابر هزینه ۱۱٬۲۰۰ می‌دهد — یعنی **شکاف ‎−۱۹٬۲۹۴** (بازیکن با حدود ۱۹ هزار سکه اضافه تمام می‌کند و چیزی برای خریدن ندارد). کالکشن در **مرحله ۲۷** کامل می‌شود. گسترش به ۹۰ مرحله این عدم تعادل را ایجاد نکرده؛ آن را تقریباً **سه برابر** کرده است (‎−۱۹٬۲۹۴ ← ‎−۶۴٬۲۴۶).

### ۰.۳ مخالفت (مشخص‌شده طبق دستور)
با وارد کردن هدف «شکاف مثبت» از بازی تعمیر خونه من به اتوبوس‌رانی مخالفم. آن بازی کالکشن‌محور است؛ اتوبوس‌رانی یک بازی هایپرکژوال است که فقط با سکه مسافر و حرکت اتوبوس در ۹۰ مرحله (۲۶٬۰۰۰ سکه) هزینه کل کالکشن (۱۱٬۲۰۰) را ۲٫۳ برابر می‌پردازد. شکاف مثبت واقعی به حدود ۵ برابر شدن قیمت‌ها نیاز دارد که بازیِ اول را بی‌پاداش می‌کند. **هدف سالم برای اتوبوس‌رانی (بخش ۵): کامل شدن کالکشن در حدود ۶۰ تا ۷۰٪ مراحل، با اسکین‌های منطقه‌ای تا حدود مرحله ۷۷، و مازاد اندک در پایان بازی — نه شکاف مثبت.**

## ۱. مدل درآمد هر مرحله
- سکه مسافر: هدف × ۱۰ | سکه حرکت اتوبوس: (هدف ÷ ۴) × ۴۰ = هدف × ۱۰ | جایزه برد: ۵۰ + ۱۰ × شماره مرحله | بونوس مورد انتظار VIP: ‎۰٫۱۲ × هدف × ۱۵ (از مرحله ۱۱، حدود ۱۲٪ ظاهر شدن، ۲۵ سکه به‌جای ۱۰)
- صندوق هر ۵ مرحله: ‎+۱۰۰ سکه (شانس ۲۵٪ اسکین، سکه نیست و در محاسبه نیامده)
- جایزه روزانه: ۱۰۰/۱۵۰/۲۰۰/۲۵۰/۳۰۰/۴۰۰/۵۰۰ = ۱٬۹۰۰ در هفته — جداگانه نشان داده شده و در «مجموع رایگان» نیامده است.

**فرض ستاره (صریح): جایزه برد به ستاره وابسته نیست.** طبق GDD جایزه برد ثابت است (۵۰ + ۱۰×مرحله) و ستاره فقط بر اساس جان باقی‌مانده تعیین می‌شود. پس برد ۱ ستاره دقیقاً به اندازه برد ۳ ستاره سکه می‌دهد.

نمونه درآمد هر مرحله: مرحله ۱: **۲۲۰** | مرحله ۱۰: **۳۱۰** | مرحله ۱۱: **۴۲۱٫۶** | مرحله ۲۵: **۵۶۱٫۶** | مرحله ۲۶: **۶۵۸٫۸** | مرحله ۵۰: **۸۹۸٫۸** | مرحله ۹۰: **۱٬۲۹۸٫۸**

**نکته کلیدی: جایزه برد بزرگ‌ترین و سریع‌ترین جزء در حال رشد است.** مجموع جایزه برد در مراحل ۱ تا ۹۰ برابر **۴۵٬۴۵۰** است (۶۲٪ کل درآمد مراحل). همین رشد خطیِ بدون سقف، علت ساختاری مازاد سکه است.

## ۲. مجموع‌ها به تفکیک منطقه و بازه

| منطقه | مراحل | درآمد مراحل | صندوق | مجموع |
|---|---|---|---|---|
| تهران | ۱–۱۰ | ۲٬۶۵۰ | ۲۰۰ | ۲٬۸۵۰ |
| اصفهان | ۱۱–۲۰ | ۴٬۶۶۶ | ۲۰۰ | ۴٬۸۶۶ |
| شیراز | ۲۱–۳۰ | ۶٬۱۰۲ | ۲۰۰ | ۶٬۳۰۲ |
| تبریز | ۳۱–۴۰ | ۷٬۵۳۸ | ۲۰۰ | ۷٬۷۳۸ |
| کرمان | ۴۱–۵۰ | ۸٬۵۳۸ | ۲۰۰ | ۸٬۷۳۸ |
| هرمزگان | ۵۱–۶۰ | ۹٬۵۳۸ | ۲۰۰ | ۹٬۷۳۸ |
| گیلان | ۶۱–۷۰ | ۱۰٬۵۳۸ | ۲۰۰ | ۱۰٬۷۳۸ |
| مازندران | ۷۱–۸۰ | ۱۱٬۵۳۸ | ۲۰۰ | ۱۱٬۷۳۸ |
| بلوچستان | ۸۱–۹۰ | ۱۲٬۵۳۸ | ۲۰۰ | ۱۲٬۷۳۸ |
| **مجموع** | **۱–۹۰** | **۷۳٬۶۴۶** | **۱٬۸۰۰** | **۷۵٬۴۴۶** |

به تفکیک بازه: مراحل ۱–۱۰: ۲٬۸۵۰ | ۱۱–۲۵: ۷٬۶۷۴ | ۲۶–۹۰: ۶۴٬۹۲۲ | **۱–۵۰: ۳۰٬۴۹۴** | **۵۱–۹۰: ۴۴٬۹۵۲** | **۱–۹۰: ۷۵٬۴۴۶**.
هفته اول (۱۰ مرحله اول): **۲٬۸۵۰ سکه** — نسبت به طراحی ۵۰ مرحله‌ای بدون تغییر است.

## ۳. هزینه کالکشن، مجموع رایگان و شکاف

| | طراحی ۵۰ مرحله | طراحی ۹۰ مرحله | تغییر |
|---|---|---|---|
| مجموع رایگان (مراحل + صندوق) | ۳۰٬۴۹۴ | ۷۵٬۴۴۶ | ‎+۴۴٬۹۵۲ |
| هزینه کالکشن (اتوبوس‌ها) | ۱۱٬۲۰۰ | ۱۱٬۲۰۰ | ۰ |
| **شکاف (هزینه − رایگان)** | **‎−۱۹٬۲۹۴** | **‎−۶۴٬۲۴۶** | **‎−۴۴٬۹۵۲** |

**شکاف ۹۰ مرحله‌ای ‎−۶۴٬۲۴۶ سکه است.** ۴۰ مرحله اضافه دقیقاً به اندازه کل پرداختی خودشان (۴۴٬۹۵۲) شکاف را بدتر کرده‌اند.
حساسیت VIP ناچیز است (۲٬۱۹۶ از ۷۳٬۶۴۶، حدود ۳٪). اگر طراح بازی هدف مراحل سخت (H) را از ۱۶ به ۲۰ برساند، حدود ‎+۱٬۲۸۰ سکه اضافه می‌شود؛ هدف مراحل متوسط (M) از ۱۶ به ۱۸ حدود ‎+۶۴۰ — در برابر شکاف ۶۴ هزارتایی ناچیز است، اما جدول نهایی طراح باید با اسکریپت دوباره محاسبه شود.

## ۴. زمان اولین خرید پولی — اتوبوس سبز (۲۰۰ سکه)
**اتوبوس سبز فقط با تمام کردن مرحله ۱ قابل خرید است (۲۲۰ ≥ ۲۰۰).** اولین خرید پولی یک هدف نیست؛ تصادفِ تمام کردن مرحله آموزشی است. (تفاوت ۱ ستاره و ۳ ستاره وجود ندارد — بخش ۱.)
با قیمت پیشنهادی جدید (۱٬۰۰۰ سکه): قابل خرید **بعد از مرحله ۵** (مجموع ۱٬۳۰۰) — یک هدف واقعی در همان جلسه اول بازی.

## ۵. توصیه بازطراحی
**هدف سالم:** کامل شدن کالکشن در حدود مرحله ۵۵ تا ۶۵، و ادامه چالش با اسکین‌های منطقه‌ای تا حدود مرحله ۷۷، با مازاد اندک پایان بازی (کمتر از ~۱۰ هزار).

**یافته: هیچ گزینه تکی کار نمی‌کند.** فقط افزایش قیمت: شکاف ‎−۵۷٬۳۴۶ | فقط سقف جایزه برد: ‎−۴۲٬۷۹۶ | فقط اسکین جدید: ‎−۵۰٬۷۴۶.

**توصیه اصلی — بسته ترکیبی (اعداد دقیق):**
1. **سقف جایزه برد: ۵۰ + ۱۰×مرحله تا مرحله ۲۵، سپس ثابت ۳۰۰ از مرحله ۲۶ به بعد.** مجموع رایگان ۷۵٬۴۴۶ ← **۵۳٬۹۹۶**. این بزرگ‌ترین اهرم است و نقص ساختاری (رشد خطی بدون سقف) را اصلاح می‌کند؛ مراحل ۱ تا ۲۵ دست نخورده می‌مانند.
2. **نردبان قیمت جدید اتوبوس‌ها (دو تای اول رایگان می‌مانند): ۰ / ۰ / ۱٬۰۰۰ / ۲٬۰۰۰ / ۳٬۵۰۰ / ۵٬۰۰۰ / ۸٬۰۰۰ / ۱۲٬۰۰۰ = ۳۱٬۵۰۰.** اتوبوس رنگین‌کمان (۱۲٬۰۰۰) به یک جایزه واقعی پایان بازی تبدیل می‌شود.
3. **سینک جدید — یک اسکین اتوبوس برای هر منطقه، هر کدام ۱٬۵۰۰ سکه:** ۹ × ۱٬۵۰۰ = **۱۳٬۵۰۰**. مجموع سینک = ۳۱٬۵۰۰ + ۱۳٬۵۰۰ = **۴۵٬۰۰۰**. هر اسکین فقط بعد از کامل شدن منطقه خودش قابل خرید است.

**نتیجه بسته:** مجموع رایگان ۵۳٬۹۹۶ در برابر سینک ۴۵٬۰۰۰ ← **شکاف ‎−۸٬۹۹۶**؛ اتوبوس‌ها در **مرحله ۵۷** و همه خریدها در **مرحله ۷۷** کامل می‌شوند.
شکاف مثبت سخت‌گیرانه به سبک تعمیر خونه من (‎+۱٬۵۰۰) به سینک کلی **۵۵٬۴۹۶** نیاز دارد — بدون تایید صریح کاربر توصیه نمی‌شود.

**نیاز به تصمیم کاربر:** (۱) تایید سقف جایزه برد (تغییر §۵ سند طراحی)؟ (۲) تایید نردبان قیمت جدید و اسکین‌های منطقه‌ای؟ (۳) پذیرش مازاد ‎−۸٬۹۹۶ یا اصرار بر شکاف مثبت؟ (۴) آیا جایزه روزانه در مجموع رایگان حساب شود؟ (در این تحلیل جداگانه مانده است.)

## ۶. بونوس کامل شدن منطقه — توصیه: مخالف (فعلاً)
پیشنهاد ‎+۲۰۰ سکه برای هر منطقه کامل‌شده (۹ منطقه = ‎+۱٬۸۰۰): شکاف را ۱٬۸۰۰ بدتر می‌کند (‎−۶۶٬۰۴۶ در مدل پایه) و چیزی اضافه نمی‌کند که صندوق هر ۵ مرحله ندارد. **توصیه: اضافه نشود** و در هیچ مجموعی به‌صورت پنهانی لحاظ نشده است.

## ۷. نکته پیلوفورت / تست بازی
این بیلد فقط وب است؛ قیمت‌های فروشگاه فقط نمایشی‌اند، خرید واقعی و تپسل وجود ندارد. وظیفه اقتصاد در این بیلد: (الف) جریان صحیح سکه و زمان‌بندی کالکشن در تست بازی، (ب) اعداد قفل‌شده برای بیلد آینده بازار.
**تست مرورگر باید بررسی کند:** (۱) مجموع صفحه برد دقیقاً با سکه اضافه‌شده به موجودی بخواند (خرابی سیستم کمبو ثابت کرد این خودکار نیست)؛ (۲) صندوق هر ۵ مرحله دقیقاً ‎+۱۰۰ بدهد؛ (۳) قیمت اتوبوس سبز دقیقاً کسر شود و موجودی منفی نشود؛ (۴) مسافر VIP دقیقاً ۲۵ سکه بدهد؛ (۵) جایزه روزانه ۱۰۰ تا ۵۰۰ + صندوق روز هفتم باشد (عدد «۱۰۰۰» در موکاپ اشتباه و صرفاً نمایشی است)؛ (۶) هیچ منبع سکه دیگری (مثل کمبو) وجود نداشته باشد؛ (۷) تبلیغ بینابینی (هر ۳ مرحله) جایزه سکه را تغییر ندهد.
**اعداد قفل‌شده برای بیلد بازار:** سقف جایزه برد ۳۰۰ از مرحله ۲۶؛ نردبان اتوبوس ۰/۰/۱٬۰۰۰/۲٬۰۰۰/۳٬۵۰۰/۵٬۰۰۰/۸٬۰۰۰/۱۲٬۰۰۰؛ اسکین منطقه‌ای ۹ × ۱٬۵۰۰؛ صندوق ‎+۱۰۰ هر ۵ مرحله؛ جایزه روزانه ۱٬۹۰۰ در هفته. قیمت‌های تومانی فروشگاه بدون تغییر می‌مانند.

---

## A4. Senior Art Director

# Senior Art Director — Visual Difficulty Signalling
## Bus Rush (ZingPlay Game 01) — 90 Levels, 9 Zones

**Author:** Senior Art Director (ZingPlay senior team)
**Date:** 2026-12-06
**Sources:** GDD v1.1 (`gdd-bus-rush.md`, §9 art direction, §11 UI) · UI-PACK (`art-pack-bus-rush/UI-PACK.md`)
**Scope:** VISUAL side only. Tier parameters (spawn, target, timer) are the Game Designer's parallel work. No code, nothing sent to Pillowfort.

> **فارسی — درباره این سند:** این تحلیل سمت بصری سیستم نمایش سختی مرحله‌ها در بازی Bus Rush است: بازیکن چطور در یک نگاه بفهمد یک مرحله آسان، متوسط یا سخت است — هم در صفحه انتخاب مرحله (LevelSelect) و هم داخل خود بازی. پارامترهای عددی سختی کار طراح بازی است و اینجا فقط ظاهر بررسی می‌شود.

---

## 0. Locked inputs (what I did not change)

- **90 levels = 9 zones × 10:** Tehran 1–10, Isfahan 11–20, Shiraz 21–30, Tabriz 31–40, Kerman 41–50, Hormozgan 51–60, Gilan 61–70, Mazandaran 71–80, Baluchestan 81–90 (finale).
- **Brand palette (GDD §9):** Zing Yellow `#FFD60A`, Electric Violet `#6C2BFF`, Coral `#FF4D6D`, Cream `#FFF8E6`, Ink `#14101F`. Flat vector, thick dark outlines, rounded corners, chubby characters. Vazirmatn Persian text as real UI text, never baked into images.
- **LevelSelect buttons (pack file 06):** yellow star = open, violet star = current, grey padlock = locked, coral check = completed. Winding dotted path, landmark cards as zone markers.
- **User's order:** repeating 4-level cycle E,E,M,H (2 easy, 1 medium, 1 hard), starting at Level 1.
- **UI rules (GDD §11):** max 3 main buttons per screen, no tutorial text, primary button yellow min 56dp.

> **فارسی — ورودی‌های قفل‌شده:** ۹۰ مرحله در ۹ منطقه؛ پالت برند (زرد، بنفش، مرجانی، کرم، جوهری)؛ دکمه‌های انتخاب مرحله (ستاره زرد = باز، ستاره بنفش = جاری، قفل خاکستری = قفل، تیک مرجانی = کامل‌شده)؛ چرخه سختی E,E,M,H از مرحله ۱؛ حداکثر ۳ دکمه اصلی در هر صفحه و بدون متن آموزشی. هیچ‌کدام از این‌ها را تغییر نداده‌ام.

---

## 1. The system in one table / سیستم در یک جدول

Difficulty is signalled in **exactly two places, with exactly two channels** — and nowhere else.

| Tier | LevelSelect button | Gameplay HUD |
|---|---|---|
| **Easy** | Standard button, no change. 2dp Ink outline, no badge. | Level chip plain (`LVL n`), no icon. No vignette. |
| **Medium** | **Single thick Ink rim (4dp)** + **1-flame badge** (top-right). | Level chip + **1 Ink flame** next to `LVL n`. No vignette. |
| **Hard** | **Double Ink rim** (outer 4dp + 3dp Cream gap + inner 2dp) + **2-flame pill badge** (top-right). | Level chip + **2 Ink flames** next to `LVL n` + subtle Ink vignette at screen edges. |

**The governing rule:** zone owns the *background*; difficulty owns *only the rim + one badge*. The two dimensions never share a channel, so 9 zones × 3 tiers needs zero new assets — it is 9 backgrounds + 3 rim/badge rules.

> **فارسی — سیستم در یک نگاه:** سختی فقط در دو جا و فقط با دو کانال نشان داده می‌شود: (۱) در صفحه انتخاب مرحله با **حاشیه (rim) و نشان (badge)** روی دکمه، (۲) داخل بازی با **نشان شعله کنار شماره مرحله در HUD**. منطقه فقط پس‌زمینه را تعیین می‌کند و سختی فقط حاشیه و نشان را؛ پس این دو بُعد هیچ‌وقت با هم قاطی نمی‌شوند و برای ۹ منطقه × ۳ درجه سختی هیچ فایل تصویری تازه‌ای لازم نیست.

### Why Ink, why a flame — the reasoning

- **Ink `#14101F` is the only palette colour with no state meaning.** Yellow = open / primary button. Violet = current level / headings. Coral = completed. Grey = locked. Cream = background. Ink is only outlines and text — so an Ink rim or Ink badge adds emphasis without stealing any existing meaning. It also has maximum contrast on Cream, Yellow and Violet button faces.
- **A flame is the only free icon shape.** Star = open/current button face. Check = completed. Lock = locked. Heart = lives. Coin = currency. The 1–3 stars on the Win screen already mean *performance* (stars by lives remaining, GDD §7) — so difficulty must NEVER be shown as stars. A flame means "hot / intense" in every game language, is language-independent (no Persian/English text in the badge), and is drawable as one simple vector teardrop — no image asset needed.
- **Redundancy on purpose:** rim weight (geometry) + badge count (number) encode the same fact twice. A colour-blind player, a player glancing quickly, or a player on a small screen can read either channel alone. Difficulty is never carried by colour alone.

> **فارسی — چرا جوهر و چرا شعله:** جوهر تنها رنگ پالت است که هیچ معنای حالتی ندارد (زرد = باز، بنفش = جاری، مرجانی = کامل‌شده، خاکستری = قفل، کرم = پس‌زمینه)؛ پس حاشیه و نشان جوهری بدون دزدیدن معنای موجود، تأکید اضافه می‌کند و روی همه دکمه‌ها بیشترین کنتراست را دارد. شعله هم تنها شکل آیکنِ آزاد است: ستاره یعنی باز/جاری، تیک یعنی کامل‌شده، قفل یعنی قفل، قلب یعنی جان، سکه یعنی پول، و ۱ تا ۳ ستاره صفحه برد یعنی عملکرد — پس سختی هرگز نباید با ستاره نشان داده شود. شعله در همه بازی‌ها یعنی «داغ / شدید»، به زبان وابسته نیست و با یک شکل برداری ساده کشیده می‌شود؛ نیازی به فایل تصویری ندارد. حاشیه و نشان هر دو یک معنا را می‌رسانند تا اگر بازیکنی یکی را ندید، دیگری را ببیند.

---

## 2. LevelSelect — exact rules / صفحه انتخاب مرحله — قوانین دقیق

### 2.1 Base button (unchanged)

- Round button, **56dp diameter**, 2dp Ink `#14101F` outline, face per state (yellow star open / violet star current / grey + padlock locked / coral check completed). This is pack file 06, untouched.

### 2.2 Difficulty layers (added on top — the face never changes)

| Tier | Rim | Badge (top-right, overlapping the rim at 45°) |
|---|---|---|
| **Easy** | Standard 2dp Ink outline. No change. | None. |
| **Medium** | **Single thick rim: 4dp Ink** (replaces the 2dp outline, not added to it). | **20dp Cream disc**, 2dp Ink outline, containing **one solid Ink flame, ~12dp tall**. |
| **Hard** | **Double rim: outer 4dp Ink ring + 3dp Cream gap + inner 2dp Ink ring.** | **28×20dp Cream pill**, 2dp Ink outline, containing **two solid Ink flames side by side, ~9dp tall each**. |

- **Flame geometry (vector, drawn in code — NOT an image file):** a teardrop — round base, pointed tip curving slightly right, solid Ink fill, no stroke. If Pillowfort cannot draw this shape, see the fallback in §8.
- **Badge position is fixed:** top-right of the button, always. The top-left corner is reserved for the finale crown (§6) — the two never collide.
- **The difficulty layer survives state changes.** When a Medium level is completed, the face becomes the coral check — the 4dp rim and the 1-flame badge STAY. When a Hard level is the current level, the face is the violet star — the double rim and 2-flame badge STAY. Difficulty is a property of the level, not of its state; it must never be erased by completing or entering the level.
- **Numbers on the path:** buttons carry no level numbers today (star/check/lock faces). Do not add numbers to carry difficulty — the rim + badge is the signal.

> **فارسی — قوانین دقیق صفحه انتخاب مرحله:** دکمه پایه (۵۶dp، حاشیه ۲dp جوهری) بدون تغییر می‌ماند. آسان: هیچ تغییری. متوسط: **حاشیه ضخیم ۴dp جوهری + نشان دایره‌ای کرم با یک شعله جوهری** در گوشه بالا-راست دکمه. سخت: **حاشیه دوتایی جوهری (حلقه بیرونی ۴dp + فاصله ۳dp کرم + حلقه درونی ۲dp) + نشان کپسولی با دو شعله جوهری**. شعله یک شکل برداری ساده (قطره اشک) است و فایل تصویری نیست. وقتی مرحله کامل می‌شود، چهره دکمه به تیک مرجانی تبدیل می‌شود اما حاشیه و نشان سختی **باقی می‌مانند**؛ سختی ویژگی خود مرحله است، نه وضعیت آن.

---

## 3. Gameplay — exact rules / داخل بازی — قوانین دقیق

The gameplay screen (pack file 03) stays clean: HUD pill on top (coin counter, `LVL n` + target, 3 hearts, pause button), buses, passengers, nothing else. The difficulty signal is **one element only**.

| Tier | HUD | Background |
|---|---|---|
| **Easy** | Level chip reads `LVL n` — plain, no icon. | Zone background as normal. No change. |
| **Medium** | **One solid Ink flame, ~16dp**, immediately to the RIGHT of `LVL n` inside the HUD pill. | No change. |
| **Hard** | **Two solid Ink flames, ~16dp each**, immediately to the RIGHT of `LVL n` inside the HUD pill. | **Subtle Ink vignette only:** radial darkening, 0% opacity at centre → **10% Ink opacity at the screen edges**, over the background only, never over buses, passengers or HUD. |

### What I deliberately did NOT do

- **No per-difficulty background colour or sky change.** The zone owns the background (see §5). A second background dimension would mean 9 zones × 3 tiers = 27 background variants, would fight the red/blue/green/yellow buses and passengers for attention, and would be unmaintainable. The Hard vignette is atmosphere only — it is never the sole signal; the HUD flames are the signal.
- **No new text, no new button, no pop-up.** GDD §11 caps the screen at 3 main buttons and forbids tutorial text. The flame sits inside the existing HUD pill, so the button count and layout do not change.
- **No difficulty label on the Win/Lose screens.** The Win screen already uses 1–3 stars for performance; adding a difficulty mark there would confuse performance with difficulty. The player learns the tier before playing (LevelSelect) and is reminded during play (HUD) — that is enough.

> **فارسی — قوانین دقیق داخل بازی:** فقط **یک عنصر** اضافه می‌شود: شعله جوهری کنار شماره مرحله داخل نوار HUD (متوسط یک شعله، سخت دو شعله، آسان هیچی). پس‌زمینه بر اساس سختی عوض نمی‌شود چون پس‌زمینه مال منطقه است؛ فقط در مرحله‌های سخت یک **سایه ملایم جوهری در لبه‌های صفحه** (حداکثر ۱۰٪) اضافه می‌شود که فقط حال‌وهواست، نه سیگنال اصلی. هیچ متن، دکمه یا پاپ‌آپ تازه‌ای اضافه نمی‌شود و صفحه برد/باخت هم نشان سختی نمی‌گیرد چون ستاره‌های آنجا یعنی عملکرد، نه سختی.

---

## 4. Conflict resolutions / حل تعارض‌ها

### 4a. Coral already means "completed" — so Coral is NEVER used for difficulty

This was the sharpest collision in the brief. If Hard were coral-rimmed, a coral-check completed button and a coral-rimmed Hard button would be indistinguishable at a glance on a 90-button path — the player could not tell "I finished this" from "this is hard". **Resolution: difficulty uses Ink only.** Coral keeps exactly one meaning everywhere in the game: completed / reward. No coral rim, no coral flame, no coral badge, on any tier. The flame's *shape* (not its colour) carries the meaning, and Ink guarantees it cannot be confused with the coral check.

> **فارسی — تعارض مرجانی:** مرجانی یعنی «کامل‌شده»؛ اگر سخت هم مرجانی می‌شد، تیک مرجانیِ کامل‌شده با حاشیه مرجانیِ سخت در یک نگاه قاطی می‌شد. پس سختی **فقط جوهری** است و مرجانی در کل بازی فقط یک معنا دارد: کامل‌شده.

### 4b. Locked buttons SHOW their difficulty

**Decision: a locked Hard level shows its double rim + 2-flame badge; a locked Medium shows its thick rim + 1 flame; only the face stays grey with the padlock.**

Justification (planning beats mystery):
1. Bus Rush difficulty is parametric — more passengers, faster spawns, more colours (GDD §6). There is no puzzle content to spoil; knowing "level 8 is Hard" reveals nothing about *what happens*, only *how intense it is*.
2. Players plan along the path. Seeing the hard levels coming lets a player save coins, pick the right bus/skin, or simply brace. Hiding the tier until unlock would make rims and badges pop in and out as levels unlock — visually unstable and confusing.
3. The lock still reads clearly: the face is grey with a padlock, and the rim/badge sit *outside* the face. Nothing about the lock is weakened.

> **فارسی — دکمه‌های قفل هم سختی را نشان می‌دهند:** سختی Bus Rush عددی است (تعداد و سرعت مسافر)، نه معما؛ پس دانستن «مرحله ۸ سخت است» چیزی را لو نمی‌دهد. بازیکن با دیدن سختیِ جلوتر برنامه‌ریزی می‌کند و اگر نشان فقط بعد از باز شدن ظاهر می‌شد، مسیر از نظر بصری ناپایدار می‌شد. چهره دکمه همچنان خاکستری با قفل می‌ماند و فقط حاشیه و نشان سختی دیده می‌شود.

### 4c. Gameplay stays clean — one element, inside an existing container

Resolved in §3: the flame lives inside the existing HUD pill next to `LVL n`. No new bar, no new button, no background recolour, no text. The Hard vignette is a single opacity layer with no new shapes. Total added elements per gameplay screen: **one icon group (0/1/2 flames)**.

> **فارسی — تمیزی صفحه بازی:** نشان سختی داخل همان نوار HUD موجود قرار می‌گیرد؛ نه نوار تازه، نه دکمه تازه، نه متن تازه. در هر صفحه بازی فقط یک گروه آیکن (صفر/یک/دو شعله) اضافه می‌شود.

### 4d. Two further collisions the brief did not name

- **Stars are taken (performance, not difficulty).** Win-screen stars (1–3 by lives remaining, GDD §7) already mean how well you played. Difficulty-as-stars would make "3-star Easy" and "1-star Hard" unreadable. Hence flames, not stars.
- **Bus colours are taken (gameplay, not difficulty).** Red/blue/green/yellow are the buses and passengers themselves. A red rim for Hard or a green rim for Easy would read as "this level uses the red bus" or collide with passenger colours. Hence Ink rims, never a bus colour.

> **فارسی — دو تعارض دیگر:** ستاره‌ها مال عملکرد در صفحه برد هستند، نه سختی؛ و رنگ‌های قرمز/آبی/سبز/زرد مال اتوبوس‌ها و مسافرها هستند، نه سختی. به همین دلیل حاشیه‌ها جوهری‌اند و نشان شعله است، نه ستاره و نه رنگ اتوبوس.

---

## 5. Zone × difficulty — how the two dimensions combine / ترکیب منطقه و سختی

**Rule:** the zone accent drives ONLY (1) the LevelSelect path background wash and landmark card, and (2) the gameplay sky / skyline silhouettes. Difficulty drives ONLY the button rim + badge (LevelSelect) and the HUD flame + vignette (gameplay). The two never touch the same element.

### Zone accent colours (PROPOSED hexes — UI-PACK names the accents, not the hexes; coordinator to lock)

| Zone | Levels | Accent | Hex | Note |
|---|---|---|---|---|
| Tehran | 1–10 | BRT red | `#D62828` | |
| Isfahan | 11–20 | Turquoise | `#2EC4B6` | Green-leaning turquoise |
| Shiraz | 21–30 | Deep rose | `#C9184A` | Deliberately deeper than Coral `#FF4D6D` — see note below |
| Tabriz | 31–40 | Mosque blue | `#2A6F97` | Deep blue, distinct from Violet `#6C2BFF` |
| Kerman | 41–50 | Sand orange | `#DE8F3E` | |
| Hormozgan | 51–60 | Sea aqua | `#0096C7` | Blue-leaning aqua, distinct from Isfahan |
| Gilan | 61–70 | Deep rice green | `#1B4332` | Very deep green |
| Mazandaran | 71–80 | Forest green | `#52B788` | Brighter green, distinct from Gilan |
| Baluchestan | 81–90 | Lipar pink | `#F4A7B9` | Light beach pink, distinct from Shiraz rose |

### Accent usage rule (protects readability — this is a hard rule, not a suggestion)

- **Background wash:** Cream `#FFF8E6` base + zone accent at **12% opacity**, sky band only. Never a full-strength accent field behind buses or passengers.
- **Landmark card:** full-strength accent used ONLY on the card's band/label edge — a stripe, not a flood.
- **Gameplay skyline:** silhouettes tinted with the accent at **25% opacity**.
- **Why:** full-strength red/blue/green backgrounds would destroy the contrast of the red/blue/green/yellow buses and passengers. The accent must stay a *tint* in play space and a *stripe* on cards.
- **Shiraz note:** Shiraz rose `#C9184A` was chosen deep/raspberry precisely so it cannot be confused with Coral `#FF4D6D` (completed). A lighter Shiraz pink would have collided with the completed-check colour on the same screen.
- **Zone boundaries:** Gilan/Mazandaran greens and Isfahan/Hormozgan aquas are close by design (neighbouring nature zones). They are never on screen together except at the single boundary step on the path — and there the landmark card + zone label (real Vazirmatn UI text, e.g. «گیلان») disambiguates. Do not "fix" this by inventing a new accent colour outside the brief.

> **فارسی — ترکیب منطقه و سختی:** رنگ منطقه فقط (۱) پس‌زمینه مسیر و کارت نماد و (۲) آسمان و خط افق داخل بازی را تعیین می‌کند؛ سختی فقط حاشیه و نشان دکمه و شعله HUD را. رنگ منطقه در پس‌زمینه فقط با **۱۲٪ شفافیت** روی کرم می‌نشیند و روی کارت نماد فقط یک نوار است، نه کل کارت — چون رنگ قوی پشت اتوبوس‌ها و مسافرها کنتراست را خراب می‌کند. رز شیراز عمداً تیره انتخاب شده تا با مرجانیِ «کامل‌شده» قاطی نشود. سبزهای گیلان/مازندران و فیروزه‌ای‌های اصفهان/هرمزگان به هم نزدیک‌اند اما فقط در مرز دو منطقه کنار هم دیده می‌شوند و آنجا کارت نماد و برچسب نام منطقه (متن واقعی وزیرمتن) تفاوت را مشخص می‌کند.

---

## 6. Worked examples / مثال‌های کارشده

Cycle alignment (E,E,M,H from Level 1): levels ≡1,2 (mod 4) = Easy; ≡3 = Medium; ≡0 (mod 4) = Hard. So Level 1 Easy, 2 Easy, 3 Medium, 4 Hard, 5 Easy, 6 Easy, 7 Medium, 8 Hard, 9 Easy, 10 Easy — and so on through 90.

### Tehran — L1 Easy, L3 Medium, L4 Hard

- **L1 Easy (Tehran):** Yellow star button, 56dp, standard 2dp Ink outline, **no badge, no rim change**. Path background Cream + Tehran red `#D62828` wash at 12% in the sky. Gameplay: HUD reads `LVL 1`, plain — no flame, no vignette. Red + blue buses (2 colours, per the band rule).
- **L3 Medium (Tehran):** Yellow star button, **single thick 4dp Ink rim + 1-flame badge** top-right. Same Tehran background. Gameplay: HUD reads `LVL 3` + **one Ink flame** to its right. No vignette.
- **L4 Hard (Tehran):** Yellow star button, **double Ink rim (4dp + 3dp gap + 2dp) + 2-flame pill badge** top-right. Same Tehran background. Gameplay: HUD reads `LVL 4` + **two Ink flames**; subtle Ink vignette at the edges (10% max).

### Baluchestan — L88 Hard, L89 Easy, L90 Easy + grand finale

- **L88 Hard (Baluchestan):** 88 mod 4 = 0 → Hard. Yellow star button (assuming reached), **double Ink rim + 2-flame pill badge**. Path background Cream + Lipar pink `#F4A7B9` wash at 12%; Martian-mountains landmark card nearby with a pink band. Gameplay: HUD `LVL 88` + **two Ink flames** + vignette. Pink background, hard level — the two read independently, exactly as designed.
- **L89 Easy (Baluchestan):** Yellow star button, standard 2dp outline, **no badge**. Gameplay: HUD `LVL 89` plain. The contrast with L88 beside it is the proof the system works: same pink zone, visibly different difficulty.
- **L90 Easy + grand finale (Baluchestan):** see §7 — large button + crown + halo + «فینال» label, but **no rim change and no flame**, because the level itself is Easy. Gameplay: HUD shows the **crown** before `LVL 90`, no flame, no vignette.

> **فارسی — مثال‌ها:** تهران: مرحله ۱ آسان (دکمه معمولی، بدون نشان؛ HUD ساده)، مرحله ۳ متوسط (حاشیه ۴dp + یک شعله؛ HUD یک شعله)، مرحله ۴ سخت (حاشیه دوتایی + دو شعله؛ HUD دو شعله + سایه لبه). بلوچستان: مرحله ۸۸ سخت (همان قواعد، روی پس‌زمینه صورتی لیپار)، مرحله ۸۹ آسان (بدون نشان — تفاوت با ۸۸ در کنار هم، اثبات کارکرد سیستم است)، مرحله ۹۰ آسان اما فینال بزرگ (طبق بخش ۷: دکمه بزرگ + تاج، بدون شعله).

---

## 7. Zone-finale treatment (levels 10, 20, …, 90) / طراحی مرحله پایانی هر منطقه

### 7.1 Finale button (LevelSelect)

Every zone's last level (10, 20, 30, …, 90) gets **three finale channels, none of which is a difficulty channel**:

1. **Size:** **70dp diameter** (1.25× the standard 56dp).
2. **Crown badge:** a **3-point crown, Zing Yellow `#FFD60A` fill, 2dp Ink outline, ~22dp wide**, at the **top-LEFT** of the button — the opposite corner from the difficulty badge (top-right), so the two coexist without touching.
3. **Halo:** a soft outer glow in the **zone accent at 40% opacity, 8dp spread**, behind the button — and the same glow on that zone's landmark card when the finale is the current level.

- **Locked finale:** size + crown stay visible; halo drops to **40% → 15% opacity** (dimmed = "not yet"). The face is grey + padlock, as usual.
- **Completed finale:** face becomes the coral check; size + crown + full halo stay.
- **Grand finale, Level 90:** all of the above, plus **80dp diameter** (1.43×), and a small **«فینال» label in real Vazirmatn UI text** (Ink text on a Cream pill, 2dp Ink outline) directly under the button. No baked-in text in any image.

### 7.2 Finale in gameplay

- The HUD level chip gains the **same small crown (16dp, Yellow fill, Ink outline) immediately to the LEFT of `LVL n`**. Crown = finale, flames = difficulty; left vs right of the level number keeps them apart.
- No extra background change beyond the zone background. The Win screen for a finale level shows the zone landmark card with its accent band (existing art, no new asset).

### 7.3 Interaction with difficulty — and the alignment dependency (IMPORTANT)

- **Finale treatment and difficulty treatment are independent and stackable.** A finale that is Hard shows all of it at once: large button + crown (top-left) + halo + double Ink rim + 2-flame badge (top-right). Nothing collides, because each signal owns its own corner/channel.
- **DEPENDENCY — the designer must confirm the cycle alignment:** under the natural alignment (E,E,M,H starting at Level 1), **every zone finale is Easy** — 10, 20, …, 90 are all ≡2 (mod 4). That is the case in the worked examples above (L10 Easy, L90 Easy). This is *fine* for this design: the finale still reads as special through size + crown + halo, which are not difficulty signals — an Easy finale looks important, not easy. **But if the Game Designer rotates or shifts the cycle** (e.g. so finales land on Hard), the finale treatment does not change — only the rim/badge change. The finale rules in §7.1–7.2 are alignment-proof either way. **Coordinator: get the designer to lock the alignment in writing; if it changes, only the worked examples in §6 move, not this system.**

> **فارسی — مرحله پایانی هر منطقه:** دکمه پایانی هر منطقه (۱۰، ۲۰، …، ۹۰) سه نشانه مخصوص دارد که هیچ‌کدام مال سختی نیست: **اندازه بزرگ‌تر (۷۰dp)**، **تاج زرد با حاشیه جوهری در گوشه بالا-چپ** (روبروی نشان سختی که بالا-راست است)، و **هاله نور به رنگ منطقه**. مرحله ۹۰ بزرگ‌تر هم هست (۸۰dp) و برچسب «فینال» با متن واقعی وزیرمتن زیر آن می‌آید. داخل بازی هم یک تاج کوچک سمت چپ شماره مرحله می‌نشیند. **وابستگی مهم:** با چیدمان طبیعی چرخه (E,E,M,H از مرحله ۱)، **همه مرحله‌های پایانی آسان می‌شوند** (۱۰، ۲۰، …، ۹۰)؛ این مشکلی نیست چون تاج و اندازه و هاله ربطی به سختی ندارند و فینالِ آسان هم مهم به نظر می‌رسد. اما اگر طراح بازی چرخه را جابه‌جا کند، فقط مثال‌ها عوض می‌شوند، نه این سیستم — طراح باید چیدمان را کتبی قفل کند.

---

## 8. What Pillowfort must be told — exact spec lines / چیزی که باید دقیقاً به Pillowfort گفته شود

These lines go into the Pillowfort edit verbatim (adapted only for the conversational format). They are written as rules, not requests.

### Spec lines (LevelSelect)

1. `LevelSelect buttons are 56dp round. Difficulty is shown ONLY by rim + badge — never by changing the button face.`
2. `Easy level: standard 2dp Ink #14101F outline, no badge.`
3. `Medium level: single thick 4dp Ink #14101F rim + 20dp Cream #FFF8E6 disc badge at top-right with ONE solid Ink flame inside.`
4. `Hard level: double Ink rim (outer 4dp + 3dp Cream gap + inner 2dp) + 28x20dp Cream pill badge at top-right with TWO solid Ink flames side by side.`
5. `Flame = simple vector teardrop shape, solid Ink #14101F fill. Crown = simple 3-point vector shape, Zing Yellow #FFD60A fill, 2dp Ink outline. Both are drawn in code as UI shapes — DO NOT use image files for them.`
6. `NEVER use Coral #FF4D6D for difficulty. Coral means completed only. NEVER use stars for difficulty — stars mean Win-screen performance. NEVER use red/blue/green/yellow for difficulty — those are bus and passenger colours.`
7. `Locked buttons SHOW difficulty: grey face + padlock, but the correct rim + badge stay visible.`
8. `Completed buttons KEEP difficulty: coral check face, but the correct rim + badge stay visible.`
9. `Zone-finale levels (10, 20, 30, 40, 50, 60, 70, 80, 90): button 70dp, 3-point Yellow crown badge at top-LEFT, soft zone-accent halo at 40% opacity behind the button. Level 90: button 80dp + real Vazirmatn UI text label «فینال» under the button.`
10. `Zone accent is background wash only: Cream base + accent at 12% opacity in the sky band; landmark cards get the accent as a stripe only. Never a full-strength accent field behind buses or passengers.`

### Spec lines (gameplay)

11. `Gameplay HUD: add ONE flame icon group immediately right of LVL n inside the existing HUD pill — Medium 1 solid Ink flame (~16dp), Hard 2 solid Ink flames, Easy none. No new button, no new text, no new bar.`
12. `Hard levels ONLY: subtle radial Ink vignette, 0% centre to 10% opacity at screen edges, over background only. Medium and Easy: no vignette.`
13. `Finale levels in gameplay: small Yellow crown (16dp, Ink outline) immediately LEFT of LVL n.`

### Audit checklist (what the QA pass must verify — open LevelSelect, check each line)

- [ ] L1: no rim change, no badge. L3: single thick rim + 1 flame. L4: double rim + 2 flames.
- [ ] L8 locked (grey face + padlock) still shows double rim + 2 flames.
- [ ] Complete L3: face becomes coral check AND the thick rim + 1 flame remain.
- [ ] L10: 70dp button + crown top-left + halo, no flame (Easy finale).
- [ ] L88: double rim + 2 flames on the pink Baluchestan background. L90: 80dp + crown + «فینال» label, no flame.
- [ ] Play L4: HUD shows 2 flames next to LVL 4 + edge vignette. Play L1: HUD shows no flame, no vignette. Play L90: HUD shows crown left of LVL 90, no flame.
- [ ] No Coral anywhere except completed faces. No stars used for difficulty. No difficulty signal made from an image file.

### Failure rule

**A wrong or missing difficulty signal is a DEFECT, not polish.** Wrong rim, missing badge, a flame on an Easy level, a Coral difficulty element, a completed button that lost its rim/badge, or a finale without crown/size = the build fails the QA gate and goes back to Pillowfort. This is a correctness rule (the player must be able to trust what the button promises), not a taste rule.

> **فارسی — دستور دقیق برای Pillowfort و چک‌لیست ممیزی:** قوانین بالا باید کلمه‌به‌کلمه به Pillowfort داده شوند: سختی فقط با حاشیه و نشان جوهری؛ مرجانی فقط یعنی کامل‌شده؛ ستاره فقط یعنی عملکرد؛ رنگ اتوبوس‌ها هرگز یعنی سختی نیست؛ دکمه قفل و کامل‌شده هم نشان سختی را نگه می‌دارند؛ فینال‌ها بزرگ‌تر با تاج و هاله‌اند. ممیزی باید تک‌تک موارد را روی صفحه انتخاب مرحله و داخل بازی چک کند (مرحله ۱ بدون نشان، ۳ با یک شعله، ۴ با دو شعله، ۸ قفل با نشان سخت، ۱۰ و ۹۰ با تاج و بدون شعله). **قانون خرابی: نشان سختیِ اشتباه یا جاافتاده نقص است، نه سلیقه** — یعنی رد شدن در گیت QA و برگشت به Pillowfort.

---

## 9. Risks & constraints / ریسک‌ها و محدودیت‌ها

1. **Pillowfort recreates uploaded images instead of using them verbatim (proven twice with the splash).** Consequence, stated as a hard constraint: **no difficulty signal may depend on a new image asset.** Every signal in this document is a UI rule — a rim width, a solid-colour vector shape (flame, crown), a size, an opacity. If Pillowfort redraws the art pack, the rims/badges/crowns still work because they are drawn by the UI layer, not baked into any image. **Fallback if Pillowfort cannot draw vector shapes at all:** Medium badge = 1 solid Ink dot, Hard badge = 2 solid Ink dots (same badge, same positions); crown fallback = size + halo + «فینال» label only, no crown shape. The fallback keeps the count channel (0/1/2) even with zero shape-drawing ability — but it must be reported as a degradation, not silently substituted.
2. **Small-size legibility.** At 56dp, a 4dp rim vs a 2dp rim is visible; a double rim is unmistakable. The 20dp badge with a 12dp flame is the smallest element in the system — if Pillowfort renders it smaller than specified, the badge (not the rim) will be the first thing to fail in QA. Check badge size explicitly in the audit.
3. **Zone-accent proximity.** Shiraz rose vs Coral, Tabriz blue vs Violet, Isfahan vs Hormozgan aquas, Gilan vs Mazandaran greens — each pair is close. The design survives this only because accents are washes/stripes and difficulty is Ink-only. If anyone proposes making difficulty colour-coded per zone, the system collapses — refuse it.
4. **90-button path density.** On a winding path with 90 buttons, rims and badges must stay exactly as specified — no extra decoration per button (no shadows, no glow except finale halos). Any per-button decoration Pillowfort adds "to make it prettier" is visual noise and a defect.
5. **Dependency on the Game Designer:** the cycle alignment (which levels are E/M/H) and the zone accent hexes (§5) must be locked in writing. This visual system is alignment-proof, but the worked examples (§6) and the audit checklist (§8) assume E,E,M,H from Level 1.

> **فارسی — ریسک‌ها:** چون Pillowfort تصویرهای آپلودشده را بازسازی می‌کند (دو بار با اسپلش ثابت شد)، **هیچ نشان سختی نباید به فایل تصویری تازه وابسته باشد** — همه‌چیز قانون UI است: ضخامت حاشیه، شکل برداری شعله و تاج، اندازه، شفافیت. اگر Pillowfort نتواند شکل برداری بکشد، جایگزینِ اضطراری نقطه‌های جوهری است (متوسط ۱ نقطه، سخت ۲ نقطه) و باید به‌عنوان افت کیفیت گزارش شود، نه جایگزینی بی‌صدا. نزدیک بودن رنگ‌های مناطق به هم فقط به این دلیل قابل‌تحمل است که رنگ منطقه فقط یک ته‌مایه است و سختی فقط جوهری است.

---

## 10. Disagreement / pushback — clearly marked / مخالفت — مشخص‌شده

I have **no disagreement with the locked structure** (90 levels, 9 zones, brand palette, button states, E,E,M,H cycle). I record **one scoped pushback against the brief's premise**:

- **The brief asked for "background intensity" as a gameplay difficulty signal. I reject it as a primary channel.** The background is owned by the zone; giving it a second job (difficulty) would create 27 variants, fight the bus/passenger colours for attention, and hand Pillowfort an image problem (backgrounds are the assets it recreates). I replaced it with the HUD flame badge as the normative signal and kept only a decorative Hard-only vignette (10% Ink, edges) as atmosphere. If the coordinator or user insists on a background-intensity signal, it must be specified as an opacity rule on the existing zone wash (e.g. Hard = wash at 20% instead of 12%) — never as a new background image or colour.

> **فارسی — مخالفت مشخص:** با ساختار قفل‌شده مخالفتی ندارم. فقط با یک پیش‌فرض خلاصه کار مخالفم: «شدت پس‌زمینه» به‌عنوان سیگنال اصلی سختی داخل بازی را رد می‌کنم، چون پس‌زمینه مال منطقه است و تغییر آن یعنی ۲۷ نسخه پس‌زمینه و جنگ با رنگ اتوبوس‌ها و مسافرها. به‌جای آن نشان شعله در HUD سیگنال اصلی است و فقط یک سایه ملایم در مرحله‌های سخت، حال‌وهواست.

---

## 11. Open items for the coordinator / موارد باز برای هماهنگ‌کننده

1. **Lock the cycle alignment in writing** with the Game Designer (assumed: E,E,M,H from Level 1 → all zone finales Easy). If it changes, §6 examples and §8 checklist move; the system does not.
2. **Lock the zone accent hexes in §5** (proposed by me; UI-PACK names the accents but gives no hexes).
3. **Confirm the flame/crown vector fallback** (§9.1) is acceptable to the user before it goes to Pillowfort — or get a drawn flame/crown approved as part of the art pack.
4. **Confirm the locked-Hard visibility decision (§4b)** with the user — it is a deliberate design choice (planning over mystery), not a default.

> **فارسی — موارد باز:** قفل کتبی چیدمان چرخه با طراح بازی؛ قفل کدهای رنگ مناطق؛ تأیید جایگزین اضطراری شعله/تاج؛ تأیید تصمیم نمایش سختی روی دکمه‌های قفل با کاربر.

---

*End of Senior Art Director analysis. Visual side only — no code, nothing sent to Pillowfort.*

# Part B — Coordinator Synthesis

## B1. Reconciliations — every disagreement, resolved

### D1. Cycle alignment: RESET (Designer) vs CONTINUOUS (Tech, Art assumed) → RESET adopted

The Game Designer chose **RESET at every zone boundary** (per zone E,E,M,H,E,E,M,H,E,H). The Tech Lead (§0, §6.2) and the Art Director (§6, §7.3) both worked from the CONTINUOUS reading (cycle position = (level−1) mod 4), under which zone openers vary and every zone finale is Easy (L10/20/…/90 ≡ 2 mod 4), including L90 = Easy.

**Resolution: RESET is adopted.** Reasons: (1) every zone opener is Easy by construction — the worst case of the continuous cycle lands exactly on L11, the first 3-colour / VIP / hurried level, which must be Easy; (2) every Hard is followed by two Easies, structurally, never by accident — the single most important churn defence; (3) every zone finale is a Hard boss, so the +100 chest and driver unlocks land immediately after effort, and L90 is Hard by construction, as a finale must be. The continuous cycle's one virtue (variety) is real but smaller than these three; if playtesting shows the rhythm feels too predictable, the cheaper fix is to vary parameters *inside* tiers, not to break the alignment (Designer §1.3).

**What this supersedes:** Tech §0 cycle-position table (L11=M, L14=E, L50=E, L90=E are wrong — correct: L11=E, L14=H, L50=H, L90=H); Tech §1.2 worked example rows; Tech §2.2–§2.4 edit texts where they state L11=M / L90=E; Tech §3 checks #4/#5/#8/#9 (corrected in full in §B3 below); Tech §6.2 (moot — the cycle definition itself now includes the position-10 override, so the cycle stays pure and verifiable: "E,E,M,H,E,E,M,H,E,H per zone"); Art §6 worked examples (L10/L90 Easy) and §8 checklist lines for L10/L90 (corrected in §B4 below). Art's system itself is alignment-proof (§7.3) and needs no change — only its examples move.

### D2. L90 finale: Hard by construction — Tech §6.2 resolved

Tech offered two options for the L90-on-E problem: (a) keep the cycle pure and let presentation carry the finale, or (b) break the cycle once for L90, warning that (b) makes the cycle unverifiable. The Designer's reset **dissolves the dilemma**: the cycle definition includes the position-10 override, so L90 = Hard *and* the cycle remains a verifiable rule (any level's tier is computable from its position in its zone). No exception exists. Tech's recommendation (a) is therefore adopted in substance — presentation (crown, halo, 80dp, «فینال») still carries the finale weight on top of the Hard tier.

### D3. Timer: tier-varied 75/60/40/35 (Designer) vs "ALWAYS 60 seconds" (Tech guards, UI-PACK) → tier-varied adopted

The GDD sets **no timer duration** — 60s was the builder's choice in the Unity phase, and UI-PACK carried it as "60s timer". The Designer treats 60s as the Medium/base value and varies it by tier (Easy 75 / Medium 60 / Hard 40, 35 from L51). **Adopted.** The timer is the Hard tier's only clock lever in Band C; a flat 60s would cut Band C Hard P(lose) from ~8% to ~5% (Designer §7.1) and leave Hard with no time pressure at all. 

**What this supersedes:** Tech §1.4 guard clause 2 ("ALWAYS 60 seconds") is rewritten (see §B3); Tech §2.3 Part B confirmation "(b) levels 31–60 keep … 60s timer" → "timer per the table (75/60/40)"; Tech §3 checks #6/#7/#8/#9 timer values (corrected in §B3); Tech DONE definition D5 ("L26+ show 60s timer") → "L26+ show the tier timer from the table". The guard's intent — *no timer before L26* — is unchanged and preserved.

### D4. Spawn formula: 1.6 − 0.02×level (Designer/table) vs 1.6 − 0.02×(level−1) (Tech) → Designer's locked

The GDD ("1.6s start, 0.02 less per level") is ambiguous between the two readings. Tech locked (level−1) so L1 = 1.60s. The Designer's generated table uses **1.6 − 0.02×level** (L1 base = 1.58s; L1 Easy spawn = 1.58 × 1.15 = 1.82s, spot-verified in the re-run). **The table governs — the Designer's formula is locked.** The difference is 0.02s per level, below Tech's ±0.15s acceptance tolerance, so either reading passes acceptance; but the table must be internally consistent and it is. Tech's check #1 value "Spawn ≈ 1.60s" is corrected to the table value **1.82s** (the tier multiplier applies — the base value alone is never the observable). Floor binds at L45 (base = 0.70s); floor is absolute after the multiplier (D9).

### D5. Departure coins: BOTH +10/passenger AND +40/departure apply — canonical model settled

The Designer (§7.2.4) and the Tech Lead both flagged the GDD ambiguity: §5 lists "+10 per passenger" and "bus departs +40" — is the +40 additional, or does it include the passenger coins? **Resolved by evidence, not by opinion:** the Unity Phase 3 in-code tests passed both `bus_departs_on_4th_passenger_and_pays_40` and `coin_amounts_10_per_normal_40_per_depart` (26/26 PASS), i.e. the shipped implementation pays +10 per boarding AND +40 on departure. The Pillowfort play test confirmed the same behaviour (coins rose per boarding; bus departure paid). **Canonical model = Monetization's: level earnings 73,646, free total 75,446.**

Consequences: the Designer's §7.3 economy flag (62,513) is the **passenger-only lower bound** — it excludes exactly the 13,000 departure coins, plus a 67-coin VIP-rate difference (tier-varied VIP mean 12.3% vs flat 12%). 62,513 + 13,000 − 67 = 75,446. Both seniors are right under their stated models; the difference is now fully accounted for, not a disagreement. **Also corrected:** the Designer §7.3 cites "collection total 15,750" and a "2,075-coin collection gap" — both are **Fix My Room's numbers**, wrong for Bus Rush (the same brief error Monetization caught in §0.1). Correct Bus Rush figures: collection **11,200**, 50-level gap **−19,294**. The Designer's directional conclusion (the extension breaks the balance) stands — it is, if anything, stronger with the correct numbers.

### D6. Healthy-gap target: Monetization's completion-based target adopted as the recommendation

Monetization (§0.3) rejects importing Fix My Room's positive-gap target wholesale into Bus Rush: a strict +1,500 gap would need a ~55,500 total sink (≈5× prices), which would make early buses unaffordable and break the collection's purpose (quick early wins). **Adopted as the recommendation:** collection completes at ~60–70% of the level set (L57), zone-skin chase extends to ~L77, residual surplus modest (−8,996). The strict positive-gap route is NOT adopted without an explicit user decision — it is listed as Decision #2 in §B6.

### D7. Background intensity as a difficulty signal: Art's pushback adopted

The brief asked for "background intensity" as a gameplay difficulty signal. Art (§10) rejects it as the primary channel: the background is owned by the zone; a second background dimension means 27 variants, fights the bus/passenger colours, and hands Pillowfort an image problem (backgrounds are the assets it recreates). **Adopted:** the HUD flame badge is the normative gameplay signal; the Hard-only vignette (10% Ink, edges) is atmosphere only. If the user insists on a background-intensity signal, it must be specified as an opacity rule on the existing zone wash (e.g. Hard = wash at 20% instead of 12%) — never as a new background image or colour.

### D8. Zone accent hexes: locked as Art proposed

UI-PACK names the zone accents but gives no hexes. Art §5 proposes: Tehran `#D62828`, Isfahan `#2EC4B6`, Shiraz `#C9184A` (deliberately deeper than Coral), Tabriz `#2A6F97`, Kerman `#DE8F3E`, Hormozgan `#0096C7`, Gilan `#1B4332`, Mazandaran `#52B788`, Baluchestan `#F4A7B9`. **Locked as proposed** (coordinator decision; user to confirm — Decision #4). Accent usage rule (Art §5): Cream base + accent at 12% opacity, sky band only; landmark cards get the accent as a stripe only; never a full-strength accent field behind buses or passengers.

### D9. Spawn floor: absolute (Designer) vs base-only (alternative) → absolute

Designer §3d rules the 0.7s floor absolute — it applies after the tier multiplier, so from L46 Medium and Hard both spawn at exactly 0.70s and Easy at 0.80s. **Adopted** (UI-PACK states late levels are "at the 0.7s floor"). Late Hard escalation therefore uses hurried +5pts (40%→45%) and timer −5s (40s→35s) from L51, not faster spawns. The honest limit is stated in Designer §3d: L51–90 are not much harder than L26–50 in raw parameters — the zones differ by theme, landmark, and a slightly tighter screw.

### D10. Zone-completion bonus +200/zone: AGAINST

Monetization §6 recommends against it: the economy already over-pays by tens of thousands; a zone bonus (+1,800 total) moves the gap the wrong way (−66,046 base / −10,796 capped) and adds nothing the chest every 5 levels does not already provide. **Adopted: no zone-completion bonus.** Totals in this document exclude it.

## B2. The locked table — what governs delivery

The canonical 90-level table is the Designer's §4 table in Part A (generated by `build_table.py`, output in `table_output.txt`). It was re-run by the coordinator and is **byte-identical** to the saved output: 90 rows, tier counts E45 / M18 / H27, all zone openers Easy, all zone finales Hard.

**Final delivery schema (10 columns, fixed order)** — the Designer's table, which extends Tech §1.2's 9-column schema with the tier parameters as real columns (rates, not booleans), satisfying Tech's precondition that every E/M/H row differs numerically from its neighbours:

`level | zone | difficulty | colours | target | spawn_s | vip_rate | timer_s | hurried_rate | max_on_screen`

- `vip_rate`: `—` for L1–10; otherwise the tier rate (8% / 10% / 12% / 16% / 18%). Mean across L11–90 = **12.3%**, consistent with the GDD's "~12%".
- `timer_s`: `—` for L1–25; otherwise 75 / 60 / 40 (35 for Hard from L51).
- `hurried_rate`: `0%` for L1–10; otherwise the tier rate (5% / 20% / 25% / 35% / 40% / 45%).
- `spawn_s`: base max(0.7, 1.6 − 0.02×level) × tier multiplier (E ×1.15 / M ×1.00 / H ×0.85), floored at 0.70 absolute, 2 decimals.

**Delivery plan (Tech §2, unchanged except the corrected values):** AFTER browser task 200bb071 finishes; ONE conversational edit in the existing project, never a new prompt; split into 3 parts (A: L1–30, B: L31–60, C: L61–90) with row-level confirmation after each part (a vague "Done!" is not a confirmation — the browser asks once for the exact rows, and if Pillowfort cannot list them the part is NOT accepted). The exact edit texts in Tech §2.2–§2.4 apply with these corrections: (1) the table pasted is the Designer's 10-column table; (2) guard clause 2 reads as rewritten in §B3; (3) Part B confirmation "(b)" reads "timer per the table (75/60/40)"; (4) Part C's L90 line is already correct (L90 = H, 35s, 45%, 18%).

**Guard clauses — corrected versions (verbatim, repeat in every part):**
1. `VIP passengers appear ONLY in levels 11–90. Levels 1–10 have ZERO VIP passengers. VIP pays +25 coins and spawns at the rate in the table for that level (Easy 8–10%, Medium 12%, Hard 16–18%; mean ~12%).`
2. `The countdown timer appears ONLY in levels 26–90. Timer seconds are per the table for that level: Easy 75 seconds, Medium 60 seconds, Hard 40 seconds (35 seconds from level 51). Levels 1–25 have NO timer.`
3. `The 4th passenger colour (yellow) appears ONLY in levels 26–90. Levels 1–10 use 2 colours (red, blue). Levels 11–25 use 3 colours (red, blue, green).`
4. `Hurried passengers (passengers who walk faster and leave sooner) appear ONLY in levels 11–90. Levels 1–10 have NO hurried passengers.`

**DO NOT ADD list (Tech §1.3, unchanged):** no combo system (in any form, under any name); no new currencies; no changed prices; no renamed title ("Bus Rush", brand "ZingPlay"); no new features/power-ups/modes/screens/mechanics; no changed core rules; no smoothing/averaging/interpolating/rounding — implement each row exactly, including rows that look too easy or too hard next to their neighbours.

## B3. Corrected acceptance checks — supersedes Tech §3 in full

Tech §3 was written under the CONTINUOUS alignment and the (level−1) spawn formula, with tier values [PENDING]. The table below is the corrected acceptance set, computed from the Designer's locked table. **Failure rule (unchanged): if ANY spot check mismatches the table, the edit is NOT accepted.** Levels not played are reported as UNVERIFIED, never as passed. Spawn is timed (arrivals in a 10-second window, or seconds between consecutive arrivals); a difference over ±0.15s is a mismatch. Hurried is checked over ≥20s of play. Gating is recorded per played level as a 4-cell row (VIP? / timer? + seconds / colours counted / hurried?) and all four cells must match the table.

| # | Level to play | What it proves | Verify against the locked table (observable) |
|---|---|---|---|
| 1 | **L1** (Tehran, E) | Baseline easy; onboarding | HUD target **0/8**. Only **red + blue** passengers and buses. **No VIP, no timer, no hurried** in 20s. Spawn ≈ **1.82s**. Win reward **60** (50+10×1) + departures +40 each. 3★ if no life lost. |
| 2 | **L3** (Tehran, M) | First MEDIUM — tier difference must be visible | Same band (2 colours, target 8, no VIP/timer/hurried) BUT spawn ≈ **1.54s**, max on screen **5**, mild colour skew. Must play observably differently from L1/L2 — if identical in every observable, the tier is NOT implemented: FAIL. |
| 3 | **L4** (Tehran, H) | First HARD — hardest in zone 1 | Spawn ≈ **1.29s**, max on screen **6**, strong skew / runs. Must be observably harder than L3 — if it feels identical, FAIL. |
| 4 | **L11** (Isfahan, E) | First VIP / 3-colour / hurried level — the gating boundary, on an EASY row | HUD target **0/12**. **3 colours** (red, blue, green) — no yellow. **VIP appears** (larger passenger; pays **+25**; rate 8%). **No timer**. **Hurried appears** within 20–30s (5%). Spawn ≈ **1.59s**. Zone changes to Isfahan (Si-o-se-pol landmark). |
| 5 | **L14** (Isfahan, H) | HARD inside the VIP band — gating must hold on a hard row | HUD target **0/12**, 3 colours, VIP **16%**, hurried **35%**, **no timer**. Spawn ≈ **1.12s**. Max on screen 7. |
| 6 | **L26** (Shiraz, E) | First timer / first 4-colour level — the second gating boundary, on an EASY row | HUD target **0/16**. **4 colours** (yellow appears). **Timer visible counting down from 75s**. VIP 10%, hurried 5%. Spawn ≈ **1.24s**. Timeout-lose test: let the timer run out once and confirm the Lose screen. Zone changes to Shiraz (Persepolis landmark). |
| 7 | **L27** (Shiraz, M) | Medium inside the full band | Target 16, 4 colours, **60s timer**, VIP 12%, hurried 20%, spawn ≈ **1.06s**, max on screen 6. Must be observably different from L26 (E). |
| 8 | **L50** (Kerman, H — zone boss) | Zone boundary + spawn-floor check, on a HARD row | Target 16, 4 colours, **40s timer**, VIP 16%, hurried 40%, spawn **0.70s** (floor). Max on screen 8. LevelSelect shows Kerman landmark (Arg-e Bam) and the next zone (Hormozgan). |
| 9 | **L90** (Baluchestan, H — finale) | Finale — must exist, must be winnable, must feel final | Target 16, 4 colours, **35s timer**, VIP 18%, hurried 45%, spawn **0.70s**. Max on screen 8. LevelSelect shows the Baluchestan finale landmark (Lipar pink beach / Martian mountains). Win screen shows the finale state — the Next button must lead to LevelSelect or a completion state, NOT a broken/empty L91. |
| 10 | **Coin-math spot check (during L1 + L11 plays)** | Exact coin math — the previously invented-around area | After each win: balance increases by EXACTLY (boardings × 10) + (departures × 40) + (VIP boardings × 25) + win reward (50 + 10×level) + chest +100 if the level is a multiple of 5. No combo bonus line anywhere on the Win screen. Win screen's shown reward MUST equal the balance increase. Check both numbers every time. |
| 11 | **LevelSelect structure check** | 90 levels exist | 9 zones × 10 level buttons on the winding path, zone landmark cards present for all 9 zones, locked levels greyed with lock, current level violet, completed levels checked. Difficulty rims/badges per §B4. If any zone is missing or levels stop before 90, FAIL even if played levels pass. |

**Minimum play set:** checks 1–11. Additional levels (e.g. L2, L5, L30, L60, L80) are bonus evidence, not substitutes.

**DONE definition (Tech §5, corrected):** D1 table delivered in 3 confirmed parts; D2 90 levels exist; D3 band parameters exact (checks #1, #4, #6, #8, #9 match the table on colours, target, spawn, VIP, timer, hurried); D4 cycle visible (L3 vs L1/L2, L4 vs L3, L27 vs L26); D5 gating holds both ways (L1–10: zero VIP/timer/hurried, 2 colours; L11+: VIP + hurried; L26+: **tier timer 75/60/40/35** + 4th colour); D6 coin math exact (check #10 on L1 and L11; chest +100 every 5th level; no combo line); D7 no invented systems; D8 finale intact (L90 winnable, no broken L91); D9 nothing else broke (the 9 pages still work — one quick pass per page); D10 unverified list published (every level not played named as UNVERIFIED).

## B4. Corrected art checklist — supersedes Art §6 examples and §8 lines for L10/L90

Art's visual system (§1–§5, §7, §8 spec lines) is adopted unchanged — it is alignment-proof. Only its worked examples and two checklist lines assumed the CONTINUOUS alignment (finales Easy) and are corrected here for the RESET alignment (finales Hard). The finale treatment and the difficulty treatment stack (crown top-left, difficulty badge top-right, halo behind).

**Corrected lines:**
- **L10 (Tehran zone boss, Hard):** 70dp button + Yellow crown top-left + zone halo 40% + **double Ink rim + 2-flame pill badge (Hard)**. Gameplay: HUD `LVL 10` + **2 Ink flames** + vignette.
- **L90 (Baluchestan grand finale, Hard):** 80dp button + crown + «فینال» label + halo + **double Ink rim + 2-flame pill badge (Hard)**. Gameplay: HUD shows crown LEFT of `LVL 90` **and 2 flames RIGHT of it** + vignette.
- **L88 (Hard):** double rim + 2 flames on the pink Baluchestan background — unchanged from Art §6.
- **L89 (Easy):** plain button, no badge; HUD plain — unchanged.
- **L1 (Easy):** no rim change, no badge; HUD no flame — unchanged. **L3 (Medium):** single thick rim + 1 flame; HUD 1 flame — unchanged. **L4 (Hard):** double rim + 2 flames; HUD 2 flames + vignette — unchanged.
- **L8 locked (Hard):** grey face + padlock, but double rim + 2 flames stay visible — unchanged (locked buttons SHOW difficulty, Art §4b).
- **Completed L3:** coral check face AND thick rim + 1 flame remain — unchanged.

**Failure rule (Art §8, unchanged):** a wrong or missing difficulty signal is a DEFECT, not polish — wrong rim, missing badge, a flame on an Easy level, a Coral difficulty element, a completed button that lost its rim/badge, or a finale without crown/size = fail the QA gate. No Coral anywhere except completed faces. No stars for difficulty. No difficulty signal made from an image file (fallback if Pillowfort cannot draw vectors: Medium = 1 solid Ink dot, Hard = 2 solid Ink dots — reported as degradation, never silently substituted).

## B5. Canonical economy — the numbers that govern

**Model (Monetization §1, verified by the coordinator):** per won level = target×10 (passengers) + target×10 (departures, +40 per full bus) + (50 + 10×level) (win reward) + expected VIP bonus (12% × target × 15, from L11). Chest +100 every 5 levels (18 chests = 1,800). Daily ladder 1,900/week shown separately, NOT in the free total. Win reward does NOT depend on stars.

| | 50-level design | 90-level design | Change |
|---|---|---|---|
| Level earnings | 29,494 | 73,646 | +44,152 |
| Chest bonuses | 1,000 | 1,800 | +800 |
| **Free total** | **30,494** | **75,446** | **+44,952** |
| Collection cost (buses, GDD §7) | 11,200 | 11,200 | 0 |
| **Gap (cost − free)** | **−19,294** | **−64,246** | **−44,952** |

Week-1 (first 10 levels) unchanged: **2,850**. Green bus (200) affordable after **Level 1 alone** (220 coins) — also true in the 50-level design; it is not a product of the extension. Collection completes at **L27** in the base model. Win reward is the structural problem: 45,450 of 73,646 (62%), growing unboundedly (L90 win alone = 950).

**Rebalance package — RECOMMENDED, needs user approval (Monetization §5.3):**
1. Cap the win reward: 50 + 10×level to L25, flat **300** from L26 → free total 53,996.
2. New bus ladder (first two free, shape kept): **0 / 0 / 1,000 / 2,000 / 3,500 / 5,000 / 8,000 / 12,000 = 31,500** (green bus affordable after L5).
3. New sink: one zone-themed bus skin per zone at **1,500** each → 9 × 1,500 = 13,500; total sink **45,000**.
4. **Result:** gap **−8,996**; buses complete **L57**; all sinks complete **L77**. (Coordinator re-verified all four numbers independently — see §B7. Note: the `final_pkg.py` script Monetization cited was not on disk; the package was re-verified from the base model instead.)
5. No single option works alone (cap only: −42,796, collection still completes L27; prices only: −57,346; skins only: −50,746). Zone-completion bonus: NOT added (D10).
6. Strict FMR-style positive gap (+1,500) would need a ~55,500 sink — not recommended without an explicit user decision.

**Pillowfort note:** this build is web-only; Shop Toman prices are display-only. The economy's job here is correct in-game coin flow for the playtest and the locked numbers for any future Bazaar build. The §5 package (cap + ladder + skins) is the number set to carry forward — NOT the GDD's original 11,200 ladder — but only once the user approves it (Decision #1). Until then, the build uses the GDD numbers and the audit checks the GDD numbers.

## B6. Decisions needed from the user

1. **Rebalance package (Monetization §5.3):** approve the win-reward cap (flat 300 from L26 — a GDD §5 change), the new bus ladder (31,500), and the 9 zone skins at 1,500 (45,000 total sink)? Without approval, the build ships the GDD economy (gap −64,246, collection complete at L27).
2. **Gap target:** accept the residual −8,996 surplus (recommended), or demand a strict FMR-style positive gap (~55,500 sink — rainbow bus 20,000+ and/or skins ~2,650 each)?
3. **Zone skins as the new sink:** approve 9 zone-themed bus skins at 1,500, each unlockable for purchase only when its zone is completed?
4. **Art locks:** confirm the zone accent hexes (§B1 D8), the locked-Hard visibility rule (locked buttons show their difficulty — planning over mystery), and the vector fallback (1–2 Ink dots if Pillowfort cannot draw flame/crown shapes)?
5. **Builder open questions (Designer §7.2):** (a) what exactly counts as a wrong tap — fat-finger misclicks only, or also taps on a passenger whose bus is full/departing? (b) does a hurried passenger leaving cost a life? (Default per GDD-literal reading: NO — but if the build implements it as −1 life, Hard hurried rates must come down ~10pts and the table must be recomputed.) (c) maxOnScreen 6 → 8 (GDD §12 amendment — per-level parameter, not global). (d) hurried dwell time ~4s — confirm as tunable.
6. **Timer:** tier-varied 75/60/40/35 (recommended) or literal flat 60s everywhere? (Flat 60s softens Band C Hard P(lose) from ~8% to ~5%.)
7. **Cycle + boss finales:** confirm the reset alignment and Hard zone finales (L10/20/…/90) — the user ordered the E,E,M,H cycle; the reset + position-10 boss override is the coordinator's interpretation of it.

## B7. Audit appendix — coordinator verification log

**Recomputed independently by the coordinator (scripts in `~/workspace/zingplay/level-design-90/`):**
- `build_table.py` re-run: output **byte-identical** to the saved `table_output.txt`. 90 rows; tier counts E45 / M18 / H27; all 9 zone openers Easy; all 9 zone finales Hard; spawn formula `max(0.7, 1.6 − 0.02×level) × tier mult, floored at 0.7` confirmed from the table values (L1 Easy 1.82, L26 Easy 1.24, L90 Hard 0.70).
- Designer calibration re-run: all 9 band×tier rows match §2.5 exactly (Band C Hard E[wrong] 0.99, P(3★) 37%, P(win) 92%; all 90 levels pass timer-fairness; tightest margin L90 slow duration 30s vs 35s timer).
- Economy re-run (`economy_calc.py`): zone and band breakdowns match Monetization §2 exactly (73,646 / 1,800 / 75,446; 50-level 30,494; L51–90 +44,952; Week-1 2,850). Collection 11,200 re-added from GDD §7 prices.
- Rebalance package re-verified from the base model (the cited `final_pkg.py` was **not on disk** — see error note below): capped free total 53,996; sink 45,000; gap −8,996; buses complete L57; all sinks L77; green bus (1,000) affordable after L5 (cumulative 1,300); green bus (200) after L1 (220). All match Monetization §5.
- Tier-varied VIP mean across L11–90 recomputed from the table: **12.3%**, consistent with the GDD's "~12%" — the tier rates do not break the GDD's VIP assumption.
- Designer's economy identity check: 62,513 (passenger-only) + 13,000 (departures) − 67 (VIP-rate difference) = 75,446 (canonical). Fully reconciled.

**Errors found in the senior files and corrected in this synthesis:**
1. Coordinator's brief stated "collection cost 15,750" — wrong; it is Fix My Room's number. Monetization caught it (§0.1); correct Bus Rush collection is **11,200**. The 15,750 figure appears in this document only as this correction.
2. Designer §7.3 cites "collection total 15,750" and a "2,075-coin collection gap" — both Fix My Room numbers. Correct: **11,200** and **−19,294** (50-level). Directional conclusion stands.
3. Tech §0/§1.2/§2/§3/§6 cycle positions and spawn values assumed the CONTINUOUS alignment and (level−1) spawn formula — corrected to RESET + the Designer's formula in §B1 D1/D4 and §B3. Tech §6.2 is moot under reset.
4. Tech §1.4 guard clause 2 ("timer ALWAYS 60 seconds") and §2.3/§3/D5 flat-60s statements — corrected to tier-varied 75/60/40/35 (§B1 D3, §B2, §B3).
5. Art §6 worked examples and §8 checklist lines for L10/L90 assumed finales are Easy — corrected to Hard finales (§B4). Art's system itself needed no change.
6. Monetization's handoff cited `final_pkg.py` in the folder — the file was **not on disk** at assembly time (folder contains `economy_calc.py` and `build_table.py` only). The package numbers were re-verified independently by the coordinator from the base model and all match; the missing script is a filing gap, not a number gap.
7. Monetization §3 sensitivity ("if the designer raises targets per tier, +1,280") is NOT applicable — the Designer kept targets fixed (GDD §5). It is recorded as a hypothetical only.

**Open questions carried forward (not decided in this document):** Designer §7.2 (wrong-tap trigger; hurried leaving = life?; maxOnScreen 6→8; hurried dwell ~4s); Art §11 items 2–4 (hexes, vector fallback, locked-Hard visibility — now Decisions #4); Tech §6 items (resolved: D1/D2/D4 above); the +40 departure ambiguity (resolved: both apply — §B1 D5).

**Files:** this document (`~/workspace/zingplay/bus-rush-level-design-90.md`) · senior analyses + scripts in `~/workspace/zingplay/level-design-90/` (`senior-designer.md`, `senior-tech.md`, `senior-monetization.md`, `senior-art.md`, `build_table.py`, `economy_calc.py`, `table_output.txt`) · sources: GDD v1.1, UI-PACK.md, Pillowfort playbook.

---

