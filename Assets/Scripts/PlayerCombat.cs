using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public Camera playerCamera;
    public float shootRange = 100f;
    public int damage = 25;
    public float fireRate = 0.25f;

    private float nextFireTime;

    void Start()
    {
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();
    }

    public void Shoot()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        if (Time.time < nextFireTime)
            return;

        nextFireTime = Time.time + fireRate;

        if (playerCamera == null) return;

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f));

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, shootRange))
        {
            EnemyHealth enemy =
                hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            Debug.Log("Hit: " + hit.collider.name);
        }
    }
}
