using UnityEngine;
using UnityEngine.EventSystems;

public sealed class DhakaRunButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public DhakaMovement player;
    private int? pointer;
    private void OnEnable() => player.InputCancelled += Cancel;

    public void OnPointerDown(PointerEventData data)
    {
        if (pointer.HasValue || player.IsPaused)
            return;
        pointer = data.pointerId;
        player.TouchRun = true;
    }

    public void OnPointerUp(PointerEventData data)
    {
        if (pointer == data.pointerId)
            Cancel();
    }

    public void OnPointerExit(PointerEventData data) => OnPointerUp(data);

    public void Cancel()
    {
        pointer = null;
        player.TouchRun = false;
    }

    private void OnDisable()
    {
        player.InputCancelled -= Cancel;
        Cancel();
    }
}
