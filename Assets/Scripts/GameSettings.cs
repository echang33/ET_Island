using UnityEngine;

public enum Difficulty
{
    Easy,
    Normal,
    Hard,
    AI
}

public static class GameSettings
{
    private const string DifficultyKey = "GameDifficulty";
    private const string UseFixedSeedKey = "UseFixedSeed";
    private const string SeedKey = "FixedSeed";

    public static Difficulty Difficulty
    {
        get => (Difficulty)PlayerPrefs.GetInt(
            DifficultyKey, (int)Difficulty.Normal);
        set
        {
            PlayerPrefs.SetInt(DifficultyKey, (int)value);
            PlayerPrefs.Save();
        }
    }

    public static bool UseFixedSeed
    {
        get => PlayerPrefs.GetInt(UseFixedSeedKey, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(UseFixedSeedKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    public static int Seed
    {
        get => PlayerPrefs.GetInt(SeedKey, 0);
        set
        {
            PlayerPrefs.SetInt(SeedKey, value);
            PlayerPrefs.Save();
        }
    }
}