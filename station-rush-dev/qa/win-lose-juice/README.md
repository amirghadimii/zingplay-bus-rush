# Win/Lose Panel Juice — QA (2026-12-12)

User: interactive animated background, UI bounce, more SFX/particles,
win panel too simple; lose panel with related SFX/VFX. Spec:
`master-prompt.md`. Harness `qa.mjs` 15/15 PASS (`qa-run.log`).

## Win
- Rotating sunburst layer + 14 floating coins/stars with touch-drag
  parallax (depth per floater); tap anywhere (non-button) = confetti
  burst at tap + pop SFX; confetti cannons now from both bottom
  corners; coin fountain hero -> total; trophy sparkles (existing).
- Elastic panel pop-in, title bounce, hero/trophy/coins/driver stagger,
  breakdown rows stagger with tick SFX, total counts up to EXACT total
  (display only; balance credited once — verified 406/406), Next pulse,
  button squash (global, phase 4).
- SFX: fanfare layered over win jingle, coin cascade, row ticks, pop.
  New synth sounds fanfare (4 variants), pop (5), sad_motif (3);
  no immediate variant repeats (192-entry log checked); mute = empty log.
- Festival city confetti colours preserved (phase 1).

## Lose
- Grey-blue desaturated panel, drifting clouds + 22 rain streaks,
  gentle drop-in (shake removed), exact progress card
  «مسافر سوار شد: X از Y» with animated bar, clear reason line,
  Retry (pulse) + recovery (coins/ad) + Home; tap = ripple + soft pop.
- SFX: sad_motif descending + soft thud, no buzzer.
- Lose reached by real scripted jam (L24, boarded 0/104) after the
  difficulty-wave usable-bays lose fix; retry restarts.

## Measured
- Win L8 total exact 406 mid/rest, tap burst confetti 142->150 (cap 151),
  floaters 14, Next pulse present. Shots win-mid/rest-412 viewed.
- Lose shots lose-mid/rest-412 viewed; progress exact; rain 22.
- Reduced motion 360x740: total exact immediately, static panel.
- tsc strict 0, build passes, 0 console/page/external errors.
