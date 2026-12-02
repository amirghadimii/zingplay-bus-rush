using RTLTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ZingPlay.BusRush
{
    /// <summary>
    /// HUD + Menu + Win/Lose. Persian text via RTLTextMeshPro + Vazirmatn (RtlUi) —
    /// legacy UI Text has no Persian shaping. No emoji in strings: Vazirmatn has no emoji glyphs.
    /// ZingPlay colours: Yellow #FFD60A button, Violet #6C2BFF title, Cream #FFF8E6 background.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("Assign in SceneBuilder")]
        public RTLTextMeshPro coinText;
        public RTLTextMeshPro livesText;
        public RTLTextMeshPro levelText;
        public RTLTextMeshPro progressText;
        public GameObject menuPanel;
        public GameObject gameplayPanel;
        public GameObject winPanel;
        public GameObject losePanel;
        public RTLTextMeshPro winText;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void ShowGameplay(int level, int lives, int coins, int target)
        {
            menuPanel?.SetActive(false);
            winPanel?.SetActive(false);
            losePanel?.SetActive(false);
            gameplayPanel?.SetActive(true);
            UpdateHUD(lives, coins, 0, target);
            if (levelText != null) levelText.text = "مرحله " + level.ToPersianDigits();
        }

        public void UpdateHUD(int lives, int coins, int boarded, int target)
        {
            if (coinText != null) coinText.text = "سکه " + coins.ToPersianDigits();
            if (livesText != null) livesText.text = "جان " + lives.ToPersianDigits();
            if (progressText != null) progressText.text = boarded.ToPersianDigits() + " / " + target.ToPersianDigits();
        }

        public void ShowWin(int bonus, int totalCoins)
        {
            gameplayPanel?.SetActive(false);
            if (winPanel != null) winPanel.SetActive(true);
            if (winText != null) winText.text = "آفرین!\nجایزه: " + bonus.ToPersianDigits() + " سکه";
            UpdateHUD(GameManager.Instance.Lives, totalCoins, GameManager.Instance.BoardedCount, GameManager.Instance.TargetCount);
        }

        public void ShowLose()
        {
            gameplayPanel?.SetActive(false);
            if (losePanel != null) losePanel.SetActive(true);
        }

        public void ShakeWrong()
        {
            // v1: quick red flash via lives text colour. Juice polish in T3.
            if (livesText != null) livesText.color = Color.red;
            Invoke(nameof(ResetLivesColor), 0.3f);
        }

        void ResetLivesColor()
        {
            if (livesText != null) livesText.color = Color.white;
        }

        // Button hooks (assign in SceneBuilder)
        public void OnPlayButton() => GameManager.Instance?.StartLevel(CoinManager.GetUnlockedLevel());
        public void OnNextButton() => GameManager.Instance?.StartLevel(GameManager.Instance.level + 1);
        public void OnRetryButton() => GameManager.Instance?.StartLevel(GameManager.Instance.level);
        public void OnMenuButton()
        {
            if (menuPanel != null) menuPanel.SetActive(true);
            gameplayPanel?.SetActive(false);
            winPanel?.SetActive(false);
            losePanel?.SetActive(false);
        }
    }

    public static class PersianDigits
    {
        public static string ToPersianDigits(this int n)
        {
            return n.ToString().Replace('0', '۰').Replace('1', '۱').Replace('2', '۲').Replace('3', '۳').Replace('4', '۴')
                .Replace('5', '۵').Replace('6', '۶').Replace('7', '۷').Replace('8', '۸').Replace('9', '۹');
        }
    }
}
