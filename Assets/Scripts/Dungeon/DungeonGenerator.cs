using UnityEngine;
using System.Collections.Generic;
public class DungeonGenerator : MonoBehaviour
{
    [Header("Configuración del Dungeon")]
    [SerializeField] private int numberOfRooms = 6;
    [SerializeField] private float roomSpacing = 20f;
    [Header("Prefabs")]
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private GameObject floorPrefab;
    [SerializeField] private GameObject doorPrefab;
    [SerializeField] private GameObject enemyChaserPrefab;
    [SerializeField] private GameObject enemyShooterPrefab;
    [SerializeField] private GameObject chestPrefab;
    [SerializeField] private GameObject powerUpPrefab;
    [SerializeField] private GameObject exitPortalPrefab;
    [Header("Datos de Sala (ScriptableObjects)")]
    [SerializeField] private RoomDataSO entranceRoomData;
    [SerializeField] private RoomDataSO combatRoomData;
    [SerializeField] private RoomDataSO chestRoomData;
    [Header("Dimensiones de sala")]
    [SerializeField] private int roomWidth = 16;
    [SerializeField] private int roomHeight = 12;
    [SerializeField] private float wallThickness = 1f;
    private List<RoomInstance> rooms = new List<RoomInstance>();
    private Transform dungeonParent;
    private static Sprite cachedSquareSprite;
    public Vector3 StartPosition { get; private set; }
    public void GenerateDungeon()
    {
        ClearDungeon();
        dungeonParent = new GameObject("Dungeon").transform;
        List<Vector2Int> roomPositions = GenerateLayout();
        Dictionary<int, List<Vector2Int>> roomConnections = new Dictionary<int, List<Vector2Int>>();
        for (int i = 0; i < roomPositions.Count; i++)
        {
            roomConnections[i] = new List<Vector2Int>();
            if (i > 0) roomConnections[i].Add(roomPositions[i - 1] - roomPositions[i]);
            if (i < roomPositions.Count - 1) roomConnections[i].Add(roomPositions[i + 1] - roomPositions[i]);
        }
        for (int i = 0; i < roomPositions.Count; i++)
        {
            RoomType type;
            RoomDataSO data;
            if (i == 0)
            {
                type = RoomType.Entrance;
                data = entranceRoomData;
            }
            else if (i == roomPositions.Count - 1)
            {
                type = RoomType.Exit;
                data = combatRoomData;
            }
            else if (i % 3 == 0)
            {
                type = RoomType.Chest;
                data = chestRoomData;
            }
            else
            {
                type = RoomType.Combat;
                data = combatRoomData;
            }
            Vector3 worldPos = new Vector3(
                roomPositions[i].x * roomSpacing,
                roomPositions[i].y * roomSpacing,
                0f
            );
            RoomInstance room = CreateRoom(worldPos, type, data, i, roomConnections[i]);
            rooms.Add(room);
        }
        CreateDoors(roomPositions);
        StartPosition = rooms[0].center;
    }
    private List<Vector2Int> GenerateLayout()
    {
        List<Vector2Int> positions = new List<Vector2Int>();
        HashSet<Vector2Int> usedPositions = new HashSet<Vector2Int>();
        Vector2Int current = Vector2Int.zero;
        positions.Add(current);
        usedPositions.Add(current);
        Vector2Int[] directions = new Vector2Int[]
        {
            Vector2Int.right,
            Vector2Int.up,
            Vector2Int.left,
            Vector2Int.down
        };
        int attempts = 0;
        while (positions.Count < numberOfRooms && attempts < 100)
        {
            Vector2Int dir = directions[Random.Range(0, directions.Length)];
            Vector2Int next = current + dir;
            if (!usedPositions.Contains(next))
            {
                positions.Add(next);
                usedPositions.Add(next);
                current = next;
            }
            attempts++;
        }
        return positions;
    }
    private RoomInstance CreateRoom(Vector3 position, RoomType type, RoomDataSO data, int index, List<Vector2Int> connections)
    {
        GameObject roomObj = new GameObject($"Room_{index}_{type}");
        roomObj.transform.SetParent(dungeonParent);
        roomObj.transform.position = position;
        int w = data != null ? data.width : roomWidth;
        int h = data != null ? data.height : roomHeight;
        CreateFloor(roomObj.transform, w, h, data);
        CreateWalls(roomObj.transform, w, h, data, connections);
        List<GameObject> roomEnemies = new List<GameObject>();
        switch (type)
        {
            case RoomType.Combat:
                roomEnemies = SpawnEnemies(position, w, h, data);
                break;
            case RoomType.Chest:
                SpawnChest(position);
                if (Random.value > 0.5f) SpawnPowerUp(position, w, h);
                break;
            case RoomType.Exit:
                roomEnemies = SpawnEnemies(position, w, h, data);
                SpawnExitPortal(position);
                break;
        }
        return new RoomInstance
        {
            gameObject = roomObj,
            center = position,
            type = type,
            width = w,
            height = h,
            enemies = roomEnemies
        };
    }
    private void CreateFloor(Transform parent, int w, int h, RoomDataSO data)
    {
        if (floorPrefab == null)
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Quad);
            floor.name = "Floor";
            floor.transform.SetParent(parent);
            floor.transform.localPosition = Vector3.zero;
            floor.transform.localScale = new Vector3(w, h, 1f);
            Destroy(floor.GetComponent<MeshCollider>());
            Renderer rend = floor.GetComponent<Renderer>();
            if (rend != null)
            {
                Color floorColor = data != null ? data.floorColor : new Color(0.15f, 0.15f, 0.2f);
                rend.material = new Material(Shader.Find("Sprites/Default"));
                rend.material.color = floorColor;
                rend.sortingOrder = -10;
            }
        }
        else
        {
            for (int x = -w / 2; x < w / 2; x++)
            {
                for (int y = -h / 2; y < h / 2; y++)
                {
                    GameObject tile = Instantiate(floorPrefab, parent);
                    tile.transform.localPosition = new Vector3(x + 0.5f, y + 0.5f, 0f);
                }
            }
        }
    }
    private void CreateWalls(Transform parent, int w, int h, RoomDataSO data, List<Vector2Int> connections)
    {
        Color wallColor = data != null ? data.wallColor : new Color(0.3f, 0.25f, 0.2f);
        float halfW = w / 2f;
        float halfH = h / 2f;
        float gapSize = 3f; 
        bool hasTop = connections.Exists(c => c.y > 0);
        bool hasBottom = connections.Exists(c => c.y < 0);
        bool hasRight = connections.Exists(c => c.x > 0);
        bool hasLeft = connections.Exists(c => c.x < 0);
        if (hasTop) {
            float segmentW = (w - gapSize) / 2f + wallThickness;
            CreateWallSegment(parent, new Vector3(-(gapSize + segmentW) / 2f, halfH + wallThickness / 2f, 0), new Vector3(segmentW, wallThickness, 1f), wallColor);
            CreateWallSegment(parent, new Vector3((gapSize + segmentW) / 2f, halfH + wallThickness / 2f, 0), new Vector3(segmentW, wallThickness, 1f), wallColor);
        } else {
            CreateWallSegment(parent, new Vector3(0, halfH + wallThickness / 2f, 0), new Vector3(w + wallThickness * 2, wallThickness, 1f), wallColor);
        }
        if (hasBottom) {
            float segmentW = (w - gapSize) / 2f + wallThickness;
            CreateWallSegment(parent, new Vector3(-(gapSize + segmentW) / 2f, -halfH - wallThickness / 2f, 0), new Vector3(segmentW, wallThickness, 1f), wallColor);
            CreateWallSegment(parent, new Vector3((gapSize + segmentW) / 2f, -halfH - wallThickness / 2f, 0), new Vector3(segmentW, wallThickness, 1f), wallColor);
        } else {
            CreateWallSegment(parent, new Vector3(0, -halfH - wallThickness / 2f, 0), new Vector3(w + wallThickness * 2, wallThickness, 1f), wallColor);
        }
        if (hasLeft) {
            float segmentH = (h - gapSize) / 2f;
            CreateWallSegment(parent, new Vector3(-halfW - wallThickness / 2f, -(gapSize + segmentH) / 2f, 0), new Vector3(wallThickness, segmentH, 1f), wallColor);
            CreateWallSegment(parent, new Vector3(-halfW - wallThickness / 2f, (gapSize + segmentH) / 2f, 0), new Vector3(wallThickness, segmentH, 1f), wallColor);
        } else {
            CreateWallSegment(parent, new Vector3(-halfW - wallThickness / 2f, 0, 0), new Vector3(wallThickness, h, 1f), wallColor);
        }
        if (hasRight) {
            float segmentH = (h - gapSize) / 2f;
            CreateWallSegment(parent, new Vector3(halfW + wallThickness / 2f, -(gapSize + segmentH) / 2f, 0), new Vector3(wallThickness, segmentH, 1f), wallColor);
            CreateWallSegment(parent, new Vector3(halfW + wallThickness / 2f, (gapSize + segmentH) / 2f, 0), new Vector3(wallThickness, segmentH, 1f), wallColor);
        } else {
            CreateWallSegment(parent, new Vector3(halfW + wallThickness / 2f, 0, 0), new Vector3(wallThickness, h, 1f), wallColor);
        }
    }
    private void CreateWallSegment(Transform parent, Vector3 localPos, Vector3 scale, Color color)
    {
        GameObject wall;
        if (wallPrefab != null)
        {
            wall = Instantiate(wallPrefab, parent);
        }
        else
        {
            wall = new GameObject("Wall");
            wall.transform.SetParent(parent);
            SpriteRenderer sr = wall.AddComponent<SpriteRenderer>();
            sr.sprite = GetCachedSquareSprite();
            sr.color = color;
            sr.sortingOrder = 0;
            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
        }
        wall.transform.localPosition = localPos;
        wall.transform.localScale = scale;
        wall.tag = "Wall";
        wall.layer = LayerMask.NameToLayer("Default");
    }
    private void CreateDoors(List<Vector2Int> positions)
    {
        for (int i = 0; i < positions.Count - 1; i++)
        {
            Vector2Int current = positions[i];
            Vector2Int next = positions[i + 1];
            Vector2Int diff = next - current;
            Vector3 currentWorld = new Vector3(current.x * roomSpacing, current.y * roomSpacing, 0);
            Vector3 nextWorld = new Vector3(next.x * roomSpacing, next.y * roomSpacing, 0);
            CreateCorridor(currentWorld, nextWorld, diff);
            if (i < rooms.Count)
            {
                RoomInstance currentRoom = rooms[i];
                CreateDoor(currentRoom, diff);
            }
        }
    }
    private void CreateDoor(RoomInstance room, Vector2Int direction)
    {
        if (room.enemies == null || room.enemies.Count == 0) return;
        Vector3 doorPos = room.center;
        Vector3 doorScale;
        float doorWidth = 2.5f;
        float halfW = room.width / 2f;
        float halfH = room.height / 2f;
        if (direction.x > 0) 
        {
            doorPos += new Vector3(halfW + wallThickness / 2f, 0f, 0f);
            doorScale = new Vector3(wallThickness + 0.5f, doorWidth, 1f);
        }
        else if (direction.x < 0) 
        {
            doorPos += new Vector3(-halfW - wallThickness / 2f, 0f, 0f);
            doorScale = new Vector3(wallThickness + 0.5f, doorWidth, 1f);
        }
        else if (direction.y > 0) 
        {
            doorPos += new Vector3(0f, halfH + wallThickness / 2f, 0f);
            doorScale = new Vector3(doorWidth, wallThickness + 0.5f, 1f);
        }
        else 
        {
            doorPos += new Vector3(0f, -halfH - wallThickness / 2f, 0f);
            doorScale = new Vector3(doorWidth, wallThickness + 0.5f, 1f);
        }
        GameObject doorObj = new GameObject("Door");
        doorObj.transform.SetParent(room.gameObject.transform);
        doorObj.transform.position = doorPos;
        doorObj.transform.localScale = doorScale;
        doorObj.tag = "Wall";
        SpriteRenderer doorSr = doorObj.AddComponent<SpriteRenderer>();
        doorSr.sprite = GetCachedSquareSprite();
        doorSr.color = new Color(0.6f, 0.15f, 0.15f); 
        doorSr.sortingOrder = 2;
        BoxCollider2D doorCol = doorObj.AddComponent<BoxCollider2D>();
        DoorController doorController = doorObj.AddComponent<DoorController>();
        doorController.Initialize(room.enemies, doorSr, doorCol);
    }
    private void CreateCorridor(Vector3 from, Vector3 to, Vector2Int direction)
    {
        GameObject corridor = new GameObject("Corridor");
        corridor.transform.SetParent(dungeonParent);
        Vector3 midPoint = (from + to) / 2f;
        corridor.transform.position = midPoint;
        float corridorWidth = 2.5f;
        Color corridorWallColor = new Color(0.2f, 0.18f, 0.15f);
        GameObject corridorFloor = new GameObject("CorridorFloor");
        corridorFloor.transform.SetParent(corridor.transform);
        corridorFloor.transform.localPosition = Vector3.zero;
        SpriteRenderer sr = corridorFloor.AddComponent<SpriteRenderer>();
        sr.sprite = GetCachedSquareSprite();
        sr.color = new Color(0.1f, 0.1f, 0.15f);
        sr.sortingOrder = -10;
        if (direction.x != 0) 
        {
            float length = roomSpacing - roomWidth + 1.2f; 
            corridorFloor.transform.localScale = new Vector3(length, corridorWidth, 1f);
            CreateWallSegment(corridor.transform, 
                new Vector3(0, (corridorWidth + wallThickness) / 2f, 0), 
                new Vector3(length, wallThickness, 1f), corridorWallColor);
            CreateWallSegment(corridor.transform, 
                new Vector3(0, -(corridorWidth + wallThickness) / 2f, 0), 
                new Vector3(length, wallThickness, 1f), corridorWallColor);
        }
        else 
        {
            float length = roomSpacing - roomHeight + 1.2f;
            corridorFloor.transform.localScale = new Vector3(corridorWidth, length, 1f);
            CreateWallSegment(corridor.transform, 
                new Vector3(-(corridorWidth + wallThickness) / 2f, 0, 0), 
                new Vector3(wallThickness, length, 1f), corridorWallColor);
            CreateWallSegment(corridor.transform, 
                new Vector3((corridorWidth + wallThickness) / 2f, 0, 0), 
                new Vector3(wallThickness, length, 1f), corridorWallColor);
        }
    }
    private List<GameObject> SpawnEnemies(Vector3 roomCenter, int w, int h, RoomDataSO data)
    {
        List<GameObject> enemies = new List<GameObject>();
        int min = data != null ? data.minEnemies : 1;
        int max = data != null ? data.maxEnemies : 3;
        int enemyCount = Random.Range(min, max + 1);
        for (int i = 0; i < enemyCount; i++)
        {
            float x = roomCenter.x + Random.Range(-w / 2f + 2f, w / 2f - 2f);
            float y = roomCenter.y + Random.Range(-h / 2f + 2f, h / 2f - 2f);
            Vector3 spawnPos = new Vector3(x, y, 0f);
            GameObject prefab = (Random.value > 0.5f) ? enemyChaserPrefab : enemyShooterPrefab;
            if (prefab != null)
            {
                GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity, dungeonParent);
                enemies.Add(enemy);
            }
            else
            {
                GameObject enemy = CreatePlaceholderEnemy(spawnPos, Random.value > 0.5f);
                enemies.Add(enemy);
            }
        }
        return enemies;
    }
    private GameObject CreatePlaceholderEnemy(Vector3 position, bool isShooter)
    {
        GameObject enemy = new GameObject(isShooter ? "EnemyShooter" : "EnemyChaser");
        enemy.transform.position = position;
        enemy.transform.SetParent(dungeonParent);
        enemy.tag = "Enemy";
        SpriteRenderer sr = enemy.AddComponent<SpriteRenderer>();
        sr.sprite = GetCachedSquareSprite();
        sr.color = isShooter ? new Color(0.8f, 0.2f, 0.2f) : new Color(0.9f, 0.4f, 0.1f);
        sr.sortingOrder = 5;
        enemy.transform.localScale = Vector3.one * (isShooter ? 0.7f : 0.9f);
        Rigidbody2D rb = enemy.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        BoxCollider2D col = enemy.AddComponent<BoxCollider2D>();
        enemy.AddComponent<HealthSystem>();
        if (isShooter)
        {
            enemy.AddComponent<EnemyShooter>();
        }
        else
        {
            enemy.AddComponent<EnemyChaser>();
        }
        return enemy;
    }
    private void SpawnChest(Vector3 roomCenter)
    {
        if (chestPrefab != null)
        {
            Instantiate(chestPrefab, roomCenter, Quaternion.identity, dungeonParent);
        }
        else
        {
            GameObject chest = new GameObject("Chest");
            chest.transform.position = roomCenter;
            chest.transform.SetParent(dungeonParent);
            chest.tag = "Chest";
            SpriteRenderer sr = chest.AddComponent<SpriteRenderer>();
            sr.sprite = GetCachedSquareSprite();
            sr.color = new Color(0.9f, 0.75f, 0.1f);
            sr.sortingOrder = 3;
            chest.transform.localScale = new Vector3(0.8f, 0.6f, 1f);
            BoxCollider2D col = chest.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            chest.AddComponent<LootChest>();
        }
    }
    private void SpawnPowerUp(Vector3 roomCenter, int w, int h)
    {
        Vector3 pos = roomCenter + new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0f);
        if (powerUpPrefab != null)
        {
            Instantiate(powerUpPrefab, pos, Quaternion.identity, dungeonParent);
        }
        else
        {
            GameObject pu = new GameObject("PowerUp");
            pu.transform.position = pos;
            pu.transform.SetParent(dungeonParent);
            pu.tag = "PowerUp";
            SpriteRenderer sr = pu.AddComponent<SpriteRenderer>();
            sr.sprite = GetCachedSquareSprite();
            sr.color = new Color(0.2f, 0.9f, 0.3f);
            sr.sortingOrder = 3;
            pu.transform.localScale = Vector3.one * 0.5f;
            BoxCollider2D col = pu.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            PowerUp puScript = pu.AddComponent<PowerUp>();
            puScript.SetRandomType();
        }
    }
    private void SpawnExitPortal(Vector3 roomCenter)
    {
        if (exitPortalPrefab != null)
        {
            Instantiate(exitPortalPrefab, roomCenter + Vector3.up * 2f, Quaternion.identity, dungeonParent);
        }
        else
        {
            GameObject portal = new GameObject("ExitPortal");
            portal.transform.position = roomCenter + Vector3.up * 2f;
            portal.transform.SetParent(dungeonParent);
            portal.tag = "Exit";
            SpriteRenderer sr = portal.AddComponent<SpriteRenderer>();
            sr.sprite = GetCachedSquareSprite();
            sr.color = new Color(0.3f, 0.5f, 1f);
            sr.sortingOrder = 3;
            portal.transform.localScale = Vector3.one * 1.2f;
            BoxCollider2D col = portal.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            portal.AddComponent<ExitPortal>();
        }
    }
    public void ClearDungeon()
    {
        if (dungeonParent != null)
        {
            Destroy(dungeonParent.gameObject);
        }
        rooms.Clear();
    }
    private static Sprite GetCachedSquareSprite()
    {
        if (cachedSquareSprite == null)
        {
            Texture2D tex = new Texture2D(4, 4);
            Color[] colors = new Color[16];
            for (int i = 0; i < 16; i++) colors[i] = Color.white;
            tex.SetPixels(colors);
            tex.Apply();
            tex.hideFlags = HideFlags.HideAndDontSave;
            cachedSquareSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
            cachedSquareSprite.hideFlags = HideFlags.HideAndDontSave;
        }
        return cachedSquareSprite;
    }
    private class RoomInstance
    {
        public GameObject gameObject;
        public Vector3 center;
        public RoomType type;
        public int width;
        public int height;
        public List<GameObject> enemies;
    }
}
