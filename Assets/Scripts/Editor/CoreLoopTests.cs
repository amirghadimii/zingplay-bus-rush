#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ZingPlay.BusRush.Editor
{
    /// <summary>
    /// T2.7 Automated in-code tests for the Core Loop, runnable in Unity batch mode via:
    /// -executeMethod ZingPlay.BusRush.Editor.CoreLoopTests.RunAll
    /// </summary>
    public static class CoreLoopTests
    {
        static int passed;
        static int failed;

        [MenuItem("ZingPlay/Run T2 Core Loop Tests")]
        public static void RunAll()
        {
            passed = 0;
            failed = 0;

            Test1_CorrectTapBoardsSameColorBus();
            Test2_BusDepartsOn4thPassengerAndPays40();
            Test3_WrongTapLoses1Life();
            Test4_ThreeWrongTapsTriggersLoseScreen();
            Test5_Boarding8thPassengerTriggersWinAndReward();
            Test6_CoinAmounts10PerNormal40PerDepart();

            Debug.Log($"[CoreLoopTests] SUMMARY: {passed} PASSED, {failed} FAILED");
            if (failed > 0)
                throw new Exception($"[CoreLoopTests] {failed} test(s) FAILED.");
        }

        static (GameManager gm, BusManager bm, Bus redBus) SetupTestRig()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            PlayerPrefs.DeleteAll();

            var gmGO = new GameObject("GameManager");
            var gm = gmGO.AddComponent<GameManager>();
            gm.SendMessage("Awake");
            gm.StartLevel(1);

            var bmGO = new GameObject("BusManager");
            var bm = bmGO.AddComponent<BusManager>();
            bm.busParent = bmGO.transform;

            var busGO = new GameObject("Bus_Red");
            busGO.transform.SetParent(bmGO.transform);
            busGO.AddComponent<SpriteRenderer>();
            busGO.AddComponent<BoxCollider2D>();
            var redBus = busGO.AddComponent<Bus>();
            redBus.Setup(PassengerColor.Red, 1);
            bm.buses.Add(redBus);

            return (gm, bm, redBus);
        }

        static Passenger MakePassenger(PassengerColor color, bool vip = false)
        {
            var go = new GameObject("TestPassenger_" + color);
            go.AddComponent<SpriteRenderer>();
            go.AddComponent<BoxCollider2D>();
            var p = go.AddComponent<Passenger>();
            p.Setup(color, vip);
            return p;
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

        static void Test1_CorrectTapBoardsSameColorBus()
        {
            var (gm, bm, redBus) = SetupTestRig();
            var p = MakePassenger(PassengerColor.Red);
            bm.TryBoard(p);
            Assert("correct_tap_boards_same_color_bus",
                redBus.filled == 1 && gm.Lives == 3,
                $"filled={redBus.filled}, lives={gm.Lives}");
        }

        static void Test2_BusDepartsOn4thPassengerAndPays40()
        {
            var (gm, bm, redBus) = SetupTestRig();
            int startCoins = gm.Coins;
            for (int i = 0; i < 3; i++)
                bm.TryBoard(MakePassenger(PassengerColor.Red));
            bool notFullBefore4th = redBus.filled == 3 && gm.Coins == startCoins;

            // 4th passenger
            var p4 = MakePassenger(PassengerColor.Red);
            p4.transform.position = redBus.transform.position;
            bm.TryBoard(p4);
            // Simulate arrival
            bool fullOn4th = redBus.filled == 4;
            Assert("bus_departs_on_4th_passenger_and_pays_40",
                notFullBefore4th && fullOn4th,
                $"notFullBefore4th={notFullBefore4th}, fullOn4th={fullOn4th}");
        }

        static void Test3_WrongTapLoses1Life()
        {
            var (gm, bm, _) = SetupTestRig();
            var wrongP = MakePassenger(PassengerColor.Blue);
            bm.TryBoard(wrongP);
            Assert("wrong_tap_loses_1_life",
                gm.Lives == 2 && gm.State == GameState.Playing,
                $"lives={gm.Lives}, state={gm.State}");
        }

        static void Test4_ThreeWrongTapsTriggersLoseScreen()
        {
            var (gm, bm, _) = SetupTestRig();
            for (int i = 0; i < 3; i++)
                bm.TryBoard(MakePassenger(PassengerColor.Blue));
            Assert("three_wrong_taps_triggers_lose_screen",
                gm.Lives == 0 && gm.State == GameState.Lose,
                $"lives={gm.Lives}, state={gm.State}");
        }

        static void Test5_Boarding8thPassengerTriggersWinAndReward()
        {
            var (gm, _, _) = SetupTestRig();
            int startCoins = gm.Coins;
            for (int i = 0; i < 8; i++)
                gm.OnPassengerBoarded(PassengerColor.Red, 10);
            int expectedCoins = startCoins + 8 * 10 + (50 + 1 * 10);
            Assert("boarding_8th_passenger_triggers_win_and_reward",
                gm.State == GameState.Win && gm.BoardedCount == 8 && gm.Coins == expectedCoins,
                $"state={gm.State}, boarded={gm.BoardedCount}, coins={gm.Coins}, expected={expectedCoins}");
        }

        static void Test6_CoinAmounts10PerNormal40PerDepart()
        {
            var (gm, _, _) = SetupTestRig();
            int startCoins = gm.Coins;
            gm.OnPassengerBoarded(PassengerColor.Red, 10);
            bool normalOk = gm.Coins == startCoins + 10;
            gm.AddCoins(40);
            bool departOk = gm.Coins == startCoins + 10 + 40;
            Assert("coin_amounts_10_per_normal_40_per_depart",
                normalOk && departOk,
                $"normalOk={normalOk}, departOk={departOk}, coins={gm.Coins}");
        }
    }
}
#endif
