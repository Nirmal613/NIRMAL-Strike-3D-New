using UnityEngine;

public class PlayerDamageEffect : MonoBehaviour
{
    public static PlayerDamageEffect Instance;
    public float effectDuration = 0.22f;
    public float maxAlpha = 0.16f;

    float timer;
    Texture2D redTexture;

    void Awake()
    {
        Instance = this;
        redTexture = new Texture2D(1, 1);
        redTexture.SetPixel(0, 0, Color.red);
        redTexture.Apply();
    }

    public void ShowDamageEffect()
    {
        timer = effectDuration;
    }

    void Update()
    {
        if (timer > 0f && Time.timeScale > 0f)
            timer -= Time.deltaTime;
    }

    void OnGUI()
    {
        if (timer <= 0f || redTexture == null) return;

        float alpha = maxAlpha * Mathf.Clamp01(timer / effectDuration);
        GUI.color = new Color(1f, 1f, 1f, alpha);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), redTexture);
        GUI.color = Color.white;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (redTexture != null) Destroy(redTexture);
    }
}