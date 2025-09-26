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
public class PlayerProfile {
    public string username;
    public int gold;
    public string avatarUrl;
}
