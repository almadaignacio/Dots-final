using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Zoom Settings")]
    public float zoomSpeed = 5f;
    public float minZoom = 10f;
    public float maxZoom = 60f;

    [Header("Movement Settings")]
    public float moveSpeed = 20f;

    [Header("Mouse Drag Settings")]
    public float dragSpeed = 1.5f;

    [Header("Smooth Movement")]
    public float smoothTime = 0.1f;

    [Header("Map Limits")]
    public float minX = -50f;
    public float maxX = 50f;
    public float minZ = -50f;
    public float maxZ = 50f;

    private Vector3 currentVelocity;
    private Vector3 lastMousePos;

    void Update()
    {
        HandleZoom();
        HandleKeyboardMovement();
        HandleMouseDrag();
        ClampPosition();
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0f)
        {
            Camera cam = Camera.main;

            if (!cam.orthographic)
            {
                float newFov = cam.fieldOfView - scroll * zoomSpeed;
                cam.fieldOfView = Mathf.Clamp(newFov, minZoom, maxZoom);
            }
            else
            {
                float newSize = cam.orthographicSize - scroll * zoomSpeed;
                cam.orthographicSize = Mathf.Clamp(newSize, minZoom, maxZoom);
            }
        }
    }

    void HandleKeyboardMovement()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(moveX, 0f, moveZ).normalized;
        Vector3 targetPos = transform.position + direction * moveSpeed * Time.deltaTime;

        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref currentVelocity, smoothTime);
    }

    void HandleMouseDrag()
    {
        if (Input.GetMouseButtonDown(2))
        {
            lastMousePos = Input.mousePosition;
        }

        if (Input.GetMouseButton(2))
        {
            Vector3 delta = Input.mousePosition - lastMousePos;
            lastMousePos = Input.mousePosition;

            Vector3 move = new Vector3(-delta.x, 0, -delta.y) * dragSpeed * Time.deltaTime;

            transform.Translate(move, Space.World);
        }
    }

    void ClampPosition()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        transform.position = pos;
    }
}
