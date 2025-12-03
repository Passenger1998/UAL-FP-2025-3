using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class B_Camera : MonoBehaviour
{
    [SerializeField] private float smoothSpeed = 2f;
    [Space]
    [Header("Camera References")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Camera renderCamera;

    [Header("Zoom Settings")]
    [SerializeField] private float scrollSensitivity = 20f;
    [SerializeField] private float minFOV = 30f;
    [SerializeField] private float maxFOV = 90f;
    
    private B_Player targetPlayer;
    private Vector3 targetPosition;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FindPlayer();

        // Default camera references if not assigned in inspector
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
                Debug.LogWarning("`mainCamera` is not assigned and Camera.main is null.");
        }

        if (renderCamera == null)
        {
            // Try to use the main camera as renderCamera fallback
            renderCamera = Camera.main;
            if (renderCamera == null)
                Debug.LogWarning("`renderCamera` is not assigned and Camera.main is null.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        TrackPlayer();
        HandleZoom();
    }

    // Adjust both cameras' fieldOfView synchronously using the mouse wheel
    private void HandleZoom()
    {
        // Read scroll input compatibly with either the new Input System or the legacy Input Manager
        float scroll = 0f;

#if ENABLE_INPUT_SYSTEM
        // Use the new Input System when available
        if (Mouse.current != null)
        {
            Vector2 scrollVec = Mouse.current.scroll.ReadValue();
            scroll = scrollVec.y;
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        // Fallback to legacy Input if needed
        if (Mathf.Approximately(scroll, 0f))
        {
            scroll = Input.mouseScrollDelta.y;
        }
#endif

        if (Mathf.Approximately(scroll, 0f)) return;
        if (mainCamera == null && renderCamera == null) return;

        // Use mainCamera FOV as source if available, otherwise renderCamera
        float currentFOV = mainCamera != null ? mainCamera.fieldOfView : renderCamera.fieldOfView;

        // Decrease FOV when scrolling up (zoom in), increase when scrolling down (zoom out)
        float newFOV = Mathf.Clamp(currentFOV - scroll * scrollSensitivity, minFOV, maxFOV);

        if (mainCamera != null) mainCamera.fieldOfView = newFOV;
        if (renderCamera != null) renderCamera.fieldOfView = newFOV;
    }
    
    private void FindPlayer()
    {
        targetPlayer = FindFirstObjectByType<B_Player>();
        if (targetPlayer == null)
        {
            Debug.LogWarning("No B_Player found in the scene!");
        }
    }
    
    private void TrackPlayer()
    {
        if (targetPlayer != null)
        {
            // Calculate target position (only X and Z from player, keep current Y)
            targetPosition = new Vector3(
                targetPlayer.transform.position.x,
                transform.position.y,
                targetPlayer.transform.position.z
            );
            
            // Smoothly move camera to target position
            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                smoothSpeed * Time.deltaTime
            );
        }
    }
}
