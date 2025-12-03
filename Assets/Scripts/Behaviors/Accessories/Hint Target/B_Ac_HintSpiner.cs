using UnityEngine;

public class B_Ac_HintSpiner : MonoBehaviour
{
    [SerializeField] private ESOF_Hint hintEventSOFile;
    
    private B_Player playerObject;
    
    void OnEnable()
    {
        // Find the player object in the scene
        playerObject = FindFirstObjectByType<B_Player>();
        
        // Subscribe to the TargetSignalEvent
        if (hintEventSOFile != null)
        {
            hintEventSOFile.TargetSignalEvent += OnTargetSignalReceived;
        }
    }
    
    void OnDisable()
    {
        // Unsubscribe from the TargetSignalEvent
        if (hintEventSOFile != null)
        {
            hintEventSOFile.TargetSignalEvent -= OnTargetSignalReceived;
        }
    }
    
    void Update()
    {
        // Continuously update the visual display
        UpdateVisualDisplay();
    }
    
    private void OnTargetSignalReceived(bool isFound, B_Ac_HintTarget hintTarget)
    {
        if (isFound)
        {
            // Target is found, deactivate all child objects
            SetChildrenActive(false);
        }
        else if (playerObject != null && hintTarget != null)
        {
            // Target is not found, activate children and calculate rotation
            SetChildrenActive(true);
            CalculateAndApplyRotation(hintTarget);
        }
    }
    
    private void CalculateAndApplyRotation(B_Ac_HintTarget hintTarget)
    {
        // Get positions
        Vector3 playerPosition = playerObject.transform.position;
        Vector3 targetPosition = hintTarget.transform.position;
        
        // Calculate direction from player to target (on Y axis / horizontal plane)
        Vector3 directionToTarget = targetPosition - playerPosition;
        directionToTarget.y = 0; // Flatten to horizontal plane
        
        // Get player's forward direction (also flattened)
        Vector3 playerForward = playerObject.transform.forward;
        playerForward.y = 0;
        
        // Calculate the angle between player's forward direction and direction to target
        float angle = Vector3.SignedAngle(playerForward, directionToTarget, Vector3.up);
        
        // Apply the rotation to this object's Z axis
        // The angle represents the Y-axis angular relationship, so we apply it to Z-axis rotation
        transform.rotation = Quaternion.Euler(0, 0, -angle);
    }
    
    private void UpdateVisualDisplay()
    {
        // Check if there are any active hint targets in the scene
        B_Ac_HintTarget[] allHintTargets = FindObjectsByType<B_Ac_HintTarget>(FindObjectsSortMode.None);
        B_Ac_HintTarget activeTarget = null;
        
        // Find the first active hint target
        foreach (B_Ac_HintTarget target in allHintTargets)
        {
            if (target != null && target.gameObject.activeInHierarchy)
            {
                activeTarget = target;
                break;
            }
        }
        
        // Update display based on whether we have an active target
        if (activeTarget != null && playerObject != null)
        {
            // Show hint and point toward the active target
            SetChildrenActive(true);
            CalculateAndApplyRotation(activeTarget);
        }
        else
        {
            // No active targets, hide hint
            SetChildrenActive(false);
        }
    }
    
    private void SetChildrenActive(bool active)
    {
        // Iterate through all child objects and set their active state
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(active);
        }
    }
}
