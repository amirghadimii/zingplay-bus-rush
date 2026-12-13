# Art/Design Front — Daily Journey + Art Audit (2026-12-12)

## Daily redesign (implemented)
Before: stretched tall cards, tiny centred content, ~60% dead area,
hero = 2 floating sprites, today = yellow ring only
(shots/daily-before-412x915.png).
After: «7-day journey» — sunburst hero stage with big coin pile +
streak dots 1-7, compact fixed-height tiles (never stretched), day
pill + big coin art (pile art from 300+) + huge amount + state caption,
claimed = green wash, future dimmed/desaturated, TODAY = full yellow
tile scale 1.06 + glow + coral «امروز» ribbon, day 7 = coral climax
with big gift. Amounts unchanged 100/150/200/250/300/400/500+300.
Scope: renderDailyModal (ui.ts) + daily classes (ui-system.css) only.

## Art audit — other screens, ranked redesign proposals (not implemented)
1. Home P1: title/ribbon/queue compete; make bus hero + Play one
   focal stack, meta rail smaller, slogan one line under Play.
2. Shop P1: coin packs need podium hierarchy (mid pack elevated,
   «به‌صرفه‌ترین» ribbon), price pill yellow, art scaled by pack size
   like daily tiles.
3. Collection P2: rarity frame colour on card edge (not badge on bus),
   equipped = yellow glow like daily today, locked = silhouette art.
4. Win P2: trophy/bus/coins hero already strong; golden ticket rows
   need coin art per row + total on yellow band (contrast), confetti
   behind text.
5. Map P2: city cards as postcards (landmark art full-bleed, name
   band bottom), flame only super-hard, path dots like daily streak.
6. Splash P3: bottom third dead — road + bus drive-in lower, progress
   bar as road with bus on it.
Common system: yellow = today/claim/equipped, coral = climax/offer,
green = done, indigo = future. Reuse daily tile anatomy everywhere.
