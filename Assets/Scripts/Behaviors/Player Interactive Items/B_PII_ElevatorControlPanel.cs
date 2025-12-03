using UnityEngine;
using System.Collections.Generic;

public class B_PII_ElevatorControlPanel : B_PlayerInteractiveItem
{
    [Header("Scene Event Reference")]
    [SerializeField] private ESOF_Scene sceneEvent;
    
    [Header("Button References")]
    [SerializeField] private B_PlayerInteractiveItem elevatorUpButton;
    [SerializeField] private B_PlayerInteractiveItem elevatorDownButton;
    [SerializeField] private B_PlayerInteractiveItem elevatorEngineToggleButton;
    
    protected override void OnEnable()
    {
        base.OnEnable();

        if (playerEvent != null)
        {
            playerEvent.PlayerItemInteractionEvent += OnPlayerItemInteraction_WithLimit;
        }
        
        if (itemEvent != null)
        {
            itemEvent.ButtonGetToggledEvent += OnButtonGetToggled;
        }
    }
    
    protected override void OnDisable()
    {
        base.OnDisable();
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
        // Handle direct interaction with the control panel if needed
        if (itemInteraction == this)
        {
            Debug.Log("Player interacted with elevator control panel");
        }
    }
    
    private void OnButtonGetToggled(B_PlayerInteractiveItem itemInteraction, bool toggleState)
    {
        if (sceneEvent == null)
        {
            Debug.LogWarning("Scene event reference is null in " + gameObject.name);
            return;
        }
        
        // Handle elevator up button
        if (itemInteraction == elevatorUpButton)
        {
            Debug.Log("Elevator up button toggled: " + toggleState);
            sceneEvent.ElevatorRisingEvent?.Invoke(toggleState);
        }
        // Handle elevator down button
        else if (itemInteraction == elevatorDownButton)
        {
            Debug.Log("Elevator down button toggled: " + toggleState);
            sceneEvent.ElevatorFallingEvent?.Invoke(toggleState);
        }
        // Handle elevator engine toggle button
        else if (itemInteraction == elevatorEngineToggleButton)
        {
            Debug.Log("Elevator engine toggle button toggled: " + toggleState);
            sceneEvent.ElevatorEngineStartEvent?.Invoke(toggleState);
        }
    }
}
