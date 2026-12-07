/*
 * ClosingMonologue.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Advances the ending monologue and handles its transition back to the opening scene.
 */

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class ClosingMonologue : MonoBehaviour
{
    public TMP_Text monologueText;
    public GameObject continueText;
    public CanvasGroup gameLogo;
    public GameObject endMenu;

    [TextArea(3, 10)]
    public string[] lines;

    public float typingSpeed = 0.04f;
    public float fadeDuration = 1.5f;
    public string restartScene = "OpeningScene";

    private int currentLine = 0;
    private bool isTyping = false;
    private bool isTransitioning = false;
    private Coroutine typingCoroutine;

    void Start()
    {
        gameLogo.alpha = 0f;
        endMenu.SetActive(false);
        ShowLine();
    }

    void Update()
    {
        if (isTransitioning)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (isTyping)
            {
                StopCoroutine(typingCoroutine);
                monologueText.maxVisibleCharacters = int.MaxValue;
                isTyping = false;
            }
            else
            {
                currentLine++;

                if (currentLine < lines.Length)
                {
                    ShowLine();
                }
                else
                {
                    isTransitioning = true;
                    StartCoroutine(ShowEnding());
                }
            }
        }
    }

    void ShowLine()
    {
        typingCoroutine = StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        isTyping = true;

        monologueText.text = lines[currentLine];
        monologueText.ForceMeshUpdate();
        monologueText.maxVisibleCharacters = 0;

        int count = monologueText.textInfo.characterCount;

        for (int i = 1; i <= count; i++)
        {
            monologueText.maxVisibleCharacters = i;

            yield return new WaitForSecondsRealtime(
                typingSpeed);
        }

        isTyping = false;
    }

    IEnumerator ShowEnding()
    {
        // Hide the monologue
        monologueText.gameObject.SetActive(false);

        if (continueText != null)
            continueText.SetActive(false);

        // Brief black screen
        yield return new WaitForSecondsRealtime(1f);

        // Fade in the logo
        yield return StartCoroutine(FadeLogo(0f, 1f));

        // Display the ending buttons
        endMenu.SetActive(true);

        // Allow the player to use the mouse
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    IEnumerator FadeLogo(float start, float end)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            gameLogo.alpha = Mathf.Lerp(
                start, end, elapsed / fadeDuration);

            yield return null;
        }

        gameLogo.alpha = end;
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(restartScene);
    }

    public void ExitGame()
    {
        Debug.Log("Exiting Killswitch");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}
