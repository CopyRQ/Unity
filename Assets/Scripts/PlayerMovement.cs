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
    [SerializeField] private float crouchTransitionSpeed = 15f;
    private float crouchProgress = 0f;
    [SerializeField] private float acceleration = 30f;
    [SerializeField] private float deceleration = 40f;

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
        float targetCrouch = 0f;

        if (isCrouching)
        {
            targetCrouch = 1f;
        }

        crouchProgress = Mathf.MoveTowards(crouchProgress, targetCrouch, crouchTransitionSpeed * Time.fixedDeltaTime);

        playerCollider.height = Mathf.Lerp(2f, 1.2f, crouchProgress);

        float centerY = Mathf.Lerp(0f, -0.4f, crouchProgress);
        playerCollider.center = new Vector3(0f, centerY, 0f);

        float cameraY = Mathf.Lerp(1f, 0.2f, crouchProgress);
        playerCam.localPosition = new Vector3(0f, cameraY, 0f);

        float modelScaleY = Mathf.Lerp(1f, 0.6f, crouchProgress);
        playerModel.localScale = new Vector3(1f, modelScaleY, 1f);
        playerModel.localPosition = new Vector3(0f, centerY, 0f);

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
        
        Vector3 currentVelocity = rb.linearVelocity;
        currentVelocity.y = 0f;
        float changeSpeed = acceleration;

        if (moveInput == Vector2.zero)
        {
            changeSpeed = deceleration;
        }

        movement = Vector3.MoveTowards(currentVelocity, movement, changeSpeed * Time.fixedDeltaTime);

        movement.y = rb.linearVelocity.y;

        if (jumpRequested && isGrounded)
        {
            movement.y = jumpSpeed;
        }

        jumpRequested = false;

        rb.linearVelocity = movement;        
    }
}
