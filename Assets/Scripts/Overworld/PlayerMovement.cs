using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour, ISaveable
{
    // movement variables
    public float moveSpeed = 5f;
    public float acceleration = 10f;
    public float jumpForce = 5f;
    public LayerMask groundLayer;
    public float groundCheckDistance = 0.05f;
    private bool isGrounded;

    // camera mouse control variables
    private Vector2 currentLook;
    private Vector2 lookVelocity;
    public float lookSmoothTime = 0.05f;
    public float mouseSensitivity = 0.5f;
    public float maxLookAngle = 40f;

    // references
    public Transform cameraPivot;

    public static Transform playerTransform;

    private Rigidbody rb;
    private Collider col;

    private Vector2 moveInput;
    private Vector2 lookInput;

    private float verticalRotation = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();

        playerTransform = transform;
    }

    void Start()
    {
        GameManager.instance.LockCursor();

        if (GameManager.instance.hasReturnPosition)
        {
            transform.position = GameManager.instance.returnPosition;
            GameManager.instance.hasReturnPosition = false;
        }
    }

    #region UPDATE
    void FixedUpdate()
    {
        isGrounded = CheckGrounded();
        Move();
    }

    void LateUpdate()
    {
        Look();
    }
    #endregion

    bool CheckGrounded()
    {
        Vector3 origin = col.bounds.center;
        float rayLength = col.bounds.extents.y + groundCheckDistance;

        return Physics.Raycast(origin, Vector3.down, rayLength, groundLayer);
    }

    #region CONTROL METHODS
    void Move()
    {
        if (moveInput == Vector2.zero)  // slow down
        {
            rb.linearVelocity = new Vector3(
                Mathf.Lerp(rb.linearVelocity.x, 0, Time.fixedDeltaTime * 5f),
                rb.linearVelocity.y,
                Mathf.Lerp(rb.linearVelocity.z, 0, Time.fixedDeltaTime * 5f)
            );
        }

        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        Vector3 targetVelocity = (forward * moveInput.y + right * moveInput.x) * moveSpeed;

        Vector3 velocity = rb.linearVelocity;

        Vector3 velocityChange = (targetVelocity - new Vector3(velocity.x, 0, velocity.z)) * acceleration;

        rb.AddForce(new Vector3(velocityChange.x, 0, velocityChange.z), ForceMode.Acceleration);

        if (isGrounded && rb.linearVelocity.y <= 0)
        {
            rb.AddForce(Vector3.down * 5f, ForceMode.Acceleration);
        }
    }

    void Look()
    {
        // smoothes down the input
        currentLook = Vector2.SmoothDamp(currentLook, lookInput, ref lookVelocity, lookSmoothTime);

        // player horizontal rotation
        transform.Rotate(currentLook.x * mouseSensitivity * Vector3.up);

        // camera vertical rotation
        verticalRotation -= currentLook.y * mouseSensitivity;
        verticalRotation = Mathf.Clamp(verticalRotation, -maxLookAngle, maxLookAngle);

        cameraPivot.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }
    #endregion

    #region INPUT SYSTEM CALLBACKS
    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void Look(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (!context.started) 
        {
            return;
        }

        if (isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z); // reset Y
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
    #endregion

    #region SAVE
    struct PlayerMovementSaveData
    {
        public float[] position;

        // more as needed
    }

    string ISaveable.UID => "PlayerMovement";
    object ISaveable.CaptureState()
    {
        return new PlayerMovementSaveData
        {
            position = new float[] {transform.position.x, transform.position.y, transform.position.z},
        };
    }

    void ISaveable.LoadState(string state)
    {
        PlayerMovementSaveData save = JsonUtility.FromJson<PlayerMovementSaveData>(state);
        transform.position = new Vector3
        (
            save.position[0],
            save.position[1],
            save.position[2]
        );
    }
    #endregion
}