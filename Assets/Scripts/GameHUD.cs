
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    private PlayerHealth health;
    private GunController gun;
    private WeaponManager weaponManager;

    private GUIStyle labelStyle;
    private GUIStyle buttonStyle;
    private GUIStyle crosshairStyle;

    void Start()
    {
        health = GetComponent<PlayerHealth>();
        gun = GetComponent<GunController>();
        weaponManager = FindObjectOfType<WeaponManager>();

        CreateStyles();
    }

    void CreateStyles()
    {
        labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.fontSize = 18;
        labelStyle.fontStyle = FontStyle.Bold;
        labelStyle.normal.textColor = Color.white;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 16;
        buttonStyle.fontStyle = FontStyle.Bold;

        crosshairStyle = new GUIStyle(GUI.skin.label);
        crosshairStyle.fontSize = 30;
        crosshairStyle.fontStyle = FontStyle.Bold;
        crosshairStyle.alignment = TextAnchor.MiddleCenter;
        crosshairStyle.normal.textColor = Color.white;
    }

    void OnGUI()
    {
        if (Time.timeScale <= 0f)
            return;

        if (labelStyle == null)
            CreateStyles();

        float w = Screen.width;
        float h = Screen.height;

        float scale = Mathf.Clamp(h / 800f, 0.75f, 1.3f);

        GUI.skin.button.fontSize = Mathf.RoundToInt(16 * scale);

        DrawPlayerStatus(scale);
        DrawCrosshair(w, h);
        DrawWeaponButtons(w, h, scale);
        DrawCombatButtons(w, h, scale);
    }

    void DrawPlayerStatus(float scale)
    {
        float hp = health != null
            ? health.currentHealth
            : 100f;

        int ammo = gun != null
            ? gun.currentAmmo
            : 0;

        int kills = GameManager.Instance != null
            ? GameManager.Instance.totalKills
            : 0;

        int target = GameManager.Instance != null
            ? GameManager.Instance.targetKills
            : 3;

        float width = 190f * scale;
        float height = 38f * scale;

        GUI.Box(
            new Rect(12, 12, width, height),
            "HEALTH: " + hp.ToString("0")
        );

        GUI.Box(
            new Rect(12, 55 * scale, width, height),
            "AMMO: " + ammo
        );

        GUI.Box(
            new Rect(12, 98 * scale, width, height),
            "KILLS: " + kills + "/" + target
        );

        if (gun != null && gun.IsReloading())
        {
            GUI.Label(
                new Rect(12, 145 * scale, 200, 35),
                "RELOADING...",
                labelStyle
            );
        }
    }

    void DrawCrosshair(float w, float h)
    {
        if (gun != null && gun.IsAiming())
        {
            GUI.Label(
                new Rect(w / 2 - 15, h / 2 - 20, 30, 40),
                "+",
                crosshairStyle
            );
        }
        else
        {
            GUI.Label(
                new Rect(w / 2 - 15, h / 2 - 20, 30, 40),
                "+",
                crosshairStyle
            );
        }
    }

    void DrawWeaponButtons(float w, float h, float scale)
    {
        if (gun == null || weaponManager == null)
            return;

        float buttonWidth = 85f * scale;
        float buttonHeight = 42f * scale;

        float x = 12f;
        float y = h - 65f * scale;

        if (GUI.Button(
            new Rect(x, y, buttonWidth, buttonHeight),
            "RIFLE"))
        {
            gun.SelectWeapon(0);
        }

        if (GUI.Button(
            new Rect(x + buttonWidth + 5, y, buttonWidth, buttonHeight),
            "SNIPER"))
        {
            gun.SelectWeapon(1);
        }

        if (GUI.Button(
            new Rect(x + (buttonWidth + 5) * 2, y,
            buttonWidth, buttonHeight),
            "PISTOL"))
        {
            gun.SelectWeapon(2);
        }
    }

    void DrawCombatButtons(float w, float h, float scale)
    {
        if (gun == null)
            return;

        float fireSize = 100f * scale;
        float smallWidth = 90f * scale;
        float smallHeight = 48f * scale;

        float right = w - 15f;
        float bottom = h - 20f;

        // Fire button
        if (GUI.RepeatButton(
            new Rect(
                right - fireSize,
                bottom - fireSize,
                fireSize,
                fireSize
            ),
            "FIRE"))
        {
            gun.FireFromButton();
        }

        // Reload
        if (GUI.Button(
            new Rect(
                right - fireSize - smallWidth - 12f,
                bottom - smallHeight,
                smallWidth,
                smallHeight
            ),
            "RELOAD"))
        {
            gun.Reload();
        }

        // Aim
        if (GUI.Button(
            new Rect(
                right - fireSize,
                bottom - fireSize - smallHeight - 12f,
                fireSize,
                smallHeight
            ),
            gun.IsAiming() ? "AIM ON" : "AIM"
        ))
        {
            gun.ToggleAim();
        }
    }
}
