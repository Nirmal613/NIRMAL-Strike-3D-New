
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    private PlayerHealth health;
    private GunController gun;
    private WeaponManager weaponManager;
    private MobileActionButtons actions;
    private ArmorSystem armor;

    private GUIStyle labelStyle;
    private GUIStyle titleStyle;
    private GUIStyle centerStyle;
    private GUIStyle buttonStyle;
    private GUIStyle fireButtonStyle;
    private GUIStyle panelStyle;
    private Texture2D joystickOuter;
    private Texture2D joystickInner;

    private bool crouching;

    void Start()
    {
        health = GetComponent<PlayerHealth>();
        gun = GetComponent<GunController>();
        actions = GetComponent<MobileActionButtons>();

        weaponManager = FindObjectOfType<WeaponManager>();
        armor = ArmorSystem.Instance;

        CreateStyles();
    }

    Texture2D MakeUiTexture(Color color)
    {
        Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        return texture;
    }

    void CreateStyles()
    {
        labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.fontSize = 17;
        labelStyle.fontStyle = FontStyle.Bold;
        labelStyle.normal.textColor = Color.white;

        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 19;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.normal.textColor = Color.yellow;

        centerStyle = new GUIStyle(GUI.skin.label);
        centerStyle.fontSize = 30;
        centerStyle.fontStyle = FontStyle.Bold;
        centerStyle.alignment = TextAnchor.MiddleCenter;
        centerStyle.normal.textColor = Color.white;

        Texture2D button = MakeUiTexture(new Color(0.055f, 0.12f, 0.16f, 0.94f));
        Texture2D fire = MakeUiTexture(new Color(0.62f, 0.12f, 0.08f, 0.97f));
        Texture2D panel = MakeUiTexture(new Color(0.025f, 0.045f, 0.06f, 0.88f));
        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 15;
        buttonStyle.fontStyle = FontStyle.Bold;
        buttonStyle.normal.background = button;
        buttonStyle.hover.background = MakeUiTexture(new Color(0.12f, 0.25f, 0.3f, 1f));
        buttonStyle.normal.textColor = Color.white;
        buttonStyle.hover.textColor = Color.yellow;
        fireButtonStyle = new GUIStyle(buttonStyle);
        fireButtonStyle.fontSize = 20;
        fireButtonStyle.normal.background = fire;
        panelStyle = new GUIStyle(GUI.skin.box);
        panelStyle.normal.background = panel;
        panelStyle.normal.textColor = Color.white;
        joystickOuter = MakeCircleTexture(new Color(0.04f, 0.08f, 0.10f, 0.58f));
        joystickInner = MakeCircleTexture(new Color(0.72f, 0.82f, 0.84f, 0.78f));
    }

    Texture2D MakeCircleTexture(Color color)
    {
        const int size = 96;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        float radius = size * 0.48f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float distance = Vector2.Distance(new Vector2(x, y), center);
            float alpha = Mathf.Clamp01(radius - distance + 1f) * color.a;
            texture.SetPixel(x, y, new Color(color.r, color.g, color.b, alpha));
        }
        texture.Apply();
        return texture;
    }

    void DrawVirtualJoystick(float scale)
    {
        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement == null || joystickOuter == null || joystickInner == null)
            return;
        float size = 142f * scale;
        float centerX = Screen.width * 0.16f;
        float centerY = Screen.height - 145f * scale;
        Rect outer = new Rect(centerX - size * 0.5f, centerY - size * 0.5f, size, size);
        GUI.DrawTexture(outer, joystickOuter);
        Vector2 offset = movement.MoveInput * (48f * scale);
        float handleSize = 62f * scale;
        Rect inner = new Rect(centerX + offset.x - handleSize * 0.5f,
            centerY - offset.y - handleSize * 0.5f, handleSize, handleSize);
        GUI.DrawTexture(inner, joystickInner);
        GUI.Label(new Rect(centerX - 35f * scale, centerY + size * 0.5f + 2f,
            70f * scale, 22f * scale), "MOVE", labelStyle);
    }

    void OnGUI()
    {
        if (Time.timeScale <= 0f)
            return;

        if (labelStyle == null)
            CreateStyles();

        GUI.skin.button = buttonStyle;

        float w = Screen.width;
        float h = Screen.height;
        float scale = Mathf.Clamp(h / 800f, 0.75f, 1.3f);

        buttonStyle.fontSize = Mathf.RoundToInt(15 * scale);
        fireButtonStyle.fontSize = Mathf.RoundToInt(20 * scale);

        DrawPlayerStatus(scale);
        DrawCrosshair(w, h);
        DrawVirtualJoystick(scale);
        DrawWeaponButtons(h, scale);
        DrawCombatButtons(w, h, scale);
    }

    void DrawPlayerStatus(float scale)
    {
        float x = 15f;
        float y = 145f * scale;
        float width = 190f * scale;

        float hp = health != null
            ? health.currentHealth : 100f;

        float maxHp = health != null
            ? health.maxHealth : 100f;

        float healthPercent = maxHp > 0f
            ? Mathf.Clamp01(hp / maxHp) : 0f;

        DrawBar(
            x, y, width,
            "HEALTH",
            hp, maxHp,
            healthPercent,
            Color.green,
            scale
        );

        y += 48f * scale;

        float armorValue = armor != null
            ? armor.currentArmor : 0f;

        float maxArmor = armor != null
            ? armor.maxArmor : 100f;

        float armorPercent = maxArmor > 0f
            ? Mathf.Clamp01(armorValue / maxArmor) : 0f;

        DrawBar(
            x, y, width,
            "ARMOR",
            armorValue, maxArmor,
            armorPercent,
            Color.cyan,
            scale
        );

        y += 55f * scale;

        string weaponName = "NO WEAPON";

        if (weaponManager != null &&
            weaponManager.CurrentWeapon != null)
        {
            weaponName =
                weaponManager.CurrentWeapon.weaponName;
        }

        int ammo = gun != null ? gun.currentAmmo : 0;
        int reserve = gun != null ? gun.reserveAmmo : 0;

        GUI.Box(
            new Rect(x, y, width, 36f * scale),
            weaponName + "  |  AMMO: " + ammo + " / " + reserve,
            panelStyle
        );

        y += 43f * scale;

        int kills = GameManager.Instance != null
            ? GameManager.Instance.totalKills : 0;

        int target = GameManager.Instance != null
            ? GameManager.Instance.targetKills : 0;

        GUI.Box(
            new Rect(x, y, width, 34f * scale),
            "KILLS: " + kills + "/" + target,
            panelStyle
        );

        if (CurrencySystem.Instance != null)
        {
            y += 40f * scale;

            GUI.Box(
                new Rect(x, y, width, 32f * scale),
                "COINS: " + CurrencySystem.Instance.coins
            );
        }

        if (gun != null && gun.IsReloading())
        {
            GUI.Label(
                new Rect(x, y + 38f * scale, width, 30f),
                "RELOADING...",
                titleStyle
            );
        }
    }

    void DrawBar(
        float x,
        float y,
        float width,
        string label,
        float current,
        float maximum,
        float percentage,
        Color barColor,
        float scale)
    {
        float height = 17f * scale;

        GUI.Label(
            new Rect(x, y - 23f * scale, width, 22f * scale),
            label + ": " +
            Mathf.CeilToInt(current) + "/" +
            Mathf.CeilToInt(maximum),
            labelStyle
        );

        GUI.Box(
            new Rect(x, y, width, height),
            ""
        );

        Color oldColor = GUI.color;
        GUI.color = barColor;

        GUI.Box(
            new Rect(
                x + 2f,
                y + 2f,
                (width - 4f) * percentage,
                height - 4f
            ),
            ""
        );

        GUI.color = oldColor;
    }

    void DrawCrosshair(float w, float h)
    {
        GUI.Label(
            new Rect(w / 2f - 20f, h / 2f - 22f, 40f, 45f),
            gun != null && gun.IsAiming() ? "+" : "•",
            centerStyle
        );
    }

    void DrawWeaponButtons(float h, float scale)
    {
        if (gun == null || weaponManager == null)
            return;

        float bw = 82f * scale;
        float bh = 42f * scale;
        float y = h - 62f * scale;

        if (GUI.Button(new Rect(12, y, bw, bh), "RIFLE", buttonStyle))
            gun.SelectWeapon(0);

        if (GUI.Button(
            new Rect(17 + bw, y, bw, bh), "SNIPER", buttonStyle))
            gun.SelectWeapon(1);

        if (GUI.Button(
            new Rect(22 + bw * 2, y, bw, bh), "PISTOL", buttonStyle))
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

        if (GUI.RepeatButton(fireRect, "FIRE", fireButtonStyle))
            gun.FireFromButton();

        if (GUI.Button(
            new Rect(
                right - fireSize - smallW - 10f,
                bottom - smallH,
                smallW,
                smallH
            ),
            "RELOAD"))
        {
            gun.Reload();
        }

        if (GUI.Button(
            new Rect(
                right - fireSize,
                bottom - fireSize - smallH - 10f,
                fireSize,
                smallH
            ),
            gun.IsAiming() ? "AIM ON" : "AIM"))
        {
            gun.ToggleAim();
        }

        if (actions != null)
        {
            float leftX = 15f;
            float jumpY = bottom - 205f * scale;

            if (GUI.Button(
                new Rect(
                    leftX, jumpY,
                    82f * scale, 45f * scale
                ),
                "JUMP", buttonStyle))
            {
                actions.Jump();
            }

            if (GUI.RepeatButton(
                new Rect(
                    leftX,
                    jumpY - 55f * scale,
                    82f * scale,
                    45f * scale
                ),
                "SPRINT", buttonStyle))
            {
                actions.StartSprint();
            }
            else
            {
                actions.StopSprint();
            }

            if (GUI.Button(
                new Rect(
                    leftX + 90f * scale,
                    jumpY,
                    82f * scale,
                    45f * scale
                ),
                crouching ? "STAND" : "CROUCH", buttonStyle))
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
