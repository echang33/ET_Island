using UnityEngine;
using UnityEngine.SceneManagement;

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

        SceneManager.LoadScene(sceneName);
    }
}
