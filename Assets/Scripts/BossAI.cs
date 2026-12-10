using UnityEngine;

public class BossAI : MonoBehaviour
{
    public float moveSpeed = 2.8f;
    public float attackDistance = 3f;
    public float attackDamage = 25f;
    public float attackCooldown = 2f;
    public float rotationSpeed = 5f;

    private Transform player;
    private float nextAttackTime;
    private BossHealth bossHealth;

    void Start()
    {
        bossHealth = GetComponent<BossHealth>();
        FindPlayer();
    }

    void FindPlayer()
    {
        if (PlayerHealth.Instance != null)
        {
            player = PlayerHealth.Instance.transform;
            return;
        }

        GameObject target = GameObject.FindGameObjectWithTag("Player");

        if (target != null)
            player = target.transform;
    }

    void Update()
    {
        if (bossHealth != null && bossHealth.isDead)
            return;

        if (player == null)
        {
            FindPlayer();
            return;
        }

        if (PlayerHealth.Instance != null &&
            PlayerHealth.Instance.IsDead)
            return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (distance > attackDistance)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                player.position,
                moveSpeed * Time.deltaTime
            );
        }
        else if (Time.time >= nextAttackTime)
        {
            AttackPlayer();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void AttackPlayer()
    {
        if (PlayerHealth.Instance != null)
            PlayerHealth.Instance.TakeDamage(attackDamage);
    }
}
