using UnityEngine;
using Sirenix.OdinInspector;
using System.Collections.Generic;

public class B_Ac_SceneChange : MonoBehaviour
{
    [Header("Event References")]
    [SerializeField] private ESOF_Item itemEvent;
    
    [Header("Scene Change Configuration")]
    [SerializeField] private List<B_PlayerInteractiveItem> triggers;
    [SerializeField] private ESOF_Scene sceneEvent;
    [SerializeField] private string targetSceneName;
    // Unity-serializable list of trigger-state pairs so they are visible in the Inspector
    [System.Serializable]
    private struct TriggerState
    {
        public B_PlayerInteractiveItem trigger;
        public bool activated;
    }

    [SerializeField]
    private List<TriggerState> triggerStates = new List<TriggerState>();
    
    private void Start()
    {
        // Initialize trigger states - all start as false (not activated)
        InitializeTriggerStates();
    }
    
    private void OnEnable()
    {
        // Subscribe to button toggle event
        if (itemEvent != null)
        {
            itemEvent.ButtonGetToggledEvent += OnButtonGetToggled;
        }
    }
    
    private void OnDisable()
    {
        // Unsubscribe from button toggle event
        if (itemEvent != null)
        {
            itemEvent.ButtonGetToggledEvent -= OnButtonGetToggled;
        }
    }
    
    private void InitializeTriggerStates()
    {
        triggerStates.Clear();
        if (triggers != null)
        {
            foreach (var trigger in triggers)
            {
                // Add an entry for each trigger with default false
                triggerStates.Add(new TriggerState { trigger = trigger, activated = false });
            }
        }
    }
    
    private void OnButtonGetToggled(B_PlayerInteractiveItem itemInteraction, bool toggleState)
    {
        // Check if this event is for one of our triggers
        if (triggers != null && triggers.Contains(itemInteraction))
        {
            // Find the entry for this trigger and update it
            for (int i = 0; i < triggerStates.Count; i++)
            {
                if (triggerStates[i].trigger == itemInteraction)
                {
                    var ts = triggerStates[i];
                    ts.activated = toggleState;
                    triggerStates[i] = ts;
                    break;
                }
            }

            // Check if all triggers are now activated
            if (toggleState && AreAllTriggersActivated())
            {
                RequestNextScene();
            }
        }
    }
    
    private bool AreAllTriggersActivated()
    {
        if (triggerStates == null || triggerStates.Count == 0) return false;

        foreach (var ts in triggerStates)
        {
            if (!ts.activated) return false;
        }
        return true;
    }
    
    private void RequestNextScene()
    {
        if (sceneEvent == null)
        {
            Debug.LogWarning("Scene Event SO reference is missing!");
            return;
        }
        
        if (string.IsNullOrEmpty(targetSceneName))
        {
            Debug.LogWarning("Target scene name is not set!");
            return;
        }
        
        // Invoke the SceneChangeRequestEvent with the target scene
        sceneEvent.SceneChangeRequestEvent?.Invoke(targetSceneName);
        
        Debug.Log($"Scene change requested: {targetSceneName}");
    }
}
