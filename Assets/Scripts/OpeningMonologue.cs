using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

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
    [Range(0f, 1f)] public float narrationVolume = 1f;
    public AudioSource backgroundMusic;
    [Tooltip("Background music volume multiplier while narration is playing.")]
    [Range(0f, 1f)] public float musicDuringNarration = 0.35f;

    public float typingSpeed = 0.04f;
    public float fadeDuration = 1.5f;
    public float logoHoldTime = 3f;
    public string nextScene = "TestLevel";

    private int currentLine = 0;
    private bool isTyping = false;
    private bool isTransitioning = false;
    private Coroutine typingCoroutine;
    private AudioSource narrationSource;
    private float originalMusicVolume;
    private Coroutine narrationCoroutine;
    private bool isNarrating;
    private GameplayPreloader preloader;

    void Awake()
    {
        narrationSource = gameObject.AddComponent<AudioSource>();
        narrationSource.playOnAwake = false;
        narrationSource.loop = false;
        narrationSource.spatialBlend = 0f;
        narrationSource.outputAudioMixerGroup = narrationMixerGroup;
        if (backgroundMusic != null) originalMusicVolume = backgroundMusic.volume;
    }

    void Start()
    {
        if (narrationClips != null && narrationClips.Length != lines.Length)
            Debug.LogWarning("Opening narration needs one clip per monologue screen.", this);
        gameLogo.alpha = 0;
        ShowLine();
        preloader = gameObject.AddComponent<GameplayPreloader>();
        preloader.Begin(nextScene);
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
        // Replacing a screen interrupts its voice; revealing typing does not.
        StopNarration();
        narrationCoroutine = StartCoroutine(PlayScreenNarration(currentLine));
        typingCoroutine = StartCoroutine(TypeLine());
    }

    IEnumerator PlayScreenNarration(int screen)
    {
        AudioClip mainClip = narrationClips != null && screen < narrationClips.Length
            ? narrationClips[screen] : null;
        AudioClip continuation = screen == lines.Length - 1 ? finalNarrationContinuation : null;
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

    void LateUpdate()
    {
        if (backgroundMusic == null) return;
        float targetVolume = originalMusicVolume
            * (isNarrating ? musicDuringNarration : 1f);
        backgroundMusic.volume = Mathf.MoveTowards(backgroundMusic.volume,
            targetVolume, Time.unscaledDeltaTime * 2f);
    }

    void StopNarration()
    {
        if (narrationCoroutine != null)
        {
            StopCoroutine(narrationCoroutine);
            narrationCoroutine = null;
        }
        isNarrating = false;
        if (narrationSource != null) narrationSource.Stop();
        if (backgroundMusic != null) backgroundMusic.volume = originalMusicVolume;
    }

    void OnDisable()
    {
        StopNarration();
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
            yield return new WaitForSecondsRealtime(typingSpeed);
        }

        isTyping = false;
    }

    IEnumerator ShowLogo()
    {
        StopNarration();
        // Hide the monologue
        monologueText.gameObject.SetActive(false);

        if (continueText != null)
            continueText.SetActive(false);

        // Brief black screen
        yield return new WaitForSecondsRealtime(1f);

        // Fade in the logo
        yield return StartCoroutine(FadeLogo(0f, 1f));

        // Scene loading includes procedural generation, not just loading assets.
        TMP_Text prompt = continueText != null ? continueText.GetComponentInChildren<TMP_Text>(true) : null;
        if (continueText != null)
            continueText.SetActive(true);
        while (!preloader.IsReady)
        {
            if (prompt != null)
                prompt.text = preloader.HasFailed ? "Unable to load the level. Check the Console."
                    : "Preparing labyrinth...";
            if (preloader.HasFailed) yield break;
            yield return null;
        }
        if (prompt != null) prompt.text = "Press SPACE to begin";

        // Wait until the player presses Space
        yield return new WaitUntil(() =>
            Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame);

        // Hide the continue prompt
        if (continueText != null)
            continueText.SetActive(false);

        // Fade out the logo
        yield return StartCoroutine(FadeLogo(1f, 0f));

        // Consume this press so it cannot also dismiss TestLevel's tutorial.
        yield return new WaitUntil(() => Keyboard.current == null || !Keyboard.current.spaceKey.isPressed);
        StopNarration();
        if (backgroundMusic != null) backgroundMusic.Stop();
        preloader.EnterGameplay();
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
}
