using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
public class PlayerHealth : MonoBehaviour
{
    public int maxLives = 3;
    private int currentLives;
    private SpriteRenderer spriteRenderer;
    private bool isInvulnerable = false;
    void Start()
    {
        currentLives = maxLives;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    public void TakeDamage()
    {
        if (isInvulnerable) return; 
        currentLives--;
        Debug.Log("Vidas restantes: " + currentLives);
        if (currentLives <= 0)
        {
            RestartGame();
        }
        else
        {
            StartCoroutine(DamageEffect());
        }
    }
    IEnumerator DamageEffect()
    {
        isInvulnerable = true;
        for (int i = 0; i < 5; i++)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(0.1f);
        }
        isInvulnerable = false;
    }
    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
