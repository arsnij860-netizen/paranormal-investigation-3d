#if UNITY_EDITOR
using UnityEditor;
public static class AndroidDefaults
{
    [InitializeOnLoadMethod]
    static void Apply()
    {
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.companyName="Independent Studio";
        PlayerSettings.productName="Паранормальное расследование 3D";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"com.indie.paranormalinvestigation3d");
        PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel23;
    }
}
#endif