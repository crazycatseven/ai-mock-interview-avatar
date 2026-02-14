using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class FixCamera
{
    [MenuItem("MockInterview/Fix Camera")]
    public static void Fix()
    {
        // Open the scene
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/InterviewScene.unity");

        // Fix camera — pull back, widen FOV for portrait mode
        var cam = Camera.main;
        if (cam != null)
        {
            // Position: further back, slightly above chest level
            cam.transform.position = new Vector3(0f, 1.35f, 2.8f);
            cam.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            cam.fieldOfView = 25f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.12f, 0.12f, 0.15f);
            Debug.Log("[FixCamera] Camera repositioned: (0, 1.35, 2.8), FOV=25");
        }

        // Remove any Rigidbody from AvatarParent (prevent falling)
        var avatarParent = GameObject.Find("AvatarParent");
        if (avatarParent != null)
        {
            var rb = avatarParent.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Object.DestroyImmediate(rb);
                Debug.Log("[FixCamera] Removed Rigidbody from AvatarParent");
            }
            // Lock position
            avatarParent.transform.position = Vector3.zero;
        }

        // Move background back
        var bg = GameObject.Find("Background");
        if (bg != null)
        {
            bg.transform.position = new Vector3(0f, 1.2f, -2f);
            bg.transform.localScale = new Vector3(8f, 6f, 1f);
        }

        EditorSceneManager.SaveScene(scene);
        Debug.Log("[FixCamera] Scene saved!");
    }
}
