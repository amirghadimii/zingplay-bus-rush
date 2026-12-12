# SDK integration — real Tapsell Plus + Poolakey (2026-12-11)

User order: «بعد هم تپسل اینارو اضافه کن». The Phase 4 fail-safe stubs
are now real SDK integrations. Keys still come from
`android/app/src/main/res/values/monetisation.xml` — all empty, so the
bridges still return `not_configured`, never initialise the SDKs, and
grant nothing. No real keys, no real payment, no ad account used.

## SDKs integrated

| SDK | Coordinate | Version | Source |
|---|---|---|---|
| Tapsell Plus (Android native) | `ir.tapsell.plus:tapsell-plus-sdk-android` | **2.3.3** (09 Sep 2025; bundles tapsell-sdk 4.9.13) | Maven Central; Tapsell Plus native changelog at docs.tapsell.ir |
| Poolakey (Cafe Bazaar billing) | `com.github.cafebazaar.Poolakey:poolakey` | **2.3.0** (latest successful JitPack build) | JitPack; cafebazaar/Poolakey GitHub + wiki |
| Kotlin stdlib (Poolakey callback DSL compile dep; POM declares it runtime-only) | `org.jetbrains.kotlin:kotlin-stdlib` | 1.9.24 | Maven Central |

JitPack repository added to `android/build.gradle` (allprojects).
Explicit R8 keeps for both SDKs added to `android/app/proguard-rules.pro`
(consumer rules also ship inside both AARs).

API signatures were verified against the published AARs (`javap` on
classes.jar), not from memory:
- Tapsell: `TapsellPlus.initialize(Context, String, TapsellPlusInitListener)`,
  `requestRewardedVideoAd/requestInterstitialAd(Activity, String zoneId,
  AdRequestCallback)`, `showRewardedVideoAd/showInterstitialAd(Activity,
  String responseId, AdShowListener)`; `AdRequestCallback.response(
  TapsellPlusAdModel)/error(String)`; `AdShowListener.onOpened/onClosed/
  onRewarded(TapsellPlusAdModel)`, `onError(TapsellPlusErrorModel)`.
- Poolakey: `new Payment(Context, new PaymentConfiguration(
  new SecurityCheck.Enable(rsaKey)))`, `connect`, `purchaseProduct(
  ActivityResultRegistry, PurchaseRequest(productId, payload,
  dynamicPriceToken), callback)`, `consumeProduct(purchaseToken, cb)`,
  `getPurchasedProducts(cb)`; Kotlin DSL callbacks driven from Java via
  `kotlin.jvm.functions` lambdas returning `Unit.INSTANCE`.

## Bridge method → SDK call checklist

Tapsell (`TapsellAdsPlugin.java`):
- `load()`/`preload()` → `TapsellPlus.initialize` once (only if keys
  set) + warm one rewarded + one interstitial (`request*`, cache
  responseId).
- `showRewarded` → cached or `requestRewardedVideoAd(zone_rewarded)` →
  `showRewardedVideoAd(responseId)`; resolve `granted` **only** in
  `onRewarded`; request `error` → `no_fill`; `onError`/close-without-
  reward → `failed`. Double-resolve guarded.
- `showInterstitial` → same with interstitial zone; resolve `shown` on
  `onClosed` (JS launches the level after the ad), `no_fill` on request
  error, `failed` on show error. Cadence/remove-ads stay in JS.
- Empty key/zones → `not_configured`, SDK never initialised.

Bazaar (`BazaarBillingPlugin.java`):
- Lazy `Payment` + `connect` (queued callers, state checked via
  `Connection.getState()`), disconnect in `handleOnDestroy`.
- `purchase` → `getPurchasedProducts` already-owned check first
  (entitlement → `already_owned`; consumable owned-unconsumed →
  `success` with existing orderId for JS idempotent grant + consume),
  else `purchaseProduct(registry, PurchaseRequest(sku, "", null))`;
  `purchaseSucceed` → `success` + orderId; `purchaseCanceled` →
  `cancelled`; `purchaseFailed` → `failed`; `failedToBeginFlow` →
  `unavailable` for `BazaarNotFoundException`, else `failed`.
- `consume` → `consumeProduct(purchaseToken)`; token remembered from
  purchase/query in SharedPreferences (JS contract is sku+orderId),
  re-looked-up via `getPurchasedProducts` if unknown.
- `acknowledge` → ok: Poolakey/Bazaar has no acknowledge call;
  entitlements stay owned, JS persists entitlement + orderId.
- `queryOwned` → `getPurchasedProducts` → `[{sku, orderId}]`.
- Empty RSA key → `not_configured`, SDK never constructed.

Manifest (SDK merge, no manual edits): Tapsell adds
`ACCESS_NETWORK_STATE`, `com.google.android.gms.permission.AD_ID`;
Poolakey adds `com.farsitel.bazaar.permission.PAY_THROUGH_BAZAAR`,
`<queries>` for Bazaar packages, and its `BillingReceiver`.
Transitive tapsell-sdk also brings `WAKE_LOCK`, `ACCESS_WIFI_STATE`,
`CHANGE_WIFI_STATE`. Declare AD_ID in the Bazaar privacy form.

## Build evidence

Debug APK rebuilt on this VM (JDK 21, Gradle 9.8.2, AGP 9.4.1,
compile/target SDK 36, min 26; local HTTP Maven mirror init script
outside the repo, same VM workaround as Phase 4):
`station-rush-debug-sdk.apk`, **17,360,932 bytes** (Phase 4 stub APK was
11,970,147; +5,390,785 for both SDKs + transitive deps),
sha256 `8db84215349e7fd9bf70de818bca46f5e4ad6ab581aedabb13ffd88954fa8818`.
aapt: package `com.zingplay.stationrush.placeholder`, v1/1.0, SDK
26/36. Permissions: INTERNET, VIBRATE, ACCESS_NETWORK_STATE, AD_ID,
PAY_THROUGH_BAZAAR, WAKE_LOCK, ACCESS_WIFI_STATE, CHANGE_WIFI_STATE
(+ AndroidX dynamic-receiver). apksigner: debug V2 verified.
`ir/tapsell/plus/TapsellPlus` + `ir/cafebazaar/poolakey/Payment`
present in dex. Installability/device behaviour NOT verified (no
device/emulator here).

## QA

- `npm run typecheck` (tsc strict) 0 errors; `npm run build` passes.
- Web regression harness `qa.mjs` (Phase 4 harness, mock bridges):
  **28/28 PASS** — IAP mock success/cancel/fail/restore, rewarded
  grant/no-fill, save mirror, interstitial cadence + remove-ads
  suppression, L8/L9/L10 disagreement 0/0/0 (1,043/882/1,088 samples),
  rewards exact +406/+349/+497, 0 console/page/external errors.
  (`qa-results.json` alongside.)
- Native paths with empty keys are fail-safe by construction
  (configured() gate before any SDK construction/init) and compile
  against the real SDKs; live ad/purchase flows need user keys +
  device (below) — not claimed as tested.

## Remaining user-side steps (exact)

1. **Tapsell**: create publisher account + app; create one rewarded
   zone + one interstitial zone; paste app key + both zone ids into
   `monetisation.xml` (`tapsell_app_key`, `tapsell_zone_rewarded`,
   `tapsell_zone_interstitial`). Declare AD_ID in privacy form.
2. **Bazaar**: developer account; register app; create 6 SKUs
   (`coins_2500` 19,000 T, `coins_7500` 49,000 T, `coins_16000`
   89,000 T consumable; `beginner_bundle` 29,000 T, `remove_ads`
   49,000 T, `rush_pass` 59,000 T entitlement); paste RSA public key
   into `monetisation.xml` (`bazaar_public_key`).
3. **Name/app id** decision before first upload (permanent after).
4. **Release keystore** on the user's machine only, backed up offline.
5. **Device sandbox test script**: install debug APK with keys filled;
   rewarded double-win (grant only after full watch; skip = no grant),
   free booster/green-bay/recovery, interstitial after 3rd win +
   remove-ads suppression; Bazaar test purchase each SKU (success,
   cancel, already-owned entitlement, consumable re-buy after consume,
   restore on reinstall), airplane-mode/no-Bazaar-app failure paths.
6. Pack/bundle/pass contents decision; store listing + privacy policy.
