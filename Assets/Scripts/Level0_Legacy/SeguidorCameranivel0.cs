using UnityEngine;
public class SeguidorCameranivel0 : MonoBehaviour
{
    public Transform target;   
    public float smoothSpeed = 5f;
    void Start()
    {
        if (target == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) target = p.transform;
        }
    }
    void LateUpdate()
    {
        if (target == null) return;
        Vector3 desiredPosition = new Vector3(
            target.position.x,
            target.position.y,
            -10f
        );
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}
