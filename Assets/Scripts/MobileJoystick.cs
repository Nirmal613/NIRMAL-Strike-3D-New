using UnityEngine;
using UnityEngine.EventSystems;

public class MobileJoystick : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform joystickBackground;
    public RectTransform joystickHandle;

    public float handleRange = 80f;

    public Vector2 InputDirection { get; private set; }

    void Start()
    {
        if (joystickBackground == null)
            joystickBackground = GetComponent<RectTransform>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (joystickBackground == null ||
            joystickHandle == null)
            return;

        Vector2 localPoint;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickBackground,
            eventData.position,
            eventData.pressEventCamera,
            out localPoint
        );

        Vector2 radius = joystickBackground.rect.size / 2f;

        InputDirection = new Vector2(
            localPoint.x / radius.x,
            localPoint.y / radius.y
        );

        InputDirection = Vector2.ClampMagnitude(
            InputDirection, 1f
        );

        joystickHandle.anchoredPosition =
            InputDirection * handleRange;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        InputDirection = Vector2.zero;

        if (joystickHandle != null)
            joystickHandle.anchoredPosition = Vector2.zero;
    }
}
