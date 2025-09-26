using UnityEngine;
using TMPro;

public class NewsTicker : MonoBehaviour
{
    [SerializeField] TMP_Text text;
    [SerializeField] float speed = 80f;

    RectTransform _rt;
    float _startX, _endX;

    void Awake() {
        _rt = text.GetComponent<RectTransform>();
    }
    void OnEnable() {
        LayoutRebuild();
    }
    void Update() {
        if (!_rt) return;
        _rt.anchoredPosition += Vector2.left * speed * Time.deltaTime;
        if (_rt.anchoredPosition.x <= _endX)
            _rt.anchoredPosition = new Vector2(_startX, _rt.anchoredPosition.y);
    }
    public void SetLines(string[] lines) {
        if (text) text.text = string.Join("    •    ", lines);
        LayoutRebuild();
    }
    void LayoutRebuild() {
        if (!text) return;
        Canvas.ForceUpdateCanvases();
        var w = text.preferredWidth;
        _startX = GetComponent<RectTransform>().rect.width;
        _endX = -w - 50f;
        _rt.anchoredPosition = new Vector2(_startX, 0);
    }
}
