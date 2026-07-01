using UnityEditor;
using UnityEngine;

public class RecenterCollider : Editor
{
    [MenuItem("CONTEXT/BoxCollider/Recenter")]
    public static void RecenterBoxCollider(MenuCommand command)
    {
        BoxCollider boxCollider = (BoxCollider)command.context;
        boxCollider.transform.position = boxCollider.bounds.center;
        boxCollider.center = Vector3.zero;
    }
}
