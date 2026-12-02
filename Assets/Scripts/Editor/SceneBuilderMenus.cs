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
    /// Builds ALL menu pages from code — with REAL content and sprites, not flat colour placeholders.
    /// Run: ZingPlay > Build All Menu Scenes.
    /// Scenes: LevelSelect (50 real level buttons), Collection (8 real bus cards),
    /// Shop (3 coin packs + remove-ads + skin), Settings (sound/music/language/reset/version).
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

            var panels = SpriteSlicer.LoadMenuPanels();
            var icons = SpriteSlicer.LoadIcons();
            var home = RtlUi.MakeButton(canvasGO.transform, "خانه", Yellow, new Vector2(0, -830), new Vector2(600, 130), labelSize: 48);
            if (panels.TryGetValue("btn_yellow", out var yellowBtn))
            {
                var hImg = home.GetComponent<Image>();
                hImg.sprite = yellowBtn;
                hImg.color = Color.white;
            }
            if (icons.Length > 9)
            {
                var ic = new GameObject("HomeIcon");
                ic.transform.SetParent(home.transform, false);
                var icImg = ic.AddComponent<Image>();
                icImg.sprite = icons[9];
                icImg.preserveAspect = true;
                var icRt = ic.GetComponent<RectTransform>();
                icRt.anchoredPosition = new Vector2(-180, 0);
                icRt.sizeDelta = new Vector2(64, 64);
            }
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
            var lvlSprites = SpriteSlicer.LoadLevelButtons();
            var vipSprites = SpriteSlicer.LoadVipChest();
            int unlocked = CoinManager.GetUnlockedLevel();
            for (int i = 1; i <= 50; i++)
            {
                int col = (i - 1) % 5, row = (i - 1) / 5;
                float x = -360f + col * 180f, y = 640f - row * 140f;
                bool locked = i > unlocked;
                bool current = i == unlocked;
                var btn = RtlUi.MakeButton(canvas.transform, i.ToPersianDigits(),
                    locked ? Grey : (current ? Violet : Yellow),
                    new Vector2(x, y), new Vector2(150, 110),
                    current ? White : Ink, labelSize: 36);
                if (lvlSprites.Length >= 4)
                {
                    var img = btn.GetComponent<Image>();
                    // 0=Yellow star (open), 1=Violet star (current), 2=Grey lock (locked), 3=Coral check (completed)
                    img.sprite = locked ? lvlSprites[2] : (current ? lvlSprites[1] : lvlSprites[3]);
                    img.preserveAspect = true;
                    img.color = Color.white;
                }
                btn.interactable = !locked;
                int level = i;
                btn.onClick.AddListener(() => MenuManager.PlayLevel(level));
            }
            var go = new GameObject("LevelSelectManager");
            go.AddComponent<LevelSelectManager>();
            if (vipSprites.Length > 1)
            {
                var chest = new GameObject("VipChestIcon");
                chest.transform.SetParent(canvas.transform, false);
                var cImg = chest.AddComponent<Image>();
                cImg.sprite = vipSprites[1];
                cImg.preserveAspect = true;
                var cRt = chest.GetComponent<RectTransform>();
                cRt.anchoredPosition = new Vector2(-240, -680);
                cRt.sizeDelta = new Vector2(96, 96);
            }
            RtlUi.MakeText(canvas.transform, "صندوق هر ۵ مرحله", 32, Ink, new Vector2(40, -680), 700, 80);
            Finish("LevelSelect");
        }

        // ---------- Collection: 8 real bus cards, 2 columns x 4 rows ----------
        static void BuildCollection()
        {
            var canvas = MakePage("Collection", "کالکشن من");
            var panels = SpriteSlicer.LoadMenuPanels();
            var buses = SpriteSlicer.LoadAllBuses();
            panels.TryGetValue("panel_white", out var cardSprite);

            for (int i = 0; i < 8; i++)
            {
                int col = i % 2, row = i / 2;
                float x = -230f + col * 460f, y = 620f - row * 300f;
                var card = new GameObject("BusCard_" + i);
                card.transform.SetParent(canvas.transform, false);
                var img = card.AddComponent<Image>();
                if (cardSprite != null)
                {
                    img.sprite = cardSprite;
                    img.color = White;
                }
                else
                {
                    img.color = White;
                }
                var rt = card.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(x, y); rt.sizeDelta = new Vector2(420, 260);

                if (i < buses.Length)
                {
                    var busGO = new GameObject("BusSprite_" + i);
                    busGO.transform.SetParent(card.transform, false);
                    var bImg = busGO.AddComponent<Image>();
                    bImg.sprite = buses[i];
                    bImg.preserveAspect = true;
                    var bRt = busGO.GetComponent<RectTransform>();
                    bRt.anchoredPosition = new Vector2(0, 45);
                    bRt.sizeDelta = new Vector2(220, 120);
                }

                RtlUi.MakeText(card.transform, CollectionManager.BusNames[i], 34, Ink, new Vector2(0, -35), 400, 60);
                int price = CollectionManager.BusPrices[i];
                RtlUi.MakeText(card.transform, price == 0 ? "رایگان" : price.ToPersianDigits() + " سکه",
                    30, price == 0 ? Violet : Coral, new Vector2(0, -85), 400, 55);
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
            var panels = SpriteSlicer.LoadMenuPanels();
            var icons = SpriteSlicer.LoadIcons();
            panels.TryGetValue("panel_white", out var cardSprite);

            string[] names = { "۱۰۰۰ سکه", "۵۰۰۰ سکه", "۲۰۰۰۰ سکه", "حذف تبلیغات", "اسکین طلایی" };
            string[] prices = { "۱۹٬۰۰۰ تومان", "۴۹٬۰۰۰ تومان", "۱۴۹٬۰۰۰ تومان", "۴۹٬۰۰۰ تومان", "۲۹٬۰۰۰ تومان" };
            int[] iconIndices = { 0, 0, 2, 7, 7 }; // 0=Coin, 2=Gem, 7=Gift

            for (int i = 0; i < 5; i++)
            {
                float y = 620f - i * 240f;
                var row = new GameObject("ShopItem_" + i);
                row.transform.SetParent(canvas.transform, false);
                var img = row.AddComponent<Image>();
                if (cardSprite != null) img.sprite = cardSprite;
                img.color = White;
                var rt = row.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(0, y); rt.sizeDelta = new Vector2(900, 200);

                if (icons.Length > iconIndices[i])
                {
                    var ic = new GameObject("ItemIcon_" + i);
                    ic.transform.SetParent(row.transform, false);
                    var icImg = ic.AddComponent<Image>();
                    icImg.sprite = icons[iconIndices[i]];
                    icImg.preserveAspect = true;
                    var icRt = ic.GetComponent<RectTransform>();
                    icRt.anchoredPosition = new Vector2(-360, 0);
                    icRt.sizeDelta = new Vector2(110, 110);
                }

                RtlUi.MakeText(row.transform, names[i], 42, Ink, new Vector2(-120, 0), 460, 90);
                RtlUi.MakeText(row.transform, prices[i], 36, Coral, new Vector2(240, 0), 360, 90);
            }
            RtlUi.MakeText(canvas.transform, "پرداخت با کافه‌بازار — در T4 وصل می‌شود", 30, Ink, new Vector2(0, -680), 900, 80);
            Finish("Shop");
        }

        // ---------- Settings: 5 real rows ----------
        static void BuildSettings()
        {
            var canvas = MakePage("Settings", "تنظیمات");
            var panels = SpriteSlicer.LoadMenuPanels();
            panels.TryGetValue("panel_white", out var cardSprite);
            panels.TryGetValue("toggle_on", out var toggleOnSprite);
            panels.TryGetValue("btn_violet", out var violetBtnSprite);

            string[] rows = { "صدا", "موزیک", "زبان: فارسی", "ریست پیشرفت", "نسخه ۱٫۰" };
            string[] actions = { "روشن", "روشن", "فارسی / English", "پاک کردن", "ZingPlay" };
            for (int i = 0; i < 5; i++)
            {
                float y = 620f - i * 240f;
                var row = new GameObject("SettingRow_" + i);
                row.transform.SetParent(canvas.transform, false);
                var img = row.AddComponent<Image>();
                if (cardSprite != null) img.sprite = cardSprite;
                img.color = White;
                var rt = row.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(0, y); rt.sizeDelta = new Vector2(900, 200);
                RtlUi.MakeText(row.transform, rows[i], 42, Ink, new Vector2(-180, 0), 500, 90);
                var btn = RtlUi.MakeButton(row.transform, actions[i], i < 2 ? Yellow : Violet,
                    new Vector2(280, 0), new Vector2(280, 110));
                var bImg = btn.GetComponent<Image>();
                if (i < 2 && toggleOnSprite != null)
                {
                    bImg.sprite = toggleOnSprite;
                    bImg.color = White;
                }
                else if (i >= 2 && violetBtnSprite != null)
                {
                    bImg.sprite = violetBtnSprite;
                    bImg.color = White;
                }
                var label = btn.GetComponentInChildren<RTLTMPro.RTLTextMeshPro>();
                if (label != null) label.color = White;
            }
            Finish("Settings");
        }
    }
}
#endif
