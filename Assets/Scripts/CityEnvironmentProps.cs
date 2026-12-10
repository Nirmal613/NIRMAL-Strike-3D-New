using UnityEngine;

public class CityEnvironmentProps : MonoBehaviour
{
    Material shopWall, signMaterial, metal, red, yellow, green, wood;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        if (FindObjectOfType<CityEnvironmentProps>() != null)
            return;

        new GameObject("NIRMAL City Props")
            .AddComponent<CityEnvironmentProps>();
    }

    void Start()
    {
        CreateMaterials();
        CreateShops();
        CreateTrafficSignals();
        CreateBusStops();
        CreateBenches();
        CreateDustbins();
    }

    Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return null;

        Material m = new Material(shader);
        m.color = color;
        return m;
    }

    void CreateMaterials()
    {
        shopWall = MakeMaterial(new Color(0.65f, 0.57f, 0.42f));
        signMaterial = MakeMaterial(new Color(0.05f, 0.16f, 0.28f));
        metal = MakeMaterial(new Color(0.12f, 0.13f, 0.15f));
        red = MakeMaterial(Color.red);
        yellow = MakeMaterial(Color.yellow);
        green = MakeMaterial(Color.green);
        wood = MakeMaterial(new Color(0.35f, 0.20f, 0.10f));
    }

    GameObject Part(string name, PrimitiveType type,
        Vector3 position, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;

        Renderer r = obj.GetComponent<Renderer>();
        if (r != null && material != null)
            r.material = material;

        return obj;
    }

    void CreateShops()
    {
        for (int z = -30; z <= 30; z += 20)
        {
            CreateShop(new Vector3(-17f, 0f, z), "City Shop");
            CreateShop(new Vector3(17f, 0f, z), "Market Shop");
        }
    }

    void CreateShop(Vector3 p, string shopName)
    {
        Part(shopName, PrimitiveType.Cube,
            p + new Vector3(0f, 2f, 0f),
            new Vector3(6f, 4f, 5f), shopWall);

        Part("Shop Signboard", PrimitiveType.Cube,
            p + new Vector3(0f, 3.65f, -2.58f),
            new Vector3(5.2f, 0.75f, 0.15f), signMaterial);

        Part("Shop Door", PrimitiveType.Cube,
            p + new Vector3(0f, 1.1f, -2.58f),
            new Vector3(1.2f, 2.2f, 0.12f), wood);

        Part("Shop Awning", PrimitiveType.Cube,
            p + new Vector3(0f, 3.05f, -3.1f),
            new Vector3(6.3f, 0.25f, 1.2f), red);
    }

    void CreateTrafficSignals()
    {
        CreateSignal(new Vector3(-7f, 0f, -7f));
        CreateSignal(new Vector3(7f, 0f, 7f));
    }

    void CreateSignal(Vector3 p)
    {
        Part("Traffic Signal Pole", PrimitiveType.Cylinder,
            p + new Vector3(0f, 2f, 0f),
            new Vector3(0.12f, 2f, 0.12f), metal);

        Part("Traffic Signal Box", PrimitiveType.Cube,
            p + new Vector3(0f, 4.1f, 0f),
            new Vector3(0.7f, 1.8f, 0.45f), metal);

        Part("Red Signal", PrimitiveType.Sphere,
            p + new Vector3(0f, 4.65f, -0.25f),
            Vector3.one * 0.32f, red);

        Part("Yellow Signal", PrimitiveType.Sphere,
            p + new Vector3(0f, 4.1f, -0.25f),
            Vector3.one * 0.32f, yellow);

        Part("Green Signal", PrimitiveType.Sphere,
            p + new Vector3(0f, 3.55f, -0.25f),
            Vector3.one * 0.32f, green);
    }

    void CreateBusStops()
    {
        CreateBusStop(new Vector3(-19f, 0f, 12f));
        CreateBusStop(new Vector3(19f, 0f, -12f));
    }

    void CreateBusStop(Vector3 p)
    {
        Part("Bus Stop Roof", PrimitiveType.Cube,
            p + new Vector3(0f, 3f, 0f),
            new Vector3(5f, 0.25f, 2.5f), metal);

        Part("Bus Stop Back Wall", PrimitiveType.Cube,
            p + new Vector3(0f, 1.5f, 1.1f),
            new Vector3(5f, 3f, 0.15f), signMaterial);

        Part("Bus Stop Bench", PrimitiveType.Cube,
            p + new Vector3(0f, 0.7f, -0.4f),
            new Vector3(3.5f, 0.2f, 0.7f), wood);

        Part("Bus Stop Sign", PrimitiveType.Cube,
            p + new Vector3(2.6f, 3.3f, 0f),
            new Vector3(0.5f, 1f, 0.15f), green);
    }

    void CreateBenches()
    {
        for (int z = -25; z <= 25; z += 25)
        {
            CreateBench(new Vector3(-12f, 0f, z));
            CreateBench(new Vector3(12f, 0f, z));
        }
    }

    void CreateBench(Vector3 p)
    {
        Part("Park Bench Seat", PrimitiveType.Cube,
            p + new Vector3(0f, 0.65f, 0f),
            new Vector3(2.5f, 0.2f, 0.7f), wood);

        Part("Park Bench Back", PrimitiveType.Cube,
            p + new Vector3(0f, 1.15f, 0.3f),
            new Vector3(2.5f, 0.9f, 0.15f), wood);

        for (int x = -1; x <= 1; x += 2)
        {
            Part("Bench Leg", PrimitiveType.Cube,
                p + new Vector3(x * 0.9f, 0.3f, 0f),
                new Vector3(0.15f, 0.7f, 0.15f), metal);
        }
    }

    void CreateDustbins()
    {
        for (int z = -30; z <= 30; z += 20)
        {
            CreateDustbin(new Vector3(-13f, 0f, z));
            CreateDustbin(new Vector3(13f, 0f, z));
        }
    }

    void CreateDustbin(Vector3 p)
    {
        Part("City Dustbin", PrimitiveType.Cylinder,
            p + new Vector3(0f, 0.65f, 0f),
            new Vector3(0.65f, 0.65f, 0.65f), green);

        Part("Dustbin Lid", PrimitiveType.Cylinder,
            p + new Vector3(0f, 1.32f, 0f),
            new Vector3(0.72f, 0.08f, 0.72f), metal);
    }
}
