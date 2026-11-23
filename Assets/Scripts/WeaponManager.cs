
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

    void Awake()
    {
        ValidateWeapons();
    }

    void ValidateWeapons()
    {
        if (weapons == null || weapons.Length == 0)
        {
            weapons = new Weapon[]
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
        }

        currentWeaponIndex = Mathf.Clamp(
            currentWeaponIndex,
            0,
            weapons.Length - 1
        );
    }

    public Weapon CurrentWeapon
    {
        get
        {
            ValidateWeapons();

            return weapons[currentWeaponIndex];
        }
    }

    public void SwitchWeapon(int index)
    {
        ValidateWeapons();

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
        ValidateWeapons();

        currentWeaponIndex++;

        if (currentWeaponIndex >= weapons.Length)
            currentWeaponIndex = 0;

        Debug.Log(
            "WEAPON SELECTED: " +
            CurrentWeapon.weaponName
        );
    }

    public void PreviousWeapon()
    {
        ValidateWeapons();

        currentWeaponIndex--;

        if (currentWeaponIndex < 0)
            currentWeaponIndex = weapons.Length - 1;

        Debug.Log(
            "WEAPON SELECTED: " +
            CurrentWeapon.weaponName
        );
    }
}
