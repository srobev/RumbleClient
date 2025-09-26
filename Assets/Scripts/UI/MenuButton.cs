using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class MenuButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text label;
    [SerializeField] private GameObject badge;
    [SerializeField] private TMP_Text badgeText;

    void Reset()
    {
        if (!button) button = GetComponent<Button>();
        if (!icon) icon = GetComponentInChildren<Image>(true);
        if (!label) label = GetComponentInChildren<TMP_Text>(true);
    }

    public void Setup(Sprite s, string text, string badgeStr = null)
    {
        SetIcon(s);
        if (label) label.text = text;
        if (badge) badge.SetActive(!string.IsNullOrEmpty(badgeStr));
        if (badgeText) badgeText.text = badgeStr ?? "";
    }

    public void OnClick(Action cb)
    {
        if (!button) button = GetComponent<Button>();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => cb?.Invoke());
    }

    public void SetIcon(Sprite s)
    {
        if (!icon) return;
        icon.sprite = s;
        icon.enabled = s != null;
        icon.preserveAspect = true;
    }

    // >>> This is the method ApplyTheme.cs calls
    public void ApplyTheme(UiTheme theme)
    {
        if (!theme) return;

        var bg = GetComponent<Image>();
        if (bg)
        {
            if (theme.buttonBg) { bg.sprite = theme.buttonBg; bg.type = Image.Type.Sliced; }
            bg.color = theme.panel;
        }

        if (label)
        {
            label.color = theme.textPrimary;
            if (theme.headingFont) label.font = theme.headingFont;
        }
    }
    public void ApplyThemeFromSpec(HomeSpec spec)
{
    var bg = GetComponent<Image>();
    if (bg)
    {
        if (spec.buttonBg) { bg.sprite = spec.buttonBg; bg.type = Image.Type.Sliced; }
        bg.color = spec.panel;
    }
    if (label)
    {
        label.color = spec.textPrimary;
        if (spec.headingFont) label.font = spec.headingFont;
    }
}
}

