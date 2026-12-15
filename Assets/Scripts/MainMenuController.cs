/*
 * MainMenuController.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Loads the tutorial or main level from menu buttons through the loading screen.
 */

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string tutorialScene = "TutorialLevel";
    [SerializeField] private string mainScene = "MainLevel";

    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Seed Settings")]
    [SerializeField] private Toggle fixedSeedToggle;
    [SerializeField] private TMP_InputField seedInputField;

    private void Start()
    {
        if (fixedSeedToggle != null)
            fixedSeedToggle.isOn = GameSettings.UseFixedSeed;

        if (seedInputField != null)
            seedInputField.text = GameSettings.Seed.ToString();

        ShowMainPanel();
        UpdateSeedInputState();
    }

    public void OnTutorialClicked()
    {
        SaveSeedSettings();
        LoadScene(tutorialScene);
    }

    public void OnPlayClicked()
    {
        SaveSeedSettings();
        LoadScene(mainScene);
    }

    public void OnSettingsClicked()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);

        UpdateSeedInputState();
    }

    public void OnBackClicked()
    {
        SaveSeedSettings();
        ShowMainPanel();
    }

    // Connect the Toggle's On Value Changed (Boolean) event to this method.
    public void OnFixedSeedToggleChanged(bool useFixedSeed)
    {
        GameSettings.UseFixedSeed = useFixedSeed;
        UpdateSeedInputState();
    }

    private void SaveSeedSettings()
    {
        if (fixedSeedToggle != null)
            GameSettings.UseFixedSeed = fixedSeedToggle.isOn;

        if (seedInputField != null &&
            int.TryParse(seedInputField.text, out int seed))
        {
            GameSettings.Seed = seed;
        }
    }

    private void UpdateSeedInputState()
    {
        if (seedInputField != null && fixedSeedToggle != null)
            seedInputField.interactable = fixedSeedToggle.isOn;
    }

    private void ShowMainPanel()
    {
        if (mainPanel != null) mainPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    private void LoadScene(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("A scene name has not been set.", this);
            return;
        }

        LoadingScreen.LoadScene(sceneName);
    }
}