using UnityEngine;
using UnityEngine.SceneManagement;
public class LevelTransitionTrigger : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private string targetSceneName = "GameScene";
    [SerializeField] private float delay = 0.5f;
    private bool hasTriggered = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!hasTriggered && collision.CompareTag("Player"))
        {
            hasTriggered = true;
            Invoke("LoadNextScene", delay);
        }
    }
    private void LoadNextScene()
    {
        SceneManager.LoadScene(targetSceneName);
    }
}
