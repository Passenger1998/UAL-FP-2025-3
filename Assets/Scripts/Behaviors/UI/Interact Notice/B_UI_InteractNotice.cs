using UnityEngine;
using TMPro;

public class B_UI_InteractNotice : MonoBehaviour
{
    [SerializeField] protected ESOF_Player playerEventSOFile;
    [SerializeField] protected ESOF_ItemExpression itemExpressionEventSOFile;
    
    [Header("Configuration")]
    [SerializeField] protected GameObject targetObject; // The object to pass as parameter to the event
    [SerializeField] protected TextMeshProUGUI itemFunctionDisplay;
    public TextMeshProUGUI ItemFunctionDisplay => itemFunctionDisplay;
    

    protected virtual void OnEnable()
    {
        itemExpressionEventSOFile.ItemUIInteractNoticeTargetSetEvent += OnItemUIInteractNoticeTargetSetEvent;
    }

    protected virtual void OnDisable()
    {
        itemExpressionEventSOFile.ItemUIInteractNoticeTargetSetEvent -= OnItemUIInteractNoticeTargetSetEvent;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        // Assign the target object to the object this script is attached to
        if (targetObject == null)
        {
            targetObject = this.gameObject;
        }
    }
    
    protected virtual void UpdateDisplayPosition()
    {
        // Update the position of spawnedDisplayObj to follow the targetObject
        if (targetObject != null)
        {
            Camera mainCamera = Camera.main;
            Canvas canvas = GetComponentInParent<Canvas>();
            
            if (mainCamera != null && canvas != null)
            {
                // Convert world position to screen position
                Vector3 screenPosition = mainCamera.WorldToScreenPoint(targetObject.transform.position);
                
                // Convert screen position to canvas position
                RectTransform canvasRect = canvas.GetComponent<RectTransform>();
                RectTransform rectTransform = GetComponent<RectTransform>();
                
                if (rectTransform != null && canvasRect != null)
                {
                    Vector2 canvasPosition;
                    // Use the canvas's camera if it has one, otherwise use the main camera
                    Camera canvasCamera = canvas.worldCamera ?? mainCamera;
                    
                    // Convert screen point to local point in canvas space
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        canvasRect, 
                        screenPosition, 
                        canvasCamera, 
                        out canvasPosition
                    );
                    
                    // Set the local position within the canvas
                    rectTransform.localPosition = canvasPosition;
                }
            }
        }
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        UpdateDisplayPosition();
        // if(this.gameObject.name =="Outside Button")
        // Debug.Log(psofPlayerInstance.ClosestInteractiveItem);
    }

    // Event response for ItemUIInteractNoticeTargetSetEvent
    // If the event's source is this instance, update the targetObject to the provided GameObject.
    protected virtual void OnItemUIInteractNoticeTargetSetEvent(GameObject newTarget, B_UI_InteractNotice source)
    {
        if (source == this)
        {
            targetObject = newTarget;
        }
    }
}
