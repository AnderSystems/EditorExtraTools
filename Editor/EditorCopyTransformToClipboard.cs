using UnityEditor;
using UnityEngine;

public class EditorCopyTransformToClipboard : MonoBehaviour
{
    // Chave para armazenar os dados do Transform no Clipboard do Editor.
    // Usaremos JSON para serializar as posições, rotações e escalas.
    private const string CLIPBOARD_KEY = "CustomTransformClipboardData";

    // Estrutura para serializar e deserializar os dados do Transform.
    [System.Serializable]
    private class TransformData
    {
        public Vector3 localPosition;
        public Quaternion localRotation;
        public Vector3 localScale;
        public Vector3 worldPosition;
        public Quaternion worldRotation;
    }

    /// <summary>
    /// Item de menu para COPIAR os dados LOCAL e GLOBAL do Transform para o clipboard.
    /// O caminho "Component/Transform/" adiciona a opção ao menu de contexto
    /// do componente Transform no Inspector (os três pontinhos).
    /// </summary>
    [MenuItem("CONTEXT/Transform/Copy Transform To Clipboard", false, 0)]
    private static void CopyTransformToClipboard(MenuCommand command)
    {
        // Pega o componente Transform que foi clicado.
        Transform transform = (Transform)command.context;

        // Cria e preenche a estrutura de dados.
        TransformData data = new TransformData
        {
            localPosition = transform.localPosition,
            localRotation = transform.localRotation,
            localScale = transform.localScale,
            worldPosition = transform.position,
            worldRotation = transform.rotation
        };

        // Serializa a estrutura para JSON.
        string json = JsonUtility.ToJson(data, true);

        // Armazena a string JSON no clipboard do sistema.
        EditorGUIUtility.systemCopyBuffer = json;

        Debug.Log($"Dados do Transform de '{transform.gameObject.name}' copiados para o clipboard.");
    }

    /// <summary>
    /// Item de menu para COLAR os dados LOCAIS do Transform.
    /// </summary>
    [MenuItem("CONTEXT/Transform/Paste From Clipboard (Local Transform)", false, 1)]
    private static void PasteLocalTransform(MenuCommand command)
    {
        Transform transform = (Transform)command.context;
        TransformData data = GetTransformDataFromClipboard();

        if (data == null)
        {
            Debug.LogWarning("Clipboard não contém dados de Transform válidos.");
            return;
        }

        // Garante que a operação seja rastreada pelo sistema de Undo.
        Undo.RecordObject(transform, $"Paste Local Transform to {transform.gameObject.name}");

        // Aplica os valores LOCAIS.
        transform.localPosition = data.localPosition;
        transform.localRotation = data.localRotation;
        transform.localScale = data.localScale;
    }

    /// <summary>
    /// Item de menu para COLAR os dados GLOBAIS (World) do Transform.
    /// </summary>
    [MenuItem("CONTEXT/Transform/Paste From Clipboard (World Transform)", false, 2)]
    private static void PasteWorldTransform(MenuCommand command)
    {
        Transform transform = (Transform)command.context;
        TransformData data = GetTransformDataFromClipboard();

        if (data == null)
        {
            Debug.LogWarning("Clipboard não contém dados de Transform válidos.");
            return;
        }

        // Garante que a operação seja rastreada pelo sistema de Undo.
        Undo.RecordObject(transform, $"Paste World Transform to {transform.gameObject.name}");

        // Aplica os valores GLOBAIS (World).
        transform.position = data.worldPosition;
        transform.rotation = data.worldRotation;
        // NOTA: A escala global pode ser complexa de aplicar diretamente
        // devido à hierarquia. Por padrão, a Unity usa localScale.
        // Vamos manter a localScale original para evitar problemas de hierarquia.

        // Se quiser usar a escala local copiada:
        transform.localScale = data.localScale;
    }

    // --- Métodos de Validação (Opcionais, mas Recomendados) ---

    /// <summary>
    /// Método de validação para habilitar/desabilitar o menu de Colar Local.
    /// Só é habilitado se houver dados de Transform válidos no clipboard.
    /// </summary>
    [MenuItem("CONTEXT/Transform/Paste From Clipboard (Local Transform)", true)]
    private static bool ValidatePasteLocalTransform(MenuCommand command)
    {
        return CanPasteTransform();
    }

    /// <summary>
    /// Método de validação para habilitar/desabilitar o menu de Colar Global.
    /// Só é habilitado se houver dados de Transform válidos no clipboard.
    /// </summary>
    [MenuItem("CONTEXT/Transform/Paste From Clipboard (World Transform)", true)]
    private static bool ValidatePasteWorldTransform(MenuCommand command)
    {
        return CanPasteTransform();
    }

    // --- Métodos Auxiliares ---

    private static TransformData GetTransformDataFromClipboard()
    {
        string json = EditorGUIUtility.systemCopyBuffer;

        if (string.IsNullOrEmpty(json))
        {
            return null;
        }

        try
        {
            // Tenta deserializar o JSON
            TransformData data = JsonUtility.FromJson<TransformData>(json);
            return data;
        }
        catch (System.Exception)
        {
            // Se a deserialização falhar (o conteúdo do clipboard não é nosso JSON de Transform), retorna null.
            return null;
        }
    }

    private static bool CanPasteTransform()
    {
        // Verifica se o clipboard tem uma string que possa ser um JSON de TransformData.
        string json = EditorGUIUtility.systemCopyBuffer;

        if (string.IsNullOrEmpty(json) || !json.Contains("localPosition")) // Checagem simples para otimizar.
        {
            return false;
        }

        // Tenta deserializar de verdade para garantir que é um TransformData válido.
        return GetTransformDataFromClipboard() != null;
    }
}
