# Optimisation lane — results (2026-12-12)

## Owner question: passengers pooled or created/destroyed?
**Before: created/destroyed one by one.** No passenger/bus/particle pool
existed (only audio horn pool; Anti particle pool on phase-3 branch 1d8cc43
not merged). Each passenger allocated 2 physical materials + shadow plane
geometry/material + sprite material; each particle allocated mesh + cloned
material + Vector3 and disposed its material on death; level switch dropped
entityRoot children with **no GPU disposal** (leak per level switch).

**Now: pooled.** `src/pool.ts` (ObjectPool/KeyedPool/disposeSubtreeProtected).

## Applied
| Change | Effect |
|---|---|
| Passenger pool keyed colour\|vip\|festival, release on board/arrange/jumble/purge/sad-leave/level-switch, double-release guard | Spawn after warm-up = 0 allocation; queue refill reuses boarded meshes |
| Flyweight passenger materials: body/head per colour (9 colours max), shared belt/shadow/sad materials + shadow geometry | Per-passenger materials 4 → 0 new; programs/materials bounded |
| Particle pools (smoke/sparkle separate), reused mesh/material/vel, swap-remove, no dispose on death | Per-particle allocation 3 objects → 0 after warm-up; GC churn removed |
| Particle cap 220 → 140 (reduced-motion 110 → 70) | Matches confetti budget |
| Renderer DPR cap 2 → 1.5 | Pixel fill −44% on DPR≥2 phones ((1.5/2)²=0.5625) |
| Shadow map 2048 → 1024 | Shadow pass fill −75%, memory 16MB→4MB (RGBA depth approx) |
| Segment reduction (below) | Passenger tris −58% body/head |
| GPU disposal on level switch (`disposeSubtreeProtected`, shared/pooled survive) | Fixes per-level geometry/material/texture leak for buses/garages/props |
| QA counters `window.game.poolStats()` / `renderDebug()` | hits/misses, draw calls, triangles, geometries, textures, programs |

## Geometry triangles before → after (analytic, three.js)
| Part | Before | After |
|---|---:|---:|
| Passenger body sphere 20×16 → 14×10 | 600 | 252 (−58%) |
| Passenger head sphere 20×16 → 14×10 | 600 | 252 (−58%) |
| VIP belt torus 10×24 → 8×18 | 480 | 288 (−40%) |
| Festival cap 18×10 → 12×8 | 342 | 180 (−47%) |
| Smoke dodecahedron detail 1 → 0 | 144 | 36 (−75%) |
| Passenger total (body+head+shadow) | ~1,202 | ~506 (−58%) |

At L90 queue (ring ~24 visible + pending), visible passenger tris
~28.8k → ~12.1k. Bus/landmark tris unchanged this lane (GLB templates,
city agent owns landmarks; segment cuts there risk silhouette at thumbnail).

## Patterns audit
| Pattern | Verdict | Reason / measured effect |
|---|---|---|
| Object Pool | **Applied** passengers+particles | Above; buses rejected for now: skin decor + material recolour + carrier cargo mutate mesh, naive reuse risks wrong skin/cargo — needs reset contract + visual QA |
| Flyweight | **Applied** passenger mats/geos, accent mats, particle geos | Materials bounded by colour count |
| InstancedMesh/batching | Rejected this lane | Passengers animate individually (bob/walk/sad/star/accent variants); instancing bodies only would split draw calls but break per-mesh shadow/accent without bigger refactor. Props are city-agent scope. Revisit if draw calls > ~400 on device |
| Spatial partitioning | Rejected | Blocking check is O(buses) per tap, buses ≤55; grid overhead > scan. Head-to-head marker check per frame is O(markers×buses) small |
| Frustum culling | Already default-on; buses explicitly `frustumCulled=false` kept | Fixed camera sees whole lot; culling buses risks pop-out (visibility invariant). Occlusion culling: no occluders in open lot — rejected |
| LOD | Rejected | Fixed camera distance; one LOD is correct. Segment reduction applied instead |
| Dirty flag | Already present | headColorKey, HUD snapshot publish, bay visuals refresh on change |
| Update throttling / fixed timestep | Already present | sim step decoupling, 3D paused behind panels, confetti cap/DPR |
| State machine | Already present | Bus/passenger state unions drive update |
| Command (actions/undo) | Rejected | No undo feature; boosters are direct actions, command layer = overhead |
| Observer/event bus | Already present | hudSubscribers, callbacks; no new bus needed |
| Component/ECS | Rejected | Entity arrays + state unions already cache-adequate at ≤55 buses/≤548 specs; ECS rewrite risk >> gain |
| Texture atlas | Deferred | 54 PNG sprites (public/assets 7.1MB); atlas needs sprite pipeline change + UI agent coordination. WebP conversion of plaza_tile etc. recommended next lane |
| Memory arena/preallocation | **Applied via pools** | Preallocated reuse = arena effect without custom allocator |
| Cache-friendly layout | Partial | Swap-remove particles, flat entity arrays; SoA rejected (above) |
| Merge static geometry | Deferred | Lot/bay statics rebuilt per level; merging needs material unification, city/UI agents active in same files — do after they land |
| Overdraw/transparent | Partial | Shadow discs + smoke/sparkle transparent remain; particle cap cut is main lever; depthWrite already off where correct |

## Verification
- `npx tsc --noEmit` PASS. `npm run build` PASS (dist 8.2MB, JS chunk 970KB — code-split still open, perf audit P2).
- Economy/gameplay code untouched (no levels/economy/save/Tapsell changes).
- Harness `qa/optimisation/qa.mjs` (L1/L30/L90 draw calls + L8 win + pool
  stats + 412×915 screenshot): **blocked by CPU contention** — load avg 14
  on 1.5 shared CPUs from parallel lanes' harnesses; page loads (verified
  home renders, window.game exists) but waitForFunction timed out 90s ×4.
  Re-run when lanes finish; do not claim draw-call/L8 numbers until then.
- Screenshot parity: not captured for same reason. Segment/DPR/shadow cuts
  are below thumbnail visibility by design, but unproven until screenshot.

## Files
- `src/pool.ts` (new), `src/stationScene.ts` (pool hooks, DPR, shadow,
  segments, disposal), `src/main.ts` (QA handles), `qa/optimisation/*`.
- stationScene.ts/main.ts shared with parallel lanes — commit only after
  their hunks land, to avoid sweeping their work into this commit.
