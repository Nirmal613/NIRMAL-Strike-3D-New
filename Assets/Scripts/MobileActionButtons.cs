
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MobileActionButtons : MonoBehaviour
{
    public MobilePlayerController playerController;
    public PlayerMovement playerMovement;

    public float crouchHeight = 1f;
    public float normalHeight = 2f;

    private CharacterController controller;
    private bool crouching;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (playerController == null)
            playerController = GetComponent<MobilePlayerController>();

        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();
    }

    public void Jump()
    {
        if (playerMovement != null)
            playerMovement.Jump();
        else if (playerController != null)
            playerController.Jump();
    }

    public void StartSprint()
    {
        if (playerMovement != null)
            playerMovement.StartSprint();
        else if (playerController != null)
            playerController.StartSprint();
    }

    public void StopSprint()
    {
        if (playerMovement != null)
            playerMovement.StopSprint();
        else if (playerController != null)
            playerController.StopSprint();
    }

    public void StartCrouch()
    {
        if (controller == null || crouching) return;

        crouching = true;
        controller.height = crouchHeight;
        controller.center = new Vector3(
            0f, crouchHeight * 0.5f, 0f
        );
    }

    public void StopCrouch()
    {
        if (controller == null || !crouching) return;

        crouching = false;
        controller.height = normalHeight;
        controller.center = new Vector3(
            0f, normalHeight * 0.5f, 0f
        );
    }
}
