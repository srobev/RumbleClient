using UnityEngine;
using TMPro;

[CreateAssetMenu(fileName="UiTheme", menuName="WarRumble/UI Theme")]
public class UiTheme : ScriptableObject
{
    [Header("Colors")]
    public Color background = new Color(0.08f, 0.09f, 0.12f);     // #151822
    public Color panel      = new Color(0.13f, 0.15f, 0.2f);       // #222734
    public Color accent     = new Color(0.95f, 0.76f, 0.2f);       // gold
    public Color textPrimary   = Color.white;
    public Color textSecondary = new Color(1,1,1,0.7f);

    [Header("Typography")]
    public TMP_FontAsset headingFont;
    public TMP_FontAsset bodyFont;

    [Header("Sprites")]
    public Sprite topBarBg;
    public Sprite bannerBg;
    public Sprite buttonBg;     // rounded rect
    public Sprite buttonIconPlay;
    public Sprite buttonIconArmies;
    public Sprite buttonIconDecks;
    public Sprite buttonIconShop;
    public Sprite buttonIconReplays;
}
