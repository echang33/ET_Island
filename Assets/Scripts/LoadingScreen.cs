/*
 * LoadingScreen.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Displays a persistent loading overlay until scene loading and procedural generation finish.
 */

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour {
    private static LoadingScreen activeScreen;

    public static void LoadScene(string sceneName) {
        if (activeScreen != null) return;
        if (!Application.CanStreamedLevelBeLoaded(sceneName)) {
            Debug.LogError("Cannot load scene: " + sceneName);
            return;
        }

        GameObject overlay = new GameObject("Loading Screen", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        DontDestroyOnLoad(overlay);
        activeScreen = overlay.AddComponent<LoadingScreen>();
        activeScreen.CreateUI();
        activeScreen.StartCoroutine(activeScreen.Load(sceneName));
    }

    private void CreateUI() {
        Canvas canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;
        CanvasScaler scaler = GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject background = new GameObject("Background", typeof(RectTransform), typeof(Image));
        StretchToScreen(background);
        background.GetComponent<Image>().color = Color.black;

        GameObject label = new GameObject("Loading Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        StretchToScreen(label);
        TextMeshProUGUI text = label.GetComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset;
        text.text = "Loading...";
        text.fontSize = 48f;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.raycastTarget = false;
    }

    private void StretchToScreen(GameObject child) {
        RectTransform rect = child.GetComponent<RectTransform>();
        rect.SetParent(transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private IEnumerator Load(string sceneName) {
        // Give the overlay a rendered frame before scene activation generates the labyrinth.
        Canvas.ForceUpdateCanvases();
        yield return null;
        yield return null;

        yield return SceneManager.LoadSceneAsync(sceneName);
        BSPGenerator generator = FindFirstObjectByType<BSPGenerator>();
        while (generator != null && !generator.IsGenerated)
            yield return null;

        // Let the new scene finish its startup callbacks before revealing it.
        yield return null;
        Destroy(gameObject);
    }

    private void OnDestroy() {
        if (activeScreen == this) activeScreen = null;
    }
}
