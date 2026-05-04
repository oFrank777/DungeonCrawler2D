using UnityEngine;
[CreateAssetMenu(fileName = "NewRoomData", menuName = "Dungeon/Room Data")]
public class RoomDataSO : ScriptableObject
{
    [Header("Identificación")]
    public string roomName = "Room";
    public RoomType roomType = RoomType.Combat;
    [Header("Dimensiones")]
    public int width = 16;
    public int height = 12;
    [Header("Enemigos")]
    public int minEnemies = 1;
    public int maxEnemies = 4;
    [Header("Apariencia")]
    public Color floorColor = new Color(0.15f, 0.15f, 0.2f);
    public Color wallColor = new Color(0.3f, 0.25f, 0.2f);
}
public enum RoomType
{
    Entrance,   
    Combat,     
    Chest,      
    Boss,       
    Exit        
}
