using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZingPlay.BusRush
{
    /// <summary>
    /// All menu pages. One manager, scene names are the contract.
    /// Pages: MainMenu, LevelSelect, Collection, Shop, Settings, DailyReward, Gameplay, Win, Lose.
    /// Win/Lose are panels inside Gameplay, not separate scenes.
    /// Persian, Vazirmatn in T4. Buttons: max 3 per page, min 56dp, yellow #FFD60A primary.
    /// </summary>
    public static class MenuManager
    {
        public const string MainMenu = "MainMenu";
        public const string LevelSelect = "LevelSelect";
        public const string Collection = "Collection";
        public const string Shop = "Shop";
        public const string Settings = "Settings";
        public const string Gameplay = "Gameplay";

        public static void GoMainMenu() => SceneManager.LoadScene(MainMenu);
        public static void GoLevelSelect() => SceneManager.LoadScene(LevelSelect);
        public static void GoCollection() => SceneManager.LoadScene(Collection);
        public static void GoShop() => SceneManager.LoadScene(Shop);
        public static void GoSettings() => SceneManager.LoadScene(Settings);
        public static void PlayLevel(int level)
        {
            PlayerPrefs.SetInt("zingplay_selected_level", level);
            PlayerPrefs.Save();
            SceneManager.LoadScene(Gameplay);
        }
        public static void PlayNext() => PlayLevel(CoinManager.GetUnlockedLevel());
        public static int SelectedLevel() => PlayerPrefs.GetInt("zingplay_selected_level", CoinManager.GetUnlockedLevel());
    }
}
