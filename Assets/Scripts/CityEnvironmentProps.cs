
using UnityEngine;

public class CityEnvironmentProps : MonoBehaviour
{
    Material wall, sign, metal, wood, red, yellow, green;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        if (FindObjectOfType<CityEnvironmentProps>() != null) return;
        new GameObject("NIRMAL City Props").AddComponent<CityEnvironmentProps>();
    }

    void Start()
    {
        CreateMaterials();
        CreateShops();
        CreateTrafficSignals();
        CreateBenches();
        CreateDustbins();\n        CreateParkedCars();
    }

    Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) return null;

        Material m = new Material(shader);
        m.color = color;
        return m;
    }

    void CreateMaterials()
    {
        wall = MakeMaterial(new Color(0.58f, 0.48f, 0.34f));
        sign = MakeMaterial(new Color(0.04f, 0.12f, 0.22f));
        metal = MakeMaterial(new Color(0.10f, 0.12f, 0.14f));
        wood = MakeMaterial(new Color(0.30f, 0.16f, 0.08f));
        red = MakeMaterial(new Color(0.75f, 0.08f, 0.05f));
        yellow = MakeMaterial(Color.yellow);
        green = MakeMaterial(new Color(0.05f, 0.55f, 0.12f));
    }

    GameObject Part(string name, PrimitiveType type,
        Vector3 position, Vector3 scale, Material material,
        bool keepCollider = false)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;

        Renderer r = obj.GetComponent<Renderer>();
        if (r != null && material != null) r.material = material;

        if (!keepCollider)
        {
            Collider c = obj.GetComponent<Collider>();
            if (c != null) Destroy(c);
        }

        return obj;
    }

    bool IsBuildingAreaBlocked(Vector3 center, Vector3 halfExtents)
    {
        Collider[] hits = Physics.OverlapBox(
            center, halfExtents, Quaternion.identity);

        foreach (Collider hit in hits)
        {
            if (hit == null) continue;

            if (hit.name == "City Building" ||
                hit.transform.root.name == "City Building")
                return true;
        }

        return false;
    }

    void CreateShops()
    {
        // Compact kiosks fit beside the main road.
        for (int side = -1; side <= 1; side += 2)
        {
            for (int z = -30; z <= 30; z += 20)
            {
                Vector3 p = new Vector3(side * 6.8f, 0f, z);

                if (IsBuildingAreaBlocked(
                    p + Vector3.up * 1.5f,
                    new Vector3(0.85f, 1.5f, 1.1f)))
                    continue;

                CreateShop(p, side < 0 ? "City Market" : "Street Store");
            }
        }
    }

    void CreateShop(Vector3 p, string shopName)
    {
        Part(shopName, PrimitiveType.Cube,
            p + Vector3.up * 1.45f,
            new Vector3(1.7f, 2.9f, 2.2f), wall, true);

        Part("Shop Signboard", PrimitiveType.Cube,
            p + new Vector3(0f, 2.75f, -1.13f),
            new Vector3(1.65f, 0.45f, 0.10f), sign);

        Part("Shop Door", PrimitiveType.Cube,
            p + new Vector3(0f, 0.95f, -1.13f),
            new Vector3(0.65f, 1.9f, 0.08f), wood);

        Part("Shop Awning", PrimitiveType.Cube,
            p + new Vector3(0f, 2.35f, -1.35f),
            new Vector3(1.95f, 0.14f, 0.65f), red);
    }

    void CreateTrafficSignals()
    {
        CreateSignal(new Vector3(-5.3f, 0f, -5.3f));
        CreateSignal(new Vector3(5.3f, 0f, 5.3f));
    }

    void CreateSignal(Vector3 p)
    {
        Part("Traffic Signal Pole", PrimitiveType.Cylinder,
            p + new Vector3(0f, 1.8f, 0f),
            new Vector3(0.10f, 1.8f, 0.10f), metal);

        Part("Traffic Signal Box", PrimitiveType.Cube,
            p + new Vector3(0f, 3.7f, 0f),
            new Vector3(0.55f, 1.35f, 0.35f), metal);

        Part("Red Signal", PrimitiveType.Sphere,
            p + new Vector3(0f, 4.1f, -0.20f),
            Vector3.one * 0.22f, red);

        Part("Yellow Signal", PrimitiveType.Sphere,
            p + new Vector3(0f, 3.7f, -0.20f),
            Vector3.one * 0.22f, yellow);

        Part("Green Signal", PrimitiveType.Sphere,
            p + new Vector3(0f, 3.3f, -0.20f),
            Vector3.one * 0.22f, green);
    }

    void CreateBenches()
    {
        for (int side = -1; side <= 1; side += 2)
        {
            for (int z = -35; z <= 35; z += 35)
            {
                Vector3 p = new Vector3(side * 7.4f, 0f, z);

                if (IsBuildingAreaBlocked(
                    p + Vector3.up * 0.7f,
                    new Vector3(1.3f, 0.7f, 0.5f)))
                    continue;

                CreateBench(p);
            }
        }
    }

    void CreateBench(Vector3 p)
    {
        Part("Park Bench Seat", PrimitiveType.Cube,
            p + new Vector3(0f, 0.65f, 0f),
            new Vector3(1.8f, 0.18f, 0.55f), wood);

        Part("Park Bench Back", PrimitiveType.Cube,
            p + new Vector3(0f, 1.05f, 0.22f),
            new Vector3(1.8f, 0.75f, 0.12f), wood);

        for (int x = -1; x <= 1; x += 2)
        {
            Part("Bench Leg", PrimitiveType.Cube,
                p + new Vector3(x * 0.65f, 0.30f, 0f),
                new Vector3(0.12f, 0.60f, 0.12f), metal);
        }
    }

    void CreateParkedCars()
    {
        // Small low-poly parked vehicles add scale and life without blocking the road.
        CreateCar(new Vector3(-6.25f, 0f, -20f), new Color(0.16f, 0.20f, 0.24f));
        CreateCar(new Vector3(6.25f, 0f, 20f), new Color(0.42f, 0.12f, 0.08f));
    }

    void CreateCar(Vector3 p, Color bodyColor)
    {
        Material body = MakeMaterial(bodyColor);
        Material glass = MakeMaterial(new Color(0.07f, 0.14f, 0.18f));
        Material tire = MakeMaterial(new Color(0.025f, 0.028f, 0.03f));
        Material lamp = MakeMaterial(new Color(0.95f, 0.78f, 0.45f));

        Part("Parked Car Body", PrimitiveType.Cube, p + new Vector3(0f, .62f, 0f),
            new Vector3(1.85f, .62f, 3.7f), body, true);
        Part("Parked Car Cabin", PrimitiveType.Cube, p + new Vector3(0f, 1.12f, -.18f),
            new Vector3(1.48f, .58f, 1.75f), glass);
        Part("Car Front Bumper", PrimitiveType.Cube, p + new Vector3(0f, .38f, 1.88f),
            new Vector3(1.78f, .18f, .16f), metal);
        for (int side = -1; side <= 1; side += 2)
        {
            for (int axle = -1; axle <= 1; axle += 2)
            {
                GameObject wheel = Part("Car Tire", PrimitiveType.Cylinder,
                    p + new Vector3(side * .91f, .43f, axle * 1.18f),
                    new Vector3(.46f, .18f, .46f), tire);
                wheel.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            }
        }
        Part("Car Headlamp Left", PrimitiveType.Cube, p + new Vector3(-.62f, .67f, 1.87f),
            new Vector3(.34f, .18f, .06f), lamp);
        Part("Car Headlamp Right", PrimitiveType.Cube, p + new Vector3(.62f, .67f, 1.87f),
            new Vector3(.34f, .18f, .06f), lamp);
    }

    void CreateDustbins()
    {
        for (int side = -1; side <= 1; side += 2)
        {
            for (int z = -25; z <= 25; z += 25)
            {
                Vector3 p = new Vector3(side * 7.8f, 0f, z);

                if (IsBuildingAreaBlocked(
                    p + Vector3.up * 0.7f,
                    new Vector3(0.4f, 0.7f, 0.4f)))
                    continue;

                Part("City Dustbin", PrimitiveType.Cylinder,
                    p + Vector3.up * 0.6f,
                    new Vector3(0.55f, 0.6f, 0.55f), green);

                Part("Dustbin Lid", PrimitiveType.Cylinder,
                    p + Vector3.up * 1.22f,
                    new Vector3(0.60f, 0.06f, 0.60f), metal);
            }
        }
    }
}
