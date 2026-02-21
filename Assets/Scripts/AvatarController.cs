using UnityEngine;

/// <summary>
/// 虚拟人主控制器 - 管理 blendshape 和动画状态
/// 挂载到含有 SkinnedMeshRenderer 的虚拟人 GameObject 上
/// </summary>
public class AvatarController : MonoBehaviour
{
    [Header("References")]
    [Tooltip("虚拟人面部的 SkinnedMeshRenderer（含 ARKit blendshapes）")]
    public SkinnedMeshRenderer faceMesh;

    [Header("Lip Sync")]
    [Tooltip("说话时嘴巴张开的最大权重（0-100，建议20-35）")]
    [Range(0f, 50f)]
    public float mouthOpenWeight = 25f;

    [Tooltip("口型变化速度")]
    public float lipSyncSpeed = 8f;

    [Tooltip("口型平滑速度（越大越跟手）")]
    public float smoothSpeed = 10f;

    private bool _isSpeaking = false;
    private float _currentJawOpen = 0f;
    private float _currentMouthStretch = 0f;
    private float _speakTimer = 0f;
    private float _breathTimer = 0f;

    void Update()
    {
        if (faceMesh == null) return;

        float targetJaw = 0f;
        float targetStretch = 0f;
        float targetFunnel = 0f;

        if (_isSpeaking)
        {
            _speakTimer += Time.deltaTime * lipSyncSpeed;

            // 多层 sin 波模拟自然口型，避免机械感
            float wave1 = Mathf.Sin(_speakTimer * 1.0f) * 0.5f + 0.5f;
            float wave2 = Mathf.Sin(_speakTimer * 2.3f) * 0.3f;
            float wave3 = Mathf.Sin(_speakTimer * 0.7f) * 0.2f;

            targetJaw = (wave1 + wave2) * mouthOpenWeight;
            targetStretch = wave3 * mouthOpenWeight * 0.3f;
            targetFunnel = Mathf.Abs(wave2) * mouthOpenWeight * 0.2f;
        }
        else
        {
            // 闭嘴时微微呼吸
            _breathTimer += Time.deltaTime;
            targetJaw = Mathf.Sin(_breathTimer * 0.8f) * 1.5f;
        }

        // Clamp 所有值到安全范围
        targetJaw = Mathf.Clamp(targetJaw, 0f, 35f);
        targetStretch = Mathf.Clamp(targetStretch, -10f, 10f);
        targetFunnel = Mathf.Clamp(targetFunnel, 0f, 15f);

        // 平滑过渡
        _currentJawOpen = Mathf.Lerp(_currentJawOpen, targetJaw, Time.deltaTime * smoothSpeed);
        _currentMouthStretch = Mathf.Lerp(_currentMouthStretch, targetStretch, Time.deltaTime * smoothSpeed);

        // 应用到 blendshape
        SetBlendshapeByName("jawOpen", _currentJawOpen);
        SetBlendshapeByName("mouthStretchLeft", Mathf.Max(0, _currentMouthStretch));
        SetBlendshapeByName("mouthStretchRight", Mathf.Max(0, _currentMouthStretch));
        SetBlendshapeByName("mouthFunnel", Mathf.Lerp(GetCurrentBlendshape("mouthFunnel"), targetFunnel, Time.deltaTime * smoothSpeed));
    }

    private float GetCurrentBlendshape(string name)
    {
        if (faceMesh == null || faceMesh.sharedMesh == null) return 0f;
        int index = faceMesh.sharedMesh.GetBlendShapeIndex(name);
        return index >= 0 ? faceMesh.GetBlendShapeWeight(index) : 0f;
    }

    /// <summary>
    /// 设置指定 blendshape 的权重（0-100）
    /// </summary>
    public void SetBlendshapeByName(string shapeName, float weight)
    {
        if (faceMesh == null || faceMesh.sharedMesh == null) return;

        int index = faceMesh.sharedMesh.GetBlendShapeIndex(shapeName);
        if (index >= 0)
        {
            faceMesh.SetBlendShapeWeight(index, weight);
        }
    }

    /// <summary>
    /// 批量设置 blendshape（从 JSON 解析后调用）
    /// </summary>
    public void SetBlendshapes(string json)
    {
        // JSON 格式: {"jawOpen": 50, "mouthSmileLeft": 30, ...}
        var dict = JsonUtility.FromJson<BlendshapeData>(json);
        // 简化实现，实际项目用 Newtonsoft.Json 或自定义解析
    }

    /// <summary>
    /// 开始说话（从 JS bridge 调用）
    /// </summary>
    public void StartSpeaking()
    {
        _isSpeaking = true;
        _speakTimer = 0f;
    }

    /// <summary>
    /// 停止说话（从 JS bridge 调用）
    /// </summary>
    public void StopSpeaking()
    {
        _isSpeaking = false;
    }

    /// <summary>
    /// 设置表情（从 JS bridge 调用）
    /// </summary>
    public void SetExpression(string expressionName)
    {
        // 预设表情
        switch (expressionName)
        {
            case "smile":
                SetBlendshapeByName("mouthSmileLeft", 60f);
                SetBlendshapeByName("mouthSmileRight", 60f);
                break;
            case "neutral":
                ResetAllBlendshapes();
                break;
            case "thinking":
                SetBlendshapeByName("browInnerUp", 40f);
                SetBlendshapeByName("mouthPucker", 20f);
                break;
        }
    }

    /// <summary>
    /// 重置所有 blendshape
    /// </summary>
    public void ResetAllBlendshapes()
    {
        if (faceMesh == null || faceMesh.sharedMesh == null) return;

        for (int i = 0; i < faceMesh.sharedMesh.blendShapeCount; i++)
        {
            faceMesh.SetBlendShapeWeight(i, 0f);
        }
    }

    [System.Serializable]
    private class BlendshapeData
    {
        // 根据实际需要扩展
    }
}
