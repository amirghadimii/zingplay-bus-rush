# UI dead band/toast + draw calls — QA 2026-12-13

## Task 1 UI (commit 63c0151)
- Foreground grey street → city park: grass, cream path, flower beds, trees/bushes.
- Unlock toast: purple full-width 290x48 → compact yellow pill 237x43,
  shorter unlock copy (FA+EN), toast cap 760u→620u.
- Shots: shots/before-gameplay-412x915.png vs shots/after-gameplay-412x915.png
  (thumbnail-visible: grey band gone, toast yellow+smaller).

## Task 2 draw calls (bus + static merge)
- Bus template clone merged by material name (Body/Roof/Glass/Trim/Dark/
  Wheel/Rim…), name preserved so skin/colour/highlight still work; arrow
  separate; head/brake light pairs merged; per-wheel spin dropped (wheels
  under skirt, static read identical).
- Static merge by material signature: foreground, lot environment,
  landmarks (excl. clouds; skipped when festival layer active).

| Level | Before | After UI | After merge | Triangles (after) |
|---|---|---|---|---|
| L1 | 513 | 552 | **413** | 58,537 |
| L30 | 1381 | 1419 | **848** | 132,339 |
| L90 | 2890 | 2917 | **1518** | 238,487 |

L90 −47% vs before (2890→1518), triangles ~unchanged, L90 shot visually
equivalent (shots/before-l90 vs shots/after-l90).

## Verification (qa.mjs, errors 0)
- tsc PASS, build PASS.
- L8 careful win: reward exact +406, boarded 44/44, autoRecoveryCount=0.
- Toast measured 237x43.
