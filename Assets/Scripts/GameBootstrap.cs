using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    bool initialPauseApplied;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void StartGame()
    {
        if (FindObjectOfType<GameBootstrap>() != null)
            return;

        GameObject root = new GameObject("NIRMAL STRIKE GAME");
        root.AddComponent<GameBootstrap>();
    }

    void Start()
    {
        // Core managers
        gameObject.AddComponent<GameSettings>();
        gameObject.AddComponent<GameManager>();
        gameObject.AddComponent<WeaponManager>();
        gameObject.AddComponent<MissionManager>();

        // Separate audio object so scene restarts do not preserve the world.
        if (AudioManager.Instance == null)
        {
            GameObject audioObject = new GameObject("NIRMAL Audio Manager");
            audioObject.AddComponent<AudioManager>();
        }

        // Progression systems
        gameObject.AddComponent<CurrencySystem>();
        gameObject.AddComponent<AchievementSystem>();
        gameObject.AddComponent<ArmorSystem>();
        gameObject.AddComponent<ArmorUpgradeSystem>();
        gameObject.AddComponent<WeaponUpgradeSystem>();
        gameObject.AddComponent<ShopSystem>();

        // Gameplay systems
        gameObject.AddComponent<EnemyWaveManager>();
        gameObject.AddComponent<SafeZoneSystem>();
        gameObject.AddComponent<PlayerDamageEffect>();

        // HUD systems
        gameObject.AddComponent<MissionHUD>();
        gameObject.AddComponent<MissionUI>();

        CreateWorld();
        CreatePlayer();
        CreateLighting();

        gameObject.AddComponent<EnemySpawner>();
        gameObject.AddComponent<MainMenu>();
        gameObject.AddComponent<PauseMenu>();
    }

    void LateUpdate()
    {
        if (!initialPauseApplied)
        {
            Time.timeScale = 0f;
            initialPauseApplied = true;
        }
    }

    Material MakeMaterial(Color color)
    {
        // Prefer URP, then built-in shaders supported on Android.
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            return null;

        Material material = new Material(shader);
        material.color = color;
        return material;
    }

    void CreateWorld()
    {
        Material ground = MakeMaterial(new Color(0.25f, 0.28f, 0.25f));
        Material road = MakeMaterial(new Color(0.10f, 0.10f, 0.12f));

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "City Ground";
        floor.transform.localScale = new Vector3(10f, 1f, 10f);

        if (ground != null)
            floor.GetComponent<Renderer>().material = ground;

        CreateRoad("Main Road", new Vector3(0f, 0.06f, 0f),
            new Vector3(9f, 0.12f, 100f), road);

        CreateRoad("Cross Road", new Vector3(0f, 0.06f, 0f),
            new Vector3(100f, 0.12f, 9f), road);

        for (int x = -3; x <= 3; x++)
        {
            for (int z = -3; z <= 3; z++)
            {
                if (x == 0 || z == 0) continue;

                float height = Random.Range(8f, 25f);

                GameObject building =
                    GameObject.CreatePrimitive(PrimitiveType.Cube);

                building.name = "City Building";

                building.transform.position =
                    new Vector3(x * 13f, height / 2f, z * 13f);

                building.transform.localScale =
                    new Vector3(Random.Range(7f, 10f),
                        height, Random.Range(7f, 10f));

                Material buildingMaterial = MakeMaterial(
                    new Color(
                        Random.Range(0.25f, 0.65f),
                        Random.Range(0.25f, 0.65f),
                        Random.Range(0.3f, 0.7f)
                    )
                );

                if (buildingMaterial != null)
                    building.GetComponent<Renderer>().material =
                        buildingMaterial;
            }
        }
    }

    void CreateRoad(string roadName, Vector3 position,
        Vector3 scale, Material material)
    {
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = roadName;
        road.transform.position = position;
        road.transform.localScale = scale;

        if (material != null)
            road.GetComponent<Renderer>().material = material;
    }

    void CreatePlayer()
    {
        GameObject player = new GameObject("Third Person Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1.1f, -15f);

        CharacterController controller =
            player.AddComponent<CharacterController>();

        controller.height = 2f;
        controller.radius = 0.4f;
        controller.center = Vector3.zero;

        GameObject cameraObject = new GameObject("Third Person Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition = new Vector3(0f, 2.2f, -4.5f);
        cameraObject.transform.localRotation = Quaternion.Euler(12f, 0f, 0f);

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.055f, 0.075f, 0.09f);
        camera.fieldOfView = 62f;
        camera.nearClipPlane = 0.08f;
        camera.farClipPlane = 250f;
        cameraObject.AddComponent<AudioListener>();

        player.AddComponent<PlayerAvatarVisual>();

        PlayerMovement movement = player.AddComponent<PlayerMovement>();
        movement.playerCamera = cameraObject.transform;

        player.AddComponent<GunController>();
        player.AddComponent<PlayerHealth>();
        player.AddComponent<MobileActionButtons>();
        player.AddComponent<GameHUD>();
    }

    void CreateLighting()
    {
        GameObject lightObject = new GameObject("City Sun");
        Light sun = lightObject.AddComponent<Light>();

        sun.type = LightType.Directional;
        sun.intensity = 1.2f;

        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        RenderSettings.ambientLight =
            new Color(0.55f, 0.55f, 0.6f);
    }
}
