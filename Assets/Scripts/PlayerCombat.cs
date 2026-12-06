
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Shooting")]
    public Camera playerCamera;
    public float shootRange = 100f;
    public int damage = 25;
    public float fireRate = 0.25f;

    [Header("Effects")]
    public ParticleSystem muzzleFlash;

    private float nextFireTime;

    void Start()
    {
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();

        if (playerCamera == null)
            Debug.LogWarning("PlayerCombat: Camera not assigned!");
    }

    public void Shoot()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        if (Time.time < nextFireTime)
            return;

        nextFireTime = Time.time + Mathf.Max(0.01f, fireRate);

        if (playerCamera == null)
            return;

        if (muzzleFlash != null)
            muzzleFlash.Play();

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, shootRange))
        {
            EnemyHealth enemy =
                hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(Mathf.Max(0, damage));
                Debug.Log("Enemy Hit: " + enemy.name);
            }
            else
            {
                Debug.Log("Hit: " + hit.collider.name);
            }
        }
    }
}
