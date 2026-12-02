using System.Collections.Generic;
using UnityEngine;

namespace ZingPlay.BusRush
{
    public enum AppLanguage { FA, EN }

    /// <summary>
    /// T4.5 Language toggle (FA / EN) persisted in PlayerPrefs.
    /// </summary>
    public static class Localization
    {
        const string PrefKey = "zingplay_lang";

        static readonly Dictionary<string, (string fa, string en)> Table = new Dictionary<string, (string, string)>
        {
            { "play",       ("بزن بریم!", "Play!") },
            { "win",        ("آفرین!", "Well Done!") },
            { "lose",       ("ای بابا! یه بار دیگه", "Oh no! Try Again") },
            { "shop",       ("فروشگاه", "Shop") },
            { "settings",   ("تنظیمات", "Settings") },
            { "collection", ("کالکشن من", "My Collection") },
            { "home",       ("خانه", "Home") },
        };

        public static AppLanguage Current
        {
            get => (AppLanguage)PlayerPrefs.GetInt(PrefKey, (int)AppLanguage.FA);
            set { PlayerPrefs.SetInt(PrefKey, (int)value); PlayerPrefs.Save(); }
        }

        public static AppLanguage Toggle()
        {
            Current = Current == AppLanguage.FA ? AppLanguage.EN : AppLanguage.FA;
            return Current;
        }

        public static string Get(string key)
        {
            if (!Table.TryGetValue(key, out var pair)) return key;
            return Current == AppLanguage.FA ? pair.fa : pair.en;
        }
    }
}
