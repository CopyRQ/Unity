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
    [SerializeField] private float sprintSpeed = 10f;
    private bool isSprinting;
    [SerializeField] private float crouchSpeed = 4f;
    private bool isCrouching;
    private CapsuleCollider playerCollider;
    [SerializeField] private Transform playerModel;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        input = GetComponent<PlayerInput>();
        playerCollider = GetComponent<CapsuleCollider>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = input.actions["Move"].ReadValue<Vector2>();
        lookInput = input.actions["Look"].ReadValue<Vector2>();
        isSprinting = input.actions["Sprint"].IsPressed();
        isCrouching = input.actions["Crouch"].IsPressed();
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
        if (isCrouching)
        {
            playerCollider.height = 1.2f;
            playerCollider.center = new Vector3(0f, -0.4f, 0f);
            playerCam.localPosition = new Vector3(0f, 0.2f, 0f);

            playerModel.localScale = new Vector3(1f, 0.6f, 1f);
            playerModel.localPosition = new Vector3(0f, -0.4f, 0f);
        }
        else
        {
            playerCollider.height = 2f;
            playerCollider.center = new Vector3(0f, 0f, 0f);
            playerCam.localPosition = new Vector3(0f, 1f, 0f);
            
            playerModel.localScale = new Vector3(1f, 1f, 1f);
            playerModel.localPosition = new Vector3(0f, 0f, 0f);
        }
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayer);

        rb.MoveRotation(Quaternion.Euler(0f, playerRotation, 0f));

        Vector3 movement = transform.right * moveInput.x + transform.forward * moveInput.y;

        if (isCrouching)
        {
            movement = movement * crouchSpeed;
        }
        else if(isSprinting)
        {
            movement = movement * sprintSpeed;
        } else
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
