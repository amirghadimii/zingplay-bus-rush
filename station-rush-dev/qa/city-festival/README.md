# City Festival Skins — QA (2026-12-12)

User order: «جشن شهر واقعی بساز» + skins per each city's customs, symbol,
culture and clothing. Spec: `master-prompt.md`. Harness: `qa.mjs`
(39/39 PASS, `qa-results.json`, log `qa-run.log`).

## What changed
- `src/landmarks.ts`: `CITY_FESTIVALS` data + festival layer replacing the
  old 7-lantern skin delta. Golden-hour sun disc/halo, two bunting rows +
  lanterns + festival poles, patterned carpet strip, two market stalls
  with local goods, illuminated-landmark extras, falling petals/snow/
  rain/gold-dust (instanced, frozen under reduced motion).
- `src/stationScene.ts`: golden-hour sky/fog/sun/ground tint, passenger
  cap/headband/scarf accent in city colours, win fireworks in city
  colours, `getFestivalDebug()` counts.
- `src/ui.ts` / `src/main.ts` / `src/ui-system.css`: win confetti in city
  colours, golden HUD city sign, collection previews = new festival
  sprites (`public/assets/ui/city-*-festival.png`, composited by
  `make-festival-sprites.py`, palette-quantized ~70 KB each).
- Prices/perks/economy unchanged (+10% coins, 10,000). Base scene
  unchanged with skin off. Bus roofs untouched.

## Per city
- Tehran: چنار green/gold/red bunting, plane trees, Azadi/Milad light
  strings, samovar + sweets stalls, red medallion carpet, green caps.
- Isfahan: minakari turquoise, lit Si-o-se-pol arches + river reflections,
  gaz + qalamzani copper stalls, turquoise headbands.
- Shiraz: بهارنارنج pink blossom trees + falling petals, Hafez candle
  glow, rose/faloodeh stalls, pink scarves.
- Tabriz: carpet red/navy, bazaar arch glow, El Gölü shore lights,
  qorabiyeh/ajil stalls, Sahand snow, navy caps.
- Kerman: pateh red/cream/green, floodlit Arg-e Bam, pistachio/cumin
  stalls, red scarves.
- Hormozgan: Bandari multicolour, lenj flags, دهل drums, red-soil
  mounds, fish/spice stalls, red headbands.
- Gilan: Qasemabadi stripes, Masuleh lit windows, umbrellas, rain
  sparkle, tea/rice stalls, red scarves.
- Mazandaran: citrus garlands, Damavand snow glow, orange/rice stalls,
  white blossom fall, orange caps.
- Baluchestan: needlework colours, gelim zigzag carpet, extra palms,
  Makran sea sparkle, date/textile stalls, red headbands.

## Measured
- Before/after all 9 cities @412: `off-*.png` / `on-*.png`,
  `contact-sheet.jpg` — viewed personally, delta unmistakable, landmark
  recognisable, bus/queue colours readable, HUD clear.
- Festival adds +27..+36 landmark meshes, +9.6k..+13.5k triangles/city.
- Win Tehran L8 + Isfahan L14: confetti 148 (cap 151), fireworks
  particles 90, city bonus row exact (Tehran +41, total 447).
- Collection previews: 9/9 festival sprites.
- Framing sweep worst minY −0.704 (clear of booster bar).
- Regression L8/L9/L10 exact 406/349/497, disagreement 0/0/0.
- tsc strict 0, build passes, 0 console/page/external errors.
- Real-device fps/touch still outstanding (SwiftShader only).
