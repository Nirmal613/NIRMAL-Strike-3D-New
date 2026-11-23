using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float gravity = -20f;

    [Header("Camera")]
    public Transform playerCamera;
    public float lookSensitivity = 0.15f;
    public float maxLookAngle = 80f;

    private CharacterController controller;
    private Vector3 velocity;
    private float cameraPitch;

    private int moveFinger = -1;
    private int lookFinger = -1;

    private Vector2 moveStart;
    private Vector2 moveInput;
    private Vector2 lookInput;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;
    }

    void Update()
    {
        HandleTouchInput();

        float horizontal = moveInput.x;
        float vertical = moveInput.y;

#if UNITY_EDITOR
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");

        if (Input.GetMouseButton(0))
        {
            lookInput = new Vector2(
                Input.GetAxis("Mouse X") * 10f,
                Input.GetAxis("Mouse Y") * 10f
            );
        }
        else
        {
            lookInput = Vector2.zero;
        }
#endif

        Vector3 move = transform.right * horizontal
                     + transform.forward * vertical;

        controller.Move(move * moveSpeed * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        HandleCameraLook();
    }

    void HandleTouchInput()
    {
        moveInput = Vector2.zero;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.position.x > Screen.width * 0.60f &&
               touch.position.y < Screen.height * 0.32f)
        {
            continue;
    }

            if (touch.phase == TouchPhase.Began)
            {
                if (touch.position.x < Screen.width * 0.5f
                    && moveFinger == -1)
                {
                    moveFinger = touch.fingerId;
                    moveStart = touch.position;
                }
                else if (touch.position.x >= Screen.width * 0.5f
                         && lookFinger == -1)
                {
                    lookFinger = touch.fingerId;
                }
            }

            if (touch.fingerId == moveFinger)
            {
                Vector2 delta = touch.position - moveStart;
                moveInput = Vector2.ClampMagnitude(
                    delta / 100f, 1f
                );

                if (touch.phase == TouchPhase.Ended ||
                    touch.phase == TouchPhase.Canceled)
                    moveFinger = -1;
            }

            if (touch.fingerId == lookFinger)
            {
                if (touch.phase == TouchPhase.Moved)
                    lookInput += touch.deltaPosition;

                if (touch.phase == TouchPhase.Ended ||
                    touch.phase == TouchPhase.Canceled)
                    lookFinger = -1;
            }
        }
    }

    void HandleCameraLook()
    {
        if (playerCamera == null) return;

        transform.Rotate(
            Vector3.up,
            lookInput.x * lookSensitivity
        );

        cameraPitch -= lookInput.y * lookSensitivity;

        cameraPitch = Mathf.Clamp(
            cameraPitch,
            -maxLookAngle,
            maxLookAngle
        );

        playerCamera.localRotation =
            Quaternion.Euler(cameraPitch, 0f, 0f);

        lookInput = Vector2.zero;
    }
}
