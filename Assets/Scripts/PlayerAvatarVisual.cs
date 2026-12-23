using UnityEngine;

public class PlayerAvatarVisual : MonoBehaviour
{
    Material uniform, vest, skin, dark, metal;

    void Awake()
    {
        uniform = Make(new Color(0.19f, 0.23f, 0.20f), 0.05f, 0.28f);
        vest = Make(new Color(0.10f, 0.12f, 0.11f), 0.25f, 0.42f);
        skin = Make(new Color(0.62f, 0.43f, 0.31f), 0f, 0.25f);
        dark = Make(new Color(0.035f, 0.04f, 0.045f), 0.15f, 0.3f);
        metal = Make(new Color(0.16f, 0.18f, 0.19f), 0.8f, 0.65f);
        Build();
    }

    Material Make(Color c, float metallic, float smooth)
    {
        // Prefer URP, then a built-in Android-safe fallback.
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

    void Part(PrimitiveType type, string n, Vector3 p, Vector3 scale, Material mat, Vector3 rot)
    {
        GameObject o = GameObject.CreatePrimitive(type);
        o.name = n;
        o.transform.SetParent(transform, false);
        o.transform.localPosition = p;
        o.transform.localScale = scale;
        o.transform.localRotation = Quaternion.Euler(rot);
        Collider c = o.GetComponent<Collider>();
        if (c != null) Destroy(c);
        Renderer r = o.GetComponent<Renderer>();
        if (r != null && mat != null) r.material = mat;
    }

    void Build()
    {
        Part(PrimitiveType.Capsule, "Player torso", new Vector3(0,1.12f,0), new Vector3(.72f,.55f,.38f), uniform, Vector3.zero);
        Part(PrimitiveType.Cube, "Tactical vest", new Vector3(0,1.22f,.16f), new Vector3(.62f,.58f,.18f), vest, Vector3.zero);
        Part(PrimitiveType.Sphere, "Player head", new Vector3(0,1.88f,0), new Vector3(.34f,.38f,.32f), skin, Vector3.zero);
        Part(PrimitiveType.Sphere, "Combat helmet", new Vector3(0,2.04f,0), new Vector3(.39f,.22f,.37f), dark, Vector3.zero);
        Part(PrimitiveType.Capsule, "Left arm", new Vector3(-.43f,1.18f,.13f), new Vector3(.22f,.42f,.22f), uniform, new Vector3(0,0,-12));
        Part(PrimitiveType.Capsule, "Right arm", new Vector3(.43f,1.18f,.13f), new Vector3(.22f,.42f,.22f), uniform, new Vector3(0,0,12));
        Part(PrimitiveType.Capsule, "Left leg", new Vector3(-.19f,.48f,0), new Vector3(.26f,.52f,.27f), uniform, Vector3.zero);
        Part(PrimitiveType.Capsule, "Right leg", new Vector3(.19f,.48f,0), new Vector3(.26f,.52f,.27f), uniform, Vector3.zero);
        Part(PrimitiveType.Cube, "Left boot", new Vector3(-.19f,.12f,.08f), new Vector3(.28f,.18f,.4f), dark, Vector3.zero);
        Part(PrimitiveType.Cube, "Right boot", new Vector3(.19f,.12f,.08f), new Vector3(.28f,.18f,.4f), dark, Vector3.zero);
        Part(PrimitiveType.Cube, "Backpack", new Vector3(0,1.2f,-.25f), new Vector3(.4f,.52f,.2f), vest, Vector3.zero);
        Part(PrimitiveType.Cube, "Rifle receiver", new Vector3(.22f,1.35f,.48f), new Vector3(.12f,.14f,.55f), dark, new Vector3(0,8,0));
        Part(PrimitiveType.Cylinder, "Rifle barrel", new Vector3(.22f,1.36f,.82f), new Vector3(.035f,.22f,.035f), metal, new Vector3(90,0,0));
        Part(PrimitiveType.Cube, "Rifle stock", new Vector3(.22f,1.35f,.18f), new Vector3(.12f,.13f,.28f), vest, Vector3.zero);
    }
}