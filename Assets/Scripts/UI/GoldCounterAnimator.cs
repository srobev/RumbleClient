using UnityEngine;
using TMPro;

public class GoldCounterAnimator : MonoBehaviour
{
    [SerializeField] private TMP_Text target;
    [SerializeField] private float speed = 300f; // units per second

    int _displayed, _target;
    public void Set(int value) { _target = value; if (_displayed == 0) _displayed = value; }

    void Update()
    {
        if (!target) return;
        if (_displayed == _target) return;
        float step = speed * Time.deltaTime * Mathf.Sign(_target - _displayed);
        if (Mathf.Abs(_target - _displayed) < Mathf.Abs(step)) _displayed = _target;
        else _displayed += Mathf.RoundToInt(step);
        target.text = _displayed.ToString();
    }
}
