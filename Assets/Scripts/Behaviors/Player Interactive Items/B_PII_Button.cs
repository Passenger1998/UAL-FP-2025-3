using UnityEngine;

public class B_PII_Button : B_PlayerInteractiveItem
{
    [SerializeField] private bool isOn = false;
    
    protected override void OnPlayerItemInteraction(B_PlayerInteractiveItem itemInteraction)
    {
        if (itemInteraction == this)
        {
            // Toggle the button state
            isOn = !isOn;
            
            // Trigger the ButtonGetToggledEvent with the new state
            if (itemEvent != null)
            {
                itemEvent.ButtonGetToggledEvent?.Invoke(this,isOn);
            }
        }
    }
}
