/*
 * LaserBuzzAudio.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Limits looping laser audio to the nearest audible sources to avoid exhausting audio channels.
 */

using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class LaserBuzzAudio : MonoBehaviour {
    private const int MaxConcurrentBuzzes = 8;
    private static readonly List<LaserBuzzAudio> lasers = new List<LaserBuzzAudio>();
    private static readonly List<LaserBuzzAudio> candidates = new List<LaserBuzzAudio>();
    private static AudioListener listener;
    private static int lastUpdateFrame = -1;

    private AudioSource source;
    private float listenerDistanceSquared;
    private bool selected;

    private void Awake() {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.Stop();
    }

    private void OnEnable() {
        lasers.Add(this);
    }

    private void OnDisable() {
        lasers.Remove(this);
        if (source != null) source.Stop();
    }

    private void LateUpdate() {
        // Arbitrate once per frame, regardless of how many lasers are active.
        if (lastUpdateFrame == Time.frameCount) return;
        lastUpdateFrame = Time.frameCount;
        if (AudioListener.pause) return;

        if (listener == null || !listener.isActiveAndEnabled) {
            listener = null;
            foreach (AudioListener candidate in FindObjectsByType<AudioListener>(FindObjectsSortMode.None)) {
                if (candidate.isActiveAndEnabled) {
                    listener = candidate;
                    break;
                }
            }
        }

        candidates.Clear();
        foreach (LaserBuzzAudio laser in lasers) {
            laser.selected = false;
            AudioSource audio = laser.source;
            if (listener == null || audio == null || !audio.isActiveAndEnabled
                || audio.clip == null || audio.mute || audio.volume <= 0f) continue;

            laser.listenerDistanceSquared =
                (laser.transform.position - listener.transform.position).sqrMagnitude;
            if (laser.listenerDistanceSquared < audio.maxDistance * audio.maxDistance)
                candidates.Add(laser);
        }

        candidates.Sort(CompareDistance);
        for (int i = 0; i < Mathf.Min(MaxConcurrentBuzzes, candidates.Count); i++)
            candidates[i].selected = true;

        // Free outgoing channels before starting any incoming loops.
        foreach (LaserBuzzAudio laser in lasers) {
            if (!laser.selected && laser.source != null && laser.source.isPlaying)
                laser.source.Stop();
        }
        foreach (LaserBuzzAudio laser in candidates) {
            if (laser.selected && !laser.source.isPlaying)
                laser.source.Play();
        }
    }

    private static int CompareDistance(LaserBuzzAudio a, LaserBuzzAudio b) {
        int distanceOrder = a.listenerDistanceSquared.CompareTo(b.listenerDistanceSquared);
        return distanceOrder != 0 ? distanceOrder : a.GetInstanceID().CompareTo(b.GetInstanceID());
    }
}
