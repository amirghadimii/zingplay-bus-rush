# Bus skins redesign — QA evidence (2026-12-11)

User order: «اسکین‌های اتوبوس باید خیلی جذاب باشه تا بخوان بخرنش».
Spec: `master-prompt.md`. Harness: `qa.mjs` (+ `reshoot.mjs` for
in-game variety shots), raw data `qa-results.json`, log `qa-run.log`.
**30/30 checks PASS**, tsc strict 0, build passes, 0 console/page/
external errors. All screenshots viewed personally; ornament sizing
iterated once (prism/dome too large on small buses → scaled by vehicle
width, holo pattern saturated).

## What changed

- **11 skins** (was 8), rarity tiers معمولی/نادر/حماسی/افسانه‌ای:
  classic 0 · sunny 0 · turquoise میناکاری اصفهان 1,000 · coral آتشین
  2,500 · caspian یخی بلوری 5,000 · desert طلای کویر 9,000 · royal
  مخمل سلطنتی 16,000 · neon نئون شب 26,000 · galaxy کهکشانی 40,000 ·
  crown تاج سلطنتی 60,000 · holo هولوگرافیک 85,000.
  Paid sink **244,500** (was 170,000); collection total 481,500;
  gap vs booster-free income 152,730 = **328,770** (was 254,270).
  Early hook 1,000 affordable in Tehran; legendary 85,000 = 56% of
  total income (pack driver). Old ids kept; caspian/coral/royal
  rethemed, owned/equipped saves keep working (verified).
- **In game (procedural, no external assets):** canvas roof-pattern
  panel framed by a thick gameplay-body-colour border (cached per
  skin × colour), trim colour/emissive, glass tint, rim finish, body
  roughness/metalness + pearl emissive, rear-roof ornament (flower,
  dome, flames, ice shards, gold dome, finial, neon light bar,
  star+ring, crown, prism — scaled by vehicle width), underglow
  (neon/galaxy/crown/holo), epic/legendary sparkle trickle +
  departure burst, holo trim hue cycle. Covered/dark/carrier buses
  get no decor (hidden colour stays hidden — visible in L90 shot).
- **Collection:** generated glossy preview sprite per skin
  (`public/assets/ui/skin-*.png`, 11 files ~0.85 MB, provenance in
  sprites README), rarity frame + badge, tagline, locked = full
  colour + gold padlock + price. **Home hero = equipped skin.**
- **Bug fixed en route:** `step()` dt now lower-clamped — THREE.Timer
  can yield a negative first-frame delta (rAF timestamp origin),
  which poisoned `elapsed` and every derived timer (found via the
  sparkle trickle never firing in headless QA).

## QA verdicts

- Collection 412 + 1080: 11 cards, 11 rarity badges, previews loaded,
  7 padlocks (seed owned 4), smallest text 33 design px, no h-overflow.
- Buy minakari exact −1,000 + equip; equip owned free; insufficient
  holo no charge + toast; persistence after reload; old save (crown
  equipped, royal owned, 7,777 coins) loads intact, crown shows
  equipped, home hero = skin-crown.
- In game: L59 holo dense (8 colours present), L90 holo **all 9
  colours present and identifiable** (frame + sides + arrow),
  L8 desert epic, L26 crown, L34 neon (reshoot), home holo hero.
- Particles: trickle active, max sampled 12 (cap 220); reduced-motion
  legendary card/badge animations off.
- Regression L8/L9/L10 with holo equipped: won, rewards exact under
  new rates (406/349/497), disagreement 0/0/0.

## Screenshots

collection-buses-{412,1080}, collection-buses-bottom-{412,1080},
ingame-L59-holo-{412,1080}, ingame-L90-holo-412, ingame-L8-desert-412,
ingame-L26-crown-412, ingame-L34-neon-412, home-holo-412,
home-crown-412, sprites-contact.jpg.

## Notes / deviations

- Preview sprite body colour is fixed per skin (livery identity); in
  game the body takes the gameplay colour by design.
- Drivers/city skins untouched; beside the new bus skins the driver
  portraits and city dioramas now read plainer — recommendation:
  same rarity-frame treatment for drivers in a follow-up, city skins
  already have diorama art.
- Real-device fps/touch still unverified (SwiftShader headless).
