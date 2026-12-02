using UnityEngine;

namespace ZingPlay.BusRush
{
    /// <summary>
    /// Level curve from game-01 spec. Difficulty = more passengers + more colours + faster queue.
    /// Never changes the rule — only the numbers.
    /// L1-10: 2 colours, target 8. L11-25: 3 colours + VIP, target 12. L26-50: 4 colours + timer, target 16.
    /// </summary>
    public static class LevelManager
    {
        public static int GetTargetForLevel(int level)
        {
            if (level <= 10) return 8;
            if (level <= 25) return 12;
            return 16;
        }

        public static int GetColorCountForLevel(int level)
        {
            if (level <= 10) return 2;
            if (level <= 25) return 3;
            return 4;
        }

        public static float GetSpawnIntervalForLevel(int level)
        {
            // Starts at 1.6s on level 1, minus 0.02s per level, floor at 0.7s.
            return Mathf.Max(0.7f, 1.6f - Mathf.Max(0, level - 1) * 0.02f);
        }

        public static bool HasVIP(int level) => level >= 11;
        public static bool HasTimer(int level) => level >= 26;
        public static float GetTimeLimitForLevel(int level) => HasTimer(level) ? 60f : 0f;

        public static PassengerColor[] GetColorsForLevel(int level)
        {
            int n = GetColorCountForLevel(level);
            var all = new[] { PassengerColor.Red, PassengerColor.Blue, PassengerColor.Green, PassengerColor.Yellow };
            var result = new PassengerColor[n];
            for (int i = 0; i < n; i++) result[i] = all[i];
            return result;
        }
    }
}
