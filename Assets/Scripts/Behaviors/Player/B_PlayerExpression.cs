using System.Collections.Generic;
using UnityEngine;

public class B_PlayerExpression : MonoBehaviour
{
    [SerializeField] private ESOF_Player playerESOF;
    public ESOF_Player PlayerESOF { get => playerESOF; }
    [SerializeField] private bool isDisplayable = true;
    public bool IsDisplayable { get => isDisplayable; }

    [Header("Player Build Settings")]
    [SerializeField] private GameObject playerBuildFrameObj;
    public GameObject PlayerBuildFrameObj { get => playerBuildFrameObj; }

    [Header("Player Approach Notice")]
    [SerializeField] private GameObject playerInteractNoticePrefab;
    public GameObject PlayerInteractNoticePrefab { get => playerInteractNoticePrefab; }
    [SerializeField] private Vector3 playerInteractNoticeSpawnScale = new Vector3(0.5f, 0.5f, 0.5f);
    public Vector3 PlayerInteractNoticeSpawnScale { get => playerInteractNoticeSpawnScale; }
    [SerializeField] private GameObject playerInteractNoticeInstance;
    public GameObject PlayerInteractNoticeInstance { get => playerInteractNoticeInstance; }

    // Cached canvas references for positioning the notice UI
    private Canvas parentCanvas;
    private RectTransform parentCanvasRect;
    private RectTransform playerInteractNoticeRect;
    // Cached player component reference
    private B_Player cachedPlayer;

    [Header("Player Receive Ammo Settings")]
    [SerializeField] private GameObject playerGetHurtPrefab;
    public GameObject PlayerGetHurtPrefab { get => playerGetHurtPrefab; }
    [SerializeField] private float playerGetHurtDestroyTime = 1.5f;
    public float PlayerGetHurtDestroyTime { get => playerGetHurtDestroyTime; }
    [SerializeField] private List<GameObject> playerGetHurtObjList = new List<GameObject>();
    public List<GameObject> PlayerGetHurtObjList { get => playerGetHurtObjList; }

    /// <summary>
    /// Response to a PlayerReceiveAmmoEvent from the referenced ESOF_Player.
    /// Assumption: the event (or caller) will pass the change in "ammo health" as a single float value.
    /// If ammoHealthChange is negative (player lost health), spawn the hurt prefab at the player's
    /// position, add it to the managed list, and destroy it after <see cref="playerGetHurtDestroyTime"/> seconds.
    /// </summary>
    /// <param name="ammoHealthChange">Change in ammo/health; negative for damage.</param>
    public void OnPlayerReceiveAmmoEvent(float ammoHealthChange)
    {
        // Respect display toggle
        if (!isDisplayable) return;

        // Nothing to do if prefab not assigned
        if (playerGetHurtPrefab == null) return;

        // Only react when the change indicates damage (below zero)
        if (ammoHealthChange < 0f)
        {
            // Instantiate at player position. Parent to player so it moves with the player if needed.
            GameObject spawned = Instantiate(playerGetHurtPrefab, transform.position, Quaternion.identity);

            // Track the spawned object
            playerGetHurtObjList.Add(spawned);

            // Start coroutine to destroy and remove from list after configured time
            StartCoroutine(DestroyAndRemove(spawned, playerGetHurtDestroyTime));
        }
    }

    private void OnEnable()
    {
        if (playerESOF != null)
        {
            playerESOF.PlayerReceiveAmmoEvent += HandlePlayerReceiveAmmoEvent;
            // Subscribe to tool state changes to toggle build frame UI
            playerESOF.PlayerToolStateChangedEvent += HandlePlayerToolStateChangedEvent;
            // Subscribe to approach/notice event to toggle the interact notice UI
            playerESOF.PlayerApproachObjectToNoticeEvent += OnPlayerApproachObjectToNoticeEvent;
        }
    }

    private void Awake()
    {
        // Cache the B_Player component for later use
        cachedPlayer = GetComponent<B_Player>();
        if (cachedPlayer == null)
        {
            Debug.LogWarning("[B_PlayerExpression] Awake: no B_Player component found on the GameObject.", this);
        }
    }

    private void OnDisable()
    {
        if (playerESOF != null)
        {
            playerESOF.PlayerReceiveAmmoEvent -= HandlePlayerReceiveAmmoEvent;
            // Unsubscribe from tool state changes
            playerESOF.PlayerToolStateChangedEvent -= HandlePlayerToolStateChangedEvent;
            // Unsubscribe from approach/notice event
            playerESOF.PlayerApproachObjectToNoticeEvent -= OnPlayerApproachObjectToNoticeEvent;
        }
    }

    // Internal handler matching the player SO event signature: Action<GameObject>


    /// <summary>
    /// Public response method for PlayerApproachObjectToNoticeEvent.
    /// Activates the configured `playerInteractNoticeObj` when `obj` is non-null,
    /// otherwise deactivates it. Respects the `isDisplayable` toggle.
    /// </summary>
    /// <param name="obj">The approached object, or null when none.</param>
    public void OnPlayerApproachObjectToNoticeEvent(GameObject obj)
    {
        //Debug.Log ("[B_PlayerExpression] OnPlayerApproachObjectToNoticeEvent called with obj: " + (obj != null ? obj.name : "null"));
        if (!isDisplayable) return;
        if (playerInteractNoticeInstance == null) return;

        bool shouldShow = obj != null;
        playerInteractNoticeInstance.SetActive(shouldShow);
    }

    private void Start()
    {
        // Prepare the interact notice instance under the Canvas at start
        SetupPlayerInteractNotice();
    }

    private void Update()
    {
        // Each frame update the notice position if it's active
        UpdatePlayerInteractNoticePosition();
    }

    /// <summary>
    /// Instantiate the `playerInteractNoticePrefab` under the GameObject tagged `Canvas`
    /// and assign it to `playerInteractNoticeInstance`. If an instance already exists,
    /// this will not create a second one.
    /// </summary>
    private void SetupPlayerInteractNotice()
    {
        if (playerInteractNoticePrefab == null) return;

        // Find the canvas by tag
        GameObject canvasObj = GameObject.FindGameObjectWithTag("Canvas");
        if (canvasObj == null)
        {
            Debug.LogWarning("[B_PlayerExpression] No GameObject with tag 'Canvas' found. Interact notice will not be created.");
            return;
        }

        parentCanvas = canvasObj.GetComponent<Canvas>();
        parentCanvasRect = canvasObj.GetComponent<RectTransform>();

        if (playerInteractNoticeInstance == null)
        {
            playerInteractNoticeInstance = Instantiate(playerInteractNoticePrefab, canvasObj.transform);
            playerInteractNoticeInstance.SetActive(false);
            // Apply configured spawn scale so the notice appears at the expected size
            playerInteractNoticeInstance.transform.localScale = playerInteractNoticeSpawnScale;
            playerInteractNoticeRect = playerInteractNoticeInstance.GetComponent<RectTransform>();
        }
        else
        {
            if (playerInteractNoticeRect == null)
                playerInteractNoticeRect = playerInteractNoticeInstance.GetComponent<RectTransform>();

            // Ensure existing instance reflects configured spawn scale
            if (playerInteractNoticeInstance != null)
                playerInteractNoticeInstance.transform.localScale = playerInteractNoticeSpawnScale;
        }
    }

    /// <summary>
    /// When the notice is active, update its position on the canvas so it follows this
    /// object's world position converted to canvas/screen coordinates.
    /// </summary>
    private void UpdatePlayerInteractNoticePosition()
    {
        
        if (playerInteractNoticeInstance == null || !playerInteractNoticeInstance.activeSelf) return;
        
        #region Update Position
        if (parentCanvasRect == null)
        {
            // Try to find canvas if Setup wasn't successful earlier
            GameObject canvasObj = GameObject.FindGameObjectWithTag("Canvas");
            if (canvasObj != null)
            {
                parentCanvas = canvasObj.GetComponent<Canvas>();
                parentCanvasRect = canvasObj.GetComponent<RectTransform>();
            }
            else
            {
                return;
            }
        }

        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 worldPos = transform.position;
        Vector3 screenPoint = cam.WorldToScreenPoint(worldPos);

        // If object is behind camera, hide the notice
        if (screenPoint.z < 0f)
        {
            playerInteractNoticeInstance.SetActive(false);
            return;
        }

        Vector2 localPoint;
        Camera uiCam = (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay) ? parentCanvas.worldCamera : null;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parentCanvasRect, screenPoint, uiCam, out localPoint);

        if (playerInteractNoticeRect == null)
            playerInteractNoticeRect = playerInteractNoticeInstance.GetComponent<RectTransform>();

        playerInteractNoticeRect.anchoredPosition = localPoint;

        #endregion 

        #region Update Text
        B_UI_PlayerInteractNotice playerinteractnotice = playerInteractNoticeInstance.GetComponent<B_UI_PlayerInteractNotice>();
        if (playerinteractnotice != null)
        {
            cachedPlayer = GetComponent<B_Player>();
            playerinteractnotice.CurrentPlayerToolStateSet(cachedPlayer.CurrentPlayerToolState, cachedPlayer.ClosestObjectToInteract);
        }
        #endregion
    }

    private void HandlePlayerReceiveAmmoEvent(GameObject initiator, B_Player player, B_Ammo ammo)
    {
        // Only respond if the event is for this player instance
        if (player == null || ammo == null) return;

        B_Player self = cachedPlayer;
        if (self == null || self != player) return;

        // Forward to existing float-based handler using the ammo's HealthChange
        OnPlayerReceiveAmmoEvent(ammo.HealthChange);
    }

    // Internal handler matching the playerSOF event signature: Action<PlayerToolState>
    private void HandlePlayerToolStateChangedEvent(PlayerToolState toolState)
    {
        // Forward to the public-facing handler
        OnPlayerToolStateChangedEvent(toolState);
    }

    /// <summary>
    /// Public response method for tool state changes.
    /// If toolState equals PlayerToolState.BUILD, enable the configured
    /// player build frame object; otherwise disable it.
    /// </summary>
    /// <param name="toolState">The new tool state enum value.</param>
    public void OnPlayerToolStateChangedEvent(PlayerToolState toolState)
    {
        if (playerBuildFrameObj == null) return;

        bool shouldShow = toolState == PlayerToolState.BUILD;
        playerBuildFrameObj.SetActive(shouldShow);
    }

    private System.Collections.IEnumerator DestroyAndRemove(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (obj != null)
        {
            // Remove safely from list (if still present)
            if (playerGetHurtObjList.Contains(obj))
                playerGetHurtObjList.Remove(obj);

            Destroy(obj);
        }
    }

}
