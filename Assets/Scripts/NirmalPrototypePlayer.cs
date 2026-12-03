using UnityEngine;

public class NirmalPrototypePlayer : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float turnSpeed = 120f;
    public int health = 100;

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * vertical * moveSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up, horizontal * turnSpeed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space))
            Shoot();
    }

    public void TakeDamage(int amount)
    {
        health = Mathf.Max(0, health - amount);
        if (health == 0) Destroy(gameObject);
    }

    public void Shoot()
    {
        Ray ray = new Ray(transform.position + Vector3.up, transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, 40f))
        {
            NirmalPrototypeEnemy enemy = hit.collider.GetComponent<NirmalPrototypeEnemy>();
            if (enemy != null) enemy.TakeDamage(50);
        }
    }
}
