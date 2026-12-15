/*
 * GraphUI.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Draws graph puzzles in the UI, parses vertex answers, and reports results to the puzzle activator.
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;

public class GraphUI : MonoBehaviour {
    public enum PuzzleType {
        MaximumClique = 0,
        HamiltonianPath = 1,
        MinimumVertexCover = 2
    }

    [Header("Puzzle UI References")]
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private GameObject vertexPrefab;
    [SerializeField] private GameObject edgePrefab;

    [Header("Graph Generation")]
    [Tooltip("Keep graphs small: finding the optimal clique and cover enumerates every vertex subset.")]
    [SerializeField] private int numNodes = 8;

    [Header("Graph Layout")]
    // Graph nodes are drawn around an ellipse in Canvas coordinates.
    [SerializeField] private float ellipseMajorAxis = 300f;
    [SerializeField] private float ellipseMinorAxis = 200f;

    // Width of displayed edge
    [SerializeField] private float edgeWidth = 6f;
    // Probability of an edge being present (for random graph generation)
    [SerializeField] private float edgeDensity = 0.7f;

    [Header("Graph Containers")]
    [SerializeField] private RectTransform edgeContainer;
    [SerializeField] private RectTransform vertexContainer;

    [Header("Puzzle Timer")]
    [SerializeField, Min(1f)] private float puzzleTimeSeconds = 15f;
    [SerializeField] private TMP_Text countdownText;

    private float timeRemaining;
    private bool timerRunning;

    [Header("Answer Input")]
    [SerializeField] private TMP_InputField answerBox;

    [Header("Answer Feedback")]
    [Min(0.25f)] [SerializeField] private float resultDisplaySeconds = 1f;
    [SerializeField] private AudioClip successSound;
    [SerializeField] private AudioClip failureSound;
    [SerializeField] private AudioMixerGroup feedbackMixerGroup;
    [SerializeField, Range(0f, 1f)] private float feedbackVolume = 0.75f;
    private bool showingFeedback;
    private GameObject feedbackPanel;
    private TMP_Text feedbackText;
    private enum AnswerResult { Invalid, Success, Failure }

    // graph stores the graph data structure
    private Graph graph;
    // vertices and edges store the rendered UI GameObjects
    private List<GameObject> vertices, edges;

    private PuzzleType puzzleType;
    private PuzzleType? requestedPuzzleType;
    private string[] questions = {
        "Find a maximum clique in the graph. List the vertex numbers of the clique (comma separated). If there are multiple maximum cliques, you may enter any.",
        "Find a Hamiltonian path in the graph. List the vertex numbers of the path in order (comma separated). If there are multiple Hamiltonian paths, you may enter any.",
        "Find a minimum vertex cover in the graph. List the vertex numbers of the vertex cover (comma separated). If there are minimum vertex covers, you may enter any."
    };

    // Store a reference to the PuzzleActivator object that activated
    // this puzzle.
    private PuzzleActivator activator;

    public void SetDifficulty() {
        // Puzzle is larger on higher difficulty settings
        switch (GameSettings.Difficulty) {
            case Difficulty.Easy:
                numNodes = 5;
                edgeDensity = 0.6f;
                puzzleTimeSeconds = 15f;
                break;

            case Difficulty.Normal:
                numNodes = 6;
                edgeDensity = 0.5f;
                puzzleTimeSeconds = 20f;
                break;

            case Difficulty.Hard:
                numNodes = 7;
                edgeDensity = 0.5f;
                puzzleTimeSeconds = 20f;
                break;

            case Difficulty.AI:
                numNodes = 10;
                edgeDensity = 0.6f;
                puzzleTimeSeconds = 25f;
                break;
        }
    }

    public void Initialize(PuzzleActivator puzzleActivator, PuzzleType? fixedPuzzleType = null) {
        activator = puzzleActivator;
        requestedPuzzleType = fixedPuzzleType;

        // Register function to be called when answer is submitted
        answerBox.onSubmit.AddListener(CheckAnswer);

        vertices = new List<GameObject>();
        edges = new List<GameObject>();

        SetDifficulty();

        System.Random rng = new System.Random();
        puzzleType = requestedPuzzleType ?? (PuzzleType)rng.Next(questions.Length);
        questionText.text = questions[(int)puzzleType];
        graph = new Graph(numNodes, edgeDensity, puzzleType == PuzzleType.HamiltonianPath);
        DrawGraph();

        timeRemaining = puzzleTimeSeconds;
        timerRunning = true;
        UpdateCountdownDisplay();
    }

    private void DrawGraph() {
        // Draw vertices
        for (int i = 0; i < graph.vertexCount; i++) {
            CreateVertex(i);
        }
        // Draw edges
        for (int i = 0; i < graph.vertexCount; i++) {
            for (int j = i + 1; j < graph.vertexCount; j++) {
                if (graph.adjacencyMatrix[i, j] == true) {
                    CreateEdge(i, j);
                }
            }
        }  
    }

    private void CreateVertex(int id) {
        GameObject vertex = Instantiate(vertexPrefab, vertexContainer);
        RectTransform rect = vertex.GetComponent<RectTransform>();

        // Evenly distribute vertices around the ellipse
        float angle = 2f * Mathf.PI * id / graph.vertexCount;

        float x = ellipseMajorAxis * Mathf.Cos(angle);
        float y = ellipseMinorAxis * Mathf.Sin(angle);

        rect.anchoredPosition = new Vector2(x, y);

        // Set the vertex label to contain integer ID
        VertexUI vertexUI = vertex.GetComponent<VertexUI>();
        vertexUI.SetLabel(id);

        // Store created vertex
        vertices.Add(vertex);
    }

    private void CreateEdge(int from, int to) {
        // Get the screen positions of the two vertices the edge connects
        RectTransform fromVertex = vertices[from].GetComponent<RectTransform>();
        RectTransform toVertex = vertices[to].GetComponent<RectTransform>();
        Vector2 fromPos = fromVertex.anchoredPosition;
        Vector2 toPos = toVertex.anchoredPosition;

        // Instantiate edge object based on prefab
        GameObject edge = Instantiate(edgePrefab, edgeContainer);
        RectTransform rect = edge.GetComponent<RectTransform>();
        Vector2 direction = toPos - fromPos;

        float length = direction.magnitude;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Rotate and scale edge (which is just a square image) so that it is
        // drawn between two vertices
        rect.anchoredPosition = (fromPos + toPos) / 2f;
        rect.sizeDelta = new Vector2(length, edgeWidth);
        rect.rotation = Quaternion.Euler(0f, 0f, angle);

        // Store created edge
        edges.Add(edge);
    }

    private void CheckAnswer(string input) {
        if (showingFeedback) return;
        // Parse user's answer
        string[] parts = (input ?? string.Empty).Split(',');
        List<int> nodes = new List<int>();
        foreach (string part in parts) {
            if (!int.TryParse(part.Trim(), out int node)) {
                StartCoroutine(ShowFeedback(AnswerResult.Invalid,
                    "Enter vertex numbers separated by commas, for example: 0, 1, 2."));
                return;
            }

            // Make sure the vertex ID is valid
            if (node < 0 || node >= graph.vertexCount) {
                StartCoroutine(ShowFeedback(AnswerResult.Invalid,
                    "Vertex " + node + " is not in this graph. Use numbers from 0 to " + (graph.vertexCount - 1) + "."));
                return;
            }
            nodes.Add(node);
        }

        if (puzzleType == PuzzleType.MaximumClique) {
            // Check whether the submitted vertices form a max clique
            if (!graph.CheckClique(nodes)) {
                StartCoroutine(ShowFeedback(AnswerResult.Failure, "Those vertices do not form a clique."));
            } else if (nodes.Count < graph.maxClique) {
                StartCoroutine(ShowFeedback(AnswerResult.Failure, "There is a larger clique in this graph."));
            } else {
                StartCoroutine(ShowFeedback(AnswerResult.Success, "You found a maximum clique!"));
            }
        } else if (puzzleType == PuzzleType.HamiltonianPath) {
            // Check whether the submitted vertices form a Hamiltonian path
            if (!graph.CheckHamiltonianPath(nodes)) {
                StartCoroutine(ShowFeedback(AnswerResult.Failure, "That sequence is not a Hamiltonian path."));
            } else {
                StartCoroutine(ShowFeedback(AnswerResult.Success, "You found a Hamiltonian path!"));
            }
        } else {
            // Check whether the submitted vertices form a min vertex cover
            if (!graph.VertexCover(nodes)) {
                StartCoroutine(ShowFeedback(AnswerResult.Failure, "Those vertices do not cover every edge."));
            } else if (nodes.Count > graph.minVertexCover) {
                StartCoroutine(ShowFeedback(AnswerResult.Failure, "There is a smaller vertex cover in this graph."));
            } else {
                StartCoroutine(ShowFeedback(AnswerResult.Success, "You found a minimum vertex cover!"));
            }
        }
    }

    private IEnumerator ShowFeedback(AnswerResult result, string message) {
        showingFeedback = true;
        answerBox.interactable = false;
        PlayResultSound(result);
        if (feedbackPanel == null) CreateFeedbackPanel();
        if (result == AnswerResult.Success) 
            timerRunning = false;

        string title = result == AnswerResult.Success ? "Puzzle solved!"
            : result == AnswerResult.Failure ? "Incorrect answer" : "Check your answer";
        feedbackText.color = result == AnswerResult.Success ? new Color(0.4f, 1f, 0.65f)
            : result == AnswerResult.Failure ? new Color(1f, 0.45f, 0.45f) : new Color(1f, 0.85f, 0.4f);
        feedbackText.text = "<b>" + title + "</b>\n\n<size=65%>" + message + "</size>";
        feedbackPanel.transform.SetAsLastSibling();
        feedbackPanel.SetActive(true);

        // Puzzle gameplay is paused, so use real time to allow the message to finish.
        yield return new WaitForSecondsRealtime(Mathf.Max(0.25f, resultDisplaySeconds));
        if (result == AnswerResult.Success) {
            activator.SucceedPuzzle();
        } else if (result == AnswerResult.Failure) {
            activator.FailPuzzle();
        } else {
            // Formatting mistakes keep the current puzzle open without a penalty.
            feedbackPanel.SetActive(false);
            answerBox.interactable = true;
            showingFeedback = false;
            answerBox.Select();
            answerBox.ActivateInputField();
        }
    }

    private void PlayResultSound(AnswerResult result) {
        AudioClip clip = result == AnswerResult.Success ? successSound
            : result == AnswerResult.Failure ? failureSound : null;
        if (clip == null) return;

        // Keep the sound independent so closing the puzzle cannot cut it off.
        GameObject soundObject = new GameObject("Puzzle Result Sound");
        AudioSource source = soundObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        source.outputAudioMixerGroup = feedbackMixerGroup;
        source.volume = feedbackVolume;
        source.clip = clip;
        source.Play();
        Destroy(soundObject, clip.length + 0.1f);
    }

    private void CreateFeedbackPanel() {
        Canvas canvas = GetComponentInParent<Canvas>();
        feedbackPanel = new GameObject("Puzzle Result", typeof(RectTransform), typeof(Image));
        RectTransform panel = feedbackPanel.GetComponent<RectTransform>();
        panel.SetParent(canvas != null ? canvas.transform : transform, false);
        panel.anchorMin = Vector2.zero;
        panel.anchorMax = Vector2.one;
        panel.offsetMin = panel.offsetMax = Vector2.zero;
        feedbackPanel.GetComponent<Image>().color = new Color(0.025f, 0.035f, 0.055f, 0.97f);

        GameObject label = new GameObject("Result Message", typeof(RectTransform), typeof(TextMeshProUGUI));
        RectTransform labelRect = label.GetComponent<RectTransform>();
        labelRect.SetParent(panel, false);
        labelRect.anchorMin = new Vector2(0.1f, 0.25f);
        labelRect.anchorMax = new Vector2(0.9f, 0.75f);
        labelRect.offsetMin = labelRect.offsetMax = Vector2.zero;
        feedbackText = label.GetComponent<TextMeshProUGUI>();
        feedbackText.font = questionText.font;
        feedbackText.fontSize = 36f;
        feedbackText.enableAutoSizing = true;
        feedbackText.fontSizeMin = 18f;
        feedbackText.fontSizeMax = 36f;
        feedbackText.alignment = TextAlignmentOptions.Center;
        feedbackText.raycastTarget = false;
    }

    private void Update() {
        if (!timerRunning || showingFeedback)
            return;

        timeRemaining -= Time.unscaledDeltaTime;
        if (timeRemaining <= 0f) {
            timeRemaining = 0f;
            timerRunning = false;
            UpdateCountdownDisplay();

            StartCoroutine(ShowFeedback(AnswerResult.Failure, "You ran out of time."));
            return;
        }
        UpdateCountdownDisplay();
    }

    private void UpdateCountdownDisplay() {
        if (countdownText == null)
            return;

        int seconds = Mathf.CeilToInt(timeRemaining);
        countdownText.text = $"Time: {seconds}s";
    }

    private void OnDestroy() {
        if (answerBox != null) answerBox.onSubmit.RemoveListener(CheckAnswer);
    }
}
