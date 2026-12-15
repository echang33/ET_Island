using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DifficultyButton : MonoBehaviour {
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text displayText;

    private void Awake() {
        button.onClick.AddListener(CycleDifficulty);
        UpdateDisplay();
    }

    private void OnDestroy() {
        button.onClick.RemoveListener(CycleDifficulty);
    }

    private void CycleDifficulty() {
        GameSettings.Difficulty = GameSettings.Difficulty switch {
            Difficulty.Easy => Difficulty.Normal,
            Difficulty.Normal => Difficulty.Hard,
            Difficulty.Hard => Difficulty.AI,
            _ => Difficulty.Easy
        };
        UpdateDisplay();
    }

    private void UpdateDisplay() {
        switch (GameSettings.Difficulty) {
            case Difficulty.Easy:
                displayText.text = "Difficulty: Noob";
                break;
            case Difficulty.Normal:
                displayText.text = "Difficulty: Pro";
                break;
            case Difficulty.Hard:
                displayText.text = "Difficulty: Hacker";
                break;
            case Difficulty.AI:
                displayText.text = "Difficulty: AI";
                break;
        }
    }
}