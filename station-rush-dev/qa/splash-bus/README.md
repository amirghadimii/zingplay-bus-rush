# Splash bus quality — QA 2026-12-13
Owner correction: splash bus, not in-game. No in-game bus changes made.
- Hero: bus-hero.png 478x476 palette 54,488B -> bus-hero.webp 1200x1192
  161,512B, redrawn glossy cartoon (same composition: yellow bus, violet
  trim/wave, roof star, 5 waving passengers), transparent cutout, despilled.
- Minibus on loading line: bus-yellow.png 448x357 43,682B ->
  bus-minibus.webp 256x254 22,938B derived from same artwork.
- index.html preload+hero+minibus point to WebP; CSS/timing untouched,
  minibus centre rides ON line (top:50% translate -50%; measured centre
  790.9 vs bar 794.1, 3.2px = bob animation phase).
- tsc PASS, build PASS, errors 0. Shots before/after splash + close-ups.
