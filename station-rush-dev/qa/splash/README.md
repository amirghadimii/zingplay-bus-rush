# Splash screen + fresh debug APK (2026-12-11)

User orders: «عالی خروجی رو بده ببینم چیشد» (fresh APK) and
«یه splashscreen خفن هم میخوایم». Spec: `master-prompt.md`.

## Splash
Static first-frame overlay in `index.html` (ink `#14101F` = native
window/Capacitor background, no white flash), controller `src/splash.ts`:
real-milestone progress (12 DOM → 30 fonts → 50 save → 78 scene init →
100 home rendered), 1000 ms minimum brand display, fade over the
already-rendered Home, node removed (warm resume never replays).
Logo mirrors Home (PULSEPLAY eyebrow, Station Rush two-tone), glossy
`bus-hero.png`, slogan as real UI text, SVG landmark skyline strip,
yellow→coral loading bar, reduced-motion respected.
Native: all `splash.png` drawables regenerated (ink-violet gradient +
hero bus + skyline, PIL composite, no text); `launchAutoHide: false`,
native splash hidden after the in-game splash paints (late fallback in
`initNativeShell` kept).

## QA — 16/16 PASS (`qa.mjs`, `qa-results.json`)
- 412×915 + 1080×2400: splash first frame on ink bg, progress
  monotonic 12→50→100 sampled (78 step between samples), reaches 100
  before removal, warm-resume no replay.
- Cold-start timings are SwiftShader-bound (412: home ~17–21 s;
  1080: ~71–76 s in this harness) — not device-representative; splash
  itself paints in <0.2 s. Real-device timing still outstanding.
- L8 regression: won 44/44, disagreement 0, exact reward +406.
- 0 console/page/external errors; tsc strict 0; build passes.
- Screenshots viewed personally: `splash-412.png`, `splash-1080.png`,
  `home-412.png`, `home-1080.png` (held splash via `?splashHold=1`).

## APKs
- Pre-splash rebuild from `6eb930d`: 16,815,223 bytes, BUILD SUCCESSFUL,
  bundle hash identical to dist (verified, then superseded).
- **Final (with splash): `qa/clean-roofs/station-rush-debug-latest.apk`,
  19,370,625 bytes**, sha256
  `7bce88727a76060fe3d43ae63df405ae46cd9a87b6d284feef2f8dd46f06368e`.
  aapt: `com.zingplay.stationrush.placeholder` v1/1.0, min SDK 26,
  target/compile 36, label "Station Rush (placeholder)", permissions
  INTERNET, VIBRATE, ACCESS_NETWORK_STATE, AD_ID, PAY_THROUGH_BAZAAR,
  WAKE_LOCK, ACCESS_WIFI_STATE, CHANGE_WIFI_STATE (+dynamic receiver).
  Debug-signed (Android Debug, V2). Splash markup present in bundled
  `assets/public/index.html`; new splash drawables in res/.
- VM toolchain had been wiped; reinstalled Temurin JDK 21 + Android
  platform 36 + build-tools 36/37 + Gradle 9.8.2 under `~/toolchain`
  (outside repo). Gradle deps via local HTTP Maven mirror init script
  + temporary repo-URL patch in `android/build.gradle`/node_modules,
  reverted before commit — no workaround files in the repo.
- Installability/device behaviour NOT verified (no device/emulator).
