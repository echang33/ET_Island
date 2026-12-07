/*
 * QuitButton.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Connects a UI button to quitting the game or stopping Editor Play mode.
 */

using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class QuitButton : MonoBehaviour
{

    Button button;
    // Start is called before the first frame update
    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Quit);
    }

    void Quit()
    {
        // A built game exits; the Editor stops the current Play session.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnDestroy()
    {
        if (button != null) button.onClick.RemoveListener(Quit);
    }

}
