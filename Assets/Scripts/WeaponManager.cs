
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [System.Serializable]
    public class Weapon
    {
        public string weaponName;
        public int damage;
        public float fireRate;
        public int magazineSize;

        [HideInInspector]
        public int currentAmmo;
    }

    public Weapon[] weapons =
    {
        new Weapon
        {
            weaponName = "ASSAULT RIFLE",
            damage = 25,
            fireRate = 0.12f,
            magazineSize = 30
        },
        new Weapon
        {
            weaponName = "SNIPER RIFLE",
            damage = 100,
            fireRate = 1.5f,
            magazineSize = 5
        },
        new Weapon
        {
            weaponName = "PISTOL",
            damage = 35,
            fireRate = 0.4f,
            magazineSize = 12
        }
    };

    public int currentWeaponIndex = 0;

    public Weapon CurrentWeapon
    {
        get
        {
            if (!ValidateWeapons())
                return null;

            return weapons[currentWeaponIndex];
        }
    }

    void Awake()
    {
        ValidateWeapons();
        InitializeAmmo();
    }

    bool ValidateWeapons()
    {
        if (weapons == null || weapons.Length == 0)
        {
            Debug.LogError("WeaponManager: No weapons configured!");
            return false;
        }

        currentWeaponIndex = Mathf.Clamp(
            currentWeaponIndex,
            0,
            weapons.Length - 1
        );

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] == null)
                weapons[i] = new Weapon();

            weapons[i].weaponName =
                string.IsNullOrEmpty(weapons[i].weaponName)
                ? "WEAPON " + (i + 1)
                : weapons[i].weaponName;

            weapons[i].damage = Mathf.Max(
                1,
                weapons[i].damage
            );

            weapons[i].fireRate = Mathf.Max(
                0.01f,
                weapons[i].fireRate
            );

            weapons[i].magazineSize = Mathf.Max(
                1,
                weapons[i].magazineSize
            );
        }

        return true;
    }

    void InitializeAmmo()
    {
        if (weapons == null)
            return;

        foreach (Weapon weapon in weapons)
        {
            if (weapon != null)
                weapon.currentAmmo = weapon.magazineSize;
        }
    }

    public void SwitchWeapon(int index)
    {
        if (!ValidateWeapons())
            return;

        if (index < 0 || index >= weapons.Length)
            return;

        currentWeaponIndex = index;

        Debug.Log("WEAPON SELECTED: " + CurrentWeapon.weaponName);
    }

    public void NextWeapon()
    {
        if (!ValidateWeapons())
            return;

        currentWeaponIndex =
            (currentWeaponIndex + 1) % weapons.Length;

        Debug.Log("WEAPON SELECTED: " + CurrentWeapon.weaponName);
    }

    public void PreviousWeapon()
    {
        if (!ValidateWeapons())
            return;

        currentWeaponIndex--;

        if (currentWeaponIndex < 0)
            currentWeaponIndex = weapons.Length - 1;

        Debug.Log("WEAPON SELECTED: " + CurrentWeapon.weaponName);
    }

    public bool HasAmmo()
    {
        Weapon weapon = CurrentWeapon;

        return weapon != null && weapon.currentAmmo > 0;
    }

    public bool UseAmmo()
    {
        Weapon weapon = CurrentWeapon;

        if (weapon == null || weapon.currentAmmo <= 0)
            return false;

        weapon.currentAmmo--;
        return true;
    }

    public void Reload()
    {
        Weapon weapon = CurrentWeapon;

        if (weapon == null)
            return;

        weapon.currentAmmo = weapon.magazineSize;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayReload();

        Debug.Log("RELOADED: " + weapon.weaponName);
    }

    public int GetCurrentAmmo()
    {
        Weapon weapon = CurrentWeapon;

        return weapon != null ? weapon.currentAmmo : 0;
    }
}
