using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using System.Collections.Generic;

public class FixShaders : Editor
{
    [MenuItem("MockInterview/Fix Shaders for WebGL")]
    public static void Fix()
    {
        // Find all glTFast and standard shaders that need to be included
        string[] shaderNames = new string[]
        {
            "glTF/PbrMetallicRoughness",
            "glTF/PbrSpecularGlossiness", 
            "glTF/Unlit",
            "Standard",
            "Standard (Specular setup)",
            "Unlit/Color",
            "Unlit/Texture",
            "Sprites/Default"
        };

        var graphicsSettings = AssetDatabase.LoadAssetAtPath<GraphicsSettings>("ProjectSettings/GraphicsSettings.asset");
        var serialized = new SerializedObject(graphicsSettings);
        var arrayProp = serialized.FindProperty("m_AlwaysIncludedShaders");

        // Collect existing shaders
        HashSet<string> existing = new HashSet<string>();
        for (int i = 0; i < arrayProp.arraySize; i++)
        {
            var shader = arrayProp.GetArrayElementAtIndex(i).objectReferenceValue as Shader;
            if (shader != null)
                existing.Add(shader.name);
        }

        int added = 0;
        foreach (string name in shaderNames)
        {
            if (existing.Contains(name)) continue;
            
            Shader shader = Shader.Find(name);
            if (shader == null)
            {
                Debug.LogWarning($"Shader not found: {name}");
                continue;
            }

            int idx = arrayProp.arraySize;
            arrayProp.InsertArrayElementAtIndex(idx);
            arrayProp.GetArrayElementAtIndex(idx).objectReferenceValue = shader;
            added++;
            Debug.Log($"Added shader: {name}");
        }

        serialized.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();
        Debug.Log($"✅ Added {added} shaders to Always Included Shaders");
    }
}
