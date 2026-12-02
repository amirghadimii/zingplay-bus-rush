using UnityEngine;

namespace ZingPlay.BusRush
{
    /// <summary>
    /// Monetisation stubs — v1. Real SDKs are wired in T4, never before the core loop works.
    /// Iran: Cafe Bazaar IAP + Tapsell/Adivery. Global: AdMob + Google Play IAP.
    /// Prices Iran: remove-ads 49,000 T, coins 19,000 / 49,000 T. Global: remove-ads $2.99.
    /// </summary>
    public static class Monetisation
    {
        public static bool AdsRemoved => PlayerPrefs.GetInt("zingplay_no_ads", 0) == 1;

        public static void ShowRewarded(string placement, System.Action onReward)
        {
            Debug.Log("[ZingPlay] Rewarded requested: " + placement + " (stub — wire Tapsell/AdMob in T4)");
            onReward?.Invoke();
        }

        public static void ShowInterstitialIfAllowed(int levelsSinceLastAd)
        {
            if (AdsRemoved) return;
            if (levelsSinceLastAd < 3) return;
            Debug.Log("[ZingPlay] Interstitial (stub)");
        }

        public static void BuyRemoveAds()
        {
            Debug.Log("[ZingPlay] BuyRemoveAds (stub — wire Bazaar IAP in T4)");
        }
    }
}
