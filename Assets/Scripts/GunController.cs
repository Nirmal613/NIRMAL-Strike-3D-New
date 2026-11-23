
using System.Collections;
using UnityEngine;

public class GunController : MonoBehaviour
{
    [Header("References")]
    public WeaponManager weaponManager;
    private Camera fpsCamera;

    [Header("Ammo")]
    public int currentAmmo = 30;
    public float reloadDuration = 1.5f;

    [Header("Shooting")]
    public bool automaticFire = true;
    public float maxShootDistance = 200f;
    public LayerMask hitMask = ~0;

    [Header("Aim")]
    public float normalFOV = 60f;
    public float aimFOV = 42f;
    public float aimSpeed = 12f;

    private int lastWeaponIndex = -1;
    private float nextFireTime;

    private bool isReloading;
    private bool isAiming;
    private bool mobileFireHeld;

    private GameObject gunModel;
    private Coroutine reloadRoutine;

    void Start()
    {
        if (weaponManager == null)
            weaponManager = FindObjectOfType<WeaponManager>();

        fpsCamera = GetComponentInChildren<Camera>();

        if (fpsCamera == null)
            fpsCamera = Camera.main;

        if (fpsCamera != null)
            normalFOV = fpsCamera.fieldOfView;

        UpdateWeapon();
        CreateGunModel();
    }

    void Update()
    {
        if (fpsCamera != null)
        {
            float targetFOV = isAiming ? aimFOV : normalFOV;

            fpsCamera.fieldOfView = Mathf.Lerp(
                fpsCamera.fieldOfView,
                targetFOV,
                Time.deltaTime * aimSpeed
            );
        }

#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButton(0))
        {
            if (automaticFire)
                Shoot();
            else if (Input.GetMouseButtonDown(0))
                Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R))
            Reload();

        if (Input.GetMouseButtonDown(1))
            StartAiming();

        if (Input.GetMouseButtonUp(1))
            StopAiming();
#endif

        if (mobileFireHeld && automaticFire)
            Shoot();
    }

    void UpdateWeapon()
    {
        if (weaponManager == null)
            return;

        lastWeaponIndex = weaponManager.currentWeaponIndex;

        currentAmmo = weaponManager.CurrentWeapon.magazineSize;

        isReloading = false;

        if (reloadRoutine != null)
        {
            StopCoroutine(reloadRoutine);
            reloadRoutine = null;
        }
    }

    void CheckWeaponChange()
    {
        if (weaponManager == null)
            return;

        if (weaponManager.currentWeaponIndex != lastWeaponIndex)
            UpdateWeapon();
    }

    public void FireFromButton()
    {
        Shoot();
    }

    public void StartMobileFire()
    {
        mobileFireHeld = true;

        if (!automaticFire)
            Shoot();
    }

    public void StopMobileFire()
    {
        mobileFireHeld = false;
    }

    void Shoot()
    {
        if (weaponManager == null || fpsCamera == null)
            return;

        CheckWeaponChange();

        if (isReloading)
            return;

        WeaponManager.Weapon weapon =
            weaponManager.CurrentWeapon;

        if (currentAmmo <= 0)
        {
            Debug.Log("AMMO EMPTY - RELOAD!");
            return;
        }

        if (Time.time < nextFireTime)
            return;

        nextFireTime = Time.time +
            Mathf.Max(weapon.fireRate, 0.05f);

        currentAmmo--;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGun();

        Ray ray = fpsCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            maxShootDistance,
            hitMask))
        {
            Debug.Log("TARGET HIT: " + hit.collider.name);

            EnemyHealth enemy =
                hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(weapon.damage);

                Debug.Log("ENEMY DAMAGE: " + weapon.damage);
            }
        }

        Debug.Log(
            weapon.weaponName +
            " | DAMAGE: " + weapon.damage +
            " | AMMO: " + currentAmmo
        );
    }

    public void Reload()
    {
        if (weaponManager == null || isReloading)
            return;

        CheckWeaponChange();

        WeaponManager.Weapon weapon =
            weaponManager.CurrentWeapon;

        if (currentAmmo >= weapon.magazineSize)
            return;

        reloadRoutine = StartCoroutine(ReloadProcess());
    }

    IEnumerator ReloadProcess()
    {
        isReloading = true;

        Debug.Log("RELOADING...");

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayReload();

        yield return new WaitForSeconds(reloadDuration);

        if (weaponManager != null)
        {
            WeaponManager.Weapon weapon =
                weaponManager.CurrentWeapon;

            currentAmmo = weapon.magazineSize;

            Debug.Log(
                "RELOADED: " + weapon.weaponName +
                " | AMMO: " + currentAmmo
            );
        }

        isReloading = false;
        reloadRoutine = null;
    }

    public void StartAiming()
    {
        isAiming = true;
    }

    public void StopAiming()
    {
        isAiming = false;
    }

    public void ToggleAim()
    {
        isAiming = !isAiming;
    }

    public void CreateGunModel()
    {
        if (fpsCamera == null || gunModel != null)
            return;

        gunModel = GameObject.CreatePrimitive(
            PrimitiveType.Cube
        );

        gunModel.name = "Player Gun";

        gunModel.transform.SetParent(fpsCamera.transform);

        gunModel.transform.localPosition =
            new Vector3(0.28f, -0.23f, 0.55f);

        gunModel.transform.localRotation =
            Quaternion.identity;

        gunModel.transform.localScale =
            new Vector3(0.16f, 0.17f, 0.65f);

        Collider gunCollider =
            gunModel.GetComponent<Collider>();

        if (gunCollider != null)
            Destroy(gunCollider);

        Renderer gunRenderer =
            gunModel.GetComponent<Renderer>();

        if (gunRenderer != null)
        {
            gunRenderer.material.color =
                new Color(0.12f, 0.12f, 0.13f);
        }
    }

    public bool IsReloading()
    {
        return isReloading;
    }

    public bool IsAiming()
    {
        return isAiming;
    }
}
