
using UnityEngine;

public class WeaponSwitchUI : MonoBehaviour
{
    [Header("Weapon References")]
    public WeaponManager weaponManager;

    [Header("Optional UI")]
    public GameObject[] weaponHighlights;

    private int lastSelectedWeapon = -1;

    void Start()
    {
        FindWeaponManager();
        UpdateWeaponUI();
    }

    void FindWeaponManager()
    {
        if (weaponManager == null)
            weaponManager = FindObjectOfType<WeaponManager>();
    }

    void Update()
    {
        if (weaponManager == null)
            FindWeaponManager();

        if (weaponManager == null)
            return;

        if (lastSelectedWeapon != weaponManager.currentWeaponIndex)
        {
            UpdateWeaponUI();
        }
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
        if (!CanSwitch())
            return;

        weaponManager.NextWeapon();
        UpdateWeaponUI();
    }

    public void PreviousWeapon()
    {
        if (!CanSwitch())
            return;

        weaponManager.PreviousWeapon();
        UpdateWeaponUI();
    }

    void SwitchWeapon(int index)
    {
        if (!CanSwitch())
            return;

        weaponManager.SwitchWeapon(index);
        UpdateWeaponUI();
    }

    bool CanSwitch()
    {
        FindWeaponManager();

        if (weaponManager == null)
        {
            Debug.LogWarning("WeaponManager not found!");
            return false;
        }

        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return false;

        return true;
    }

    void UpdateWeaponUI()
    {
        if (weaponManager == null)
            return;

        lastSelectedWeapon = weaponManager.currentWeaponIndex;

        if (weaponHighlights == null)
            return;

        for (int i = 0; i < weaponHighlights.Length; i++)
        {
            if (weaponHighlights[i] != null)
            {
                weaponHighlights[i].SetActive(
                    i == lastSelectedWeapon
                );
            }
        }

        WeaponManager.Weapon weapon =
            weaponManager.CurrentWeapon;

        if (weapon != null)
        {
            Debug.Log("CURRENT WEAPON: " + weapon.weaponName);
        }
    }
}
