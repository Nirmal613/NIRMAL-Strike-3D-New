
using System.Collections;
using UnityEngine;

public class WeaponReloadSystem : MonoBehaviour
{
    public static WeaponReloadSystem Instance;

    [Header("Ammo Settings")]
    [Min(1)] public int magazineSize = 30;
    [Min(0)] public int currentAmmo = 30;
    [Min(0)] public int reserveAmmo = 120;

    [Header("Reload Settings")]
    [Min(0.1f)] public float reloadTime = 2f;

    public bool isReloading = false;

    private Coroutine reloadCoroutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        magazineSize = Mathf.Max(1, magazineSize);
        currentAmmo = Mathf.Clamp(currentAmmo, 0, magazineSize);
        reserveAmmo = Mathf.Max(0, reserveAmmo);
        reloadTime = Mathf.Max(0.1f, reloadTime);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Reload();
        }
    }

    public void Reload()
    {
        if (isReloading)
            return;

        if (currentAmmo >= magazineSize)
            return;

        if (reserveAmmo <= 0)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        reloadCoroutine = StartCoroutine(ReloadRoutine());
    }

    IEnumerator ReloadRoutine()
    {
        isReloading = true;

        Debug.Log("RELOADING...");

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayReload();

        yield return new WaitForSeconds(reloadTime);

        int neededAmmo = magazineSize - currentAmmo;

        int ammoToLoad = Mathf.Min(
            neededAmmo,
            reserveAmmo
        );

        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;

        isReloading = false;
        reloadCoroutine = null;

        Debug.Log(
            "RELOAD COMPLETE: " +
            currentAmmo + "/" + magazineSize
        );
    }

    public bool CanShoot()
    {
        if (isReloading || currentAmmo <= 0)
            return false;

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return false;

        return true;
    }

    public void UseBullet()
    {
        if (!CanShoot())
            return;

        currentAmmo--;

        Debug.Log(
            "AMMO: " + currentAmmo + "/" + magazineSize
        );
    }

    public void AddAmmo(int amount)
    {
        if (amount <= 0)
            return;

        reserveAmmo += amount;

        Debug.Log("RESERVE AMMO: " + reserveAmmo);
    }

    public void CancelReload()
    {
        if (reloadCoroutine != null)
        {
            StopCoroutine(reloadCoroutine);
            reloadCoroutine = null;
        }

        isReloading = false;
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
