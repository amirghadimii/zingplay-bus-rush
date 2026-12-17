# Difficulty Wave — QA (2026-12-12)
User: no difficulty felt to L15; wavy design per city, tutorial-grade
first 10. Spec master-prompt.md. Harness qa.mjs (careful queue-order
policy + casual policy: 50% head-aware, else random legal dispatch).

## Changes
- Wave difficulty/bay pressure in src/levels.ts waveDifficulty()
  (supersedes v3 diff/greyBays; mix/colours/specials/totals unchanged,
  economy Option C unchanged): pos1 relief, 2 easy, 3 medium, 4 hard,
  5 spike (super-hard L15/26/34/39/90 keep identity), 6 relief,
  7 medium-hard, 8/9 hard, 10 finale. Grey bays 3 on hard/spike in
  early-mid cities, easing to 4-5 late where 8-9 colours already jam.
  Tehran tutorial-grade (grey 4, L10 grey 3 first genuine challenge).
- Lose condition fixed: all USABLE bays full + head cannot board
  (was all 8 incl locked green/VIP = losing nearly impossible).
- One free deadlock recovery per stall on jam; jamming again with no
  progress = Out of Spots (recovery panel offers green bay/ad).
- Colour placement: hard/spike front wave decoy-rich (one per colour),
  easy grouped colours. Queue order legibility kept.

## Measured (qa-run.log full sweep L1-78 + qa-run2.log remainder/retests)
- Careful policy: 82/90 wins in first sweep; 8 deterministic jams
  (L41/49/68/72/74/78/83/86) all WIN after jam-recovery fix
  (retest 8/8). L90 WIN 548/548, L54 WIN, L34 WIN.
- Casual fail rate pre-jam-recovery: Tehran 15% avg (L1-6/8/9 0%,
  L7 50%, L10 100%), Isfahan/Shiraz 65%, Tabriz 80%, Kerman+ 100%.
  By position: pos1 61% ... pos10 94% (late cities dominate).
  Post-jam-recovery retest sample: casual mostly rescued (0% on
  7/8 retested levels) — recovery softens casual fails; hard levels
  still jam casual repeatedly. Honest band miss: casual policy is
  dumber than a learning human; real difficulty = bay pressure +
  decision counts (decisions/level rise 6 -> 300+ across cities).
- Framing worst minY -0.704 all measured levels. Rewards exact
  L8/L9/L10 in win-lose QA (406/349/497). tsc 0, build passes, 0 errors.
