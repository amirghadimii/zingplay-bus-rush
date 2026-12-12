# Station Rush (self-developed)

TypeScript + Three.js bus-boarding puzzle game, taken over from the
Pillowfort v21 export on 2026-12-10. Spec and phase plan:
`~/workspace/zingplay/station-rush-dev-master-prompt.md`.

## Run
```sh
npm install
npm run dev        # dev server (Vite)
npm run build      # production build -> dist/
npm run preview    # serve production build
npm run typecheck  # tsc --noEmit (strict)
node qa/phase0/smoke.mjs   # Phase 0 smoke test (needs a build first)
```

Layout: `src/` game code (stationScene.ts = 3D scene, ui.ts = DOM UI,
main.ts = logic, levels.ts = 90-level table, platform.ts = save layer),
`public/assets/` models/audio/fonts/textures, `qa/` phase QA evidence.
Save: localStorage envelope `station_rush_save_v1` (+ `.backup` /
`.corrupt.*` safety copies) — see `src/platform.ts`.
