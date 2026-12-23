using UnityEngine;

// Procedural third-person soldier with lightweight runtime locomotion animation.\n// Animation is intentionally code-driven to avoid large rig assets on mobile.
public class PlayerAvatarVisual : MonoBehaviour
{
    Material uniform, vest, skin, dark, metal;
    Transform leftLeg, rightLeg, leftArm, rightArm, torso;
    Vector3 lastPosition;
    float gait;

    void Awake()
    {
        uniform = Make(new Color(0.19f, 0.23f, 0.20f), 0.05f, 0.28f);
        vest = Make(new Color(0.10f, 0.12f, 0.11f), 0.25f, 0.42f);
        skin = Make(new Color(0.62f, 0.43f, 0.31f), 0f, 0.25f);
        dark = Make(new Color(0.035f, 0.04f, 0.045f), 0.15f, 0.3f);
        metal = Make(new Color(0.16f, 0.18f, 0.19f), 0.8f, 0.65f);
        Build();
        lastPosition = transform.position;
    }

    Material Make(Color c, float metallic, float smooth)
    {
        Shader s = Shader.Find("Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find("Standard");
        if (s == null) s = Shader.Find("Unlit/Color");
        if (s == null) return null;
        Material m = new Material(s);
        m.color = c;
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
        return m;
    }

    GameObject Part(PrimitiveType type, string n, Transform parent,
        Vector3 p, Vector3 scale, Material mat, Vector3 rot)
    {
        GameObject o = GameObject.CreatePrimitive(type);
        o.name = n;
        o.transform.SetParent(parent, false);
        o.transform.localPosition = p;
        o.transform.localScale = scale;
        o.transform.localRotation = Quaternion.Euler(rot);
        Collider c = o.GetComponent<Collider>();
        if (c != null) Destroy(c);
        Renderer r = o.GetComponent<Renderer>();
        if (r != null && mat != null) r.sharedMaterial = mat;
        return o;
    }

    Transform MakeLimb(string name, Vector3 pivotPosition, float length,
        Vector3 scale, Material material, float initialAngle)
    {
        GameObject pivot = new GameObject(name + " Pivot");
        pivot.transform.SetParent(transform, false);
        pivot.transform.localPosition = pivotPosition;
        Part(PrimitiveType.Capsule, name, pivot.transform,
            new Vector3(0f, -length * 0.5f, 0f),
            new Vector3(scale.x, length * 0.5f, scale.z),
            material, Vector3.zero);
        return pivot.transform;
    }

    void Build()
    {
        torso = Part(PrimitiveType.Capsule, "Armoured torso", transform,
            new Vector3(0,1.12f,0), new Vector3(.72f,.55f,.38f),
            uniform, Vector3.zero).transform;

        Part(PrimitiveType.Cube, "Tactical vest", transform,
            new Vector3(0,1.22f,.16f), new Vector3(.62f,.58f,.18f),
            vest, Vector3.zero);
        Part(PrimitiveType.Cube, "Chest plate", transform,
            new Vector3(0,1.34f,.255f), new Vector3(.42f,.27f,.035f),
            dark, Vector3.zero);

        Part(PrimitiveType.Sphere, "Player head", transform,
            new Vector3(0,1.88f,0), new Vector3(.34f,.38f,.32f),
            skin, Vector3.zero);
        Part(PrimitiveType.Sphere, "Combat helmet", transform,
            new Vector3(0,2.04f,0), new Vector3(.39f,.22f,.37f),
            dark, Vector3.zero);
        Part(PrimitiveType.Cube, "Helmet front rim", transform,
            new Vector3(0,1.99f,.18f), new Vector3(.34f,.045f,.16f),
            vest, Vector3.zero);

        leftArm = MakeLimb("Left arm", new Vector3(-.43f,1.38f,.12f),
            .56f, new Vector3(.22f,.42f,.22f), uniform, -12f);
        rightArm = MakeLimb("Right arm", new Vector3(.43f,1.38f,.12f),
            .56f, new Vector3(.22f,.42f,.22f), uniform, 12f);

        leftLeg = MakeLimb("Left leg", new Vector3(-.19f,.78f,0),
            .68f, new Vector3(.26f,.52f,.27f), uniform, 0f);
        rightLeg = MakeLimb("Right leg", new Vector3(.19f,.78f,0),
            .68f, new Vector3(.26f,.52f,.27f), uniform, 0f);

        Part(PrimitiveType.Cube, "Left boot", transform,
            new Vector3(-.19f,.12f,.08f), new Vector3(.28f,.18f,.4f),
            dark, Vector3.zero);
        Part(PrimitiveType.Cube, "Right boot", transform,
            new Vector3(.19f,.12f,.08f), new Vector3(.28f,.18f,.4f),
            dark, Vector3.zero);
        Part(PrimitiveType.Cube, "Backpack", transform,
            new Vector3(0,1.2f,-.25f), new Vector3(.4f,.52f,.2f),
            vest, Vector3.zero);

        // Utility pouches and shoulder protection add definition to the silhouette.
        Part(PrimitiveType.Cube, "Left ammo pouch", transform,
            new Vector3(-.23f,.98f,.25f), new Vector3(.16f,.19f,.12f),
            dark, Vector3.zero);
        Part(PrimitiveType.Cube, "Right ammo pouch", transform,
            new Vector3(.23f,.98f,.25f), new Vector3(.16f,.19f,.12f),
            dark, Vector3.zero);
        Part(PrimitiveType.Sphere, "Left shoulder pad", transform,
            new Vector3(-.43f,1.43f,.08f), new Vector3(.27f,.20f,.25f),
            vest, Vector3.zero);
        Part(PrimitiveType.Sphere, "Right shoulder pad", transform,
            new Vector3(.43f,1.43f,.08f), new Vector3(.27f,.20f,.25f),
            vest, Vector3.zero);

        Part(PrimitiveType.Cube, "Rifle receiver", transform,
            new Vector3(.22f,1.35f,.48f), new Vector3(.12f,.14f,.55f),
            dark, new Vector3(0,8,0));
        Part(PrimitiveType.Cylinder, "Rifle barrel", transform,
            new Vector3(.22f,1.36f,.82f), new Vector3(.035f,.22f,.035f),
            metal, new Vector3(90,0,0));
        Part(PrimitiveType.Cube, "Rifle stock", transform,
            new Vector3(.22f,1.35f,.18f), new Vector3(.12f,.13f,.28f),
            vest, Vector3.zero);
        Part(PrimitiveType.Cube, "Rifle magazine", transform,
            new Vector3(.22f,1.23f,.48f), new Vector3(.09f,.22f,.13f),
            metal, new Vector3(8,0,0));
    }

    void LateUpdate()
    {
        if (leftLeg == null || rightLeg == null) return;

        Vector3 delta = transform.position - lastPosition;
        lastPosition = transform.position;
        float speed = new Vector2(delta.x, delta.z).magnitude /
            Mathf.Max(Time.deltaTime, 0.0001f);
        float moveAmount = Mathf.Clamp01(speed / 3.8f);

        if (moveAmount > 0.05f && Time.timeScale > 0f)
            gait += Time.deltaTime * Mathf.Lerp(5f, 10f, moveAmount);

        float swing = Mathf.Sin(gait) * 32f * moveAmount;
        float opposite = Mathf.Sin(gait + Mathf.PI) * 32f * moveAmount;
        leftLeg.localRotation = Quaternion.Euler(swing, 0f, 0f);
        rightLeg.localRotation = Quaternion.Euler(opposite, 0f, 0f);

        // Keep the rifle-ready arms steady while adding subtle movement response.
        float armBob = Mathf.Sin(gait * 2f) * 2.5f * moveAmount;
        leftArm.localRotation = Quaternion.Euler(-8f + armBob, 0f, -8f);
        rightArm.localRotation = Quaternion.Euler(-10f - armBob, 0f, 8f);
        if (torso != null)
        {
            Vector3 p = torso.localPosition;
            p.y = 1.12f + Mathf.Abs(Mathf.Sin(gait * 2f)) * .035f * moveAmount;
            torso.localPosition = p;
        }
    }
}