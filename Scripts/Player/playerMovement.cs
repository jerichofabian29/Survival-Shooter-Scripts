using TMPro;
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    Ray ray;
    [SerializeField] RaycastHit hit;
    [SerializeField] float speed = 15f;
    Rigidbody rb;

    public float moveSpeed = 15f;
    public float mouseSensitivity = 0.5f;

    public bool isLevel3 = false;

    // private Camera playerCamera;
    private float xRotation = 0f;
    public Transform cameraHolder;

    void Start()
    {
       rb = GetComponent<Rigidbody>();
        
        if(isLevel3)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
        if(isLevel3 == false && cameraHolder == null)
        {
            ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            Debug.DrawRay(ray.origin, ray.direction * 100, Color.red);

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.gameObject.CompareTag("Ground") || hit.collider.gameObject.CompareTag("Wall") || hit.collider.gameObject.CompareTag("Chase Zone"))
                {
                    Vector3 targetPosition = new Vector3(hit.point.x, transform.position.y, hit.point.z);
                    transform.LookAt(targetPosition);

                    if (Input.GetKey(KeyCode.W))
                    {
                        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
                    }
                }
            }
        }
        else
        {
            HandleMouseLook();
            HandleMovement();
        }

        if(Input.GetKeyDown(KeyCode.LeftAlt))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if(Input.GetKeyUp(KeyCode.LeftAlt))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Rotate the player horizontally
        transform.Rotate(Vector3.up * mouseX);

        // Rotate the camera vertically (clamped)
        xRotation -= mouseY; // Invert the mouse Y for realistic looking
        xRotation = Mathf.Clamp(xRotation, -30f, 20f);
        cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    void HandleMovement()
    {
        float moveZ = 0f;
        float moveX = 0f;

        if (Input.GetKey(KeyCode.W))
            moveZ = 1f;
        else if (Input.GetKey(KeyCode.S))
            moveZ = -1f;

        if (Input.GetKey(KeyCode.D))
            moveX = 1f;
        else if (Input.GetKey(KeyCode.A))
            moveX = -1f;

        //Combine forward and backward and sideways movement
        Vector3 move = (transform.forward * moveZ + transform.right * moveX).normalized * moveSpeed; // normalizing to prevent faster diagonal movement

        rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);

        //Vector3 inputDir = (transform.forward * moveZ + transform.right * moveX).normalized;

        //RaycastHit groundHit;
        //Vector3 moveDir = inputDir;

        //if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, out groundHit, 2f))
        //{
        //    Vector3 groundNormal = groundHit.normal;

        //    // Project movement onto the slope
        //    moveDir = Vector3.ProjectOnPlane(inputDir, groundNormal).normalized;
        //}

        //rb.linearVelocity = new Vector3(moveDir.x * moveSpeed, rb.linearVelocity.y, moveDir.z * moveSpeed);
    }
}
