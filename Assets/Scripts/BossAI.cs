using UnityEngine;

public class BossAI : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float attackDistance = 3f;
    public float attackDamage = 25f;
    public float attackCooldown = 2f;

    private Transform player;
    private float nextAttackTime;

    void Start()
    {
        GameObject target =
            GameObject.FindGameObjectWithTag("Player");

        if (target != null)
            player = target.transform;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        Vector3 direction =
            player.position - transform.position;

        direction.y = 0;

        if (direction.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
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
        if (player == null) return;

        player.gameObject.SendMessage(
            "TakeDamage",
            attackDamage,
            SendMessageOptions.DontRequireReceiver
        );
    }
}
