using UnityEngine;
using UnityEngine.EventSystems;

public sealed class DhakaJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public DhakaMovement player;
    public RectTransform handle;
    private int? pointer;
    private RectTransform area;

    private void Awake() => area = (RectTransform)transform;

    private void OnEnable() => player.InputCancelled += Cancel;

    public void OnPointerDown(PointerEventData data)
    {
        if (pointer.HasValue || player.IsPaused)
            return;
        pointer = data.pointerId;
        OnDrag(data);
    }

    public void OnDrag(PointerEventData data)
    {
        if (pointer != data.pointerId || player.IsPaused)
            return;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, data.position,
            data.pressEventCamera, out Vector2 local);
        float radius = area.rect.width * 0.35f;
        Vector2 input = Vector2.ClampMagnitude(local / radius, 1);
        handle.anchoredPosition = input * radius;
        player.TouchMove = input;
    }

    public void OnPointerUp(PointerEventData data)
    {
        if (pointer == data.pointerId)
            Cancel();
    }

    public void Cancel()
    {
        pointer = null;
        player.TouchMove = Vector2.zero;
        handle.anchoredPosition = Vector2.zero;
    }

    private void OnDisable()
    {
        player.InputCancelled -= Cancel;
        Cancel();
    }
}
