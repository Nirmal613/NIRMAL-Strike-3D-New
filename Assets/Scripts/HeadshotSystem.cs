using UnityEngine;

public class HeadshotSystem : MonoBehaviour
{
    public static HeadshotSystem Instance;

    public float headshotMultiplier = 2.5f;

    public int totalHeadshots = 0;

    void Awake()
    {
        Instance = this;
    }

    public float CalculateDamage(
        float normalDamage,
        bool isHeadshot)
    {
        if (!isHeadshot)
            return normalDamage;

        totalHeadshots++;

        Debug.Log("HEADSHOT!");

        return normalDamage * headshotMultiplier;
    }

    public void ResetHeadshots()
    {
        totalHeadshots = 0;
    }

    public int GetTotalHeadshots()
    {
        return totalHeadshots;
    }
}
