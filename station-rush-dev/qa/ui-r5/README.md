# UI R5 — Juice / Motion / SFX Variation QA

Date: 2026-12-11 (Asia/Tehran). Base commit `df443fd` (R4).
Harness: `qa.mjs` (headless Chromium/SwiftShader, seeded saves,
animations ON for frame captures), raw data `qa-results.json`,
full log `qa-run.log`. Frame strips composed from `frames/` (28 PNGs,
412×915) + stills at 1080×1920; all viewed personally.

## Verdict

**PASS — 46/46 checks.** 0 console errors, 0 page errors,
0 external requests, 0 failed requests in the final run.
`npm run typecheck` (TS strict) 0 errors; `npm run build` passes.
No gameplay, level-table, economy-rate, branding, save-format, or
R1–R4 size/spacing changes (sizes re-measured below).

## What was implemented

### Micro-interactions (spec §4.2 timing table)
- Button press: translateY +12 design px, scale 0.985, toy-edge
  compress, 70ms down / 140ms spring back; release overshoot
  scale 1.02→1.00 (160ms) via pointerup class. Icon buttons
  scale 0.92 + −4° tilt (pause keeps optical-centre offset).
- Booster arm: raise + violet ring pulse + icon bob (900ms loop);
  booster used: icon burst pop + charge-badge pop (360ms), badge
  pop also on charge gain. Locked tap: shake + lock wiggle (260ms).
- Head-colour swap: sign pop scale 1.06→1 (240ms), bus slide/pop-in,
  no wrong-colour flash (preloaded sprites + loading hide kept).
  Counter increment bounce 180ms; numeral snaps exact.
- Coin popup: rise 120 design px, scale 1.08→1, 650ms, aggregated
  to one popup. Coin fly: WAAPI arc, 45ms stagger, 520–736ms,
  cap 10 concurrent, wallet pill pulse + coin spin on arrival.
  Wallet numeral snaps exact from the HudSnapshot — **no rolling
  count-up** (would desync HUD from snapshot; see Deviations).
- Toast slide-in (translateY −36→0, 220ms spring) + slide-out
  exit (180ms). Modal enter scale .86→1.03→1 (320ms spring),
  modal exit ghost scale .96 fade (160ms, pointer-events none),
  same-modal re-renders (toggle/claim/equip) do not replay enter.
- Screen enter fade/rise 260ms (Home/Map). Claim-tag bounce,
  map current-node pulse (existing), toggle knob transform-only
  slide with FLIP across the DOM rebuild, progress-fill glide,
  daily-claim/equipped-card pop, DOM sparkle burst (cap 18 dots)
  on daily claim, spin, shop purchases, pass, double-coins.

### Gameplay juice
- Bus tap squash/anticipation on successful dispatch + VIP lift
  (bounce normalisation bug fixed: timers >0.24 no longer start
  with a shrink). Blocked bump now adds wheel dust + squash.
- Departure smoke (existing, integrated) + full-bus gold burst;
  filling the last seat is now a distinct beat: gold sparkle burst
  ×18, squash, `full_bus` chime, haptic pattern [25,40,25].
- Passenger boarding hop (existing) + sparkle/popups (existing).
- Green-bay purchase: slab scale-pop, '+' overlay shrinks away,
  green glow (was grey), sparkle + SFX + haptic.
- Garage rollout: door slides up/shrinks and returns, badge pop,
  dust puff, haptic. Carrier unload: cargo meshes + badge hidden
  on the departing truck (visual duplicate fixed), dust burst.
- Win: confetti canvas now rides **above** the win card (legacy
  z-index 1 hid it behind the opaque modal — found by viewing the
  first strip), rotating rays behind hero, hero bounce, trophy
  slide-in, star twinkle, breakdown rows stagger 60ms (amounts
  exact from first frame), drizzle stops after 4s, cap ~151.
- Lose: modal shake once + deeper dim via scrim (camera locked).
- Level-start intro: HUD top bar / head sign / dock drop in
  staggered, scene slide-in + staggered bus pop-in; input never
  gated, camera untouched.
- Ambient: cloud drift + gentle bob, registered station-tree sway,
  passenger idle bob / sad sway / VIP star (existing), GO badge
  pulse. Landmark trees remain static (not registered).

### SFX variation
All 21 sounds have 3–5 synthesised variants (pitch/timbre/envelope
sets), random with no immediate repeat. Existing 18 kept; new:
`purchase` ×4 (shop/collection buys), `unlock` ×4 (booster unlock,
booster buy), `full_bus` ×4 (last-seat fill). Audit hooks exposed:
`window.game.audioAudit()`, `sfxLog()`, `playSfx()`, `juiceDebug()`.
Haptic patterns added (win [40,60,40], lose [60,40,60],
full-bus [25,40,25]); all gated by the vibration setting.

### Performance / budgets
- 3D particles hard-capped 220 (110 reduced-motion); sparkle
  geometry shared (was per-particle allocation + leak), base
  material disposed. Confetti cap ~151, drizzle ≤4s.
- DOM: flying coins ≤10, burst dots ≤18, one coin popup.
  Measured animated DOM nodes during gameplay ≤5 (budget 24),
  win screen 10. Measured 3D particles peak 63 in gameplay seq.
- Frame times (headless SwiftShader, 1.5-CPU VM — **not** a device
  measurement): win-confetti avg 716.7ms/frame (1.4fps, 4 frames),
  dense L59 avg 3183.3ms (1 frame in 3s window; earlier runs
  741–808ms). Bottleneck is software WebGL rendering of the full
  Three.js scene in this VM, present before R5; juice adds only
  transform/opacity DOM work + capped particles. 60fps on a
  mid-range Android remains **unverified** — needs real-device QA
  (Phase 3/4), reported plainly per spec acceptance alternative.

### Reduced motion
One gate everywhere: CSS collapses all UI animation/transition
travel + loops; JS cuts confetti to 28 particles with no drizzle,
skips coin fly/burst/intro; scene stills clouds/trees/GO/VIP star,
shrinks shake/bump/bounce amplitude, halves particle cap.
Verified in a `reducedMotion: 'reduce'` context (hero animation
1e-05s, confetti 28 vs 145–151 normal).

## Evidence
- Strips: `strip-modal-open.png`, `strip-level-intro.png`,
  `strip-booster-arm.png`, `strip-blocked-bump.png`,
  `strip-gameplay-coin.png` (8 frames: boarded 0→8, departures
  0→2, head blue→yellow, flying coins peak 4, particles peak 63),
  `strip-win-confetti.png` (confetti 145→151, rows exact +1010).
- Stills: `home-1080.png`, `hud-L59-1080.png`, `hud-L59-412.png`,
  `win-confetti-1080.png`, `win-reduced-412.png`.
- Blocked bump: particles 0→13, bumpTimer 0.36. Booster armed
  state + ring verified. Modal exit ghost observed. Toggle
  no-enter + state flip verified mid-slide.
- Sizes unchanged: modal w 984, home Play 984×216, boosters
  304×240 ×3, head sign 611.1×156 (L59), camera 37/54/1.

## SFX audit (40 plays each, logged sequences in qa-results.json)
Pools: click 5, bus_tap 4, bus_drive 4, passenger_board 5,
vip_board 4, bus_depart 5, warning 3, win 4, lose 3, chest 4,
thud 4, coin_ching 5, helicopter 4, shuffle 4, sparkle 4,
green_bay_buy 4, booster_use 4, level_start 4, purchase 4,
unlock 4, full_bus 4. Core 11 (tap/thud/depart/board/full/coin/
win/lose/click/purchase/unlock): 40/40 plays each, **0 immediate
repeats**, all variants exercised. Sound-off seed: 0 plays logged
(mute proof). Music/sound settings wiring unchanged from R4.

## Regression
L1 +460, L2 +550, L3 +640, L8 +1010, L9 +860, L10 +1210 — exact.
Counter/label/sprite disagreements **0/0/0**, flickers 0
(426/554/650/1042/881/1087 samples, 4640 total). Induced stall
recovery fired with banner (maxStall 9.99, initial 1.37 wall-time
+ 8.12 sim-seconds ≈ 9.5s total under headless timing).
Persistence intact after reload (14,730 → 14,730).

## Deviations
- No rolling coin count-up / win-total count-up: numerals snap
  exact to protect the zero-desync HUD gate; feedback is pulse,
  coin fly, row stagger. Spec §4.2 itself requires no transient
  counter mismatch.
- Frame-time evidence is headless-only; device 60fps unverified.
- Headless frame latency (~0.7s) means some strip frames land
  after short animations complete; strips still show state
  progression, and timings are in code/CSS per spec table.
- Landmark trees static; station trees sway. Spin wheel timing
  unchanged from R4 (2.4s; spec table says 3.2–4.0s — R4 QA
  accepted current feel, flagged here not silently changed).
- Real-device/touch QA still outstanding.

## Next step
R6 — final UI QA gate (full screenshot matrix FA/EN, both
viewports; Phase 1 regression; user plays the build). Not started.
