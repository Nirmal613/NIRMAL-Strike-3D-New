using UnityEngine;

public class PlayerDamageEffect : MonoBehaviour
{
    public static PlayerDamageEffect Instance;

    public float effectDuration = 0.35f;
    public float maxAlpha = 0.45f;

    private float effectTimer;
    private Texture2D redTexture;

    void Awake()
    {
        Instance = this;

        redTexture = new Texture2D(1, 1);
        redTexture.SetPixel(0, 0, Color.red);
        redTexture.Apply();
    }

    public void ShowDamageEffect()
    {
        effectTimer = effectDuration;
    }

    void Update()
    {
        if (effectTimer > 0f && Time.timeScale > 0f)
        {
            effectTimer -= Time.deltaTime;
        }
    }

    void OnGUI()
    {
        if (effectTimer <= 0f)
            return;

        float alpha = maxAlpha *
            (effectTimer / effectDuration);

        GUI.color = new Color(1f, 1f, 1f, alpha);

        GUI.DrawTexture(
            new Rect(0, 0, Screen.width, Screen.height),
            redTexture
        );

        GUI.color = Color.white;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;

        if (redTexture != null)
            Destroy(redTexture);
    }
}
