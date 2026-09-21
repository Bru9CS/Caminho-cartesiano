using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class CameraDrag : MonoBehaviour
{
    private Vector2 mouseDelta;
    private bool move = false;

    [SerializeField] private Camera cam;
    private float height;
    private float width;

    [SerializeField] private Collider2D collider;

    private Vector2 currentMousePos;
    private Vector2 lastMousePosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        height = cam.orthographicSize*2f;
        width = height * cam.aspect;
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.rightButton.IsPressed())
        {
            currentMousePos = Mouse.current.position.ReadValue();

            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                lastMousePosition = currentMousePos;
            }

            //mouseDelta = Mouse.current.delta.ReadValue();
            mouseDelta = currentMousePos - lastMousePosition;
            Vector3 moveVector = new Vector3(-mouseDelta.x * width / Screen.width, -mouseDelta.y * height / Screen.height, 0);
            transform.position += moveVector;

            lastMousePosition = currentMousePos;

            if (!collider.OverlapPoint(transform.position)) transform.position = collider.ClosestPoint(transform.position);
        }
    }
}
