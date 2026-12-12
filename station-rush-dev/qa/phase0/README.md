# Phase 0 QA report — project setup + our own save

Date: 2026-12-10. Spec: `~/workspace/zingplay/station-rush-dev-master-prompt.md` §Phase 0.

## Provenance
- Starting code: v21 export at `~/workspace/zingplay/station-rush-v21-export/`
  (kept pristine; working copy is this repo, baseline commit = exact copy).
- `src/` 10,419 lines / 9 files: stationScene.ts 5,199, ui.ts 2,004,
  main.ts 791, landmarks.ts 689, audio.ts 506, levels.ts 493,
  types.ts 255, i18n.ts 243, platform.ts 239.
- Diff vs Dec 8 export (8,670 lines): every file grew except levels.ts and
  platform.ts (same line counts; levels.ts content differs). stationScene.ts
  +1,397 lines is the v12–v21 scene/fix work.
- Three.js version pinned from the export's own importmap: **0.186.1**
  (@types/three 0.186.0, Vite 8.4.2, TypeScript 5.9.3, Node v24.22.1).

## Changes
- `package.json` + `tsconfig.json` (strict) + `vite.config.ts`
  (`three/addons/*` → `three/examples/jsm/*` alias, relative base).
- `assets/` → `public/assets/` (runtime `assets/...` paths unchanged).
- `index.html`: removed Pillowfort storage script, CDN importmap
  (three + rapier), and `pillowfort:mobile-ready` meta; entry is now
  `/src/main.ts`; title/meta/viewport/inline styles preserved; favicon added.
- Deleted `pillowfort/*.d.ts` and the prebuilt `dist/bundle.js`.
- `src/platform.ts`: own localStorage save, same exported API
  (`DEFAULT_SAVE`, `loadSave`, `persistSave`, `registerAutoSave`,
  `triggerHaptic`, `todayDateString`) — zero call-site changes.
  Versioned envelope `{saveVersion:1, savedAt, data}` + migration stub;
  legacy plain SaveData migrated transparently; previous good copy kept at
  `station_rush_save_v1.backup` before every overwrite; corrupt blobs
  preserved under `station_rush_save_v1.corrupt.<ts>` and load falls back
  to backup; auto-save every 10 s + on visibility-hidden/pagehide.
  Fresh-player default is now Level 1 / 0 coins (export default was a
  Pillowfort-era restored save: Level 8 / 4,770 coins, with hydrate floors
  forcing min L8/4,770 — both removed).
- `src/types.ts`: removed `window.pillowfort` declaration.
- No gameplay changes. The three stuck defects are untouched (Phase 1).

## Verification (real numbers)
- `npx tsc --noEmit` (strict): **0 errors**.
- `npm run build`: **passes**; dist 4.0 MB, JS chunk 851.43 kB
  (gzip 222.67 kB). Two font-url warnings: fonts resolve at runtime from
  `public/assets/fonts/` (verified loading in browser, 0 failed requests).
- Smoke test `qa/phase0/smoke.mjs` (production build via `vite preview`,
  headless Chromium 412×915, SwiftShader WebGL; evidence in
  `smoke-results.json` + screenshots):
  - Home renders, fresh profile Level 1 / 0 coins, save envelope written.
  - L1 lot exactly 1 blue / 2 yellow / 2 red, target 20 → won 20/20,
    coins **+460** (save: 460, unlocked 2, cleared [1]).
  - L2 won 24/24, coins **+550** (cumulative 1,010). L3 won 28/28,
    coins **+640** (cumulative 1,650). Matches v3 reference rates exactly.
  - Reload: level 4 / 1,650 coins / cleared [1,2,3] — byte-identical save.
  - Corrupt primary seeded before boot + good backup (777 coins, L4):
    restored from backup, corrupt blob preserved under `.corrupt.*` key.
  - Legacy plain save seeded (1,234 coins, L5): migrated, values exact.
  - **0 console errors, 0 page errors, 0 failed requests,
    0 external (non-localhost) requests** — zero Pillowfort dependence.

## Deviations / notes
- Play used the game's own `window.game.tapMatchingBus()` + `sim(3)`
  fast-forward (SwiftShader renders far below real time); screenshots are
  real renders. Real-device/touch QA remains for later phases.
- Starting coins for a fresh player set to 0 (no v3 value specified;
  flag for user if a starter grant is wanted).

## Gate verdict
Phase 0 acceptance criteria met. Next: Phase 1 (counter/label single
state, fixed camera, 10-second recovery) — not started.
