using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform playerCam;

    [SerializeField]
    private Transform playerModel;

    private Rigidbody rb;
    private PlayerInput input;
    private CapsuleCollider playerCollider;

    [Header("Input")]
    private Vector2 moveInput;
    private Vector2 lookInput;

    [Header("Base Movement")]
    [SerializeField]
    private float moveSpeed = 5;

    [Header("Camera")]
    [SerializeField]
    private float mouseSens = 0.1f;

    [SerializeField]
    private bool thirdPerson = true;

    [SerializeField]
    private float thirdPersonDistance = 3.5f;

    [SerializeField]
    private float shoulderOffset = 0.7f;

    [SerializeField]
    private float cameraCollisionRadius = 0.15f;

    [SerializeField]
    private LayerMask cameraCollisionMask;

    private float cameraRotation = 0f;
    private float playerRotation = 0f;

    [Header("Ground Detection")]
    [SerializeField]
    private LayerMask groundLayer;

    [SerializeField]
    private float groundProbeDistance = 0.1f;

    [SerializeField]
    private float maxGroundAngle = 55f;
    private Vector3 groundNormal = Vector3.up;
    private float groundAngle;
    private bool onSlope;
    private bool isGrounded;
    private bool nearGround;

    [Header("Jumping")]
    [SerializeField]
    private float jumpSpeed = 5f;

    [SerializeField]
    private float baseGravity = 20.32f;

    [SerializeField]
    private float gravityScale = 0.75f;
    private bool jumpRequested;

    [Header("Sprint")]
    [SerializeField]
    private float sprintSpeed = 10f;
    private bool isSprinting;
    private bool sprintBlocked;

    [Header("Crouching")]
    [SerializeField]
    private float crouchSpeed = 4f;
    private bool isCrouching;

    [SerializeField]
    private float crouchTransitionSpeed = 15f;
    private float crouchProgress = 0f;

    [Header("Ground Acceleration")]
    [SerializeField]
    private float groundAcceleration = 10f;

    [SerializeField]
    private float groundFriction = 4f;

    [SerializeField]
    private float stopSpeed = 2.54f;

    [Header("Air Control")]
    [SerializeField]
    private float airAcceleration = 10f;

    [SerializeField]
    private float slowAirControlSpeed = 2.032f;

    [SerializeField]
    private float fastAirControlSpeed = 1.27f;

    [SerializeField]
    private float airControlThreshold = 11.43f;

    [SerializeField]
    private float airControlMultiplier = 1.44f;

    [SerializeField]
    private float airAccelerationMultiplier = 1.1f;

    [Header("Sliding")]
    [SerializeField]
    private float slideDeceleration = 3f;

    [SerializeField]
    private float minimumSlideSpeed = 7f;
    private bool isSliding;
    private bool wasGrounded;

    [SerializeField]
    private float lateSlideDeceleration = 6f;

    [SerializeField]
    private float slopeSlideDeceleration = 0.2f;

    [SerializeField]
    private float slideTurnSpeed = 90f;

    [SerializeField]
    private float minimumSlideTurnAngle = 5f;

    [SerializeField]
    private float minimumSlideSustainSpeed = 4.318f;
    private float slideGraceRemaining;

    [Header("Ground Dash Slide")]
    [SerializeField]
    private float dashSlideLateFriction = 3.1875f;
    private bool slideFromGroundDash;
    private float slideGroundTime;
    private bool wasOnSlope;

    [SerializeField]
    private float minimumSlideHopTime = 0.5f;

    [SerializeField]
    private float earlySlideHopMultiplier = 0.65f;
    private bool slideHopUsed;
    private bool crouchStored;
    private bool slideStored;
    private bool slideHopAllowed;

    [Header("Air Drag")]
    [SerializeField]
    private float baseAirDrag = 0.2f;

    [SerializeField]
    private float airDragPerFailedJump = 1.5f;

    [SerializeField]
    private int maxFailedAirJumps = 5;
    private int failedAirJumps = 0;
    private float activeJumpDrag = 0f;

    [Header("Debug")]
    [SerializeField]
    private bool showMovementDebug = true;

    [Header("Stamina")]
    [SerializeField]
    private float maxStamina = 3f;

    [SerializeField]
    private float staminaRechargeTime = 4.5f;
    private float stamina;

    [Header("Air Jump")]
    [SerializeField]
    private float airJumpSpeed = 5f;
    private bool airJumpUsed;

    [Header("Ground Dash")]
    [SerializeField]
    private float dashSpeed = 14.7f;

    [SerializeField]
    private float dashDuration = 0.68f;

    [SerializeField]
    private float dashStaminaCost = 1f;
    private bool dashRequested;
    private float dashTimeRemaining;
    private Vector3 dashDirection;

    [SerializeField]
    private float dashJumpWindowStart = 0.3f;

    [SerializeField]
    private float dashJumpWindowEnd = 0.55f;

    [SerializeField]
    private float dashJumpSpeed = 20.65f;

    [SerializeField]
    private float dashJumpHeightSpeed = 5f;

    [SerializeField]
    private float dashJumpStaminaCost = 1f;
    private bool dashJumpAttempted;
    private string dashJumpResult = "None";

    [Header("Dash Jump Air Control")]
    [SerializeField]
    private float dashJumpAirControlMultiplier = 1.3f;

    [SerializeField]
    private float dashJumpAirControlDuration = 0.25f;
    private float dashJumpControlRemaining;

    [Header("Air Dash")]
    [SerializeField]
    private float airDashSpeed = 17f;

    [SerializeField]
    private float airDashDuration = 0.47f;

    [SerializeField]
    private float airDashDirectionalCap = 17.8f;

    private bool airDashUsed;
    private float airDashTimeRemaining;

    [Header("Down Dash")]
    [SerializeField]
    private float downDashSpeed = 18f;

    [SerializeField]
    private float downDashWindow = 0.44f;

    [SerializeField]
    private float downDashStaminaCost = 0.5f;

    private bool crouchPressed;
    private bool downDashUsed;
    private float downDashTapRemaining;

    [Header("Wall Jump")]
    [SerializeField]
    private float wallJumpMaxLateralSpeed = 2.54f;

    [SerializeField]
    private float wallJumpLateralFalloffStart = 6.35f;

    [SerializeField]
    private float wallJumpLateralFalloffEnd = 13.97f;

    [SerializeField]
    private float wallDetectionDistance = 0.2032f;

    [SerializeField]
    private float wallJumpUpSpeed = 13.335f;

    [SerializeField]
    private float wallJumpMinOutSpeed = 5.715f;

    [SerializeField]
    private float wallJumpMaxOutSpeed = 7.874f;

    [SerializeField]
    private float wallJumpStaminaCost = 0.5f;

    [SerializeField]
    private float wallJumpRecoveryTime = 1.25f;

    [SerializeField]
    private float wallJumpMinimumPower = 0.2f;

    [SerializeField]
    private float wallJumpCooldown = 0.15f;
    private bool nearWall;
    private Vector3 wallNormal;
    private Vector3 wallContactNormal;
    private int wallJumpCount;
    private float wallJumpFatigueRemaining;
    private float wallJumpCooldownRemaining;

    [SerializeField]
    private float wallJumpAirDrag = 0.6f;

    [SerializeField]
    private float wallJumpDragDuration = 0.5f;

    private float wallJumpDragRemaining;

    [Header("Wall Sliding")]
    [SerializeField]
    private float wallSlideTerminalSpeed = 15.24f;

    [SerializeField]
    private float wallGripDistance = 0.05f;

    private bool isWallSliding;
    private float wallDistance;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.maxLinearVelocity = 100f;
        input = GetComponent<PlayerInput>();
        playerCollider = GetComponent<CapsuleCollider>();
        playerCam.GetComponent<Camera>().nearClipPlane = 0.03f;
        stamina = maxStamina;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = input.actions["Move"].ReadValue<Vector2>();
        lookInput = input.actions["Look"].ReadValue<Vector2>();
        if (input.actions["ToggleCamera"].WasPressedThisFrame())
        {
            thirdPerson = !thirdPerson;
        }

        isCrouching = input.actions["Crouch"].IsPressed();
        if (input.actions["Crouch"].WasPressedThisFrame())
        {
            crouchPressed = true;
        }

        if (input.actions["Dash"].WasPressedThisFrame())
        {
            dashRequested = true;
        }

        if (input.actions["Jump"].WasPressedThisFrame())
        {
            jumpRequested = true;
        }

        cameraRotation = cameraRotation - lookInput.y * mouseSens;
        cameraRotation = Mathf.Clamp(cameraRotation, -90f, 90f);

        playerRotation = playerRotation + lookInput.x * mouseSens;
    }

    void LateUpdate()
    {
        float cameraHeight = Mathf.Lerp(0.75f, -0.05f, crouchProgress);

        Vector3 pivot = transform.position + Vector3.up * cameraHeight;

        Quaternion viewRotation = Quaternion.Euler(cameraRotation, playerRotation, 0f);

        if (!thirdPerson)
        {
            playerCam.SetPositionAndRotation(pivot, viewRotation);

            playerModel.gameObject.SetActive(false);

            return;
        }

        Vector3 cameraOffset = viewRotation * new Vector3(shoulderOffset, 0f, -thirdPersonDistance);

        float cameraDistance = cameraOffset.magnitude;

        Vector3 cameraDirection = cameraOffset.normalized;

        if (
            Physics.SphereCast(
                pivot,
                cameraCollisionRadius,
                cameraDirection,
                out RaycastHit cameraHit,
                cameraDistance,
                cameraCollisionMask,
                QueryTriggerInteraction.Ignore
            )
        )
        {
            cameraDistance = Mathf.Max(0f, cameraHit.distance - 0.05f);
        }

        Vector3 finalCameraPosition = pivot + cameraDirection * cameraDistance;

        playerCam.SetPositionAndRotation(finalCameraPosition, viewRotation);

        playerModel.gameObject.SetActive(cameraDistance > 0.8f);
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

        bool blocked = Physics.CheckCapsule(
            bottom,
            top,
            playerCollider.radius,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );

        return !blocked;
    }

    private Vector3 ApplyGroundFriction(Vector3 velocity)
    {
        float speed = velocity.magnitude;

        if (speed < 0.01f)
        {
            return Vector3.zero;
        }

        float control = Mathf.Max(speed, stopSpeed);

        float speedDrop = control * groundFriction * Time.fixedDeltaTime;

        float newSpeed = Mathf.Max(0f, speed - speedDrop);

        return velocity * (newSpeed / speed);
    }

    private Vector3 GroundMove(Vector3 velocity, Vector3 desiredMovement)
    {
        velocity = ApplyGroundFriction(velocity);

        float wishSpeed = desiredMovement.magnitude;

        if (wishSpeed < 0.01f)
        {
            return velocity;
        }

        Vector3 wishDirection = desiredMovement.normalized;

        float speedInDirection = Vector3.Dot(velocity, wishDirection);

        float speedToAdd = wishSpeed - speedInDirection;

        if (speedToAdd <= 0f)
        {
            return velocity;
        }

        float addedSpeed = Mathf.Min(
            speedToAdd,
            groundAcceleration * wishSpeed * Time.fixedDeltaTime
        );

        velocity += wishDirection * addedSpeed;

        return velocity;
    }

    private Vector3 AirMove(Vector3 velocity, Vector3 direction)
    {
        if (direction == Vector3.zero)
        {
            return velocity;
        }

        float speed = velocity.magnitude;

        float controlSpeed = slowAirControlSpeed;

        if (speed >= airControlThreshold)
        {
            controlSpeed = fastAirControlSpeed;
        }

        controlSpeed *= airControlMultiplier;

        if (dashJumpControlRemaining > 0f)
        {
            controlSpeed *= dashJumpAirControlMultiplier;
        }

        Vector3 wishDirection = direction.normalized;

        float wishSpeed = moveSpeed * Mathf.Clamp01(direction.magnitude);

        float directionalLimit = Mathf.Min(wishSpeed, controlSpeed);

        float speedInDirection = Vector3.Dot(velocity, wishDirection);

        float speedToAdd = directionalLimit - speedInDirection;

        if (speedToAdd <= 0f)
        {
            return velocity;
        }

        float addedSpeed = Mathf.Min(
            speedToAdd,
            airAcceleration * airAccelerationMultiplier * wishSpeed * Time.fixedDeltaTime
        );

        velocity += wishDirection * addedSpeed;

        return velocity;
    }

    private bool TrySpendStamina(float amount)
    {
        if (stamina < amount)
        {
            return false;
        }

        stamina = stamina - amount;

        return true;
    }

    private bool IsDashJumpWindowOpen()
    {
        float dashElapsed = dashDuration - dashTimeRemaining;

        return dashTimeRemaining > 0f
            && dashElapsed >= dashJumpWindowStart
            && dashElapsed <= dashJumpWindowEnd;
    }

    private Vector3 CalculateAirDashVelocity(Vector3 velocity, Vector3 direction)
    {
        Vector3 normalizedDirection = direction.normalized;

        float speedInDirection = Vector3.Dot(velocity, normalizedDirection);

        float targetDirectionalSpeed = Mathf.Min(
            speedInDirection + airDashSpeed,
            airDashDirectionalCap
        );

        float velocityChange = targetDirectionalSpeed - speedInDirection;

        return velocity + normalizedDirection * velocityChange;
    }

    private void CheckGround()
    {
        float radius = playerCollider.radius;

        Vector3 probeOrigin = rb.position + playerCollider.center;

        probeOrigin = probeOrigin - Vector3.up * (playerCollider.height / 2f - radius);

        nearGround = Physics.SphereCast(
            probeOrigin,
            radius - 0.03f,
            Vector3.down,
            out RaycastHit groundHit,
            groundProbeDistance,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );

        groundNormal = nearGround ? groundHit.normal : Vector3.up;

        groundAngle = Vector3.Angle(groundNormal, Vector3.up);

        nearGround = nearGround && groundAngle <= maxGroundAngle;

        isGrounded = nearGround && Vector3.Dot(rb.linearVelocity, groundNormal) <= 0.1f;

        onSlope = isGrounded && groundAngle > 3f;
    }

    private void CheckWalls()
    {
        nearWall = false;
        wallNormal = Vector3.zero;
        wallContactNormal = Vector3.zero;

        wallDistance = float.MaxValue;

        if (isGrounded)
        {
            return;
        }

        float radius = playerCollider.radius;
        float skin = 0.03f;

        Vector3 center = rb.position + playerCollider.center;

        float halfSegment = playerCollider.height / 2f - radius;

        Vector3 top = center + Vector3.up * halfSegment;

        Vector3 bottom = center - Vector3.up * halfSegment;

        float closestDistance = float.MaxValue;

        for (int i = 0; i < 16; i++)
        {
            Vector3 direction = Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward;

            if (
                Physics.CapsuleCast(
                    top,
                    bottom,
                    radius - skin,
                    direction,
                    out RaycastHit hit,
                    wallDetectionDistance + skin,
                    groundLayer,
                    QueryTriggerInteraction.Ignore
                )
            )
            {
                Vector3 axisPoint = new Vector3(
                    center.x,
                    Mathf.Clamp(hit.point.y, bottom.y, top.y),
                    center.z
                );

                Vector3 contactNormal = (axisPoint - hit.point).normalized;

                Vector3 horizontalNormal = new Vector3(contactNormal.x, 0f, contactNormal.z);

                if (horizontalNormal.sqrMagnitude < 0.04f || contactNormal.y < -0.3f)
                {
                    continue;
                }

                horizontalNormal.Normalize();

                if (Mathf.Abs(hit.normal.y) > 0.3f)
                {
                    Vector3 sideOrigin = hit.point + horizontalNormal * 0.15f - Vector3.up * 0.08f;

                    bool validSide = Physics.Raycast(
                        sideOrigin,
                        -horizontalNormal,
                        out RaycastHit sideHit,
                        0.3f,
                        groundLayer,
                        QueryTriggerInteraction.Ignore
                    );

                    if (
                        !validSide
                        || sideHit.collider != hit.collider
                        || Mathf.Abs(sideHit.normal.y) > 0.3f
                    )
                    {
                        continue;
                    }
                }

                if (hit.distance < closestDistance)
                {
                    closestDistance = hit.distance;

                    wallDistance = Mathf.Max(0f, hit.distance - skin);

                    wallNormal = horizontalNormal;
                    wallContactNormal = contactNormal;

                    nearWall = true;
                }
            }
        }
    }

    private Vector3 CalculateWallJumpVelocity(Vector3 velocity, Vector3 direction)
    {
        float alignment = Vector3.Dot(direction.normalized, wallNormal);

        float outwardSpeed = Mathf.Lerp(
            wallJumpMinOutSpeed,
            wallJumpMaxOutSpeed,
            (alignment + 1f) / 2f
        );

        float fatiguePower = 1f - Mathf.Clamp01(wallJumpFatigueRemaining / wallJumpRecoveryTime);

        fatiguePower = Mathf.Lerp(wallJumpMinimumPower, 1f, fatiguePower);

        float verticalMultiplier = Mathf.Lerp(1f, 0.75f, Mathf.Max(0f, alignment));

        float inwardSpeed = Mathf.Min(0f, Vector3.Dot(velocity, wallNormal));

        Vector3 preservedVelocity = velocity - wallNormal * inwardSpeed;

        Vector3 wallPush = wallContactNormal * outwardSpeed;

        Vector3 launchVelocity = preservedVelocity + wallPush;
        Vector3 wallTangent = Vector3.Cross(Vector3.up, wallNormal).normalized;

        float lateralInput = Vector3.Dot(direction, wallTangent);

        float alongWallSpeed = Mathf.Abs(Vector3.Dot(velocity, wallTangent));

        float lateralPower =
            1f
            - Mathf.InverseLerp(
                wallJumpLateralFalloffStart,
                wallJumpLateralFalloffEnd,
                alongWallSpeed
            );

        launchVelocity += wallTangent * lateralInput * wallJumpMaxLateralSpeed * lateralPower;

        launchVelocity.y = (wallJumpUpSpeed * verticalMultiplier + wallPush.y) * fatiguePower;

        return launchVelocity;
    }

    private bool TryWallJump(Vector3 velocity, Vector3 direction, out Vector3 launchVelocity)
    {
        launchVelocity = Vector3.zero;

        if (!nearWall || wallJumpCooldownRemaining > 0f)
        {
            return false;
        }

        if (wallJumpCount > 0)
        {
            if (!TrySpendStamina(wallJumpStaminaCost))
            {
                return false;
            }
        }

        launchVelocity = CalculateWallJumpVelocity(velocity, direction);

        wallJumpCount++;

        wallJumpFatigueRemaining = wallJumpRecoveryTime;

        wallJumpCooldownRemaining = wallJumpCooldown;

        wallJumpDragRemaining = wallJumpDragDuration;

        return true;
    }

    private void UpdateWallSlide(Vector3 direction, Vector3 velocity)
    {
        isWallSliding = false;

        if (isGrounded || !nearWall)
        {
            return;
        }
        if (wallDistance > wallGripDistance || Mathf.Abs(wallContactNormal.y) > 0.3f)
        {
            return;
        }

        if (velocity.y >= 0f)
        {
            return;
        }

        float alignment = Vector3.Dot(direction.normalized, wallNormal);

        isWallSliding = alignment < -0.1f;
    }

    private Vector3 SlideMove(Vector3 velocity, Vector3 direction)
    {
        velocity = Vector3.ProjectOnPlane(velocity, groundNormal);
        Vector3 slideInput = Vector3.ProjectOnPlane(direction, groundNormal);

        if (slideInput.sqrMagnitude > 0.001f && velocity.sqrMagnitude > 0.001f)
        {
            float turnAngle = Vector3.SignedAngle(velocity, slideInput, groundNormal);

            if (Mathf.Abs(turnAngle) > minimumSlideTurnAngle)
            {
                float maximumTurn = slideTurnSpeed * Time.fixedDeltaTime;

                float actualTurn = Mathf.Clamp(turnAngle, -maximumTurn, maximumTurn);

                velocity = Quaternion.AngleAxis(actualTurn, groundNormal) * velocity;
            }
        }

        float friction = slideDeceleration;

        if (onSlope)
        {
            friction = slopeSlideDeceleration;
        }
        else if (slideGraceRemaining <= 0f)
        {
            if (slideFromGroundDash)
            {
                friction = dashSlideLateFriction;
            }
            else
            {
                friction = lateSlideDeceleration;
            }
        }

        float speed = velocity.magnitude;

        float speedDrop = speed * friction * Time.fixedDeltaTime;

        velocity = Vector3.MoveTowards(velocity, Vector3.zero, speedDrop);

        return velocity;
    }

    private void UpdateSprint()
    {
        isSprinting =
            isGrounded
            && !sprintBlocked
            && !isCrouching
            && crouchProgress <= 0.01f
            && moveInput != Vector2.zero;
    }

    private void UpdateCrouchStorage(bool shouldDownDash)
    {
        if (!isCrouching)
        {
            crouchStored = false;
            slideStored = false;

            return;
        }

        if (!isGrounded)
        {
            if (wasGrounded && !isSliding && !crouchPressed)
            {
                crouchStored = true;
            }

            if (crouchPressed || shouldDownDash)
            {
                crouchStored = false;
            }

            if (!crouchStored)
            {
                slideStored = true;
            }
        }
    }

    void FixedUpdate()
    {
        stamina = Mathf.MoveTowards(stamina, maxStamina, Time.fixedDeltaTime / staminaRechargeTime);

        CheckGround();
        CheckWalls();

        wallJumpFatigueRemaining = Mathf.Max(0f, wallJumpFatigueRemaining - Time.fixedDeltaTime);

        wallJumpCooldownRemaining = Mathf.Max(0f, wallJumpCooldownRemaining - Time.fixedDeltaTime);
        wallJumpDragRemaining = Mathf.Max(0f, wallJumpDragRemaining - Time.fixedDeltaTime);

        if (isGrounded)
        {
            airJumpUsed = false;
            airDashUsed = false;
            airDashTimeRemaining = 0f;
            downDashUsed = false;
            downDashTapRemaining = 0f;
            wallJumpCount = 0;
            wallJumpFatigueRemaining = 0f;
            wallJumpCooldownRemaining = 0f;
            wallJumpDragRemaining = 0f;

            activeJumpDrag = 0f;
            dashJumpControlRemaining = 0f;
        }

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

        crouchProgress = Mathf.MoveTowards(
            crouchProgress,
            targetCrouch,
            crouchTransitionSpeed * Time.fixedDeltaTime
        );

        float crouchDifference = crouchProgress - previousCrouchProgress;
        float heightChange = crouchDifference * 0.8f;

        if (!nearGround)
        {
            rb.position = rb.position + Vector3.up * heightChange;
        }

        playerCollider.height = Mathf.Lerp(2f, 1.2f, crouchProgress);

        float centerY = Mathf.Lerp(0f, -0.4f, crouchProgress);
        playerCollider.center = new Vector3(0f, centerY, 0f);

        float modelScaleY = Mathf.Lerp(1f, 0.6f, crouchProgress);
        playerModel.localScale = new Vector3(1f, modelScaleY, 1f);
        playerModel.localPosition = new Vector3(0f, centerY, 0f);
        UpdateSprint();

        Quaternion yawRotation = Quaternion.Euler(0f, playerRotation, 0f);

        rb.MoveRotation(yawRotation);

        Vector3 inputDirection = yawRotation * new Vector3(moveInput.x, 0f, moveInput.y);

        Vector3 movement = inputDirection;

        if (isCrouching || crouchProgress > 0.01f)
        {
            movement = movement * crouchSpeed;
        }
        else if (isSprinting)
        {
            movement = movement * sprintSpeed;
        }
        else
        {
            movement = movement * moveSpeed;
        }

        Vector3 currentVelocity = rb.linearVelocity;
        currentVelocity.y = 0f;

        if (
            dashRequested
            && isGrounded
            && !isCrouching
            && dashTimeRemaining <= 0f
            && inputDirection != Vector3.zero
            && TrySpendStamina(dashStaminaCost)
        )
        {
            dashDirection = inputDirection.normalized;

            dashTimeRemaining = dashDuration;

            currentVelocity = dashDirection * dashSpeed;

            dashJumpAttempted = false;
            dashJumpResult = "None";
        }

        bool startedAirDash = false;

        if (
            dashRequested
            && !isGrounded
            && !airDashUsed
            && dashTimeRemaining <= 0f
            && airDashTimeRemaining <= 0f
            && inputDirection != Vector3.zero
            && TrySpendStamina(dashStaminaCost)
        )
        {
            currentVelocity = CalculateAirDashVelocity(currentVelocity, inputDirection);

            airDashUsed = true;
            startedAirDash = true;

            airDashTimeRemaining = airDashDuration;
        }

        dashRequested = false;

        bool dashCancelledIntoSlide = false;

        if (dashTimeRemaining > 0f && isGrounded && isCrouching)
        {
            dashTimeRemaining = 0f;

            dashCancelledIntoSlide = true;
        }

        bool isDashing = dashTimeRemaining > 0f;
        bool shouldDashJump = false;

        if (isDashing && jumpRequested && !dashJumpAttempted)
        {
            dashJumpAttempted = true;

            float dashElapsed = dashDuration - dashTimeRemaining;

            if (dashElapsed < dashJumpWindowStart)
            {
                dashJumpResult = "Too early";
            }
            else if (dashElapsed > dashJumpWindowEnd)
            {
                dashJumpResult = "Too late";
            }
            else if (!TrySpendStamina(dashJumpStaminaCost))
            {
                dashJumpResult = "Not enough stamina";
            }
            else
            {
                shouldDashJump = true;
                dashJumpResult = "Success";
            }
        }

        bool shouldJump = !isDashing && isGrounded && jumpRequested;

        bool shouldAirJump = false;
        bool shouldWallJump = false;

        Vector3 wallJumpVelocity = Vector3.zero;

        if (jumpRequested && !isGrounded && !isDashing && !startedAirDash)
        {
            if (TryWallJump(currentVelocity, inputDirection, out wallJumpVelocity))
            {
                shouldWallJump = true;
            }
            else if (!airJumpUsed && TrySpendStamina(1f))
            {
                shouldAirJump = true;
                airJumpUsed = true;
            }
            else
            {
                failedAirJumps = Mathf.Min(failedAirJumps + 1, maxFailedAirJumps);
            }
        }

        downDashTapRemaining = Mathf.Max(0f, downDashTapRemaining - Time.fixedDeltaTime);

        bool shouldDownDash = false;

        if (
            crouchPressed
            && !isGrounded
            && !isDashing
            && !startedAirDash
            && !shouldAirJump
            && !shouldDashJump
            && !shouldWallJump
            && !downDashUsed
        )
        {
            if (downDashTapRemaining > 0f)
            {
                if (TrySpendStamina(downDashStaminaCost))
                {
                    shouldDownDash = true;
                    downDashUsed = true;
                }

                downDashTapRemaining = 0f;
            }
            else
            {
                downDashTapRemaining = downDashWindow;
            }
        }

        UpdateCrouchStorage(shouldDownDash);

        crouchPressed = false;

        bool justLanded = isGrounded && !wasGrounded;

        if (!isGrounded || !isCrouching || crouchStored)
        {
            isSliding = false;
        }
        else if (!isSliding)
        {
            if (currentVelocity.magnitude >= minimumSlideSpeed || onSlope)
            {
                isSliding = true;

                slideGroundTime = 0f;

                slideFromGroundDash = dashCancelledIntoSlide;

                slideHopAllowed = slideStored && !slideFromGroundDash;
                slideStored = false;

                if (dashCancelledIntoSlide)
                {
                    slideGraceRemaining = 1f;
                }
                else if (justLanded)
                {
                    slideGraceRemaining = 0.75f;
                }
                else
                {
                    slideGraceRemaining = 0.6f;
                }
            }
        }

        float slideEndSpeed = minimumSlideSustainSpeed;

        if (isSliding && !onSlope && currentVelocity.magnitude <= slideEndSpeed)
        {
            isSliding = false;
        }

        if (isSliding && wasOnSlope && !onSlope)
        {
            slideGraceRemaining = 0.6f;
        }

        if (!isCrouching || (isGrounded && !isSliding))
        {
            slideHopUsed = false;
        }

        if (isSliding && !slideHopAllowed)
        {
            shouldJump = false;
        }

        wasGrounded = isGrounded;
        wasOnSlope = onSlope;

        if (shouldDashJump)
        {
            movement = dashDirection * dashJumpSpeed;
        }
        else if (isDashing)
        {
            movement = currentVelocity;
        }
        else if (startedAirDash)
        {
            movement = currentVelocity;
        }
        else if (shouldWallJump)
        {
            movement = wallJumpVelocity;
        }
        else if (shouldJump)
        {
            movement = currentVelocity;

            if (isSliding)
            {
                if (slideHopUsed && slideGroundTime < minimumSlideHopTime)
                {
                    movement = movement * earlySlideHopMultiplier;
                }

                slideHopUsed = true;
                slideStored = true;
            }
        }
        else if (isSliding && isGrounded)
        {
            movement = SlideMove(rb.linearVelocity, inputDirection);

            slideGroundTime += Time.fixedDeltaTime;

            if (!onSlope)
            {
                slideGraceRemaining = Mathf.Max(0f, slideGraceRemaining - Time.fixedDeltaTime);
            }
        }
        else if (isGrounded)
        {
            movement = GroundMove(currentVelocity, movement);
        }
        else
        {
            movement = AirMove(currentVelocity, inputDirection);
        }

        if (!isGrounded && !isDashing && !shouldWallJump)
        {
            float totalAirDrag = baseAirDrag + activeJumpDrag;

            if (wallJumpDragRemaining > 0f)
            {
                totalAirDrag += wallJumpAirDrag;
            }

            movement *= Mathf.Exp(-totalAirDrag * Time.fixedDeltaTime);
        }

        if (!isGrounded || shouldJump || shouldDashJump)
        {
            movement.y = rb.linearVelocity.y;
        }
        else
        {
            if (!isSliding)
            {
                float targetSpeed = movement.magnitude;

                movement = Vector3.ProjectOnPlane(movement, groundNormal).normalized * targetSpeed;
            }

            if (onSlope)
            {
                movement = movement - groundNormal * 0.5f;
            }
        }

        if (shouldDashJump)
        {
            movement.y = dashJumpHeightSpeed;
            dashJumpControlRemaining = dashJumpAirControlDuration;

            dashTimeRemaining = 0f;

            activeJumpDrag = failedAirJumps * airDragPerFailedJump;
            failedAirJumps = 0;
        }
        else if (shouldJump)
        {
            movement.y = jumpSpeed;

            activeJumpDrag = failedAirJumps * airDragPerFailedJump;

            failedAirJumps = 0;
        }
        else if (shouldWallJump)
        {
            movement.y = wallJumpVelocity.y;
        }
        else if (shouldAirJump)
        {
            movement.y = airJumpSpeed;
        }
        else if (shouldDownDash)
        {
            movement.y = Mathf.Min(movement.y, -downDashSpeed);
        }
        jumpRequested = false;

        UpdateWallSlide(inputDirection, movement);

        float gravityAcceleration = baseGravity * gravityScale;

        if (
            isWallSliding
            && !shouldWallJump
            && !shouldAirJump
            && !shouldDashJump
            && !shouldDownDash
            && !startedAirDash
            && !isDashing
        )
        {
            movement.y = Mathf.Max(movement.y, -wallSlideTerminalSpeed);

            float remainingFallSpeed = movement.y + wallSlideTerminalSpeed;

            gravityAcceleration = Mathf.Min(
                gravityAcceleration,
                remainingFallSpeed / Time.fixedDeltaTime
            );
        }
        else
        {
            isWallSliding = false;
        }

        rb.linearVelocity = movement;

        rb.AddForce(Vector3.down * gravityAcceleration, ForceMode.Acceleration);

        if (isDashing)
        {
            dashTimeRemaining = Mathf.Max(0f, dashTimeRemaining - Time.fixedDeltaTime);
        }

        if (airDashTimeRemaining > 0f)
        {
            airDashTimeRemaining = Mathf.Max(0f, airDashTimeRemaining - Time.fixedDeltaTime);
        }

        if (!isGrounded && !shouldDashJump)
        {
            dashJumpControlRemaining = Mathf.Max(
                0f,
                dashJumpControlRemaining - Time.fixedDeltaTime
            );
        }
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

        Quaternion yaw = Quaternion.Euler(0f, playerRotation, 0f);

        Vector3 wishDirection = yaw * new Vector3(moveInput.x, 0f, moveInput.y);

        float directionalSpeed = Vector3.Dot(horizontalVelocity, wishDirection.normalized);

        float strafeAngle = Vector3.Angle(horizontalVelocity, wishDirection);

        string movementState = "Walking";

        if (dashTimeRemaining > 0f)
        {
            movementState = "Dashing";
        }
        else if (airDashTimeRemaining > 0f)
        {
            movementState = "Air Dashing";
        }
        else if (!isGrounded)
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
        GUI.Box(new Rect(10, 10, 320, 890), "Movement Debug");
        GUI.Label(
            new Rect(20, 40, 240, 25),
            $"Speed: {horizontalSpeed:F2} m/s | {horizontalSpeed * 39.37f:F0} u/s"
        );
        GUI.Label(new Rect(20, 65, 240, 25), $"State: {movementState}");
        GUI.Label(new Rect(20, 90, 240, 25), $"Vertical Velocity: {rb.linearVelocity.y:F2}");
        GUI.Label(new Rect(20, 115, 240, 25), $"Failed Jumps: {failedAirJumps}");
        GUI.Label(new Rect(20, 140, 240, 25), $"Active Air Drag: {activeJumpDrag:F2}");
        GUI.Label(new Rect(20, 165, 240, 25), $"Grounded: {isGrounded}");
        GUI.Label(new Rect(20, 190, 240, 25), $"Sliding: {isSliding}");
        GUI.Label(new Rect(20, 215, 240, 25), $"Stamina: {stamina:F2} / {maxStamina}");
        GUI.Label(
            new Rect(20, 240, 240, 25),
            $"Air Jump Available: {!airJumpUsed && stamina >= 1f}"
        );
        GUI.Label(new Rect(20, 265, 240, 25), $"Dash Remaining: {dashTimeRemaining:F2}s");
        GUI.Label(new Rect(20, 290, 240, 25), $"Dash Jump: {dashJumpResult}");
        GUI.Label(new Rect(20, 315, 240, 25), $"Air Control Boost: {dashJumpControlRemaining:F2}s");
        Color previousColor = GUI.color;
        GUI.Label(new Rect(20, 815, 300, 25), $"Wall Sliding: {isWallSliding}");

        GUI.Label(new Rect(20, 840, 300, 25), $"Wall Distance: {wallDistance:F3}");

        GUI.Label(new Rect(20, 865, 300, 25), $"Contact Normal Y: {wallContactNormal.y:F3}");
        GUI.Label(new Rect(20, 740, 300, 25), $"Near Wall: {nearWall}");

        GUI.Label(new Rect(20, 765, 300, 25), $"Wall Jumps: {wallJumpCount}");

        GUI.Label(new Rect(20, 790, 300, 25), $"Wall Fatigue: {wallJumpFatigueRemaining:F2}s");
        GUI.Label(new Rect(20, 640, 300, 25), $"Directional Speed: {directionalSpeed:F2} m/s");
        GUI.Label(new Rect(20, 665, 300, 25), $"Strafe Angle: {strafeAngle:F1} degrees");
        GUI.Label(
            new Rect(20, 690, 300, 25),
            $"Air Control: {(horizontalSpeed >= airControlThreshold ? "Fast" : "Slow")}"
        );
        GUI.Label(new Rect(20, 715, 300, 25), $"Total Air Drag: {baseAirDrag + activeJumpDrag:F2}");
        GUI.Label(new Rect(20, 565, 240, 25), $"Crouch Stored: {crouchStored}");
        GUI.Label(new Rect(20, 590, 240, 25), $"Slide Stored: {slideStored}");
        GUI.Label(new Rect(20, 615, 240, 25), $"Slide Hop Allowed: {slideHopAllowed}");
        GUI.Label(
            new Rect(20, 540, 240, 25),
            $"Down Dash Available: {!downDashUsed && stamina >= downDashStaminaCost}"
        );
        GUI.Label(new Rect(20, 440, 240, 25), $"Ground Angle: {groundAngle:F1}");
        GUI.Label(new Rect(20, 465, 240, 25), $"Slide Time: {slideGroundTime:F2}s");
        GUI.Label(new Rect(20, 490, 240, 25), $"Slide Grace: {slideGraceRemaining:F2}s");
        GUI.Label(new Rect(20, 515, 240, 25), $"On Slope: {onSlope}");
        GUI.Label(
            new Rect(20, 380, 240, 25),
            $"Air Dash Available: {!airDashUsed && stamina >= dashStaminaCost}"
        );
        GUI.Label(new Rect(20, 405, 240, 25), $"Air Dash Remaining: {airDashTimeRemaining:F2}s");

        if (IsDashJumpWindowOpen() && !dashJumpAttempted && stamina >= dashJumpStaminaCost)
        {
            GUI.color = Color.cyan;

            GUI.Box(new Rect(20, 345, 240, 30), "JUMP NOW");
        }
        else
        {
            GUI.Box(new Rect(20, 345, 240, 30), "Dash jump unavailable");
        }

        GUI.color = previousColor;
    }
}
