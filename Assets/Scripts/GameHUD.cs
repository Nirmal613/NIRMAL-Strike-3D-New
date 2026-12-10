
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    private PlayerHealth health;
    private GunController gun;
    private WeaponManager weaponManager;
    private MobileActionButtons actions;

    private GUIStyle labelStyle;
    private GUIStyle crosshairStyle;

    private bool aiming;
    private bool crouching;

    void Start()
    {
        health = GetComponent<PlayerHealth>();
        gun = GetComponent<GunController>();
        actions = GetComponent<MobileActionButtons>();
        weaponManager = FindObjectOfType<WeaponManager>();
        CreateStyles();
    }

    void CreateStyles()
    {
        labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.fontSize = 18;
        labelStyle.fontStyle = FontStyle.Bold;
        labelStyle.normal.textColor = Color.white;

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

        DrawStatus(scale);
        DrawCrosshair(w, h);
        DrawWeaponButtons(h, scale);
        DrawCombatButtons(w, h, scale);
    }

    void DrawStatus(float scale)
    {
        float hp = health != null ? health.currentHealth : 100f;
        int ammo = gun != null ? gun.currentAmmo : 0;

        int kills = GameManager.Instance != null
            ? GameManager.Instance.totalKills : 0;

        int target = GameManager.Instance != null
            ? GameManager.Instance.targetKills : 3;

        float width = 190f * scale;
        float height = 36f * scale;

        GUI.Box(new Rect(12, 12, width, height),
            "HEALTH: " + hp.ToString("0"));

        GUI.Box(new Rect(12, 55 * scale, width, height),
            "AMMO: " + ammo);

        GUI.Box(new Rect(12, 98 * scale, width, height),
            "KILLS: " + kills + "/" + target);

        if (gun != null && gun.IsReloading())
        {
            GUI.Label(
                new Rect(12, 140 * scale, 200, 30),
                "RELOADING...", labelStyle
            );
        }
    }

    void DrawCrosshair(float w, float h)
    {
        GUI.Label(
            new Rect(w / 2 - 15, h / 2 - 20, 30, 40),
            gun != null && gun.IsAiming() ? "+" : "•",
            crosshairStyle
        );
    }

    void DrawWeaponButtons(float h, float scale)
    {
        if (gun == null || weaponManager == null)
            return;

        float bw = 82f * scale;
        float bh = 42f * scale;
        float y = h - 62f * scale;

        if (GUI.Button(new Rect(12, y, bw, bh), "RIFLE"))
            gun.SelectWeapon(0);

        if (GUI.Button(new Rect(17 + bw, y, bw, bh), "SNIPER"))
            gun.SelectWeapon(1);

        if (GUI.Button(new Rect(22 + bw * 2, y, bw, bh), "PISTOL"))
            gun.SelectWeapon(2);
    }

    void DrawCombatButtons(float w, float h, float scale)
    {
        if (gun == null)
            return;

        float right = w - 15f;
        float bottom = h - 18f;

        float fireSize = 95f * scale;
        float smallW = 82f * scale;
        float smallH = 45f * scale;

        Rect fireRect = new Rect(
            right - fireSize,
            bottom - fireSize,
            fireSize,
            fireSize
        );

        if (GUI.RepeatButton(fireRect, "FIRE"))
            gun.FireFromButton();

        if (GUI.Button(
            new Rect(right - fireSize - smallW - 10,
                bottom - smallH, smallW, smallH),
            "RELOAD"))
        {
            gun.Reload();
        }

        if (GUI.Button(
            new Rect(right - fireSize,
                bottom - fireSize - smallH - 10,
                fireSize, smallH),
            gun.IsAiming() ? "AIM ON" : "AIM"))
        {
            gun.ToggleAim();
        }

        if (actions != null)
        {
            float leftX = 15f;
            float jumpY = bottom - 55f * scale;

            if (GUI.Button(
                new Rect(leftX, jumpY, 82f * scale, 45f * scale),
                "JUMP"))
            {
                actions.Jump();
            }

            if (GUI.RepeatButton(
                new Rect(leftX, jumpY - 55f * scale,
                    82f * scale, 45f * scale),
                "SPRINT"))
            {
                actions.StartSprint();
            }
            else
            {
                actions.StopSprint();
            }

            if (GUI.Button(
                new Rect(leftX + 90f * scale, jumpY,
                    82f * scale, 45f * scale),
                crouching ? "STAND" : "CROUCH"))
            {
                crouching = !crouching;

                if (crouching)
                    actions.StartCrouch();
                else
                    actions.StopCrouch();
            }
        }
    }
}
