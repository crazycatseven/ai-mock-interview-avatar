using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;

public class RemoveBadShader : Editor
{
    [MenuItem("MockInterview/Remove Bad Shader")]
    public static void Remove()
    {
        var graphicsSettings = AssetDatabase.LoadAssetAtPath<GraphicsSettings>("ProjectSettings/GraphicsSettings.asset");
        var serialized = new SerializedObject(graphicsSettings);
        var arrayProp = serialized.FindProperty("m_AlwaysIncludedShaders");

        for (int i = arrayProp.arraySize - 1; i >= 0; i--)
        {
            var shader = arrayProp.GetArrayElementAtIndex(i).objectReferenceValue as Shader;
            if (shader != null && shader.name.Contains("InternalError"))
            {
                Debug.Log($"Removing shader: {shader.name} at index {i}");
                arrayProp.DeleteArrayElementAtIndex(i);
                // DeleteArrayElement on object ref sets to null first, need to delete again
                if (i < arrayProp.arraySize)
                {
                    var val = arrayProp.GetArrayElementAtIndex(i).objectReferenceValue;
                    if (val == null)
                        arrayProp.DeleteArrayElementAtIndex(i);
                }
            }
        }

        serialized.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
        Debug.Log("✅ Done removing bad shaders");
    }
}
