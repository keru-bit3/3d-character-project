using UnityEngine;

/// <summary>
/// Main game manager - initializes the game scene
/// </summary>
public class GameManager : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;
    private GameObject player;
    private Camera mainCamera;
    
    private void Start()
    {
        InitializeGame();
    }
    
    private void InitializeGame()
    {
        // Create or find player
        player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            player = CreatePlayer();
        }
        
        // Setup camera
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            GameObject cameraObj = new GameObject("Main Camera");
            mainCamera = cameraObj.AddComponent<Camera>();
            cameraObj.AddComponent<AudioListener>();
            cameraObj.tag = "MainCamera";
            cameraObj.transform.parent = player.transform;
        }
        
        Debug.Log("Game initialized successfully!");
    }
    
    private GameObject CreatePlayer()
    {
        GameObject playerObj = CharacterModelGenerator.CreateHiroCharacter();
        playerObj.name = "Player";
        playerObj.tag = "Player";
        
        if (spawnPoint != null)
        {
            playerObj.transform.position = spawnPoint.position;
        }
        else
        {
            playerObj.transform.position = Vector3.zero;
        }
        
        // Add player controller
        playerObj.AddComponent<PlayerController>();
        playerObj.AddComponent<CharacterAnimator>();
        
        // Add camera controller
        GameObject cameraHolder = new GameObject("CameraHolder");
        cameraHolder.transform.parent = playerObj.transform;
        cameraHolder.transform.localPosition = Vector3.zero;
        cameraHolder.AddComponent<CameraController>();
        cameraHolder.GetComponent<CameraController>().enabled = true;
        
        return playerObj;
    }
}
