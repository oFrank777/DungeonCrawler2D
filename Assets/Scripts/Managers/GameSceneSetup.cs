using UnityEngine;
public class GameSceneSetup : MonoBehaviour
{
    private void Awake()
    {
        SetupScene();
    }
    private void SetupScene()
    {
        SetupCamera();
        if (Object.FindFirstObjectByType<GameManager>() == null)
        {
            GameObject gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();
        }
        if (Object.FindFirstObjectByType<UIManager>() == null)
        {
            GameObject ui = new GameObject("UIManager");
            ui.AddComponent<UIManager>();
        }
        if (Object.FindFirstObjectByType<DungeonGenerator>() == null)
        {
            GameObject dg = new GameObject("DungeonGenerator");
            dg.AddComponent<DungeonGenerator>();
        }
        if (Object.FindFirstObjectByType<ObjectPool>() == null)
        {
            GameObject pool = new GameObject("ObjectPool");
            pool.AddComponent<ObjectPool>();
        }
        if (Object.FindFirstObjectByType<GameProgressionManager>() == null)
        {
            GameObject prog = new GameObject("GameProgressionManager");
            prog.AddComponent<GameProgressionManager>();
        }
        if (Object.FindFirstObjectByType<FogOfWarManager>() == null)
        {
            GameObject fog = new GameObject("FogOfWarManager");
            fog.AddComponent<FogOfWarManager>();
        }
        Camera cam = Camera.main;
        if (cam != null && cam.GetComponent<AtmosphereManager>() == null)
        {
            cam.gameObject.AddComponent<AtmosphereManager>();
        }
        if (Object.FindFirstObjectByType<PauseMenuManager>() == null)
        {
            GameObject pause = new GameObject("PauseMenuManager");
            pause.AddComponent<PauseMenuManager>();
        }
    }
    private void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            cam = camObj.AddComponent<Camera>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 7f;
        cam.backgroundColor = new Color(0.02f, 0.02f, 0.05f);
        if (cam.GetComponent<CameraFollow>() == null)
            cam.gameObject.AddComponent<CameraFollow>();
    }
}
