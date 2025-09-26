using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class ApiClient
{
    private readonly string baseUrl;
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

    public async Task<(bool ok, string jwt, string err)> LoginAsync(string user, string pass)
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
            return (false, null, $"HTTP {(int)req.responseCode}: {req.error} {req.downloadHandler?.text}");

        var resp = JsonUtility.FromJson<LoginResp>(req.downloadHandler.text);
        return (!string.IsNullOrEmpty(resp?.token), resp?.token, null);
    }

    public async Task<(bool ok, PlayerProfile profile, string err)> GetProfileAsync(string jwt)
    {
        using var req = UnityWebRequest.Get($"{baseUrl}/me");
        AddCommonHeaders(req);
        req.SetRequestHeader("Authorization", $"Bearer {jwt}");

        var op = req.SendWebRequest(); while (!op.isDone) await Task.Yield();

        if (req.result != UnityWebRequest.Result.Success)
            return (false, null, $"HTTP {(int)req.responseCode}: {req.error} {req.downloadHandler?.text}");

        var p = JsonUtility.FromJson<PlayerProfile>(req.downloadHandler.text);
        return (p != null, p, p == null ? "Bad profile payload" : null);
    }
}
