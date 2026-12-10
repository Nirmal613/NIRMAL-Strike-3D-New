
using UnityEngine;
using UnityEngine.EventSystems;

public class MobileJoystick : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform joystickBackground;
    public RectTransform joystickHandle;
    public float handleRange = 80f;

    public Vector2 InputDirection { get; private set; }

    void Awake()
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

        bool inside = RectTransformUtility
            .ScreenPointToLocalPointInRectangle(
                joystickBackground,
                eventData.position,
                eventData.pressEventCamera,
                out localPoint
            );

        if (!inside) return;

        Vector2 radius = joystickBackground.rect.size * 0.5f;

        if (radius.x <= 0f || radius.y <= 0f)
            return;

        InputDirection = Vector2.ClampMagnitude(
            new Vector2(
                localPoint.x / radius.x,
                localPoint.y / radius.y
            ),
            1f
        );

        joystickHandle.anchoredPosition =
            InputDirection * handleRange;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetJoystick();
    }

    void OnDisable()
    {
        ResetJoystick();
    }

    void ResetJoystick()
    {
        InputDirection = Vector2.zero;

        if (joystickHandle != null)
            joystickHandle.anchoredPosition = Vector2.zero;
    }
}
