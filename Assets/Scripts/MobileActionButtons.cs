using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MobileActionButtons : MonoBehaviour
{
    public MobilePlayerController playerController;
    public float crouchHeight = 1f;
    public float normalHeight = 2f;

    private CharacterController controller;
    private bool crouching;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (playerController == null)
            playerController = GetComponent<MobilePlayerController>();
    }

    public void Jump()
    {
        if (playerController != null)
            playerController.Jump();
    }

    public void StartSprint()
    {
        if (playerController != null)
            playerController.StartSprint();
    }

    public void StopSprint()
    {
        if (playerController != null)
            playerController.StopSprint();
    }

    public void StartCrouch()
    {
        if (controller == null || crouching) return;

        crouching = true;
        controller.height = crouchHeight;
        controller.center = new Vector3(
            0, crouchHeight / 2f, 0
        );
    }

    public void StopCrouch()
    {
        if (controller == null || !crouching) return;

        crouching = false;
        controller.height = normalHeight;
        controller.center = new Vector3(
            0, normalHeight / 2f, 0
        );
    }
}
