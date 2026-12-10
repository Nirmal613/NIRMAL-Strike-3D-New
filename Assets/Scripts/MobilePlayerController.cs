
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MobilePlayerController : MonoBehaviour
{
    public MobileJoystick joystick;
    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool sprinting;
    private bool jumpRequested;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        if (MissionManager.Instance != null &&
            (MissionManager.Instance.missionCompleted ||
             MissionManager.Instance.missionFailed))
            return;

        Vector2 input = joystick != null
            ? joystick.InputDirection
            : Vector2.zero;

        Vector3 movement =
            transform.right * input.x +
            transform.forward * input.y;

        float speed = sprinting ? sprintSpeed : moveSpeed;

        controller.Move(
            movement * speed * Time.deltaTime
        );

        if (controller.isGrounded && velocity.y < 0f)
            velocity.y = -2f;

        if (jumpRequested && controller.isGrounded)
            velocity.y = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );

        jumpRequested = false;
        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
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
