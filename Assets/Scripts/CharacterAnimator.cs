using UnityEngine;

/// <summary>
/// Handles character animations and visual feedback
/// </summary>
public class CharacterAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float animationDampTime = 0.1f;
    
    private float horizontalInput;
    private float verticalInput;
    private bool isSprinting;
    private bool isJumping;
    
    private void Start()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }
    
    public void SetMovementState(float horizontal, float vertical, bool sprinting, bool jumping)
    {
        horizontalInput = horizontal;
        verticalInput = vertical;
        isSprinting = sprinting;
        isJumping = jumping;
        
        UpdateAnimator();
    }
    
    private void UpdateAnimator()
    {
        if (animator == null) return;
        
        // Calculate movement magnitude (0 = idle, 1 = full speed)
        float moveBlend = new Vector2(horizontalInput, verticalInput).magnitude;
        
        // Set animation parameters
        animator.SetFloat("Speed", moveBlend, animationDampTime, Time.deltaTime);
        animator.SetFloat("DirectionX", horizontalInput, animationDampTime, Time.deltaTime);
        animator.SetFloat("DirectionY", verticalInput, animationDampTime, Time.deltaTime);
        animator.SetBool("IsRunning", isSprinting);
        animator.SetBool("IsJumping", isJumping);
    }
    
    private void LateUpdate()
    {
        // Rotate character towards camera/movement direction
        if (horizontalInput != 0 || verticalInput != 0)
        {
            Vector3 direction = new Vector3(horizontalInput, 0, verticalInput).normalized;
            if (direction.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
    }
    
    /// <summary>
    /// Play a one-shot animation (for abilities, attacks, etc.)
    /// </summary>
    public void PlayAbilityAnimation(string abilityName)
    {
        if (animator == null) return;
        animator.SetTrigger(abilityName);
    }
}
