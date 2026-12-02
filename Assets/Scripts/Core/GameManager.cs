using UnityEngine;

namespace ZingPlay.BusRush
{
    public enum GameState { Menu, Playing, Win, Lose }

    /// <summary>
    /// Bus Rush — GameManager. Single source of truth for state, lives, coins, level.
    /// ZingPlay rule: no tutorial text. Level 1 teaches by animation only.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Config")]
        public int maxLives = 3;
        public int level = 1;

        public GameState State { get; private set; } = GameState.Menu;
        public int Lives { get; private set; }
        public int Coins { get; private set; }
        public int BoardedCount { get; private set; }
        public int TargetCount { get; private set; }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Lives = maxLives;
            Coins = CoinManager.GetCoins();
            TargetCount = LevelManager.GetTargetForLevel(level);
        }

        public void StartLevel(int levelNumber)
        {
            level = levelNumber;
            Lives = maxLives;
            BoardedCount = 0;
            TargetCount = LevelManager.GetTargetForLevel(level);
            State = GameState.Playing;
            UIManager.Instance?.ShowGameplay(level, Lives, Coins, TargetCount);
        }

        public void OnPassengerBoarded(PassengerColor color, int coinReward = 10)
        {
            if (State != GameState.Playing) return;
            BoardedCount++;
            Coins += coinReward;
            CoinManager.SetCoins(Coins);
            UIManager.Instance?.UpdateHUD(Lives, Coins, BoardedCount, TargetCount);
            if (BoardedCount >= TargetCount) WinLevel();
        }

        public void OnWrongBoard()
        {
            if (State != GameState.Playing) return;
            Lives--;
            UIManager.Instance?.UpdateHUD(Lives, Coins, BoardedCount, TargetCount);
            UIManager.Instance?.ShakeWrong();
            if (Lives <= 0) LoseLevel();
        }

        void WinLevel()
        {
            State = GameState.Win;
            int bonus = 50 + level * 10;
            Coins += bonus;
            CoinManager.SetCoins(Coins);
            CoinManager.SetUnlockedLevel(level + 1);
            UIManager.Instance?.ShowWin(bonus, Coins);
        }

        void LoseLevel()
        {
            State = GameState.Lose;
            UIManager.Instance?.ShowLose();
        }

        public void AddCoins(int amount)
        {
            Coins += amount;
            CoinManager.SetCoins(Coins);
            UIManager.Instance?.UpdateHUD(Lives, Coins, BoardedCount, TargetCount);
        }
    }
}
