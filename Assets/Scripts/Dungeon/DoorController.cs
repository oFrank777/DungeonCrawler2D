using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class DoorController : MonoBehaviour
{
    public enum DoorState { Closed, Opening, Open }
    [Header("Estado")]
    [SerializeField] private DoorState currentState = DoorState.Closed;
    [Header("Colores")]
    [SerializeField] private Color closedColor = new Color(0.6f, 0.15f, 0.15f);
    [SerializeField] private Color openingColor = new Color(0.8f, 0.6f, 0.1f);
    [SerializeField] private Color openColor = new Color(0.15f, 0.5f, 0.15f, 0.3f);
    [Header("Animación")]
    [SerializeField] private float openDuration = 0.6f;
    private List<GameObject> trackedEnemies;
    private SpriteRenderer spriteRenderer;
    private BoxCollider2D doorCollider;
    private bool isInitialized = false;
    public void Initialize(List<GameObject> enemies, SpriteRenderer sr, BoxCollider2D col)
    {
        trackedEnemies = enemies;
        spriteRenderer = sr;
        doorCollider = col;
        currentState = DoorState.Closed;
        isInitialized = true;
        if (trackedEnemies == null || trackedEnemies.Count == 0)
        {
            OpenDoor();
        }
    }
    private void Update()
    {
        if (!isInitialized || currentState != DoorState.Closed) return;
        if (AreAllEnemiesDead())
        {
            StartCoroutine(OpenDoorAnimation());
        }
    }
    private bool AreAllEnemiesDead()
    {
        if (trackedEnemies == null) return true;
        for (int i = 0; i < trackedEnemies.Count; i++)
        {
            if (trackedEnemies[i] != null)
            {
                return false;
            }
        }
        return true;
    }
    private IEnumerator OpenDoorAnimation()
    {
        currentState = DoorState.Opening;
        if (spriteRenderer == null) yield break;
        float timer = 0f;
        float phase1 = openDuration * 0.4f;
        Vector3 originalScale = transform.localScale;
        while (timer < phase1)
        {
            if (this == null) yield break;
            timer += Time.deltaTime;
            float t = timer / phase1;
            spriteRenderer.color = Color.Lerp(closedColor, openingColor, t);
            float pulse = 1f + Mathf.Sin(t * Mathf.PI) * 0.1f;
            transform.localScale = originalScale * pulse;
            yield return null;
        }
        timer = 0f;
        float phase2 = openDuration * 0.6f;
        while (timer < phase2)
        {
            if (this == null) yield break;
            timer += Time.deltaTime;
            float t = timer / phase2;
            float smooth = t * t * (3f - 2f * t);
            spriteRenderer.color = Color.Lerp(openingColor, openColor, smooth);
            Vector3 targetScale = new Vector3(
                originalScale.x * Mathf.Lerp(1f, 0.3f, smooth),
                originalScale.y * Mathf.Lerp(1f, 0.3f, smooth),
                originalScale.z
            );
            transform.localScale = targetScale;
            yield return null;
        }
        OpenDoor();
    }
    private void OpenDoor()
    {
        currentState = DoorState.Open;
        if (doorCollider != null)
        {
            doorCollider.enabled = false;
        }
        if (spriteRenderer != null)
        {
            spriteRenderer.color = openColor;
        }
        gameObject.tag = "Untagged";
        GameProgressionManager.Instance?.ShowUpgradeChoice();
    }
    public DoorState GetState()
    {
        return currentState;
    }
}
