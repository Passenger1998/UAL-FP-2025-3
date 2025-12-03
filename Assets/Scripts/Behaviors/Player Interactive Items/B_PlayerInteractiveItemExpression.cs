using UnityEngine;

public class B_PlayerInteractiveItemExpression : MonoBehaviour
{
    [SerializeField] protected ESOF_Player playerEventSOFile;
    [SerializeField] protected ESOF_ItemExpression itemExpressionEventSOFile;
    [SerializeField] protected PSOF_Player psofPlayerInstance;
    [SerializeField] protected GameObject itemDisplayPrefab;
    public GameObject ItemDisplayPrefab => itemDisplayPrefab;
    [SerializeField] protected GameObject itemDisplayInstance;
    public GameObject ItemDisplayInstance => itemDisplayInstance;
    [SerializeField] protected B_UI_InteractNotice itemDisplayScriptInstance;
    public B_UI_InteractNotice ItemDisplayScriptInstance => itemDisplayScriptInstance;
    [SerializeField] private string itemFunctionText;
    [SerializeField] private bool isDisplayable = false;
    public bool IsDisplayable { get => isDisplayable; }

    protected virtual void OnEnable()
    {
        playerEventSOFile.PSOFResponseSendEvent += OnPlayerParameterReceived;
        if (psofPlayerInstance == null)
        {
            playerEventSOFile.PSOFRequestEvent?.Invoke();
        }
    }

    protected virtual void OnDisable()
    {
        playerEventSOFile.PSOFResponseSendEvent -= OnPlayerParameterReceived;
        // Optional: Add any cleanup logic if needed when disabled
    }

    protected virtual void Start()
    {
        SpawnTextDisplay();
    }

    protected virtual void Update()
    {
        
        if (itemDisplayInstance.activeInHierarchy && psofPlayerInstance.ClosestInteractiveItem != this.gameObject.GetComponent<B_PlayerInteractiveItem>())
        {   
            itemDisplayInstance.SetActive(false);
        }

    }

    protected virtual void OnTriggerStay(Collider other)
    {
        if (!itemDisplayInstance.activeInHierarchy)
        {
            // Check if the object that entered has B_Player component
            B_Player player = other.GetComponent<B_Player>();
            if (player != null)
            {
                // Activate the spawned display object if it exists
                if (itemDisplayInstance != null)
                {
                    if (psofPlayerInstance.ClosestInteractiveItem == this.gameObject.GetComponent<B_PlayerInteractiveItem>())
                    {
                        itemDisplayInstance.SetActive(true);
                    }
                    
                }
            }
        }
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        // Check if the object that exited has B_Player component
        B_Player player = other.GetComponent<B_Player>();
        if (player != null)
        {
            // Hide the spawned display object if it exists
            if (itemDisplayInstance != null && itemDisplayInstance.activeInHierarchy)
            {
                itemDisplayInstance.SetActive(false);
            }
        }
    }
    protected virtual void SpawnTextDisplay()
    {
        // Only spawn if we don't already have a spawned display object
        if (itemDisplayInstance != null)
        {
            return;
        }
        
        // Find the object with the "Canvas" tag
        GameObject canvas = GameObject.FindGameObjectWithTag("Canvas");

        if (canvas != null && itemDisplayPrefab != null)
        {
            // Spawn the text display prefab as a child of the Canvas
            itemDisplayInstance = Instantiate(itemDisplayPrefab, canvas.transform);
            B_UI_InteractNotice interactNotice = itemDisplayInstance.GetComponent<B_UI_InteractNotice>();
            if (interactNotice != null)
            {
                itemDisplayScriptInstance = interactNotice;
                itemDisplayScriptInstance.ItemFunctionDisplay.text = itemFunctionText;
                itemExpressionEventSOFile.ItemUIInteractNoticeTargetSetEvent?.Invoke(this.gameObject, interactNotice);
            }
            itemDisplayInstance.SetActive(false);
        }
        else
        {
            if (canvas == null)
                Debug.LogWarning("No GameObject with 'Canvas' tag found!");
            if (itemDisplayPrefab == null)
                Debug.LogWarning("Text display prefab is not assigned!");
        }
    }

    protected virtual void OnPlayerParameterReceived(PSOF_Player playerData)
    {
        psofPlayerInstance = playerData;
    }

    protected virtual void OnDestroy()
    {
        // Clean up the spawned text display when this object is destroyed
        if (itemDisplayInstance != null)
        {
            Destroy(itemDisplayInstance);
        }
    }
}
