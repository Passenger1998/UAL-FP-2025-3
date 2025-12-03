using UnityEngine;
using Sirenix.OdinInspector;
using System.Reflection;

public class B_TowerExpression : MonoBehaviour
{
    [FoldoutGroup("General Settings", expanded: true)]
    [SerializeField] protected DSOF_ESOFBundle esofBundle;
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Player playerESOParameterSO;
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_TowerExpression towerExpressionESO;
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Tower esofTower;

    [SerializeField] protected PSOF_Player playerParameterSO;
    public PSOF_Player PlayerParameterSO { get => playerParameterSO; }
    [SerializeField] protected PSOF_Tower psof_Tower;
    public PSOF_Tower PSOF_Tower { get => psof_Tower; }
    // Cached reference to the B_Tower behaviour on this GameObject
    protected B_Tower tower;
    public B_Tower Tower { get => tower; }
    // When a bundle is assigned, hide the individual ESOF fields in the inspector
    protected bool HideEsofFieldsInInspector => esofBundle != null;
    [SerializeField] protected bool isDisplayable = false;
    public bool IsDisplayable { get => isDisplayable; }
    [SerializeField] protected GameObject towerInformationDisplayPrefab;
    public GameObject TowerInformationDisplayPrefab { get => towerInformationDisplayPrefab; }
    [SerializeField] protected GameObject towerInformationDisplayInstance;
    public GameObject TowerInformationDisplayInstance { get => towerInformationDisplayInstance; }
    [FoldoutGroup("General Settings")]
    [SerializeField] protected Vector3 towerInformationDisplayScale = new Vector3(0.5f, 0.5f, 0.5f);
    public Vector3 TowerInformationDisplayScale { get => towerInformationDisplayScale; }
    [SerializeField] protected GameObject towerRemoveProgressBarPrefab;
    public GameObject TowerRemoveProgressBarPrefab { get => towerRemoveProgressBarPrefab; }
    [SerializeField] protected GameObject towerRemoveProgressBarInstance;
    public GameObject TowerRemoveProgressBarInstance { get => towerRemoveProgressBarInstance; }
    [SerializeField] protected Vector3 towerRemoveProgressBarScale = new Vector3(0.5f, 0.5f, 0.5f);
    public Vector3 TowerRemoveProgressBarScale { get => towerRemoveProgressBarScale; }
    [SerializeField] protected GameObject powerToggleNoticePrefab;
    public GameObject PowerToggleNoticePrefab { get => powerToggleNoticePrefab; }
    [SerializeField] protected GameObject powerToggleNoticeInstance;
    public GameObject PowerToggleNoticeInstance { get => powerToggleNoticeInstance; }
    // Cached canvas references for positioning the UI element
    protected RectTransform towerInfoCanvasRect;
    protected Canvas parentCanvas;

    protected virtual void Awake()
    {
        tower = this.GetComponent<B_Tower>();
    }

    protected virtual void OnEnable()
    {
        // If a bundle is configured, populate ESOF references from it (simple helper)
        if (esofBundle != null)
        {
            AssignEsofReferencesFromBundleSimple();
        }
        if (playerESOParameterSO != null)
        {
            playerESOParameterSO.PSOFResponseSendEvent += OnPlayerParameterSOResponseReceived;
            if (playerParameterSO == null)
            {
                playerESOParameterSO.PSOFRequestEvent?.Invoke();
            }
        }
        if (towerExpressionESO != null)
        {
            towerExpressionESO.TowerHoverUnderCursorEvent += OnTowerHoverUnderCursor;
        }

        if (esofTower != null)
        {
            esofTower.PSOFResponseSendEvent += OnTowerParameterSOFileRequest;
            esofTower.TowerGetRemovedByPlayerEvent += OnTowerGetRemovedByPlayer;
            if (psof_Tower == null)
            {
                esofTower.PSOFRequestEvent?.Invoke(this.gameObject.GetComponent<B_Tower>());
            }
        }
    }

    protected virtual void OnDisable()
    {
        if (playerESOParameterSO != null)
        {
            playerESOParameterSO.PSOFResponseSendEvent -= OnPlayerParameterSOResponseReceived;
        }
        if (towerExpressionESO != null)
        {
            towerExpressionESO.TowerHoverUnderCursorEvent -= OnTowerHoverUnderCursor;
        }
        if (esofTower != null)
        {
            esofTower.PSOFResponseSendEvent -= OnTowerParameterSOFileRequest;
            esofTower.TowerGetRemovedByPlayerEvent -= OnTowerGetRemovedByPlayer;
        }
    }

    protected virtual void Start()
    {
        InitializePowerToggleNotice();
        // Ensure the power toggle starts hidden
        if (powerToggleNoticeInstance != null)
            powerToggleNoticeInstance.SetActive(false);

        InitializeTowerInformationDisplay();
    }

    // Instantiate the Tower Information Display prefab and parent it to the Canvas (tag="Canvas")
    protected virtual void InitializeTowerInformationDisplay()
    {
        if (towerInformationDisplayPrefab == null)
            return;

        // If an instance already exists, don't create another
        if (towerInformationDisplayInstance != null)
        {
            // Ensure existing instance uses the configured inspector scale
            towerInformationDisplayInstance.transform.localScale = towerInformationDisplayScale;
            return;
        }

        // Instantiate prefab
        towerInformationDisplayInstance = Instantiate(towerInformationDisplayPrefab);

        B_UI_TowerInformationDisplay towerInfoDisplayBehavior = towerInformationDisplayInstance.GetComponent<B_UI_TowerInformationDisplay>();
        if (towerInfoDisplayBehavior != null && PSOF_Tower != null)
        {
            towerInfoDisplayBehavior.TowerToDisplaySet(PSOF_Tower.LinkedTower);
            towerInfoDisplayBehavior.OnEnableManual();
            
        }

        // Find Canvas by tag and parent the instance to it (preserve local transform)
        GameObject canvasGO = GameObject.FindWithTag("Canvas");
        if (canvasGO != null)
        {
            towerInformationDisplayInstance.transform.SetParent(canvasGO.transform, false);
            parentCanvas = canvasGO.GetComponent<Canvas>();
            towerInfoCanvasRect = canvasGO.GetComponent<RectTransform>();
            // Apply configured scale after parenting so it's correct relative to the canvas
            towerInformationDisplayInstance.transform.localScale = towerInformationDisplayScale;
        }
        // Ensure visibility matches current state
        towerInformationDisplayInstance.SetActive(isDisplayable);
    }

    // Instantiate the power toggle notice prefab and parent to the canvas (tag="Canvas")
    protected virtual void InitializePowerToggleNotice()
    {
        if (powerToggleNoticePrefab == null)
            return;

        if (powerToggleNoticeInstance != null)
            return;

        powerToggleNoticeInstance = Instantiate(powerToggleNoticePrefab);

        GameObject canvasGO = GameObject.FindWithTag("Canvas");
        if (canvasGO != null)
        {
            powerToggleNoticeInstance.transform.SetParent(canvasGO.transform, false);
            // Cache canvas references used for positioning the UI element
            parentCanvas = canvasGO.GetComponent<Canvas>();
            towerInfoCanvasRect = canvasGO.GetComponent<RectTransform>();
        }

        // start hidden
        powerToggleNoticeInstance.SetActive(false);
    }

    protected virtual void Update()
    {
        CheckHoverUnderCursor();
        UpdateTowerInformationDisplayPosition();
        UpdatePowerToggleNoticeState();
        UpdatePowerToggleNoticePosition();
    }

    // Update the UI instance position on the canvas to follow this GameObject's world position
    protected virtual void UpdatePowerToggleNoticePosition()
    {
        if (powerToggleNoticeInstance == null || !powerToggleNoticeInstance.activeSelf)
            return;

        // Choose camera depending on canvas render mode
        Camera uiCamera = null;
        if (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            uiCamera = parentCanvas.worldCamera;

        Camera worldCam = Camera.main != null ? Camera.main : Camera.current;
        if (worldCam == null)
            return;

        Vector3 screenPoint = worldCam.WorldToScreenPoint(transform.position);

        if (towerInfoCanvasRect != null)
        {
            Vector2 localPoint;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(towerInfoCanvasRect, screenPoint, uiCamera, out localPoint))
            {
                RectTransform instanceRect = powerToggleNoticeInstance.GetComponent<RectTransform>();
                if (instanceRect != null)
                {
                    // Place the notice so it does not cover the object on screen
                    Vector2 adjusted = GetConstrainedDisplayAnchoredPosition(localPoint, instanceRect, null);
                    instanceRect.anchoredPosition = adjusted;
                }
                else
                {
                    Vector3 worldPos;
                    if (RectTransformUtility.ScreenPointToWorldPointInRectangle(towerInfoCanvasRect, screenPoint, uiCamera, out worldPos))
                    {
                        powerToggleNoticeInstance.transform.position = worldPos;
                    }
                }
            }
        }
        else
        {
            Vector3 worldPos = worldCam.ScreenToWorldPoint(screenPoint);
            powerToggleNoticeInstance.transform.position = worldPos;
        }
    }

    // Toggle the power notice based on whether a player is within the tower's hold-detect range
    protected virtual void UpdatePowerToggleNoticeState()
    {
        if (powerToggleNoticeInstance == null || tower == null)
            return;

        // Find a player instance
        B_Player player = FindFirstObjectByType<B_Player>();
        if (player == null)
        {
            powerToggleNoticeInstance.SetActive(false);
            return;
        }

        // Try to read the protected `holdDetectRange` from the tower via reflection
        float range = 0f;
        var fi = tower.GetType().GetField("holdDetectRange", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        if (fi != null)
        {
            object val = fi.GetValue(tower);
            if (val is float f)
                range = f;
        }

        // If range is zero or invalid, just hide
        if (range <= 0f)
        {
            powerToggleNoticeInstance.SetActive(false);
            return;
        }

        float dist = Vector3.Distance(transform.position, player.transform.position);
        bool within = dist <= range;
        powerToggleNoticeInstance.SetActive(within);
    }

    // Update the UI instance position on the canvas to follow this GameObject's world position
    protected virtual void UpdateTowerInformationDisplayPosition()
    {
        if (!isDisplayable || towerInformationDisplayInstance == null)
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

            RectTransform instanceRect = towerInformationDisplayInstance.GetComponent<RectTransform>();
            if (instanceRect != null)
            {
                // Adjust anchored position so the display stays within the canvas
                // and does not cover the tower's screen point.
                B_UI_TowerInformationDisplay displayBehaviour = towerInformationDisplayInstance.GetComponent<B_UI_TowerInformationDisplay>();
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
                    towerInformationDisplayInstance.transform.position = worldPos;
                }
            }
        }
        else
        {
            // No canvas rect found; set screen-based world position as fallback
            Vector3 worldPos = worldCam.ScreenToWorldPoint(screenPoint);
            towerInformationDisplayInstance.transform.position = worldPos;
        }
    }

    // Check whether the player's cursor is over this tower and raise the tower expression event
    protected virtual void CheckHoverUnderCursor()
    {
        if (playerParameterSO == null || towerExpressionESO == null)
            return;

        // If the player's tracked ObjectUnderCursor matches this GameObject, invoke the ESOF event
        if (playerParameterSO.ObjectUnderCursor == this.gameObject && !isDisplayable)
        {
            towerExpressionESO.TowerHoverUnderCursorEvent?.Invoke(this, true);
        }
        else if (isDisplayable && playerParameterSO.ObjectUnderCursor != this.gameObject)
        {
            towerExpressionESO.TowerHoverUnderCursorEvent?.Invoke(this, false);
        }
    }

    protected virtual void OnPlayerParameterSOResponseReceived(PSOF_Player psof_Player)
    {
        playerParameterSO = psof_Player;
    }

    // Response handler for the ESOF TowerHoverUnderCursorEvent
    protected virtual void OnTowerHoverUnderCursor(B_TowerExpression sender, bool hoverState)
    {
        if (sender != this)
            return;

        isDisplayable = hoverState;
        if (towerInformationDisplayInstance != null)
        {
            towerInformationDisplayInstance.SetActive(isDisplayable);
        }
    }

    // Response handler for when a tower begins/ends being removed by the player
    protected virtual void OnTowerGetRemovedByPlayer(B_Tower sender, bool isBeingRemoved)
    {
        if (sender == null || sender.gameObject != this.gameObject)
            return;

        if (isBeingRemoved)
        {
            if (towerRemoveProgressBarPrefab == null || towerRemoveProgressBarInstance != null)
                return;

            // Instantiate the progress bar prefab and parent to the Canvas (tag="Canvas")
                towerRemoveProgressBarInstance = Instantiate(towerRemoveProgressBarPrefab);
                // Apply configured default scale so the spawned UI has the expected size
                towerRemoveProgressBarInstance.transform.localScale = towerRemoveProgressBarScale;
            B_UI_TBB_TowerRemoveProgress removeProgressBarBehavior = towerRemoveProgressBarInstance.GetComponent<B_UI_TBB_TowerRemoveProgress>();
            if (removeProgressBarBehavior != null && PSOF_Tower != null)
            {
                removeProgressBarBehavior.PSOFTowerSet(PSOF_Tower);
                removeProgressBarBehavior.TargetTowerSet(psof_Tower.LinkedTower);
            }
            GameObject canvasGO = GameObject.FindWithTag("Canvas");
            if (canvasGO != null)
            {
                towerRemoveProgressBarInstance.transform.SetParent(canvasGO.transform, false);
                parentCanvas = canvasGO.GetComponent<Canvas>();
                towerInfoCanvasRect = canvasGO.GetComponent<RectTransform>();
            }
            towerRemoveProgressBarInstance.SetActive(true);
        }
        else
        {
            if (towerRemoveProgressBarInstance != null)
            {
                Destroy(towerRemoveProgressBarInstance);
                towerRemoveProgressBarInstance = null;
            }
        }
    }

    protected virtual void OnTowerParameterSOFileRequest(PSOF_Tower psoftower)
    {
        if (psoftower.LinkedTower != this.GetComponent<B_Tower>()) return;
        psof_Tower = psoftower;
    }

    protected virtual void OnDestroy()
    {
        if (towerInformationDisplayInstance != null)
        {
            Destroy(towerInformationDisplayInstance);
            towerInformationDisplayInstance = null;
        }

        if (towerRemoveProgressBarInstance != null)
        {
            Destroy(towerRemoveProgressBarInstance);
            towerRemoveProgressBarInstance = null;
        }
        if (powerToggleNoticeInstance != null)
        {
            Destroy(powerToggleNoticeInstance);
            powerToggleNoticeInstance = null;
        }
    }

    // Simple explicit assignment helper: assigns local ESOF references from
    // matching properties on the configured `esofBundle` when present.
    protected void AssignEsofReferencesFromBundleSimple()
    {
        if (esofBundle == null) return;

        if (playerESOParameterSO == null && esofBundle.PlayerEventSOFile != null)
        {
            playerESOParameterSO = esofBundle.PlayerEventSOFile;
        }

        if (esofTower == null && esofBundle.TowerEventSOFile != null)
        {
            esofTower = esofBundle.TowerEventSOFile;
        }

        if (towerExpressionESO == null && esofBundle.TowerExpressionEventSOFile != null)
        {
            towerExpressionESO = esofBundle.TowerExpressionEventSOFile;  
        }
    }

    // Compute an anchored position (in canvas local coordinates) for the display instance
    // such that the display's outer border stays within the canvas bounds and does not
    // cover the tower's screen point (objectLocalPoint). Uses the outer border rect size
    // if available, otherwise falls back to the instance rect size.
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






}
