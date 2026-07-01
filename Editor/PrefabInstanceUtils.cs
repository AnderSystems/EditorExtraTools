using UnityEditor;
using UnityEngine;

public class PrefabInstanceUtils : Editor
{
    //private static GameObject lastPrefab;

    /// <summary>
    /// Opens Unity's object picker to instantiate a prefab in the scene
    /// </summary>
    [MenuItem("GameObject/Prefab/Instantiate...", false, -100)]
    public static void SpawnPrefab()
    {
        string lastSearch = EditorPrefs.GetString("PrefabSearch", "");
        // Open Unity's object picker for prefabs
        EditorGUIUtility.ShowObjectPicker<GameObject>(null, false, "t:prefab", 0);
        EditorApplication.update += CheckPicker;
    }

    /// <summary>
    /// Checks if a prefab was selected from the object picker and instantiates it
    /// </summary>
    private static void CheckPicker()
    {
        // Try to get the picked object
        GameObject picked = EditorGUIUtility.GetObjectPickerObject() as GameObject;
        // If an object was selected
        if (picked != null)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(picked);
            Undo.RegisterCreatedObjectUndo(instance, "Spawn Prefab");
            if (Selection.activeTransform != null)
            {
                instance.transform.parent = Selection.activeTransform;
                instance.transform.localPosition = Vector3.zero;
            }
            else
            {
                instance.transform.position = SceneView.lastActiveSceneView.pivot;
            }
            Selection.activeGameObject = instance;
            //lastPrefab = picked;
            // Reset picker
            EditorApplication.update -= CheckPicker;
        }
    }

    /// <summary>
    /// Reverts all changes made to the selected prefab instance, restoring it to its original prefab state
    /// </summary>
    [MenuItem("GameObject/Prefab/Revert Changes", false, -99)]
    public static void RevertPrefabChanges()
    {
        GameObject selectedObject = Selection.activeGameObject;

        if (selectedObject == null)
        {
            Debug.LogWarning("No GameObject selected. Please select a prefab instance to revert changes.");
            return;
        }

        // Check if the selected object is a prefab instance
        if (!PrefabUtility.IsPartOfPrefabInstance(selectedObject))
        {
            Debug.LogWarning("Selected GameObject is not a prefab instance. Cannot revert changes.");
            return;
        }

        // Get the root of the prefab instance
        GameObject prefabRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(selectedObject);

        if (prefabRoot == null)
        {
            Debug.LogError("Could not find prefab instance root.");
            return;
        }

        // Register undo operation
        Undo.RegisterCompleteObjectUndo(prefabRoot, "Revert Prefab Changes");

        // Revert all overrides on the prefab instance
        PrefabUtility.RevertPrefabInstance(prefabRoot, InteractionMode.UserAction);

        Debug.Log($"Reverted all changes on prefab instance: {prefabRoot.name}");
    }

    /// <summary>
    /// Validates if the "Revert Changes" menu item should be enabled
    /// </summary>
    [MenuItem("GameObject/Prefab/Revert Changes", true)]
    public static bool ValidateRevertPrefabChanges()
    {
        GameObject selectedObject = Selection.activeGameObject;
        return selectedObject != null && PrefabUtility.IsPartOfPrefabInstance(selectedObject);
    }
}