using UnityEngine;
using System.Collections;

public class WeaponReloadSystem : MonoBehaviour
{
    public static WeaponReloadSystem Instance;

    public int magazineSize = 30;
    public int currentAmmo = 30;
    public int reserveAmmo = 120;

    public float reloadTime = 2f;

    public bool isReloading = false;

    void Awake()
    {
        Instance = this;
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
        if (isReloading) return;
        if (currentAmmo >= magazineSize) return;
        if (reserveAmmo <= 0) return;

        StartCoroutine(ReloadRoutine());
    }

    IEnumerator ReloadRoutine()
    {
        isReloading = true;

        Debug.Log("Reloading...");

        yield return new WaitForSeconds(reloadTime);

        int neededAmmo = magazineSize - currentAmmo;
        int ammoToLoad = Mathf.Min(
            neededAmmo,
            reserveAmmo
        );

        currentAmmo += ammoToLoad;
        reserveAmmo -= ammoToLoad;

        isReloading = false;

        Debug.Log("Reload Complete!");
    }

    public bool CanShoot()
    {
        return !isReloading && currentAmmo > 0;
    }

    public void UseBullet()
    {
        if (!CanShoot()) return;

        currentAmmo--;
    }

    public void AddAmmo(int amount)
    {
        reserveAmmo += Mathf.Max(0, amount);
    }
}
