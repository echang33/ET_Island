using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class OpeningMonologue : MonoBehaviour
{
    public TMP_Text monologueText;
    public GameObject continueText;
    public CanvasGroup gameLogo;

    [TextArea(3, 10)]
    public string[] lines;

    public float typingSpeed = 0.04f;
    public float fadeDuration = 1.5f;
    public float logoHoldTime = 3f;
    public string nextScene;

    private int currentLine = 0;
    private bool isTyping = false;
    private bool isTransitioning = false;
    private Coroutine typingCoroutine;

    void Start()
    {
        gameLogo.alpha = 0;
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
                    StartCoroutine(ShowLogo());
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
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    IEnumerator ShowLogo()
    {
        // Hide the monologue
        monologueText.gameObject.SetActive(false);

        if (continueText != null)
            continueText.SetActive(false);

        // Brief black screen
        yield return new WaitForSecondsRealtime(1f);

        // Fade in the logo
        yield return StartCoroutine(FadeLogo(0f, 1f));

        // Show "Press SPACE to continue"
        if (continueText != null)
            continueText.SetActive(true);

        // Wait until the player presses Space
        yield return new WaitUntil(() =>
            Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame);

        // Hide the continue prompt
        if (continueText != null)
            continueText.SetActive(false);

        // Fade out the logo
        yield return StartCoroutine(FadeLogo(1f, 0f));

        // Load the gameplay scene
        SceneManager.LoadScene(nextScene);
    }

    IEnumerator FadeLogo(float start, float end)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            gameLogo.alpha = Mathf.Lerp(
                start, end, elapsed / fadeDuration);

            yield return null;
        }

        gameLogo.alpha = end;
    }
}
