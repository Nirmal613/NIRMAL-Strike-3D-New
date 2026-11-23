using UnityEngine;
using System.Collections;

public class DamagePopup : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public float lifeTime = 1f;

    private TextMesh textMesh;
    private Color popupColor = Color.yellow;

    public static void Show(Vector3 position, float damage)
    {
        GameObject popup = new GameObject("Damage Popup");

        popup.transform.position = position;

        DamagePopup script = popup.AddComponent<DamagePopup>();

        script.Setup(damage);
    }

    public void Setup(float damage)
    {
        textMesh = gameObject.AddComponent<TextMesh>();

        textMesh.text = Mathf.RoundToInt(damage).ToString();
        textMesh.fontSize = 64;
        textMesh.characterSize = 0.08f;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.color = popupColor;

        StartCoroutine(AnimatePopup());
    }

    IEnumerator AnimatePopup()
    {
        float timer = 0f;

        while (timer < lifeTime)
        {
            timer += Time.deltaTime;

            transform.position +=
                Vector3.up * moveSpeed * Time.deltaTime;

            if (Camera.main != null)
            {
                transform.forward =
                    Camera.main.transform.forward;
            }

            float alpha = 1f - (timer / lifeTime);

            textMesh.color = new Color(
                1f, 0.8f, 0f, alpha
            );

            yield return null;
        }

        Destroy(gameObject);
    }
}
