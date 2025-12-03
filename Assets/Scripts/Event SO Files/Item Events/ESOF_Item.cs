using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Item SO File", menuName = "Events/Item Event")]
public class ESOF_Item : ScriptableObject
{
    public Action<B_PlayerInteractiveItem, bool> InteractiveItemNearPlayerEvent;
    public Action<B_PlayerInteractiveItem, bool> ButtonGetToggledEvent;

    public Action<B_Wax, GameObject> WaxPickedUpEvent;

    /// 
    /// Add button control to toggle a boolean field: 
    /// reference a B_PII_Button and ESOF_Item, 
    /// subscribe to ButtonGetToggledEvent, 
    /// and create a response method that toggles the target boolean based on button state after verifying it's the correct button reference.
    /// 
}