/*
 * GameplayPreloader.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Preloads a gameplay scene, generates its labyrinth, and enables gameplay when the opening hands off control.
 */

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

// Owned by the opening scene. Gameplay stays inactive until its generators finish
// and the player explicitly continues from the logo.
public class GameplayPreloader : MonoBehaviour
{
    private static string pendingScene;
    private string targetScene;
    private Scene gameplayScene;
    private GameObject[] roots;
    private bool[] rootStates;
    private readonly List<BSPGenerator> generators = new List<BSPGenerator>();
    private readonly List<AudioSource> startupAudio = new List<AudioSource>();
    private readonly List<EventSystem> suspendedOpeningEventSystems = new List<EventSystem>();
    private bool enteredGameplay;
    private bool quitting;
    private bool started;
    private CursorLockMode openingCursorLock;
    private bool openingCursorVisible;

    public bool IsReady { get; private set; }
    public bool HasFailed { get; private set; }

    public static bool IsPreloading(Scene scene)
    {
        return !string.IsNullOrEmpty(pendingScene)
            && (scene.name == pendingScene || scene.path == pendingScene);
    }

    public void Begin(string sceneName)
    {
        if (started) return;
        started = true;
        targetScene = sceneName;
        StartCoroutine(Prepare());
    }

    private IEnumerator Prepare()
    {
        if (string.IsNullOrEmpty(targetScene) || !Application.CanStreamedLevelBeLoaded(targetScene))
        {
            Fail(new InvalidOperationException("The opening's next scene must be enabled in Build Settings: " + targetScene));
            yield break;
        }

        pendingScene = targetScene;
        openingCursorLock = Cursor.lockState;
        openingCursorVisible = Cursor.visible;
        SceneManager.SetActiveScene(gameObject.scene);

        // Reuse TestLevel if both scenes were opened together in the Editor.
        // Loading another copy would leave the original EventSystem active.
        Scene existingScene = SceneManager.GetSceneByName(targetScene);
        if (!existingScene.IsValid()) existingScene = SceneManager.GetSceneByPath(targetScene);
        if (existingScene.IsValid() && existingScene.isLoaded && existingScene != gameObject.scene)
        {
            HideLoadedGameplay(existingScene, LoadSceneMode.Additive);
        }
        else
        {
            // Let the opening display a frame before scene loading begins.
            yield return null;
            // Incoming EventSystems enable before sceneLoaded. Temporarily
            // suspend the opening's to avoid two active systems during that gap.
            SuspendOpeningEventSystems();
            SceneManager.sceneLoaded += HideLoadedGameplay;
            AsyncOperation loading = null;
            try
            {
                loading = SceneManager.LoadSceneAsync(targetScene, LoadSceneMode.Additive);
            }
            catch (Exception error)
            {
                Fail(error);
            }
            if (HasFailed) yield break;
            yield return loading;
            SceneManager.sceneLoaded -= HideLoadedGameplay;
        }
        if (!gameplayScene.IsValid() || roots == null)
        {
            Fail(new InvalidOperationException("The gameplay scene did not finish loading."));
            yield break;
        }

        foreach (BSPGenerator generator in generators)
        {
            // Flatten nested iterators so generation errors reach the opening's
            // loading status instead of leaving an endless waiting screen.
            var work = new Stack<IEnumerator>();
            work.Push(generator.GenerateOverFrames());
            while (work.Count > 0)
            {
                bool advanced = false;
                object instruction = null;
                try
                {
                    advanced = work.Peek().MoveNext();
                    if (advanced) instruction = work.Peek().Current;
                }
                catch (Exception error)
                {
                    Fail(error);
                }
                if (HasFailed) yield break;
                if (!advanced) work.Pop();
                else if (instruction is IEnumerator nested) work.Push(nested);
                else yield return instruction;
            }
        }

        pendingScene = null;
        IsReady = true;
    }

    private void HideLoadedGameplay(Scene scene, LoadSceneMode mode)
    {
        if (!IsPreloading(scene) || mode != LoadSceneMode.Additive) return;
        gameplayScene = scene;
        roots = scene.GetRootGameObjects();
        rootStates = new bool[roots.Length];

        // sceneLoaded runs before Start: defer the tutorial, lives, enemies,
        // cameras and UI until the actual handoff to gameplay.
        for (int i = 0; i < roots.Length; i++)
        {
            rootStates[i] = roots[i].activeSelf;
            foreach (BSPGenerator generator in roots[i].GetComponentsInChildren<BSPGenerator>(true))
                if (generator.isActiveAndEnabled) generators.Add(generator);
            foreach (AudioSource source in roots[i].GetComponentsInChildren<AudioSource>(true))
                if (source.isActiveAndEnabled && source.playOnAwake) startupAudio.Add(source);
        }
        foreach (GameObject root in roots) root.SetActive(false);
        RestoreOpeningEventSystems();
        // PlayerMovement.Awake locks the cursor while the scene is being loaded.
        Cursor.lockState = openingCursorLock;
        Cursor.visible = openingCursorVisible;
    }

    public void EnterGameplay()
    {
        if (!IsReady || enteredGameplay) return;
        enteredGameplay = true;
        Scene openingScene = gameObject.scene;
        SceneManager.SetActiveScene(gameplayScene);

        // Remove the opening camera/listener and UI before enabling gameplay's.
        GameObject owner = transform.root.gameObject;
        SuspendOpeningEventSystems();
        foreach (GameObject root in openingScene.GetRootGameObjects())
            if (root != owner) root.SetActive(false);

        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        for (int i = 0; i < roots.Length; i++)
            if (roots[i] != null) roots[i].SetActive(rootStates[i]);
        foreach (AudioSource source in startupAudio)
            if (source != null && source.isActiveAndEnabled && !source.isPlaying) source.Play();

        SceneManager.UnloadSceneAsync(openingScene);
    }

    private void Fail(Exception error)
    {
        HasFailed = true;
        pendingScene = null;
        SceneManager.sceneLoaded -= HideLoadedGameplay;
        RestoreOpeningEventSystems();
        Debug.LogException(error, this);
    }

    private void SuspendOpeningEventSystems()
    {
        foreach (GameObject root in gameObject.scene.GetRootGameObjects())
        {
            foreach (EventSystem system in root.GetComponentsInChildren<EventSystem>(true))
            {
                if (!system.isActiveAndEnabled) continue;
                suspendedOpeningEventSystems.Add(system);
                system.enabled = false;
            }
        }
    }

    private void RestoreOpeningEventSystems()
    {
        foreach (EventSystem system in suspendedOpeningEventSystems)
            if (system != null) system.enabled = true;
        suspendedOpeningEventSystems.Clear();
    }

    private void OnApplicationQuit()
    {
        quitting = true;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= HideLoadedGameplay;
        if (!enteredGameplay) RestoreOpeningEventSystems();
        if (pendingScene == targetScene) pendingScene = null;
        if (!enteredGameplay && !quitting && Application.isPlaying
            && gameplayScene.IsValid() && gameplayScene.isLoaded)
            SceneManager.UnloadSceneAsync(gameplayScene);
    }
}
