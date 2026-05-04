using UnityEngine;
using System.Collections.Generic;
public class ObjectPool : MonoBehaviour
{
    public static ObjectPool Instance { get; private set; }
    private Dictionary<int, Queue<GameObject>> pools = new Dictionary<int, Queue<GameObject>>();
    private Dictionary<int, GameObject> prefabs = new Dictionary<int, GameObject>();
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }
    public void RegisterPool(GameObject prefab, int initialSize = 5)
    {
        int id = prefab.GetInstanceID();
        if (pools.ContainsKey(id)) return;
        prefabs[id] = prefab;
        pools[id] = new Queue<GameObject>();
        for (int i = 0; i < initialSize; i++)
        {
            GameObject obj = Instantiate(prefab, transform);
            obj.SetActive(false);
            pools[id].Enqueue(obj);
        }
    }
    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        int id = prefab.GetInstanceID();
        if (!pools.ContainsKey(id))
            RegisterPool(prefab, 3);
        GameObject obj;
        if (pools[id].Count > 0)
        {
            obj = pools[id].Dequeue();
            if (obj == null)
            {
                obj = Instantiate(prefab, transform);
            }
        }
        else
        {
            obj = Instantiate(prefab, transform);
        }
        obj.transform.position = position;
        obj.transform.rotation = rotation;
        obj.SetActive(true);
        return obj;
    }
    public void Return(GameObject obj, GameObject prefab)
    {
        int id = prefab.GetInstanceID();
        obj.SetActive(false);
        if (!pools.ContainsKey(id))
        {
            pools[id] = new Queue<GameObject>();
        }
        pools[id].Enqueue(obj);
    }
    public void ReturnById(GameObject obj, int prefabId)
    {
        obj.SetActive(false);
        if (!pools.ContainsKey(prefabId))
            pools[prefabId] = new Queue<GameObject>();
        pools[prefabId].Enqueue(obj);
    }
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
