using RTLTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ZingPlay.BusRush
{
    /// <summary>
    /// LevelSelect page: winding path of 50 round level buttons.
    /// Locked levels are grey + lock icon, unlocked are yellow, current is violet + bus icon.
    /// Built by SceneBuilderMenus. Tap a button = MenuManager.PlayLevel(n).
    /// </summary>
    public class LevelSelectManager : MonoBehaviour
    {
        public Transform buttonParent;
        public GameObject levelButtonPrefab;
        public RTLTextMeshPro titleText;

        void Start()
        {
            // SceneBuilderMenus already built the 50 real buttons in the scene.
            // Only build them at runtime when a prefab + parent were assigned in the Inspector.
            if (buttonParent == null || levelButtonPrefab == null) return;
            int unlocked = CoinManager.GetUnlockedLevel();
            if (titleText != null) titleText.text = "انتخاب مرحله";
            for (int i = 1; i <= 50; i++)
            {
                var go = levelButtonPrefab != null
                    ? Instantiate(levelButtonPrefab, buttonParent)
                    : new GameObject("Level_" + i);
                if (buttonParent != null && levelButtonPrefab == null) go.transform.SetParent(buttonParent);
                var btn = go.GetComponent<Button>() ?? go.AddComponent<Button>();
                var txt = go.GetComponentInChildren<RTLTextMeshPro>();
                if (txt != null) txt.text = i.ToPersianDigits();
                int level = i;
                bool isLocked = i > unlocked;
                btn.interactable = !isLocked;
                if (isLocked && txt != null) txt.text = "قفل";
                btn.onClick.AddListener(() => MenuManager.PlayLevel(level));
            }
        }
    }
}
