using UnityEngine;
using Sirenix.OdinInspector;

public class B_EnemyExpression : MonoBehaviour
{
    protected bool HideEsofFieldsInInspector => esofBundleDSOF != null;
    [FoldoutGroup("ESOF Settings", expanded: true)]
    [SerializeField] protected DSOF_ESOFBundle esofBundleDSOF;
    [FoldoutGroup("ESOF Settings", expanded: true)]
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Player playerESOF;
    [FoldoutGroup("ESOF Settings", expanded: true)]
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Enemy enemyESOF;
    [SerializeField] protected PSOF_Player playerParameterSO;
    
    [SerializeField] protected PSOF_Enemy psofenemy;
    public PSOF_Enemy PsofEnemy => psofenemy;

    [Header("Display settings")]
    [SerializeField] protected bool isDisplayable = false;
    public bool IsDisplayable { get => isDisplayable; }

    [SerializeField] protected GameObject enemyInformationDisplayPrefab;
    [SerializeField] protected Vector3 enemyInformationDisplayScale = new Vector3(0.5f, 0.5f, 0.5f);
    [SerializeField] protected GameObject enemyInformationDisplayInstance;

    // Cached canvas references for positioning the UI element
    protected RectTransform enemyInfoCanvasRect;
    protected Canvas parentCanvas;

    protected virtual void OnEnable()
    {
        if (esofBundleDSOF != null)
        {
            ESOFInitialize();
        }

        if (playerESOF != null)
        {
            playerESOF.PSOFResponseSendEvent += OnPlayerParameterSOResponseReceived;
            if (playerParameterSO == null)
            {
                playerESOF.PSOFRequestEvent?.Invoke();
            }
        }

        if (enemyESOF != null)
        {
            enemyESOF.EnemyPSOFResponseSendEvent += OnEnemyParameterSOResponseReceived;
            if (psofenemy == null)
            {
                enemyESOF.EnemyPSOFRequestEvent?.Invoke(this.gameObject.GetComponent<B_Enemy>());
            }
        }
    }

    protected virtual void OnDisable()
    {
        if (playerESOF != null)
        {
            playerESOF.PSOFResponseSendEvent -= OnPlayerParameterSOResponseReceived;
        }

        if (enemyESOF != null)
        {
            enemyESOF.EnemyPSOFResponseSendEvent -= OnEnemyParameterSOResponseReceived;
        }
    }

    protected virtual void Start()
    {
        if (psofenemy == null)
        {
            psofenemy = this.gameObject.GetComponent<B_Enemy>()?.PsofEnemyInstance;
        }
        InitializeEnemyInformationDisplay();
    }

    protected virtual void Update()
    {
        CheckHoverUnderCursor();
        UpdateEnemyInformationDisplayPosition();
    }

    protected void ESOFInitialize()
    {
        if (playerESOF == null)
            playerESOF = esofBundleDSOF.PlayerEventSOFile;

        if (enemyESOF == null)
            enemyESOF = esofBundleDSOF.EnemyEventSOFile;
    }

    // Instantiate the Enemy Information Display prefab and parent it to the Canvas (tag="Canvas")
    protected virtual void InitializeEnemyInformationDisplay()
    {
        if (enemyInformationDisplayPrefab == null)
            return;

        // If an instance already exists, don't create another
        if (enemyInformationDisplayInstance != null)
            return;

        // Instantiate prefab
        enemyInformationDisplayInstance = Instantiate(enemyInformationDisplayPrefab);
        B_UI_EnemyInformationDisplay enemyInfoDisplayBehavior = enemyInformationDisplayInstance.GetComponent<B_UI_EnemyInformationDisplay>();
        if (enemyInfoDisplayBehavior != null && psofenemy != null)
        {
            enemyInfoDisplayBehavior.EnemyToDisplaySet(psofenemy.LinkedEnemy);
            enemyInfoDisplayBehavior.OnEnableManual();
            
        }

        // Find Canvas by tag and parent the instance to it (preserve local transform)
        GameObject canvasGO = GameObject.FindWithTag("Canvas");
        if (canvasGO != null)
        {
            enemyInformationDisplayInstance.transform.SetParent(canvasGO.transform, false);
            parentCanvas = canvasGO.GetComponent<Canvas>();
            enemyInfoCanvasRect = canvasGO.GetComponent<RectTransform>();
        }
        // Apply configured local scale (do after parenting to ensure correct localScale)
        if (enemyInformationDisplayInstance != null)
        {
            enemyInformationDisplayInstance.transform.localScale = enemyInformationDisplayScale;
        }
        // Ensure visibility matches current state
        enemyInformationDisplayInstance.SetActive(isDisplayable);
    }

    // Check whether player's cursor is over this enemy and toggle display
    protected virtual void CheckHoverUnderCursor()
    {
        if (playerParameterSO == null)
            return;

        if (playerParameterSO.ObjectUnderCursor == this.gameObject && !isDisplayable)
        {
            isDisplayable = true;
            if (enemyInformationDisplayInstance != null)
                enemyInformationDisplayInstance.SetActive(true);
        }
        else if (isDisplayable && playerParameterSO.ObjectUnderCursor != this.gameObject)
        {
            isDisplayable = false;
            if (enemyInformationDisplayInstance != null)
                enemyInformationDisplayInstance.SetActive(false);
        }
    }

    protected virtual void OnPlayerParameterSOResponseReceived(PSOF_Player psof_Player)
    {
        playerParameterSO = psof_Player;
    }

    protected virtual void UpdateEnemyInformationDisplayPosition()
    {
        if (!isDisplayable || enemyInformationDisplayInstance == null)
            return;

        Camera uiCamera = null;
        if (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            uiCamera = parentCanvas.worldCamera;

        Camera worldCam = Camera.main != null ? Camera.main : Camera.current;
        if (worldCam == null)
            return;

        Vector3 screenPoint = worldCam.WorldToScreenPoint(transform.position);

        if (enemyInfoCanvasRect != null)
        {
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(enemyInfoCanvasRect, screenPoint, uiCamera, out localPoint);

            RectTransform instanceRect = enemyInformationDisplayInstance.GetComponent<RectTransform>();
            if (instanceRect != null)
            {
                Vector2 adjusted = GetConstrainedDisplayAnchoredPosition(localPoint, instanceRect, null);
                instanceRect.anchoredPosition = adjusted;
            }
            else
            {
                Vector3 worldPos;
                if (RectTransformUtility.ScreenPointToWorldPointInRectangle(enemyInfoCanvasRect, screenPoint, uiCamera, out worldPos))
                {
                    enemyInformationDisplayInstance.transform.position = worldPos;
                }
            }
        }
        else
        {
            Vector3 worldPos = worldCam.ScreenToWorldPoint(screenPoint);
            enemyInformationDisplayInstance.transform.position = worldPos;
        }
    }

    protected virtual void OnDestroy()
    {
        if (enemyInformationDisplayInstance != null)
        {
            Destroy(enemyInformationDisplayInstance);
            enemyInformationDisplayInstance = null;
        }
    }

    // Reused constrained placement helper (keeps UI inside canvas and avoids covering the object point)
    protected virtual Vector2 GetConstrainedDisplayAnchoredPosition(Vector2 objectLocalPoint, RectTransform instanceRect, RectTransform outerBorderRect)
    {
        if (enemyInfoCanvasRect == null || instanceRect == null)
            return objectLocalPoint;

        float padding = 8f;

        Rect canvasRect = enemyInfoCanvasRect.rect;

        Vector2 size = (outerBorderRect != null) ? outerBorderRect.rect.size : instanceRect.rect.size;
        Vector2 pivot = instanceRect.pivot;

        System.Func<Vector2, Rect> rectFromAnchored = (anch) =>
        {
            Vector2 min = anch - Vector2.Scale(size, pivot);
            return new Rect(min, size);
        };

        float minAnchX = canvasRect.xMin + size.x * pivot.x;
        float maxAnchX = canvasRect.xMax - size.x * (1f - pivot.x);
        float minAnchY = canvasRect.yMin + size.y * pivot.y;
        float maxAnchY = canvasRect.yMax - size.y * (1f - pivot.y);

        Vector2 above = new Vector2(Mathf.Clamp(objectLocalPoint.x, minAnchX, maxAnchX), objectLocalPoint.y + padding + size.y * pivot.y);
        Vector2 below = new Vector2(Mathf.Clamp(objectLocalPoint.x, minAnchX, maxAnchX), objectLocalPoint.y - padding - size.y * (1f - pivot.y));
        Vector2 right = new Vector2(objectLocalPoint.x + padding + size.x * pivot.x, Mathf.Clamp(objectLocalPoint.y, minAnchY, maxAnchY));
        Vector2 left = new Vector2(objectLocalPoint.x - padding - size.x * (1f - pivot.x), Mathf.Clamp(objectLocalPoint.y, minAnchY, maxAnchY));

        Vector2[] candidates = new Vector2[] { above, below, right, left };

        foreach (var cand in candidates)
        {
            Rect r = rectFromAnchored(cand);
            bool insideCanvas = r.xMin >= canvasRect.xMin - 0.001f && r.xMax <= canvasRect.xMax + 0.001f && r.yMin >= canvasRect.yMin - 0.001f && r.yMax <= canvasRect.yMax + 0.001f;
            bool coversObject = r.Contains(objectLocalPoint);
            if (insideCanvas && !coversObject)
                return cand;
        }

        Vector2 fallback = new Vector2(Mathf.Clamp(objectLocalPoint.x, minAnchX, maxAnchX), Mathf.Clamp(objectLocalPoint.y, minAnchY, maxAnchY));
        Rect fallbackRect = rectFromAnchored(fallback);
        if (!fallbackRect.Contains(objectLocalPoint))
            return fallback;

        float leftSpace = objectLocalPoint.x - canvasRect.xMin;
        float rightSpace = canvasRect.xMax - objectLocalPoint.x;
        float topSpace = canvasRect.yMax - objectLocalPoint.y;
        float bottomSpace = objectLocalPoint.y - canvasRect.yMin;

        if (topSpace >= bottomSpace && topSpace >= leftSpace && topSpace >= rightSpace)
        {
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

    protected virtual void OnEnemyParameterSOResponseReceived(PSOF_Enemy psof_Enemy)
    {
        if (psof_Enemy == null) return;
        if (psof_Enemy.LinkedEnemy != this.GetComponent<B_Enemy>()) return;
        psofenemy = psof_Enemy;
    }
}
