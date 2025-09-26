using UnityEngine;
using UnityEngine.UI;
using TMPro;

[ExecuteAlways]

public class ApplyTheme : MonoBehaviour
{
    [SerializeField] private UiTheme theme;

    [Header("Refs")]
    [SerializeField] private Image screenBg;
    [SerializeField] private Image topBarBg;
    [SerializeField] private Image bannerBg;
    [SerializeField] private TMP_Text playerName;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text newsText;
    [SerializeField] private MenuButton[] menuButtons;

    void Awake()
    {
        if (!theme) return;

        if (screenBg) screenBg.color = theme.background;
        if (topBarBg) { topBarBg.color = theme.panel; if (theme.topBarBg) topBarBg.sprite = theme.topBarBg; }
        if (bannerBg) { bannerBg.color = theme.panel; if (theme.bannerBg) bannerBg.sprite = theme.bannerBg; }

        // text colors/fonts
        foreach (var t in GetComponentsInChildren<TMP_Text>(true))
        {
            if (t == playerName || t == goldText)
            {
                t.color = theme.textPrimary;
                if (theme.headingFont) t.font = theme.headingFont;
            }
            else
            {
                t.color = theme.textSecondary;
                if (theme.bodyFont) t.font = theme.bodyFont;
            }
        }

        // style buttons
        if (menuButtons != null)
            foreach (var mb in menuButtons)
                if (mb) mb.ApplyTheme(theme);
    }
}
