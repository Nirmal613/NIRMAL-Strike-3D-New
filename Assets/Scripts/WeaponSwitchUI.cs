using UnityEngine;

public class WeaponSwitchUI : MonoBehaviour
{
    public WeaponManager weaponManager;
    public GameObject[] weaponHighlights;

    int lastSelected = -1;

    void Start()
    {
        FindManager();
        UpdateUI();
    }

    void Update()
    {
        if (weaponManager == null) FindManager();

        if (weaponManager != null &&
            lastSelected != weaponManager.currentWeaponIndex)
            UpdateUI();
    }

    void FindManager()
    {
        if (weaponManager == null)
            weaponManager = FindObjectOfType<WeaponManager>();
    }

    bool CanSwitch()
    {
        FindManager();

        return weaponManager != null &&
            (GameManager.Instance == null ||
             !GameManager.Instance.gameEnded);
    }

    public void SelectRifle() { SwitchWeapon(0); }
    public void SelectSniper() { SwitchWeapon(1); }
    public void SelectPistol() { SwitchWeapon(2); }

    public void NextWeapon()
    {
        if (!CanSwitch()) return;
        weaponManager.NextWeapon();
        UpdateUI();
    }

    public void PreviousWeapon()
    {
        if (!CanSwitch()) return;
        weaponManager.PreviousWeapon();
        UpdateUI();
    }

    void SwitchWeapon(int index)
    {
        if (!CanSwitch()) return;
        weaponManager.SwitchWeapon(index);
        UpdateUI();
    }

    void UpdateUI()
    {
        if (weaponManager == null) return;

        lastSelected = weaponManager.currentWeaponIndex;

        if (weaponHighlights == null) return;

        for (int i = 0; i < weaponHighlights.Length; i++)
        {
            if (weaponHighlights[i] != null)
                weaponHighlights[i].SetActive(i == lastSelected);
        }
    }
}
