
using UnityEngine;

public class WorldEnvironmentBuilder : MonoBehaviour
{
    Material lampMaterial;
    Material treeMaterial;
    Material leafMaterial;
    Material lineMaterial;
    Material barrierMaterial;
    Material bulbMaterial;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void CreateEnvironment()
    {
        if (FindObjectOfType<WorldEnvironmentBuilder>() != null) return;

        new GameObject("NIRMAL City Environment")
            .AddComponent<WorldEnvironmentBuilder>();
    }

    void Start()
    {
        CreateMaterials();
        CreateStreetLights();
        CreateRoadMarkings();
        CreateTrees();
        CreateRoadsideDetails();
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
        lampMaterial = MakeMaterial(new Color(0.07f, 0.08f, 0.09f));
        treeMaterial = MakeMaterial(new Color(0.25f, 0.14f, 0.07f));
        leafMaterial = MakeMaterial(new Color(0.08f, 0.28f, 0.10f));
        lineMaterial = MakeMaterial(new Color(0.95f, 0.85f, 0.50f));
        barrierMaterial = MakeMaterial(new Color(0.85f, 0.28f, 0.06f));
        bulbMaterial = MakeMaterial(new Color(1f, 0.78f, 0.35f));
    }

    GameObject CreatePart(PrimitiveType type, string partName,
        Vector3 position, Vector3 scale, Material material,
        bool keepCollider = false)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = partName;
        part.transform.position = position;
        part.transform.localScale = scale;

        Renderer r = part.GetComponent<Renderer>();
        if (r != null && material != null) r.material = material;

        if (!keepCollider)
        {
            Collider c = part.GetComponent<Collider>();
            if (c != null) Destroy(c);
        }

        return part;
    }

    bool IsBuildingNearby(Vector3 center, float radius)
    {
        Collider[] hits = Physics.OverlapSphere(center, radius);

        foreach (Collider hit in hits)
        {
            if (hit != null && hit.name == "City Building")
                return true;
        }

        return false;
    }

    void CreateStreetLights()
    {
        for (int z = -45; z <= 45; z += 15)
        {
            if (Mathf.Abs(z) < 7) continue;

            CreateLamp(new Vector3(-7.2f, 0f, z));
            CreateLamp(new Vector3(7.2f, 0f, z));
        }
    }

    void CreateLamp(Vector3 p)
    {
        CreatePart(PrimitiveType.Cylinder, "Street Light Pole",
            p + new Vector3(0f, 2.8f, 0f),
            new Vector3(0.12f, 2.8f, 0.12f), lampMaterial);

        CreatePart(PrimitiveType.Cube, "Street Light Arm",
            p + new Vector3(0.55f, 5.45f, 0f),
            new Vector3(1.1f, 0.10f, 0.12f), lampMaterial);

        CreatePart(PrimitiveType.Sphere, "Street Light Bulb",
            p + new Vector3(1.05f, 5.35f, 0f),
            new Vector3(0.28f, 0.18f, 0.28f), bulbMaterial);
    }

    void CreateRoadMarkings()
    {
        for (int z = -48; z <= 48; z += 8)
        {
            CreatePart(PrimitiveType.Cube, "Road Center Marking",
                new Vector3(0f, 0.135f, z),
                new Vector3(0.18f, 0.02f, 3.2f), lineMaterial);
        }

        for (int x = -45; x <= 45; x += 8)
        {
            CreatePart(PrimitiveType.Cube, "Cross Road Marking",
                new Vector3(x, 0.135f, 0f),
                new Vector3(3.2f, 0.02f, 0.18f), lineMaterial);
        }

        // Pedestrian crossing stripes.
        for (int i = -4; i <= 4; i++)
        {
            CreatePart(PrimitiveType.Cube, "Pedestrian Crossing",
                new Vector3(i * 0.85f, 0.145f, 5.1f),
                new Vector3(0.48f, 0.025f, 1.2f), lineMaterial);

            CreatePart(PrimitiveType.Cube, "Pedestrian Crossing",
                new Vector3(i * 0.85f, 0.145f, -5.1f),
                new Vector3(0.48f, 0.025f, 1.2f), lineMaterial);
        }
    }

    void CreateTrees()
    {
        for (int z = -40; z <= 40; z += 20)
        {
            CreateTreeIfClear(new Vector3(-7.6f, 0f, z));
            CreateTreeIfClear(new Vector3(7.6f, 0f, z));
        }
    }

    void CreateTreeIfClear(Vector3 p)
    {
        if (Mathf.Abs(p.z) < 7f) return;
        if (IsBuildingNearby(p + Vector3.up * 2f, 1.3f)) return;

        CreatePart(PrimitiveType.Cylinder, "Tree Trunk",
            p + new Vector3(0f, 1.15f, 0f),
            new Vector3(0.28f, 1.15f, 0.28f), treeMaterial);

        CreatePart(PrimitiveType.Sphere, "Tree Leaves",
            p + new Vector3(0f, 2.9f, 0f),
            new Vector3(1.8f, 2.1f, 1.8f), leafMaterial);
    }

    void CreateRoadsideDetails()
    {
        // Short barrier sections only on safe sidewalk positions.
        for (int z = -35; z <= 35; z += 14)
        {
            CreateBarrierIfClear(new Vector3(-7.8f, 0f, z));
            CreateBarrierIfClear(new Vector3(7.8f, 0f, z));
        }
    }

    void CreateBarrierIfClear(Vector3 p)
    {
        if (IsBuildingNearby(p + Vector3.up, 0.8f)) return;

        CreatePart(PrimitiveType.Cube, "Roadside Barrier",
            p + new Vector3(0f, 0.38f, 0f),
            new Vector3(0.25f, 0.76f, 3.5f), barrierMaterial);
    }
}
