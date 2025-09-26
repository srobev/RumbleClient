#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class HomeWizard : EditorWindow
{
    HomeApplier applier;
    HomeSpec spec;

    [MenuItem("Tools/WarRumble/Home Wizard")]
    public static void Open() => GetWindow<HomeWizard>("Home Wizard");

    void OnGUI()
    {
        applier = (HomeApplier)EditorGUILayout.ObjectField("Applier", applier, typeof(HomeApplier), true);
        spec    = (HomeSpec)EditorGUILayout.ObjectField("Spec", spec, typeof(HomeSpec), false);

        EditorGUILayout.Space();
        if (applier && applier.enabled && GUILayout.Button("Apply Spec → Scene"))
        {
            var so = new SerializedObject(applier); so.Update(); applier.SendMessage("OnValidate"); so.ApplyModifiedProperties();
            EditorGUIUtility.PingObject(applier.gameObject);
        }

        if (applier && spec && GUILayout.Button("Capture Scene → Spec (layout only)"))
        {
            Undo.RecordObject(spec, "Capture Layout");
            var tb = GetRT(applier, "topBar");
            var bn = applier.GetType().GetField("banner", System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)?.GetValue(applier) as Image;
            if (tb) { spec.topBarMinY = tb.anchorMin.y; spec.topBarMaxY = tb.anchorMax.y; }
            if (bn) {
                var rt = bn.GetComponent<RectTransform>();
                spec.bannerMinY = rt.anchorMin.y; spec.bannerMaxY = rt.anchorMax.y;
            }
            EditorUtility.SetDirty(spec);
        }

        EditorGUILayout.Space(10);
        EditorGUILayout.HelpBox("Fill HomeSpec with your exact Ebiten colors, fonts, banner and button order.\nUse Apply to push into the scene instantly (Editor & Play).", MessageType.Info);
    }

    RectTransform GetRT(HomeApplier a, string field)
    {
        var fi = typeof(HomeApplier).GetField(field, System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public);
        return fi?.GetValue(a) as RectTransform;
    }
}
#endif
