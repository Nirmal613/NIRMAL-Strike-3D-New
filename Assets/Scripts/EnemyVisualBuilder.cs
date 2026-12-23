using UnityEngine;

public class EnemyVisualBuilder : MonoBehaviour
{
    public Transform leftArmPivot;
    public Transform rightArmPivot;

    private Material uniformMaterial;
    private Material vestMaterial;
    private Material skinMaterial;
    private Material darkMaterial;
    private Material helmetMaterial;

    void Awake()
    {
        CreateMaterials();
        BuildSoldier();
    }

    void CreateMaterials()
    {
        uniformMaterial = MakeMaterial(new Color(0.22f, 0.28f, 0.20f));
        vestMaterial = MakeMaterial(new Color(0.12f, 0.15f, 0.12f));
        skinMaterial = MakeMaterial(new Color(0.55f, 0.37f, 0.25f));
        darkMaterial = MakeMaterial(new Color(0.045f, 0.05f, 0.05f));
        helmetMaterial = MakeMaterial(new Color(0.16f, 0.20f, 0.14f));
    }

    Material MakeMaterial(Color color)
    {
        // Prefer URP, then built-in shaders supported on Android.
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");

        if (shader == null)
            return null;

        Material material = new Material(shader);
        material.color = color;
        return material;
    }

    GameObject CreatePart(
        PrimitiveType type,
        string partName,
        Transform parent,
        Vector3 position,
        Vector3 scale,
        Material material,
        Vector3 rotation)
    {
        GameObject part = GameObject.CreatePrimitive(type);

        part.name = partName;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.transform.localRotation = Quaternion.Euler(rotation);

        Collider partCollider = part.GetComponent<Collider>();

        if (partCollider != null)
            Destroy(partCollider);

        Renderer renderer = part.GetComponent<Renderer>();

        if (renderer != null && material != null)
            renderer.material = material;

        return part;
    }

    void BuildSoldier()
    {
        Transform root = transform;

        // Body and armor
        CreatePart(
            PrimitiveType.Capsule, "Soldier Body",
            root, new Vector3(0, 1.18f, 0),
            new Vector3(0.72f, 0.55f, 0.38f),
            uniformMaterial, Vector3.zero
        );

        CreatePart(
            PrimitiveType.Cube, "Tactical Vest",
            root, new Vector3(0, 1.27f, 0.19f),
            new Vector3(0.65f, 0.65f, 0.20f),
            vestMaterial, Vector3.zero
        );

        // Head
        CreatePart(
            PrimitiveType.Sphere, "Soldier Head",
            root, new Vector3(0, 1.91f, 0.02f),
            new Vector3(0.34f, 0.38f, 0.32f),
            skinMaterial, Vector3.zero
        );

        CreatePart(
            PrimitiveType.Sphere, "Combat Helmet",
            root, new Vector3(0, 2.08f, 0.02f),
            new Vector3(0.39f, 0.23f, 0.37f),
            helmetMaterial, Vector3.zero
        );

        CreatePart(
            PrimitiveType.Cube, "Helmet Front Rim",
            root, new Vector3(0, 2.01f, 0.22f),
            new Vector3(0.38f, 0.055f, 0.12f),
            darkMaterial, Vector3.zero
        );

        // Shoulder pads
        CreatePart(
            PrimitiveType.Sphere, "Left Shoulder Armor",
            root, new Vector3(-0.43f, 1.48f, 0),
            new Vector3(0.30f, 0.28f, 0.34f),
            vestMaterial, Vector3.zero
        );

        CreatePart(
            PrimitiveType.Sphere, "Right Shoulder Armor",
            root, new Vector3(0.43f, 1.48f, 0),
            new Vector3(0.30f, 0.28f, 0.34f),
            vestMaterial, Vector3.zero
        );

        // Arm pivots
        leftArmPivot = new GameObject("Left Arm Pivot").transform;
        leftArmPivot.SetParent(root, false);
        leftArmPivot.localPosition = new Vector3(-0.43f, 1.48f, 0);

        rightArmPivot = new GameObject("Right Arm Pivot").transform;
        rightArmPivot.SetParent(root, false);
        rightArmPivot.localPosition = new Vector3(0.43f, 1.48f, 0);

        CreatePart(
            PrimitiveType.Capsule, "Left Arm",
            leftArmPivot, new Vector3(0, -0.28f, 0),
            new Vector3(0.23f, 0.42f, 0.23f),
            uniformMaterial, new Vector3(0, 0, -12)
        );

        CreatePart(
            PrimitiveType.Capsule, "Right Arm",
            rightArmPivot, new Vector3(0, -0.28f, 0),
            new Vector3(0.23f, 0.42f, 0.23f),
            uniformMaterial, new Vector3(0, 0, 12)
        );

        // Legs
        CreatePart(
            PrimitiveType.Capsule, "Left Leg",
            root, new Vector3(-0.20f, 0.48f, 0),
            new Vector3(0.27f, 0.52f, 0.29f),
            uniformMaterial, Vector3.zero
        );

        CreatePart(
            PrimitiveType.Capsule, "Right Leg",
            root, new Vector3(0.20f, 0.48f, 0),
            new Vector3(0.27f, 0.52f, 0.29f),
            uniformMaterial, Vector3.zero
        );

        // Boots
        CreatePart(
            PrimitiveType.Cube, "Left Combat Boot",
            root, new Vector3(-0.20f, 0.12f, 0.09f),
            new Vector3(0.29f, 0.20f, 0.43f),
            darkMaterial, Vector3.zero
        );

        CreatePart(
            PrimitiveType.Cube, "Right Combat Boot",
            root, new Vector3(0.20f, 0.12f, 0.09f),
            new Vector3(0.29f, 0.20f, 0.43f),
            darkMaterial, Vector3.zero
        );

        // Pouches and backpack
        for (int i = 0; i < 3; i++)
        {
            CreatePart(
                PrimitiveType.Cube, "Ammo Pouch",
                root,
                new Vector3(-0.20f + i * 0.20f, 1.12f, 0.32f),
                new Vector3(0.13f, 0.17f, 0.10f),
                darkMaterial, Vector3.zero
            );
        }

        CreatePart(
            PrimitiveType.Cube, "Soldier Backpack",
            root, new Vector3(0, 1.28f, -0.27f),
            new Vector3(0.43f, 0.55f, 0.23f),
            vestMaterial, Vector3.zero
        );

        // Rifle held in front
        CreatePart(
            PrimitiveType.Cube, "Soldier Rifle",
            root, new Vector3(0.30f, 1.35f, 0.42f),
            new Vector3(0.10f, 0.12f, 0.72f),
            darkMaterial, new Vector3(0, 8, 0)
        );
    }

    void Update()
    {
        if (leftArmPivot == null || rightArmPivot == null)
            return;

        EnemyAI ai = GetComponent<EnemyAI>();

        bool moving = ai != null && ai.IsMoving;

        float swing = moving
            ? Mathf.Sin(Time.time * 8f) * 18f
            : 0f;

        leftArmPivot.localRotation =
            Quaternion.Euler(swing, 0, 0);

        rightArmPivot.localRotation =
            Quaternion.Euler(-swing, 0, 0);
    }
}
