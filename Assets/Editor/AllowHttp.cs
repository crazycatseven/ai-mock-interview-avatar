using UnityEngine;
using UnityEditor;

public class AllowHttp : Editor
{
    [MenuItem("MockInterview/Allow HTTP Connections")]
    public static void Allow()
    {
        // Allow downloads over HTTP (insecure) - needed for non-localhost access
        PlayerSettings.insecureHttpOption = InsecureHttpOption.AlwaysAllowed;
        Debug.Log("✅ Insecure HTTP connections allowed");
    }
}
