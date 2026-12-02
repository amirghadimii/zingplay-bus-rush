#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ZingPlay.BusRush.Editor
{
    /// <summary>
    /// Slices UI and game sprite sheets into Unity Sprites using TextureImporter.spritesheet
    /// (built into UnityEditor, no com.unity.2d.sprite package required).
    /// </summary>
    public static class SpriteSlicer
    {
        public static Sprite LoadSingle(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null && (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single))
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        public static Sprite[] LoadGrid(string path, int cols, int rows)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return new Sprite[0];

            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex == null) return new Sprite[0];

            var existing = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
            if (importer.textureType == TextureImporterType.Sprite &&
                importer.spriteImportMode == SpriteImportMode.Multiple &&
                existing.Length == cols * rows)
                return existing;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;

            int w = tex.width / cols;
            int h = tex.height / rows;
            var metas = new List<SpriteMetaData>();
            int idx = 0;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int y = tex.height - (r + 1) * h;
                    metas.Add(new SpriteMetaData
                    {
                        name = System.IO.Path.GetFileNameWithoutExtension(path) + "_" + idx,
                        rect = new Rect(c * w, y, w, h),
                        alignment = (int)SpriteAlignment.Center,
                        pivot = new Vector2(0.5f, 0.5f)
                    });
                    idx++;
                }
            }
#pragma warning disable CS0618
            importer.spritesheet = metas.ToArray();
#pragma warning restore CS0618
            importer.SaveAndReimport();

            return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
        }

        public static Dictionary<string, Sprite> LoadMenuPanels()
        {
            const string path = "Assets/Sprites/UI/MenuPanels.png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return new Dictionary<string, Sprite>();

            var existing = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToDictionary(s => s.name, s => s);
            if (importer.textureType == TextureImporterType.Sprite &&
                importer.spriteImportMode == SpriteImportMode.Multiple &&
                existing.ContainsKey("panel_white") && existing.ContainsKey("btn_yellow") && existing.ContainsKey("toggle_on"))
                return existing;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;

            var defs = new (string name, Rect rect)[]
            {
                ("panel_white", new Rect(40, 40, 680, 1040)),
                ("btn_yellow",  new Rect(760, 760, 640, 260)),
                ("btn_violet",  new Rect(760, 440, 640, 260)),
                ("btn_coral",   new Rect(760, 120, 640, 260)),
                ("btn_star",    new Rect(1460, 760, 260, 260)),
                ("toggle_on",   new Rect(1460, 460, 320, 160)),
                ("toggle_off",  new Rect(1460, 240, 320, 160)),
                ("coin_badge",  new Rect(1460, 40, 480, 160)),
            };

#pragma warning disable CS0618
            importer.spritesheet = defs.Select(d => new SpriteMetaData
            {
                name = d.name,
                rect = d.rect,
                alignment = (int)SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f)
            }).ToArray();
#pragma warning restore CS0618
            importer.SaveAndReimport();

            return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToDictionary(s => s.name, s => s);
        }

        public static Sprite[] LoadIcons() => LoadGrid("Assets/Sprites/UI/Icons.png", 4, 3);
        public static Sprite[] LoadLevelButtons() => LoadGrid("Assets/Sprites/UI/LevelButtons.png", 4, 1);
        public static Sprite[] LoadVipChest() => LoadGrid("Assets/Sprites/VipChest.png", 4, 1);
        public static Sprite[] LoadAllBuses() =>
            LoadGrid("Assets/Sprites/Buses.png", 4, 1)
                .Concat(LoadGrid("Assets/Sprites/Buses2.png", 4, 1))
                .ToArray();
    }
}
#endif
