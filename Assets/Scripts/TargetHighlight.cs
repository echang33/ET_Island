/*
 * TargetHighlight.cs
 * Team members: Ethan Chang, Ryan Wu, Steven Tan
 * Purpose: Creates and toggles X-ray highlights for targets, including central-room entrances.
 */

using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class TargetHighlight : MonoBehaviour
{
    private static readonly System.Collections.Generic.HashSet<TargetHighlight>
        AllHighlights = new();

    private GameObject highlightVisual;
    private MeshRenderer highlightRenderer;

    private void OnEnable() => AllHighlights.Add(this);
    private void OnDisable() => AllHighlights.Remove(this);

    public void Init(Material xrayMaterial)
    {
        MeshFilter sourceFilter = GetComponent<MeshFilter>();
        if (sourceFilter == null || sourceFilter.sharedMesh == null)
        {
            Debug.LogError("Target needs a MeshFilter with a mesh.", this);
            return;
        }

        if (xrayMaterial == null)
        {
            Debug.LogError("Assign an X-ray material in the Inspector.", this);
            return;
        }

        highlightVisual = new GameObject("HighlightVisual");
        highlightVisual.transform.SetParent(transform, false);

        MeshFilter filter = highlightVisual.AddComponent<MeshFilter>();
        filter.sharedMesh = sourceFilter.sharedMesh;

        highlightRenderer = highlightVisual.AddComponent<MeshRenderer>();
        highlightRenderer.sharedMaterials = GetComponent<MeshRenderer>().sharedMaterials;
        highlightRenderer.sharedMaterial = xrayMaterial;

        highlightVisual.SetActive(false);
    }

    public void SetHighlighted(bool highlighted)
    {
        if (highlightVisual != null)
            highlightVisual.SetActive(highlighted);
    }

    public static void SetAllHighlighted(bool highlighted)
    {
        foreach (TargetHighlight target in AllHighlights)
        {
            if (target != null)
                target.SetHighlighted(highlighted);
        }
    }
}