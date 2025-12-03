using UnityEngine;

public class B_PlayerInteractiveItem : MonoBehaviour
{
    [Header("Item Configuration")]
    [SerializeField] protected ESOF_Item itemEvent;
    [SerializeField] protected ESOF_Player playerEvent;

    [Header("Interaction Settings")]
    [SerializeField] protected bool isPlayerInteractable = false;
    [SerializeField] protected bool isPlayerNearBy = false;
    [SerializeField] protected bool isMovable = false;
    
    protected bool isHoldbyPlayer = false;
    protected Rigidbody rb;
    // remember previous kinematic state while held
    protected bool prevRbKinematic = false;
    
    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        if (rb == null && isMovable)
        {
            Debug.LogWarning("Rigidbody component missing on " + gameObject.name + " but isMovable is true. Movement functionality will not work.");
        }
    }
    
    protected virtual void OnEnable()
    {
        if (playerEvent != null)
        {
            playerEvent.PlayerItemInteractionEvent += OnPlayerItemInteraction_WithLimit;
            playerEvent.PlayerHoldItemRequestEvent += OnPlayerHoldItemRequest;
            playerEvent.PlayerHoldItemMovementEvent += OnPlayerHoldItemMovement;
        }
    }
    
    protected virtual void OnDisable()
    {
        if (playerEvent != null)
        {
            playerEvent.PlayerItemInteractionEvent -= OnPlayerItemInteraction_WithLimit;
            playerEvent.PlayerHoldItemRequestEvent -= OnPlayerHoldItemRequest;
            playerEvent.PlayerHoldItemMovementEvent -= OnPlayerHoldItemMovement;
        }
    }
    
    protected virtual void OnTriggerEnter(Collider other)
    {
        // Check if the object that entered has B_Player component
        B_Player player = other.GetComponent<B_Player>();
        if (player != null)
        {
            isPlayerNearBy = true;
            itemEvent.InteractiveItemNearPlayerEvent?.Invoke(this, true);
        }
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        // Check if the object that exited has B_Player component
        B_Player player = other.GetComponent<B_Player>();
        if (player != null)
        {
            isPlayerNearBy = false;
            itemEvent.InteractiveItemNearPlayerEvent?.Invoke(this, false);
        }
    }

    protected virtual void OnPlayerItemInteraction_WithLimit(B_PlayerInteractiveItem itemInteraction)
    {
        if (isPlayerInteractable)
        {
            OnPlayerItemInteraction(itemInteraction);
        }
    }

    protected virtual void OnPlayerItemInteraction(B_PlayerInteractiveItem itemInteraction)
    {
        // Override this method in derived classes to implement specific interaction behavior
        //Debug.Log($"Player interacted with item: {gameObject.name}");
    }
    
    protected virtual void OnPlayerHoldItemRequest(bool isHolding)
    {
        if (!isMovable) return;
        
        if (isHolding && isPlayerNearBy)
        {
            // Player is trying to hold an item and this object is nearby
            isHoldbyPlayer = true;
            playerEvent.PlayerHoldItemResponseCheckEvent?.Invoke(true, this.gameObject);
            // prepare rigidbody for manual control while held
            if (rb == null) rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                prevRbKinematic = rb.isKinematic;
                rb.isKinematic = true;
            }
        }
        else if (!isHolding && isHoldbyPlayer)
        {
            // Player released the item
            isHoldbyPlayer = false;
            if (rb == null) rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = prevRbKinematic;
            }
        }
    }
    
    protected virtual void OnPlayerHoldItemMovement(Vector3 movementDelta)
    {
        if (isMovable && isHoldbyPlayer && rb != null)
        {
            Vector3 newPosition = rb.position + movementDelta;
            if (rb.isKinematic)
            {
                rb.position = newPosition;
            }
            else
            {
                rb.MovePosition(newPosition);
            }
        }
    }
    
}
