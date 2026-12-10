
using UnityEngine;

public class CityLightingSystem : MonoBehaviour
{
    Light sun;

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
        FindOrCreateSun();

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.002f;
    }

    void FindOrCreateSun()
    {
        sun = RenderSettings.sun;

        if (sun == null)
        {
            Light[] lights = FindObjectsOfType<Light>();

            foreach (Light item in lights)
            {
                if (item.type == LightType.Directional)
                {
                    sun = item;
                    break;
                }
            }
        }

        if (sun == null)
        {
            GameObject sunObject = new GameObject("NIRMAL Main Sun");
            sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
        }

        sun.type = LightType.Directional;
        sun.shadows = LightShadows.Soft;

        RenderSettings.sun = sun;
    }

    void Update()
    {
        if (sun == null || fullDayDuration <= 0f)
            return;

        cycleTime += Time.deltaTime / fullDayDuration;

        if (cycleTime >= 1f)
            cycleTime = 0f;

        float angle = cycleTime * 360f;

        sun.transform.rotation =
            Quaternion.Euler(angle - 90f, 170f, 0f);

        float daylight = Mathf.Clamp01(
            Mathf.Sin(cycleTime * Mathf.PI * 2f) * 1.5f + 0.2f
        );

        sun.intensity = Mathf.Lerp(0.05f, 1.25f, daylight);

        sun.color = Color.Lerp(
            new Color(0.40f, 0.48f, 0.75f),
            new Color(1f, 0.95f, 0.82f),
            daylight
        );

        RenderSettings.ambientLight = Color.Lerp(
            new Color(0.08f, 0.10f, 0.20f),
            new Color(0.60f, 0.60f, 0.62f),
            daylight
        );

        RenderSettings.fogColor = Color.Lerp(
            new Color(0.035f, 0.045f, 0.09f),
            new Color(0.60f, 0.68f, 0.75f),
            daylight
        );

        RenderSettings.fogDensity =
            Mathf.Lerp(0.004f, 0.0015f, daylight);
    }
}
