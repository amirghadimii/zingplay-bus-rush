#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using RTLTMPro;
using ZingPlay.BusRush;

namespace ZingPlay.BusRush.Editor
{
    /// <summary>
    /// Builds ALL menu pages from code — with REAL content, not placeholders.
    /// Run: ZingPlay > Build All Menu Scenes.
    /// Scenes: LevelSelect (50 real level buttons), Collection (8 real bus cards),
    /// Shop (3 coin packs + remove-ads + skin), Settings (sound/music/language/reset/version).
    /// Layout: Portrait 1080x1920, Cream #FFF8E6 background, Violet #6C2BFF titles,
    /// Yellow #FFD60A primary buttons, Coral #FF4D6D play button.
    /// Font: Vazirmatn via RTLTextMeshPro (RtlUi) — legacy UI Text had no Persian shaping,
    /// so letters rendered disconnected + reversed. Persian text is REAL UI text, never baked into images.
    /// Unity version: 6000.0.50f1 (Unity 6) — the version installed on the user's PC.
    /// </summary>
    public static class SceneBuilderMenus
    {
        static readonly Color Yellow = new Color(1f, 0.84f, 0.04f);
        static readonly Color Violet = new Color(0.42f, 0.17f, 1f);
        static readonly Color Cream = new Color(1f, 0.97f, 0.90f);
        static readonly Color Coral = new Color(1f, 0.30f, 0.42f);
        static readonly Color White = Color.white;
        static readonly Color Grey = new Color(0.75f, 0.75f, 0.75f);
        static readonly Color Ink = new Color(0.08f, 0.06f, 0.12f);

        [MenuItem("ZingPlay/Build All Menu Scenes")]
        public static void BuildAllMenus()
        {
            RtlUi.EnsureFontAsset();
            BuildLevelSelect();
            BuildCollection();
            BuildShop();
            BuildSettings();
            EditorUtility.DisplayDialog("ZingPlay", "4 menu scenes built with REAL content:\nLevelSelect (50 buttons), Collection (8 buses), Shop (5 items), Settings (5 rows).\nAdd all scenes in File > Build Settings.", "بزن بریم!");
        }

        // ---------- shared page shell ----------
        static Canvas MakePage(string sceneName, string titleFa)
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

            RtlUi.AddBackground(canvasGO.transform);
            RtlUi.MakeText(canvasGO.transform, titleFa, 72, Violet, new Vector2(0, 830), 900, 130);
            // Home button — every page, bottom
            var home = RtlUi.MakeButton(canvasGO.transform, "خانه", Yellow, new Vector2(0, -830), new Vector2(600, 130), labelSize: 48);
            home.onClick.AddListener(() => EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity"));
            return canvas;
        }

        static void Finish(string sceneName)
        {
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), "Assets/Scenes/" + sceneName + ".unity");
        }

        // ---------- LevelSelect: 50 real buttons, 5 columns x 10 rows ----------
        static void BuildLevelSelect()
        {
            var canvas = MakePage("LevelSelect", "انتخاب مرحله");
            int unlocked = CoinManager.GetUnlockedLevel();
            for (int i = 1; i <= 50; i++)
            {
                int col = (i - 1) % 5, row = (i - 1) / 5;
                float x = -360f + col * 180f, y = 640f - row * 140f;
                bool locked = i > unlocked;
                var btn = RtlUi.MakeButton(canvas.transform, locked ? "قفل" : i.ToPersianDigits(),
                    locked ? Grey : (i == unlocked ? Violet : Yellow),
                    new Vector2(x, y), new Vector2(150, 110), labelSize: 36);
                btn.interactable = !locked;
                int level = i;
                btn.onClick.AddListener(() => MenuManager.PlayLevel(level));
            }
            var go = new GameObject("LevelSelectManager");
            go.AddComponent<LevelSelectManager>();
            RtlUi.MakeText(canvas.transform, "صندوق هر ۵ مرحله", 32, Ink, new Vector2(0, -680), 900, 80);
            Finish("LevelSelect");
        }

        // ---------- Collection: 8 real bus cards, 2 columns x 4 rows ----------
        static void BuildCollection()
        {
            var canvas = MakePage("Collection", "کالکشن من");
            for (int i = 0; i < 8; i++)
            {
                int col = i % 2, row = i / 2;
                float x = -230f + col * 460f, y = 620f - row * 300f;
                // Card
                var card = new GameObject("BusCard_" + i);
                card.transform.SetParent(canvas.transform, false);
                var img = card.AddComponent<Image>(); img.color = White;
                var rt = card.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(x, y); rt.sizeDelta = new Vector2(420, 260);
                RtlUi.MakeText(card.transform, CollectionManager.BusNames[i], 40, Ink, new Vector2(0, 60), 400, 80);
                int price = CollectionManager.BusPrices[i];
                RtlUi.MakeText(card.transform, price == 0 ? "رایگان" : price.ToPersianDigits() + " سکه",
                    34, price == 0 ? Violet : Coral, new Vector2(0, -50), 400, 70);
                int id = i;
                var btn = card.AddComponent<Button>();
                btn.onClick.AddListener(() => CollectionManager.SelectBus(id));
            }
            RtlUi.MakeText(canvas.transform, "۱۰ راننده هم اینجاست — با رسیدن به مرحله‌ها باز می‌شن", 30, Ink, new Vector2(0, -680), 900, 80);
            Finish("Collection");
        }

        // ---------- Shop: 5 real items ----------
        static void BuildShop()
        {
            var canvas = MakePage("Shop", "فروشگاه");
            string[] names = { "۱۰۰۰ سکه", "۵۰۰۰ سکه", "۲۰۰۰۰ سکه", "حذف تبلیغات", "اسکین طلایی" };
            string[] prices = { "۱۹٬۰۰۰ تومان", "۴۹٬۰۰۰ تومان", "۱۴۹٬۰۰۰ تومان", "۴۹٬۰۰۰ تومان", "۲۹٬۰۰۰ تومان" };
            for (int i = 0; i < 5; i++)
            {
                float y = 620f - i * 240f;
                var row = new GameObject("ShopItem_" + i);
                row.transform.SetParent(canvas.transform, false);
                var img = row.AddComponent<Image>(); img.color = White;
                var rt = row.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(0, y); rt.sizeDelta = new Vector2(900, 200);
                RtlUi.MakeText(row.transform, names[i], 42, Ink, new Vector2(-180, 0), 500, 90);
                RtlUi.MakeText(row.transform, prices[i], 36, Coral, new Vector2(220, 0), 380, 90);
            }
            RtlUi.MakeText(canvas.transform, "پرداخت با کافه‌بازار — در T4 وصل می‌شود", 30, Ink, new Vector2(0, -680), 900, 80);
            Finish("Shop");
        }

        // ---------- Settings: 5 real rows ----------
        static void BuildSettings()
        {
            var canvas = MakePage("Settings", "تنظیمات");
            string[] rows = { "صدا", "موزیک", "زبان: فارسی", "ریست پیشرفت", "نسخه ۱٫۰" };
            string[] actions = { "روشن", "روشن", "فارسی / English", "پاک کردن", "ZingPlay" };
            for (int i = 0; i < 5; i++)
            {
                float y = 620f - i * 240f;
                var row = new GameObject("SettingRow_" + i);
                row.transform.SetParent(canvas.transform, false);
                var img = row.AddComponent<Image>(); img.color = White;
                var rt = row.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(0, y); rt.sizeDelta = new Vector2(900, 200);
                RtlUi.MakeText(row.transform, rows[i], 42, Ink, new Vector2(-180, 0), 500, 90);
                var btn = RtlUi.MakeButton(row.transform, actions[i], i < 2 ? Yellow : Violet,
                    new Vector2(280, 0), new Vector2(280, 110));
                // Button text must be readable on violet
                var label = btn.GetComponentInChildren<RTLTMPro.RTLTextMeshPro>();
                if (label != null && i >= 2) label.color = White;
            }
            Finish("Settings");
        }

    }
}
#endif
