using UnityEngine;
public enum ShapeType { Circle, Square, Triangle }
public class PlayerShape : MonoBehaviour
{
    public ShapeType currentShape = ShapeType.Circle;
}
