using System;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;



public class NetworkSession : MonoBehaviour
{
    public const string ClientVersion = "0.0.9b";
    public static NetworkSession I { get; private set; }

    [Header("Endpoints")]
    [SerializeField] private string apiBase = "http://34.173.240.153:8080/api";
    [SerializeField] private string wsUrl = "ws://34.173.240.153:8080/ws";

    public string Jwt { get; private set; }
    public PlayerProfile Profile { get; private set; }
    public WsClient Ws { get; private set; }
    public ApiClient Api { get; private set; }

    void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
        Api = new ApiClient(apiBase);
        Ws = new WsClient();
    }

    public void SetJwt(string jwt) => Jwt = jwt;
    public void SetProfile(PlayerProfile p) => Profile = p;

    public async void ConnectWsIfNeeded()
    {
        if (!string.IsNullOrEmpty(Jwt) && !Ws.IsConnected)
            await Ws.ConnectAsync(wsUrl, Jwt);
    }
}

[System.Serializable]
public class PlayerProfile
{
    public string username;
    public int gold;
    public string avatarUrl;
        public static bool TryParse(string json, out PlayerProfile profile, out string error)
    {
        profile = null;
        error = null;

        if (string.IsNullOrEmpty(json))
        {
            error = "Empty profile payload";
            return false;
        }

        try
        {
            profile = JsonUtility.FromJson<PlayerProfile>(json) ?? new PlayerProfile();
        }
        catch (Exception ex)
        {
            error = $"Profile JSON parse error: {ex.Message}";
            return false;
        }

        // Fallback parsing for servers that use alternative field names or envelope their payload.
        profile.username = Coalesce(profile.username, ExtractString(json, "username", "displayName", "name", "playerName", "accountName", "id", "accountId", "playerId"));
        profile.avatarUrl = Coalesce(profile.avatarUrl, ExtractString(json, "avatarUrl", "avatar", "avatarURL", "portrait", "imageUrl", "icon"));

        if (TryExtractInt(json, out var parsedGold, "gold", "coins", "softCurrency", "balance"))
            profile.gold = parsedGold;

        if (string.IsNullOrEmpty(profile.username))
        {
            error = "Profile payload missing username";
            return false;
        }

        return true;
    }

    private static string Coalesce(params string[] values)
    {
        if (values == null) return null;
        foreach (var v in values)
        {
            if (string.IsNullOrEmpty(v))
                continue;

            var trimmed = v.Trim();
            if (!string.IsNullOrEmpty(trimmed))
                return trimmed;
        }
        return null;
    }

    private static string ExtractString(string json, params string[] keys)
    {
        if (keys == null) return null;

        foreach (var key in keys)
        {
            if (string.IsNullOrEmpty(key))
                continue;

            var match = Regex.Match(json, $"\"{Regex.Escape(key)}\"\\s*:\\s*\"((?:\\\\\"|[^\"])*)\"", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline);
            if (match.Success)
            {
                var raw = Regex.Unescape(match.Groups[1].Value);
                return string.IsNullOrEmpty(raw) ? null : raw.Trim();
            }
        }

        return null;
    }

    private static bool TryExtractInt(string json, out int value, params string[] keys)
    {
        value = 0;
        if (keys == null)
            return false;

        foreach (var key in keys)
        {
            if (string.IsNullOrEmpty(key))
                continue;

            var match = Regex.Match(json,
                $"\"{Regex.Escape(key)}\"\\s*:\\s*(?:\"(?<str>-?\\d+(?:\\.\\d+)?)\"|(?<num>-?\\d+(?:\\.\\d+)?))",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline);

            if (!match.Success)
                continue;

            var raw = match.Groups["str"].Success ? match.Groups["str"].Value : match.Groups["num"].Value;

            if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                return true;

            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var dbl))
            {
                value = (int)Math.Round(dbl, MidpointRounding.AwayFromZero);
                return true;
            }
        }

        return false;
    }
}
