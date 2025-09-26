using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoginController : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private Button loginButton;
    [SerializeField] private TMP_Text errorText;

    void Awake()
    {
        // Auto-wire if not set in Inspector
        if (!usernameInput) usernameInput = GetComponentInChildren<TMP_InputField>(true);
        if (!passwordInput)
        {
            var inputs = GetComponentsInChildren<TMP_InputField>(true);
            if (inputs.Length > 1) passwordInput = inputs[1];
        }
        if (!loginButton) loginButton = GetComponentInChildren<Button>(true);
        if (!errorText)
        {
            foreach (var t in GetComponentsInChildren<TMP_Text>(true))
                if (t.name.ToLower().Contains("error")) { errorText = t; break; }
        }

        // Hide error by default
        if (errorText) { errorText.text = ""; errorText.gameObject.SetActive(false); }

        // Ensure placeholders (nice UX, optional)
        if (usernameInput && usernameInput.placeholder == null)
            usernameInput.placeholder = CreatePlaceholder(usernameInput, "Username");
        if (passwordInput && passwordInput.placeholder == null)
            passwordInput.placeholder = CreatePlaceholder(passwordInput, "Password");
    }

    void Start()
    {
        if (!loginButton) { Debug.LogError("LoginController: loginButton not assigned"); return; }

        loginButton.onClick.RemoveAllListeners();
        loginButton.onClick.AddListener(async () =>
        {
            ShowError(null);

            var s = NetworkSession.I;
            if (s == null)
            {
                ShowError("Session not initialized. Add EnsureNetworkSession to this scene.");
                return;
            }

            if (!usernameInput || !passwordInput)
            {
                ShowError("Username/Password inputs not bound.");
                return;
            }

            var (ok, jwt, profile, err) = await s.Api.LoginAsync(usernameInput.text, passwordInput.text);
            if (!ok || string.IsNullOrEmpty(jwt))
            {
                ShowError(string.IsNullOrEmpty(err) ? "Login failed" : err);
                return;
            }

            s.SetJwt(jwt);
            if (profile != null)
                s.SetProfile(profile);
            Debug.Log("[Login] Success. Loading Home...");
            SceneLoader.Load("Home");
        });
    }

    private void ShowError(string msg)
    {
        if (!errorText) return;
        if (string.IsNullOrEmpty(msg)) { errorText.text = ""; errorText.gameObject.SetActive(false); }
        else { errorText.text = msg; errorText.gameObject.SetActive(true); }
    }

    private Graphic CreatePlaceholder(TMP_InputField input, string text)
    {
        var go = new GameObject("Placeholder", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(input.transform, false);
        var ph = go.GetComponent<TextMeshProUGUI>();
        ph.text = text;
        ph.fontSize = 32;
        ph.color = new Color(1,1,1,0.45f);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return ph;
    }
}
