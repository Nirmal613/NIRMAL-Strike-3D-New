using UnityEngine;

public class CheckpointSystem : MonoBehaviour
{
    public static CheckpointSystem Instance;

    private Vector3 checkpointPosition;
    private Quaternion checkpointRotation;
    private bool checkpointActivated;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        checkpointPosition = Vector3.zero;
        checkpointRotation = Quaternion.identity;
        checkpointActivated = false;
    }

    public void SetCheckpoint(Transform checkpoint)
    {
        if (checkpoint == null)
            return;

        checkpointPosition = checkpoint.position;
        checkpointRotation = checkpoint.rotation;
        checkpointActivated = true;

        Debug.Log("CHECKPOINT ACTIVATED!");
    }

    public void RespawnPlayer(GameObject player)
    {
        if (player == null || !checkpointActivated)
            return;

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

        PlayerHealth health = player.GetComponent<PlayerHealth>();

        if (health != null)
            health.RestoreFullHealth();

        Debug.Log("PLAYER RESPAWNED AT CHECKPOINT!");
    }

    public bool HasCheckpoint()
    {
        return checkpointActivated;
    }

    public Vector3 GetCheckpointPosition()
    {
        return checkpointPosition;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
