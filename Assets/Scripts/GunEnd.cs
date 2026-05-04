using UnityEngine;

public class GunEnd : MonoBehaviour
{
    public GameObject winText; 
    public MonoBehaviour[] playerScriptsToDisable; 

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            if (winText != null)
                winText.SetActive(true);

            foreach (var script in playerScriptsToDisable)
            {
                if (script != null)
                    script.enabled = false;
            }

            Rigidbody2D rb = collision.collider.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.bodyType = RigidbodyType2D.Static; 
            }
        }
    }
}