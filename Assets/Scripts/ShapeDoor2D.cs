using UnityEngine;

public class ShapeDoor2D : MonoBehaviour
{
    public ShapeShifter.Shape requiredShape;

    void OnCollisionEnter2D(Collision2D collision)
    {
        ShapeShifter shifter = collision.collider.transform.root.GetComponent<ShapeShifter>();
        if (shifter != null && shifter.currentShape == requiredShape)
            Destroy(gameObject);
    }
}