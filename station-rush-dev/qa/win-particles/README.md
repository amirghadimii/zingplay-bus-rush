# Win particles professional upgrade (2026-12-12)

User: «Particle win هنوز هم خیلی ساده و مبتدی هست».

Before: flat rect/circle/ribbon-as-rect with black outline, one burst
+ drizzle, cap 150, uniform size/speed.

After (`src/ui.ts` confetti system):
- Shapes: rect (top gloss, face shading by flip), wavy ribbon
  streamer, circle, star (glow), spinning coin (scaleX flip, rim,
  shine), spark (additive glow).
- Depth layers 0.5–1.65: size/speed/terminal-velocity scale with
  depth; foreground >1.35 blurred 1.2px; background drifts.
- Physics: gravity + drag, depth terminal velocity, flutter sway
  growing as piece slows, 3D flip (scaleY + brightness shading).
- Rhythm: corner cannons + centre fountain, then staggered volleys
  280/520ms, firework shells 850/1400/1900ms. Cap 220 pooled canvas
  particles, transform/opacity only.
- Tap burst same system (26 pieces). Reduced motion: minimal
  static sparkle, no volleys/drizzle. Lose rain unchanged subdued.

Evidence: win-0.3s/0.8s/1.5s/2.5s + tap-burst frames 412×915,
viewed personally; counts logged by panels harness.

Measured: L8 win reward +406 exact, disagreement 0; confetti
139 @0.3s, 145 @0.8s (cap 220). win-0.3s frame viewed: stars, coins,
ribbons, depth sizes visible. Later frame screenshots timed out in
SwiftShader harness (60s) — device motion not proven here.
