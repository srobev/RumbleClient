using System;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

public class WsClient
{
    private ClientWebSocket _ws;
    public bool IsConnected => _ws != null && _ws.State == WebSocketState.Open;

public async Task ConnectAsync(string url, string jwt) {
    _ws = new ClientWebSocket();
    _ws.Options.SetRequestHeader("Authorization", $"Bearer {jwt}");
    _ws.Options.SetRequestHeader("X-Client-Version", NetworkSession.ClientVersion);
    _ws.Options.SetRequestHeader("Client-Version",   NetworkSession.ClientVersion);

    // Ensure version also appears in URL where many Go servers read it
    var uri = new Uri($"{url}{(url.Contains("?") ? "&" : "?")}version={NetworkSession.ClientVersion}");
    await _ws.ConnectAsync(uri, CancellationToken.None);
    _ = ReceiveLoop();
}

    public async Task SendAsync(string json) {
        if (!IsConnected) return;
        var buf = Encoding.UTF8.GetBytes(json);
        await _ws.SendAsync(new ArraySegment<byte>(buf), WebSocketMessageType.Text, true, CancellationToken.None);
    }

    private async Task ReceiveLoop() {
        var buf = new byte[8192];
        while (IsConnected) {
            var res = await _ws.ReceiveAsync(new ArraySegment<byte>(buf), CancellationToken.None);
            if (res.MessageType == WebSocketMessageType.Close) break;
            var msg = Encoding.UTF8.GetString(buf, 0, res.Count);
            OnMessage?.Invoke(msg);
        }
    }

    public event Action<string> OnMessage;
}
