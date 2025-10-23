using UnityEngine;

public class RTSCamera : MonoBehaviour
{

    public float moveSpeed = 20f;
    public float screenEdgeSize = 10f;
    public bool useScreenEdgeScroll = true;


    public float zoomSpeed = 10f;
    public float minZoom = 10f;
    public float maxZoom = 50f;


    public float rotationSpeed = 100f;
    public bool enableRotation = true;

    public bool useBoundaries = true;
    public float minX = -50f;
    public float maxX = 50f;
    public float minZ = -50f;
    public float maxZ = 50f;

    private Vector3 targetPosition;
    private float currentZoom;

    void Start()
    {
        targetPosition = transform.position;
        currentZoom = transform.position.y;
    }

    void Update()
    {
        HandleMovement();
        HandleZoom();

        if (enableRotation)
            HandleRotation();
    }

    void HandleMovement()
    {
        Vector3 move = Vector3.zero;

       
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            move += transform.forward;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            move -= transform.forward;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            move -= transform.right;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            move += transform.right;

     
        //if (useScreenEdgeScroll)
        //{
        //    if (Input.mousePosition.x > Screen.width - screenEdgeSize)
        //        move += transform.right;
        //    if (Input.mousePosition.x < screenEdgeSize)
        //        move -= transform.right;
        //    if (Input.mousePosition.y > Screen.height - screenEdgeSize)
        //        move += transform.forward;
        //    if (Input.mousePosition.y < screenEdgeSize)
        //        move -= transform.forward;
        //}

        move.y = 0; 
        targetPosition += move.normalized * moveSpeed * Time.deltaTime;

       
        if (useBoundaries)
        {
            targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
            targetPosition.z = Mathf.Clamp(targetPosition.z, minZ, maxZ);
        }

        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * 5f);
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0)
        {
            currentZoom -= scroll * zoomSpeed;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);

            targetPosition.y = currentZoom;
        }
    }

    void HandleRotation()
    {
        
        if (Input.GetKey(KeyCode.Q))
            transform.Rotate(Vector3.up, -rotationSpeed * Time.deltaTime, Space.World);
        if (Input.GetKey(KeyCode.E))
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

      
        if (Input.GetMouseButton(2))
        {
            float rotationX = Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            transform.Rotate(Vector3.up, rotationX, Space.World);
        }
    }
}