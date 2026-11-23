using UnityEngine;

public class MiniMapSystem : MonoBehaviour
{
    public Transform player;
    public Camera miniMapCamera;

    public float cameraHeight = 50f;
    public bool rotateWithPlayer = true;

    void Start()
    {
        if (player == null)
        {
            GameObject target =
                GameObject.FindGameObjectWithTag("Player");

            if (target != null)
                player = target.transform;
        }

        if (miniMapCamera == null)
            miniMapCamera = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (player == null || miniMapCamera == null)
            return;

        Vector3 cameraPosition = player.position;

        cameraPosition.y += cameraHeight;

        miniMapCamera.transform.position = cameraPosition;

        if (rotateWithPlayer)
        {
            miniMapCamera.transform.rotation =
                Quaternion.Euler(
                    90f,
                    player.eulerAngles.y,
                    0f
                );
        }
        else
        {
            miniMapCamera.transform.rotation =
                Quaternion.Euler(90f, 0f, 0f);
        }
    }
}
