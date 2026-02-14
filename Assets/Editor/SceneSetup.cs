using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// 一键搭建面试场景
/// 菜单: MockInterview → Setup Scene
/// </summary>
public class SceneSetup : Editor
{
    [MenuItem("MockInterview/Setup Interview Scene")]
    public static void SetupScene()
    {
        // 创建新场景
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // --- Camera ---
        var cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0f, 1.4f, 1.5f);
            cam.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            cam.backgroundColor = new Color(0.15f, 0.15f, 0.18f);
            cam.fieldOfView = 30f;
        }

        // --- Lighting ---
        var light = GameObject.Find("Directional Light");
        if (light != null)
        {
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            light.GetComponent<Light>().intensity = 1.2f;
            light.GetComponent<Light>().color = new Color(1f, 0.96f, 0.9f);
        }

        // 补光
        var fillLight = new GameObject("Fill Light");
        var fl = fillLight.AddComponent<Light>();
        fl.type = LightType.Directional;
        fl.intensity = 0.5f;
        fl.color = new Color(0.8f, 0.85f, 1f);
        fillLight.transform.rotation = Quaternion.Euler(30f, 150f, 0f);

        // --- Avatar Parent ---
        var avatarParent = new GameObject("AvatarParent");
        avatarParent.transform.position = Vector3.zero;

        // --- Game Manager (WebGLBridge + AvatarLoader + AvatarController) ---
        var manager = new GameObject("GameManager");

        var bridge = manager.AddComponent<WebGLBridge>();
        var controller = manager.AddComponent<AvatarController>();
        var loader = manager.AddComponent<AvatarLoader>();

        // 连接引用
        bridge.avatarController = controller;
        loader.avatarController = controller;
        loader.webGLBridge = bridge;
        loader.avatarParent = avatarParent.transform;

        // --- Background (简单纯色平面) ---
        var bg = GameObject.CreatePrimitive(PrimitiveType.Quad);
        bg.name = "Background";
        bg.transform.position = new Vector3(0f, 1.2f, -1f);
        bg.transform.localScale = new Vector3(5f, 4f, 1f);
        var bgMat = new Material(Shader.Find("Unlit/Color"));
        bgMat.color = new Color(0.12f, 0.12f, 0.15f);
        bg.GetComponent<Renderer>().material = bgMat;

        // 保存场景
        string scenePath = "Assets/Scenes/InterviewScene.unity";
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
        {
            AssetDatabase.CreateFolder("Assets", "Scenes");
        }
        EditorSceneManager.SaveScene(scene, scenePath);
        
        // 设置为 Build 场景
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[] {
            new EditorBuildSettingsScene(scenePath, true)
        };

        Debug.Log("✅ Interview scene created! Avatar will load at runtime from Ready Player Me.");
        Debug.Log("📌 Next: File → Build Settings → WebGL → Build");
        
        Selection.activeGameObject = manager;
    }

    [MenuItem("MockInterview/Configure WebGL Settings")]
    public static void ConfigureWebGL()
    {
        // 切换到 WebGL 平台
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
        
        // WebGL 设置
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.template = "APPLICATION:Default";
        PlayerSettings.companyName = "MockInterview";
        PlayerSettings.productName = "Avatar";
        
        // 优化设置
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.WebGL, ManagedStrippingLevel.Low);
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.FullWithoutStacktrace;

        Debug.Log("✅ WebGL settings configured!");
    }

    [MenuItem("MockInterview/Build WebGL")]
    public static void BuildWebGL()
    {
        // 确保 WebGL 平台
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
        }

        // 强制设置模板为默认（避免找不到 PROJECT:Minimal）
        PlayerSettings.WebGL.template = "APPLICATION:Default";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.WebGL, ManagedStrippingLevel.Low);
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.FullWithoutStacktrace;

        string buildPath = System.IO.Path.GetFullPath(
            System.IO.Path.Combine(Application.dataPath, "../../frontend/public/unity"));

        // 确保输出目录存在
        if (!System.IO.Directory.Exists(buildPath))
        {
            System.IO.Directory.CreateDirectory(buildPath);
        }

        string[] scenes = { "Assets/Scenes/InterviewScene.unity" };

        var report = BuildPipeline.BuildPlayer(scenes, buildPath, BuildTarget.WebGL, BuildOptions.None);

        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.Log($"✅ WebGL build succeeded! Output: {buildPath}");
            Debug.Log($"   Total size: {report.summary.totalSize / 1024 / 1024}MB");
            Debug.Log($"   Build time: {report.summary.totalTime.TotalSeconds:F1}s");
        }
        else
        {
            Debug.LogError($"❌ WebGL build failed: {report.summary.result}");
            foreach (var step in report.steps)
            {
                foreach (var msg in step.messages)
                {
                    if (msg.type == UnityEngine.LogType.Error)
                        Debug.LogError($"  {msg.content}");
                }
            }
        }
    }
}
