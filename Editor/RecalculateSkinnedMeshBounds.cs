using UnityEngine;
using UnityEditor;

/// <summary>
/// Editor utility to recalculate bounds for SkinnedMeshRenderer components.
/// </summary>
public class RecalculateSkinnedMeshBounds
{
    [MenuItem("CONTEXT/SkinnedMeshRenderer/Recalculate Bounds")]
    private static void RecalculateBounds(MenuCommand command)
    {
        SkinnedMeshRenderer skinnedMeshRenderer = command.context as SkinnedMeshRenderer;

        if (skinnedMeshRenderer == null)
        {
            Debug.LogError("No SkinnedMeshRenderer found!");
            return;
        }

        if (skinnedMeshRenderer.sharedMesh == null)
        {
            Debug.LogError("SkinnedMeshRenderer has no mesh assigned!");
            return;
        }

        // Store original state for undo
        Undo.RecordObject(skinnedMeshRenderer, "Recalculate Bounds");

        // Create a temporary mesh to bake the current pose
        Mesh bakedMesh = new Mesh();
        skinnedMeshRenderer.BakeMesh(bakedMesh);

        // Calculate new bounds from the baked mesh
        Bounds newBounds = bakedMesh.bounds;

        // Apply the new bounds
        skinnedMeshRenderer.localBounds = newBounds;

        // Clean up
        Object.DestroyImmediate(bakedMesh);

        // Mark as dirty for saving
        EditorUtility.SetDirty(skinnedMeshRenderer);

        Debug.Log($"Bounds recalculated for {skinnedMeshRenderer.gameObject.name}. New bounds: {newBounds}");
    }
}