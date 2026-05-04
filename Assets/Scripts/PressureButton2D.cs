using UnityEngine;

public class PressureButton2D : MonoBehaviour
{
    public bool pressed = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) pressed = true;
    }
}