using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class ApiClient
{
    private readonly string baseUrl;
    private string cachedProfilePath;

    private static readonly string[] ProfilePaths =
    {
        "me",
        "profile",
        "profiles/me",
        "player/me",
        "player",
        "account/me",
    };

    public ApiClient(string baseUrl) { this.baseUrl = baseUrl.TrimEnd('/'); }

    [System.Serializable] private class LoginReq { public string username; public string password; public string version; }
    [System.Serializable] private class LoginResp { public string token; }

    private static void AddCommonHeaders(UnityWebRequest req)
    {
        req.SetRequestHeader("Content-Type", "application/json");
        // Send multiple variants—your Go server will likely pick one of these:
        req.SetRequestHeader("X-Client-Version", NetworkSession.ClientVersion);
        req.SetRequestHeader("Client-Version",   NetworkSession.ClientVersion);
        req.SetRequestHeader("X-Game-Version",   NetworkSession.ClientVersion);
        // Helpful UA for logs:
        req.SetRequestHeader("User-Agent", $"WarRumble/{NetworkSession.ClientVersion} (Unity)");
    }

    public async Task<(bool ok, string jwt, PlayerProfile profile, string err)> LoginAsync(string user, string pass)
    {
        var bodyJson = JsonUtility.ToJson(new LoginReq {
            username = user,
            password = pass,
            // Also include in BODY, in case server reads JSON field:
            version  = NetworkSession.ClientVersion
        });

        using var req = new UnityWebRequest($"{baseUrl}/login", "POST");
        req.uploadHandler   = new UploadHandlerRaw(Encoding.UTF8.GetBytes(bodyJson));
        req.downloadHandler = new DownloadHandlerBuffer();
        AddCommonHeaders(req);

        var op = req.SendWebRequest(); while (!op.isDone) await Task.Yield();

        if (req.result != UnityWebRequest.Result.Success)
            return (false, null, null, $"HTTP {(int)req.responseCode}: {req.error} {req.downloadHandler?.text}");

        var payload = req.downloadHandler?.text;
        var resp = JsonUtility.FromJson<LoginResp>(payload);

        PlayerProfile parsedProfile = null;
        if (!string.IsNullOrEmpty(payload) && payload.IndexOf("\"username\"", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            if (!PlayerProfile.TryParse(payload, out parsedProfile, out var parseErr) && !string.IsNullOrEmpty(parseErr))
                Debug.LogWarning($"[Login] Failed to parse profile from response: {parseErr}");
        }
        var token = resp?.token;
        return (!string.IsNullOrEmpty(token), token, parsedProfile, null);
    }

    public async Task<(bool ok, PlayerProfile profile, string err)> GetProfileAsync(string jwt)
    {
        string last404Error = null;
        var attemptedCachedPath = cachedProfilePath;

        if (!string.IsNullOrEmpty(attemptedCachedPath))
        {
            var attempt = await TryFetchProfile(jwt, attemptedCachedPath);
            if (attempt.ok)
                return (true, attempt.profile, null);

            if (attempt.status != 404)
                return (false, null, attempt.err);

            last404Error = attempt.err;
            cachedProfilePath = null;
        }

        foreach (var path in ProfilePaths)
        {
            if (!string.IsNullOrEmpty(attemptedCachedPath) && path == attemptedCachedPath)
                continue;

            var attempt = await TryFetchProfile(jwt, path);
            if (attempt.ok)
            {
                cachedProfilePath = path;
                return (true, attempt.profile, null);
            }

            if (attempt.status == 404)
            {
                last404Error = attempt.err;
                continue;
            }

            return (false, null, attempt.err);
        }

        return (false, null, string.IsNullOrEmpty(last404Error) ? "Profile endpoint not found" : last404Error);
    }

    private async Task<(bool ok, PlayerProfile profile, string err, long status)> TryFetchProfile(string jwt, string path)
    {
        var url = string.IsNullOrEmpty(path) ? baseUrl : $"{baseUrl}/{path.TrimStart('/')}";
        using var req = UnityWebRequest.Get(url);
        AddCommonHeaders(req);
                if (!string.IsNullOrEmpty(jwt))
            req.SetRequestHeader("Authorization", $"Bearer {jwt}");

        var op = req.SendWebRequest(); while (!op.isDone) await Task.Yield();

        var body = req.downloadHandler?.text;

        if (req.result != UnityWebRequest.Result.Success)
            return (false, null, $"HTTP {(int)req.responseCode}: {req.error} {body}", req.responseCode);

        if (!PlayerProfile.TryParse(body, out var profile, out var parseErr))
            return (false, null, string.IsNullOrEmpty(parseErr) ? "Bad profile payload" : parseErr, req.responseCode);

        return (true, profile, null, req.responseCode);
    }
}
