using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class GroupObjects : Editor
{
    /// <summary>
    /// Stores the last created group to prevent nested grouping.
    /// </summary>
    static GameObject lastObjectOperation;

    [MenuItem("GameObject/Group Objects", false, 0)]
    public static void GroupObjectsSelected()
    {
        if (Selection.activeGameObject != lastObjectOperation)
        {
            lastObjectOperation = null;
        }

        if (lastObjectOperation != null || Selection.transforms.Length == 0)
            return;

        GameObject go = new GameObject($"[Group] ({Selection.transforms.Length})");
        Undo.RegisterCreatedObjectUndo(go, "Group Objects");

        Vector3 goCenter = Vector3.zero;
        Vector3 goEuler = Vector3.zero;

        foreach (Transform t in Selection.transforms)
        {
            goCenter += t.position;
            goEuler += t.eulerAngles;
        }

        go.transform.position = goCenter / Selection.transforms.Length;
        go.transform.eulerAngles = goEuler / Selection.transforms.Length;

        Transform firstSelected = Selection.transforms[0];
        Undo.SetTransformParent(go.transform, firstSelected.parent, "Reparent Group");
        go.transform.SetSiblingIndex(firstSelected.GetSiblingIndex());

        foreach (Transform t in Selection.transforms)
        {
            Undo.SetTransformParent(t, go.transform, "Add to Group");
        }

        Selection.activeGameObject = go;
        lastObjectOperation = go;
    }

    [MenuItem("GameObject/Wrap Selected With Rotation Pivot", false, 0)]
    public static void WrapSelectedWithRotationPivot()
    {
        // SelectionMode.TopLevel prevents nesting by only picking the highest parents in the selection
        Transform[] selectedTransforms = Selection.GetTransforms(SelectionMode.TopLevel | SelectionMode.Editable);
        List<GameObject> pivots = new List<GameObject>();

        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName("Wrap with Rotation Pivot");

        foreach (Transform trans in selectedTransforms)
        {
            GameObject pivot = new GameObject($"{trans.name}_Pivot");
            Undo.RegisterCreatedObjectUndo(pivot, "Create Pivot");

            pivot.transform.position = trans.position;
            // Corrected: Use original object's Y rotation
            pivot.transform.rotation = Quaternion.Euler(0, trans.eulerAngles.y, 0);

            Undo.SetTransformParent(pivot.transform, trans.parent, "Reparent Pivot");
            pivot.transform.SetSiblingIndex(trans.GetSiblingIndex());

            Undo.SetTransformParent(trans, pivot.transform, "Child to Pivot");

            pivots.Add(pivot);
        }

        Undo.CollapseUndoOperations(Undo.GetCurrentGroup());
        Selection.objects = pivots.ToArray();
    }
}