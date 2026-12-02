#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ZingPlay.BusRush.Editor
{
    /// <summary>
    /// T4.7 Automated in-code tests for Persian + Money, runnable in Unity batch mode via:
    /// -executeMethod ZingPlay.BusRush.Editor.T4Tests.RunAll
    /// </summary>
    public static class T4Tests
    {
        static int passed;
        static int failed;

        [MenuItem("ZingPlay/Run T4 Persian & Money Tests")]
        public static void RunAll()
        {
            passed = 0;
            failed = 0;

            Test1_PersianDigits();
            Test2_IapPricesExactToman();
            Test3_InterstitialRule();
            Test4_RewardedAdOncePerWatch();
            Test5_LanguageToggleFaEn();
            Test6_PlayerPrefsRoundTrip();
            Test7_ChestRollCoinsAndSkinRate();

            Debug.Log($"[T4Tests] SUMMARY: {passed} PASSED, {failed} FAILED");
            if (failed > 0)
                throw new Exception($"[T4Tests] {failed} test(s) FAILED.");
        }

        static void Assert(string name, bool condition, string detail = "")
        {
            if (condition)
            {
                passed++;
                Debug.Log($"TEST {name}: PASS");
            }
            else
            {
                failed++;
                Debug.LogError($"TEST {name}: FAIL ({detail})");
            }
        }

        static void Test1_PersianDigits()
        {
            string s1 = 1234567890.ToPersianDigits();
            string s2 = 49000.ToPersianDigits();
            bool ok = s1 == "۱۲۳۴۵۶۷۸۹۰" && s2 == "۴۹۰۰۰";
            Assert("all_displayed_numbers_use_persian_digits", ok, $"s1={s1}, s2={s2}");
        }

        static void Test2_IapPricesExactToman()
        {
            bool ok = Monetisation.GetPriceToman("remove_ads") == 49000
                   && Monetisation.GetPriceToman("coins_1000") == 19000
                   && Monetisation.GetPriceToman("coins_5000") == 49000
                   && Monetisation.GetPriceToman("bus_skin_gold") == 29000;
            Assert("iap_prices_exact_toman", ok);
        }

        static void Test3_InterstitialRule()
        {
            PlayerPrefs.DeleteAll();
            bool blockedMidGame = !Monetisation.CanShowInterstitial(3, GameState.Playing);
            bool blockedL1 = !Monetisation.CanShowInterstitial(1, GameState.Win);
            bool blockedL2 = !Monetisation.CanShowInterstitial(2, GameState.Win);
            bool allowedL3 = Monetisation.CanShowInterstitial(3, GameState.Win);
            bool allowedL6 = Monetisation.CanShowInterstitial(6, GameState.Win);
            bool allowedL9 = Monetisation.CanShowInterstitial(9, GameState.Win);
            bool blockedL4 = !Monetisation.CanShowInterstitial(4, GameState.Win);
            Assert("interstitial_blocked_midgame_and_only_every_3rd_level",
                blockedMidGame && blockedL1 && blockedL2 && allowedL3 && allowedL6 && allowedL9 && blockedL4);
        }

        static void Test4_RewardedAdOncePerWatch()
        {
            int count = 0;
            Monetisation.ShowRewarded("extra_life", () => count++);
            Assert("rewarded_ad_grants_once_per_watch", count == 1, $"count={count}");
        }

        static void Test5_LanguageToggleFaEn()
        {
            PlayerPrefs.DeleteAll();
            Localization.Current = AppLanguage.FA;
            string faPlay = Localization.Get("play");
            string faWin = Localization.Get("win");
            Localization.Toggle();
            string enPlay = Localization.Get("play");
            string enWin = Localization.Get("win");
            bool ok = faPlay == "بزن بریم!" && faWin == "آفرین!" && enPlay == "Play!" && enWin == "Well Done!";
            Assert("language_toggle_switches_fa_en", ok, $"fa={faPlay}/{faWin}, en={enPlay}/{enWin}");
        }

        static void Test6_PlayerPrefsRoundTrip()
        {
            PlayerPrefs.DeleteAll();
            CoinManager.SetCoins(777);
            CoinManager.SetUnlockedLevel(15);
            CollectionManager.UnlockDriver(4);
            PlayerPrefs.Save();

            bool ok = CoinManager.GetCoins() == 777
                   && CoinManager.GetUnlockedLevel() == 15
                   && CollectionManager.OwnsDriver(4);
            Assert("playerprefs_roundtrip_coins_level_collections", ok);
        }

        static void Test7_ChestRollCoinsAndSkinRate()
        {
            var rng = new System.Random(42);
            int skinWins = 0;
            const int trials = 1000;
            bool allCoinsOk = true;
            for (int i = 0; i < trials; i++)
            {
                PlayerPrefs.DeleteAll();
                var (coins, skinId) = Monetisation.RollChestReward(rng);
                if (coins != 100) allCoinsOk = false;
                if (skinId >= 2) skinWins++;
            }
            float rate = (float)skinWins / trials;
            Debug.Log($"[T4Tests] Chest roll observed skin rate: {skinWins}/{trials} ({rate:P1})");
            Assert("chest_roll_grants_coins_and_skin_chance",
                allCoinsOk && skinWins > 150 && skinWins < 350,
                $"allCoinsOk={allCoinsOk}, skinWins={skinWins}/{trials}");
        }
    }
}
#endif
