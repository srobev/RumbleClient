using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class StyledButton : Selectable, IPointerClickHandler
{
    [Header("Target Graphic to tint")]
    public Graphic targetGraphicOverride; // assign your RoundedRectGraphic here

    [Header("Colors")]
    public Color normal = new(0.13f,0.15f,0.20f,1);
    public Color highlighted = new(0.18f,0.20f,0.27f,1);
    public Color pressed = new(0.10f,0.12f,0.16f,1);
    public Color disabled = new(0.13f,0.15f,0.20f,0.4f);

    [Header("Press animation")]
    public float pressedScale = 0.98f;
    public float animSpeed = 18f;

    System.Action _onClick;
    Vector3 _targetScale = Vector3.one;

    public void SetOnClick(System.Action cb) { _onClick = cb; }

    public override void OnPointerEnter(PointerEventData eventData) { base.OnPointerEnter(eventData); SetColor(highlighted); }
    public override void OnPointerExit (PointerEventData eventData) { base.OnPointerExit (eventData); SetColor(normal); }
    public override void OnPointerDown (PointerEventData eventData) { base.OnPointerDown (eventData); SetColor(pressed); _targetScale = Vector3.one * pressedScale; }
    public override void OnPointerUp   (PointerEventData eventData) { base.OnPointerUp   (eventData); SetColor(highlighted); _targetScale = Vector3.one; }

    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        if (!IsActive() || targetGraphic == null) return;
        switch (state)
        {
            case SelectionState.Normal:     SetColor(normal); break;
            case SelectionState.Highlighted:SetColor(highlighted); break;
            case SelectionState.Pressed:    SetColor(pressed); break;
            case SelectionState.Disabled:   SetColor(disabled); break;
        }
    }

    void SetColor(Color c)
    {
        var g = targetGraphicOverride ? targetGraphicOverride : targetGraphic;
        if (g) g.color = c;
    }

    void Update()
    {
        // smooth scale toward target
        transform.localScale = Vector3.Lerp(transform.localScale, _targetScale, Time.unscaledDeltaTime * animSpeed);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (IsActive() && IsInteractable()) _onClick?.Invoke();
    }
}
