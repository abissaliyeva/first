using System;
using System.Collections.Generic;
using UnityEngine;

public static class Loc
{
    public static event Action Changed;
    public static string Lang { get; private set; } = "en";

    static readonly Dictionary<string, string[]> table = new()
    {
        ["start"]        = new[] { "Start", "Старт", "Бастау" },
        ["quit"]         = new[] { "Quit", "Выход", "Шығу" },
        ["back"]         = new[] { "Back", "Назад", "Артқа" },
        ["language"]     = new[] { "Language", "Язык", "Тіл" },
        ["music_volume"] = new[] { "Music volume", "Громкость музыки", "Музыка дыбысы" },
        ["music"]        = new[] { "Music", "Музыка", "Музыка" },
        ["sfx"]          = new[] { "SFX", "Звуки", "Дыбыстар" },
        ["privacy"]      = new[] { "Privacy Policy", "Политика конфиденциальности", "Құпиялылық саясаты" },
        ["reset"]        = new[] { "Reset Progress", "Сбросить прогресс", "Прогресті өшіру" },
        ["reset_msg"]    = new[] { "Reset all progress?\nLevels, stars and settings will be erased.",
                                   "Сбросить весь прогресс?\nУровни, звёзды и настройки будут удалены.",
                                   "Барлық прогресс өшірілсін бе?\nДеңгейлер, жұлдыздар және баптаулар жойылады." },
        ["yes"]          = new[] { "Yes", "Да", "Иә" },
        ["no"]           = new[] { "No", "Нет", "Жоқ" },
        ["rules"]        = new[] { "Use the on-screen buttons to move and jump.\nCollect all the coins to open the portal.\nAvoid enemies and traps.\nDefeat the boss on the last level.",
                                   "Двигайся и прыгай кнопками на экране.\nСобери все монеты, чтобы открыть портал.\nИзбегай врагов и ловушек.\nНа последнем уровне победи босса.",
                                   "Қозғалу мен секіру үшін экрандағы түймелерді қолдан.\nПорталды ашу үшін барлық тиындарды жина.\nЖаулар мен тұзақтардан сақ бол.\nСоңғы деңгейде бастықты жең." },
        ["level_1"]      = new[] { "Level 1", "Уровень 1", "1-деңгей" },
        ["level_2"]      = new[] { "Level 2", "Уровень 2", "2-деңгей" },
        ["level_3"]      = new[] { "Level 3", "Уровень 3", "3-деңгей" },
        ["level_4"]      = new[] { "Level 4", "Уровень 4", "4-деңгей" },

        // game
        ["health"]       = new[] { "Health", "Здоровье", "Денсаулық" },
        ["coins"]        = new[] { "Coins", "Монеты", "Тиындар" },
        ["collect_win"]  = new[] { "Collect all the coins to win!", "Собери все монеты, чтобы победить!", "Жеңу үшін барлық тиындарды жина!" },
        ["collect_more"] = new[] { "Collect all the coins!", "Собери все монеты!", "Барлық тиындарды жина!" },
        ["boss_open"]    = new[] { "Defeat the boss to open the exit!", "Победи босса, чтобы открыть выход!", "Шығуды ашу үшін бастықты жең!" },
        ["boss_first"]   = new[] { "Defeat the boss first!", "Сначала победи босса!", "Алдымен бастықты жең!" },
        ["boss_done"]    = new[] { "Boss defeated!", "Босс побеждён!", "Бастық жеңілді!" },
        ["boss_goal"]    = new[] { "Defeat the boss!", "Победи босса!", "Бастықты жең!" },
        ["game_over"]    = new[] { "Game over", "Игра окончена", "Ойын аяқталды" },
        ["revive"]       = new[] { "+1 Life (ad)", "+1 жизнь (реклама)", "+1 өмір (жарнама)" },
        ["win"]          = new[] { "You Win!", "Победа!", "Жеңдің!" },
        ["next"]         = new[] { "Next level", "Следующий уровень", "Келесі деңгей" },
        ["play_again"]   = new[] { "Play again", "Играть снова", "Қайта ойнау" },
        ["restart"]      = new[] { "Restart", "Заново", "Қайта бастау" },
        ["continue"]     = new[] { "Continue", "Продолжить", "Жалғастыру" },
        ["menu"]         = new[] { "Menu", "Меню", "Мәзір" },
        ["back_menu"]    = new[] { "Back to menu", "В меню", "Мәзірге оралу" },
    };

    static int Idx => Lang == "ru" ? 1 : Lang == "kk" ? 2 : 0;

    public static string T(string key) =>
        table.TryGetValue(key, out var v) ? v[Idx] : key;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        string saved = SaveManager.Instance != null && SaveManager.Instance.Data != null
            ? SaveManager.Instance.Data.language : "";
        if (string.IsNullOrEmpty(saved))
            saved = Application.systemLanguage == SystemLanguage.Russian ? "ru" : "en";
        Lang = saved;
    }

    public static void Set(string lang)
    {
        Lang = lang;
        if (SaveManager.Instance != null && SaveManager.Instance.Data != null)
        {
            SaveManager.Instance.Data.language = lang;
            SaveManager.Instance.Save();
        }
        Changed?.Invoke();
    }
}