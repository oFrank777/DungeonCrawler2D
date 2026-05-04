using UnityEngine;
public class DamageNumber : MonoBehaviour
{
    private TextMesh textMesh;
    private float lifetime = 0.9f;
    private float timer;
    private Vector3 velocity;
    private Color baseColor;
    private void Awake()
    {
        textMesh = GetComponent<TextMesh>();
        if (textMesh == null)
        {
            textMesh = gameObject.AddComponent<TextMesh>();
            textMesh.alignment = TextAlignment.Center;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.fontSize = 36;
            textMesh.characterSize = 0.12f;
            textMesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            MeshRenderer mr = GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.sortingOrder = 120;
                mr.material = textMesh.font.material;
            }
        }
    }
    public void Show(int damage, Color color, Vector3 position)
    {
        transform.position = position + Vector3.up * 0.3f;
        textMesh.text = damage.ToString();
        baseColor = color;
        textMesh.color = color;
        timer = lifetime;
        velocity = new Vector3(
            Random.Range(-0.5f, 0.5f),
            Random.Range(1.5f, 2.5f),
            0f
        );
        transform.localScale = Vector3.one * 1.5f;
    }
    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            gameObject.SetActive(false);
            return;
        }
        float t = 1f - (timer / lifetime);
        transform.position += velocity * Time.deltaTime;
        velocity *= 0.95f;
        float scale = t < 0.15f
            ? Mathf.Lerp(1.5f, 1f, t / 0.15f)
            : Mathf.Lerp(1f, 0.4f, (t - 0.15f) / 0.85f);
        transform.localScale = Vector3.one * scale;
        float alpha = t < 0.6f ? 1f : Mathf.Lerp(1f, 0f, (t - 0.6f) / 0.4f);
        textMesh.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
    }
}
