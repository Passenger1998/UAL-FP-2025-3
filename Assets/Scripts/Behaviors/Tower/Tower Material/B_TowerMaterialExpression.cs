using UnityEngine;
using Sirenix.OdinInspector;
using System.Xml.Serialization;

public class B_TowerMaterialExpression : MonoBehaviour
{
     protected bool HideEsofFieldsInInspector => esofBundle != null;
    [FoldoutGroup("General Settings", expanded: true)]
    [SerializeField] protected DSOF_ESOFBundle esofBundle;
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Player playerESOF;
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Tower towerESOF;
    [SerializeField] protected PSOF_Player playerParameterSO;
    [SerializeField] protected B_TowerMaterial thisTowerMaterial;

    [SerializeField] protected GameObject towerBuildProgressBarPrefab;
    public GameObject TowerBuildProgressBarPrefab { get => towerBuildProgressBarPrefab; }
    [SerializeField] protected GameObject towerBuildProgressBarInstance;
    public GameObject TowerBuildProgressBarInstance { get => towerBuildProgressBarInstance; }
    [SerializeField] protected GameObject towerRemoveProgressBarPrefab;
    public GameObject TowerRemoveProgressBarPrefab { get => towerRemoveProgressBarPrefab; }
    [SerializeField]
    protected Vector3 towerRemoveProgressBarDefaultScale = new Vector3(0.5f, 0.5f, 0.5f);
    public Vector3 TowerRemoveProgressBarDefaultScale { get => towerRemoveProgressBarDefaultScale; set => towerRemoveProgressBarDefaultScale = value; }
    [SerializeField] protected GameObject towerRemoveProgressBarInstance;
    public GameObject TowerRemoveProgressBarInstance { get => towerRemoveProgressBarInstance; }
    // Cached canvas references for positioning the UI element
    protected RectTransform towerInfoCanvasRect;
    protected Canvas parentCanvas;


    protected virtual void OnEnable()
    {

        if (thisTowerMaterial == null)
        {
            thisTowerMaterial = this.gameObject.GetComponent<B_TowerMaterial>();

            if (thisTowerMaterial == null)
            {
                Debug.LogError("B_TowerMaterialExpression: OnEnable: No B_TowerMaterial component found on this GameObject.");
            }
        }
        if (esofBundle != null)
        {
            AssignEsofReferencesFromBundleSimple();
        }

        if (playerESOF != null)
        {
            playerESOF.PSOFResponseSendEvent += OnPlayerParameterSOResponseReceived;
            if (playerParameterSO == null)
            {
                playerESOF.PSOFRequestEvent?.Invoke();
            }
        }

        if (towerESOF != null)
        {
            towerESOF.TowerMaterialGetBuiltByPlayerEvent += OnTowerMaterialGetBuiltByPlayerEvent;
            towerESOF.TowerMaterialGetRemovedByPlayerEvent += OnTowerMaterialGetRemovedByPlayerEvent;
        }
    }   
    protected virtual void Start()
    {
        SpawnProgressBarPrefabs();
    }
    protected virtual void OnDisable()
    {
        if (playerESOF != null)
        {
            playerESOF.PSOFResponseSendEvent -= OnPlayerParameterSOResponseReceived;
        }

        if (towerESOF != null)
        {
            towerESOF.TowerMaterialGetBuiltByPlayerEvent -= OnTowerMaterialGetBuiltByPlayerEvent;
            towerESOF.TowerMaterialGetRemovedByPlayerEvent -= OnTowerMaterialGetRemovedByPlayerEvent;
        }
    }

    /// <summary>
    /// Find the canvas by tag and instantiate progress bar prefabs (if provided).
    /// Instances are parented to the canvas so their RectTransforms can be positioned.
    /// </summary>
    protected virtual void SpawnProgressBarPrefabs()
    {
        GameObject canvasObj = GameObject.FindGameObjectWithTag("Canvas");
        if (canvasObj != null)
        {
            parentCanvas = canvasObj.GetComponent<Canvas>();
            towerInfoCanvasRect = canvasObj.GetComponent<RectTransform>();
        }
        else
        {
            Debug.LogWarning("B_TowerMaterialExpression: SpawnProgressBarPrefabs: No GameObject with tag 'Canvas' found.");
        }

        if (parentCanvas != null)
        {
            if (towerBuildProgressBarPrefab != null && towerBuildProgressBarInstance == null)
            {
                towerBuildProgressBarInstance = Instantiate(towerBuildProgressBarPrefab, parentCanvas.transform);
                B_UI_TBB_TowerMaterialBuildRemoveProgress buildProgressBarScript = towerBuildProgressBarInstance.GetComponent<B_UI_TBB_TowerMaterialBuildRemoveProgress>();
                
                if (buildProgressBarScript != null)
                {
                   
                    buildProgressBarScript.TargetTowerMaterialSet(thisTowerMaterial);
                }
                towerBuildProgressBarInstance.SetActive(false);
            }
            // Instantiate remove progress bar prefab similarly
            if (towerRemoveProgressBarPrefab != null && towerRemoveProgressBarInstance == null)
            {
                towerRemoveProgressBarInstance = Instantiate(towerRemoveProgressBarPrefab, parentCanvas.transform);
                B_UI_TBB_TowerMaterialRemoveProgress removeProgressBarScript = towerRemoveProgressBarInstance.GetComponent<B_UI_TBB_TowerMaterialRemoveProgress>();
                
                if (removeProgressBarScript != null)
                {
                    removeProgressBarScript.TargetTowerMaterialSet(thisTowerMaterial);
                }
                // Apply configured default scale to the spawned remove progress bar instance
                towerRemoveProgressBarInstance.transform.localScale = towerRemoveProgressBarDefaultScale;
                towerRemoveProgressBarInstance.SetActive(false);
            }
        }
    }

    protected virtual void Update()
    {
        UpdateProgressBarPositions();
    }

    /// <summary>
    /// Update anchored positions of any spawned progress bar instances so they follow this object.
    /// Converts world position to canvas-local anchored position using the canvas/its camera.
    /// </summary>
    protected virtual void UpdateProgressBarPositions()
    {
        // Update both build and remove progress bar instances if present
        if ((towerBuildProgressBarInstance == null || !towerBuildProgressBarInstance.activeInHierarchy)
            && (towerRemoveProgressBarInstance == null || !towerRemoveProgressBarInstance.activeInHierarchy))
            return;

        // Choose camera depending on canvas render mode
        Camera uiCamera = null;
        if (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            uiCamera = parentCanvas.worldCamera;

        // Use main camera to get screen point of world position
        Camera worldCam = Camera.main != null ? Camera.main : Camera.current;
        if (worldCam == null)
            return;

        Vector3 screenPoint = worldCam.WorldToScreenPoint(transform.position);

        if (towerInfoCanvasRect != null)
        {
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(towerInfoCanvasRect, screenPoint, uiCamera, out localPoint);

            // Update build instance
            if (towerBuildProgressBarInstance != null && towerBuildProgressBarInstance.activeInHierarchy)
            {
                UpdateProgressBarInstancePosition(towerBuildProgressBarInstance, localPoint, uiCamera, screenPoint);
            }

            // Update remove instance
            if (towerRemoveProgressBarInstance != null && towerRemoveProgressBarInstance.activeInHierarchy)
            {
                UpdateProgressBarInstancePosition(towerRemoveProgressBarInstance, localPoint, uiCamera, screenPoint);
            }
        }
        else
        {
            // No canvas rect found; set screen-based world position as fallback
            Vector3 worldPos = worldCam.ScreenToWorldPoint(screenPoint);
            if (towerBuildProgressBarInstance != null && towerBuildProgressBarInstance.activeInHierarchy)
                towerBuildProgressBarInstance.transform.position = worldPos;
            if (towerRemoveProgressBarInstance != null && towerRemoveProgressBarInstance.activeInHierarchy)
                towerRemoveProgressBarInstance.transform.position = worldPos;
        }
    }

    protected void UpdateProgressBarInstancePosition(GameObject instance, Vector2 localPoint, Camera uiCamera, Vector3 screenPoint)
    {
        if (instance == null)
            return;

        RectTransform instanceRect = instance.GetComponent<RectTransform>();
        if (instanceRect != null)
        {
            // Adjust anchored position so the display stays within the canvas
            // and does not cover the tower's screen point.
            B_UI_TowerInformationDisplay displayBehaviour = instance.GetComponent<B_UI_TowerInformationDisplay>();
            RectTransform outerBorderRect = null;
            if (displayBehaviour != null && displayBehaviour.DisplayOuterBorder != null)
            {
                outerBorderRect = displayBehaviour.DisplayOuterBorder.GetComponent<RectTransform>();
            }

            Vector2 adjusted = GetConstrainedDisplayAnchoredPosition(localPoint, instanceRect, outerBorderRect);
            instanceRect.anchoredPosition = adjusted;
        }
        else
        {
            // Fallback to world position conversion
            Vector3 worldPos;
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(towerInfoCanvasRect, screenPoint, uiCamera, out worldPos))
            {
                instance.transform.position = worldPos;
            }
        }
    }

     protected virtual Vector2 GetConstrainedDisplayAnchoredPosition(Vector2 objectLocalPoint, RectTransform instanceRect, RectTransform outerBorderRect)
    {
        if (towerInfoCanvasRect == null || instanceRect == null)
            return objectLocalPoint;

        float padding = 8f;

        Rect canvasRect = towerInfoCanvasRect.rect;

        Vector2 size = (outerBorderRect != null) ? outerBorderRect.rect.size : instanceRect.rect.size;
        Vector2 pivot = instanceRect.pivot;

        // Helpers to compute rect min/max from an anchored position
        System.Func<Vector2, Rect> rectFromAnchored = (anch) =>
        {
            Vector2 min = anch - Vector2.Scale(size, pivot);
            return new Rect(min, size);
        };

        // Allowed anchored ranges so the rect stays fully inside canvas
        float minAnchX = canvasRect.xMin + size.x * pivot.x;
        float maxAnchX = canvasRect.xMax - size.x * (1f - pivot.x);
        float minAnchY = canvasRect.yMin + size.y * pivot.y;
        float maxAnchY = canvasRect.yMax - size.y * (1f - pivot.y);

        // Candidate positions: above, below, right, left
        Vector2 above = new Vector2(Mathf.Clamp(objectLocalPoint.x, minAnchX, maxAnchX), objectLocalPoint.y + padding + size.y * pivot.y);
        Vector2 below = new Vector2(Mathf.Clamp(objectLocalPoint.x, minAnchX, maxAnchX), objectLocalPoint.y - padding - size.y * (1f - pivot.y));
        Vector2 right = new Vector2(objectLocalPoint.x + padding + size.x * pivot.x, Mathf.Clamp(objectLocalPoint.y, minAnchY, maxAnchY));
        Vector2 left = new Vector2(objectLocalPoint.x - padding - size.x * (1f - pivot.x), Mathf.Clamp(objectLocalPoint.y, minAnchY, maxAnchY));

        Vector2[] candidates = new Vector2[] { above, below, right, left };

        // Choose the first candidate that fits entirely inside the canvas and does not contain the object point
        foreach (var cand in candidates)
        {
            Rect r = rectFromAnchored(cand);
            bool insideCanvas = r.xMin >= canvasRect.xMin - 0.001f && r.xMax <= canvasRect.xMax + 0.001f && r.yMin >= canvasRect.yMin - 0.001f && r.yMax <= canvasRect.yMax + 0.001f;
            bool coversObject = r.Contains(objectLocalPoint);
            if (insideCanvas && !coversObject)
                return cand;
        }

        // If none of the candidates fit perfectly, clamp a fallback position to canvas bounds
        Vector2 fallback = new Vector2(Mathf.Clamp(objectLocalPoint.x, minAnchX, maxAnchX), Mathf.Clamp(objectLocalPoint.y, minAnchY, maxAnchY));
        Rect fallbackRect = rectFromAnchored(fallback);
        if (!fallbackRect.Contains(objectLocalPoint))
            return fallback;

        // If fallback still covers the object, nudge it in the direction with the most space
        float leftSpace = objectLocalPoint.x - canvasRect.xMin;
        float rightSpace = canvasRect.xMax - objectLocalPoint.x;
        float topSpace = canvasRect.yMax - objectLocalPoint.y;
        float bottomSpace = objectLocalPoint.y - canvasRect.yMin;

        // Try to push into the largest quadrant available
        if (topSpace >= bottomSpace && topSpace >= leftSpace && topSpace >= rightSpace)
        {
            // push upward
            Vector2 cand = new Vector2(fallback.x, Mathf.Clamp(objectLocalPoint.y + padding + size.y * pivot.y, minAnchY, maxAnchY));
            return cand;
        }
        if (bottomSpace >= topSpace && bottomSpace >= leftSpace && bottomSpace >= rightSpace)
        {
            Vector2 cand = new Vector2(fallback.x, Mathf.Clamp(objectLocalPoint.y - padding - size.y * (1f - pivot.y), minAnchY, maxAnchY));
            return cand;
        }
        if (rightSpace >= leftSpace)
        {
            Vector2 cand = new Vector2(Mathf.Clamp(objectLocalPoint.x + padding + size.x * pivot.x, minAnchX, maxAnchX), fallback.y);
            return cand;
        }

        Vector2 finalCand = new Vector2(Mathf.Clamp(objectLocalPoint.x - padding - size.x * (1f - pivot.x), minAnchX, maxAnchX), fallback.y);
        return finalCand;
    }

    protected void AssignEsofReferencesFromBundleSimple()
    {
        if (playerESOF == null)
        {
            playerESOF = esofBundle.PlayerEventSOFile;
        }

        if (towerESOF == null)
        {
            towerESOF = esofBundle.TowerEventSOFile;
        }
        
    }

    

    protected void OnPlayerParameterSOResponseReceived(PSOF_Player psofplayer)
    {
        playerParameterSO = psofplayer;
    }

    protected virtual void OnTowerMaterialGetBuiltByPlayerEvent(B_TowerMaterial builtTowerMaterial, bool isBuiltByPlayer)
    {
        if (builtTowerMaterial == thisTowerMaterial)
        {
            if (isBuiltByPlayer)
            {
                if (towerBuildProgressBarInstance != null)
                {
                    towerBuildProgressBarInstance.SetActive(true);
                }
            }
            else
            {
                if (towerBuildProgressBarInstance != null)
                {
                    towerBuildProgressBarInstance.SetActive(false);
                }
            }   
        }
    }

    protected virtual void OnTowerMaterialGetRemovedByPlayerEvent(B_TowerMaterial removedTowerMaterial, bool isRemovedByPlayer)
    {
        if (removedTowerMaterial == thisTowerMaterial)
        {
            if (isRemovedByPlayer)
            {
                if (towerRemoveProgressBarInstance != null)
                {
                    towerRemoveProgressBarInstance.SetActive(true);
                }
            }
            else
            {
                if (towerRemoveProgressBarInstance != null)
                {
                    towerRemoveProgressBarInstance.SetActive(false);
                }
            }
        }
    }

    protected void OnDestroy()
    {
        if (towerBuildProgressBarInstance != null)
        {
            Destroy(towerBuildProgressBarInstance);
            towerBuildProgressBarInstance = null;
        }
        if (towerRemoveProgressBarInstance != null)
        {
            Destroy(towerRemoveProgressBarInstance);
            towerRemoveProgressBarInstance = null;
        }
    }

}
