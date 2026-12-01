using System.Numerics;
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
    private bool nearGround;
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
    [SerializeField] private float acceleration = 60f;
    [SerializeField] private float deceleration = 80f;
    [SerializeField] private float airAcceleration = 24f;
    [SerializeField] private float fastAirAcceleration = 15f;
    [SerializeField] private float airWishSpeed = 6f;
    [SerializeField] private float airControlThreshold = 11.4f;
    [SerializeField] private float maxAirSpeed = 20f;
    [SerializeField] private float slideDeceleration = 3f;
    [SerializeField] private float minimumSlideSpeed = 7f;

    private bool isSliding;
    private bool slideRequested;
    private bool wasGrounded;
    [SerializeField] private float airDragPerFailedJump = 1.5f;
    [SerializeField] private int maxFailedAirJumps = 5;
    [SerializeField] private float jumpPenaltyPerFailure = 0.04f;

    private int failedAirJumps = 0;
    private float activeJumpDrag = 0f;
    private bool jumpBuffered;
    [SerializeField] private bool showMovementDebug = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        input = GetComponent<PlayerInput>();
        playerCollider = GetComponent<CapsuleCollider>();
        playerCam.GetComponent<Camera>().nearClipPlane = 0.03f;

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

        if (input.actions["Crouch"].WasPressedThisFrame())
        {
            slideRequested = true;
        }

        if (input.actions["Jump"].WasPressedThisFrame())
        {
            jumpRequested = true;
        }

        cameraRotation = cameraRotation - lookInput.y * mouseSens;
        cameraRotation = Mathf.Clamp(cameraRotation, -90f, 90f);

        playerCam.localRotation = Quaternion.Euler(cameraRotation, 0f, 0f);
        playerRotation = playerRotation + lookInput.x * mouseSens;
    }

    private bool CanStandUp()
    {
        Vector3 standingPosition = rb.position;

        if (!nearGround)
        {
            standingPosition = standingPosition - Vector3.up * crouchProgress * 0.8f;
        }

        Vector3 bottom = standingPosition - Vector3.up * 0.45f;
        Vector3 top = standingPosition + Vector3.up * 0.55f;

        bool blocked = Physics.CheckCapsule(bottom, top, playerCollider.radius, groundLayer, QueryTriggerInteraction.Ignore);

        return !blocked;
    }
    private Vector3 AirMove(Vector3 velocity, Vector3 direction)
    {
        float speed = velocity.magnitude;

        float speedFactor = Mathf.Clamp01(speed / airControlThreshold);

        float control = Mathf.Lerp(airAcceleration, fastAirAcceleration, speedFactor);

        Vector3 wishDirection = direction.normalized;

        float speedInDirection = Vector3.Dot(velocity, wishDirection);

        float speedToAdd = airWishSpeed - speedInDirection;

        if (direction != Vector3.zero && speedToAdd > 0f)
        {
            float addedSpeed = Mathf.Min(speedToAdd, control * Time.fixedDeltaTime);

            velocity = velocity + wishDirection * addedSpeed;
        }

        return Vector3.ClampMagnitude(velocity, Mathf.Max(maxAirSpeed, speed));
    }

    void FixedUpdate()
    {
        nearGround = Physics.Raycast(rb.position, Vector3.down, groundCheckDistance, groundLayer, QueryTriggerInteraction.Ignore);

        isGrounded = nearGround && rb.linearVelocity.y <= 0.1f;

        float targetCrouch = 0f;

        if (isCrouching)
        {
            targetCrouch = 1f;
        }
        else if (crouchProgress > 0f && !CanStandUp())
        {
            targetCrouch = 1f;
        }

        float previousCrouchProgress = crouchProgress;

        crouchProgress = Mathf.MoveTowards(crouchProgress, targetCrouch, crouchTransitionSpeed * Time.fixedDeltaTime);

        float crouchDifference = crouchProgress - previousCrouchProgress;
        float heightChange = crouchDifference * 0.8f;

        if (!nearGround)
        {
            rb.position = rb.position + Vector3.up * heightChange;
        }

        playerCollider.height = Mathf.Lerp(2f, 1.2f, crouchProgress);

        float centerY = Mathf.Lerp(0f, -0.4f, crouchProgress);
        playerCollider.center = new Vector3(0f, centerY, 0f);

        float cameraY = Mathf.Lerp(0.75f, -0.05f, crouchProgress);
        playerCam.localPosition = new Vector3(0f, cameraY, 0f);

        float modelScaleY = Mathf.Lerp(1f, 0.6f, crouchProgress);
        playerModel.localScale = new Vector3(1f, modelScaleY, 1f);
        playerModel.localPosition = new Vector3(0f, centerY, 0f);

        rb.MoveRotation(Quaternion.Euler(0f, playerRotation, 0f));

        Vector3 movement = transform.right * moveInput.x + transform.forward * moveInput.y;

        if (isCrouching || crouchProgress > 0.01f)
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

        if (jumpRequested)
        {
            jumpBuffered = true;

            if (!isGrounded)
            {
                failedAirJumps = Mathf.Min(failedAirJumps + 1, maxFailedAirJumps);
            }
        }

        bool shouldJump = isGrounded && jumpBuffered;

        bool justLanded = isGrounded && !wasGrounded;

        if (isGrounded && isCrouching && currentVelocity.magnitude >= minimumSlideSpeed)
        {
            if (slideRequested || justLanded)
            {
                isSliding = true;
            }
        }

        slideRequested = false;

        float slideEndSpeed = crouchSpeed;

        if (moveInput == Vector2.zero)
        {
            slideEndSpeed = 0.05f;
        }

        if (!isCrouching || (isGrounded && currentVelocity.magnitude <= slideEndSpeed))
        {
            isSliding = false;
        }

        wasGrounded = isGrounded;

        float changeSpeed = acceleration;

        if (shouldJump)
        {
            movement = currentVelocity;
        }
        else if (isSliding && isGrounded)
        {
            movement = Vector3.zero;
            changeSpeed = slideDeceleration;
        }
        else if (isGrounded)
        {
            if (moveInput == Vector2.zero)
            {
                changeSpeed = deceleration;
            }
        }
        else
        {
            Vector3 airDirection = transform.right * moveInput.x + transform.forward * moveInput.y;

            movement = AirMove(currentVelocity, airDirection);
            if (Mathf.Abs(moveInput.x) > 0.01f && Mathf.Abs(moveInput.y) < 0.01f)
            {
                wishDirection = (wishDirection + transform.forward * airStrafeForwardInfluence).normalized;
            }
            
            float wishSpeed = Mathf.Min(movement.magnitude, airWishSpeed);

            if (moveInput.y > 0.01f && Mathf.Abs(moveInput.x) < 0.01f)
            {
                wishSpeed = movement.magnitude;
            }

            float speedInDirection = Vector3.Dot(currentVelocity, wishDirection);
            float speedToAdd = wishSpeed - speedInDirection;

            movement = currentVelocity;

            if (moveInput != Vector2.zero && speedToAdd > 0f)
            {
                float addedSpeed = Mathf.Min(speedToAdd, airAcceleration * Time.fixedDeltaTime);

                movement = movement + wishDirection * addedSpeed;

                movement = Vector3.ClampMagnitude(movement, Mathf.Max(maxAirSpeed, currentVelocity.magnitude));
            }
        }



        if (isGrounded)
        {
            movement = Vector3.MoveTowards(currentVelocity, movement, changeSpeed * Time.fixedDeltaTime);
        }

        if (!isGrounded)
        {
            movement = movement * Mathf.Exp(-activeJumpDrag * Time.fixedDeltaTime);
        }

        movement.y = rb.linearVelocity.y;

        if (shouldJump)
        {
            float jumpStrength = Mathf.Max(0.8f, 1f - failedAirJumps * jumpPenaltyPerFailure);

            movement.y = jumpSpeed * jumpStrength;

            activeJumpDrag = failedAirJumps * airDragPerFailedJump;

            failedAirJumps = 0;
            jumpBuffered = false;
        }

        jumpRequested = false;

        rb.linearVelocity = movement;        
    }
        void OnGUI()
    {
        if (!showMovementDebug)
        {
            return;
        }
        Vector3 horizontalVelocity = rb.linearVelocity;
        horizontalVelocity.y = 0f;

        float horizontalSpeed = horizontalVelocity.magnitude;
        string movementState = "Walking";

        if (!isGrounded)
        {
            movementState = "Airborne";
        }
        else if (isSliding)
        {
            movementState = "Sliding";
        }
        else if (crouchProgress > 0.01f)
        {
            movementState = "Crouching";
        }
        else if (isSprinting)
        {
            movementState = "Sprinting";
        }
        else if (horizontalSpeed < 0.05f)
        {
            movementState = "Idle";
        }
        GUI.Box(new Rect(10, 10, 260, 210), "Movement Debug");

        GUI.Label(new Rect(20, 40, 240, 25), $"Speed: {horizontalSpeed:F2} m/s");

        GUI.Label(new Rect(20, 65, 240, 25), $"State: {movementState}");

        GUI.Label(new Rect(20, 90, 240, 25), $"Vertical Velocity: {rb.linearVelocity.y:F2}");

        GUI.Label(new Rect(20, 115, 240, 25), $"Failed Jumps: {failedAirJumps}");

        GUI.Label(new Rect(20, 140, 240, 25), $"Active Air Drag: {activeJumpDrag:F2}");

        GUI.Label(new Rect(20, 165, 240, 25), $"Grounded: {isGrounded}");

        GUI.Label(new Rect(20, 190, 240, 25), $"Sliding: {isSliding}");
    }
}
