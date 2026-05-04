using UnityEngine;
public class MainMenuSetup : MonoBehaviour
{
    private void Awake()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.backgroundColor = new Color(0.05f, 0.05f, 0.1f);
            cam.orthographic = true;
        }
        if (Object.FindFirstObjectByType<MainMenuController>() == null)
        {
            GameObject menu = new GameObject("MainMenuController");
            menu.AddComponent<MainMenuController>();
        }
        Time.timeScale = 1f;
    }
}
