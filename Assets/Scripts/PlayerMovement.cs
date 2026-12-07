/*
 * PlayerMovement.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Handles player input, Rigidbody movement, jumping, optional air momentum, sprint stamina, and sprint effects.
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour {
    [Header("Movement Speed")]
    public float speed;
    public float climbSpeed = 10f;
    [Min(1f)] public float sprintMultiplier = 1.5f;

    [Header("Sprint Stamina")]
    [Tooltip("Stamina capacity measured in seconds of continuous sprinting.")]
    [Min(0.01f)] public float sprintDuration = 5f;
    
    [Tooltip("Seconds to wait after Sprint is released before stamina can refill.")]
    [Min(0f)] public float staminaRegenDelay = 1f;
    
    [Tooltip("Seconds to refill an empty stamina bar after the delay.")]
    [Min(0.01f)] public float staminaRefillTime = 5f;
    
    [Tooltip("Optional custom UI Slider. A bar is created automatically if empty.")]
    public Slider sprintBar;

    [Header("Sprint Effects")]
    [Tooltip("Optional looping particle effect that emits only while sprinting.")]
    public ParticleSystem sprintParticles;

    [Header("Player Audio")]
    [Tooltip("Mixer group used by both sprint and jump grunts.")]
    [InspectorName("Grunt Mixer Group")]
    public AudioMixerGroup sfxMixerGroup;

    [Header("Sprint Audio")]
    public AudioClip sprintGrunt;
    [Tooltip("Seconds between grunts while sprinting.")]
    [Min(0.01f)] public float sprintGruntInterval = 2f;
    [Range(0f, 1f)] public float sprintGruntVolume = 1f;

    private AudioSource sprintAudioSource;
    private float sprintGruntTimer;
    private float sprintGruntResumeTime;

    [Header("Jump Audio")]
    public AudioClip jumpGrunt;
    [Range(0f, 1f)] public float jumpGruntVolume = 1f;

    private AudioSource jumpAudioSource;
    private Life playerLife;
    private InteractPromptUI interactPrompt;

    public bool CanShowInteractPrompt => isActiveAndEnabled && (curLadder != null || (curPuzzle != null && curPuzzle.IsReady()))
        && !isClimbing && Time.timeScale > 0f;

    [Header("Sprint Motion Blur")]
    [Tooltip("Optional dedicated sprint blur Volume. Assign the object from the scene Hierarchy, not a prefab asset.")]
    public Volume sprintBlurVolume;

    [Tooltip("Volume weight change per second. Higher values fade the blur faster.")]
    [Min(0.01f)] public float blurFadeSpeed = 5f;

    private float stamina;
    private float regenDelayRemaining;
    private bool isSprintExhausted;
    [Header("Look and Jump")]
    [Tooltip("Mouse-look sensitivity multiplier for yaw and pitch.")]
    public float rotationSpeed;
    [Tooltip("Upward impulse applied when jumping from the ground.")]
    public float jumpForce;

    [Header("Air Movement")]
    [Tooltip("Preserve jump momentum with gradual air control. Disable for instant movement and stopping in midair.")]
    public bool useJumpMomentum = true;
    [Tooltip("How quickly movement keys change horizontal velocity in the air. Zero disables air control.")]
    [Min(0f)] public float airAcceleration = 6f;
    
    [Header("Camera Target")]
    // An empty GameObject placed at player head, tracked by Cinemachine camera.
    public GameObject cameraTarget;

    private CapsuleCollider playerCollider;
    private Rigidbody playerBody;
    private PlayerInput playerInput;
    private Vector2 movementInput;

    private float pitchInput;
    private float yawInput;

    private float cameraPitch = 0f;
    [Header("Gravity")]
    [SerializeField] private float gravityMultiplier = 2f;
    private readonly RaycastHit[] groundProbeHits = new RaycastHit[16];

    [Header("Camera Pitch Limits")]
    [SerializeField] private float minPitch = 0f;
    [SerializeField] private float maxPitch = 60f;
    
    [Header("Ground Detection")]
    [SerializeField] private float maxSlopeAngle = 85f;

    private bool jumpHeld = false;
    private bool isSprinting = false;

    // Current puzzle in range
    public PuzzleActivator curPuzzle;

    // Ladders
    public Ladder curLadder;
    private bool isClimbing = false;
    private bool previousUseGravity;

    Animator animator;
    private void Awake() {
        playerBody = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
        playerCollider = GetComponent<CapsuleCollider>();
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        animator = GetComponent<Animator>();
        stamina = sprintDuration;
        // Keep sprint audio separate so stopping it cannot cut off other player sounds.
        sprintAudioSource = gameObject.AddComponent<AudioSource>();
        sprintAudioSource.playOnAwake = false;
        sprintAudioSource.loop = false;
        sprintAudioSource.spatialBlend = 0f;
        sprintAudioSource.outputAudioMixerGroup = sfxMixerGroup;
        jumpAudioSource = gameObject.AddComponent<AudioSource>();
        jumpAudioSource.playOnAwake = false;
        jumpAudioSource.loop = false;
        jumpAudioSource.spatialBlend = 0f;
        jumpAudioSource.outputAudioMixerGroup = sfxMixerGroup;
        playerLife = GetComponent<Life>();
        if (playerLife != null) {
            playerLife.onDeath.AddListener(StopGruntAudio);
        }
        interactPrompt = gameObject.AddComponent<InteractPromptUI>();
        interactPrompt.Initialize(this);
        InitializeSprintBar();
        if (sprintBlurVolume != null) {
            sprintBlurVolume.weight = 0f;
        }
        if (sprintParticles != null) {
            var main = sprintParticles.main;
            main.playOnAwake = false;
            main.loop = true;
            sprintParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }

    public void OnInteract(InputValue value) {
        if (!value.isPressed) return;

        if (curPuzzle != null && curPuzzle.IsReady()) {
            curPuzzle.ActivatePuzzle(this);
        }

        if (isClimbing) {
            StopClimbing();
        } else if (curLadder != null) {
            StartClimbing();
        }
    }
    
    public void OnHighlight(InputValue value) {
        bool pressed = value.isPressed;
        TargetHighlight.SetAllHighlighted(pressed);
        if (pressed) {
            Debug.Log("Pressed");
        } else { 
            Debug.Log("Released");
        }
    }

    private void StartClimbing() {
        isClimbing = true;

        previousUseGravity = playerBody.useGravity;
        playerBody.useGravity = false;
        playerBody.velocity = Vector3.zero;

        Vector3 position = playerBody.position;
        Vector3 colliderCenter = playerCollider.bounds.center;

        position.x += curLadder.CenterX - colliderCenter.x;
        position.z += curLadder.CenterZ - colliderCenter.z;

        playerBody.position = position;
    }

    private void StopClimbing() {
        isClimbing = false;

        playerBody.useGravity = previousUseGravity;
        playerBody.velocity = Vector3.zero;
    }
    
    public void OnMove(InputValue value) {
        movementInput = Vector2.ClampMagnitude(value.Get<Vector2>(), 1f);
        bool isMoving = movementInput.sqrMagnitude > 0.01f;
        animator.SetBool("isWalking", isMoving);
    }

    public void OnSprint(InputValue value) {
        // PlayerInput's Send Messages mode expects this receiver. Read the held
        // state in FixedUpdate instead, so a missed release cannot leave sprint stuck on.
    }

    public void ResetSprint() {
        stamina = Mathf.Max(0.01f, sprintDuration);
        regenDelayRemaining = 0f;
        isSprintExhausted = false;
        isSprinting = false;
        sprintGruntTimer = 0f;
        sprintGruntResumeTime = 0f;

        if (sprintBar != null) sprintBar.value = 1f;
        if (sprintAudioSource != null) sprintAudioSource.Stop();
        if (sprintBlurVolume != null) sprintBlurVolume.weight = 0f;
        if (sprintParticles != null) {
            sprintParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        if (animator != null) animator.SetBool("isSprinting", false);
    }

    private void OnDisable() {
        isSprinting = false;
        if (sprintBar != null) {
            sprintBar.gameObject.SetActive(false);
        }
        sprintGruntTimer = 0f;
        if (sprintAudioSource != null) {
            sprintAudioSource.Stop();
        }
        if (jumpAudioSource != null) {
            jumpAudioSource.Stop();
        }
        // The Volume may belong to the scene, so clear it before the player is destroyed.
        if (sprintBlurVolume != null) {
            sprintBlurVolume.weight = 0f;
        }
        if (sprintParticles != null) {
            sprintParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
        movementInput = Vector2.zero;
        jumpHeld = false;
        pitchInput = 0f;
        yawInput = 0f;
    }

    public void OnLook(InputValue value) {
        Vector2 input = value.Get<Vector2>();

        yawInput += input.x;
        pitchInput += input.y;
    }

    private bool IsGrounded() {
        // Probe slightly inside the capsule; the surface-normal check rejects steep walls.
        Bounds bounds = playerCollider.bounds;
        float radius = Mathf.Min(bounds.extents.x, bounds.extents.z) * 0.9f;
        const float groundTolerance = 0.1f;
        Vector3 origin = bounds.center;
        float distance = bounds.extents.y - radius + groundTolerance;
        int hitCount = Physics.SphereCastNonAlloc(origin, radius, Vector3.down,
            groundProbeHits, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        // Minimum Y component of a surface normal that qualifies as ground, including slopes.
        float minGroundNormal = Mathf.Cos(maxSlopeAngle * Mathf.Deg2Rad);
        for (int i = 0; i < hitCount; i++) {
            RaycastHit hit = groundProbeHits[i];
            if (hit.collider.attachedRigidbody != playerBody && hit.normal.y >= minGroundNormal) {
                return true;
            }
        }

        return false;
    }

    private Vector3 RemoveWallVelocity(Vector3 velocity) {
        if (velocity.sqrMagnitude < 0.001f) {
            return velocity;
        }

        Vector3 direction = velocity.normalized;

        // Calculate capsule dimensions in world space.
        Vector3 center = playerCollider.transform.TransformPoint(playerCollider.center);
        float scale = Mathf.Max(playerCollider.transform.lossyScale.x, playerCollider.transform.lossyScale.z);

        float radius = playerCollider.radius * scale;
        float height = Mathf.Max(playerCollider.height * playerCollider.transform.lossyScale.y, radius * 2f);

        Vector3 up = playerCollider.transform.up;
        float halfSegment = height * 0.5f - radius;

        Vector3 point1 = center + up * halfSegment;
        Vector3 point2 = center - up * halfSegment;

        if (Physics.CapsuleCast(point1, point2, radius * 0.95f, direction, out RaycastHit hit, 0.2f, ~0, QueryTriggerInteraction.Ignore)) {
            // Only handle walls, not floors or ceilings.
            if (Mathf.Abs(hit.normal.y) <= 0.1f &&
                Vector3.Dot(velocity, hit.normal) < 0f) {
                velocity = Vector3.ProjectOnPlane(velocity, hit.normal);
            }
        }
        return velocity;
    }

    public void OnJump(InputValue value) {
        jumpHeld = value.isPressed;
    }

    void Update() {
        // Pitch is applied directly to the camera pivot.
        cameraPitch -= pitchInput * rotationSpeed;
        cameraPitch = Mathf.Clamp(cameraPitch, minPitch, maxPitch);

        cameraTarget.transform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        // Consume mouse input after applying it.
        pitchInput = 0f;
        UpdateSprintBlur();
        UpdateSprintAudio();
    }

    void FixedUpdate() {
        // Apply horizontal rotation to the Rigidbody (this rotates the camera as well with respect to pivot).
        float yaw = yawInput * rotationSpeed;
        playerBody.MoveRotation(playerBody.rotation * Quaternion.Euler(0f, yaw, 0f));

        // Consume mouse input after applying it.
        yawInput = 0f;
        
        // If in climbing mode, don't process other player movements.
        if (isClimbing) {
            HandleClimbing();
            return;
        }
        
        // Ignore the ground probe while rising so takeoff cannot count as grounded.
        bool grounded = playerBody.velocity.y <= 0.1f && IsGrounded();
        // Read the held state directly so a missed release callback cannot leave sprint on.
        InputAction sprintAction = playerInput != null && playerInput.isActiveAndEnabled
            ? playerInput.actions.FindAction("Player/Sprint", false) : null;
        bool sprintHeld = Application.isFocused && sprintAction != null
            && sprintAction.enabled && sprintAction.IsPressed();
        // Keep the full regeneration delay pending until Shift is released,
        // including while stationary or exhausted.
        if (sprintHeld) {
            regenDelayRemaining = staminaRegenDelay;
        }
        if (!sprintHeld) {
            isSprintExhausted = false;
        }

        isSprinting = sprintHeld && !isSprintExhausted && stamina > 0f
            && movementInput.sqrMagnitude > 0.01f;
        if (isSprinting) {
            stamina = Mathf.Max(0f, stamina - Time.fixedDeltaTime);
            if (stamina <= 0f) {
                // Require a release after exhaustion to avoid rapid sprint/walk pulses.
                isSprintExhausted = true;
            }
        } else if (!sprintHeld) {
            // Only the part of this physics step after the delay expires may refill stamina.
            float refillDelta = Mathf.Max(0f, Time.fixedDeltaTime - regenDelayRemaining);
            regenDelayRemaining = Mathf.Max(0f, regenDelayRemaining - Time.fixedDeltaTime);
            stamina = Mathf.Min(sprintDuration, stamina
                + refillDelta * sprintDuration / Mathf.Max(0.01f, staminaRefillTime));
        }
        if (sprintBar != null) {
            sprintBar.value = stamina / Mathf.Max(0.01f, sprintDuration);
        }
        UpdateSprintParticles();

        Vector3 movementDirection = (transform.right * movementInput.x) + (transform.forward * movementInput.y);
        float movementSpeed = speed * (isSprinting ? sprintMultiplier : 1f);
        // With momentum disabled, the original instant steering/stopping also applies in midair.
        if (grounded || !useJumpMomentum) {
            Vector3 movement = movementDirection * movementSpeed;
            playerBody.velocity = new Vector3(movement.x, playerBody.velocity.y, movement.z);
        } else if (movementInput.sqrMagnitude > 0.01f) {
            // Keep momentum without input; steer toward input gradually instead of
            // instantly replacing velocity. Preserve faster sprint takeoff speed.
            Vector3 horizontalVelocity = new Vector3(playerBody.velocity.x, 0f, playerBody.velocity.z);
            float airSpeed = Mathf.Max(movementSpeed, horizontalVelocity.magnitude);
            Vector3 targetVelocity = movementDirection * airSpeed;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity,
                airAcceleration * Time.fixedDeltaTime);
            playerBody.velocity = new Vector3(horizontalVelocity.x, playerBody.velocity.y, horizontalVelocity.z);
        }
        playerBody.velocity = RemoveWallVelocity(playerBody.velocity);

        // Extra gravity (allows player to fall faster)
        playerBody.AddForce(Physics.gravity * (gravityMultiplier - 1f), ForceMode.Acceleration);

        // Automatically jump whenever grounded and jump key is pressed
        if (jumpHeld && grounded) {
            playerBody.velocity = new Vector3(playerBody.velocity.x, 0f, playerBody.velocity.z);
            playerBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            // Signal each actual takeoff, including another jump immediately on
            // landing. A trigger restarts Jump even if its bool stayed true.
            animator.SetBool("isJumping", true);
            animator.ResetTrigger("Jump");
            animator.SetTrigger("Jump");
            if (jumpGrunt != null && (playerLife == null || !playerLife.IsDead)) {
                // Jump vocals take priority; never layer two player grunts.
                sprintAudioSource.Stop();
                jumpAudioSource.Stop();
                jumpAudioSource.PlayOneShot(jumpGrunt, jumpGruntVolume);
                sprintGruntTimer = 0f;
                sprintGruntResumeTime = Time.time + jumpGrunt.length
                    + Mathf.Max(0.01f, sprintGruntInterval);
            }
        }
        else if (grounded)
        {
            animator.SetBool("isJumping", false);
        }
        // Recheck after draining stamina so the sprint animation ends on the exhaustion frame.
        isSprinting = sprintHeld && !isSprintExhausted && stamina > 0f && movementInput.sqrMagnitude > 0.01f;
        animator.SetBool("isSprinting", isSprinting);
    }

    private void HandleClimbing() {
        if (curLadder == null) {
            StopClimbing();
            return;
        }
        float input = movementInput.y;

        float centerOffset = playerCollider.bounds.center.y - playerBody.position.y;
        float halfHeight = playerCollider.bounds.extents.y;

        float bottomY = curLadder.Bottom + halfHeight - centerOffset;
        float topY = curLadder.Top - halfHeight - centerOffset;

        Vector3 position = playerBody.position;
        position.y += input * climbSpeed * Time.fixedDeltaTime;
        playerBody.MovePosition(position);
    }

    private void StopGruntAudio() {
        sprintGruntTimer = 0f;
        sprintGruntResumeTime = 0f;
        sprintAudioSource.Stop();
        jumpAudioSource.Stop();
    }

    private void OnDestroy() {
        if (playerLife != null) {
            playerLife.onDeath.RemoveListener(StopGruntAudio);
        }
    }

    private void UpdateSprintAudio() {
        if (playerLife != null && playerLife.IsDead) {
            StopGruntAudio();
            return;
        }
        bool playGrunts = isSprinting && !isClimbing && stamina > 0f
            && Application.isFocused && Time.timeScale > 0f
            && playerInput != null && playerInput.isActiveAndEnabled;
        if (!playGrunts || sprintGrunt == null) {
            sprintGruntTimer = 0f;
            sprintAudioSource.Stop();
            return;
        }

        // Keep the gap even if sprint is released and pressed again mid-jump.
        if (jumpAudioSource.isPlaying || Time.time < sprintGruntResumeTime) {
            sprintAudioSource.Stop();
            return;
        }

        sprintGruntTimer -= Time.deltaTime;
        if (sprintGruntTimer <= 0f) {
            sprintAudioSource.clip = sprintGrunt;
            sprintAudioSource.volume = sprintGruntVolume;
            sprintAudioSource.Play();
            sprintGruntTimer = Mathf.Max(0.01f, sprintGruntInterval);
        }
    }

    private void UpdateSprintBlur() {
        if (sprintBlurVolume == null) {
            return;
        }

        // FixedUpdate stops during puzzles; gate the cached sprint state so blur
        // can still fade away when gameplay is paused or player input is disabled.
        bool showBlur = isSprinting && stamina > 0f && Application.isFocused
            && Time.timeScale > 0f && playerInput != null && playerInput.isActiveAndEnabled;
        sprintBlurVolume.weight = Mathf.MoveTowards(sprintBlurVolume.weight,
            showBlur ? 1f : 0f, Mathf.Max(0.01f, blurFadeSpeed) * Time.unscaledDeltaTime);
    }

    private void UpdateSprintParticles() {
        if (sprintParticles == null) {
            return;
        }

        if (isSprinting && stamina > 0f) {
            // isEmitting allows a quick restart while older particles fade out.
            if (!sprintParticles.isEmitting) {
                sprintParticles.Play(true);
            }
        } else if (sprintParticles.isEmitting) {
            sprintParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    private void LateUpdate() {
        if (sprintBar == null) {
            return;
        }

        // PuzzleActivator pauses time and disables input. Check after Update so
        // the HUD also hides if a puzzle opens during this frame.
        bool showSprintBar = Time.timeScale > 0f
            && playerInput != null && playerInput.isActiveAndEnabled;
        if (sprintBar.gameObject.activeSelf != showSprintBar) {
            sprintBar.gameObject.SetActive(showSprintBar);
        }
    }

    private void InitializeSprintBar() {
        if (sprintBar == null) {
            // Parent the generated HUD to the player so it is cleaned up on death.
            GameObject canvasObject = new GameObject("Sprint HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject barObject = new GameObject("Sprint Stamina", typeof(RectTransform), typeof(Image), typeof(Slider));
            barObject.transform.SetParent(canvasObject.transform, false);
            RectTransform barRect = barObject.GetComponent<RectTransform>();
            barRect.anchorMin = barRect.anchorMax = new Vector2(0.5f, 0f);
            barRect.anchoredPosition = new Vector2(0f, 60f);
            barRect.sizeDelta = new Vector2(260f, 18f);
            Image background = barObject.GetComponent<Image>();
            background.color = new Color(0.08f, 0.1f, 0.12f, 0.85f);
            background.raycastTarget = false;

            GameObject fillObject = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillObject.transform.SetParent(barRect, false);
            RectTransform fillRect = fillObject.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = fillRect.offsetMax = Vector2.zero;
            Image fill = fillObject.GetComponent<Image>();
            fill.color = new Color(0.2f, 0.85f, 0.65f, 1f);
            fill.raycastTarget = false;
            sprintBar = barObject.GetComponent<Slider>();
            sprintBar.fillRect = fillRect;
        }

        sprintBar.interactable = false;
        sprintBar.navigation = new Navigation { mode = Navigation.Mode.None };
        sprintBar.direction = Slider.Direction.LeftToRight;
        sprintBar.minValue = 0f;
        sprintBar.maxValue = 1f;
        sprintBar.wholeNumbers = false;
        sprintBar.value = 1f;
    }
}
