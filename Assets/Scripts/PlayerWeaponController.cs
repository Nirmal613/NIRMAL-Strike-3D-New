
using UnityEngine;

public class PlayerWeaponController : MonoBehaviour
{
    [Header("Shooting")]
    public Camera playerCamera;
    public float range = 200f;

    private float nextFireTime;
    private WeaponManager weaponManager;

    void Start()
    {
        weaponManager = FindObjectOfType<WeaponManager>();

        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    public void Fire()
    {
        if (Time.time < nextFireTime)
            return;

        if (weaponManager == null || playerCamera == null)
            return;

        WeaponManager.Weapon weapon =
            weaponManager.CurrentWeapon;

        if (weapon == null)
            return;

        nextFireTime = Time.time + weapon.fireRate;

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            EnemyHealth enemy =
                hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(weapon.damage);
            }

            Debug.Log("Hit: " + weapon.weaponName +
                      " | Damage: " + weapon.damage);
        }
    }
}
