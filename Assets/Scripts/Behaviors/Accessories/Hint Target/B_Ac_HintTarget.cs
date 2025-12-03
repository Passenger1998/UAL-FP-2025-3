using UnityEngine;

public class B_Ac_HintTarget : MonoBehaviour
{
    [SerializeField] private ESOF_Hint hintEventSOFile;
    [SerializeField] private bool isFound = false;
    [SerializeField] private float referenceTime = 1.0f; // Time interval in seconds
    
    private float timer = 0f;
    
    void FixedUpdate()
    {
        UpdateTargetSignal();
    }
    
    private void UpdateTargetSignal()
    {
        timer += Time.fixedDeltaTime;
        
        if (timer >= referenceTime)
        {
            // Invoke the TargetSignalEvent with isFound state and this B_HintTarget instance
            if (hintEventSOFile != null)
            {
                hintEventSOFile.TargetSignalEvent?.Invoke(isFound, this);
            }
            
            // Reset timer
            timer = 0f;
        }
    }
}
