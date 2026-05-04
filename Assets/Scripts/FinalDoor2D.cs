using UnityEngine;

public class FinalDoor2D : MonoBehaviour
{
    public PressureButton2D button1, button2;

    void Update()
    {
        if (button1.pressed && button2.pressed) Destroy(gameObject);
    }
}