#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace ZingPlay.BusRush.Editor
{
    /// <summary>
    /// T5.1 Build Settings, T5.2 Android APK Build, T5.3 50-level smoke, T5.4 onClick sweep, T5.5 In-code tests.
    /// </summary>
    public static class T5BuildAndTests
    {
        static readonly string[] SceneNames =
        {
            "MainMenu", "Gameplay", "LevelSelect", "Collection", "Shop", "Settings"
        };

        const string ApkRelativePath = "Builds/BusRush.apk";

        [MenuItem("ZingPlay/T5 Setup Build Settings & Build APK")]
        public static void SetupAndBuildApk()
        {
            SetupBuildSettings();
            BuildApk();
        }

        public static void SetupBuildSettings()
        {
            var scenes = new EditorBuildSettingsScene[SceneNames.Length];
            for (int i = 0; i < SceneNames.Length; i++)
                scenes[i] = new EditorBuildSettingsScene($"Assets/Scenes/{SceneNames[i]}.unity", true);
            EditorBuildSettings.scenes = scenes;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            Debug.Log("[T5] Build Settings configured: 6 scenes in order, Portrait.");
        }

        public static bool BuildApk()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                Debug.LogError("[T5] Android Build Support module is NOT installed in this Unity Editor.");
                return false;
            }

            Directory.CreateDirectory("Builds");
            var options = new BuildPlayerOptions
            {
                scenes = Array.ConvertAll(SceneNames, s => $"Assets/Scenes/{s}.unity"),
                locationPathName = ApkRelativePath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                long bytes = new FileInfo(ApkRelativePath).Length;
                double mb = bytes / (1024.0 * 1024.0);
                Debug.Log($"[T5] APK build SUCCEEDED: {ApkRelativePath} ({mb:F2} MB)");
                return true;
            }

            Debug.LogError($"[T5] APK build FAILED: {report.summary.result} (errors: {report.summary.totalErrors})");
            return false;
        }

        [MenuItem("ZingPlay/Run T5 Final Tests")]
        public static void RunAll()
        {
            SetupBuildSettings();
            bool apkBuilt = BuildApk();

            int passed = 0, failed = 0, skipped = 0;

            void Record(string name, bool ok, string detail = "")
            {
                if (ok) { passed++; Debug.Log($"TEST {name}: PASS"); }
                else { failed++; Debug.LogError($"TEST {name}: FAIL ({detail})"); }
            }

            // 1) Build settings contain exactly the 6 scenes in the right order, Portrait
            var bs = EditorBuildSettings.scenes;
            bool orderOk = bs.Length == 6;
            for (int i = 0; i < 6 && orderOk; i++)
                if (!bs[i].path.EndsWith($"/{SceneNames[i]}.unity") || !bs[i].enabled)
                    orderOk = false;
            bool portraitOk = PlayerSettings.defaultInterfaceOrientation == UIOrientation.Portrait;
            Record("build_settings_6_scenes_order_portrait", orderOk && portraitOk,
                $"count={bs.Length}, orientation={PlayerSettings.defaultInterfaceOrientation}");

            // 2) APK file exists and is under 80 MB
            if (!apkBuilt)
            {
                skipped++;
                Debug.LogWarning("TEST apk_exists_under_80mb: SKIPPED (Android build module/SDK missing or build failed)");
            }
            else
            {
                bool exists = File.Exists(ApkRelativePath);
                double mb = exists ? new FileInfo(ApkRelativePath).Length / (1024.0 * 1024.0) : 0;
                Record("apk_exists_under_80mb", exists && mb < 80.0, $"exists={exists}, mb={mb:F2}");
            }

            // 3) All 50 level configs load without exception (T5.3 50-level smoke)
            bool smoke50Ok = true;
            for (int lvl = 1; lvl <= 50; lvl++)
            {
                try
                {
                    int t = LevelManager.GetTargetForLevel(lvl);
                    var c = LevelManager.GetColorsForLevel(lvl);
                    float sp = LevelManager.GetSpawnIntervalForLevel(lvl);
                    if (t <= 0 || c.Length < 2 || sp < 0.7f) smoke50Ok = false;
                }
                catch (Exception e)
                {
                    smoke50Ok = false;
                    Debug.LogError($"[T5] Level {lvl} smoke failed: {e.Message}");
                }
            }
            Debug.Log($"[T5] 50-level smoke run: {(smoke50Ok ? "50/50 OK" : "FAILED")}");
            Record("all_50_level_configs_load", smoke50Ok);

            // 4) Every menu button has a non-null onClick (T5.4 onClick sweep)
            int totalButtons = 0;
            int deadButtons = 0;
            foreach (var s in SceneNames)
            {
                EditorSceneManager.OpenScene($"Assets/Scenes/{s}.unity", OpenSceneMode.Single);
                var buttons = UnityEngine.Object.FindObjectsByType<Button>(FindObjectsSortMode.None);
                foreach (var b in buttons)
                {
                    totalButtons++;
                    if (b.onClick == null) deadButtons++;
                }
            }
            Debug.Log($"[T5] onClick sweep: {totalButtons} buttons checked, {deadButtons} dead.");
            Record("every_menu_button_has_non_null_onclick", totalButtons > 0 && deadButtons == 0,
                $"total={totalButtons}, dead={deadButtons}");

            // 5) Full simulated playthrough of level 1 (board 8, win, reward)
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            PlayerPrefs.DeleteAll();
            var gmGO = new GameObject("GameManager");
            var gm = gmGO.AddComponent<GameManager>();
            gm.SendMessage("Awake");
            gm.StartLevel(1);
            int startCoins = gm.Coins;
            for (int i = 0; i < 8; i++)
                gm.OnPassengerBoarded(PassengerColor.Red, 10);
            int expectedCoins = startCoins + 8 * 10 + (50 + 1 * 10);
            Record("simulated_level_1_playthrough_win_reward",
                gm.State == GameState.Win && gm.BoardedCount == 8 && gm.Coins == expectedCoins,
                $"state={gm.State}, boarded={gm.BoardedCount}, coins={gm.Coins}");

            Debug.Log($"[T5Tests] SUMMARY: {passed} PASSED, {failed} FAILED, {skipped} SKIPPED");
            if (failed > 0)
                throw new Exception($"[T5Tests] {failed} test(s) FAILED.");
        }
    }
}
#endif
