
using UnityEngine;

public class GrenadeSystem : MonoBehaviour
{
    public static GrenadeSystem Instance { get; private set; }

    [Header("Grenade Settings")]
    public GameObject grenadePrefab;
    public Transform throwPoint;

    [Header("Grenade Inventory")]
    [Min(0)] public int grenadeCount = 3;

    [Header("Throw Settings")]
    public float throwForce = 15f;
    public float explosionRadius = 8f;
    public int explosionDamage = 100;
    public float explosionDelay = 3f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void AddGrenades(int amount)
    {
        if (amount <= 0)
            return;

        grenadeCount += amount;

        Debug.Log("GRENADES COLLECTED: " + grenadeCount);
    }

    public void ThrowGrenade()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
            return;

        if (grenadeCount <= 0)
        {
            Debug.Log("NO GRENADES LEFT!");
            return;
        }

        if (grenadePrefab == null || throwPoint == null)
        {
            Debug.LogWarning("Grenade Prefab or Throw Point missing!");
            return;
        }

        GameObject grenade = Instantiate(
            grenadePrefab,
            throwPoint.position,
            throwPoint.rotation
        );

        Rigidbody rb = grenade.GetComponent<Rigidbody>();

        if (rb == null)
            rb = grenade.AddComponent<Rigidbody>();

        rb.AddForce(
            throwPoint.forward * throwForce +
            Vector3.up * 4f,
            ForceMode.Impulse
        );

        GrenadeProjectile projectile =
            grenade.GetComponent<GrenadeProjectile>();

        if (projectile == null)
            projectile = grenade.AddComponent<GrenadeProjectile>();

        projectile.Initialize(
            explosionDelay,
            explosionRadius,
            explosionDamage
        );

        grenadeCount--;

        Debug.Log("GRENADES LEFT: " + grenadeCount);
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}

public class GrenadeProjectile : MonoBehaviour
{
    private float delay;
    private float radius;
    private int damage;
    private bool initialized;
    private bool exploded;

    public void Initialize(
        float explosionDelay,
        float explosionRadius,
        int explosionDamage)
    {
        delay = explosionDelay;
        radius = explosionRadius;
        damage = explosionDamage;
        initialized = true;

        Invoke(nameof(Explode), delay);
    }

    void Explode()
    {
        if (exploded || !initialized)
            return;

        exploded = true;

        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            radius
        );

        foreach (Collider hit in hits)
        {
            EnemyHealth enemy =
                hit.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
                enemy.TakeDamage(damage);
        }

        GameObject effect = GameObject.CreatePrimitive(
            PrimitiveType.Sphere
        );

        effect.name = "Grenade Explosion";
        effect.transform.position = transform.position;
        effect.transform.localScale =
            Vector3.one * radius * 2f;

        Renderer rend = effect.GetComponent<Renderer>();

        if (rend != null)
            rend.material.color =
                new Color(1f, 0.3f, 0f, 0.5f);

        Collider col = effect.GetComponent<Collider>();

        if (col != null)
            Destroy(col);

        Destroy(effect, 0.35f);
        Destroy(gameObject);
    }
}
