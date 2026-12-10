using UnityEngine;

public class WorldEnvironmentBuilder : MonoBehaviour
{
    Material roadMaterial;
    Material lampMaterial;
    Material treeMaterial;
    Material leafMaterial;
    Material lineMaterial;
    Material windowMaterial;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void CreateEnvironment()
    {
        if (FindObjectOfType<WorldEnvironmentBuilder>() != null)
            return;

        GameObject environment =
            new GameObject("NIRMAL City Environment");

        environment.AddComponent<WorldEnvironmentBuilder>();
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
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

        if (shader == null)
            return null;

        Material material = new Material(shader);
        material.color = color;
        return material;
    }

    void CreateMaterials()
    {
        roadMaterial = MakeMaterial(new Color(0.16f, 0.16f, 0.17f));
        lampMaterial = MakeMaterial(new Color(0.08f, 0.09f, 0.10f));
        treeMaterial = MakeMaterial(new Color(0.25f, 0.15f, 0.08f));
        leafMaterial = MakeMaterial(new Color(0.12f, 0.30f, 0.13f));
        lineMaterial = MakeMaterial(new Color(0.90f, 0.85f, 0.55f));
        windowMaterial = MakeMaterial(new Color(0.20f, 0.35f, 0.42f));
    }

    GameObject CreatePart(
        PrimitiveType type,
        string partName,
        Vector3 position,
        Vector3 scale,
        Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = partName;
        part.transform.position = position;
        part.transform.localScale = scale;

        Renderer renderer = part.GetComponent<Renderer>();

        if (renderer != null && material != null)
            renderer.material = material;

        return part;
    }

    void CreateStreetLights()
    {
        for (int z = -45; z <= 45; z += 15)
        {
            CreateLamp(new Vector3(-6f, 0f, z));
            CreateLamp(new Vector3(6f, 0f, z));
        }
    }

    void CreateLamp(Vector3 position)
    {
        CreatePart(
            PrimitiveType.Cylinder,
            "Street Light Pole",
            position + new Vector3(0f, 3f, 0f),
            new Vector3(0.12f, 3f, 0.12f),
            lampMaterial
        );

        CreatePart(
            PrimitiveType.Cube,
            "Street Light Arm",
            position + new Vector3(0.65f, 5.8f, 0f),
            new Vector3(1.4f, 0.10f, 0.12f),
            lampMaterial
        );

        GameObject bulb = CreatePart(
            PrimitiveType.Sphere,
            "Street Light Bulb",
            position + new Vector3(1.25f, 5.7f, 0f),
            new Vector3(0.30f, 0.20f, 0.30f),
            MakeMaterial(new Color(1f, 0.85f, 0.45f))
        );

        Light light = bulb.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.78f, 0.42f);
        light.range = 9f;
        light.intensity = 1.2f;
    }

    void CreateRoadMarkings()
    {
        for (int z = -48; z <= 48; z += 8)
        {
            CreatePart(
                PrimitiveType.Cube,
                "Road Center Marking",
                new Vector3(0f, 0.14f, z),
                new Vector3(0.22f, 0.025f, 3.5f),
                lineMaterial
            );
        }

        for (int x = -45; x <= 45; x += 8)
        {
            CreatePart(
                PrimitiveType.Cube,
                "Cross Road Marking",
                new Vector3(x, 0.14f, 0f),
                new Vector3(3.5f, 0.025f, 0.22f),
                lineMaterial
            );
        }
    }

    void CreateTrees()
    {
        for (int z = -40; z <= 40; z += 12)
        {
            CreateTree(new Vector3(-10f, 0f, z));
            CreateTree(new Vector3(10f, 0f, z));
        }
    }

    void CreateTree(Vector3 position)
    {
        CreatePart(
            PrimitiveType.Cylinder,
            "Tree Trunk",
            position + new Vector3(0f, 1.3f, 0f),
            new Vector3(0.35f, 1.3f, 0.35f),
            treeMaterial
        );

        CreatePart(
            PrimitiveType.Sphere,
            "Tree Leaves",
            position + new Vector3(0f, 3.1f, 0f),
            new Vector3(2.2f, 2.5f, 2.2f),
            leafMaterial
        );
    }

    void CreateRoadsideDetails()
    {
        for (int z = -35; z <= 35; z += 14)
        {
            CreatePart(
                PrimitiveType.Cube,
                "Roadside Barrier",
                new Vector3(-11.5f, 0.45f, z),
                new Vector3(0.35f, 0.9f, 5f),
                roadMaterial
            );

            CreatePart(
                PrimitiveType.Cube,
                "Roadside Barrier",
                new Vector3(11.5f, 0.45f, z),
                new Vector3(0.35f, 0.9f, 5f),
                roadMaterial
            );
        }
    }
}
