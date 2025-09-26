using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Threading.Tasks;

public static class ImageLoader
{
    public static async Task<Sprite> LoadSprite(string url)
    {
        if (string.IsNullOrEmpty(url)) return null;
        using var req = UnityWebRequestTexture.GetTexture(url);
        var op = req.SendWebRequest(); while (!op.isDone) await Task.Yield();
        if (req.result != UnityWebRequest.Result.Success) return null;
        var tex = DownloadHandlerTexture.GetContent(req);
        return Sprite.Create(tex, new Rect(0,0,tex.width,tex.height), new Vector2(0.5f,0.5f), 100);
    }
}
