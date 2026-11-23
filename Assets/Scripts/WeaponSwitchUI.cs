using UnityEngine;

public class WeaponSwitchUI : MonoBehaviour
{
    public WeaponManager weaponManager;

    void Start()
    {
        if (weaponManager == null)
            weaponManager = FindObjectOfType<WeaponManager>();
    }

    public void SelectRifle()
    {
        SwitchWeapon(0);
    }

    public void SelectSniper()
    {
        SwitchWeapon(1);
    }

    public void SelectPistol()
    {
        SwitchWeapon(2);
    }

    public void NextWeapon()
    {
        if (weaponManager != null)
            weaponManager.NextWeapon();
    }

    void SwitchWeapon(int index)
    {
        if (weaponManager == null)
        {
            Debug.LogWarning("WeaponManager not found!");
            return;
        }

        weaponManager.SwitchWeapon(index);
    }
}
