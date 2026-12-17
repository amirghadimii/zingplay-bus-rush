# Senior design audit — R1+R2 UI system + HUD (2026-12-11)

Auditor: noor (parent agent), at user order: «خودت ممیزی بگیر فاصله‌ها
سایزها فاصله آیکون با تکست سایزشان همه و همه فرض کن یک طراح سینیوری».
Method: viewed hud-L8-412, hud-L59-412, components-412 screenshots;
read src/ui-system.css tokens + HUD rules. Design px @1080×1920;
phone px @412×915 = design × 0.3815.

## Verdict

Direction and rendering class are right. Size system exists but is not
yet disciplined: components bypass tokens with magic numbers, icon
optical sizes are not normalised, HUD type hierarchy is flat
(everything 42–48), screen margins are inconsistent between top bar
and dock, and several gaps (icon→label, icon→text in head sign) are
accidental rather than designed. All fixable in the system layer;
none requires rethinking UX.

## Findings

### 1. Token discipline (systemic)
- Spacing scale 12/18/24/36/48/72/96 exists, but components use
  off-token values everywhere: head-sign gap 20, padding 42/30;
  coin pill padding 28/16; bubble padding 22/42; slab padding-bottom
  14; badge offsets 40/−6; lock offsets 2/−4. Either snap to the
  scale or deliberately extend it — no magic numbers.
- Radius near-duplicates: sign 48, slab 48, bubble 44. Consolidate
  radius scale: 24 / 36 / 48 / full.
- Type scale has near-duplicate steps (48/45/42 and 36/30) →
  hierarchy mush. Consolidate roles: 84 display / 60 title /
  54 hero-btn / 48 section / 42 body-lg+label / 36 body / 33 caption
  floor. Caption 30 = 11.4px on phone: below readable floor; raise
  caption token to 33 and never set functional text below it.

### 2. HUD type hierarchy is flat
Level text 48, head title 48, counter 42, booster label 42, coin ~45.
Everything shouts at the same size; the head sign must dominate.
Fix: head title 54, counter 48 (counter is the tracked number, must
be ≥ title weight), level text 42, booster label 42, coin 42,
suffix 33→36.

### 3. Top bar alignment
Bar height 132, gap 24, margin 48. Pause visual 132, coin pill 108,
level text ~57 line box. align-items:center gives a mathematical
centreline, but the pause slab's 14px hard edge extends below, so
optically the three elements sit on three different lines. Horizontal
gaps read uneven (pause→text vs text→coin) because the text flexes.
Fix: fixed three-zone grid (pause | centred level text | coin),
optical centre compensation for slab edge (−7 design px), equal
designed gaps.

### 4. Head sign internal spacing
min-width 528 + gap 20 + padding 42/30: when content is narrower
than 528, dead space lands between bus and text — icon→text gap is
accidental and varies by colour-word length. Bus 168 wide in a
156-tall sign barely overflows (margin-block −20); reference objects
overflow clearly. Fix: fit-content width (no min-width), padding
36/36, gap 24 (on-scale), bus ~204 wide overflowing top by ~32,
text block optically centred against bus mass.

### 5. Tutorial bubble mass
max-width 756 (70% of screen), padding 22/42, font 36, radius 44,
plus a yellow outline ring (outline-system creep). It covers the
queue and reads heavier than the head sign. Fix: max-width ~620,
padding 18/36, no outline ring, compact speech-bubble tail toward
the relevant booster; transient element must never outweigh the
head sign.

### 6. Booster dock geometry
- Dock width math: 3×276 + 2×36 gaps = 900; margins 48×2 → 84 slack,
  centred → effective side margin 90 design px vs top bar 48.
  Screen margins inconsistent. Fix: slab width 304, gap 24
  (3×304+48+96 = 1056, slack 24) or margin token change — one
  margin system everywhere.
- Icon height fixed 118 for all: crown (wide, dense) visually
  dwarfs the buses (narrow). Optical-size normalisation by visual
  mass: crown ~96 tall, buses ~128 tall, same perceived weight.
- Icon→label gap ≈ 0: icon bottom 118, label block top ≈116.
  Designed gap ≥12 required; raise overflow or shrink icons.
- Reserved sub-label height 38 + padding-bottom 14 = 52 dead space
  under the label when sub is empty → bottom-heavy slab. Centre the
  text block in the slab's lower zone; reserve sub space only when
  shown, or balance top/bottom padding optically.
- Badge anchor top 40 / end −6 floats relative to slab corner
  (slab top at 66): badge-to-icon distance varies with icon width.
  Anchor to slab corner: top 33 (slab top − badge/2), end −10,
  identical on all three.
- Lock 102 tall vs icon 118: lock nearly icon-sized, swallows the
  bus. Reference locks are corner accents: ~72 tall.
- safe-bottom 42 design = 16 phone px: too tight for gesture-bar
  phones. Raise to 60 design or env(safe-area-inset-bottom)+36.
- Booster sub 30 design = 11.4 phone px: too small (see caption
  floor). VIP Latin label vs Persian labels: optical size mismatch;
  set VIP at same cap-height as Persian labels.

### 7. Buttons (component gallery)
- Fixed-width classes → uneven text side-padding (بازی hero text
  floats, نقشه سفر text nearly touches edges). Buttons must be
  padding-driven: min side padding 48 (space-5), min-width per
  class, height per class.
- Full-width modal CTA (ادامه) text reads small for its height:
  modal CTA = hero text 54.
- Two hero colours compete in gallery (yellow بازی, green دریافت
  جایزه): one dominant action per screen — green is success/claim
  only, never a second hero beside yellow.

### 8. Card / modal / progress
- Progress bar too thin for the chunky system; height ~30–36,
  full radius, inset track shadow.
- Card internal rhythm (title→body→bar gaps, top vs bottom padding)
  uneven; snap to spacing scale (24/18/24, padding 36).
- Modal close X nearly fills header height; margins tighter than
  header padding token. X = 96 design px, header padding 36,
  optical centre with title baseline.
- Two shadow languages (hard toy edge on slabs, soft shadow on
  card/modal): formalise — interactive = hard edge 14, containers =
  soft shadow, state ring 8 — and apply without exception (bubble
  outline ring and armed ring must follow the same rule).

### 9. What is already right (keep)
- Single scale rule --u; HUD coverage 12.9–13.1% at phone size.
- Vertical rhythm top bar → sign → bubble: 24/24 gaps on-scale.
- Slab edge/gloss system consistent across pause/boosters/buttons.
- Badge size 66 (25 phone px) and digit 36: readable.
- Dock gap 36 and slab radius 48 read well; head-sign colour slab
  with white/ink text switch is correct.

## Fix priority
P0 (system, apply in R3 + HUD fix pass): token discipline (no magic
numbers), margin system (dock width math), icon optical sizing,
icon→label gap, badge/lock anchoring, caption floor 33, safe-bottom.
P1 (HUD): type hierarchy (head 54/48, level 42), top-bar grid +
optical centre, head-sign fit-content + bus overflow, bubble mass.
P2 (components): padding-driven buttons, modal CTA/X sizing,
progress bar height, card rhythm, shadow-language formalisation.
