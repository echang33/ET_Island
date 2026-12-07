/*
 * OpeningMonologue.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Advances the opening monologue, coordinates narration and prompts, and transitions to the next scene.
 */

using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class OpeningMonologue : MonoBehaviour
{
    public TMP_Text monologueText;
    public GameObject continueText;
    public CanvasGroup gameLogo;

    [TextArea(3, 10)]
    public string[] lines;

    [Header("Narration")]
    [Tooltip("One clip per monologue screen, in the same order as Lines.")]
    public AudioClip[] narrationClips;

    [Tooltip("Optional second clip played after the last screen's main narration.")]
    public AudioClip finalNarrationContinuation;

    public AudioMixerGroup narrationMixerGroup;

    [Range(0f, 1f)]
    public float narrationVolume = 1f;

    public AudioSource backgroundMusic;

    [Tooltip("Background music volume multiplier while narration is playing.")]
    [Range(0f, 1f)]
    public float musicDuringNarration = 0.35f;

    [Header("Timing")]
    public float typingSpeed = 0.04f;
    public float fadeDuration = 1.5f;

    [Header("Scene")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    private int currentLine;
    private bool isTyping;
    private bool isTransitioning;
    private Coroutine typingCoroutine;
    private AudioSource narrationSource;
    private float originalMusicVolume;
    private Coroutine narrationCoroutine;
    private bool isNarrating;

    private void Awake()
    {
        narrationSource = gameObject.AddComponent<AudioSource>();
        narrationSource.playOnAwake = false;
        narrationSource.loop = false;
        narrationSource.spatialBlend = 0f;
        narrationSource.outputAudioMixerGroup = narrationMixerGroup;

        if (backgroundMusic != null)
            originalMusicVolume = backgroundMusic.volume;
    }

    private void Start()
    {
        if (monologueText == null || gameLogo == null)
        {
            Debug.LogError("OpeningMonologue requires Monologue Text and Game Logo references.", this);
            enabled = false;
            return;
        }

        if (lines == null || lines.Length == 0)
        {
            Debug.LogError("OpeningMonologue needs at least one line.", this);
            enabled = false;
            return;
        }

        if (narrationClips != null && narrationClips.Length != lines.Length)
        {
            Debug.LogWarning(
                "Opening narration should have one clip per monologue screen.",
                this);
        }

        gameLogo.alpha = 0f;
        ShowLine();
    }

    private void Update()
    {
        if (isTransitioning || Keyboard.current == null)
            return;

        if (!Keyboard.current.spaceKey.wasPressedThisFrame)
            return;

        if (isTyping)
        {
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

            monologueText.maxVisibleCharacters = int.MaxValue;
            isTyping = false;
            typingCoroutine = null;
            return;
        }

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

    private void ShowLine()
    {
        StopNarration();

        narrationCoroutine = StartCoroutine(PlayScreenNarration(currentLine));
        typingCoroutine = StartCoroutine(TypeLine());
    }

    private IEnumerator PlayScreenNarration(int screen)
    {
        AudioClip mainClip =
            narrationClips != null && screen < narrationClips.Length
                ? narrationClips[screen]
                : null;

        AudioClip continuation =
            screen == lines.Length - 1
                ? finalNarrationContinuation
                : null;

        isNarrating = mainClip != null || continuation != null;
        narrationSource.volume = narrationVolume;

        if (mainClip != null)
        {
            narrationSource.clip = mainClip;
            narrationSource.Play();
            yield return new WaitWhile(() => narrationSource.isPlaying);
        }

        if (continuation != null)
        {
            narrationSource.clip = continuation;
            narrationSource.Play();
            yield return new WaitWhile(() => narrationSource.isPlaying);
        }

        isNarrating = false;
        narrationCoroutine = null;
    }

    private void LateUpdate()
    {
        if (backgroundMusic == null)
            return;

        float targetVolume = originalMusicVolume *
                            (isNarrating ? musicDuringNarration : 1f);

        backgroundMusic.volume = Mathf.MoveTowards(
            backgroundMusic.volume,
            targetVolume,
            Time.unscaledDeltaTime * 2f);
    }

    private void StopNarration()
    {
        if (narrationCoroutine != null)
        {
            StopCoroutine(narrationCoroutine);
            narrationCoroutine = null;
        }

        isNarrating = false;

        if (narrationSource != null)
            narrationSource.Stop();

        if (backgroundMusic != null)
            backgroundMusic.volume = originalMusicVolume;
    }

    private void OnDisable()
    {
        StopNarration();
    }

    private IEnumerator TypeLine()
    {
        isTyping = true;

        monologueText.text = lines[currentLine];
        monologueText.ForceMeshUpdate();
        monologueText.maxVisibleCharacters = 0;

        int characterCount = monologueText.textInfo.characterCount;

        for (int i = 1; i <= characterCount; i++)
        {
            monologueText.maxVisibleCharacters = i;
            yield return new WaitForSecondsRealtime(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;
    }

    private IEnumerator ShowLogo()
    {
        StopNarration();

        monologueText.gameObject.SetActive(false);

        if (continueText != null)
            continueText.SetActive(false);

        // Brief black screen.
        yield return new WaitForSecondsRealtime(1f);

        // Fade in the logo.
        yield return StartCoroutine(FadeLogo(0f, 1f));

        if (continueText != null)
            continueText.SetActive(true);

        TMP_Text prompt = continueText != null
            ? continueText.GetComponentInChildren<TMP_Text>(true)
            : null;

        if (prompt != null)
            prompt.text = "Press SPACE to continue";

        yield return new WaitUntil(() =>
            Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame);

        if (continueText != null)
            continueText.SetActive(false);

        yield return StartCoroutine(FadeLogo(1f, 0f));

        // Ensure this Space press cannot trigger an input in the menu scene.
        yield return new WaitUntil(() =>
            Keyboard.current == null ||
            !Keyboard.current.spaceKey.isPressed);

        StopNarration();

        if (backgroundMusic != null)
            backgroundMusic.Stop();

        SceneManager.LoadScene(mainMenuScene);
    }

    private IEnumerator FadeLogo(float start, float end)
    {
        if (fadeDuration <= 0f)
        {
            gameLogo.alpha = end;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            gameLogo.alpha = Mathf.Lerp(start, end, elapsed / fadeDuration);
            yield return null;
        }

        gameLogo.alpha = end;
    }
}