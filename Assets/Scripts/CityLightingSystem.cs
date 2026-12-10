using UnityEngine;

public class CityLightingSystem : MonoBehaviour
{
    Light sun;
    Light moon;
    float cycleTime;
    public float fullDayDuration = 300f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        if (FindObjectOfType<CityLightingSystem>() != null)
            return;

        new GameObject("NIRMAL Day Night System")
            .AddComponent<CityLightingSystem>();
    }

    void Start()
    {
        CreateLights();
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.002f;
    }

    void CreateLights()
    {
        GameObject sunObject = new GameObject("Dynamic City Sun");
        sun = sunObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.1f;
        sun.shadows = LightShadows.Soft;

        GameObject moonObject = new GameObject("Dynamic City Moon");
        moon = moonObject.AddComponent<Light>();
        moon.type = LightType.Directional;
        moon.intensity = 0.15f;
        moon.color = new Color(0.55f, 0.65f, 1f);
        moon.shadows = LightShadows.None;
    }

    void Update()
    {
        if (fullDayDuration <= 0f)
            return;

        cycleTime += Time.deltaTime / fullDayDuration;
        if (cycleTime >= 1f)
            cycleTime = 0f;

        float angle = cycleTime * 360f;

        sun.transform.rotation =
            Quaternion.Euler(angle - 90f, 170f, 0f);

        moon.transform.rotation =
            Quaternion.Euler(angle + 90f, 170f, 0f);

        float daylight = Mathf.Clamp01(
            Mathf.Sin(cycleTime * Mathf.PI * 2f) * 1.5f + 0.2f);

        sun.intensity = Mathf.Lerp(0.05f, 1.25f, daylight);
        moon.intensity = Mathf.Lerp(0.22f, 0.02f, daylight);

        RenderSettings.ambientLight =
            Color.Lerp(
                new Color(0.08f, 0.10f, 0.20f),
                new Color(0.60f, 0.60f, 0.62f),
                daylight
            );

        RenderSettings.fogColor =
            Color.Lerp(
                new Color(0.035f, 0.045f, 0.09f),
                new Color(0.60f, 0.68f, 0.75f),
                daylight
            );

        RenderSettings.fogDensity =
            Mathf.Lerp(0.004f, 0.0015f, daylight);
    }
}
