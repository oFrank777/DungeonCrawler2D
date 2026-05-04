using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyContact : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Tocó algo: " + collision.collider.name + " Tag: " + collision.collider.tag);
        if (collision.collider.CompareTag("Player"))
        {
            Debug.Log("¡Muerto!");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}