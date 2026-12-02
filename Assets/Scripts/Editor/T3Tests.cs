#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ZingPlay.BusRush.Editor
{
    /// <summary>
    /// T3.7 Automated in-code tests for Levels + Meta, runnable in Unity batch mode via:
    /// -executeMethod ZingPlay.BusRush.Editor.T3Tests.RunAll
    /// </summary>
    public static class T3Tests
    {
        static int passed;
        static int failed;

        [MenuItem("ZingPlay/Run T3 Levels & Meta Tests")]
        public static void RunAll()
        {
            passed = 0;
            failed = 0;

            Test1_Level1Config();
            Test2_Level12Config();
            Test3_Level27Config();
            Test4_SpawnInterval();
            Test5_VipPays25Coins();
            Test6_TimerExpiryTriggersLose();
            Test7_DailyRewardDay1AndDay7();
            Test8_ChestEvery5thLevel();

            Debug.Log($"[T3Tests] SUMMARY: {passed} PASSED, {failed} FAILED");
            if (failed > 0)
                throw new Exception($"[T3Tests] {failed} test(s) FAILED.");
        }

        static GameManager SetupRig(int level)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            PlayerPrefs.DeleteAll();
            var gmGO = new GameObject("GameManager");
            var gm = gmGO.AddComponent<GameManager>();
            gm.SendMessage("Awake");
            gm.StartLevel(level);
            return gm;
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

        static void Test1_Level1Config()
        {
            bool ok = LevelManager.GetColorCountForLevel(1) == 2
                   && LevelManager.GetTargetForLevel(1) == 8
                   && !LevelManager.HasVIP(1)
                   && !LevelManager.HasTimer(1);
            Assert("level_1_config", ok);
        }

        static void Test2_Level12Config()
        {
            bool ok = LevelManager.GetColorCountForLevel(12) == 3
                   && LevelManager.GetTargetForLevel(12) == 12
                   && LevelManager.HasVIP(12)
                   && !LevelManager.HasTimer(12);
            Assert("level_12_config", ok);
        }

        static void Test3_Level27Config()
        {
            bool ok = LevelManager.GetColorCountForLevel(27) == 4
                   && LevelManager.GetTargetForLevel(27) == 16
                   && LevelManager.HasVIP(27)
                   && LevelManager.HasTimer(27);
            Assert("level_27_config", ok);
        }

        static void Test4_SpawnInterval()
        {
            float l1 = LevelManager.GetSpawnIntervalForLevel(1);
            float l50 = LevelManager.GetSpawnIntervalForLevel(50);
            bool ok = Mathf.Approximately(l1, 1.6f) && Mathf.Approximately(l50, 0.7f);
            Assert("spawn_interval_level1_1_6s_level50_0_7s", ok, $"l1={l1}, l50={l50}");
        }

        static void Test5_VipPays25Coins()
        {
            var gm = SetupRig(11);
            int startCoins = gm.Coins;
            gm.OnPassengerBoarded(PassengerColor.Red, 25);
            Assert("vip_pays_25_coins", gm.Coins == startCoins + 25, $"coins={gm.Coins}");
        }

        static void Test6_TimerExpiryTriggersLose()
        {
            var gm = SetupRig(26);
            gm.TickTimer(61f);
            Assert("timer_expiry_triggers_lose", gm.State == GameState.Lose && gm.TimeRemaining <= 0f,
                $"state={gm.State}, time={gm.TimeRemaining}");
        }

        static void Test7_DailyRewardDay1AndDay7()
        {
            PlayerPrefs.DeleteAll();
            int day1 = DailyRewardManager.ClaimToday();
            bool day1Ok = day1 == 100 && !DailyRewardManager.LastClaimGrantedChest;

            // Simulate Day 6 already claimed yesterday -> Day 7 claim today
            PlayerPrefs.SetInt("zingplay_streak", 6);
            PlayerPrefs.SetString("zingplay_last_claim", DateTime.Now.Date.AddDays(-1).ToString("yyyy-MM-dd"));
            int day7 = DailyRewardManager.ClaimToday();
            bool day7Ok = day7 >= 500 && DailyRewardManager.LastClaimGrantedChest;

            Assert("daily_reward_day1_100_day7_500_plus_chest", day1Ok && day7Ok,
                $"day1={day1}, day7={day7}, chest={DailyRewardManager.LastClaimGrantedChest}");
        }

        static void Test8_ChestEvery5thLevel()
        {
            var gm4 = SetupRig(4);
            for (int i = 0; i < 8; i++) gm4.OnPassengerBoarded(PassengerColor.Red, 10);
            bool noChestOn4 = !gm4.LastWinGrantedChest;

            var gm5 = SetupRig(5);
            for (int i = 0; i < 8; i++) gm5.OnPassengerBoarded(PassengerColor.Red, 10);
            bool chestOn5 = gm5.LastWinGrantedChest && CollectionManager.OwnsDriver(2);

            Assert("chest_granted_after_every_5th_level", noChestOn4 && chestOn5,
                $"noChestOn4={noChestOn4}, chestOn5={chestOn5}");
        }
    }
}
#endif
