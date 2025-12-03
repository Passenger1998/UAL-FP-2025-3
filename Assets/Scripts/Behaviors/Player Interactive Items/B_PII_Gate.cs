using UnityEngine;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;

public enum GateType
{
    TwoSlideDoors,
    SingleSwingDoor,
    DoubleSwingDoor
}

public class B_PII_Gate : B_PlayerInteractiveItem
{
    [SerializeField] private GateType gateType;
    
    [Header("Trigger Configuration")]
    [SerializeField] private List<B_PlayerInteractiveItem> triggers;
    
    [Header("Two Slide Doors Configuration")]
    [ShowIf("gateType", GateType.TwoSlideDoors)]
    [SerializeField] private GameObject door1;
    
    [ShowIf("gateType", GateType.TwoSlideDoors)]
    [SerializeField] private GameObject door2;
    
    [ShowIf("gateType", GateType.TwoSlideDoors)]
    [SerializeField] private Transform door1ClosePosition;
    
    [ShowIf("gateType", GateType.TwoSlideDoors)]
    [SerializeField] private Transform door1OpenPosition;
    
    [ShowIf("gateType", GateType.TwoSlideDoors)]
    [SerializeField] private Transform door2ClosePosition;
    
    [ShowIf("gateType", GateType.TwoSlideDoors)]
    [SerializeField] private Transform door2OpenPosition;
    
    [ShowIf("gateType", GateType.TwoSlideDoors)]
    [SerializeField] private float doorMoveSpeed = 2f;

    [SerializeField] private bool isGateOpen = false;
    [SerializeField] private bool isMoving = false;
    
    // Public properties to allow external access
    public bool IsGateOpen => isGateOpen;
    public bool IsMoving => isMoving;
    
    private void OnEnable()
    {
        if (playerEvent != null)
        {
            playerEvent.PlayerItemInteractionEvent += OnPlayerItemInteraction_WithLimit;
        }
        
        if (itemEvent != null)
        {
            itemEvent.ButtonGetToggledEvent += OnButtonGetToggled;
        }
    }
    
    private void OnDisable()
    {
        if (playerEvent != null)
        {
            playerEvent.PlayerItemInteractionEvent -= OnPlayerItemInteraction_WithLimit;
        }
        
        if (itemEvent != null)
        {
            itemEvent.ButtonGetToggledEvent -= OnButtonGetToggled;
        }
    }
    
    protected override void OnPlayerItemInteraction(B_PlayerInteractiveItem itemInteraction)
    {
        if (itemInteraction == this && !isMoving && isPlayerInteractable)
        {
            OperateGate();
        }
    }
    
    private void OperateGate()
    {
        switch (gateType)
        {
            case GateType.TwoSlideDoors:
                StartCoroutine(MoveTwoSlideDoors());
                break;
                
            case GateType.SingleSwingDoor:
                // TODO: Implement single swing door logic
                Debug.Log("Single swing door operation not yet implemented");
                break;
                
            case GateType.DoubleSwingDoor:
                // TODO: Implement double swing door logic
                Debug.Log("Double swing door operation not yet implemented");
                break;
        }
    }
    
    private IEnumerator MoveTwoSlideDoors()
    {
        if (door1 == null || door2 == null || 
            door1ClosePosition == null || door1OpenPosition == null ||
            door2ClosePosition == null || door2OpenPosition == null)
        {
            Debug.LogWarning("Two slide doors: Missing door GameObjects or position references!");
            yield break;
        }
        
        isMoving = true;
        
        Vector3 door1StartPos = door1.transform.position;
        Vector3 door2StartPos = door2.transform.position;
        
        // Simple logic: if gate is currently closed, open it. If open, close it.
        Vector3 door1TargetPos = isGateOpen ? door1ClosePosition.position : door1OpenPosition.position;
        Vector3 door2TargetPos = isGateOpen ? door2ClosePosition.position : door2OpenPosition.position;
        
        float elapsedTime = 0f;
        float totalDistance = Mathf.Max(
            Vector3.Distance(door1StartPos, door1TargetPos),
            Vector3.Distance(door2StartPos, door2TargetPos)
        );
        float duration = totalDistance / doorMoveSpeed;
        
        while (elapsedTime < duration)
        {
            float t = elapsedTime / duration;
            
            // Smooth interpolation using ease-in-out curve
            t = Mathf.SmoothStep(0f, 1f, t);
            
            door1.transform.position = Vector3.Lerp(door1StartPos, door1TargetPos, t);
            door2.transform.position = Vector3.Lerp(door2StartPos, door2TargetPos, t);
            
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        // Ensure final positions are exact
        door1.transform.position = door1TargetPos;
        door2.transform.position = door2TargetPos;
        
        // Toggle the gate state after movement is complete
        isGateOpen = !isGateOpen;
        isMoving = false;
    }
    
    private void OnButtonGetToggled(B_PlayerInteractiveItem itemInteraction, bool toggleState)
    {
        // Check if this event is for one of our triggers
        if (triggers != null && triggers.Contains(itemInteraction) && !isMoving)
        {
            // Check if the gate state needs to change based on the toggle state
            if ((toggleState && !isGateOpen) || (!toggleState && isGateOpen))
            {
                switch (gateType)
                {
                    case GateType.TwoSlideDoors:
                        StartCoroutine(MoveTwoSlideDoors());
                        break;
                        
                    case GateType.SingleSwingDoor:
                        // TODO: Implement single swing door logic
                        Debug.Log("Single swing door operation not yet implemented");
                        break;
                        
                    case GateType.DoubleSwingDoor:
                        // TODO: Implement double swing door logic
                        Debug.Log("Double swing door operation not yet implemented");
                        break;
                }
            }
        }
    }
}
