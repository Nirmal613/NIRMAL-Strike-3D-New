using System.Collections;
using UnityEngine;

public class WeaponReloadSystem : MonoBehaviour
{
    public static WeaponReloadSystem Instance;

    public int magazineSize = 30;
    public int currentAmmo = 30;
    public int reserveAmmo = 120;
    public float reloadTime = 2f;
    public bool isReloading;

    Coroutine reloadRoutine;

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
    }

    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.R))
            Reload();
#endif
    }

    public bool CanShoot()
    {
        return !isReloading && currentAmmo > 0 &&
            (GameManager.Instance == null ||
             !GameManager.Instance.gameEnded);
    }

    public void UseBullet()
    {
        if (CanShoot()) currentAmmo--;
    }

    public void Reload()
    {
        if (isReloading || currentAmmo >= magazineSize || reserveAmmo <= 0)
            return;

        if (GameManager.Instance != null && GameManager.Instance.gameEnded)
            return;

        reloadRoutine = StartCoroutine(ReloadProcess());
    }

    IEnumerator ReloadProcess()
    {
        isReloading = true;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayReload();

        yield return new WaitForSeconds(reloadTime);

        int amount = Mathf.Min(magazineSize - currentAmmo, reserveAmmo);
        currentAmmo += amount;
        reserveAmmo -= amount;

        isReloading = false;
        reloadRoutine = null;
    }

    public void AddAmmo(int amount)
    {
        if (amount > 0) reserveAmmo += amount;
    }

    public void CancelReload()
    {
        if (reloadRoutine != null)
            StopCoroutine(reloadRoutine);

        reloadRoutine = null;
        isReloading = false;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
