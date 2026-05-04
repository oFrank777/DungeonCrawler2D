using UnityEngine;

public class Patrol : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 2f;
    private int nextWP;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (waypoints.Length > 0) nextWP = 0;
    }

    void Update()
    {
        if (waypoints.Length == 0) return;
        Vector2 target = waypoints[nextWP].position;
        Vector2 dir = (target - (Vector2)transform.position).normalized;
        rb.linearVelocity = dir * speed;
        // Girar sprite hacia la direcci�n
        if (dir != Vector2.zero) transform.right = dir;
        if (Vector2.Distance(transform.position, target) < 0.1f)
            nextWP = (nextWP + 1) % waypoints.Length;
    }
}