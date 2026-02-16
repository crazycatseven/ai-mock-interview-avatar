using UnityEngine;

/// <summary>
/// Dynamically adjusts camera FOV/position based on screen aspect ratio.
/// Portrait mode: pull camera back + widen FOV to show half-body.
/// Landscape mode: tighter framing.
/// </summary>
public class CameraAutoFit : MonoBehaviour
{
    [Header("Portrait (phone)")]
    public float portraitFOV = 25f;
    public Vector3 portraitPos = new Vector3(0f, 1.35f, 2.8f);

    [Header("Landscape (desktop)")]
    public float landscapeFOV = 20f;
    public Vector3 landscapePos = new Vector3(0f, 1.35f, 2.2f);

    private Camera cam;
    private float lastAspect;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null) cam = Camera.main;
        lastAspect = -1;
        UpdateCamera();
    }

    void Update()
    {
        float aspect = (float)Screen.width / Screen.height;
        if (Mathf.Abs(aspect - lastAspect) > 0.01f)
        {
            lastAspect = aspect;
            UpdateCamera();
        }
    }

    void UpdateCamera()
    {
        float aspect = (float)Screen.width / Screen.height;
        float t = Mathf.InverseLerp(0.5f, 1.6f, aspect); // 0.5 = tall portrait, 1.6 = wide landscape
        t = Mathf.Clamp01(t);

        cam.fieldOfView = Mathf.Lerp(portraitFOV, landscapeFOV, t);
        cam.transform.position = Vector3.Lerp(portraitPos, landscapePos, t);
    }
}
