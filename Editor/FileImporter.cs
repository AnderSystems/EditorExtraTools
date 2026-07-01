using UnityEditor;
using UnityEngine;
using System.IO;

/// <summary>
/// Adds a context menu item to import external files into the Unity project.
/// </summary>
public static class FileImporter
{
    private const string menuName = "Assets/Import File...";

    [MenuItem(menuName)]
    private static void ImportFile()
    {
        string selectedPath = EditorUtility.OpenFilePanel("Select file to import", "", "");
        if (string.IsNullOrEmpty(selectedPath)) return;

        string targetPath = GetSelectedPathOrFallback();
        string fileName = Path.GetFileName(selectedPath);
        string destinationPath = Path.Combine(targetPath, fileName);

        // Check if the file already exists
        if (File.Exists(destinationPath))
        {
            bool overwrite = EditorUtility.DisplayDialog(
                "File already exists",
                $"The file \"{fileName}\" already exists in:\n{targetPath}\n\nDo you want to overwrite it?",
                "Yes, overwrite",
                "No, cancel"
            );

            if (!overwrite) return;
        }

        File.Copy(selectedPath, destinationPath, true);
        AssetDatabase.Refresh();
    }

    /// <summary>
    /// Gets the selected folder path in the Project window. If nothing is selected, returns "Assets".
    /// </summary>
    private static string GetSelectedPathOrFallback()
    {
        string path = "Assets";
        foreach (var obj in Selection.GetFiltered(typeof(Object), SelectionMode.Assets))
        {
            string assetPath = AssetDatabase.GetAssetPath(obj);
            if (Directory.Exists(assetPath))
                return assetPath;
            else
                return Path.GetDirectoryName(assetPath).Replace("\\", "/");
        }
        return path;
    }

    [MenuItem(menuName, true)]
    private static bool ValidateMenu() => true;
}
