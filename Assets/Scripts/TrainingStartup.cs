/*
 * TrainingStartup.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Shows the tutorial introduction, pauses gameplay, and waits for a key before starting training.
 */

using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Run after GameManager places the player and PlayerMovement initializes controls.
[DefaultExecutionOrder(100)]
public class TrainingStartup : MonoBehaviour {
    [SerializeField] private GameManager gameManager;
    private PlayerMovement movement;
    private PlayerInput playerInput;
    private bool movementWasEnabled;
    private bool inputWasEnabled;
    private float previousTimeScale;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;
    private bool waiting;
    private bool keyPressed;
    private int openingFrame;

    private void Start() {
        // Separate canvases with equal orders can overlap differently after a restart.
        // Keep the startup instructions above the health, sprint, and interaction HUDs.
        Canvas instructionCanvas = GetComponentInParent<Canvas>();
        if (instructionCanvas != null) {
            instructionCanvas.overrideSorting = true;
            instructionCanvas.sortingOrder = Mathf.Max(instructionCanvas.sortingOrder, 100);
        }

        if (gameManager != null && gameManager.player != null) {
            movement = gameManager.player.GetComponent<PlayerMovement>();
            playerInput = gameManager.player.GetComponent<PlayerInput>();
        }

        previousTimeScale = Time.timeScale;
        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;
        if (movement != null) {
            movementWasEnabled = movement.enabled;
            movement.enabled = false;
        }
        if (playerInput != null) {
            inputWasEnabled = playerInput.enabled;
            playerInput.enabled = false;
        }
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        waiting = true;
        openingFrame = Time.frameCount;
    }

    private void Update() {
        if (!waiting || !Application.isFocused || Time.frameCount == openingFrame
            || Keyboard.current == null) return;

        if (Keyboard.current.anyKey.wasPressedThisFrame) keyPressed = true;
        // Consume the start key so Space or E cannot also jump or interact.
        if (keyPressed && !Keyboard.current.anyKey.isPressed) {
            RestoreGameplay();
            gameObject.SetActive(false);
        }
    }

    private void OnDisable() {
        RestoreGameplay();
    }

    private void RestoreGameplay() {
        if (!waiting) return;
        waiting = false;
        Time.timeScale = previousTimeScale;
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;
        if (movement != null) movement.enabled = movementWasEnabled;
        if (playerInput != null) playerInput.enabled = inputWasEnabled;
    }
}
