using UnityEngine;

public class ShapeShifter : MonoBehaviour
{
    public enum Shape { Square, Triangle, Circle }
    public Shape currentShape = Shape.Square;
    public SpriteRenderer squareModel, triangleModel, circleModel;
    public GameObject squareCollider;
    public GameObject triangleCollider;
    public GameObject circleCollider;
    void Start()
    {
        triangleModel.sprite = SpriteGenerator.CreateTriangle();
        circleModel.sprite = SpriteGenerator.CreateCircle();
        SetModelActive();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) ChangeShape(Shape.Square);
        if (Input.GetKeyDown(KeyCode.Alpha2)) ChangeShape(Shape.Triangle);
        if (Input.GetKeyDown(KeyCode.Alpha3)) ChangeShape(Shape.Circle);
    }

    void ChangeShape(Shape newShape)
    {
        currentShape = newShape;
        SetModelActive();
    }

    void SetModelActive()
    {
        squareModel.gameObject.SetActive(currentShape == Shape.Square);
        triangleModel.gameObject.SetActive(currentShape == Shape.Triangle);
        circleModel.gameObject.SetActive(currentShape == Shape.Circle);
        squareCollider.SetActive(currentShape == Shape.Square);
        triangleCollider.SetActive(currentShape == Shape.Triangle);
        circleCollider.SetActive(currentShape == Shape.Circle);
    }
}