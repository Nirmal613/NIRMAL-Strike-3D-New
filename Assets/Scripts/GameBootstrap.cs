
using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    private bool initialPauseApplied;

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
        // Core Systems
        gameObject.AddComponent<GameManager>();
        gameObject.AddComponent<AudioManager>();
        gameObject.AddComponent<WeaponManager>();
        gameObject.AddComponent<MissionManager>();

        // Game World
        CreateWorld();
        CreatePlayer();
        CreateLighting();

        // Gameplay Systems
        gameObject.AddComponent<EnemySpawner>();

        // UI Systems
        gameObject.AddComponent<MainMenu>();
        gameObject.AddComponent<PauseMenu>();
    }

    void LateUpdate()
    {
        // Ensure Main Menu opens with the game paused.
        if (!initialPauseApplied)
        {
            Time.timeScale = 0f;
            initialPauseApplied = true;
        }
    }

    Material MakeMaterial(Color color)
    {
        Shader shader =
            Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        if (shader == null)
        {
            Debug.LogError("No supported shader found!");
            return null;
        }

        Material mat = new Material(shader);
        mat.color = color;

        return mat;
    }

    void CreateWorld()
    {
        Material ground = MakeMaterial(
            new Color(0.25f, 0.28f, 0.25f)
        );

        Material road = MakeMaterial(
            new Color(0.12f, 0.12f, 0.14f)
        );

        // Ground
        GameObject floor =
            GameObject.CreatePrimitive(PrimitiveType.Plane);

        floor.name = "City Ground";
        floor.transform.position = Vector3.zero;
        floor.transform.localScale = new Vector3(10, 1, 10);

        if (ground != null)
            floor.GetComponent<Renderer>().material = ground;

        // Main Road
        GameObject road1 =
            GameObject.CreatePrimitive(PrimitiveType.Cube);

        road1.name = "Main Road";
        road1.transform.position = new Vector3(0, 0.06f, 0);
        road1.transform.localScale = new Vector3(9, 0.12f, 100);

        if (road != null)
            road1.GetComponent<Renderer>().material = road;

        // Cross Road
        GameObject road2 =
            GameObject.CreatePrimitive(PrimitiveType.Cube);

        road2.name = "Cross Road";
        road2.transform.position = new Vector3(0, 0.06f, 0);
        road2.transform.localScale = new Vector3(100, 0.12f, 9);

        if (road != null)
            road2.GetComponent<Renderer>().material = road;

        // City Buildings
        for (int x = -3; x <= 3; x++)
        {
            for (int z = -3; z <= 3; z++)
            {
                if (x == 0 || z == 0)
                    continue;

                float height = Random.Range(8f, 25f);

                GameObject building =
                    GameObject.CreatePrimitive(PrimitiveType.Cube);

                building.name = "City Building";

                building.transform.position =
                    new Vector3(
                        x * 13,
                        height / 2f,
                        z * 13
                    );

                building.transform.localScale =
                    new Vector3(
                        Random.Range(7f, 10f),
                        height,
                        Random.Range(7f, 10f)
                    );

                Material buildingMaterial = MakeMaterial(
                    new Color(
                        Random.Range(0.25f, 0.65f),
                        Random.Range(0.25f, 0.65f),
                        Random.Range(0.3f, 0.7f)
                    )
                );

                if (buildingMaterial != null)
                {
                    building.GetComponent<Renderer>().material =
                        buildingMaterial;
                }
            }
        }
    }

    void CreatePlayer()
    {
        GameObject player = new GameObject("FPS Player");

        player.transform.position =
            new Vector3(0, 1.1f, -15);

        CharacterController controller =
            player.AddComponent<CharacterController>();

        controller.height = 2f;
        controller.radius = 0.4f;
        controller.center = Vector3.zero;

        // FPS Camera
        GameObject cameraObject =
            new GameObject("FPS Camera");

        cameraObject.tag = "MainCamera";

        cameraObject.transform.SetParent(player.transform);

        cameraObject.transform.localPosition =
            new Vector3(0, 0.65f, 0);

        cameraObject.transform.localRotation =
            Quaternion.identity;

        Camera camera =
            cameraObject.AddComponent<Camera>();

        camera.fieldOfView = 75f;

        cameraObject.AddComponent<AudioListener>();

        // Player Movement
        PlayerMovement movement =
            player.AddComponent<PlayerMovement>();

        movement.playerCamera = cameraObject.transform;

        // Player Gameplay Components
        player.AddComponent<GunController>();
        player.AddComponent<PlayerHealth>();
        player.AddComponent<GameHUD>();
    }

    void CreateLighting()
    {
        GameObject lightObject =
            new GameObject("City Sun");

        Light sun =
            lightObject.AddComponent<Light>();

        sun.type = LightType.Directional;
        sun.intensity = 1.2f;

        lightObject.transform.rotation =
            Quaternion.Euler(50, -30, 0);

        RenderSettings.ambientLight =
            new Color(0.55f, 0.55f, 0.6f);
    }
}
