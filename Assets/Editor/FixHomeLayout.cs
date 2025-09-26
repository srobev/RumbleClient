#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public static class FixHomeLayout
{
    [MenuItem("Tools/WarRumble/Fix Home Layout")]
    public static void Run()
    {
        var home = GameObject.Find("Home");
        if (!home)
        {
            EditorUtility.DisplayDialog("Fix Home Layout", "Could not find 'Home' GameObject in the scene.", "OK");
            return;
        }

        var rt = home.GetComponent<RectTransform>();
        if (!rt) rt = home.AddComponent<RectTransform>();

        Undo.RecordObject(rt, "Fix Home RectTransform");
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;

        EditorUtility.DisplayDialog("Fix Home Layout", "Home RectTransform fixed. Press Play with 'Use Mock Data' enabled.", "OK");
    }
}
#endif
