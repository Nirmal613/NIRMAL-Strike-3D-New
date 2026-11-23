using UnityEngine;

public class CheckpointSystem : MonoBehaviour
{
    public static CheckpointSystem Instance;

    private Vector3 checkpointPosition;
    private Quaternion checkpointRotation;

    private bool checkpointActivated = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        checkpointPosition = Vector3.zero;
        checkpointRotation = Quaternion.identity;
    }

    public void SetCheckpoint(Transform checkpoint)
    {
        if (checkpoint == null) return;

        checkpointPosition = checkpoint.position;
        checkpointRotation = checkpoint.rotation;

        checkpointActivated = true;

        Debug.Log("Checkpoint Activated!");
    }

    public void RespawnPlayer(GameObject player)
    {
        if (player == null) return;

        if (!checkpointActivated) return;

        CharacterController controller =
            player.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        player.transform.SetPositionAndRotation(
            checkpointPosition,
            checkpointRotation
        );

        if (controller != null)
            controller.enabled = true;

        Debug.Log("Player Respawned!");
    }

    public bool HasCheckpoint()
    {
        return checkpointActivated;
    }

    public Vector3 GetCheckpointPosition()
    {
        return checkpointPosition;
    }
}
