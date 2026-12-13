# Responsive pass (2026-12-12)

User: «بازی responsive نیست توی همه رزولیشن های موبایل» + screenshots:
Play/meta-rail overlap, status bar over top HUD, daily panel empty
bands, shop title stuck to top.

## Fixes
- Safe-area: MainActivity insets listener publishes real system-bar
  insets as --native-safe-top/bottom (edge-to-edge + unreliable
  WebView env()); CSS tokens --sr-safe-top/bottom use them with
  env() fallback. Modal scrim padding uses safe tokens; page modals
  height 100% of safe scrim (no title under status bar, no empty
  bottom band).
- Home: meta-rail margin-top -36 -> +36 design px; icons overlap
  only their own slab, clear measured gap below Play (after/home-*).
- Daily/spin/settings body justify space-evenly; daily grid flexes,
  cards stretch to fill height (after/daily-412x915 viewed: full).
- Camera: aspect-aware distance below reference aspect 412/915
  (cap 1.4x). 360x880 L59 framing minX -0.881 -> -0.786, minY
  -0.678 -> -0.602; reference 412x915 framing unchanged
  (-0.801..0.814, minY -0.678; L90 minY -0.704).
- Logo title font clamped to viewport width (320px crop fixed).
- Landscape phones: rotate prompt overlay (after/shop-915x412).

## Matrix audit (audit-before.json / audit-after.json)
11 viewports 320x568..800x1280 + 915x412 landscape, home + L59
screenshots each, L90 framing. After: overflowX/Y 0 everywhere,
dock bottom gap 12.9-40px, min font 12.4px (320 wide) / 13.3px
elsewhere (landscape 9px behind rotate prompt), errors 0.
HUD coverage metric in JSON counts nested boxes (overstates);
framing/overflow are the gates. L8 reward +406 exact,
disagreement 0 (qa/win-particles/frames.mjs run).
