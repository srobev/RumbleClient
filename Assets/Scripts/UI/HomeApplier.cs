using UnityEngine;
using UnityEngine.UI;
using TMPro;

[ExecuteAlways]
public class HomeApplier : MonoBehaviour
{
    [SerializeField] private HomeSpec spec;

    [Header("Scene Refs")]
    [SerializeField] private Image screenBg;
    [SerializeField] private RectTransform topBar;
    [SerializeField] private Image topBarBg;
    [SerializeField] private Image avatar;
    [SerializeField] private TMP_Text playerName;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private Image banner;
    [SerializeField] private RectTransform menuArea;
    [SerializeField] private VerticalLayoutGroup menuLayout;
    [SerializeField] private MenuButton[] menuButtonsInScene; // existing 5 buttons in order
    [SerializeField] private TMP_Text newsText;

    void OnEnable()  { ApplyIfNeeded(); }
    void OnValidate(){ ApplyIfNeeded(); }

    void ApplyIfNeeded()
    {
        if (!spec) return;

        // Theme
        if (screenBg) screenBg.color = spec.background;
        if (topBarBg) { topBarBg.color = spec.panel; if (spec.topBarBg) topBarBg.sprite = spec.topBarBg; }
        if (banner)   { banner.color = spec.panel; if (spec.bannerSprite) { banner.sprite = spec.bannerSprite; banner.type = Image.Type.Sliced; } }

        // Text styles
        foreach (var t in GetComponentsInChildren<TMP_Text>(true))
        {
            bool primary = (t == playerName || t == goldText);
            t.color = primary ? spec.textPrimary : spec.textSecondary;
            if (primary && spec.headingFont) t.font = spec.headingFont;
            if (!primary && spec.bodyFont)   t.font = spec.bodyFont;
        }

        // Layout (anchors in percentages)
        if (topBar) {
            topBar.anchorMin = new Vector2(0f, spec.topBarMinY);
            topBar.anchorMax = new Vector2(1f, spec.topBarMaxY);
            topBar.offsetMin = topBar.offsetMax = Vector2.zero;
        }
        if (banner) {
            var rt = banner.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.05f, spec.bannerMinY);
            rt.anchorMax = new Vector2(0.95f, spec.bannerMaxY);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
        if (menuLayout) {
            menuLayout.spacing = spec.menuSpacing;
            var pad = menuLayout.padding;
            pad.left = pad.right = Mathf.RoundToInt(spec.menuSidePadding);
            menuLayout.padding = pad;
        }

        // Buttons: apply labels/icons/badges and bg
        if (menuButtonsInScene != null && spec.menu != null)
        {
            int count = Mathf.Min(menuButtonsInScene.Length, spec.menu.Length);
            for (int i = 0; i < count; i++)
            {
                var mb = menuButtonsInScene[i];
                var s = spec.menu[i];
                if (!mb) continue;
                mb.Setup(s.icon, s.label, string.IsNullOrEmpty(s.badge) ? null : s.badge);
                mb.ApplyThemeFromSpec(spec);
                // Wire route for Play mode
                #if UNITY_EDITOR
                if (!Application.isPlaying) continue;
                #endif
                string sceneToLoad = s.routeScene;
                mb.OnClick(() => { if (!string.IsNullOrEmpty(sceneToLoad)) SceneLoader.Load(sceneToLoad); });
            }
        }

        // News
        if (newsText && spec.newsLines != null && spec.newsLines.Length > 0)
            newsText.text = string.Join("    •    ", spec.newsLines);
    }
}
