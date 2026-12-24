using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;
    public float gravity = -20f;
    public float jumpHeight = 1.5f;

    [Header("Camera")]
    public Transform playerCamera;
    public float lookSensitivity = 0.12f;
    public float maxLookAngle = 80f;
    public float cameraDistance = 5.2f;
    public float cameraHeight = 2.2f;
    public float cameraCollisionRadius = 0.22f;

    [Header("Touch Controls")]
    public float joystickRadius = 100f;
    public float lookMultiplier = 1f;

    private CharacterController controller;
    private Vector3 velocity;
    private float cameraPitch = 12f;

    private int moveFinger = -1;
    private int lookFinger = -1;
    private Vector2 moveStart;
    private Vector2 moveInput;
    private Vector2 lookInput;

    public Vector2 MoveInput { get { return moveInput; } }

    private bool sprinting;
    private bool jumpRequested;
    private bool aiming;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;

        if (playerCamera != null)
            playerCamera.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    void Update()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        lookInput = Vector2.zero;
        HandleTouchInput();

        float horizontal = moveInput.x;
        float vertical = moveInput.y;

#if UNITY_EDITOR
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");

        if (Input.GetMouseButton(1))
        {
            lookInput = new Vector2(
                Input.GetAxis("Mouse X") * 10f,
                Input.GetAxis("Mouse Y") * 10f
            );
        }

        sprinting = Input.GetKey(KeyCode.LeftShift);

        if (Input.GetKeyDown(KeyCode.Space))
            Jump();
#endif

        Vector3 move =
            transform.right * horizontal +
            transform.forward * vertical;

        float speed = sprinting ? sprintSpeed : moveSpeed;
        controller.Move(move * speed * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0f)
            velocity.y = -2f;

        if (jumpRequested && controller.isGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        jumpRequested = false;
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        HandleCameraLook();
    }

    void LateUpdate()
    {
        if (playerCamera == null)
            return;

        Vector3 shoulderOffset = aiming ? new Vector3(0.78f, 1.88f, -3.75f) : new Vector3(0.62f, 2.05f, -4.8f);
        Vector3 pivot = transform.position + transform.right * 0.32f + Vector3.up * 1.48f;
        Vector3 desired = transform.TransformPoint(shoulderOffset);
        Vector3 direction = desired - pivot;
        float distance = direction.magnitude;

        if (distance > 0.01f)
        {
            RaycastHit[] hits = Physics.SphereCastAll(
                pivot,
                cameraCollisionRadius,
                direction.normalized,
                distance,
                ~0,
                QueryTriggerInteraction.Ignore
            );

            float nearest = distance;
            foreach (RaycastHit hit in hits)
            {
                if (hit.collider == null)
                    continue;

                Transform hitTransform = hit.collider.transform;
                if (hitTransform == transform || hitTransform.IsChildOf(transform))
                    continue;

                if (hit.distance < nearest)
                    nearest = hit.distance;
            }

            if (nearest < distance)
                desired = pivot + direction.normalized * Mathf.Max(0.65f, nearest - 0.28f);
        }

        playerCamera.position = desired;
    }

    void HandleTouchInput()
    {
        moveInput = Vector2.zero;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);

            if (touch.phase == TouchPhase.Began)
            {
                float uiScale = Mathf.Clamp(Screen.height / 800f, 0.75f, 1.3f);
                Vector2 joystickCenter = new Vector2(Screen.width * 0.16f, 145f * uiScale);
                if (touch.position.x < Screen.width * 0.42f &&
                    touch.position.y < Screen.height * 0.48f &&
                    moveFinger == -1 &&
                    Vector2.Distance(touch.position, joystickCenter) < 175f * uiScale)
                {
                    moveFinger = touch.fingerId;
                    moveStart = joystickCenter;
                }
                else if (touch.position.x >= Screen.width * 0.5f &&
                         lookFinger == -1)
                {
                    lookFinger = touch.fingerId;
                }
            }

            if (touch.fingerId == moveFinger)
            {
                Vector2 delta = touch.position - moveStart;
                moveInput = Vector2.ClampMagnitude(
                    delta / Mathf.Max(1f, joystickRadius), 1f
                );

                if (touch.phase == TouchPhase.Ended ||
                    touch.phase == TouchPhase.Canceled)
                    moveFinger = -1;
            }

            if (touch.fingerId == lookFinger)
            {
                if (touch.phase == TouchPhase.Moved)
                    lookInput += touch.deltaPosition * lookMultiplier;

                if (touch.phase == TouchPhase.Ended ||
                    touch.phase == TouchPhase.Canceled)
                    lookFinger = -1;
            }
        }
    }

    void HandleCameraLook()
    {
        if (playerCamera == null) return;

        transform.Rotate(Vector3.up, lookInput.x * lookSensitivity);

        cameraPitch -= lookInput.y * lookSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, -maxLookAngle, maxLookAngle);
        playerCamera.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    public void SetAiming(bool value)
    {
        aiming = value;
    }

    public void Jump()
    {
        jumpRequested = true;
    }

    public void StartSprint()
    {
        sprinting = true;
    }

    public void StopSprint()
    {
        sprinting = false;
    }
}