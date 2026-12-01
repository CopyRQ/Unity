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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        input = GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = input.actions["Move"].ReadValue<Vector2>();
        lookInput = input.actions["Look"].ReadValue<Vector2>();

        cameraRotation = cameraRotation - lookInput.y * mouseSens;
        cameraRotation = Mathf.Clamp(cameraRotation, -90f, 90f);

        playerCam.localRotation = Quaternion.Euler(cameraRotation, 0f, 0f);
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(moveInput.x,0,moveInput.y);
        
        movement = movement * moveSpeed;
        movement.y = rb.linearVelocity.y;

        rb.linearVelocity = movement;        
    }
}
