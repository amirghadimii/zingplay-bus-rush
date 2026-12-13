# Particle perf (user: severe FPS drop)
Culprits: ctx.filter blur per foreground particle, shadowBlur per
star/spark, cap 220, DPR2 fullscreen canvas, 3D scene step+render+HUD
publish continuing behind fullscreen win panel.
Fix: no filter/shadowBlur (depth = scale+alpha, glow = lighter
composite), cap 140, burst counts ~30% down, DPR<=1.5, swap-remove,
scene step/render paused behind win/lose (state publish only).
Harness frame times in SwiftShader are not device-representative
(p50 150ms software GL); confetti count measured 46 <= cap 140.
Real FPS proof = user phone.
