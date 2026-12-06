
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    private PlayerHealth health;
    private GunController gun;

    void Start()
    {
        health = GetComponent<PlayerHealth>();
        gun = GetComponent<GunController>();

        if (health == null)
            health = GetComponentInParent<PlayerHealth>();

        if (gun == null)
            gun = GetComponentInParent<GunController>();
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 22;
        GUI.skin.button.fontSize = 20;

        float w = Screen.width;
        float h = Screen.height;

        // HEALTH
        float hp = health != null
            ? health.currentHealth
            : 100f;

        // AMMO
        int ammo = gun != null
            ? gun.currentAmmo
            : 0;

        GUI.Box(
            new Rect(15, 15, 190, 45),
            "HEALTH: " + hp.ToString("0")
        );

        GUI.Box(
            new Rect(15, 65, 190, 45),
            "AMMO: " + ammo
        );

        // KILLS
        int kills = GameManager.Instance != null
            ? GameManager.Instance.totalKills
            : 0;

        int target = GameManager.Instance != null
            ? GameManager.Instance.targetKills
            : 3;

        GUI.Box(
            new Rect(15, 115, 220, 45),
            "KILLS: " + kills + "/" + target
        );

        // CROSSHAIR
        GUI.Label(
            new Rect(w / 2 - 15, h / 2 - 25, 40, 40),
            "+"
        );

        // FIRE AND RELOAD BUTTONS
        if (gun != null)
        {
            if (GUI.RepeatButton(
                new Rect(w - 125, h - 155, 110, 110),
                "FIRE"))
            {
                gun.FireFromButton();
            }

            if (GUI.Button(
                new Rect(w - 245, h - 100, 105, 55),
                "RELOAD"))
            {
                gun.Reload();
            }
        }

        // MISSION STATUS
        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
        {
            GUI.Box(
                new Rect(w / 2 - 160, h / 2 - 65, 320, 130),
                GameManager.Instance.missionWon
                    ? "MISSION COMPLETE!"
                    : "MISSION FAILED!"
            );
        }
    }
}
