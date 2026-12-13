# ایستگاه اتوبوس (Bus Station) — PulsePlay
Hybrid-casual bus-jam puzzle, Iran first (Cafe Bazaar), Persian + English.
90 levels / 9 Iranian cities. Package `com.pulseplay.busstation`.

## Stack
TypeScript strict + Three.js + Vite; Capacitor Android wrapper.
No game engine, no React. Tapsell Plus ads, Poolakey (Bazaar IAP).

## Run / build
```bash
npm install
npm run dev          # web dev
npm run build        # web build -> dist/
npx tsc --noEmit     # typecheck (must be 0 errors)
npm run cap:sync     # build + sync android
cd android && ./gradlew assembleDebug   # debug APK
```
Release signing: create keystore locally, `android/key.properties`
(gitignored, never commit). Bazaar RSA public key + Tapsell keys live in
`android/app/src/main/res/values/monetisation.xml`.

## Layout
- `src/main.ts` bootstrap/screens/economy wiring, `src/stationScene.ts`
  3D lot/queue/bays/gameplay, `src/ui.ts` + `src/ui-system.css` UI,
  `src/levels.ts` 90-level table + economy prices, `src/audio.ts`
  pre-rendered SFX, `src/perks.ts` collection perks, `src/native/`
  Tapsell/Poolakey/lifecycle bridges, `src/splash.ts`, `src/landmarks.ts`.
- `public/` sprites/fonts/audio. `qa/<phase>/` master-prompt + README +
  harness per phase (binary evidence gitignored).
- `HANDOVER-ANTIGRAVITY.md` — read before changing anything.
