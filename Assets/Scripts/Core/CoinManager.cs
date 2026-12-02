using UnityEngine;

namespace ZingPlay.BusRush
{
    /// <summary>
    /// Coins + unlocked level, saved in PlayerPrefs. v1 only — no server, no account.
    /// Monetisation stubs (Bazaar IAP / Tapsell) live in Monetisation.cs, not here.
    /// </summary>
    public static class CoinManager
    {
        const string CoinsKey = "zingplay_coins";
        const string LevelKey = "zingplay_unlocked_level";

        public static int GetCoins() => PlayerPrefs.GetInt(CoinsKey, 100);
        public static void SetCoins(int v) { PlayerPrefs.SetInt(CoinsKey, Mathf.Max(0, v)); PlayerPrefs.Save(); }
        public static int GetUnlockedLevel() => PlayerPrefs.GetInt(LevelKey, 1);
        public static void SetUnlockedLevel(int v)
        {
            int cur = GetUnlockedLevel();
            if (v > cur) { PlayerPrefs.SetInt(LevelKey, v); PlayerPrefs.Save(); }
        }
    }
}
