using UnityEngine;

public class SafeZoneSystem : MonoBehaviour
{
    public static SafeZoneSystem Instance;
    public Transform player;
    public float zoneRadius = 100f;
    public float shrinkSpeed = 0.5f;
    public float minimumRadius = 15f;
    public float outsideDamage = 5f;
    public float damageInterval = 1f;

    float nextDamage;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (player == null && PlayerHealth.Instance != null)
            player = PlayerHealth.Instance.transform;
    }

    void Update()
    {
        if (Time.timeScale <= 0f) return;

        zoneRadius = Mathf.Max(minimumRadius,
            zoneRadius - shrinkSpeed * Time.deltaTime);

        if (player == null) return;

        if (Vector3.Distance(transform.position, player.position) > zoneRadius &&
            Time.time >= nextDamage)
        {
            if (ArmorSystem.Instance != null)
                ArmorSystem.Instance.TakeDamage(outsideDamage);
            else if (PlayerHealth.Instance != null)
                PlayerHealth.Instance.TakeDamage(outsideDamage);

            nextDamage = Time.time + damageInterval;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, zoneRadius);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
