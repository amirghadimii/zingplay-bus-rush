#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using ZingPlay.BusRush;

namespace ZingPlay.BusRush.Editor
{
    /// <summary>
    /// Builds ALL menu pages from code. Run: ZingPlay > Build All Menu Scenes.
    /// Scenes: MainMenu (already in SceneBuilder), LevelSelect, Collection, Shop, Settings.
    /// Layout: Portrait 1080x1920, Cream #FFF8E6 background, Violet #6C2BFF titles, Yellow #FFD60A primary buttons.
    /// Every page has: title top, content middle, Home button bottom. Max 3 main buttons per page.
    /// Sprites: Assets/Sprites/Buses.png (4 across), Passengers.png (8 across), UI/Icons.png (4x3 grid).
    /// </summary>
    public static class SceneBuilderMenus
    {
        static readonly Color Yellow = new Color(1f, 0.84f, 0.04f);
        static readonly Color Violet = new Color(0.42f, 0.17f, 1f);
        static readonly Color Cream = new Color(1f, 0.97f, 0.90f);
        static readonly Color Coral = new Color(1f, 0.30f, 0.42f);

        [MenuItem("ZingPlay/Build All Menu Scenes")]
        public static void BuildAllMenus()
        {
            BuildPage("LevelSelect", "انتخاب مرحله", "LevelSelectManager");
            BuildPage("Collection", "کالکشن من", "Collection");
            BuildPage("Shop", "فروشگاه", "Shop");
            BuildPage("Settings", "تنظیمات", "Settings");
            EditorUtility.DisplayDialog("ZingPlay", "4 menu scenes built: LevelSelect, Collection, Shop, Settings.\nAdd all scenes in File > Build Settings.", "بزن بریم!");
        }

        static void BuildPage(string sceneName, string titleFa, string managerHint)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = sceneName;
            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Cream;
            cam.orthographic = true;
            cam.orthographicSize = 5;

            var canvasGO = new GameObject("Canvas");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            canvasGO.AddComponent<GraphicRaycaster>();

            MakeText(canvasGO.transform, titleFa, 64, Violet, new Vector2(0, 820));
            MakeText(canvasGO.transform, "ZingPlay • " + managerHint, 28, Color.gray, new Vector2(0, 740));

            // Content placeholder panel (Antigravity fills with real grid in T3)
            var panel = new GameObject("ContentPanel");
            panel.transform.SetParent(canvasGO.transform, false);
            var img = panel.AddComponent<Image>();
            img.color = Color.white;
            var rt = panel.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(0, 100);
            rt.sizeDelta = new Vector2(900, 1100);

            // Home button — every page
            var home = MakeButton(canvasGO.transform, "🏠 خانه", Yellow, new Vector2(0, -820), new Vector2(600, 140));
            home.onClick.AddListener(() => EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity"));

            // Play button on LevelSelect / Collection / Shop
            if (sceneName != "Settings")
                MakeButton(canvasGO.transform, "▶ بزن بریم!", Coral, new Vector2(0, -640), new Vector2(600, 140));

            if (sceneName == "LevelSelect")
            {
                var go = new GameObject("LevelSelectManager");
                go.AddComponent<LevelSelectManager>();
            }

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/" + sceneName + ".unity");
        }

        static Text MakeText(Transform parent, string content, int size, Color color, Vector2 pos)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.text = content; t.fontSize = size; t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(900, 120);
            return t;
        }

        static Button MakeButton(Transform parent, string label, Color bg, Vector2 pos, Vector2 size)
        {
            var go = new GameObject("Button_" + label);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>(); img.color = bg;
            var btn = go.AddComponent<Button>();
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos; rt.sizeDelta = size;
            var txtGO = new GameObject("Label");
            txtGO.transform.SetParent(go.transform, false);
            var txt = txtGO.AddComponent<Text>();
            txt.text = label; txt.fontSize = 44; txt.color = Color.black;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            var trt = txtGO.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
            return btn;
        }
    }
}
#endif
