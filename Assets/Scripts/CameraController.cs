using UnityEngine;

/// <summary>
/// Third-person camera controller that follows the player
/// </summary>
public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float distance = 5f;
    [SerializeField] private float height = 2f;
    [SerializeField] private float smoothness = 5f;
    [SerializeField] private float mouseSensitivity = 2f;
    
    private float rotationX = 0f;
    private float rotationY = 0f;
    
    private void Start()
    {
        if (player == null)
        {
            player = GetComponentInParent<PlayerController>().transform;
        }
    }
    
    private void LateUpdate()
    {
        if (player == null) return;
        
        HandleMouseInput();
        UpdateCameraPosition();
    }
    
    private void HandleMouseInput()
    {
        rotationY += Input.GetAxis("Mouse X") * mouseSensitivity;
        rotationX -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f);
    }
    
    private void UpdateCameraPosition()
    {
        // Calculate desired camera position
        Vector3 desiredPosition = player.position
            + player.TransformDirection(Vector3.back) * distance
            + Vector3.up * height;
        
        // Smooth movement
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothness * Time.deltaTime);
        
        // Look at player with rotation applied
        Vector3 lookAtPoint = player.position + Vector3.up * (height * 0.5f);
        transform.LookAt(lookAtPoint);
        
        // Apply mouse rotation
        transform.RotateAround(player.position, Vector3.up, Input.GetAxis("Mouse X") * mouseSensitivity);
    }
}
