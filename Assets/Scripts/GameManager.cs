/*
 * GameManager.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Manages lives, respawning, and game over.
 */

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Player")]
    public Life playerLife;
    public Transform player;
    public Rigidbody playerRigidbody;
    public MonoBehaviour[] controlScripts;

    [Header("Level Generation")]
    [Tooltip("Generator that assigns the spawn after procedural generation.")]
    [SerializeField] private BSPGenerator generator;

    [Header("Lives")]
    public HeartUI heartUI;
    [SerializeField] private TMP_Text difficultyText;
    private int lives;
    private float startingHealth;

    [Header("Respawn")]
    public float respawnDelay = 1f;
    public Transform spawn;
    public string mainMenuScene = "MainMenu";
    public string endScene = "EndScene";

    [Header("Tutorial Completion")]
    [SerializeField] private string tutorialScene = "TutorialLevel";
    public bool IsTutorial => gameObject.scene.name == tutorialScene;

    [Header("Death UI")]
    [FormerlySerializedAs("gameOverText")]
    public TextMeshProUGUI deathText;

    [Header("Game Over")]
    public GameObject gameOverPanel;
    public Button gameOverRestartButton;

    [Header("Fall Detection")]
    public bool killOnFall = true;
    public float killHeight = -20f;

    private enum State { Playing, Respawning, GameOver }
    private State state = State.Playing;
    private float nextActionTime;
    private bool wasKinematic;
    private bool[] originalControlStates;
    private bool originalControlsCaptured;
    private bool startupReady;

    private IEnumerator Start()
    {
        ResolveReferences();

        if (player == null || playerLife == null)
        {
            Debug.LogError("GameManager needs a valid Player and Life reference.", this);
            enabled = false;
            yield break;
        }

        if (playerRigidbody == null)
            playerRigidbody = player.GetComponent<Rigidbody>();

        CaptureControlStates();
        SetControls(false);

        lives = GameSettings.StartingLives;
        startingHealth = playerLife.amount;

        if (difficultyText != null)
        {
            difficultyText.text = GameSettings.DifficultyLabel;
            difficultyText.outlineWidth = 0.2f;
        }

        if (deathText != null)
            deathText.gameObject.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (gameOverRestartButton != null)
            gameOverRestartButton.onClick.AddListener(RestartGame);

        // Wait until procedural generation has assigned the spawn position.
        if (generator != null)
        {
            while (!generator.IsGenerated)
                yield return null;

            // The generator assigns its spawn through GameManager.spawn.
            if (spawn == null)
            {
                Debug.LogError(
                    "BSPGenerator finished, but GameManager.spawn is not assigned.",
                    this);
                yield break;
            }
        }

        MoveToSpawn();

        playerLife.onDeath.AddListener(HandleDeath);
        SetControls(true);
        startupReady = true;
    }

    private void ResolveReferences()
    {
        if (player == null && playerLife != null)
            player = playerLife.transform;

        if (playerLife == null && player != null)
            playerLife = player.GetComponent<Life>();

        if (playerRigidbody == null && player != null)
            playerRigidbody = player.GetComponent<Rigidbody>();
    }

    private void CaptureControlStates()
    {
        if (controlScripts == null || controlScripts.Length == 0)
        {
            controlScripts = new MonoBehaviour[]
            {
                player != null ? player.GetComponent<PlayerMovement>() : null,
                player != null ? player.GetComponent<PlayerInput>() : null
            };
        }

        originalControlStates = new bool[controlScripts.Length];

        for (int i = 0; i < controlScripts.Length; i++)
        {
            originalControlStates[i] =
                controlScripts[i] != null && controlScripts[i].enabled;
        }

        originalControlsCaptured = true;
    }

    private void Update()
    {
        if (!startupReady || Time.timeScale <= 0f)
            return;

        if (state == State.Respawning && Time.time >= nextActionTime)
        {
            MoveToSpawn();

            if (deathText != null)
                deathText.gameObject.SetActive(false);

            playerLife.Revive(startingHealth);
            SetControls(true);
            state = State.Playing;
        }
        else if (state == State.Playing &&
                 killOnFall &&
                 player != null &&
                 player.position.y < killHeight)
        {
            playerLife.amount = 0f;
        }
    }

    private void HandleDeath()
    {
        if (!startupReady || state != State.Playing)
            return;

        // Include streamed-out rooms so their turrets are normal when revisited.
        foreach (EnemyFSM turret in FindObjectsByType<EnemyFSM>(
                     FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            turret.DeactivateSuperMode();
        }

        foreach (PuzzleActivator activator in
                 FindObjectsByType<PuzzleActivator>(FindObjectsSortMode.None))
        {
            activator.CancelForPlayerDeath(player);
        }

        lives--;

        SetControls(false);

        if (lives > 0)
        {
            state = State.Respawning;

            if (deathText != null)
                deathText.gameObject.SetActive(true);

            nextActionTime = Time.time + respawnDelay;
        }
        else
        {
            state = State.GameOver;

            if (deathText != null)
                deathText.gameObject.SetActive(false);

            if (gameOverPanel != null)
            {
                gameOverPanel.transform.SetAsLastSibling();
                gameOverPanel.SetActive(true);
            }

            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (gameOverRestartButton != null && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(
                    gameOverRestartButton.gameObject);
        }

        // Finish the gameplay transition before updating the optional HUD.
        if (heartUI != null)
            heartUI.LoseHeart();
    }

    public void CompleteTutorial()
    {
        // Only the tutorial's progression puzzle returns the player to its spawn.
        if (!IsTutorial)
            return;

        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Keep the completed room and remaining lives; this is not a death or restart.
        MoveToSpawn();
        if (player != null && player.TryGetComponent<PlayerMovement>(out var movement))
            movement.curPuzzle = null;
    }

    public void BeatGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(endScene);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Scene scene = SceneManager.GetActiveScene();

#if UNITY_EDITOR
        // Allows testing a scene directly in the Editor, even if it is not
        // included in the build scene list.
        if (scene.buildIndex < 0)
        {
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                scene.path,
                new LoadSceneParameters(LoadSceneMode.Single));
            return;
        }
#endif

        // Both pause-menu and game-over restart buttons use this path.
        LoadingScreen.LoadScene(scene.path);
    }

    private void SetControls(bool enable)
    {
        if (controlScripts != null)
        {
            for (int i = 0; i < controlScripts.Length; i++)
            {
                if (controlScripts[i] == null)
                    continue;

                if (enable)
                {
                    controlScripts[i].enabled =
                        originalControlsCaptured && originalControlStates[i];
                }
                else
                {
                    controlScripts[i].enabled = false;
                }
            }
        }

        if (playerRigidbody == null)
            return;

        if (!enable)
        {
            wasKinematic = playerRigidbody.isKinematic;

            if (!wasKinematic)
            {
                playerRigidbody.velocity = Vector3.zero;
                playerRigidbody.angularVelocity = Vector3.zero;
            }

            playerRigidbody.isKinematic = true;
        }
        else
        {
            playerRigidbody.isKinematic = wasKinematic;
        }
    }

    private void MoveToSpawn()
    {
        if (spawn == null || player == null)
        {
            Debug.LogError("GameManager cannot move the player: spawn or player is missing.", this);
            return;
        }

        if (playerRigidbody != null)
        {
            playerRigidbody.position = spawn.position;
            playerRigidbody.rotation = spawn.rotation;
            playerRigidbody.velocity = Vector3.zero;
            playerRigidbody.angularVelocity = Vector3.zero;
        }
        else
        {
            player.SetPositionAndRotation(spawn.position, spawn.rotation);
        }

        // Initial spawn, death respawns, and tutorial completion share this path.
        if (player.TryGetComponent<PlayerMovement>(out var movement))
            movement.ResetSprint();
    }

    private void OnDestroy()
    {
        if (playerLife != null)
            playerLife.onDeath.RemoveListener(HandleDeath);

        if (gameOverRestartButton != null)
            gameOverRestartButton.onClick.RemoveListener(RestartGame);
    }
}
