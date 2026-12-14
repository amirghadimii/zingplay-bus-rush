# mergeGeometries incompatible-attributes fix — 2026-12-13

## Bug (reproduced, qa-before.json)
Console error ×4 (boot, L1, L8, L8-win reload), pageErrors 0 — the old QA
only listened to pageerror, so it reported "errors 0":

```
THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at
index 1. All geometries must have compatible attributes; make sure index
attribute exists among all geometries, or in none of them.
```

Cause: draw-call merge buckets (b88b596) mixed indexed primitives with
non-indexed custom/GLB geometry; only uv/normal were normalized, index
presence and stray attributes (color/uv1/tangent) were not. Failed merge
returned null → original meshes kept (visuals fine, draw calls not saved
for that bucket).

## Fix (src/stationScene.ts)
`mergeCompatible()` used by all 4 merge sites (static scenery, bus
template, headlight pair, brake-light pair): de-index when any part is
non-indexed, keep only attributes present with same itemSize on every
part, drop morphs, then mergeGeometries.

## Verification (qa.mjs, captures console.error/warning + pageerror)
| Level | Draw calls before | after | Triangles | Console errors |
|---|---|---|---|---|
| L1 | 413 | **411** | 58,537 | 0 |
| L8 | 551 | **549** | 77,485 | 0 |
| L30 | 848 | 848 | 132,339 | 0 |
| L60 | 1136 | 1136 | 167,463 | 0 |
| L90 | 1518 | **1518** | 238,487 | 0 |

- Total consoleErrors 4 → **0**, pageErrors 0, warnings 0.
- tsc PASS, build PASS.
- L8 careful win: reward exact +406, boarded 44/44, autoRecoveryCount=0.
- Screenshots before/after 412×915 equivalent: mean abs pixel diff
  0.14–0.73, ≤2.1% pixels differ >10 (animation timing only).
