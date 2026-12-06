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

    [Header("Timing")]
    [SerializeField] private float endingDuration = 4f;

    private bool triggered;

    private void OnTriggerEnter(Collider other) {
        if (triggered || (triggerLayers.value & (1 << other.gameObject.layer)) == 0) {
            return;
        }

        // Freeze player gravity
        Rigidbody rb = player.GetComponent<Rigidbody>();
        rb.useGravity = false;

        triggered = true;
        StartCoroutine(PlayEnding());
    }

    private IEnumerator PlayEnding() {
        gameplayCamera.Priority.Value = 0;
        explosionCamera.Priority.Value = 1;
        
        // Set center of cutscene camera path to the killswitch location
        dollySpline.transform.position = transform.position;
        Vector3 explosionPos = transform.position;
        explosionPos[1] -= 50f;
        explosionParticles.transform.position = explosionPos;

        // Play cutscene
        endingDirector.Play();

        yield return new WaitForSeconds(endingDuration);

        // Trigger your game-over UI or scene transition here.
    }

    public void PlayExplosionParticles() {
        explosionParticles.Play();
    }
}