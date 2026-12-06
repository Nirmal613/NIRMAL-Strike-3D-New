
using UnityEngine;

public class PlayerWeaponController : MonoBehaviour
{
    [Header("Shooting")]
    public Camera playerCamera;
    [Min(1f)] public float range = 200f;

    [Header("Shooting Effects")]
    public ParticleSystem muzzleFlash;
    public GameObject hitEffect;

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
        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        if (Time.time < nextFireTime)
            return;

        if (weaponManager == null)
            weaponManager = FindObjectOfType<WeaponManager>();

        if (playerCamera == null)
            playerCamera = Camera.main;

        if (weaponManager == null || playerCamera == null)
            return;

        WeaponManager.Weapon weapon =
            weaponManager.CurrentWeapon;

        if (weapon == null)
            return;

        float fireRate = Mathf.Max(0.01f, weapon.fireRate);
        nextFireTime = Time.time + fireRate;

        if (muzzleFlash != null)
            muzzleFlash.Play();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGun();

        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            Mathf.Max(1f, range)))
        {
            EnemyHealth enemy =
                hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(Mathf.Max(0f, weapon.damage));

                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayHit();

                if (hitEffect != null)
                {
                    GameObject effect = Instantiate(
                        hitEffect,
                        hit.point,
                        Quaternion.LookRotation(hit.normal)
                    );

                    Destroy(effect, 2f);
                }

                Debug.Log(
                    "HIT: " + weapon.weaponName +
                    " | DAMAGE: " + weapon.damage
                );
            }
        }
    }
}
