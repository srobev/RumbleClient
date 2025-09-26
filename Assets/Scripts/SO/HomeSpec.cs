using UnityEngine;
using TMPro;

[CreateAssetMenu(fileName="HomeSpec", menuName="WarRumble/Home Spec")]
public class HomeSpec : ScriptableObject
{
    [Header("Theme")]
    public Color background = new Color(0.08f,0.09f,0.12f);
    public Color panel = new Color(0.13f,0.15f,0.20f);
    public Color textPrimary = Color.white;
    public Color textSecondary = new Color(1,1,1,0.7f);
    public TMP_FontAsset headingFont;
    public TMP_FontAsset bodyFont;
    public Sprite topBarBg;
    public Sprite bannerSprite;
    public Sprite buttonBg;

    [Header("Layout")]
    [Range(0,1)] public float topBarMinY = 0.90f;
    [Range(0,1)] public float topBarMaxY = 1.00f;
    [Range(0,1)] public float bannerMinY = 0.70f;
    [Range(0,1)] public float bannerMaxY = 0.88f;
    public float menuSpacing = 16f;
    public float menuSidePadding = 24f;

    [Header("Buttons")]
    public MenuItemSpec[] menu;
    [Header("News")]
    [TextArea] public string[] newsLines;
}

[System.Serializable]
public class MenuItemSpec
{
    public string id;                 // "play", "armies", "decks", ...
    public string label;
    public Sprite icon;
    public string routeScene;         // scene to load (e.g., "Matchmaking")
    public string badge;              // optional badge text
}
