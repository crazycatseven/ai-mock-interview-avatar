using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

/// <summary>
/// Ready Player Me avatar loader - loads pre-bundled .glb from StreamingAssets
/// In WebGL, loads directly via URL (no file system access)
/// </summary>
public class AvatarLoader : MonoBehaviour
{
    [Header("Setup")]
    public Transform avatarParent;
    public AvatarController avatarController;
    public WebGLBridge webGLBridge;

    [Header("Model")]
    public string modelFileName = "avatar.glb";

    private GameObject _loadedAvatar;

    void Start()
    {
        LoadAvatar();
    }

    public void LoadAvatar()
    {
        StartCoroutine(LoadAvatarCoroutine());
    }

    private IEnumerator LoadAvatarCoroutine()
    {
        string url = System.IO.Path.Combine(Application.streamingAssetsPath, modelFileName);
        Debug.Log($"[AvatarLoader] Loading avatar from: {url}");

        // Use glTFast to load directly from URL (works in WebGL)
        var gltf = new GLTFast.GltfImport();
        var loadTask = gltf.Load(url);
        while (!loadTask.IsCompleted) yield return null;

        if (loadTask.Result)
        {
            _loadedAvatar = new GameObject("RPM_Avatar");
            if (avatarParent != null)
                _loadedAvatar.transform.SetParent(avatarParent, false);

            var instantiateTask = gltf.InstantiateMainSceneAsync(_loadedAvatar.transform);
            while (!instantiateTask.IsCompleted) yield return null;

            Debug.Log("[AvatarLoader] Avatar instantiated!");
            SetupAvatarController();
        }
        else
        {
            Debug.LogError("[AvatarLoader] Failed to parse GLB");
        }
    }

    private void SetupAvatarController()
    {
        if (_loadedAvatar == null || avatarController == null) return;

        var renderers = _loadedAvatar.GetComponentsInChildren<SkinnedMeshRenderer>();
        SkinnedMeshRenderer faceMesh = null;
        int maxBlendshapes = 0;

        foreach (var renderer in renderers)
        {
            if (renderer.sharedMesh != null && renderer.sharedMesh.blendShapeCount > maxBlendshapes)
            {
                maxBlendshapes = renderer.sharedMesh.blendShapeCount;
                faceMesh = renderer;
            }
        }

        if (faceMesh != null)
        {
            avatarController.faceMesh = faceMesh;
            Debug.Log($"[AvatarLoader] Face mesh: {faceMesh.name}, {maxBlendshapes} blendshapes");
        }
        else
        {
            Debug.LogWarning("[AvatarLoader] No face mesh found!");
        }

        if (webGLBridge != null)
            webGLBridge.SendEvent("avatarLoaded", $"{{\"blendshapes\": {maxBlendshapes}}}");
    }
}
