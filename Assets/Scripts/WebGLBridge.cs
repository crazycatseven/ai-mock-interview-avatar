using UnityEngine;
using System.Runtime.InteropServices;

/// <summary>
/// WebGL 通信桥 - Unity ↔ React 双向通信
/// 挂载到场景中的任意常驻 GameObject（如 GameManager）
/// </summary>
public class WebGLBridge : MonoBehaviour
{
    [Header("References")]
    public AvatarController avatarController;

    // === Unity → JavaScript ===

    // jslib 中定义的外部函数
    [DllImport("__Internal")]
    private static extern void SendToReact(string eventName, string data);

    /// <summary>
    /// 通知 React 端 Unity 已准备就绪
    /// </summary>
    public void NotifyReady()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        SendToReact("unityReady", "{}");
#else
        Debug.Log("[WebGLBridge] Unity Ready (editor mode, skipping JS call)");
#endif
    }

    /// <summary>
    /// 发送事件到 React
    /// </summary>
    public void SendEvent(string eventName, string jsonData)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        SendToReact(eventName, jsonData);
#else
        Debug.Log($"[WebGLBridge] SendEvent: {eventName} -> {jsonData}");
#endif
    }

    // === JavaScript → Unity ===
    // 这些方法通过 unityInstance.SendMessage() 从 React 调用

    /// <summary>
    /// 开始说话动画（React 调用）
    /// </summary>
    public void OnStartSpeaking(string _)
    {
        if (avatarController != null)
            avatarController.StartSpeaking();
    }

    /// <summary>
    /// 停止说话动画（React 调用）
    /// </summary>
    public void OnStopSpeaking(string _)
    {
        if (avatarController != null)
            avatarController.StopSpeaking();
    }

    /// <summary>
    /// 设置表情（React 调用）
    /// </summary>
    public void OnSetExpression(string expressionName)
    {
        if (avatarController != null)
            avatarController.SetExpression(expressionName);
    }

    /// <summary>
    /// 批量设置 blendshape（React 调用，JSON 格式）
    /// </summary>
    public void OnSetBlendshapes(string json)
    {
        if (avatarController != null)
            avatarController.SetBlendshapes(json);
    }

    void Start()
    {
        // 启动时通知 React
        Invoke(nameof(NotifyReady), 0.5f);
    }
}
