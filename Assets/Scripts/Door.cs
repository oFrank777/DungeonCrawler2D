using UnityEngine;
public class Door : MonoBehaviour
{
    public ShapeType allowedShape;
    private Collider2D col;
    void Start()
    {
        col = GetComponent<Collider2D>();
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerShape p = collision.gameObject.GetComponent<PlayerShape>();
        if (p != null)
        {
            if (p.currentShape == allowedShape)
            {
                col.enabled = false;
            }
            else
            {
                collision.rigidbody.velocity = Vector2.zero;
            }
        }
    }
}
