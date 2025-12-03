using UnityEngine;

public class B_Wax : MonoBehaviour
{
    [SerializeField] private ESOF_Item itemEventSOFile;

    void OnEnable()
    {
        // Subscribe to the WaxPickedUpEvent
        if (itemEventSOFile != null)
        {
            itemEventSOFile.WaxPickedUpEvent += OnWaxPickedUp;
        }
    }

    void OnDisable()
    {
        // Unsubscribe from the WaxPickedUpEvent
        if (itemEventSOFile != null)
        {
            itemEventSOFile.WaxPickedUpEvent -= OnWaxPickedUp;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the collider has a B_Player script attached
        B_Player player = other.GetComponent<B_Player>();
        if (player != null && itemEventSOFile != null)
        {
            // Invoke the WaxPickedUpEvent
            itemEventSOFile.WaxPickedUpEvent?.Invoke(this, other.gameObject);
        }
    }

    private void OnWaxPickedUp(B_Wax waxObject, GameObject playerObject)
    {
        // Response method for when wax is picked up
        // Check if this is the correct wax object that was picked up
        if (waxObject == this)
        {
            // Handle the wax pickup logic here
            Debug.Log($"Wax {gameObject.name} was picked up by {playerObject.name}");
            
            // You can add additional logic here such as:
            // - Destroying the wax object
            // - Playing pickup sound/effects
            // - Updating player inventory
            // - etc.
            
            // For now, just destroy the wax object
            Destroy(gameObject);
        }
    }
}
