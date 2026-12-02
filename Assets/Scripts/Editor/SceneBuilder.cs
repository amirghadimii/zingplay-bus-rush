#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using ZingPlay.BusRush;

namespace ZingPlay.BusRush.Editor
{
    /// <summary>
    /// THIS IS HOW THE SCENES ARE BUILT.
    /// In Unity: menu ZingPlay > Build All Scenes.
    /// Creates MainMenu.unity + Gameplay.unity from code — no hand-placed objects to lose.
    /// Run it, save, press Play. If it fails, stop and report the exact error — do not hand-fix in the editor.
    /// Colours: Yellow #FFD60A, Violet #6C2BFF, Coral #FF4D6D, Cream #FFF8E6, Ink #14101F.
    /// ALL Persian text via RtlUi (RTLTextMeshPro + Vazirmatn) — never UnityEngine.UI.Text:
    /// legacy Text has no Persian shaping, letters come out disconnected + reversed.
    /// </summary>
    public static class SceneBuilder
    {
        static readonly Color Yellow = new Color(1f, 0.84f, 0.04f);
        static readonly Color Violet = new Color(0.42f, 0.17f, 1f);
        static readonly Color Cream = new Color(1f, 0.97f, 0.90f);

        [MenuItem("ZingPlay/Build All Scenes")]
        public static void BuildAll()
        {
            RtlUi.EnsureFontAsset();
            BuildMainMenu();
            BuildGameplay();
            EditorUtility.DisplayDialog("ZingPlay", "2 scenes built: MainMenu + Gameplay.\nNow press Play on Gameplay.", "بزن بریم!");
        }

        [MenuItem("ZingPlay/Build MainMenu Only")]
        public static void BuildMainMenu()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "MainMenu";
            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Cream;
            cam.orthographic = true;
            cam.orthographicSize = 5;

            var canvasGO = new GameObject("Canvas");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGO.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1080, 1920);
            canvasGO.AddComponent<GraphicRaycaster>();

            var ui = canvasGO.AddComponent<UIManager>();
            var gmGO = new GameObject("GameManager");
            gmGO.AddComponent<GameManager>();

            // Title
            RtlUi.AddBackground(canvasGO.transform);
            var title = RtlUi.MakeText(canvasGO.transform, "ZingPlay", 110, Violet, new Vector2(0, 320), 900, 140);
            RtlUi.MakeText(canvasGO.transform, "یه لمس، یه دنیا لذت", 52, Color.black, new Vector2(0, 190), 900, 100);
            // Play button
            var playBtn = RtlUi.MakeButton(canvasGO.transform, "بزن بریم!", Yellow, new Vector2(0, -100), new Vector2(640, 170), labelSize: 56);
            playBtn.onClick.AddListener(() =>
            {
                EditorSceneManager.SaveScene(scene);
                EditorSceneManager.OpenScene("Assets/Scenes/Gameplay.unity");
            });
            var menu = new GameObject("MenuPanel");
            menu.transform.SetParent(canvasGO.transform, false);
            ui.menuPanel = menu;
            ui.levelText = title;

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
        }

        [MenuItem("ZingPlay/Build Gameplay Only")]
        public static void BuildGameplay()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "Gameplay";
            var camGO = new GameObject("Main Camera");
            var cam = camGO.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Cream;
            cam.orthographic = true;
            cam.orthographicSize = 5;
            camGO.transform.position = new Vector3(0, 0, -10);

            // Managers
            var gmGO = new GameObject("GameManager");
            gmGO.AddComponent<GameManager>();
            var busGO = new GameObject("BusManager");
            var busMgr = busGO.AddComponent<BusManager>();
            busMgr.busParent = busGO.transform;

            // 3 buses: Red line 1, Blue line 2, Green line 7 — top of screen
            var colors = new[] { PassengerColor.Red, PassengerColor.Blue, PassengerColor.Green };
            var lines = new[] { 1, 2, 7 };
            for (int i = 0; i < 3; i++)
            {
                var go = new GameObject("Bus_" + colors[i]);
                go.transform.SetParent(busGO.transform);
                go.transform.position = new Vector3(-3.2f + i * 3.2f, 2.5f, 0);
                go.AddComponent<SpriteRenderer>();
                go.AddComponent<BoxCollider2D>();
                var bus = go.AddComponent<Bus>();
                bus.Setup(colors[i], lines[i]);
                busMgr.buses.Add(bus);
            }

            // Spawner at bottom
            var spawnGO = new GameObject("PassengerSpawner");
            var spawner = spawnGO.AddComponent<PassengerSpawner>();
            var spawnPoint = new GameObject("SpawnPoint").transform;
            spawnPoint.SetParent(spawnGO.transform);
            spawnPoint.position = new Vector3(-2.5f, -3.5f, 0);
            spawner.spawnPoint = spawnPoint;

            // Canvas + HUD
            var canvasGO = new GameObject("Canvas");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGO.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1080, 1920);
            canvasGO.AddComponent<GraphicRaycaster>();
            var ui = canvasGO.AddComponent<UIManager>();
            ui.coinText = RtlUi.MakeText(canvasGO.transform, "سکه ۱۰۰", 40, Color.black, new Vector2(-350, 850));
            ui.livesText = RtlUi.MakeText(canvasGO.transform, "جان ۳", 40, Color.black, new Vector2(350, 850));
            ui.levelText = RtlUi.MakeText(canvasGO.transform, "مرحله ۱", 44, Violet, new Vector2(0, 850));
            ui.progressText = RtlUi.MakeText(canvasGO.transform, "۰ / ۸", 40, Color.black, new Vector2(0, 780));
            var gameplay = new GameObject("GameplayPanel"); gameplay.transform.SetParent(canvasGO.transform, false);
            var win = new GameObject("WinPanel"); win.transform.SetParent(canvasGO.transform, false); win.SetActive(false);
            var lose = new GameObject("LosePanel"); lose.transform.SetParent(canvasGO.transform, false); lose.SetActive(false);
            ui.gameplayPanel = gameplay; ui.winPanel = win; ui.losePanel = lose;
            ui.winText = RtlUi.MakeText(win.transform, "آفرین!", 56, Violet, Vector2.zero);
            RtlUi.MakeButton(win.transform, "مرحله بعد", Yellow, new Vector2(0, -200), new Vector2(500, 140));
            RtlUi.MakeButton(lose.transform, "دوباره", Yellow, new Vector2(0, -100), new Vector2(500, 140));

            // Auto-start level 1 on Play
            var starter = gmGO.AddComponent<AutoStartLevel>();

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Gameplay.unity");
        }

    }

    public class AutoStartLevel : MonoBehaviour
    {
        void Start() { GameManager.Instance?.StartLevel(1); }
    }
}
#endif
