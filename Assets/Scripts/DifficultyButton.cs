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
            _ => Difficulty.Easy
        };
        UpdateDisplay();
    }

    private void UpdateDisplay() {
        displayText.text = $"Difficulty: {GameSettings.Difficulty}";
    }
}