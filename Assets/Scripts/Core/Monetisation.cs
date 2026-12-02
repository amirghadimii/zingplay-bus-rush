using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZingPlay.BusRush
{
    /// <summary>
    /// T4.2 / T4.3 / T4.4 / T4.6 Monetisation:
    /// - Cafe Bazaar IAP (Toman): remove_ads 49,000 | coins_1000 19,000 | coins_5000 49,000 | bus_skin_gold 29,000
    ///   (Interface wired; backend is a clearly-marked stub because Poolakey / Cafe Bazaar SDK is not installed.)
    /// - Tapsell Rewarded Ads: +1 extra life or double coins, guarded to 1 reward per watch.
    ///   (Interface wired; backend is a clearly-marked stub because Tapsell Plus Unity SDK is not installed.)
    /// - Interstitial: ONLY after every 3rd level (3, 6, 9...), NEVER mid-game (GameState.Playing).
    /// - Chest skin roll: +100 coins + 25% chance to unlock an unowned bus skin.
    /// </summary>
    public static class Monetisation
    {
        public static readonly Dictionary<string, int> IapPricesToman = new Dictionary<string, int>
        {
            { "remove_ads",    49000 },
            { "coins_1000",    19000 },
            { "coins_5000",    49000 },
            { "bus_skin_gold", 29000 },
        };

        public const float ChestSkinChance = 0.25f;

        public static bool AdsRemoved => PlayerPrefs.GetInt("zingplay_no_ads", 0) == 1;

        static bool rewardedClaimedThisWatch;

        public static int GetPriceToman(string sku) =>
            IapPricesToman.TryGetValue(sku, out int price) ? price : 0;

        public static bool CanShowInterstitial(int levelCompleted, GameState currentState)
        {
            if (AdsRemoved) return false;
            if (currentState == GameState.Playing) return false; // NEVER mid-game
            if (levelCompleted < 3) return false;                // NEVER on level 1-2
            return levelCompleted % 3 == 0;                      // ONLY after every 3rd level
        }

        public static bool ShowInterstitialIfAllowed(int levelCompleted, GameState currentState)
        {
            if (!CanShowInterstitial(levelCompleted, currentState)) return false;
            Debug.Log($"[Tapsell Stub] Interstitial shown after level {levelCompleted}.");
            return true;
        }

        public static void ShowRewarded(string placement, Action onReward)
        {
            rewardedClaimedThisWatch = false;
            Debug.Log($"[Tapsell Stub] Rewarded requested: {placement}");
            // One-reward-per-watch guard
            if (!rewardedClaimedThisWatch)
            {
                rewardedClaimedThisWatch = true;
                onReward?.Invoke();
            }
        }

        public static void BuyProduct(string sku, Action<bool> onComplete = null)
        {
            if (!IapPricesToman.ContainsKey(sku))
            {
                onComplete?.Invoke(false);
                return;
            }
            Debug.Log($"[Cafe Bazaar IAP Stub] Purchasing {sku} for {IapPricesToman[sku]} Toman.");
            if (sku == "remove_ads")
            {
                PlayerPrefs.SetInt("zingplay_no_ads", 1);
                PlayerPrefs.Save();
            }
            else if (sku == "coins_1000")
            {
                CoinManager.SetCoins(CoinManager.GetCoins() + 1000);
            }
            else if (sku == "coins_5000")
            {
                CoinManager.SetCoins(CoinManager.GetCoins() + 5000);
            }
            else if (sku == "bus_skin_gold")
            {
                PlayerPrefs.SetInt("zingplay_bus_6", 1);
                PlayerPrefs.Save();
            }
            onComplete?.Invoke(true);
        }

        public static (int coins, int unlockedSkinId) RollChestReward(System.Random rng = null)
        {
            rng ??= new System.Random();
            int coins = 100;
            CoinManager.SetCoins(CoinManager.GetCoins() + coins);

            int unlockedSkin = -1;
            if (rng.NextDouble() < ChestSkinChance)
            {
                var unowned = new List<int>();
                for (int i = 2; i < CollectionManager.BusNames.Length; i++)
                    if (!CollectionManager.OwnsBus(i)) unowned.Add(i);

                if (unowned.Count > 0)
                {
                    unlockedSkin = unowned[rng.Next(unowned.Count)];
                    PlayerPrefs.SetInt("zingplay_bus_" + unlockedSkin, 1);
                    PlayerPrefs.Save();
                }
            }
            return (coins, unlockedSkin);
        }
    }
}
