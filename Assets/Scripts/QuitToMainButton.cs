/*
 * QuitToMainButton.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Connects a UI button to loading the main menu scene.
 */

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class QuitToMainButton : MonoBehaviour
{
    [SerializeField] private string mainMenuScene = "MainMenu";

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(LoadMainMenu);
    }

    private void LoadMainMenu()
    {
        SceneManager.LoadScene(mainMenuScene);
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(LoadMainMenu);
    }
}