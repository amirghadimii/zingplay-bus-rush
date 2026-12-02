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
    /// </summary>
    public static class SceneBuilder
    {
        static readonly Color Yellow = new Color(1f, 0.84f, 0.04f);
        static readonly Color Violet = new Color(0.42f, 0.17f, 1f);
        static readonly Color Cream = new Color(1f, 0.97f, 0.90f);

        [MenuItem("ZingPlay/Build All Scenes")]
        public static void BuildAll()
        {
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
            var title = MakeText(canvasGO.transform, "ZingPlay", 96, Violet, new Vector2(0, 300));
            MakeText(canvasGO.transform, "یه لمس، یه دنیا لذت", 48, Color.black, new Vector2(0, 180));
            // Play button
            var playBtn = MakeButton(canvasGO.transform, "بزن بریم!", Yellow, new Vector2(0, -100), new Vector2(600, 160));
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
            ui.coinText = MakeText(canvasGO.transform, "🪙 ۱۰۰", 40, Color.black, new Vector2(-350, 850));
            ui.livesText = MakeText(canvasGO.transform, "❤ ۳", 40, Color.black, new Vector2(350, 850));
            ui.levelText = MakeText(canvasGO.transform, "مرحله ۱", 44, Violet, new Vector2(0, 850));
            ui.progressText = MakeText(canvasGO.transform, "۰ / ۸", 40, Color.black, new Vector2(0, 780));
            var gameplay = new GameObject("GameplayPanel"); gameplay.transform.SetParent(canvasGO.transform, false);
            var win = new GameObject("WinPanel"); win.transform.SetParent(canvasGO.transform, false); win.SetActive(false);
            var lose = new GameObject("LosePanel"); lose.transform.SetParent(canvasGO.transform, false); lose.SetActive(false);
            ui.gameplayPanel = gameplay; ui.winPanel = win; ui.losePanel = lose;
            ui.winText = MakeText(win.transform, "آفرین! 🎉", 56, Violet, Vector2.zero);
            MakeButton(win.transform, "مرحله بعد", Yellow, new Vector2(0, -200), new Vector2(500, 140));
            MakeButton(lose.transform, "دوباره", Yellow, new Vector2(0, -100), new Vector2(500, 140));

            // Auto-start level 1 on Play
            var starter = gmGO.AddComponent<AutoStartLevel>();

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Gameplay.unity");
        }

        static Text MakeText(Transform parent, string content, int size, Color color, Vector2 pos)
        {
            var go = new GameObject("Text_" + content.Substring(0, System.Math.Min(8, content.Length)));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.text = content;
            t.fontSize = size;
            t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(900, 120);
            return t;
        }

        static Button MakeButton(Transform parent, string label, Color bg, Vector2 pos, Vector2 size)
        {
            var go = new GameObject("Button_" + label);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = bg;
            var btn = go.AddComponent<Button>();
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var txtGO = new GameObject("Label");
            txtGO.transform.SetParent(go.transform, false);
            var txt = txtGO.AddComponent<Text>();
            txt.text = label;
            txt.fontSize = 48;
            txt.color = Color.black;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var trt = txtGO.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
            return btn;
        }
    }

    public class AutoStartLevel : MonoBehaviour
    {
        void Start() { GameManager.Instance?.StartLevel(1); }
    }
}
#endif
