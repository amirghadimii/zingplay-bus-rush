# Splash v2 — professional smooth upgrade (2026-12-12)

User: «Splashscreen خیلی غیر حرفه ای عه روون نیست».

## Root causes found (master-prompt.md)
1. Native launch image hidden only at END of bootstrap — static image
   covered the animated splash for almost the whole boot.
2. Progress animated layout props (`width`/`left`) in 240ms jumps between
   sparse milestones.
3. StationScene/GameUI construction blocked main thread with no yields;
   WebGL rendered Home behind the splash, stealing GPU from choreography.
4. Hero drop-shadow filter repaint; raw-px clouds; no title entrance;
   plain fade exit.

## Changes
- `src/main.ts`: native handoff at bootstrap start; frame yields before
  StationScene/GameUI/loadLevel; render loop skips WebGL step/render while
  splash covers screen (one reveal frame before exit).
- `src/splash.ts`: rAF progress engine — eased monotonic approach to real
  milestones + gentle creep (cap 96), transform-only via `--p`; exit
  sequence bus-drive-off → curtain lift; min brand 1400ms; reduced-motion
  calm fade; frame-delta QA hook.
- `index.html`: choreographed CSS sequence (transform/opacity only,
  will-change): stars twinkle, eyebrow rise, title words spring-pop
  staggered + shine sweep, bus drive-in overshoot + suspension settle,
  exhaust puffs, passenger blobs hop in, road dashes scroll, slogan/bar
  rise; fill scaleX + shine, minibus translateX riding bar; content
  distributed to bottom (slogan margin-top auto, skyline clearance) so
  tall phones have no empty band; fonts + hero preloaded.

## QA (qa.mjs, qa-results.json) 14/14 PASS
- Sequence frames seq-0/400/800/1200/1800ms + exit-412 + contact-sheet
  viewed personally: slogan/bar rise and curtain-lift exit obvious;
  bus drive-in mid-flight not captured (SwiftShader screenshot capture
  takes seconds; frozen-animation-time frames still landed settled for
  the hero) — motion smoothness itself is device-provable only.
- Progress monotonic 0.12→1.0, reaches 100 before removal.
- Viewports 360×640 / 360×880 / tablet 768×1024: bar+title inside,
  bar anchored above skyline (bottom 530/781/848).
- L8 exact +406, disagreement 0, 0 console/page/external errors,
  tsc 0, web build passes.
- Frame deltas in harness are NOT representative: screenshot capture
  blocks the renderer for seconds under SwiftShader (p50 2.85s artifact).
  Real 60fps check = user's phone.
