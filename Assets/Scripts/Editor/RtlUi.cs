#if UNITY_EDITOR
using RTLTMPro;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace ZingPlay.BusRush.Editor
{
    /// <summary>
    /// ONE place for all Persian UI text. Why it exists:
    /// Unity's built-in UI Text + TextMeshPro have NO Arabic/Persian shaping engine —
    /// they draw each letter in its isolated form, in storage order, so Persian comes
    /// out disconnected and reversed (that was the "افتضاح" Settings screenshot).
    /// RTLTextMeshPro (fork hk1ll3r/RTLTMPro, Unity 6 release Apr 2026) reshapes the
    /// letters into presentation forms and reorders the line RTL, and Vazirmatn is the
    /// font (Arial/LegacyRuntime has no Persian shaping at all).
    /// Every builder MUST use RtlUi.MakeText / MakeButton — never UnityEngine.UI.Text.
    /// Font asset is created from Assets/Fonts/Vazirmatn-Bold.ttf with a DYNAMIC SDF
    /// atlas, so any Persian glyph (incl. presentation forms) is generated on demand.
    /// </summary>
    public static class RtlUi
    {
        public const string FontTtfPath = "Assets/Fonts/Vazirmatn-Bold.ttf";
        public const string FontAssetPath = "Assets/Fonts/Vazirmatn-Bold SDF.asset";
        public static readonly Color Ink = new Color(0.08f, 0.06f, 0.12f);

        /// <summary>
        /// TMP_Settings must exist before CreateFontAsset runs: in batch mode
        /// TMP_FontAsset.CreateFontAsset throws NullReferenceException inside
        /// TMP_Settings.get_clearDynamicDataOnBuild when no TMP Settings asset
        /// exists in the project (this project never imported TMP Essential
        /// Resources). First try importing the Essential Resources package from
        /// the ugui package cache; if that fails, create a minimal TMP Settings
        /// asset ourselves (a non-null instance is all CreateFontAsset needs).
        /// </summary>
        static void EnsureTmpSettings()
        {
            if (TMP_Settings.GetSettings() != null) return;
            try
            {
                string pkgRoot = System.IO.Path.GetFullPath(
                    System.IO.Path.Combine(Application.dataPath, "..", "Library", "PackageCache"));
                if (System.IO.Directory.Exists(pkgRoot))
                {
                    var files = System.IO.Directory.GetFiles(pkgRoot,
                        "TMP Essential Resources.unitypackage",
                        System.IO.SearchOption.AllDirectories);
                    if (files.Length > 0)
                    {
                        AssetDatabase.ImportPackage(files[0], false);
                        AssetDatabase.Refresh();
                        if (TMP_Settings.GetSettings() != null)
                        {
                            Debug.Log("[RtlUi] Imported TMP Essential Resources.");
                            return;
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[RtlUi] TMP Essential Resources import failed: " + e.Message);
            }
            if (!AssetDatabase.IsValidFolder("Assets/TextMesh Pro"))
                AssetDatabase.CreateFolder("Assets", "TextMesh Pro");
            if (!AssetDatabase.IsValidFolder("Assets/TextMesh Pro/Resources"))
                AssetDatabase.CreateFolder("Assets/TextMesh Pro", "Resources");
            var settings = ScriptableObject.CreateInstance<TMP_Settings>();
            AssetDatabase.CreateAsset(settings, "Assets/TextMesh Pro/Resources/TMP Settings.asset");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[RtlUi] Created minimal TMP Settings asset (fallback).");
        }

        [MenuItem("ZingPlay/Create Vazirmatn Font Asset")]
        public static void CreateVazirmatnFontAsset()
        {
            Debug.Log("[RtlUi] CreateVazirmatnFontAsset START");
            EnsureTmpSettings();
            var font = AssetDatabase.LoadAssetAtPath<Font>(FontTtfPath);
            if (font == null)
                throw new System.Exception("[RtlUi] Vazirmatn TTF missing at " + FontTtfPath);

            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
            if (existing != null)
                AssetDatabase.DeleteAsset(FontAssetPath);

            var asset = TMP_FontAsset.CreateFontAsset(
                font, 90, 4, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);

            const string chars =
                "ابپتثجچحخدذرزژسشصضطظعغفقکگلمنوهیآأإؤئءة" +
                "۰۱۲۳۴۵۶۷۸۹" +
                "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz" +
                "0123456789" +
                " !?.,:;+-*/=()[]{}%#@&_—–«»'\"\n\t";
            asset.TryAddCharacters(chars);

            AssetDatabase.CreateAsset(asset, FontAssetPath);
            if (asset.atlasTexture != null && string.IsNullOrEmpty(AssetDatabase.GetAssetPath(asset.atlasTexture)))
                AssetDatabase.AddObjectToAsset(asset.atlasTexture, asset);
            if (asset.material != null && string.IsNullOrEmpty(AssetDatabase.GetAssetPath(asset.material)))
                AssetDatabase.AddObjectToAsset(asset.material, asset);

            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            int count = asset.atlasTextures != null ? asset.atlasTextures.Length : 0;
            Debug.Log("[RtlUi] Font asset OK: atlasTextures = " + count);
            if (count == 0)
            {
                AssetDatabase.DeleteAsset(FontAssetPath);
                throw new System.Exception("[RtlUi] atlasTextures is null or empty — deleted incomplete asset.");
            }
        }

        public static TMP_FontAsset EnsureFontAsset()
        {
            var asset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
            if (asset != null) return asset;

            EnsureTmpSettings();

            // CreateFontAsset needs the TMP distance-field shader, and
            // Shader.Find returns null in -nographics batch mode (the graphics
            // device is off, so no shader is loaded) — that is the
            // ArgumentNullException "Parameter name: shader" from retry #2.
            // The batch runs MUST NOT pass -nographics. Log the result so the
            // agent can report whether the shader was found.
            var sdfShader = Shader.Find("TextMeshPro/Distance Field");
            Debug.Log("[RtlUi] TMP shader TextMeshPro/Distance Field found: " + (sdfShader != null));
            if (sdfShader == null)
                Debug.LogError("[RtlUi] TMP SDF shader NOT found — rerun batch mode WITHOUT -nographics.");

            var font = AssetDatabase.LoadAssetAtPath<Font>(FontTtfPath);
            if (font == null)
            {
                Debug.LogError("[RtlUi] Vazirmatn TTF missing at " + FontTtfPath + " — pull latest main first.");
                return null;
            }
            // NOTE: do NOT use the CreateFontAsset(font, size, padding, GlyphRenderMode, ...)
            // overload — GlyphRenderMode does not exist in this Unity 6 / TextMeshPro 4
            // (compile error CS0103, 2026-12-02). The single-arg overload uses defaults
            // and works; the atlas is dynamic, so Persian glyphs are generated on demand.
            asset = TMP_FontAsset.CreateFontAsset(font);
            AssetDatabase.CreateAsset(asset, FontAssetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[RtlUi] Created TMP font asset: " + FontAssetPath);
            return asset;
        }

        public static RTLTextMeshPro MakeText(Transform parent, string content, float size,
            Color color, Vector2 pos, float w = 900, float h = 120)
        {
            var go = new GameObject("Text_" + content.Substring(0, System.Math.Min(8, content.Length)));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<RTLTextMeshPro>();
            t.font = EnsureFontAsset();
            t.text = content;
            t.fontSize = size;
            t.color = color;
            t.alignment = TextAlignmentOptions.Center;
            t.isRightToLeftText = true;
            t.textWrappingMode = TextWrappingModes.NoWrap; // (enableWordWrapping is obsolete in TMP 4)
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(w, h);
            return t;
        }

        public static Button MakeButton(Transform parent, string label, Color bg,
            Vector2 pos, Vector2 size, Color? labelColor = null, float labelSize = 44)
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
            var txt = txtGO.AddComponent<RTLTextMeshPro>();
            txt.font = EnsureFontAsset();
            txt.text = label;
            txt.fontSize = labelSize;
            txt.color = labelColor ?? Ink;
            txt.alignment = TextAlignmentOptions.Center;
            txt.isRightToLeftText = true;
            var trt = txtGO.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
            return btn;
        }

        /// <summary>Full-screen BRT station background (Assets/Sprites/UI/Background.png).
        /// Added FIRST so it sits behind every other UI element.</summary>
        public static void AddBackground(Transform canvasTransform)
        {
            var bg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/UI/Background.png");
            if (bg == null) { Debug.LogWarning("[RtlUi] Background.png not found — pull latest main."); return; }
            var go = new GameObject("Background");
            go.transform.SetParent(canvasTransform, false);
            var img = go.AddComponent<Image>();
            img.sprite = bg;
            img.preserveAspect = true;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            go.transform.SetAsFirstSibling();
        }
    }
}
#endif
