using UnityEngine;

public enum Difficulty {
    Easy,
    Normal,
    Hard
}

public static class GameSettings {
    private const string PreferenceKey = "GameDifficulty";

    public static Difficulty Difficulty
    {
        get => (Difficulty)PlayerPrefs.GetInt(PreferenceKey, (int)Difficulty.Normal);
        set
        {
            PlayerPrefs.SetInt(PreferenceKey, (int)value);
            PlayerPrefs.Save();
        }
    }
}