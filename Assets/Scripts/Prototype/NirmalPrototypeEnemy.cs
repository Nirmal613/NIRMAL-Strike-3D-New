
using UnityEngine;

public class NirmalPrototypeEnemy : MonoBehaviour
{
    public int health = 100;
    public float moveSpeed = 1.8f;
    Transform target;

    void Start()
    {
        NirmalPrototypePlayer player = FindObjectOfType<NirmalPrototypePlayer>();
        if (player != null) target = player.transform;
    }

    void Update()
    {
        if (target == null) return;
        Vector3 direction = target.position - transform.position;
        direction.y = 0;
        if (direction.sqrMagnitude > 2.5f)
            transform.position += direction.normalized * moveSpeed * Time.deltaTime;
        if (direction.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(direction);
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0)
        {
            if (NirmalPrototypeGameManager.Instance != null)
                NirmalPrototypeGameManager.Instance.RegisterKill();
            Destroy(gameObject);
        }
    }
}
