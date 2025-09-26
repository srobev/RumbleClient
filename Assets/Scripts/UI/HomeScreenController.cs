using UnityEngine;
using UnityEngine.UI;
using TMPro;

[ExecuteAlways]  // 👈 runs in Editor too


public class HomeScreenController : MonoBehaviour
{
    [Header("Theme")]
    [SerializeField] private UiTheme theme;            // <-- add this
    [SerializeField] private NewsTicker ticker;        // optional, if you use the ticker script
    [SerializeField] private GoldCounterAnimator goldAnim; // optional, if you use the gold animator

    [Header("TopBar")]
    [SerializeField] private Image avatar;
    [SerializeField] private TMP_Text playerName;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private Button settingsBtn;

    [Header("Banner/News")]
    [SerializeField] private Image heroBanner;
    [SerializeField] private TMP_Text newsText;

    [Header("Menu Buttons")]
    [SerializeField] private MenuButton playBtn;
    [SerializeField] private MenuButton armiesBtn;
    [SerializeField] private MenuButton decksBtn;
    [SerializeField] private MenuButton shopBtn;
    [SerializeField] private MenuButton replaysBtn;

    [Header("Editor Mocking")]
    [SerializeField] private bool useMockDataInEditor = true;
    [SerializeField] private HomeMockData mockData;

    void OnEnable()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying && useMockDataInEditor && mockData)
            Apply(mockData.profile, mockData.news);
#endif
    }

    void OnValidate() // fires when you tweak values in Inspector
    {
#if UNITY_EDITOR
        if (!Application.isPlaying && useMockDataInEditor && mockData)
            Apply(mockData.profile, mockData.news);
#endif
    }
    // ... your Awake/Start/OnWsMessage as before ...

    private void Apply(PlayerProfile p, string[] newsLines)
    {
        if (playerName) playerName.text = p.username;

        if (goldAnim) goldAnim.Set(p.gold);
        else if (goldText) goldText.text = p.gold.ToString();

        // Theme-driven buttons/icons (requires 'theme' to be assigned in the Inspector)
        if (theme)
        {
            playBtn?.Setup(theme.buttonIconPlay, "Play");
            armiesBtn?.Setup(theme.buttonIconArmies, "Armies");
            decksBtn?.Setup(theme.buttonIconDecks, "Decks");
            shopBtn?.Setup(theme.buttonIconShop, "Shop");
            replaysBtn?.Setup(theme.buttonIconReplays, "Replays");

            if (heroBanner && theme.bannerBg) { heroBanner.sprite = theme.bannerBg; heroBanner.type = Image.Type.Sliced; }
        }

        if (newsLines != null)
        {
            if (ticker) ticker.SetLines(newsLines);
            else if (newsText) newsText.text = string.Join("  •  ", newsLines);
        }

        _ = LoadImages(p); // avatar async
    }

    private async System.Threading.Tasks.Task LoadImages(PlayerProfile p)
    {
        if (avatar && !string.IsNullOrEmpty(p.avatarUrl))
        {
            var s = await ImageLoader.LoadSprite(p.avatarUrl);
            if (s) avatar.sprite = s;
        }
    }
}
