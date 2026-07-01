using UnityEditor;
using UnityEngine;
using System.IO;

/// <summary>
/// Creates a material from the selected texture via context menu.
/// </summary>
public static class MaterialFromTexture
{
    private const string menuName = "Assets/Create/Material From Texture";

    [MenuItem(menuName)]
    private static void CreateMaterial()
    {
        Object selected = Selection.activeObject;
        string texturePath = AssetDatabase.GetAssetPath(selected);
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);

        if (texture == null)
        {
            Debug.LogError("Selected asset is not a texture.");
            return;
        }

        string folderPath = Path.GetDirectoryName(texturePath);
        string materialPath = Path.Combine(folderPath, texture.name + "_Mat.mat");

        Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.mainTexture = texture;

        AssetDatabase.CreateAsset(material, materialPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorGUIUtility.PingObject(material);
    }

    [MenuItem(menuName, true)]
    private static bool Validate()
    {
        Object selected = Selection.activeObject;
        return selected != null && selected is Texture2D;
    }
}
