/*
 * MainMenuController.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Loads the tutorial or main level from menu buttons through the loading screen.
 */

using UnityEngine;

public class MainMenuController : MonoBehaviour {
    [SerializeField] private string tutorialScene = "TutorialLevel";
    [SerializeField] private string mainScene = "MainLevel";

    public void OnTutorialClicked() {
        LoadScene(tutorialScene);
    }

    public void OnPlayClicked() {
        LoadScene(mainScene);
    }

    private void LoadScene(string sceneName) {
        if (string.IsNullOrWhiteSpace(sceneName)) {
            Debug.LogError("A scene name has not been set.", this);
            return;
        }

        LoadingScreen.LoadScene(sceneName);
    }
}
