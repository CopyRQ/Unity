using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5;
    private Rigidbody rb;
    private PlayerInput input;
    private Vector2 moveInput;
    [SerializeField] private float mouseSens = 0.1f;
    private Vector2 lookInput;
    [SerializeField] private Transform playerCam;
    private float cameraRotation = 0f;
    private float playerRotation = 0f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 1.1f;
    private bool isGrounded;
    [SerializeField] private float jumpSpeed = 5f;
    private bool jumpRequested;
    [SerializeField] private float sprintSpeed = 9f;
    private bool isSprinting;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        input = GetComponent<PlayerInput>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = input.actions["Move"].ReadValue<Vector2>();
        lookInput = input.actions["Look"].ReadValue<Vector2>();
        isSprinting = input.actions["Sprint"].IsPressed();
        if (input.actions["Jump"].WasPressedThisFrame())
        {
            jumpRequested = true;
        }

        cameraRotation = cameraRotation - lookInput.y * mouseSens;
        cameraRotation = Mathf.Clamp(cameraRotation, -90f, 90f);

        playerCam.localRotation = Quaternion.Euler(cameraRotation, 0f, 0f);
        playerRotation = playerRotation + lookInput.x * mouseSens;
    }

    void FixedUpdate()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayer);

        rb.MoveRotation(Quaternion.Euler(0f, playerRotation, 0f));

        Vector3 movement = transform.right * moveInput.x + transform.forward * moveInput.y;

        if (isSprinting)
        {
            movement = movement * sprintSpeed;
        }
        else
        {
            movement = movement * moveSpeed;
        }
        movement.y = rb.linearVelocity.y;

        if (jumpRequested && isGrounded)
        {
            movement.y = jumpSpeed;
        }

        jumpRequested = false;

        rb.linearVelocity = movement;        
    }
}
