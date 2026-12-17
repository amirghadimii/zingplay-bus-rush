# HUD design-audit fix pass QA (2026-12-11)

Gate: `node qa/ui-hud-audit-fix/qa.mjs` (headless Chromium, production
build; exit 0) + `reshoot.mjs` (Home/Map L8-seed re-shoot + head-gap
patch). Before shots in `before/` (copied from ui-r1r2/ui-r3); after
shots + `qa-results.json` here. Implements every P0/P1/P2 finding in
`qa/ui-design-audit-r1r2.md` touching HUD + shared components.

## Per-finding verdicts (design px @1080×1920)

P0 system
1. **Token discipline — FIXED.** All spacing/padding/gap/offset/radius/
   font-size in HUD + components snap to tokens (spacing 6/12/18/24/36/
   48/72/96, radius 24/36/48/full, type 84/60/54/48/42/36/33). New
   documented tokens: `--sr-edge` 14, `--sr-edge-sm` 8, `--sr-ring` 8,
   `--sr-gloss`, `--sr-drop`, `--sr-badge-overhang` 10 (audit value),
   HUD geometry tokens (top-h 132, head-sign-h 156, booster 304×240,
   slab-h 168, icon bus 128 / crown 96, badge 66, lock 72).
2. **Margin system — FIXED.** Dock math 3×304 + 2×36 gap + 2×48 margin
   = 1080 exactly (gap 36 kept per audit keep-list; gives effective
   margin = 48 token, vs audit's 304/24 sketch which leaves 60).
   Measured margins 48/48, gaps 36/36, bottom 60.
3. **Icon optical sizing — FIXED.** Crown 119.5×96, arrange bus
   129.4×128, jumble bus 131.5×128 (was all 118 tall). Screenshot-
   judged: equal perceived weight, crown no longer dwarfs buses.
4. **Icon→label gap — FIXED.** ≥12 by construction: measured 12.9
   with sub-label, 31.9 bus / 63.9 crown without sub.
5. **Badge/lock anchoring — FIXED.** Badge centre exactly on slab top
   edge (offset 0), overhang 10, identical on all three; lock 54.6×72
   corner accent, centre offset −0.1, mirrored overhang.
6. **Caption floor — FIXED.** Booster sub 33 design = 12.6 CSS px
   @412 (was 30/11.4); smallest HUD text = 33 design.
7. **Safe-bottom — VERIFIED.** 60 design px measured dock bottom.

P1 HUD
8. **Type hierarchy — FIXED.** Head title 54, counter 48, suffix 36,
   level 42, booster label 42, coin 42 (measured exact).
9. **Top bar — FIXED.** Fixed three-zone grid (144 | 1fr | auto),
   gap 24 both sides; level text centred in middle zone (centre 460
   design); slab elements shifted up edge/2 → optical centrelines all
   at 102 design (pause/level/coin measured identical).
10. **Head sign — FIXED.** Fit-content 622×156 (L8 red; 611 L59 blue),
    padding 36/36 measured, bus→text gap exactly 24, bus 212.6×168
    overflowing top by 30.
11. **Bubble mass — FIXED.** Max-width 620 measured, padding 18/36,
    radius 48, no outline ring, speech tail (centre tutorial;
    inline-start toward VIP booster on VIP prompt, class
    `sr-bubble--tail-vip`). Tutorial bubble 620×133, VIP prompt
    620×229 incl. cancel pill.

P2 components
12. **Padding-driven buttons — FIXED.** Side padding 48 measured on
    hero/standard/secondary/modal-CTA; min-widths 480/288/240,
    min-heights 192/156/144; modal CTA font 54 (`.sr-btn--modal-cta`).
13. **Progress/card/modal — FIXED.** Progress h36 full radius; card
    padding 36, title→body 18, body→bar 24 (`.sr-card-title/body`);
    modal 984 wide radius 48, header padding 36, close X 96×96
    radius 36 font 48, body padding 36 gap 24.
14. **Shadow language — FIXED.** Interactive hard edge 14
    (`--sr-edge`), small discs/badges/tags edge 8 (`--sr-edge-sm`),
    containers soft only (card/modal/journey/progress/city), state
    ring 8 (`--sr-ring`, armed booster + current node). No ad-hoc
    exceptions in HUD/components; remaining literals are shadow
    blur/offset + text-shadow extrusion values only.

Also: booster text block centred in slab lower zone (sub `:empty`
collapses — no 52px dead space; label bottom→slab bottom 31.9 no-sub,
block balanced with icon gap); VIP label in Baloo 2 at 42, optical
match to Persian labels (screenshot-judged).

## Measurements

| Element | Design px | @412×915 |
|---|---|---|
| Dock margins / gaps / bottom | 48/48, 36/36, 60 | — |
| Booster container / slab | 304×240 / 304×168 | 116×92 / 116×64 |
| Icons crown / buses | 119.5×96 / ~130×128 | 46×37 / 50×49 |
| Icon→label gap (sub / no-sub) | 12.9 / 31.9 bus, 63.9 crown | — |
| Badge / lock | 66 disc, centre on slab top, overhang 10 / 54.6×72 | 25 / 21×27 |
| Head sign / bus overflow | 622×156 / 30 | 237×60 |
| Bubble max-width | 620 | 236 |
| **HUD coverage** | 18.3% @1080×1920 | **14.61–14.68% @412×915** |

Coverage up from 12.87% (R3) due to dock 304×240 (was 276×216) +
fit-content head sign; still inside the 12–15% band. 1080 figure is
the known width-scaled-canvas effect (bbox sum incl. transparent
overflow zones).

## Regression (all pass)

L1/L2/L3 exact 20/20 +460, 24/24 +550, 28/28 +640. L8/L9/L10
44/44 +1,010, 36/36 +860, 48/48 +1,210; disagreements **0/0/0**,
flickers 0 (1,042/881/1,087 samples), camera 37/54/1. Induced stall
L11 fired 9.65 sim-s, banner exact, head red→purple. Locked Jumble
tap → toast «باز شدن در مرحله ۱۳», no dispatch; zero-charge Arrange
shows «۶۰ سکه» + green +. Persistence 14,730 coins + cleared 1–10
across reload. Home/Map re-shots (L8 seed): Play 984×216 margin 48,
rail 984 margin 48, no h-overflow — sizes unchanged from R3.
`tsc --noEmit` 0 errors, build passes, console/page/external errors
0 (2 local `bus_depart.wav` ERR_ABORTED, known headless quirk).

## Deviations / notes

- Dock gap 36 (not audit sketch 24): 304/36 is the exact-fit math
  giving effective margin 48; audit keep-list also said gap 36 reads
  well.
- Labels with sub-label sit 19 design px higher than no-sub labels
  (block centred per audit); alignment across dock trades against
  dead-space removal, as the audit directed.
- Unlock announcement toast is full margin width (toast system, not
  the bubble); capped by margin token, 2 lines.
- Real-device/touch QA still outstanding (headless SwiftShader).

## Next step

R4 — modals/meta screens (Shop/Collection/Daily/Win/settings) on the
fixed system. Not started.
