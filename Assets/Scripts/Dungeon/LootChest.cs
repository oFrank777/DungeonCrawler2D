using UnityEngine;
public class LootChest : MonoBehaviour
{
    [Header("Recompensa")]
    [SerializeField] private int healAmount = 30;
    [Header("Efecto Visual")]
    [SerializeField] private float openScaleEffect = 1.5f;
    private bool isOpened = false;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isOpened) return;
        if (other.CompareTag("Player"))
        {
            OpenChest(other.gameObject);
        }
    }
    private void OpenChest(GameObject player)
    {
        isOpened = true;
        HealthSystem playerHealth = player.GetComponent<HealthSystem>();
        if (playerHealth != null)
        {
            playerHealth.Heal(healAmount);
        }
        if (gameObject.activeInHierarchy)
        {
            StartCoroutine(OpenEffect());
        }
    }
    private System.Collections.IEnumerator OpenEffect()
    {
        Vector3 originalScale = transform.localScale;
        float timer = 0f;
        float duration = 0.3f;
        while (timer < duration)
        {
            if (this == null) yield break;
            timer += Time.deltaTime;
            float t = timer / duration;
            transform.localScale = originalScale * Mathf.Lerp(1f, openScaleEffect, t);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(originalColor, Color.white, t);
            }
            yield return null;
        }
        timer = 0f;
        while (timer < duration)
        {
            if (this == null) yield break;
            timer += Time.deltaTime;
            float t = timer / duration;
            transform.localScale = originalScale * Mathf.Lerp(openScaleEffect, 0.8f, t);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(Color.white, Color.gray, t);
            }
            yield return null;
        }
        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col != null) col.enabled = false;
    }
}
