using UnityEngine;
public class Exploder : MonoBehaviour
{
    [Header("Explosion")]
    public float radius = 2f;
    public GameObject explosionPrefab;
    [Header("Chase (NIVEL0)")]
    public float detectionRange = 8f;
    private Transform playerTransform;
    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerTransform = p.transform;
    }
    void Update()
    {
        if (playerTransform == null) return;
        float distance = Vector3.Distance(transform.position, playerTransform.position);
        if (distance <= radius)
        {
            ExplodeWithDamage();
            return;
        }
    }
    void ExplodeWithDamage()
    {
        PlayerHealth playerHealth = playerTransform.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage();
        }
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
