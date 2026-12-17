# R1+R2 QA — design tokens/components + HUD rebuild

Harness: `qa.mjs` (headless Chromium, production build via vite preview).
Evidence: `qa-results.json` + PNGs in this folder.

## What was implemented

- **Production sprites** in `public/assets/ui/` (30 PNGs, ~1.3 MB total,
  provenance in that folder's README): R0 v2 rendered-object sprites
  resized to ≤2× display size and palette-quantised; missing head-bus
  colours (yellow/orange/cyan/lime) hue-derived from the green bus with
  windows/tyres preserved. No text baked into any sprite.
- **Fonts bundled locally**: Vazirmatn ExtraBold/Black (declared Persian
  fallback; YekanBakh licensing still open) + Baloo 2 ExtraBold.
- **Design system** `src/ui-system.css`: colour/type/spacing tokens,
  slab primitive (bevelled saturated surfaces, soft shadow + gloss, no
  black outlines), buttons (hero/standard/secondary/icon + pressed/
  disabled), pills, badges, card, modal shell, toast, progress.
- **Scale system**: `--u = min(100vw/1080, 100dvh/1920)`; every size is
  design px × `--u`. 1 design px = 1 CSS px at 1080×1920, 0.3815 CSS px
  at 412×915.
- **HUD rebuild** (`src/ui.ts`): pause slab, floating level/city text,
  coin pill with coin sprite, head-colour sign (exact frozen bus colour
  + rendered bus sprite + «نوبت رنگ …» + counter), tutorial/VIP speech
  bubble, three booster slabs with rendered icons overflowing the top
  edge, charge badges, zero-charge price sublabel, locked = full colour
  + gold padlock + «از مرحله ۱۳», armed ring state, slab toasts/recovery
  banner (leading emoji stripped; one message slot, so toast and
  recovery banner can never overlap), +۱۰ glossy popup disc, flying-coin
  sprite. All nine head-bus sprites are preloaded, and the bus image is
  hidden while a colour change loads, so the sign never shows the
  previous colour's bus. All dynamic values still read the ONE `HudSnapshot`;
  `.pill-target` / `.head-color-hud-pill` spans hold exactly
  `counterText` / `headLabelText` (Phase 1 QA contract preserved).
  Snapshot counter/coins text no longer carries emoji (icons are
  sprites now). No gameplay/camera/table/economy changes.

## Size measurements (bounding-box sum of persistent HUD)

| Element | Design px | @412×915 CSS px |
|---|---|---|
| Pause visual / touch | 132×132 / 144×144 | 50×50 / 55×55 |
| Coin pill | 294×108 | 112×41 |
| Head sign | 528–539×156 | 201–205×60 |
| Booster touch container | 276×216 | 105×82 |
| Booster slab | 276×150 | 105×57 |
| Booster icon | 147×118, overflow above slab 66 (56% of icon) | 56×45 |
| Charge badge | 66×66 | 25×25 |
| **HUD coverage** | **16.1–16.4% @1080×1920** | **12.9–13.1% @412×915** |

Coverage = sum of element bounding boxes (pause + level text + coin
pill + head sign + 3 booster containers) / viewport area. At phone
aspect this meets the ~12–15% target (reference ~12%); at the exact
1080×1920 canvas the same width-scaled UI occupies more of the shorter
frame, and the sum counts transparent overflow zones and floating-text
boxes, so visual mass is lower than the number. Mock head sign was
~660×265 and booster bbox ~310×370; shipped sizes are 528×156 and
276×216 per the user's size fix.

Fonts @412 wide: level/head title 18.3px, coin 17.2, counter 16.0,
booster label 16.0, badge 13.7, counter suffix 12.6, smallest text =
booster sublabel 11.4px (30 design px caption token).

Booster bar top @412 = 816.6px (lot bottom clearance from layout
compression preserved); head sign bottom @412 = 132.7px, clear of bays.

## Regression (all from qa-results.json)

- L8/L9/L10 won exact (44/44, 36/36, 48/48), coins +1,010/+860/+1,210;
  per-step sampling 1,042/881/1,087 samples: counter, label and sprite
  disagreements **0/0/0**, flickers 0, camera `37/54/1` throughout.
- L1/L2/L3 won exact, coins +460/+550/+640, disagreements 0.
- Induced stall L11: recovery fired at 9.70 sim-seconds in the final run
  (the recovery clock uses max(sim dt, wall dt), so the sim-step count
  varies slightly with harness speed), banner
  «بازیابی خودکار: گروه مسدودشده رد شد — نوبت رنگ بنفش!», head red→purple.
- Locked jumble tap at L8: toast «باز شدن در مرحله ۱۳», no dispatch,
  screen stays playing. Zero-charge arrange shows «۶۰ سکه» + green +.
- Persistence: coins 14,730 before/after reload, cleared [1..10] kept.
- tsc strict 0 errors, build passes, 0 console/page errors and
  0 external requests. Two local `bus_depart.wav` media requests were
  aborted by the browser during harness context teardown/reload
  (`ERR_ABORTED`); the file exists in `public/assets/audio/` and no
  console/page error resulted.

## Screenshots

`hud-L1/L8/L59-1080.png`, `hud-L1/L8/L59-412.png`,
`hud-L8-locked-412.png`, `hud-L8-locked-toast-412.png`,
`components-1080.png`, `components-412.png`, `recovery-banner-412.png`
(post-skip state; banner text captured in results before dismissal).

## Deviations / notes

- Difficulty flames omitted from persistent HUD (map keeps them);
  finale crown/final text retained in level text.
- Charge badge is red (mock) rather than spec-green; green reserved
  for the zero-charge + badge.
- Booster container is 276×216, not spec 264×264 — wider/shorter slab
  matching reference proportions and the coverage target; touch target
  still far above the 144 design-px floor.
- Play via `tapMatchingBus()`+`sim()` headless; real-device touch QA
  still outstanding. Home/Map (R3) and modals/meta (R4) still on the
  legacy visual system by design.
