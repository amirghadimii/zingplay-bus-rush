using System;
using UnityEngine;

namespace ZingPlay.BusRush
{
    /// <summary>
    /// Daily reward: come back tomorrow, get coins. Day 1: 100, Day 2: 150, Day 3: 200, Day 4: 250, Day 5: 300, Day 6: 400, Day 7: 500 + chest.
    /// Streak resets if a day is missed. Date stored as yyyy-MM-dd in PlayerPrefs. No server.
    /// </summary>
    public static class DailyRewardManager
    {
        static readonly int[] Rewards = { 100, 150, 200, 250, 300, 400, 500 };

        public static bool LastClaimGrantedChest { get; private set; }

        public static bool CanClaimToday()
        {
            string last = PlayerPrefs.GetString("zingplay_last_claim", "");
            return last != DateTime.Now.ToString("yyyy-MM-dd");
        }

        public static int ClaimToday()
        {
            LastClaimGrantedChest = false;
            if (!CanClaimToday()) return 0;
            string last = PlayerPrefs.GetString("zingplay_last_claim", "");
            int streak = PlayerPrefs.GetInt("zingplay_streak", 0);
            bool consecutive = false;
            if (DateTime.TryParse(last, out var d)) consecutive = (DateTime.Now.Date - d.Date).Days == 1;
            streak = consecutive ? Mathf.Min(streak + 1, 7) : 1;
            int reward = Rewards[streak - 1];
            if (streak == 7)
            {
                LastClaimGrantedChest = true;
                reward += 200; // Day 7 chest bonus
            }
            CoinManager.SetCoins(CoinManager.GetCoins() + reward);
            PlayerPrefs.SetInt("zingplay_streak", streak);
            PlayerPrefs.SetString("zingplay_last_claim", DateTime.Now.ToString("yyyy-MM-dd"));
            PlayerPrefs.Save();
            return reward;
        }

        public static int CurrentStreak() => PlayerPrefs.GetInt("zingplay_streak", 0);
    }
}
