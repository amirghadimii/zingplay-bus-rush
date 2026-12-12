# Collection gameplay perks (2026-12-11)

User-approved: «همین‌طور اجرا کن: هر خرید یه مزیت گیم‌پلی داشته باشه».
Before this, bus/city skins were cosmetic only and the equipped driver
was visible nowhere. Now every collection purchase does something in
gameplay, and the driver is visible in HUD, Home and Win.

Implementation: `src/perks.ts` (single source: driver perk table, skin
rarity bonus, city bonus, additive stacking, discounted prices),
wiring in `src/main.ts`, presentation in `src/ui.ts` +
`src/ui-system.css`, stall threshold in `src/stationScene.ts`.
Save format unchanged (old save verified loading; Kian temporary
charges are never persisted).

## Perk table (final numbers)

Drivers (price → perk):
- علی Ali / سارا Sara (0): no perk — starter baseline, stated on card.
- رضا Reza (2,000): booster + lose-recovery prices −10%.
- مریم Maryam (5,000): +5% coins every level.
- امیر Amir (10,000): green-bay prices −15%.
- نگار Negar (15,000): stall auto-recovery 10s → 7s.
- حسین Hossein (20,000): +10% coins.
- زهرا Zahra (25,000): first green bay each level exactly half price.
- کیان Kian (30,000): +1 TEMPORARY charge to each unlocked booster at
  level start (consumed first, expires at next launch, never saved —
  restarting cannot farm permanent charges). Each-booster chosen over
  a wildcard: display is the existing badge count (+ gold ring when a
  temporary charge is included), no new UI concept to learn.
- آیدا Aida (40,000): +15% coins and booster/recovery −10%.

Bus skins: coin bonus by rarity — common 0%, rare +2%, epic +5%,
legendary +10%.
City skins (10,000 each): +10% coins while playing in that city with
its skin equipped, plus the festive scene as before.

Stacking: coin bonuses add (driver + skin + city, max +35% late
game), paid once at win on total base earnings (passengers + VIP +
full-bus + win reward + milestone chest), each source rounded
independently and shown as its own win-breakdown row
(«پاداش راننده/اسکین/اسکین شهر»). No bonus on a lost level.
Price discounts: percentage discounts round to nearest 10 with the
original floors preserved (booster 50, green bay 30); Zahra's half is
exact. One driver equipped ⇒ discounts never stack. Ad alternative
unchanged. Every price display reflects the discount: booster
sub-label, booster/green-bay buy dialogs (with driver-discount note),
lose-recovery label + note.

Driver visibility: portrait chip beside the HUD level text (72 design
px in the 132 bar, coin-bonus badge, city +10% tag on the level text;
HUD level text shortened to «۵۹ · هرمزگان» so nothing ellipsises),
Home driver pill (portrait + name + perk short label, opens
collection), Win hero medallion + equipped-skin preview bus.
Collection cards: gold perk pill on every bus/driver/city card,
plain Persian + EN, caption floor 33.

## Economy re-model (perks included)

Base income 152,730/90 levels; sinks 481,500 (skins 244,500 +
drivers 147,000 + cities 90,000); base gap 328,770. Impossible
ceiling (max +35% from level 1) income ≈206,186 ⇒ gap still
275,314. Realistic profile (same failure/usage assumptions as
qa/economy-option-c; cheapest-sink buying, best coin driver/skin
equipped, city skin for current zone): usage spend 25,101 (16.4% of
base income), perk bonus earned 15,393, collection spend 139,500
(17/26 sinks), balance checkpoints L10/L30/L59/L90 =
1,708/1,060/5,898/3,523 — still tight, need engine survives.
With double-win video on Hard/SuperHard: bonus 22,209, 20/26 sinks,
final 9,445. Heavy + collection + perks: spend 68,585 (44.9%),
bonus 13,023, final 2,668. Perfect + collection + perks: bonus
18,618, 18/26 sinks, final 15,848. Full data in `qa-results.json`.

## QA gate

`qa.mjs` (Playwright, production build, SwiftShader) — **37/37 PASS**, tsc strict 0, build passes, 0 console/page/external errors (2 known headless `bus_depart.wav` aborts): exact
max-stack win (L10 base 497 + driver 75 + skin 50 + city 50 = 672
delta, rows exact), city bonus on/off by matching city, Reza/Amir/
Zahra discounted prices + exact charges (buy dialog, green ladder
×3 each), Negar threshold 7s vs Ali 10s (measured idle 6.92s vs
9.93s, ratio 0.70), Kian grant/consume-first/refill/no-farm,
collection perk lines ×3 tabs no overflow, HUD coverage with chip 14.96% @412 (gate ≤15%), 1080 spot, no-perk regression L8/L9/L10 rewards exact
406/349/497 with disagreement 0/0/0, old save + persistence.
Screenshots: home-aida, hud-L59-perks, win-max-stack,
buy-dialog-discount, collection-{buses,drivers,zones}-perks @412,
home/win @1080 — all viewed; HUD truncation and Home pill crowding
found in iteration 1 and fixed.

Deviations: HUD level text drops the word «مرحله/Level» (number ·
city · bonus) to fit the driver chip without ellipsis or coverage
blowout; Ali/Sara deliberately perkless (starter baseline).
Real-device fps/touch still outstanding, as before.
