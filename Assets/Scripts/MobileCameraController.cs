using UnityEngine;
using UnityEngine.EventSystems;

public class MobileCameraController : MonoBehaviour,
    IDragHandler
{
    public Transform playerBody;
    public float sensitivity = 0.15f;
    public float smoothSpeed = 12f;

    private float xRotation;
    private Vector2 lookInput;
    private Vector2 currentLook;

    public void OnDrag(PointerEventData eventData)
    {
        lookInput = eventData.delta * sensitivity;
    }

    void LateUpdate()
    {
        currentLook = Vector2.Lerp(
            currentLook,
            lookInput,
            Time.deltaTime * smoothSpeed
        );

        xRotation -= currentLook.y;
        xRotation = Mathf.Clamp(xRotation, -85f, 85f);

        transform.localRotation =
            Quaternion.Euler(xRotation, 0f, 0f);

        if (playerBody != null)
        {
            playerBody.Rotate(
                Vector3.up * currentLook.x
            );
        }

        lookInput = Vector2.zero;
    }
}
