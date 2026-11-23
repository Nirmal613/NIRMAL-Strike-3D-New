
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2.5f;
    public float rotationSpeed = 8f;
    public float attackDistance = 2f;
    public float detectionDistance = 60f;

    [Header("Attack")]
    public float attackDamage = 10f;
    public float attackDelay = 1.5f;

    [Header("Target")]
    public string playerObjectName = "FPS Player";

    private Transform player;
    private PlayerHealth playerHealth;

    private float nextAttack;
    private bool isAttacking;

    void Start()
    {
        FindPlayer();
    }

    void Update()
    {
        if (IsGameEnded())
            return;

        if (player == null)
        {
            FindPlayer();
            return;
        }

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance > detectionDistance)
            return;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (distance > attackDistance)
        {
            isAttacking = false;

            Vector3 targetPosition = new Vector3(
                player.position.x,
                transform.position.y,
                player.position.z
            );

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );
        }
        else
        {
            isAttacking = true;

            if (Time.time >= nextAttack)
                AttackPlayer();
        }
    }

    void FindPlayer()
    {
        GameObject target = GameObject.Find(playerObjectName);

        if (target == null)
            return;

        player = target.transform;

        playerHealth =
            target.GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {
            playerHealth =
                target.GetComponentInParent<PlayerHealth>();
        }
    }

    void AttackPlayer()
    {
        if (playerHealth == null)
        {
            FindPlayer();
            return;
        }

        nextAttack = Time.time + attackDelay;

        playerHealth.TakeDamage(attackDamage);

        Debug.Log(
            gameObject.name +
            " ATTACKED PLAYER | DAMAGE: " +
            attackDamage
        );
    }

    bool IsGameEnded()
    {
        return GameManager.Instance != null &&
               GameManager.Instance.gameEnded;
    }
}
