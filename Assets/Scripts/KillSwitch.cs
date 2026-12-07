/*
 * KillSwitch.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Triggers the final cutscene, switches cameras, and coordinates the explosion and ending music.
 */

using System.Collections;
using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.Playables;
using UnityEngine.Splines;

public class KillSwitch : MonoBehaviour {
    [Header("Detection")]
    [SerializeField] private LayerMask triggerLayers;
    [SerializeField] private GameObject player;

    [Header("Cinemachine 3 Cameras")]
    [SerializeField] private CinemachineCamera gameplayCamera;
    [SerializeField] private CinemachineCamera explosionCamera;

    [Header("Final Cutscene Director")]
    [SerializeField] private PlayableDirector endingDirector;
    [SerializeField] private SplineContainer dollySpline;

    [Header("Explosion")]
    [SerializeField] private ParticleSystem explosionParticles;
    [SerializeField] private AudioSource epicTrack;

    private bool triggered;

    private void OnTriggerEnter(Collider other) {
        if (triggered || (triggerLayers.value & (1 << other.gameObject.layer)) == 0) {
            return;
        }

        // Freeze player gravity
        Rigidbody rb = player.GetComponent<Rigidbody>();
        rb.useGravity = false;

        triggered = true;
        PlayEnding();
    }

    private void PlayEnding() {
        gameplayCamera.Priority.Value = 0;
        explosionCamera.Priority.Value = 1;
        PlayEpicTrack();
        
        // Set center of cutscene camera path to the killswitch location
        dollySpline.transform.position = transform.position;
        Vector3 explosionPos = transform.position;
        explosionPos[1] -= 50f;
        explosionParticles.transform.position = explosionPos;

        // Play cutscene
        endingDirector.Play();
    }

    public void PlayExplosionParticles() {
        explosionParticles.Play();
    }

    public void PlayEpicTrack() {
        if (epicTrack == null) {
            Debug.LogError("Assign an AudioSource for the epic track.", this);
            return;
        }

        // Pause all normal AudioSources across the scene.
        AudioListener.pause = true;

        // Let this source play despite the listener being paused.
        epicTrack.ignoreListenerPause = true;
        epicTrack.Play();
    }
}