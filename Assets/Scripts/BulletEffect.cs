using UnityEngine;

public class BulletEffect : MonoBehaviour
{
    public float lifetime = 2f;
    public float effectSize = 0.12f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public static void CreateImpact(Vector3 position, Vector3 normal)
    {
        GameObject impact = GameObject.CreatePrimitive(
            PrimitiveType.Sphere
        );

        impact.name = "Bullet Impact";
        impact.transform.position = position + normal * 0.01f;
        impact.transform.localScale = Vector3.one * 0.12f;

        Renderer renderer = impact.GetComponent<Renderer>();

        if (renderer != null)
        {
            Material material = new Material(
                Shader.Find("Standard")
            );

            material.color = new Color(0.08f, 0.07f, 0.06f);
            renderer.material = material;
        }

        Collider collider = impact.GetComponent<Collider>();

        if (collider != null)
            Destroy(collider);

        Destroy(impact, 3f);
    }
}
