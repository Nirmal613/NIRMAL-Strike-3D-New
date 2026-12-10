
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2.8f;
    public float rotationSpeed = 7f;
    public float attackDistance = 2.2f;
    public float detectionDistance = 65f;

    [Header("Attack")]
    public float attackDamage = 10f;
    public float attackDelay = 1.5f;

    [Header("Target")]
    public string playerObjectName = "FPS Player";

    private Transform player;
    private PlayerHealth playerHealth;
    private float nextAttackTime;

    public bool IsMoving { get; private set; }

    void Start()
    {
        FindPlayer();
    }

    void Update()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.gameEnded)
        {
            IsMoving = false;
            return;
        }

        if (player == null)
        {
            FindPlayer();
            return;
        }

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance > detectionDistance)
        {
            IsMoving = false;
            return;
        }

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
            IsMoving = true;

            Vector3 movement = direction.normalized;

            transform.position +=
                movement * moveSpeed * Time.deltaTime;
        }
        else
        {
            IsMoving = false;

            if (Time.time >= nextAttackTime)
                AttackPlayer();
        }
    }

    void FindPlayer()
    {
        GameObject target = GameObject.Find(playerObjectName);

        if (target == null)
            return;

        player = target.transform;

        playerHealth = target.GetComponent<PlayerHealth>();

        if (playerHealth == null)
            playerHealth = target.GetComponentInParent<PlayerHealth>();
    }

    void AttackPlayer()
    {
        if (playerHealth == null)
        {
            FindPlayer();
            return;
        }

        nextAttackTime = Time.time +
            Mathf.Max(0.2f, attackDelay);

        playerHealth.TakeDamage(
            Mathf.Max(0f, attackDamage)
        );
    }

    public void SetTarget(Transform target)
    {
        player = target;

        playerHealth = target != null
            ? target.GetComponent<PlayerHealth>()
            : null;
    }
}
