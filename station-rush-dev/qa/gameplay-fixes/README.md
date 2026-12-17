# Gameplay Fixes — QA (2026-12-12)

User playtest: second same-colour bus must be allowed; queue order tied
to bus puzzle order; no passenger auto-rotation. Spec:
`master-prompt.md`. Harness `qa.mjs`: full run 19/21 (repro timing —
first bus departed before snapshot), fixed harness QUICK run 16/16,
plus full-run sweep/regression results below (`qa-run.log` = QUICK).

## Changes (`src/stationScene.ts`, `src/main.ts`, `src/i18n.ts`)
1. Duplicate-colour bays allowed: `hasActiveBayBusOfColor` dispatch
   blocks + «این رنگ در حال سوار شدنه» warning removed everywhere
   (dispatch, VIP, greedy helper, auto-recovery colours, i18n string).
   Earliest-parked fills first (`parkedSeq`), then the duplicate; each
   departs when full. Head-label lock transfers to the next same-colour
   bay bus; same-colour boarding continues while the first departs.
2. Queue = bus puzzle order: wave shuffle removed, waves ordered
   front-to-back (z, then x), garage queue in garage order, passengers
   grouped per bus full capacity consecutive, VIPs inside their group.
3. No auto-rotation: passengers always face the bays (rotY 0), sad
   sway removed (sprite stays), idle bob reduced to breathing 0.025.
   Walking-to-bus turn kept. Festival accent reads front-on.

## Measured
- Duplicate repro L6 (yellow): both taps succeed, both parked
  (seq 1 reserved 4/4, seq 2 reserved 0), first departs, boarding
  continues. `duplicate-bays-412.png` viewed.
- Queue samples L8/L24/L54/L84: total=target, head reachable, groups
  are per-bus capacities (merged same-colour runs), facing all zero.
- Facing constant 0 through L8 boarding (47 samples, 44/44 boarded).
  `queue-facing-412.png` viewed — groups + fixed facing read clearly.
- 90/90 levels won booster-free greedy, boarded=target. Note: greedy
  helper triggered 157 auto-recoveries across the sweep (it dispatches
  a non-head bus when no head match is reachable and fills bays);
  careful policy measured in difficulty-wave phase.
- Regression L8/L9/L10 exact 406/349/497, disagreement 0/0/0.
- Framing worst minY −0.704. tsc strict 0, build passes, 0 errors.
