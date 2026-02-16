using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class AddCameraAutoFit
{
    [MenuItem("MockInterview/Add Camera AutoFit")]
    public static void Add()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/InterviewScene.unity");
        var cam = Camera.main;
        if (cam != null)
        {
            // Remove old CameraAutoFit if exists
            var existing = cam.GetComponent<CameraAutoFit>();
            if (existing != null) Object.DestroyImmediate(existing);

            var autoFit = cam.gameObject.AddComponent<CameraAutoFit>();
            autoFit.portraitFOV = 25f;
            autoFit.portraitPos = new Vector3(0f, 1.35f, 2.8f);
            autoFit.landscapeFOV = 20f;
            autoFit.landscapePos = new Vector3(0f, 1.35f, 2.2f);
            Debug.Log("[AddCameraAutoFit] Added CameraAutoFit to Main Camera");
        }
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[AddCameraAutoFit] Scene saved!");
    }
}
