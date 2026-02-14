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
    [Tooltip("说话时嘴巴张开的目标权重")]
    [Range(0f, 100f)]
    public float mouthOpenWeight = 60f;

    [Tooltip("口型变化速度")]
    public float lipSyncSpeed = 12f;

    // 52 ARKit blendshape 名称映射（常用的）
    private static readonly string[] LipSyncShapes = {
        "jawOpen", "mouthClose", "mouthFunnel", "mouthPucker",
        "mouthLeft", "mouthRight", "mouthSmileLeft", "mouthSmileRight",
        "mouthFrownLeft", "mouthFrownRight", "mouthUpperUpLeft",
        "mouthUpperUpRight", "mouthLowerDownLeft", "mouthLowerDownRight"
    };

    private bool _isSpeaking = false;
    private float _currentMouthOpen = 0f;
    private float _targetMouthOpen = 0f;
    private float _speakTimer = 0f;

    void Update()
    {
        if (faceMesh == null) return;

        if (_isSpeaking)
        {
            // 模拟口型变化：用 sin 波 + 随机扰动
            _speakTimer += Time.deltaTime * lipSyncSpeed;
            _targetMouthOpen = (Mathf.Sin(_speakTimer) * 0.5f + 0.5f) * mouthOpenWeight
                             + Random.Range(-5f, 5f);
            _targetMouthOpen = Mathf.Clamp(_targetMouthOpen, 0f, 100f);
        }
        else
        {
            _targetMouthOpen = 0f;
        }

        // 平滑过渡
        _currentMouthOpen = Mathf.Lerp(_currentMouthOpen, _targetMouthOpen, Time.deltaTime * lipSyncSpeed);

        // 应用到 blendshape
        SetBlendshapeByName("jawOpen", _currentMouthOpen);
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
