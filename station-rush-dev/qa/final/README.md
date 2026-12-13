# Final debug APK — 2026-12-13

Owner approved build 2026-12-13 00:52 Tehran. Built locally:
`npm run build` → `npx cap sync android` → Gradle 9.8.2 `assembleDebug`
(JDK 21, AGP 9.4.1, local Maven mirror). First Gradle run was cut by a
runtime restart mid-package (truncated APK, discarded); rerun
BUILD SUCCESSFUL in 1m 58s.

## Verification

- File: `bus-station-final-debug.apk` (gitignored binary, this folder)
- Size: **19,879,134 bytes**
- sha256: `5bee28e06b1d76587e0e7bc1e3d131caddd71c8dd630d71963efeefc8c8052e5`
- Package: `com.pulseplay.busstation`, versionCode 1, versionName 1.0
- Label: ایستگاه اتوبوس; minSdk 26, targetSdk 36, compileSdk 36
- Permissions: INTERNET, VIBRATE, ACCESS_NETWORK_STATE
- apksigner verify: OK (debug-signed)
- Web assets bundled: 102 files under `assets/public/` incl. index.html
- Tapsell: app key + rewarded + interstitial zones filled in
  monetisation.xml and present in APK resources (values not echoed);
  bazaar_public_key still EMPTY (Bazaar IAP inactive)

Includes all fronts through HEAD 50a84b2 (UI fixes, pooling/optimisation,
city architecture, daily art, seasons/theme packs/event skins, pro
challenge tuning, splash minibus on loading line).

Known gaps carried: L60/L90 careful-policy jam, full 90 sweep not run,
gameplay dead band/toast still visible, L90 draw calls 2887.
Install on real device not verified here — owner phone test next.
