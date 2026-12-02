using UnityEngine;

namespace ZingPlay.BusRush
{
    public enum GameState { Menu, Playing, Win, Lose }

    /// <summary>
    /// Bus Rush — GameManager. Single source of truth for state, lives, coins, level, timer, stars, chest.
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
        public float TimeRemaining { get; private set; }
        public int LastWinStars { get; private set; }
        public bool LastWinGrantedChest { get; private set; }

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
            if (Instance == null) Instance = this;
            level = levelNumber;
            Lives = maxLives;
            BoardedCount = 0;
            TargetCount = LevelManager.GetTargetForLevel(level);
            TimeRemaining = LevelManager.GetTimeLimitForLevel(level);
            LastWinStars = 0;
            LastWinGrantedChest = false;
            State = GameState.Playing;
            UIManager.Instance?.ShowGameplay(level, Lives, Coins, TargetCount);
        }

        void Update()
        {
            if (State != GameState.Playing) return;
            if (LevelManager.HasTimer(level))
                TickTimer(Time.deltaTime);
        }

        public void TickTimer(float dt)
        {
            if (State != GameState.Playing || !LevelManager.HasTimer(level)) return;
            TimeRemaining -= dt;
            if (TimeRemaining <= 0f)
            {
                TimeRemaining = 0f;
                LoseLevel();
            }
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
            LastWinStars = Lives >= 3 ? 3 : (Lives == 2 ? 2 : 1);
            int prevStars = PlayerPrefs.GetInt("zingplay_stars_" + level, 0);
            if (LastWinStars > prevStars)
                PlayerPrefs.SetInt("zingplay_stars_" + level, LastWinStars);

            LastWinGrantedChest = (level % 5 == 0);
            if (LastWinGrantedChest)
            {
                bonus += 100; // milestone chest coins
                CollectionManager.UnlockDriver(1 + level / 5);
            }

            Coins += bonus;
            CoinManager.SetCoins(Coins);
            CoinManager.SetUnlockedLevel(level + 1);
            PlayerPrefs.Save();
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
