
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2.8f;
    public float rotationSpeed = 7f;
    public float attackDistance = 2.2f;
    public float detectionDistance = 65f;

    [Header("Obstacle Avoidance")]
    public float obstacleCheckDistance = 2.2f;
    public float obstacleCheckRadius = 0.32f;

    [Header("Attack")]
    public float attackDamage = 10f;
    public float attackDelay = 1.5f;

    [Header("Target")]
    public string playerObjectName = "Third Person Player";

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

        if (distance <= attackDistance && HasLineOfSight())
        {
            IsMoving = false;

            FaceTarget(direction);

            if (Time.time >= nextAttackTime)
                AttackPlayer();

            return;
        }

        if (direction.sqrMagnitude < 0.01f)
        {
            IsMoving = false;
            return;
        }

        Vector3 desiredDirection = direction.normalized;
        Vector3 movementDirection =
            GetAvoidanceDirection(desiredDirection);

        if (movementDirection.sqrMagnitude < 0.01f)
        {
            IsMoving = false;
            return;
        }

        FaceTarget(movementDirection);

        float step = moveSpeed * Time.deltaTime;

        if (CanMove(movementDirection, step + 0.1f))
        {
            transform.position += movementDirection * step;
            IsMoving = true;
        }
        else
        {
            IsMoving = false;
        }
    }

    void FindPlayer()
    {
        GameObject target = GameObject.Find(playerObjectName);

        if (target == null)
            return;

        SetTarget(target.transform);
    }

    public void SetTarget(Transform target)
    {
        player = target;

        playerHealth = player != null
            ? player.GetComponent<PlayerHealth>()
            : null;

        if (playerHealth == null && player != null)
            playerHealth = player.GetComponentInParent<PlayerHealth>();
    }

    void FaceTarget(Vector3 direction)
    {
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    bool IsPlayerCollider(Collider col)
    {
        if (col == null || player == null)
            return false;

        return col.transform == player ||
               col.transform.IsChildOf(player);
    }

    bool IsOwnCollider(Collider col)
    {
        return col != null &&
               (col.transform == transform ||
                col.transform.IsChildOf(transform));
    }

    bool IsBlocked(Vector3 direction, float distance)
    {
        Vector3 origin =
            transform.position + Vector3.up * 1f;

        if (Physics.SphereCast(
            origin,
            obstacleCheckRadius,
            direction,
            out RaycastHit hit,
            distance,
            ~0,
            QueryTriggerInteraction.Ignore))
        {
            if (IsPlayerCollider(hit.collider) ||
                IsOwnCollider(hit.collider))
                return false;

            return true;
        }

        return false;
    }

    bool CanMove(Vector3 direction, float distance)
    {
        return !IsBlocked(direction, distance);
    }

    Vector3 GetAvoidanceDirection(Vector3 desired)
    {
        if (!IsBlocked(desired, obstacleCheckDistance))
            return desired;

        Vector3 left =
            Vector3.Cross(Vector3.up, desired).normalized;

        Vector3 right = -left;

        bool leftClear =
            CanMove(left, obstacleCheckDistance);

        bool rightClear =
            CanMove(right, obstacleCheckDistance);

        if (leftClear && rightClear)
        {
            float leftScore =
                Vector3.Dot(left, desired);

            float rightScore =
                Vector3.Dot(right, desired);

            return leftScore >= rightScore ? left : right;
        }

        if (leftClear)
            return left;

        if (rightClear)
            return right;

        Vector3 leftDiagonal =
            (desired + left * 1.5f).normalized;

        Vector3 rightDiagonal =
            (desired + right * 1.5f).normalized;

        if (CanMove(leftDiagonal, obstacleCheckDistance))
            return leftDiagonal;

        if (CanMove(rightDiagonal, obstacleCheckDistance))
            return rightDiagonal;

        return Vector3.zero;
    }

    bool HasLineOfSight()
    {
        if (player == null)
            return false;

        Vector3 origin =
            transform.position + Vector3.up * 1.2f;

        Vector3 targetPoint =
            player.position + Vector3.up * 1f;

        Vector3 direction = targetPoint - origin;
        float distance = direction.magnitude;

        if (distance <= 0.01f)
            return true;

        if (Physics.Raycast(
            origin,
            direction.normalized,
            out RaycastHit hit,
            distance,
            ~0,
            QueryTriggerInteraction.Ignore))
        {
            return IsPlayerCollider(hit.collider);
        }

        return true;
    }

    void AttackPlayer()
    {
        if (playerHealth == null)
        {
            FindPlayer();
            return;
        }

        nextAttackTime =
            Time.time + Mathf.Max(0.2f, attackDelay);

        playerHealth.TakeDamage(
            Mathf.Max(0f, attackDamage)
        );
    }
}
