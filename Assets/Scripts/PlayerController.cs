using UnityEngine;

/// <summary>
/// Main player controller script handling movement, jumping, and running
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 10f;
    [SerializeField] private float groundDrag = 5f;
    [SerializeField] private float airDrag = 2f;
    
    [Header("Jumping")]
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float jumpCooldown = 0.25f;
    [SerializeField] private float airMultiplier = 0.4f;
    
    [Header("Ground Check")]
    [SerializeField] private float playerHeight = 2f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundDrag_Ground = 5f;
    
    [Header("References")]
    private Rigidbody rb;
    private CharacterAnimator characterAnimator;
    private Transform groundCheck;
    
    // State variables
    private bool isGrounded;
    private bool isJumping;
    private float jumpCooldownTimer;
    private float horizontalInput;
    private float verticalInput;
    private Vector3 moveDirection;
    private bool isSprinting;
    private float currentSpeed;
    
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        characterAnimator = GetComponent<CharacterAnimator>();
        
        // Create ground check
        GameObject groundCheckObj = new GameObject("GroundCheck");
        groundCheckObj.transform.parent = transform;
        groundCheckObj.transform.localPosition = new Vector3(0, -playerHeight / 2, 0);
        groundCheck = groundCheckObj.transform;
        
        // Setup Rigidbody
        rb.drag = groundDrag;
        rb.freezeRotation = true;
    }
    
    private void Update()
    {
        HandleInput();
        HandleGroundCheck();
        UpdateDrag();
        HandleJump();
        
        // Update animator with movement state
        if (characterAnimator != null)
        {
            characterAnimator.SetMovementState(horizontalInput, verticalInput, isSprinting, isJumping);
        }
    }
    
    private void FixedUpdate()
    {
        HandleMovement();
    }
    
    private void HandleInput()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        isSprinting = Input.GetKey(KeyCode.LeftShift) && isGrounded;
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            AttemptJump();
        }
    }
    
    private void HandleGroundCheck()
    {
        // Cast a small sphere downward to check if grounded
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, groundLayer);
        
        if (isGrounded && isJumping)
        {
            isJumping = false;
        }
    }
    
    private void HandleMovement()
    {
        // Calculate move direction
        moveDirection = transform.forward * verticalInput + transform.right * horizontalInput;
        moveDirection = moveDirection.normalized;
        
        // Determine current speed
        currentSpeed = isSprinting ? sprintSpeed : walkSpeed;
        
        if (isGrounded)
        {
            // Apply ground movement
            rb.velocity = new Vector3(moveDirection.x * currentSpeed, rb.velocity.y, moveDirection.z * currentSpeed);
        }
        else
        {
            // Apply air movement (reduced control)
            Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            flatVel = Vector3.Lerp(flatVel, moveDirection * currentSpeed, Time.fixedDeltaTime * airMultiplier);
            rb.velocity = new Vector3(flatVel.x, rb.velocity.y, flatVel.z);
        }
    }
    
    private void HandleJump()
    {
        if (jumpCooldownTimer > 0)
        {
            jumpCooldownTimer -= Time.deltaTime;
        }
    }
    
    private void AttemptJump()
    {
        if (isGrounded && jumpCooldownTimer <= 0)
        {
            isJumping = true;
            jumpCooldownTimer = jumpCooldown;
            
            // Reset Y velocity and apply jump force
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
    
    private void UpdateDrag()
    {
        rb.drag = isGrounded ? groundDrag : airDrag;
    }
    
    public bool IsGrounded() => isGrounded;
    public bool IsSprinting() => isSprinting;
    public float GetCurrentSpeed() => currentSpeed;
}
