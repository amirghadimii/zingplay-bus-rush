# Rebrand — PulsePlay / ایستگاه اتوبوس (2026-12-12)

User decision: «PulsePlay اسم کمپانی باشه، ایستگاه اتوبوس اسمش»
Company: **PulsePlay**. Game: **ایستگاه اتوبوس** (EN: Bus Station).
Supersedes ZingPlay brand + Station Rush/PulsePlay name-pending state.

## Applied
- Package: `com.pulseplay.busstation` (capacitor.config.ts,
  src/native/config.ts APP_ID/APP_NAME/COMPANY_NAME,
  android/app/build.gradle namespace+applicationId, strings.xml
  app_name/title = ایستگاه اتوبوس, package_name/custom_url_scheme,
  Java sources moved to com/pulseplay/busstation).
- Splash + home: PULSEPLAY eyebrow (already present), title
  ایستگاه اتوبوس (FA, real UI text) / Bus Station (EN), home ribbon
  «سفر به ۹ شهر ایران», slogan «یه لمس، یه دنیا لذت» /
  "One Tap. Instant Joy." (EN slogan corrected from "One Tap, Pure Joy").
- EN "Rush Pass" renamed "Season Pass" (SKU id rush_pass unchanged).
- Store pack qa/publish/: title ایستگاه اتوبوس, developer PulsePlay,
  package noted; privacy policy + release checklist updated;
  store screenshots 01-splash/02-home regenerated with new title.
  Icon-512 + feature graphic contain no text — unchanged (viewed).
- Save compatibility: localStorage/Preferences key
  `station_rush_save_v1` intentionally UNCHANGED; old blob loads
  (QA seeded coins 7777 / level 15, kept). NOTE: new package name
  installs as a SEPARATE app on device — old placeholder build's
  on-device save does not carry over automatically.
- Intentionally kept old-name occurrences: historical qa/ evidence,
  README master-prompt path reference, internal save key + SKU ids,
  repo/folder names. Player-visible + publish-facing: clean
  (grep ZingPlay/Station Rush over src/index/configs/publish = 0).

## QA (qa.mjs, qa-results.json) 9/9 PASS
Splash/home screenshots 412×915 viewed personally (new title/company
visible); old-save load; L8/L9/L10 exact +406/+349/+497,
disagreement 0; console/page/external errors 0; tsc strict 0;
web build passes.

## APK — real Gradle build (no asset swap)
Previous daemon-dispatch failure fixed by `--no-daemon` single-use
build + local Maven mirror restarted (~/toolchain, outside repo):
BUILD SUCCESSFUL 6m50s, 202 tasks.
`qa/clean-roofs/station-rush-debug-latest.apk` (overwrite):
19,829,801 bytes, sha256
0f7d215b45810563ad1b8a07e2c7cb26cdac557fc2f8185735482509b9650bd1.
aapt: package com.pulseplay.busstation, versionCode 1, versionName 1.0,
label ایستگاه اتوبوس, launchable com.pulseplay.busstation.MainActivity,
min SDK 26, target/compile 36. apksigner verify OK (Android Debug V2).
Bundled index.html carries new title. Device install not tested here.
