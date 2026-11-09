using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class CameraDrag : MonoBehaviour
{
    private Vector2 mouseDelta;

    [SerializeField] private CinemachineCamera cam;
    [SerializeField] private int maxZoom;
    [SerializeField] private float zoomIncrement;
    private float height;
    private float width;

    [SerializeField] private Collider2D collider;

    private Vector2 currentMousePos;
    private Vector2 lastMousePosition;

    //test
    private List<GameObject> go = new List<GameObject>();
    [SerializeField] private GameObject prefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.rightButton.IsPressed())
        {
            currentMousePos = Mouse.current.position.ReadValue();

            height = cam.Lens.OrthographicSize * 2f;
            width = height * cam.Lens.Aspect;

            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                lastMousePosition = currentMousePos;
            }

            mouseDelta = currentMousePos - lastMousePosition;
            Vector3 moveVector = new Vector3(-mouseDelta.x * width / Screen.width, -mouseDelta.y * height / Screen.height, 0);
            transform.position += moveVector;

            lastMousePosition = currentMousePos;

            if (!collider.OverlapPoint(transform.position)) transform.position = collider.ClosestPoint(transform.position);
        }

        if (Mouse.current.scroll.y.ReadValue() > 0 && cam.Lens.OrthographicSize>1) cam.Lens.OrthographicSize -= zoomIncrement;
        if (Mouse.current.scroll.y.ReadValue() < 0 && cam.Lens.OrthographicSize<maxZoom) cam.Lens.OrthographicSize += zoomIncrement;

        /*if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            go.Add(Instantiate(prefab, position:Camera.main.ScreenToWorldPoint(position:Mouse.current.position.ReadValue())-new Vector3(0,0,Camera.main.transform.position.z), Quaternion.identity));
        }

        if (Mouse.current.middleButton.wasPressedThisFrame)
        {
            go.Add(Instantiate(prefab, position: Camera.main.ScreenToWorldPoint(position: Mouse.current.position.ReadValue()) - new Vector3(0, 0, Camera.main.transform.position.z), Quaternion.identity));
            go[go.Count-1].GetComponent<BolaScript>().Direction = -1;
        }

        foreach (GameObject o in go)
        {
            if(o.transform.position.y < -5)
            {
                Destroy(o);
                go.Remove(o);
                break;
            }
        }*/
    }
}
