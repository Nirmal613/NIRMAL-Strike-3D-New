
using UnityEngine;

public class EnemyLootDrop : MonoBehaviour
{
    [Header("Drop Settings")]
    [Range(0f, 1f)]
    public float dropChance = 0.35f;

    public int minimumCoins = 10;
    public int maximumCoins = 50;

    public GameObject healthPickupPrefab;
    public GameObject grenadePickupPrefab;

    [Range(0f, 1f)]
    public float healthDropChance = 0.7f;

    public float spawnHeight = 0.5f;

    private bool alreadyDropped;

    public void DropLoot()
    {
        if (alreadyDropped)
            return;

        alreadyDropped = true;

        if (Random.value > dropChance)
            return;

        Vector3 spawnPosition =
            transform.position + Vector3.up * spawnHeight;

        if (Random.value <= healthDropChance &&
            healthPickupPrefab != null)
        {
            Instantiate(
                healthPickupPrefab,
                spawnPosition,
                Quaternion.identity
            );
        }
        else if (grenadePickupPrefab != null)
        {
            Instantiate(
                grenadePickupPrefab,
                spawnPosition,
                Quaternion.identity
            );
        }
        else
        {
            CreateCoinPickup(spawnPosition);
        }
    }

    void CreateCoinPickup(Vector3 position)
    {
        GameObject coin = GameObject.CreatePrimitive(
            PrimitiveType.Cylinder
        );

        coin.name = "Dropped Coin";
        coin.transform.position = position;
        coin.transform.localScale =
            new Vector3(0.35f, 0.06f, 0.35f);

        Renderer renderer = coin.GetComponent<Renderer>();

        if (renderer != null)
            renderer.material.color = Color.yellow;

        Collider coinCollider = coin.GetComponent<Collider>();

        if (coinCollider != null)
            coinCollider.isTrigger = true;

        Rigidbody body = coin.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;

        CoinPickup pickup = coin.AddComponent<CoinPickup>();

        pickup.coinValue = Random.Range(
            minimumCoins,
            maximumCoins + 1
        );
    }
}

public class CoinPickup : MonoBehaviour
{
    public int coinValue = 20;
    public float rotationSpeed = 100f;

    private bool collected;

    void Update()
    {
        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime
        );
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        if (CurrencySystem.Instance == null)
            return;

        collected = true;

        CurrencySystem.Instance.AddCoins(coinValue);

        Destroy(gameObject);
    }
}
