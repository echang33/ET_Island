/*
 * EnemyFSM.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Controls turret detection, aiming, firing cooldowns, and the stronger mode caused by puzzle failure.
 */

using UnityEngine;
using UnityEngine.Serialization;

public class EnemyFSM : MonoBehaviour
{
    public enum EnemyState { Idle, AttackPlayer }

    [Header("Turret State")]
    public EnemyState currentState;
    public float lastShootTime;

    [Header("Target Detection")]
    public Sight sightSensor;

    [Header("Projectile and Effects")]
    [FormerlySerializedAs("prefab")]
    public GameObject projectilePrefab;
    public GameObject shootPoint;
    public ParticleSystem muzzleFlash;
    public AudioSource shootSound;

    [Header("Firing Timing")]
    [Tooltip("Seconds between shots. Lower values fire faster.")]
    [FormerlySerializedAs("fireRate")]
    public float shotIntervalSeconds = 2f;

    [Header("Super Mode")]
    [Tooltip("How many times faster this turret fires after puzzle failure.")]
    [SerializeField, Min(1f)] private float superFireRateMultiplier = 5f;
    [SerializeField, Min(1f)] private float superProjectileSpeedMultiplier = 3f;
    [Tooltip("Multiplier for the turret's detection radius during super mode.")]
    [SerializeField, Min(1f)] private float superSightRangeMultiplier = 2f;
    [Tooltip("Multiplier for the turret's viewing half-angle, capped at 180 degrees.")]
    [SerializeField, Min(1f)] private float superSightAngleMultiplier = 2f;

    private bool activated;
    private Sight boostedSightSensor;
    private float normalSightDistance;
    private float normalSightAngle;
    public bool IsSuperMode { get; private set; }

    private void Start()
    {
        activated = true;
        currentState = EnemyState.Idle;
        lastShootTime = Time.time;
    }

    public void ActivateSuperMode()
    {
        // Repeated puzzle failures do not stack the multipliers.
        if (IsSuperMode)
        {
            return;
        }

        IsSuperMode = true;

        if (sightSensor != null)
        {
            boostedSightSensor = sightSensor;
            normalSightDistance = sightSensor.distance;
            normalSightAngle = sightSensor.angle;
            sightSensor.distance *= Mathf.Max(1f, superSightRangeMultiplier);
            sightSensor.angle = Mathf.Min(
                180f,
                sightSensor.angle * Mathf.Max(1f, superSightAngleMultiplier)
            );
        }
    }

    public void DeactivateSuperMode()
    {
        if (!IsSuperMode)
            return;

        IsSuperMode = false;
        // Restore the original cone, including angles that were capped during the boost.
        if (boostedSightSensor != null)
        {
            boostedSightSensor.distance = normalSightDistance;
            boostedSightSensor.angle = normalSightAngle;
        }
        boostedSightSensor = null;
        lastShootTime = Time.time;
        StopEffects();
    }

    public void Deactivate()
    {
        activated = false;
        currentState = EnemyState.Idle;
        StopEffects();
    }

    private void OnDisable()
    {
        StopEffects();
    }

    private void StopEffects()
    {
        if (muzzleFlash != null)
        {
            muzzleFlash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        if (shootSound != null)
        {
            shootSound.Stop();
        }
    }

    private void Update()
    {
        if (!activated)
        {
            currentState = EnemyState.Idle;
            return;
        }

        if (sightSensor == null || sightSensor.detectedObject == null)
        {
            currentState = EnemyState.Idle;
            return;
        }

        currentState = EnemyState.AttackPlayer;
        AttackPlayer();
    }

    private void AttackPlayer()
    {
        if (sightSensor == null || sightSensor.detectedObject == null)
        {
            currentState = EnemyState.Idle;
            return;
        }

        LookTo(sightSensor.detectedObject.transform.position);
        Shoot();
    }

    private void Shoot()
    {
        if (shootPoint == null || projectilePrefab == null)
        {
            return;
        }

        float fireRateMultiplier = IsSuperMode
            ? Mathf.Max(1f, superFireRateMultiplier)
            : 1f;

        float shotInterval = shotIntervalSeconds / fireRateMultiplier;
        if (Time.time - lastShootTime <= shotInterval)
        {
            return;
        }

        lastShootTime = Time.time;

        if (muzzleFlash != null)
        {
            muzzleFlash.Play();
        }

        if (shootSound != null)
        {
            shootSound.Play();
        }

        GameObject projectile = Instantiate(
            projectilePrefab,
            shootPoint.transform.position,
            shootPoint.transform.rotation
        );

        if (IsSuperMode &&
            projectile.TryGetComponent<ProjectileMovement>(out var movement))
        {
            movement.speed *= Mathf.Max(1f, superProjectileSpeedMultiplier);
        }
    }

    private void LookTo(Vector3 targetPosition)
    {
        if (transform.parent == null)
        {
            return;
        }

        Vector3 directionToPosition = targetPosition - transform.parent.position;
        directionToPosition.y = 0f;

        if (directionToPosition.sqrMagnitude > Mathf.Epsilon)
        {
            transform.parent.forward = directionToPosition.normalized;
        }
    }
}
