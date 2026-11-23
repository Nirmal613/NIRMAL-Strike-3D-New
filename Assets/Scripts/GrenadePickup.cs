using UnityEngine;

public class GrenadePickup : MonoBehaviour
{
    public int grenadeAmount = 1;

    public float pickupRange = 3f;

    private bool collected = false;

    void Update()
    {
        if (collected) return;

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null) return;

        float distance = Vector3.Distance(
            transform.position,
            player.transform.position
        );

        if (distance <= pickupRange)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                CollectGrenade();
            }
        }
    }

    void CollectGrenade()
    {
        if (GrenadeSystem.Instance == null)
            return;

        GrenadeSystem.Instance.AddGrenades(
            grenadeAmount
        );

        collected = true;

        Debug.Log("Grenade Collected!");

        Destroy(gameObject);
    }
}
