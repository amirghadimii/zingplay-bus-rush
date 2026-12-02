using UnityEngine;

namespace ZingPlay.BusRush
{
    /// <summary>
    /// Collection + Shop (one meta system, two pages).
    /// Buses: 8 skins — Red 1 (free), Blue 3 (free), Green 7 (200 coins), Yellow 9 (500), Violet Zing (1000), Coral (1500), Gold (3000), Rainbow (5000).
    /// Drivers: 10 — first 2 free, rest unlock every 5 levels. Buying = coins only in v1, no real money.
    /// Prices are in CoinManager coins. Ownership saved in PlayerPrefs: zingplay_bus_<id>, zingplay_driver_<id>.
    /// </summary>
    public static class CollectionManager
    {
        public static readonly string[] BusNames = { "قرمز ۱", "آبی ۳", "سبز ۷", "زرد ۹", "بنفش زینگ", "مرجانی", "طلایی", "رنگین‌کمان" };
        public static readonly int[] BusPrices = { 0, 0, 200, 500, 1000, 1500, 3000, 5000 };
        public static readonly string[] DriverNames = { "علی", "سارا", "رضا", "مریم", "امیر", "نگار", "حسین", "زهرا", "کیان", "آیدا" };

        public static bool OwnsBus(int id) => id < 2 || PlayerPrefs.GetInt("zingplay_bus_" + id, 0) == 1;
        public static bool BuyBus(int id)
        {
            if (OwnsBus(id)) return true;
            int price = BusPrices[id];
            if (CoinManager.GetCoins() < price) return false;
            CoinManager.SetCoins(CoinManager.GetCoins() - price);
            PlayerPrefs.SetInt("zingplay_bus_" + id, 1);
            PlayerPrefs.Save();
            return true;
        }
        public static bool OwnsDriver(int id) => PlayerPrefs.GetInt("zingplay_driver_" + id, id < 2 ? 1 : 0) == 1;
        public static void UnlockDriver(int id)
        {
            if (id < 0 || id >= DriverNames.Length) return;
            PlayerPrefs.SetInt("zingplay_driver_" + id, 1);
            PlayerPrefs.Save();
        }
        public static int SelectedBus() => PlayerPrefs.GetInt("zingplay_selected_bus", 0);
        public static void SelectBus(int id) { if (OwnsBus(id)) { PlayerPrefs.SetInt("zingplay_selected_bus", id); PlayerPrefs.Save(); } }
    }
}
