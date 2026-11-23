
using UnityEngine;

public class WeaponRecoil : MonoBehaviour
{
    [Header("Recoil Settings")]
    public float recoilX = 2f;
    public float recoilY = 1f;
    public float recoilZ = 0.3f;

    public float returnSpeed = 8f;
    public float snappiness = 12f;

    private Vector3 currentRotation;
    private Vector3 targetRotation;

    private Vector3 originalPosition;

    void Start()
    {
        originalPosition = transform.localPosition;
    }

    void Update()
    {
        targetRotation = Vector3.Lerp(
            targetRotation,
            Vector3.zero,
            returnSpeed * Time.deltaTime
        );

        currentRotation = Vector3.Slerp(
            currentRotation,
            targetRotation,
            snappiness * Time.deltaTime
        );

        transform.localRotation =
            Quaternion.Euler(currentRotation);

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            originalPosition,
            returnSpeed * Time.deltaTime
        );
    }

    public void FireRecoil()
    {
        targetRotation += new Vector3(
            recoilX,
            Random.Range(-recoilY, recoilY),
            recoilZ
        );
    }

    public void SetRecoil(float x, float y, float z)
    {
        recoilX = x;
        recoilY = y;
        recoilZ = z;
    }
}
