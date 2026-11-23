using UnityEngine;

public class SafeZoneSystem : MonoBehaviour
{
    public static SafeZoneSystem Instance;

    public Transform player;

    public float zoneRadius = 100f;
    public float shrinkSpeed = 1f;
    public float minimumRadius = 10f;

    public float damageOutsideZone = 5f;
    public float damageInterval = 1f;

    private float nextDamageTime;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (player == null)
        {
            GameObject target =
                GameObject.FindGameObjectWithTag("Player");

            if (target != null)
                player = target.transform;
        }
    }

    void Update()
    {
        zoneRadius = Mathf.Max(
            minimumRadius,
            zoneRadius - shrinkSpeed * Time.deltaTime
        );

        if (player == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance > zoneRadius &&
            Time.time >= nextDamageTime)
        {
            player.gameObject.SendMessage(
                "TakeDamage",
                damageOutsideZone,
                SendMessageOptions.DontRequireReceiver
            );

            nextDamageTime = Time.time + damageInterval;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, zoneRadius);
    }
}
