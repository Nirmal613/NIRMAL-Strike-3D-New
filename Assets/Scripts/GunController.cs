
using System.Collections;
using UnityEngine;

public class GunController : MonoBehaviour
{
    public static GunController Instance;

    [Header("References")]
    public WeaponManager weaponManager;

    private Camera fpsCamera;

    [Header("Ammo")]
    public int currentAmmo = 30;
    public int reserveAmmo = 120;
    public float reloadDuration = 1.5f;

    [Header("Shooting")]
    public bool automaticFire = true;
    public float maxShootDistance = 200f;
    public LayerMask hitMask = ~0;

    [Header("Aim")]
    public float normalFOV = 75f;
    public float aimFOV = 45f;
    public float aimSpeed = 12f;

    private int lastWeaponIndex = -1;
    private float nextFireTime;

    private bool isReloading;
    private bool isAiming;
    private bool mobileFireHeld;

    private GameObject gunModel;
    private Light muzzleLight;
    private Coroutine reloadRoutine;
    private Coroutine muzzleRoutine;
    private PlayerAvatarVisual avatarVisual;
    private PlayerMovement playerMovement;
    private LineRenderer bulletTracer;
    private Material tracerMaterial;
    private Coroutine tracerRoutine;

    private Material gunMaterial;
    private Material metalMaterial;
    private Material gripMaterial;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        if (weaponManager == null)
            weaponManager = FindObjectOfType<WeaponManager>();

        fpsCamera = GetComponentInChildren<Camera>();

        if (fpsCamera == null)
            fpsCamera = Camera.main;

        avatarVisual = GetComponent<PlayerAvatarVisual>();
        playerMovement = GetComponent<PlayerMovement>();

        if (fpsCamera != null)
            normalFOV = fpsCamera.fieldOfView;

        UpdateWeapon();
        CreateGunModel();
    }

    void Update()
    {
        CheckWeaponChange();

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
            if (automaticFire || Input.GetMouseButtonDown(0))
                Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R))
            Reload();

        if (Input.GetMouseButtonDown(1))
            StartAiming();

        if (Input.GetMouseButtonUp(1))
            StopAiming();

        if (Input.GetKeyDown(KeyCode.Alpha1))
            SelectWeapon(0);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            SelectWeapon(1);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            SelectWeapon(2);
#endif

        if (mobileFireHeld && automaticFire)
            Shoot();
    }

    void UpdateWeapon()
    {
        if (weaponManager == null)
            return;

        WeaponManager.Weapon weapon =
            weaponManager.CurrentWeapon;

        if (weapon == null)
            return;

        if (reloadRoutine != null)
        {
            StopCoroutine(reloadRoutine);
            reloadRoutine = null;
        }

        isReloading = false;

        lastWeaponIndex = weaponManager.currentWeaponIndex;

        currentAmmo = weapon.currentAmmo;
        reserveAmmo = weapon.reserveAmmo;
    }

    void SyncAmmo()
    {
        if (weaponManager == null)
            return;

        WeaponManager.Weapon weapon =
            weaponManager.CurrentWeapon;

        if (weapon == null)
            return;

        currentAmmo = weapon.currentAmmo;
        reserveAmmo = weapon.reserveAmmo;
    }

    void CheckWeaponChange()
    {
        if (weaponManager == null)
            return;

        if (weaponManager.currentWeaponIndex != lastWeaponIndex)
            UpdateWeapon();
        else
            SyncAmmo();
    }

    public void SelectWeapon(int index)
    {
        if (weaponManager == null)
            return;

        weaponManager.SwitchWeapon(index);
        CheckWeaponChange();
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

        if (weapon == null || weapon.currentAmmo <= 0)
            return;

        if (Time.time < nextFireTime)
            return;

        nextFireTime = Time.time +
            Mathf.Max(weapon.fireRate, 0.05f);

        weapon.currentAmmo--;

        SyncAmmo();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGun();

        ShowMuzzleFlash();
        if (avatarVisual != null) avatarVisual.FireKick();

        Ray ray = fpsCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        // The third-person camera sits behind the player. Ignore the
        // player's own CharacterController so shots can reach targets.
        RaycastHit[] hits = Physics.RaycastAll(
            ray, maxShootDistance, hitMask, QueryTriggerInteraction.Ignore
        );

        float nearestDistance = float.MaxValue;
        EnemyHealth target = null;

        for (int i = 0; i < hits.Length; i++)
        {
            RaycastHit candidate = hits[i];
            if (candidate.collider == null) continue;

            Transform hitRoot = candidate.collider.transform.root;
            if (hitRoot == transform.root) continue;

            if (candidate.distance < nearestDistance)
            {
                nearestDistance = candidate.distance;
                target = candidate.collider.GetComponentInParent<EnemyHealth>();
            }
        }

        if (target != null)
            target.TakeDamage(weapon.damage);

        Vector3 tracerStart = transform.position + Vector3.up * 1.35f + transform.forward * 0.45f;
        Vector3 tracerEnd = nearestDistance < maxShootDistance
            ? ray.GetPoint(nearestDistance)
            : ray.GetPoint(maxShootDistance);
        ShowBulletTracer(tracerStart, tracerEnd);
    }

    void ShowBulletTracer(Vector3 start, Vector3 end)
    {
        if (bulletTracer == null)
        {
            GameObject tracerObject = new GameObject("Visible Bullet Tracer");
            bulletTracer = tracerObject.AddComponent<LineRenderer>();
            bulletTracer.useWorldSpace = true;
            bulletTracer.positionCount = 2;
            bulletTracer.startWidth = 0.035f;
            bulletTracer.endWidth = 0.008f;
            bulletTracer.numCapVertices = 2;
            bulletTracer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            bulletTracer.receiveShadows = false;

            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader != null)
            {
                tracerMaterial = new Material(shader);
                tracerMaterial.color = new Color(1f, 0.72f, 0.18f, 1f);
                bulletTracer.material = tracerMaterial;
            }
            bulletTracer.startColor = new Color(1f, 0.82f, 0.32f, 1f);
            bulletTracer.endColor = new Color(1f, 0.35f, 0.06f, 0.75f);
            bulletTracer.enabled = false;
        }

        if (tracerRoutine != null) StopCoroutine(tracerRoutine);
        tracerRoutine = StartCoroutine(BulletTracerRoutine(start, end));
    }

    IEnumerator BulletTracerRoutine(Vector3 start, Vector3 end)
    {
        bulletTracer.enabled = true;
        float distance = Vector3.Distance(start, end);
        float duration = Mathf.Clamp(distance / 900f, 0.035f, 0.11f);
        float elapsed = 0f;
        bulletTracer.SetPosition(0, start);
        bulletTracer.SetPosition(1, start);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            bulletTracer.SetPosition(0, start);
            bulletTracer.SetPosition(1, Vector3.Lerp(start, end, progress));
            yield return null;
        }

        bulletTracer.SetPosition(1, end);
        yield return new WaitForSeconds(0.035f);
        bulletTracer.enabled = false;
        tracerRoutine = null;
    }

    public void Reload()
    {
        if (weaponManager == null || isReloading)
            return;

        CheckWeaponChange();

        WeaponManager.Weapon weapon =
            weaponManager.CurrentWeapon;

        if (weapon == null ||
            weapon.currentAmmo >= weapon.magazineSize ||
            weapon.reserveAmmo <= 0)
            return;

        reloadRoutine = StartCoroutine(
            ReloadProcess(weaponManager.currentWeaponIndex)
        );
    }

    IEnumerator ReloadProcess(int weaponIndex)
    {
        isReloading = true;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayReload();

        yield return new WaitForSeconds(reloadDuration);

        if (weaponManager != null &&
            weaponManager.currentWeaponIndex == weaponIndex)
        {
            WeaponManager.Weapon weapon =
                weaponManager.CurrentWeapon;

            if (weapon != null)
            {
                int needed =
                    weapon.magazineSize - weapon.currentAmmo;

                int amount = Mathf.Min(
                    needed,
                    weapon.reserveAmmo
                );

                weapon.currentAmmo += amount;
                weapon.reserveAmmo -= amount;
            }
        }

        isReloading = false;
        reloadRoutine = null;

        SyncAmmo();
    }

    public void AddReserveAmmo(int amount)
    {
        if (weaponManager == null || amount <= 0)
            return;

        weaponManager.AddReserveAmmo(amount);
        SyncAmmo();
    }

    public void StartAiming()
    {
        isAiming = true;
        if (avatarVisual != null) avatarVisual.SetAiming(true);
        if (playerMovement != null) playerMovement.SetAiming(true);
    }

    public void StopAiming()
    {
        isAiming = false;
        if (avatarVisual != null) avatarVisual.SetAiming(false);
        if (playerMovement != null) playerMovement.SetAiming(false);
    }

    public void ToggleAim()
    {
        isAiming = !isAiming;
        if (avatarVisual != null) avatarVisual.SetAiming(isAiming);
        if (playerMovement != null) playerMovement.SetAiming(isAiming);
    }

    public bool IsReloading()
    {
        return isReloading;
    }

    public bool IsAiming()
    {
        return isAiming;
    }

    Material MakeGunMaterial(
        Color color,
        float metallic,
        float smoothness)
    {
        Shader shader = Shader.Find("Standard");

        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            return null;

        Material material = new Material(shader);
        material.color = color;

        if (material.HasProperty("_Metallic"))
            material.SetFloat("_Metallic", metallic);

        if (material.HasProperty("_Glossiness"))
            material.SetFloat("_Glossiness", smoothness);

        return material;
    }

    GameObject CreateGunPart(
        PrimitiveType type,
        string partName,
        Transform parent,
        Vector3 position,
        Vector3 scale,
        Material material,
        Vector3 rotation)
    {
        GameObject part = GameObject.CreatePrimitive(type);

        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.transform.localRotation = Quaternion.Euler(rotation);

        Collider collider = part.GetComponent<Collider>();

        if (collider != null)
            Destroy(collider);

        Renderer renderer = part.GetComponent<Renderer>();

        if (renderer != null && material != null)
            renderer.material = material;

        return part;
    }

    public void CreateGunModel()
    {
        if (fpsCamera == null || gunModel != null)
            return;

        gunMaterial = MakeGunMaterial(
            new Color(0.10f, 0.11f, 0.12f), 0.65f, 0.65f
        );

        metalMaterial = MakeGunMaterial(
            new Color(0.28f, 0.30f, 0.31f), 0.85f, 0.8f
        );

        gripMaterial = MakeGunMaterial(
            new Color(0.055f, 0.06f, 0.055f), 0.1f, 0.25f
        );

        gunModel = new GameObject("Assault Rifle Model");
        gunModel.SetActive(false); // Third-person rifle is shown on the avatar.
        gunModel.transform.SetParent(fpsCamera.transform, false);

        gunModel.transform.localPosition =
            new Vector3(0.30f, -0.27f, 0.55f);

        gunModel.transform.localRotation =
            Quaternion.identity;

        CreateGunPart(
            PrimitiveType.Cube, "Rifle Receiver",
            gunModel.transform,
            new Vector3(0, 0, 0),
            new Vector3(0.17f, 0.19f, 0.48f),
            gunMaterial, Vector3.zero
        );

        CreateGunPart(
            PrimitiveType.Cylinder, "Rifle Barrel",
            gunModel.transform,
            new Vector3(0, 0.015f, 0.42f),
            new Vector3(0.035f, 0.38f, 0.035f),
            metalMaterial, new Vector3(90, 0, 0)
        );

        CreateGunPart(
            PrimitiveType.Cube, "Rifle Handguard",
            gunModel.transform,
            new Vector3(0, 0.015f, 0.30f),
            new Vector3(0.14f, 0.14f, 0.35f),
            gripMaterial, Vector3.zero
        );

        CreateGunPart(
            PrimitiveType.Cylinder, "Rifle Muzzle",
            gunModel.transform,
            new Vector3(0, 0.015f, 0.77f),
            new Vector3(0.065f, 0.055f, 0.065f),
            metalMaterial, new Vector3(90, 0, 0)
        );

        CreateGunPart(
            PrimitiveType.Cube, "Rifle Stock",
            gunModel.transform,
            new Vector3(0, -0.02f, -0.34f),
            new Vector3(0.13f, 0.16f, 0.32f),
            gripMaterial, Vector3.zero
        );

        CreateGunPart(
            PrimitiveType.Cube, "Rifle Grip",
            gunModel.transform,
            new Vector3(0, -0.20f, -0.04f),
            new Vector3(0.12f, 0.25f, 0.14f),
            gripMaterial, new Vector3(-12, 0, 0)
        );

        CreateGunPart(
            PrimitiveType.Cube, "Rifle Magazine",
            gunModel.transform,
            new Vector3(0, -0.22f, 0.12f),
            new Vector3(0.12f, 0.29f, 0.18f),
            metalMaterial, new Vector3(-8, 0, 0)
        );

        CreateGunPart(
            PrimitiveType.Cube, "Rifle Top Rail",
            gunModel.transform,
            new Vector3(0, 0.12f, 0.12f),
            new Vector3(0.08f, 0.045f, 0.45f),
            metalMaterial, Vector3.zero
        );

        CreateGunPart(
            PrimitiveType.Cylinder, "Rifle Scope",
            gunModel.transform,
            new Vector3(0, 0.22f, 0.08f),
            new Vector3(0.075f, 0.15f, 0.075f),
            gripMaterial, new Vector3(90, 0, 0)
        );

        CreateGunPart(
            PrimitiveType.Cylinder, "Scope Lens",
            gunModel.transform,
            new Vector3(0, 0.22f, 0.23f),
            new Vector3(0.09f, 0.025f, 0.09f),
            metalMaterial, new Vector3(90, 0, 0)
        );

        GameObject flash = new GameObject("Muzzle Flash Light");
        flash.transform.SetParent(gunModel.transform, false);
        flash.transform.localPosition = new Vector3(0, 0.02f, 0.82f);

        muzzleLight = flash.AddComponent<Light>();
        muzzleLight.type = LightType.Point;
        muzzleLight.color = new Color(1f, 0.65f, 0.2f);
        muzzleLight.range = 4f;
        muzzleLight.intensity = 3f;
        muzzleLight.enabled = false;
    }

    void ShowMuzzleFlash()
    {
        if (muzzleLight == null)
            return;

        if (muzzleRoutine != null)
            StopCoroutine(muzzleRoutine);

        muzzleRoutine = StartCoroutine(MuzzleFlashRoutine());
    }

    IEnumerator MuzzleFlashRoutine()
    {
        muzzleLight.enabled = true;

        yield return new WaitForSeconds(0.045f);

        muzzleLight.enabled = false;
        muzzleRoutine = null;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
