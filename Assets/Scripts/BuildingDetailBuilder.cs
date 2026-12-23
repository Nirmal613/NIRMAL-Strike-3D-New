
using UnityEngine;
using System.Collections;

public class BuildingDetailBuilder : MonoBehaviour
{
    Material glass;
    Material frame;
    Material door;
    Material roof;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void CreateBuilder()
    {
        if (FindObjectOfType<BuildingDetailBuilder>() != null) return;

        new GameObject("NIRMAL Building Details")
            .AddComponent<BuildingDetailBuilder>();
    }

    IEnumerator Start()
    {
        // Wait for the bootstrap to create all buildings.
        yield return new WaitForSecondsRealtime(1.5f);

        glass = MakeMaterial(new Color(0.10f, 0.28f, 0.42f));
        frame = MakeMaterial(new Color(0.06f, 0.07f, 0.09f));
        door = MakeMaterial(new Color(0.20f, 0.11f, 0.06f));
        roof = MakeMaterial(new Color(0.15f, 0.16f, 0.18f));

        GameObject[] objects = FindObjectsOfType<GameObject>();

        foreach (GameObject building in objects)
        {
            if (building != null && building.name == "City Building" &&
                building.transform.Find("Facade Details") == null)
            {
                AddDetails(building);
            }
        }
    }

    Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return null;

        Material m = new Material(shader);
        m.color = color;
        return m;
    }

    void AddDetails(GameObject building)
    {
        Vector3 size = building.transform.localScale;

        Transform root = new GameObject("Facade Details").transform;
        root.SetParent(building.transform, false);
        root.localPosition = Vector3.zero;
        root.localRotation = Quaternion.identity;
        root.localScale = Vector3.one;

        int floors = Mathf.Clamp(
            Mathf.FloorToInt(size.y / 3.2f), 2, 7);

        float floorSpacing = size.y / floors;

        for (int floor = 0; floor < floors; floor++)
        {
            float y = -size.y / 2f +
                floorSpacing * floor + floorSpacing * 0.55f;

            for (int col = 0; col < 3; col++)
            {
                float x = (col - 1) * size.x * 0.27f;

                AddWindow(root,
                    new Vector3(x, y, -size.z / 2f - 0.045f),
                    new Vector3(size.x * 0.16f, 1.15f, 0.08f));

                float z = (col - 1) * size.z * 0.27f;

                AddWindow(root,
                    new Vector3(size.x / 2f + 0.045f, y, z),
                    new Vector3(0.08f, 1.15f, size.z * 0.16f));
            }
        }

        AddPart(root, "Building Entrance",
            new Vector3(0f, -size.y / 2f + 1.05f,
                -size.z / 2f - 0.06f),
            new Vector3(1.35f, 2.1f, 0.12f), door);

        AddPart(root, "Roof Front Rim",
            new Vector3(0f, size.y / 2f + 0.08f,
                -size.z / 2f),
            new Vector3(size.x + 0.3f, 0.16f, 0.22f), roof);

        AddPart(root, "Roof Side Rim",
            new Vector3(size.x / 2f, size.y / 2f + 0.08f, 0f),
            new Vector3(0.22f, 0.16f, size.z + 0.3f), roof);

        AddPart(root, "Roof Top Panel",
            new Vector3(0f, size.y / 2f + 0.03f, 0f),
            new Vector3(size.x * 0.75f, 0.06f, size.z * 0.75f), roof);
    }

    void AddWindow(Transform root, Vector3 position, Vector3 size)
    {
        AddPart(root, "Window Frame", position,
            size + new Vector3(0.12f, 0.12f, 0f), frame);

        AddPart(root, "Blue Glass",
            position + new Vector3(0f, 0f, 0.045f),
            size * 0.78f, glass);
    }

    void AddPart(Transform root, string partName,
        Vector3 localPosition, Vector3 scale, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = partName;
        obj.transform.SetParent(root, false);
        obj.transform.localPosition = localPosition;
        obj.transform.localRotation = Quaternion.identity;
        obj.transform.localScale = scale;

        Collider c = obj.GetComponent<Collider>();
        if (c != null) Destroy(c);

        Renderer r = obj.GetComponent<Renderer>();
        if (r != null && material != null) r.material = material;
    }
}
