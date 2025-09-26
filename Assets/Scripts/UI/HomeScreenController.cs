using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;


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


    private Action<string> _wsHandler;

    async void Start()
    {
        if (!Application.isPlaying)
            return;

        var session = NetworkSession.I;
        if (session == null)
        {
            Debug.LogError("NetworkSession singleton missing");
            return;
        }

        if (session.Profile != null)
            Apply(session.Profile, null);

        if (!string.IsNullOrEmpty(session.Jwt) && session.Profile == null)
        {
            try
            {
                var (ok, profile, err) = await session.Api.GetProfileAsync(session.Jwt);
                if (ok && profile != null)
                {
                    session.SetProfile(profile);
                    Apply(profile, null);
                }
                else
                {
                    if (!string.IsNullOrEmpty(err) && err.Contains("404"))
                    {
                        Debug.LogWarning("Profile not found for current session (HTTP 404)");
                    }
                    else
                    {
                        Debug.LogError($"Failed to load profile: {err}");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Exception fetching profile: {ex.Message}");
            }
        }

        if (!string.IsNullOrEmpty(session.Jwt) && session.Profile != null)
        {
            session.ConnectWsIfNeeded();
            if (session.Ws != null && _wsHandler == null)
            {
                _wsHandler = OnWsMessage;
                session.Ws.OnMessage += _wsHandler;
            }
        }
    }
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
    private void OnDisable()
    {
        if (!Application.isPlaying)
            return;

        if (_wsHandler != null)
        {
            var session = NetworkSession.I;
            if (session != null && session.Ws != null)
                session.Ws.OnMessage -= _wsHandler;
            _wsHandler = null;
        }
    }

    private void OnWsMessage(string msg)
    {
        if (string.IsNullOrEmpty(msg))
            return;

        if (!PlayerProfile.TryParse(msg, out var profile, out var err))
        {
            var details = string.IsNullOrEmpty(err) ? "Unrecognized profile payload" : err;
            Debug.LogWarning($"Failed to process WS message: {details}");
            return;
        }

        var session = NetworkSession.I;
        session?.SetProfile(profile);
        Apply(profile, null);
    }


    private void Apply(PlayerProfile p, string[] newsLines)
    {
        if (p == null)
        {
            Debug.LogWarning("Attempted to apply null profile to home screen");
            return;
        }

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
