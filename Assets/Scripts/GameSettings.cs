/*
 * GameSettings.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Stores persistent difficulty and seed settings and provides difficulty-specific starting lives and labels.
 */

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

    public static string DifficultyLabel => Difficulty switch
    {
        Difficulty.Easy => "Difficulty: Noob",
        Difficulty.Hard => "Difficulty: Hacker",
        Difficulty.AI => "Difficulty: AI",
        _ => "Difficulty: Pro"
    };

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

    public static int StartingLives
    {
        get
        {
            switch (Difficulty)
            {
                case Difficulty.Easy:
                    return 5;

                case Difficulty.Normal:
                    return 3;

                case Difficulty.Hard:
                    return 2;

                case Difficulty.AI:
                    return 1;

                default:
                    return 3;
            }
        }
    }
}
