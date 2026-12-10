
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

        [HideInInspector]
        public int reserveAmmo;
    }

    public Weapon[] weapons =
    {
        new Weapon
        {
            weaponName = "ASSAULT RIFLE",
            damage = 25,
            fireRate = 0.12f,
            magazineSize = 30,
            currentAmmo = 30,
            reserveAmmo = 120
        },
        new Weapon
        {
            weaponName = "SNIPER RIFLE",
            damage = 100,
            fireRate = 1.5f,
            magazineSize = 5,
            currentAmmo = 5,
            reserveAmmo = 30
        },
        new Weapon
        {
            weaponName = "PISTOL",
            damage = 35,
            fireRate = 0.4f,
            magazineSize = 12,
            currentAmmo = 12,
            reserveAmmo = 60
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
            Debug.LogError(
                "WeaponManager: No weapons configured!"
            );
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

            Weapon weapon = weapons[i];

            if (string.IsNullOrEmpty(weapon.weaponName))
                weapon.weaponName = "WEAPON " + (i + 1);

            weapon.damage = Mathf.Max(1, weapon.damage);
            weapon.fireRate = Mathf.Max(0.01f, weapon.fireRate);
            weapon.magazineSize = Mathf.Max(1, weapon.magazineSize);

            weapon.currentAmmo = Mathf.Clamp(
                weapon.currentAmmo,
                0,
                weapon.magazineSize
            );

            weapon.reserveAmmo = Mathf.Max(
                0,
                weapon.reserveAmmo
            );
        }

        return true;
    }

    void InitializeAmmo()
    {
        if (weapons == null)
            return;

        for (int i = 0; i < weapons.Length; i++)
        {
            Weapon weapon = weapons[i];

            if (weapon == null)
                continue;

            if (weapon.currentAmmo <= 0 &&
                weapon.reserveAmmo <= 0)
            {
                weapon.currentAmmo = weapon.magazineSize;
                weapon.reserveAmmo = i == 0 ? 120 :
                    i == 1 ? 30 : 60;
            }
        }
    }

    public void SwitchWeapon(int index)
    {
        if (!ValidateWeapons())
            return;

        if (index < 0 || index >= weapons.Length)
            return;

        currentWeaponIndex = index;

        Debug.Log(
            "WEAPON SELECTED: " +
            CurrentWeapon.weaponName
        );
    }

    public void NextWeapon()
    {
        if (!ValidateWeapons())
            return;

        currentWeaponIndex =
            (currentWeaponIndex + 1) % weapons.Length;

        Debug.Log(
            "WEAPON SELECTED: " +
            CurrentWeapon.weaponName
        );
    }

    public void PreviousWeapon()
    {
        if (!ValidateWeapons())
            return;

        currentWeaponIndex--;

        if (currentWeaponIndex < 0)
            currentWeaponIndex = weapons.Length - 1;

        Debug.Log(
            "WEAPON SELECTED: " +
            CurrentWeapon.weaponName
        );
    }

    public bool HasAmmo()
    {
        Weapon weapon = CurrentWeapon;

        return weapon != null &&
               weapon.currentAmmo > 0;
    }

    public bool UseAmmo()
    {
        Weapon weapon = CurrentWeapon;

        if (weapon == null || weapon.currentAmmo <= 0)
            return false;

        weapon.currentAmmo--;
        return true;
    }

    public bool Reload()
    {
        Weapon weapon = CurrentWeapon;

        if (weapon == null ||
            weapon.currentAmmo >= weapon.magazineSize ||
            weapon.reserveAmmo <= 0)
            return false;

        int needed =
            weapon.magazineSize - weapon.currentAmmo;

        int amount = Mathf.Min(
            needed,
            weapon.reserveAmmo
        );

        weapon.currentAmmo += amount;
        weapon.reserveAmmo -= amount;

        Debug.Log(
            "RELOADED: " + weapon.weaponName
        );

        return true;
    }

    public void AddReserveAmmo(int amount)
    {
        Weapon weapon = CurrentWeapon;

        if (weapon == null || amount <= 0)
            return;

        weapon.reserveAmmo += amount;
    }

    public int GetCurrentAmmo()
    {
        Weapon weapon = CurrentWeapon;

        return weapon != null ? weapon.currentAmmo : 0;
    }

    public int GetReserveAmmo()
    {
        Weapon weapon = CurrentWeapon;

        return weapon != null ? weapon.reserveAmmo : 0;
    }
}
