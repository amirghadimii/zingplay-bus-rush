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

            // Background + Sprites
            RtlUi.AddBackground(canvasGO.transform);
            var panels = SpriteSlicer.LoadMenuPanels();
            var icons = SpriteSlicer.LoadIcons();
            var hero = SpriteSlicer.LoadSingle("Assets/Sprites/UI/MenuHero.png");

            // Coin badge at top
            if (panels.TryGetValue("coin_badge", out var badgeSprite))
            {
                var badge = new GameObject("CoinBadge");
                badge.transform.SetParent(canvasGO.transform, false);
                var bImg = badge.AddComponent<Image>();
                bImg.sprite = badgeSprite;
                bImg.preserveAspect = true;
                var bRt = badge.GetComponent<RectTransform>();
                bRt.anchoredPosition = new Vector2(0, 820);
                bRt.sizeDelta = new Vector2(360, 120);
                if (icons.Length > 0)
                {
                    var ic = new GameObject("CoinIcon");
                    ic.transform.SetParent(badge.transform, false);
                    var icImg = ic.AddComponent<Image>();
                    icImg.sprite = icons[0];
                    icImg.preserveAspect = true;
                    var icRt = ic.GetComponent<RectTransform>();
                    icRt.anchoredPosition = new Vector2(-110, 0);
                    icRt.sizeDelta = new Vector2(72, 72);
                }
                RtlUi.MakeText(badge.transform, "۱۰۰", 44, Color.black, new Vector2(35, 0), 200, 80);
            }

            // MenuHero image above Play button
            if (hero != null)
            {
                var heroGO = new GameObject("MenuHero");
                heroGO.transform.SetParent(canvasGO.transform, false);
                var hImg = heroGO.AddComponent<Image>();
                hImg.sprite = hero;
                hImg.preserveAspect = true;
                var hRt = heroGO.GetComponent<RectTransform>();
                hRt.anchoredPosition = new Vector2(0, 240);
                hRt.sizeDelta = new Vector2(820, 546);
            }

            // Title
            var title = RtlUi.MakeText(canvasGO.transform, "ZingPlay", 96, Violet, new Vector2(0, 620), 900, 130);
            RtlUi.MakeText(canvasGO.transform, "یه لمس، یه دنیا لذت", 46, Color.black, new Vector2(0, 530), 900, 90);

            // Play button (MenuPanels yellow rounded button sprite)
            var playBtn = RtlUi.MakeButton(canvasGO.transform, "بزن بریم!", Yellow, new Vector2(0, -180), new Vector2(640, 200), labelSize: 56);
            if (panels.TryGetValue("btn_yellow", out var yellowBtn))
            {
                var pImg = playBtn.GetComponent<Image>();
                pImg.sprite = yellowBtn;
                pImg.color = Color.white;
            }
            playBtn.onClick.AddListener(() =>
            {
                EditorSceneManager.SaveScene(scene);
                EditorSceneManager.OpenScene("Assets/Scenes/Gameplay.unity");
            });

            // Bottom nav buttons: Collection (Trophy=8), Shop (Shop=6), Settings (Settings=5)
            var navDefs = new (string label, int iconIdx, string targetScene, float x)[]
            {
                ("کالکشن", 8, "Collection", -320f),
                ("فروشگاه", 6, "Shop", 0f),
                ("تنظیمات", 5, "Settings", 320f),
            };
            panels.TryGetValue("btn_violet", out var violetBtn);
            foreach (var nav in navDefs)
            {
                var b = RtlUi.MakeButton(canvasGO.transform, nav.label, Violet, new Vector2(nav.x, -760), new Vector2(280, 150), Color.white, 34);
                if (violetBtn != null)
                {
                    var bi = b.GetComponent<Image>();
                    bi.sprite = violetBtn;
                    bi.color = Color.white;
                }
                if (icons.Length > nav.iconIdx)
                {
                    var ic = new GameObject("Icon_" + nav.label);
                    ic.transform.SetParent(b.transform, false);
                    var icImg = ic.AddComponent<Image>();
                    icImg.sprite = icons[nav.iconIdx];
                    icImg.preserveAspect = true;
                    var icRt = ic.GetComponent<RectTransform>();
                    icRt.anchoredPosition = new Vector2(0, 32);
                    icRt.sizeDelta = new Vector2(64, 64);
                }
                string target = "Assets/Scenes/" + nav.targetScene + ".unity";
                b.onClick.AddListener(() => EditorSceneManager.OpenScene(target));
            }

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
            var busSprites = SpriteSlicer.LoadAllBuses();
            var colors = new[] { PassengerColor.Red, PassengerColor.Blue, PassengerColor.Green };
            var lines = new[] { 1, 2, 7 };
            for (int i = 0; i < 3; i++)
            {
                var go = new GameObject("Bus_" + colors[i]);
                go.transform.SetParent(busGO.transform);
                go.transform.position = new Vector3(-3.2f + i * 3.2f, 2.5f, 0);
                var bSr = go.AddComponent<SpriteRenderer>();
                if (i < busSprites.Length) bSr.sprite = busSprites[i];
                go.AddComponent<BoxCollider2D>();
                var bus = go.AddComponent<Bus>();
                bus.Setup(colors[i], lines[i]);
                busMgr.buses.Add(bus);
            }

            // Spawner at bottom
            var spawnGO = new GameObject("PassengerSpawner");
            var spawner = spawnGO.AddComponent<PassengerSpawner>();
            var passSprites = SpriteSlicer.LoadGrid("Assets/Sprites/Passengers.png", 4, 1);
            if (passSprites.Length > 0) spawner.passengerSprite = passSprites[0];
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

            RtlUi.AddBackground(canvasGO.transform);
            var gpIcons = SpriteSlicer.LoadIcons();
            var gpPanels = SpriteSlicer.LoadMenuPanels();
            if (gpIcons.Length > 10)
            {
                void AddHudIcon(string name, Sprite sp, Vector2 pos)
                {
                    var go = new GameObject(name);
                    go.transform.SetParent(canvasGO.transform, false);
                    var img = go.AddComponent<Image>();
                    img.sprite = sp;
                    img.preserveAspect = true;
                    var rt = go.GetComponent<RectTransform>();
                    rt.anchoredPosition = pos;
                    rt.sizeDelta = new Vector2(64, 64);
                }
                AddHudIcon("CoinIcon", gpIcons[0], new Vector2(-460, 850));
                AddHudIcon("HeartIcon", gpIcons[1], new Vector2(240, 850));
                AddHudIcon("PauseIcon", gpIcons[10], new Vector2(460, 850));
            }

            ui.coinText = RtlUi.MakeText(canvasGO.transform, "سکه ۱۰۰", 40, Color.black, new Vector2(-330, 850));
            ui.livesText = RtlUi.MakeText(canvasGO.transform, "جان ۳", 40, Color.black, new Vector2(340, 850));
            ui.levelText = RtlUi.MakeText(canvasGO.transform, "مرحله ۱", 44, Violet, new Vector2(0, 850));
            ui.progressText = RtlUi.MakeText(canvasGO.transform, "۰ / ۸", 40, Color.black, new Vector2(0, 780));
            var gameplay = new GameObject("GameplayPanel"); gameplay.transform.SetParent(canvasGO.transform, false);
            var win = new GameObject("WinPanel"); win.transform.SetParent(canvasGO.transform, false); win.SetActive(false);
            var lose = new GameObject("LosePanel"); lose.transform.SetParent(canvasGO.transform, false); lose.SetActive(false);
            ui.gameplayPanel = gameplay; ui.winPanel = win; ui.losePanel = lose;
            ui.winText = RtlUi.MakeText(win.transform, "آفرین!", 56, Violet, Vector2.zero);
            var nextBtn = RtlUi.MakeButton(win.transform, "مرحله بعد", Yellow, new Vector2(0, -200), new Vector2(500, 140));
            var retryBtn = RtlUi.MakeButton(lose.transform, "یه بار دیگه", Yellow, new Vector2(0, -100), new Vector2(500, 140));
            nextBtn.onClick.AddListener(() => { var gm = GameManager.Instance; if (gm != null) gm.StartLevel(gm.level + 1); });
            retryBtn.onClick.AddListener(() => { var gm = GameManager.Instance; if (gm != null) gm.StartLevel(gm.level); });
            if (gpPanels.TryGetValue("btn_yellow", out var gpYellow))
            {
                nextBtn.GetComponent<Image>().sprite = gpYellow; nextBtn.GetComponent<Image>().color = Color.white;
                retryBtn.GetComponent<Image>().sprite = gpYellow; retryBtn.GetComponent<Image>().color = Color.white;
            }

            // Auto-start level 1 on Play
            gmGO.AddComponent<AutoStartLevel>();

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Gameplay.unity");
        }
    }

    public class AutoStartLevel : MonoBehaviour
    {
        void Start() { GameManager.Instance?.StartLevel(1); }
    }
}
#endif
