/*
 * CentralRoomMusic.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Crossfades between regular gameplay music and the central-room track as the player moves between rooms.
 */

using UnityEngine;

[RequireComponent(typeof(BSPGenerator))]
public class CentralRoomMusic : MonoBehaviour {
    [SerializeField] private AudioClip centralRoomTrack;
    [SerializeField, Min(0.01f)] private float fadeSeconds = 1.5f;
    [SerializeField, Range(0f, 1f)] private float centralRoomVolume = 0.35f;

    private BSPGenerator generator;
    private AudioSource regularMusic;
    private AudioSource centralMusic;
    private float regularVolume;

    private void Start() {
        generator = GetComponent<BSPGenerator>();
        regularMusic = generator.player != null
            ? generator.player.GetComponent<AudioSource>() : null;
        if (regularMusic == null || centralRoomTrack == null) {
            Debug.LogError("Central room music needs the player's background AudioSource and a track.", this);
            enabled = false;
            return;
        }

        regularVolume = regularMusic.volume;
        GameObject musicObject = new GameObject("Central Room Music");
        musicObject.transform.SetParent(transform, false);
        centralMusic = musicObject.AddComponent<AudioSource>();
        centralMusic.playOnAwake = false;
        centralMusic.loop = true;
        centralMusic.spatialBlend = 0f;
        centralMusic.clip = centralRoomTrack;
        centralMusic.outputAudioMixerGroup = regularMusic.outputAudioMixerGroup;
        centralMusic.priority = regularMusic.priority;
        centralMusic.volume = 0f;
    }

    private void Update() {
        // Leave paused gameplay and the ending cutscene in control of audio.
        if (centralMusic == null || regularMusic == null || generator.player == null
            || !generator.IsGenerated || Time.timeScale <= 0f || AudioListener.pause) return;

        bool inCentralRoom = generator.IsInCentralRoom(generator.player.position);
        if (inCentralRoom && !centralMusic.isPlaying) centralMusic.Play();

        float fadeStep = Time.deltaTime / Mathf.Max(0.01f, fadeSeconds);
        regularMusic.volume = Mathf.MoveTowards(regularMusic.volume,
            inCentralRoom ? 0f : regularVolume, regularVolume * fadeStep);
        centralMusic.volume = Mathf.MoveTowards(centralMusic.volume,
            inCentralRoom ? centralRoomVolume : 0f, centralRoomVolume * fadeStep);

        if (!inCentralRoom && centralMusic.volume <= 0f && centralMusic.isPlaying)
            centralMusic.Stop();
    }

    private void OnDisable() {
        if (centralMusic == null) return;
        centralMusic.Stop();
        if (regularMusic != null) regularMusic.volume = regularVolume;
    }
}
