/*
 * HeartUI.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Dynamically displays remaining lives
 * based on the selected difficulty.
 */

using UnityEngine;
using UnityEngine.UI;

public class HeartUI : MonoBehaviour
{
    public Image heartPrefab;
    public Transform heartContainer;

    public Image[] hearts;
    public int lives;

    private void Awake()
    {
        lives = GameSettings.StartingLives;

        if (heartPrefab == null || heartContainer == null)
        {
            Debug.LogWarning("HeartUI is missing its heart prefab or container.", this);
            return;
        }

        hearts = new Image[lives];

        for (int i = 0; i < lives; i++)
        {
            hearts[i] = Instantiate(
                heartPrefab, heartContainer);

            hearts[i].color = Color.white;
        }
    }

    public void LoseHeart()
    {
        if (lives <= 0) return;

        lives--;

        if (hearts != null && lives < hearts.Length && hearts[lives] != null)
            hearts[lives].color = Color.gray;
    }
}
