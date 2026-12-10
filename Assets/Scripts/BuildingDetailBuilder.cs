using UnityEngine;
using System.Collections;

public class BuildingDetailBuilder : MonoBehaviour
{
    Material glass, frame, door, roof;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void CreateBuilder()
    {
        if (FindObjectOfType<BuildingDetailBuilder>() != null)
            return;

        new GameObject("NIRMAL Building Details")
            .AddComponent<BuildingDetailBuilder>();
    }

    IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(1f);

        glass = MakeMaterial(new Color(0.12f, 0.30f, 0.42f));
        frame = MakeMaterial(new Color(0.08f, 0.09f, 0.11f));
        door = MakeMaterial(new Color(0.22f, 0.12f, 0.07f));
        roof = MakeMaterial(new Color(0.18f, 0.19f, 0.21f));

        GameObject[] objects = FindObjectsOfType<GameObject>();

        foreach (GameObject building in objects)
        {
            if (building != null && building.name == "City Building")
                AddDetails(building);
        }
    }

    Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return null;

        Material mat = new Material(shader);
        mat.color = color;
        return mat;
    }

    void AddDetails(GameObject building)
    {
        Vector3 size = building.transform.localScale;
        Vector3 center = building.transform.position;

        Transform root = new GameObject("Building Facade Details").transform;
        root.SetParent(building.transform, true);

        int floors = Mathf.Clamp(
            Mathf.FloorToInt(size.y / 3.2f), 2, 7);

        for (int floor = 0; floor < floors; floor++)
        {
            float y = center.y - size.y / 2f + 1.8f
                + floor * (size.y - 2.2f) / floors;

            for (int col = 0; col < 3; col++)
            {
                float x = center.x + (col - 1) * size.x * 0.27f;

                Window(root,
                    new Vector3(x, y, center.z - size.z / 2f - 0.04f),
                    new Vector3(size.x * 0.16f, 1.15f, 0.08f));

                float z = center.z + (col - 1) * size.z * 0.27f;

                Window(root,
                    new Vector3(center.x + size.x / 2f + 0.04f, y, z),
                    new Vector3(0.08f, 1.15f, size.z * 0.16f));
            }
        }

        Part(root, "Entrance Door",
            new Vector3(center.x,
                center.y - size.y / 2f + 1.05f,
                center.z - size.z / 2f - 0.06f),
            new Vector3(1.35f, 2.1f, 0.12f), door);

        Part(root, "Roof Front Rim",
            new Vector3(center.x,
                center.y + size.y / 2f + 0.08f,
                center.z - size.z / 2f),
            new Vector3(size.x + 0.3f, 0.16f, 0.22f), roof);

        Part(root, "Roof Side Rim",
            new Vector3(center.x + size.x / 2f,
                center.y + size.y / 2f + 0.08f,
                center.z),
            new Vector3(0.22f, 0.16f, size.z + 0.3f), roof);
    }

    void Window(Transform root, Vector3 pos, Vector3 size)
    {
        Part(root, "Window Frame", pos,
            size + new Vector3(0.12f, 0.12f, 0f), frame);

        Part(root, "Blue Glass", pos + new Vector3(0f, 0f, 0.045f),
            size * 0.78f, glass);
    }

    void Part(Transform root, string name, Vector3 pos,
        Vector3 scale, Material mat)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = pos;
        obj.transform.localScale = scale;
        obj.transform.SetParent(root, true);

        Collider col = obj.GetComponent<Collider>();
        if (col != null) Destroy(col);

        Renderer rend = obj.GetComponent<Renderer>();
        if (rend != null && mat != null)
            rend.material = mat;
    }
}
