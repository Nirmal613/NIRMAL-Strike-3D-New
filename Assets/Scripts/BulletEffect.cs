using UnityEngine;

public class BulletEffect : MonoBehaviour
{
    public float lifetime = 2f;
    public float effectSize = 0.15f;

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

        impact.transform.position = position;
        impact.transform.localScale =
            Vector3.one * 0.12f;

        Renderer rend = impact.GetComponent<Renderer>();

        if (rend != null)
            rend.material.color = Color.yellow;

        Collider col = impact.GetComponent<Collider>();

        if (col != null)
            Destroy(col);

        Destroy(impact, 0.3f);
    }
}
