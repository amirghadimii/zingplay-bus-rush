# Phase 4 — Packaging for Iran launch (Capacitor + Bazaar IAP + Tapsell)

Status: bridges + Android project built; **no store submission, no real
payment, no real ads** — everything credential-dependent is stubbed
fail-safe behind clean interfaces. Placeholder identity everywhere:
app id `com.zingplay.stationrush.placeholder`, name
"Station Rush (placeholder)" (game name undecided: Station Rush/PulsePlay).

## What was built

- **Capacitor 9.1.1** (`@capacitor/core|android|cli`, app, preferences,
  splash-screen, status-bar, haptics) wrapping the existing Vite build.
  Web build + QA harnesses unchanged. Scripts: `cap:sync`, `cap:open`,
  `android:debug`, `android:release`.
- **Android project** (`android/`): portrait lock, minimal permissions
  (INTERNET for IAP/ads, VIBRATE for haptics; nothing else), edge-to-edge,
  placeholder icon/splash generated from existing hero art
  (`icon-placeholder-1024.png`), versionCode 1 / versionName 1.0.
  Deviation: compile/target SDK pinned to **36** — Capacitor 9.1.1
  defaults to 37 but the android-37 platform package was not published
  in Google's SDK repository at build time (build-tools 37 exists).
  Re-check Bazaar's targetSdk requirement and bump when it ships
  (`android/variables.gradle`).
- **Native shell** (`src/native/lifecycle.ts`): status bar, splash hide,
  Android back button (modal close → cancel booster → pause/settings →
  home → double-press exit with toast), lifecycle pause/resume
  (gameplay paused, audio suspended, save persisted). No-op on web.
- **Save mirror** (`src/platform.ts`): same versioned envelope mirrored
  to Capacitor Preferences (survives WebView storage eviction + app
  updates); load picks newest parseable copy across localStorage
  primary/backup + mirror primary/backup, heals the rest (this is the
  localStorage→native migration), corrupt blobs preserved. Web QA hook:
  `window.__srSaveMirror`.
- **Bazaar IAP bridge** (`src/native/iap.ts` + `BazaarBillingPlugin.java`):
  catalogue in `src/native/config.ts` (coins_2500/7500/16000 consumable
  19/49/89k Toman, beginner_bundle 29k, remove_ads 49k, rush_pass 59k —
  contents still a user decision). Purchase/cancel/fail/already-owned,
  consume consumables + acknowledge entitlements after grant, restore
  entitlements, idempotent granting via persisted order ids
  (`processedOrders`). Web/dev mock (default success; steer with
  `window.__srMock = {iap:'cancel'|'fail', ownedSkus:[...]}`).
  Native without key: `not_configured`, grants nothing.
- **Tapsell ads bridge** (`src/native/ads.ts` + `TapsellAdsPlugin.java`):
  rewarded placements double_win / free_booster / free_green_bay /
  free_recovery — grant ONLY on confirmed reward; no-fill/failure grant
  nothing, consume no charge, toast, play continues. Interstitial:
  existing cadence (only after every 3rd win, never mid-game, suppressed
  by remove-ads); native shows real ad then launches level on any
  outcome; web keeps the labelled placeholder modal. Web mock default
  grant (`window.__srMock = {rewarded:'nofill'|'fail'}`).
- **Credentials file**: `android/app/src/main/res/values/monetisation.xml`
  (all empty = fail-safe) mirrored by constants in `src/native/config.ts`.
- Keystores gitignored (`*.jks`, `*.keystore`); none generated/committed.

## QA evidence

`qa.mjs` + `qa-results.json` (web mode, mock bridges): IAP
success/cancel/fail/restore, rewarded grant/no-fill, save
mirror migration/newer-wins/corrupt-heal, interstitial cadence +
remove-ads suppression, L8/L9/L10 zero disagreement + exact rebalanced
rewards (+406/+349/+497), 0 console/page/external errors.
APK: see "Build" below.

## Build

Toolchain on this VM had no Java/Android SDK; installed Temurin JDK 21 +
Android platform 36 + build-tools 37 + Gradle 9.8.2 under `/opt`
(ephemeral). Debug APK result recorded at the end of this file after the
Gradle run. On the user's Windows machine: install Android Studio
(JDK 21 bundled), open `android/`, let it sync, then
`npm run android:debug` or Build → Build APK(s). Release:
`npm run android:release` produces an unsigned AAB until signing is
configured (below).

## User-side blockers (exact next actions)

1. **Game name + app id** (Station Rush vs PulsePlay): decide, then
   one-line change in `capacitor.config.ts`, `src/native/config.ts`,
   `android/app/build.gradle` (applicationId) + final icon/logo art.
   App id is permanent after first Bazaar upload.
2. **Bazaar developer account**: register, create the app, create the
   six SKUs above with Toman prices, copy the RSA public key into
   `monetisation.xml` (`bazaar_public_key`), add Poolakey SDK +
   implement the TODO bodies in `BazaarBillingPlugin.java`, test in
   Bazaar sandbox/test flow on a real device.
3. **Tapsell publisher account**: create app + rewarded zone +
   interstitial zone, paste app key + zone ids into
   `monetisation.xml`, add Tapsell SDK + implement TODO bodies in
   `TapsellAdsPlugin.java`, declare AD_ID in the privacy form.
4. **Release keystore**: generate on the user's machine ONLY
   (`keytool -genkeypair -v -keystore release.jks -alias stationrush
   -keyalg RSA -keysize 2048 -validity 10000`), back it up offline with
   its passwords — losing it means never updating the app. Never commit
   it. Wire via `android/key.properties` (gitignored pattern) +
   signingConfigs in `android/app/build.gradle`.
5. **Pack/bundle/pass contents** decision (2,500/7,500/16,000 etc. are
   Pillowfort-invented, shown exactly in shop but unapproved).
6. **Real-device test**: install debug APK, play, check fps/touch/
   safe-area on a low-end Android; upgrade-install over existing save
   (no-reset check) before any submission.
7. **Store listing**: Persian title/description, screenshots (reuse
   `qa/ui-r6/fa/` matrix), icon 512×512 final art, feature graphic,
   privacy policy URL (required: ads + IAP), age rating questionnaire,
   data-safety/privacy declarations per current Bazaar requirements.
   No submission without explicit user go-ahead.

## Performance / size

dist 7.4 MB total; JS ~923 KB (gzip ~247 KB), CSS ~72 KB, UI sprites
~2.5 MB; debug APK 11.97 MB. First load: local files only, zero external requests
in web mode. WebView: three.js scene, devicePixelRatio handling as in
web build — verify frame rate on a low-end device (blocker 6); cap DPR
in stationScene if needed after device measurement, not before.

## APK build result

**Debug APK built successfully on this VM** (Temurin JDK 21, Gradle
9.8.2, AGP 9.4.1, compile/target SDK 36, min SDK 26):
`station-rush-debug-placeholder.apk`, **11,970,147 bytes**, sha256
`09de347361ba50269422cdc2ab92f83d6d3d661f3aa41c4610eddb9127a818bd`.
Verified with aapt/apksigner: package
`com.zingplay.stationrush.placeholder`, versionCode 1, versionName 1.0,
label "Station Rush (placeholder)", permissions INTERNET + VIBRATE only
(+ AndroidX dynamic-receiver permission), debug-signed (V2), web assets
bundled under `assets/public/`. Installability on a real device is NOT
verified (no device/emulator here) — blocker 6.

VM build notes (not needed on Windows/Android Studio): Java loopback
sockets reset in this sandbox without `-Djava.net.preferIPv4Stack=true`
(via JAVA_TOOL_OPTIONS); the egress MITM proxy breaks Gradle's Apache
HttpClient, so dependencies were fetched through a local HTTP Maven
mirror (init script in the VM Gradle home, not in the repo); build-tools
37 was copied to a local 36.0.0 slot for Capacitor library modules and
androidx.core pinned to 1.17.0 (1.19.x requires compileSdk 37).
