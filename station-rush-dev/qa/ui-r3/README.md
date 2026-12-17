# R3 QA — Home + Journey Map rebuild (2026-12-11)

Gate: `node qa/ui-r3/qa.mjs` (headless Chromium, seeded saves fresh L1 /
mid L8·7 cleared·12,390 coins / late L65·64 cleared·daily claimed).
Final full run exit 0; one CSS direction fix after it (map progress pill
bidi) verified by `verify-pill.mjs` + refreshed `map-L65-412.png`.
Raw numbers: `qa-results.json`. Screenshots: home-L8/fresh/L65/EN,
map-L8/L65/bottom/locked-toast at 412×915; home-L8 + map-L8/bottom at
1080×1920; hud-L8-regression-412.

## Implemented

Home (`renderMainMenu` rewritten): live 3D station scene sharp behind
minimal UI (no sheet/blur, subtle top/bottom gradient); top bar physical
LTR (language slab, gear sprite, coin pill → Shop); logo eyebrow
PULSEPLAY + extruded two-tone title (text from `t(lang,'title')`,
swap-safe — **naming Station Rush/PULSEPLAY still pending user
decision**) + violet ribbon + slogan; hero bus sprite 600 wide, gentle
bob (reduced-motion respected); journey chip (city · level, cleared/90);
ONE yellow Play slab 984×216 with triangle + level chip, starts current
level; 4-slab meta rail (Map/Collection/Daily/Shop) with sprites
overflowing, Daily «قابل دریافت» claim tag when claimable. Per R0 v2
mock, Pass/Spin/Leaderboard are not on Home — they live on the Map rail.

Map (`renderMapScreen` rewritten): full-screen violet gradient + dot
pattern; header (coral close, extruded «نقشه سفر», progress pill
«۶۴ از ۹۰ مرحله»); meta rail Daily/Spin/Leaderboard/Rush Pass; 9 city
cards (mock gradients, diorama sprite overflowing, name/range/landmarks/
cleared chip, padlock corner accent on locked cities); nodes 5×2 per
city — done green, current yellow + white ring + pulse, available/locked
violet; crown on finales 10…90, SVG flame badge by difficulty
(medium 1 / hard 2 / super 3), gift on unclaimed chest levels, padlock
badge on locked nodes, «فینال» ribbon on L90; locked tap = bump + toast
(never silent); unlocked tap starts level; auto-scroll to current city
on entering map only. Legacy winding-road/expandable-zone/legend UI
removed. 3 new city sprites generated (Gilan/Mazandaran/Baluchestan,
text-free sheet, chroma-keyed) — all 9 dioramas now present, 33 sprites,
1.6 MB total.

## Measurements (design px @1080×1920; identical at 412×915 via --u)

| Element | Size | | Element | Size |
|---|---|---|---|---|
| Play slab | 984×216 (3.53× meta area) | | Meta container | 228×264 |
| Logo title | 905×162 (font 156) | | Meta slab | 228×180 |
| Hero bus | 600 wide | | Map rail meta | 228×228 |
| Journey chip | 484×96 | | Node hit / disc | 173×180 / 144×144 |
| Coin pill | 376×120 | | City card | 984×789 |
| Lang / gear | 157×132 / 132×132 | | Diorama | 372×381 |
| Map close | 132×132 (144 grid cell) | | Nodes total | 90 |

Fonts @412 wide: logo 59.5, Play 32, ribbon/coin 20.6, journey 16,
meta label 13.7, map title/city name 32, node 20.6, range 16,
**smallest functional text 12.6 CSS px = 33 design px (caption floor)**.
No horizontal overflow at either viewport.

## Design-audit system findings applied (qa/ui-design-audit-r1r2.md)

1. **No magic numbers**: Home/Map spacing/padding/gaps all from token
   scale; scale deliberately extended with `--sr-space-0` = 6 (badge/
   lock corner inset) and `--sr-text-logo` = 156, documented in CSS.
2. **One margin system**: Play/rail width 100% inside 48 margin —
   measured playMarginLeft/Right = 48/48, railMarginLeft = 48.
3. **Icon optical sizing**: bus-violet 144, map-pin 150,
   calendar/shop-bag 156 tall (map rail 120/126/132); icon→label gap
   measured 43–55 design px home, 37 map (≥12 required).
4. **Badge/lock anchoring**: claim tag centre exactly on slab top edge
   (measured offset 0) both rails; node lock 55×72, city lock 64×84,
   corner inset = space-0/space-3 everywhere.
5. **Caption floor 33 + type steps** 84/60/54/48/42/36/33 applied
   (caption token raised 30→33, btn token 45→42); one dominant action
   (Play 3.53× meta area, display-size text).
6. **Safe-bottom**: token now `max(60, env(safe-area-inset-bottom)+36)`;
   measured 60 design px.
7. **Padding-driven buttons**: lang slab min-width 144 + side padding
   48 (measured 157 wide); Play side padding 48.
8. **Radius 24/36/48/full only** in R3 (tokens added); **shadow
   language**: interactive hard edge 14 (Play/meta/node disc/lang/gear/
   close/coin), containers soft shadow only (city card, journey chip,
   progress pill), current-node state ring 8. HUD-specific audit fixes
   NOT done here (queued separate pass per parent); token changes
   (caption 33, safe-bottom 60) do touch HUD — coverage re-measured
   12.87% @412 (was 12.92–13.10), still in band.

## Functional (all pass)

Play starts L8; node tap starts L8; locked node → toast «این مرحله هنوز
قفل است…» + bump, stays on map; Collection/Daily/Shop modals open
(legacy style, R4) and back returns Home; settings opens; language
toggle → EN/LTR home; coin pill opens Shop; Map rail Daily opens and
backs to Map; Map close returns Home; daily claim tag shows on Home
when claimable, absent on Map when already claimed (L65 seed);
auto-scroll: L65 current node visible on map entry (scrollTop 1733).

## Regression (all pass)

L1/L2/L3 exact: 20/20 +460, 24/24 +550, 28/28 +640. L8/L9/L10:
44/44 +1,010, 36/36 +860, 48/48 +1,210; counter/label/sprite
disagreements **0/0/0**, flickers 0 (4,640 samples across 6 levels).
HUD coverage 12.87% @412. Persistence: coins 14,730 before/after
reload, cleared levels intact, Home visible. `tsc --noEmit` 0 errors,
build passes (chunk-size warning only), console/page/external errors
0. 3 failed requests = `bus_depart.wav` ERR_ABORTED (headless audio
abort, pre-existing, not external).

## Deviations / notes

- Node colours follow the approved mock (done green / locked violet),
  not spec §3.2 (violet-done/cream-locked). Mock's crown-on-5/15 bug
  not replicated — crowns on finales only.
- No legend (mock has none); no zone-skin price chip on city cards
  (Collection/R4 owns skins).
- Locked-node toast is still the legacy toast (overlaps map rail
  briefly); restyle belongs to R4/R5.
- Claim tag overlaps the calendar icon by design (slab-corner anchor);
  readable in screenshots.
- Real-device/touch QA still outstanding (headless SwiftShader only).

## Next step

R4: modals/meta rebuild (Win/Lose/Pause/Settings/Shop/Collection/
Daily/Spin/Leaderboard/Pass/buy dialogs) on the same system, fixing
Stage-2 defects in the new components; HUD audit fix pass separately.
