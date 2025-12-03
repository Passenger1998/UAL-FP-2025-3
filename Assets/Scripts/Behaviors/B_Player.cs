using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using Sirenix.OdinInspector;

public enum PlayerToolState
{
    CARRY,
    REPAIR,
    BUILD,
    REMOVE,
}

public class B_Player : MonoBehaviour
{
    [Header("Data References")]
    [FoldoutGroup("Data References")]
    [SerializeField] private DSOF_PlayerPerformance playerPerformanceData;
    [FoldoutGroup("Data References")]
    [SerializeField] private DSOF_GameLoop gameLoopData;

    [Header("Movement Settings")]
    [FoldoutGroup("Movement Settings")]
    [SerializeField, ReadOnly] private float normalMoveSpeed = 5f;
    public float MoveSpeed { get { return normalMoveSpeed; } }
    private float MoveSpeedFromData
    {
        get { return playerPerformanceData != null ? playerPerformanceData.PlayerNormalSpeed : 5f; }
    }
    [FoldoutGroup("Movement Settings")]
    [SerializeField, ReadOnly] private float slowMoveSpeed = 2f;
    private float SlowMoveSpeedFromData
    {
        get { return playerPerformanceData != null ? playerPerformanceData.PlayerSlowSpeed : 2f; }
    }
    [FoldoutGroup("Movement Settings")]
    [SerializeField, ReadOnly] private float currentMoveSpeed = 0f;
    [FoldoutGroup("Movement Settings")]
    [SerializeField] private float smoothSpeed = 0.125f;
    public float SmoothSpeed => smoothSpeed;
    [FoldoutGroup("Movement Settings")]
    [SerializeField, Tooltip("Rotation smoothing speed when turning to face movement direction. Higher is snappier.")]
    private float rotationSmoothSpeed = 10f;
    public float RotationSmoothSpeed => rotationSmoothSpeed;

    [Header("Event System References")]
    [FoldoutGroup("Event System References")]
    [SerializeField] private ESOF_Player playerEventSOFile;
    [FoldoutGroup("Event System References")]
    [SerializeField] private ESOF_Tower towerEventSOFile;
    [FoldoutGroup("Event System References")]
    [SerializeField] private ESOF_Enemy enemyEventSOFile;
    [FoldoutGroup("Event System References")]
    [SerializeField] private ESOF_Item itemEventSOFile;
    [FoldoutGroup("Event System References")]
    [SerializeField] private ESOF_UI uiEventSOFile;
    [FoldoutGroup("Event System References")]
    [SerializeField] private PSOF_Player psofPlayerInstance;
    [FoldoutGroup("Event System References")]
    [SerializeField] private PSOF_Mouse psofMouseInstance;

    [Header("Player Stats")]
    [FoldoutGroup("Player Stats")]
    [SerializeField] private float playerHealth = 100f;
    public float PlayerHealth
    {
        get => playerHealth;
        set
        {
            if (playerHealth != value)
            {
                playerHealth = value;
                if (psofPlayerInstance != null)
                    psofPlayerInstance.OnPlayerHealthChanged(value);
            }
        }
    }
    [FoldoutGroup("Player Stats")]
    [SerializeField] private float playerMaxHealth = 100f;
    public float PlayerMaxHealth
    {
        get => playerMaxHealth;
        set
        {
            if (playerMaxHealth != value)
            {
                playerMaxHealth = value;
                if (psofPlayerInstance != null)
                    psofPlayerInstance.OnPlayerMaxHealthChanged(value);
            }
        }
    }
    [FoldoutGroup("Player Stats")]
    [SerializeField] private int waxCollectCount = 0;
    public int WaxCollectCount
    {
        get => waxCollectCount;
        set
        {
            if (waxCollectCount != value)
            {
                waxCollectCount = value;
                if (psofPlayerInstance != null)
                    psofPlayerInstance.OnWaxCollectCountChanged(value);
            }
        }
    }

    [FoldoutGroup("Player Stats")]
    [SerializeField, Tooltip("When true the player will automatically heal over time.")]
    private bool enableAutoHeal = true;
    [FoldoutGroup("Player Stats")]
    [SerializeField, Tooltip("Amount of health restored each heal tick.")]
    private float autoHealAmount = 2.5f;
    [FoldoutGroup("Player Stats")]
    [SerializeField, Tooltip("Interval in seconds between automatic heal ticks.")]
    private float autoHealInterval = 1f;
    // Internal timer for auto healing
    private float autoHealTimer = 0f;

    [Header("Runtime Components")]
    private Rigidbody rb;
    private Camera playerCamera;
    [FoldoutGroup("Runtime Components")]
    [SerializeField, Tooltip("Tag used to find the UI Camera (fallback for cursor raycasting)")]
    private string uiCameraTag = "UICamera";
    private Camera uiCamera;

    [Header("Movement State")]
    private Vector3 targetPosition;
    private bool isHoldingItem = false;
    public bool IsHoldingItem
    {
        get => isHoldingItem;
        set
        {
            if (isHoldingItem != value)
            {
                isHoldingItem = value;
                if (psofPlayerInstance != null)
                    psofPlayerInstance.OnHoldingItemChanged(value);
            }
        }
    }
    private bool hasTarget = false;
    private Vector3 lastPosition;
    // WASD movement input (X = right, Z = forward)
    private Vector3 movementInput = Vector3.zero;
    // Action key (formerly middle mouse) hold state and repeat behavior
    private bool isActionKeyHeld = false;
    private float actionHoldRepeatInterval = 0.25f; // seconds between repeated invokes while held
    private float actionHoldRepeatTimer = 0f;

    [Header("Interaction State")]
    [FoldoutGroup("Interaction State")]
    [SerializeField] private bool isInteractiveItemNearBy = false;
    [FoldoutGroup("Interaction State")]
    [SerializeField] private List<B_PlayerInteractiveItem> nearbyInteractiveItems = new List<B_PlayerInteractiveItem>();
    
    // The currently assigned/selected interactive item (closest from the list).
    // Visible in Inspector for debugging; maintained automatically from nearbyInteractiveItems.
    [FoldoutGroup("Interaction State")]
    [SerializeField] private B_PlayerInteractiveItem closestInteractiveItem;
    public B_PlayerInteractiveItem ClosestInteractiveItem
    {
        get => closestInteractiveItem;
        private set
        {
            if (closestInteractiveItem != value)
            {
                closestInteractiveItem = value;
                if (psofPlayerInstance != null)
                    psofPlayerInstance.OnClosestInteractiveItemChanged(value);
            }
        }
    }

    [Header("Tower Proximity")]
    [FoldoutGroup("Tower Proximity")]
    [SerializeField, Tooltip("Radius to check for nearby towers (units)")] private float towerCheckRadius = 5f;
    [FoldoutGroup("Tower Proximity")]
    [SerializeField] private bool isTowerNearBy = false;
    [FoldoutGroup("Tower Proximity")]
    [SerializeField] private List<B_Tower> nearbyTowers = new List<B_Tower>();
    [FoldoutGroup("Tower Proximity")]
    [SerializeField] private B_Tower closestTower;
    public B_Tower ClosestTower
    {
        get => closestTower;
        private set
        {
            if (closestTower != value)
            {
                closestTower = value;
                // Optionally notify PSOF or other systems here if needed in future
            }
        }
    }

    // Quick flag indicating whether an item is currently assigned/selected

    [Header("Tool State")]
    [FoldoutGroup("Tool State")]
    [SerializeField] private List<PlayerToolState> availableToolStates = new List<PlayerToolState>();
    public List<PlayerToolState> AvailableToolStates
    {
        get => availableToolStates;
        set
        {
            if (availableToolStates != value)
            {
                availableToolStates = value;
                if (psofPlayerInstance != null)
                    psofPlayerInstance.OnAvailableToolStatesChanged(value);
            }
        }
    }
    [FoldoutGroup("Tool State")]
    [SerializeField] private PlayerToolState currentPlayerToolState = PlayerToolState.CARRY;
    public PlayerToolState CurrentPlayerToolState
    {
        get => currentPlayerToolState;
        set
        {
            if (currentPlayerToolState != value)
            {
                currentPlayerToolState = value;
                if (psofPlayerInstance != null)
                    psofPlayerInstance.OnCurrentPlayerToolStateChanged(value);
            }
        }
    }
    [FoldoutGroup("Tool State")]
    [SerializeField] private int currentToolStateIndex = 0;
    // Direction used when cycling tools with Tab: 1 moves forward, -1 moves backward (ping-pong behavior)
    private int toolDirection = 1;
    
    [Header("Build References")]
    [FoldoutGroup("Build References")]
    [SerializeField, Tooltip("Transform indicating where to spawn placed build materials.")]
    private Transform buildPositionReference;
    [FoldoutGroup("Build References")]
    [SerializeField, Tooltip("Prefab used for building when in BUILD tool state.")]
    private GameObject buildMaterialPrefab;

    [Header("Build Material References")]
    [FoldoutGroup("Build Material References")]
    [SerializeField, Tooltip("Radius to check for nearby tower materials (units)")]
    private float towerMaterialCheckRadius = 5f;
    [FoldoutGroup("Build Material References")]
    [SerializeField] private bool isTowerMaterialNearBy = false;
    [FoldoutGroup("Build Material References")]
    [SerializeField] private List<B_TowerMaterial> nearbyTowerMaterials = new List<B_TowerMaterial>();
    [FoldoutGroup("Build Material References")]
    [SerializeField] private B_TowerMaterial closestTowerMaterial;
    public B_TowerMaterial ClosestTowerMaterial
    {
        get => closestTowerMaterial;
        private set
        {
            if (closestTowerMaterial != value)
            {
                closestTowerMaterial = value;
                if (psofPlayerInstance != null)
                    psofPlayerInstance.OnClosestTowerMaterialChanged(value);
            }
        }
    }
    [FoldoutGroup("Build Material References")]
    [SerializeField] private int playerBuildMaterialCount = 0;
    public int PlayerBuildMaterialCount
    {
        get => playerBuildMaterialCount;
        set
        {
            if (playerBuildMaterialCount != value)
            {
                playerBuildMaterialCount = value;
                if (psofPlayerInstance != null)
                    psofPlayerInstance.OnPlayerBuildMaterialCountChanged(value);
            }
        }
    }
    [Header("Closest Object")]
    [FoldoutGroup("Closest Object")]
    [SerializeField, ReadOnly] private GameObject closestObjectToInteract;
    public GameObject ClosestObjectToInteract
    {
        get => closestObjectToInteract;
        private set
        {
            if (closestObjectToInteract != value)
            {
                closestObjectToInteract = value;
                if (psofPlayerInstance != null)
                    psofPlayerInstance.OnClosestObjectToInteractChanged(value);
            }
        }
    }

    [Header("Cursor Hover Detection")]
    [FoldoutGroup("Cursor Hover Detection")]
    [SerializeField, ReadOnly] private GameObject objectUnderCursor;
    public GameObject ObjectUnderCursor
    {
        get => objectUnderCursor;
        private set
        {
            if (objectUnderCursor != value)
            {
                objectUnderCursor = value;
                if (psofPlayerInstance != null)
                    psofPlayerInstance.OnObjectUnderCursorChanged(value);
            }
        }
    }
    [FoldoutGroup("Cursor Hover Detection")]
    [SerializeField, Tooltip("When true, draw the cursor ray and log hit info to help debug why no object is detected." )]
    private bool debugCursorRay = false;
    
    [Header("Lens Distortion Correction")]
    [FoldoutGroup("Lens Distortion Correction")]
    [SerializeField, Tooltip("Enable correction for camera lens distortion/post-process when converting cursor UI position to world ray.")]
    private bool useLensDistortionCorrection = false;
    [FoldoutGroup("Lens Distortion Correction")]
    [SerializeField, Tooltip("Distortion intensity (match your post-process Lens Distortion Intensity).")]
    private float ldIntensity = 0.434f;
    [FoldoutGroup("Lens Distortion Correction")]
    [SerializeField, Tooltip("X multiplier (match post-process X Multiplier).")]
    private float ldXMultiplier = 0.477f;
    [FoldoutGroup("Lens Distortion Correction")]
    [SerializeField, Tooltip("Y multiplier (match post-process Y Multiplier).")]
    private float ldYMultiplier = 0.5f;
    [FoldoutGroup("Lens Distortion Correction")]
    [SerializeField, Tooltip("Scale used by the post-process distortion (usually near 1).")]
    private float ldScale = 1f;
    [FoldoutGroup("Lens Distortion Correction")]
    [SerializeField, Tooltip("Distortion center in normalized screen space (0-1). Default 0.5,0.5 is screen center.")]
    private Vector2 ldCenter = new Vector2(0.5f, 0.5f);
    
    [Header("Repair Tool State")]
    [FoldoutGroup("Repair Tool State")]
    [SerializeField] private float waxConsumeTimePerWax = 2.0f;
    [FoldoutGroup("Repair Tool State")]
    [SerializeField] private float currentWaxConsumeTimeRest = 0f;
    [FoldoutGroup("Repair Tool State")]
    [SerializeField, ReadOnly] private float waxRepairConsumptionRate = 1.0f;
    private float WaxRepairConsumptionRateFromData
    {
        get { return gameLoopData != null ? gameLoopData.WaxRepairConsumptionRate : 1.0f; }
    }
    private bool isRepairing = false;
    public float CurrentMoveSpeed
    {
        get => currentMoveSpeed;
        set
        {
            if (currentMoveSpeed != value)
            {
                currentMoveSpeed = value;
                if (psofPlayerInstance != null)
                    psofPlayerInstance.OnCurrentMoveSpeedChanged(value);
            }
        }
    }
    void OnEnable()
    {
        // Initialize PSOF_Player instance
        psofPlayerInstance = ScriptableObject.CreateInstance<PSOF_Player>();
        UpdatePlayerReferenceValues();
        playerEventSOFile.PSOFResponseSendEvent?.Invoke(psofPlayerInstance);
        //Debug.Log($"[B_Player] PSOF_Player instance created in OnEnable: {psofPlayerInstance != null}");

        if (playerEventSOFile != null)
        {
            playerEventSOFile.PSOFRequestEvent += OnPlayerParameterSOFileRequest;
            playerEventSOFile.PlayerHoldItemResponseCheckEvent += OnPlayerHoldItemResponseCheck;
            playerEventSOFile.PlayerReceiveAmmoEvent += OnPlayerReceiveAmmo;
            // Subscribe to build option selection so the player can place chosen build prefabs
            playerEventSOFile.PlayerBuildOptionSelectEvent += OnPlayerBuildOptionSelect;
            // Subscribe to player death broadcasts so we can react (reload scene)
            playerEventSOFile.PlayerDeathEvent += OnPlayerDeathEvent;
        }
        else
        {
            //Debug.LogWarning("[B_Player] playerEventSOFile is null! Please assign an ESOF_Player asset in the Inspector.");
        }

        if (itemEventSOFile != null)
        {
            itemEventSOFile.InteractiveItemNearPlayerEvent += OnInteractiveItemNearPlayer;
            itemEventSOFile.WaxPickedUpEvent += OnWaxPickedUp;
        }

        if (towerEventSOFile != null)
        {
            towerEventSOFile.TowerRemovedEvent += OnTowerRemovedEvent;
            // Listen for tower material removed broadcasts so the player receives a build material
            // when another system removes a tower material in the world.
            towerEventSOFile.TowerMaterialRemovedEvent += OnTowerMaterialRemovedEvent;
            // Also listen for full tower destruction so the player receives a build material.
            towerEventSOFile.TowerDestroyedEvent += OnTowerDestroyedEvent;
        }

        if (uiEventSOFile != null)
        {
            uiEventSOFile.PSOFMouseResponseSendEvent += OnPSOFMouseResponseReceived;
            if (psofMouseInstance == null)
            {
               uiEventSOFile.PSOFMouseRequestEvent?.Invoke();
            }
            
        }
    }

    void OnDisable()
    {
        if (playerEventSOFile != null)
        {
            playerEventSOFile.PSOFRequestEvent -= OnPlayerParameterSOFileRequest;
            playerEventSOFile.PlayerHoldItemResponseCheckEvent -= OnPlayerHoldItemResponseCheck;
            playerEventSOFile.PlayerReceiveAmmoEvent -= OnPlayerReceiveAmmo;
            playerEventSOFile.PlayerBuildOptionSelectEvent -= OnPlayerBuildOptionSelect;
            playerEventSOFile.PlayerDeathEvent -= OnPlayerDeathEvent;
        }

        if (itemEventSOFile != null)
        {
            itemEventSOFile.InteractiveItemNearPlayerEvent -= OnInteractiveItemNearPlayer;
            itemEventSOFile.WaxPickedUpEvent -= OnWaxPickedUp;
        }

        if (uiEventSOFile != null)
        {
            uiEventSOFile.PSOFMouseResponseSendEvent -= OnPSOFMouseResponseReceived;
        }

        if (towerEventSOFile != null)
        {
            towerEventSOFile.TowerRemovedEvent -= OnTowerRemovedEvent;
            towerEventSOFile.TowerMaterialRemovedEvent -= OnTowerMaterialRemovedEvent;
            towerEventSOFile.TowerDestroyedEvent -= OnTowerDestroyedEvent;
        }

        // Destroy the PSOF_Player instance
        if (psofPlayerInstance != null)
        {
            DestroyImmediate(psofPlayerInstance);
            psofPlayerInstance = null;
        }
    }

    void OnDestroy()
    {
        // Ensure cleanup when exiting game mode or object is destroyed
        if (psofPlayerInstance != null)
        {
            DestroyImmediate(psofPlayerInstance);
            psofPlayerInstance = null;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerCamera = Camera.main;
        // Cache UI camera by tag if present
        var uiCamObj = GameObject.FindGameObjectWithTag(uiCameraTag);
        if (uiCamObj != null)
            uiCamera = uiCamObj.GetComponent<Camera>();
        targetPosition = transform.position;
    lastPosition = rb != null ? rb.position : transform.position; // Initialize last position

        //Debug.Log($"[B_Player] Start called - PSOF_Player instance state: {psofPlayerInstance != null}");

        if (rb == null)
        {
            // Rigidbody is optional now; movement uses transform position. Keep a warning for visibility.
            Debug.LogWarning("Rigidbody component missing on " + gameObject.name + ". Player movement now uses transform.position.");
        }

        if (playerCamera == null)
        {
            Debug.LogError("Main Camera not found!");
        }

        // Initialize read-only display values
        UpdateSpeedDisplayValues();

        playerEventSOFile.PlayerToolStateChangedEvent?.Invoke(currentPlayerToolState);
        // Initialize available tool states
        //InitializeToolStates();
    }

    // Update is called once per frame
    void Update()
    {
        // Keep tower proximity up-to-date each frame
        UpdateNearbyTowers();
        // Keep nearby tower materials up-to-date each frame
        UpdateNearbyTowerMaterials();
        // Update the assigned closest object (interactive item / tower / tower material)
        UpdateClosestObjectToInteract();
        // Read keyboard movement input and tool keys in Update
        
        ReadMovementInput();
        HandleSpaceKeyButton();
        HandleMiddleMouseButton();
        HandleFKeyForTowerToggle();
        HandleToolKeyInput();
        // Handle building placement (Space key) when in BUILD tool state
        HandleBuildPlacement();
        HandleWaxConsumption();

        // If we've collected enough wax to convert to build materials, do the conversion.
        if (WaxCollectCount >= 10)
        {
            ConvertWaxToBuildMaterials();
        }

        UpdatePlayerReferenceValues();
        // Auto-heal processing each frame (if enabled)
        HandleAutoHeal();
        // Update object under cursor each frame (uses PSOF_Mouse screen position when available)
        DetectObjectUnderCursor();
    }

    void FixedUpdate()
    {
        MoveWithInput();
        TrackPlayerMovement();
    }

    #region Movement

    private void UpdateSpeedDisplayValues()
    {
        normalMoveSpeed = MoveSpeedFromData;
        slowMoveSpeed = SlowMoveSpeedFromData;
        currentMoveSpeed = isHoldingItem ? SlowMoveSpeedFromData : MoveSpeedFromData;
        waxRepairConsumptionRate = WaxRepairConsumptionRateFromData;
    }

    private void HandleMouseClick()
    {
        // Mouse click movement replaced by WASD; keep this method empty to preserve compatibility
    }

    private void MoveToTarget()
    {
        // Deprecated: target-based movement replaced by MoveWithInput
    }

    private void TrackPlayerMovement()
    {
        if (isHoldingItem)
        {
            Vector3 currentPosition = rb != null ? rb.position : transform.position;
            Vector3 positionDelta = currentPosition - lastPosition;

            // Only invoke if there's actual movement and the delta isn't too large (avoid jumps)
            if (positionDelta.magnitude > 0.001f && positionDelta.magnitude < 1.0f)
            {
                playerEventSOFile.PlayerHoldItemMovementEvent?.Invoke(positionDelta);
            }

            lastPosition = currentPosition;
        }
    }

    #endregion

    #region Tool State Management

    private void InitializeToolStates()
    {
        // Initialize the list with all available PlayerToolState enum values
        availableToolStates.Clear();
        availableToolStates.Add(PlayerToolState.CARRY);
        availableToolStates.Add(PlayerToolState.REPAIR);

        // Set initial tool state
        currentPlayerToolState = PlayerToolState.CARRY;
        currentToolStateIndex = 0;
    }

    private void HandleMouseWheelInput()
    {
        // Deprecated: tool switching now handled via Q/E keys in HandleToolKeyInput
    }

    // Read WASD/arrow keys for movement input. Z = forward/back, X = right/left.
    private void ReadMovementInput()
    {
        movementInput = Vector3.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                movementInput.z += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                movementInput.z -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                movementInput.x += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                movementInput.x -= 1f;
        }
        else if (Gamepad.current != null)
        {
            // Fallback to gamepad left stick
            Vector2 stick = Gamepad.current.leftStick.ReadValue();
            movementInput.x = stick.x;
            movementInput.z = stick.y;
        }
        else
        {
            // No suitable input device available through the Input System; leave movementInput as zero.
            movementInput = Vector3.zero;
        }

        // Normalize to avoid faster diagonal movement
        if (movementInput.sqrMagnitude > 1f)
            movementInput.Normalize();
    }

    // Move the player using the current movementInput, respecting camera orientation and hold/item slow speed
    private void MoveWithInput()
    {
        if (movementInput.sqrMagnitude <= 0.0001f)
            return;

        // Determine movement basis from camera (if available) otherwise from player transform / world axes
        Vector3 forward;
        Vector3 right;

        if (playerCamera != null)
        {
            Vector3 camForward = playerCamera.transform.forward;
            Vector3 camRight = playerCamera.transform.right;

            camForward.Normalize();
            camRight.Normalize();

            // 相机几乎垂直向下/向上时，用世界坐标的 X/Z 作为移动方向（典型顶视角）
            float dotUp = Mathf.Abs(Vector3.Dot(camForward, Vector3.up));
            if (dotUp > 0.99f)
            {
                forward = Vector3.forward;
                right = Vector3.right;
            }
            else
            {
                // 斜视角时，将相机方向投影到水平面
                forward = Vector3.ProjectOnPlane(camForward, Vector3.up).normalized;
                right = Vector3.ProjectOnPlane(camRight, Vector3.up).normalized;
            }
        }
        else
        {
            forward = transform.forward;
            right = transform.right;

            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();
        }

        Vector3 moveDir = (forward * movementInput.z + right * movementInput.x);
        if (moveDir.sqrMagnitude > 1f) moveDir.Normalize();

        float actualMoveSpeed = isHoldingItem ? SlowMoveSpeedFromData : MoveSpeedFromData;
        // 使用属性，方便事件同步到 PSOF_Player
        CurrentMoveSpeed = actualMoveSpeed;

        Vector3 currentPosition = rb != null ? rb.position : transform.position;
        Vector3 newPosition = currentPosition + moveDir * actualMoveSpeed * Time.fixedDeltaTime;

        if (rb != null)
        {
            rb.MovePosition(newPosition);
        }
        else
        {
            transform.position = newPosition;
        }
        
        // Rotate the player to face the horizontal movement direction when moving.
        // Only consider the horizontal (XZ) components so the player remains upright.
        Vector3 moveDirFlat = new Vector3(moveDir.x, 0f, moveDir.z);
        if (moveDirFlat.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDirFlat.normalized, Vector3.up);
            // Use Rigidbody rotation if present to keep physics consistent
            float rotLerpSpeed = RotationSmoothSpeed; // responsiveness multiplier (tunable in Inspector)
            if (rb != null)
            {
                Quaternion newRot = Quaternion.Slerp(rb.rotation, targetRot, rotLerpSpeed * Time.fixedDeltaTime);
                rb.MoveRotation(newRot);
            }
            else
            {
                // When no rigidbody, smoothly interpolate transform rotation.
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotLerpSpeed * Time.fixedDeltaTime);
            }
        }
    }

    // Handle Q/E key presses to change tool state (Q = previous, E = next)
    private void HandleToolKeyInput()
    {
        if (availableToolStates.Count == 0) return;
        // Primary input: Tab key cycles through tools in a ping-pong manner
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
        {
            // Calculate tentative next index based on current direction
            int newIndex = currentToolStateIndex + toolDirection;

            // If we've moved past the ends, flip direction and step back one
            if (newIndex >= availableToolStates.Count)
            {
                toolDirection = -1;
                newIndex = Mathf.Max(0, availableToolStates.Count - 2);
            }
            else if (newIndex < 0)
            {
                toolDirection = 1;
                newIndex = Mathf.Min(availableToolStates.Count - 1, 1);
            }

            PlayerToolState prev = currentPlayerToolState;
            currentToolStateIndex = newIndex;
            CurrentPlayerToolState = availableToolStates[currentToolStateIndex];
            playerEventSOFile.PlayerToolStateChangedEvent?.Invoke(CurrentPlayerToolState);
            OnToolChanged(prev, CurrentPlayerToolState);
        }
        else if (Gamepad.current != null)
        {
            // Keep gamepad fallback: left/right shoulder to previous/next tool
            if (Gamepad.current.leftShoulder.wasPressedThisFrame)
            {
                currentToolStateIndex = (currentToolStateIndex - 1 + availableToolStates.Count) % availableToolStates.Count;
                PlayerToolState prev = currentPlayerToolState;
                CurrentPlayerToolState = availableToolStates[currentToolStateIndex];
                playerEventSOFile.PlayerToolStateChangedEvent?.Invoke(CurrentPlayerToolState);
                OnToolChanged(prev, CurrentPlayerToolState);
            }
            else if (Gamepad.current.rightShoulder.wasPressedThisFrame)
            {
                currentToolStateIndex = (currentToolStateIndex + 1) % availableToolStates.Count;
                PlayerToolState prev = currentPlayerToolState;
                CurrentPlayerToolState = availableToolStates[currentToolStateIndex];
                playerEventSOFile.PlayerToolStateChangedEvent?.Invoke(CurrentPlayerToolState);
                OnToolChanged(prev, CurrentPlayerToolState);
            }
        }
    }

    // Called when the player's tool selection changes. Centralizes behavior that
    // should happen on transitions (for example, ending a carry session when
    // switching away from CARRY).
    private void OnToolChanged(PlayerToolState previous, PlayerToolState current)
    {
        if (previous == PlayerToolState.CARRY && current != PlayerToolState.CARRY)
        {
            // Ensure any carry/hold actions are ended
            playerEventSOFile?.PlayerHoldItemRequestEvent?.Invoke(false);

            if (isHoldingItem)
            {
                isHoldingItem = false;
                currentMoveSpeed = MoveSpeedFromData;
                if (psofPlayerInstance != null)
                    psofPlayerInstance.OnHoldingItemChanged(false);
            }
        }
    }

    // Handle placement of build prefab when in BUILD tool state and the player presses Space
    private void HandleBuildPlacement()
    {
        if (currentPlayerToolState != PlayerToolState.BUILD)
            return;

        // Prefer keyboard space. If no keyboard available, nothing happens.
        if (Keyboard.current != null)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                if (buildPositionReference == null)
                {
                    Debug.LogWarning("[B_Player] BuildPositionReference is null. Please assign a Transform in the Inspector.");
                    return;
                }

                if (buildMaterialPrefab == null)
                {
                    Debug.LogWarning("[B_Player] BuildMaterialPrefab is null. Please assign a prefab in the Inspector.");
                    return;
                }

                // Only place build prefab if we have build materials available
                if (PlayerBuildMaterialCount > 0)
                {
                    PlayerBuildMaterialCount = PlayerBuildMaterialCount - 1;
                    Instantiate(buildMaterialPrefab, buildPositionReference.position, Quaternion.identity);
                }
                else
                {
                    Debug.LogWarning("[B_Player] No build materials available to place build prefab.");
                }
            }
        }
    }

    #endregion

    #region Interactions
    private void HandleSpaceKeyButton()
    {
        // Map previous right-mouse behavior to the keyboard Space key.
        // Do not handle here when in BUILD tool state so building on Space still works.
        if (currentPlayerToolState == PlayerToolState.BUILD) return;

        // Press
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (currentPlayerToolState == PlayerToolState.CARRY)
            {
                // Space pressed down - invoke with true for tower moving
                playerEventSOFile.PlayerHoldItemRequestEvent?.Invoke(true);
            }
            else if (currentPlayerToolState == PlayerToolState.REPAIR)
            {
                
                // Start repairing if we have wax to consume
                if (WaxCollectCount > 0)
                {
                    isRepairing = true;
                    if (currentWaxConsumeTimeRest <= 0f)
                    {
                        currentWaxConsumeTimeRest = waxConsumeTimePerWax;
                    }

                    // Trigger repair start event
                    if (closestTower != null)
                    {
                        
                        towerEventSOFile.TowerGetRepairedByPlayerEvent?.Invoke(closestTower, true);
                    }
                }

                if (closestObjectToInteract != null)
                {
                    
                    //Debug.Log($"[B_Player] Checking closest object for tower material: {closestObjectToInteract.gameObject.name}");
                    var mat = closestObjectToInteract.GetComponent<B_TowerMaterial>();
                    if (mat != null)
                    {

                        towerEventSOFile.TowerMaterialGetBuiltByPlayerEvent?.Invoke(mat, true);
                    }
                }
            }
            else if (currentPlayerToolState == PlayerToolState.REMOVE)
            {
                // Start tower removal on space press
                if (closestTower != null && towerEventSOFile != null)
                {
                    towerEventSOFile.TowerGetRemovedByPlayerEvent?.Invoke(closestTower, true);
                }

                if (ClosestTowerMaterial != null && towerEventSOFile != null)
                {
                    towerEventSOFile.TowerMaterialGetRemovedByPlayerEvent?.Invoke(ClosestTowerMaterial, true);
                }
            }
        }
        // Release
        else if (Keyboard.current != null && Keyboard.current.spaceKey.wasReleasedThisFrame)
        {
            if (currentPlayerToolState == PlayerToolState.CARRY)
            {
                // When releasing, send false to indicate stopping
                playerEventSOFile.PlayerHoldItemRequestEvent?.Invoke(false);
                if (isHoldingItem)
                {
                    isHoldingItem = false;
                    // Update current speed display
                    currentMoveSpeed = MoveSpeedFromData;
                }
            }
            else if (currentPlayerToolState == PlayerToolState.REPAIR)
            {
                // Stop repairing but keep the timer value
                if (isRepairing)
                {
                    isRepairing = false;

                    // Trigger repair stop event
                    if (closestTower != null)
                    {
                        towerEventSOFile.TowerGetRepairedByPlayerEvent?.Invoke(closestTower, false);
                    }
                    // Also signal stop for tower material if applicable
                    if (closestObjectToInteract != null)
                    {
                        var mat = closestObjectToInteract.GetComponent<B_TowerMaterial>();
                        if (mat != null)
                        {
                            towerEventSOFile.TowerMaterialGetBuiltByPlayerEvent?.Invoke(mat, false);
                        }
                    }
                }
            }
            else if (currentPlayerToolState == PlayerToolState.REMOVE)
            {
                // Stop tower removal on space release
                if (closestTower != null && towerEventSOFile != null)
                {
                    towerEventSOFile.TowerGetRemovedByPlayerEvent?.Invoke(closestTower, false);
                }

                if (ClosestTowerMaterial != null && towerEventSOFile != null)
                {
                    towerEventSOFile.TowerMaterialGetRemovedByPlayerEvent?.Invoke(ClosestTowerMaterial, false);
                }
            }
        }
    }

    private void HandleWaxConsumption()
    {
        if (isRepairing && waxCollectCount > 0)
        {
            // Countdown the wax consumption timer at the specified consumption rate
            currentWaxConsumeTimeRest -= Time.deltaTime * WaxRepairConsumptionRateFromData;
            
            if (currentWaxConsumeTimeRest <= 0f)
            {
                // Consume one wax
                waxCollectCount--;
                
                // Reset timer for next wax if we're still repairing and have more wax
                if (isRepairing && waxCollectCount > 0)
                {
                    currentWaxConsumeTimeRest = waxConsumeTimePerWax;
                }
                else if (waxCollectCount <= 0)
                {
                    // Stop repairing when no more wax available and trigger repair stop event
                    isRepairing = false;
                    currentWaxConsumeTimeRest = 0f;
                    // Trigger repair start event
                    if (closestTower != null)
                    {
                        towerEventSOFile.TowerGetRepairedByPlayerEvent?.Invoke(closestTower, false);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Handles automatic healing over time when `enableAutoHeal` is true.
    /// Increments a timer each frame and applies `autoHealAmount` every `autoHealInterval` seconds.
    /// Uses the `PlayerHealth` property so PSOF notifications are fired.
    /// </summary>
    private void HandleAutoHeal()
    {
        if (!enableAutoHeal) return;

        // Don't heal past max
        if (PlayerHealth >= PlayerMaxHealth)
        {
            autoHealTimer = 0f;
            return;
        }

        autoHealTimer += Time.deltaTime;

        // Support multiple ticks if frame time is large
        while (autoHealTimer >= autoHealInterval)
        {
            autoHealTimer -= autoHealInterval;
            PlayerHealth = Mathf.Clamp(PlayerHealth + autoHealAmount, 0f, PlayerMaxHealth);

            if (PlayerHealth >= PlayerMaxHealth)
            {
                autoHealTimer = 0f;
                break;
            }
        }
    }

    /// <summary>
    /// Enable or disable automatic healing at runtime.
    /// </summary>
    public void EnableAutoHeal(bool enable)
    {
        enableAutoHeal = enable;
        if (!enable)
            autoHealTimer = 0f;
    }

    /// <summary>
    /// Configure the amount healed per tick and the tick interval (seconds).
    /// </summary>
    public void ConfigureAutoHeal(float amount, float interval)
    {
        autoHealAmount = Mathf.Max(0f, amount);
        autoHealInterval = Mathf.Max(0.0001f, interval);
    }

    private void HandleMiddleMouseButton()
    {
        // Replace middle mouse with F key. Support press and hold (repeat invocation while held).
        if (!isInteractiveItemNearBy) return;

        // Determine input device availability
        if (Keyboard.current != null)
        {
            // Press
            if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                if (closestInteractiveItem == null)
                    UpdateClosestInteractiveItem();

                if (closestInteractiveItem != null && itemEventSOFile != null)
                {
                    playerEventSOFile.PlayerItemInteractionEvent?.Invoke(closestInteractiveItem);
                }

                isActionKeyHeld = true;
                actionHoldRepeatTimer = actionHoldRepeatInterval;
            }

            // Hold (repeat)
            if (Keyboard.current.fKey.isPressed && isActionKeyHeld)
            {
                actionHoldRepeatTimer -= Time.deltaTime;
                if (actionHoldRepeatTimer <= 0f)
                {
                    if (closestInteractiveItem == null)
                        UpdateClosestInteractiveItem();

                    if (closestInteractiveItem != null && itemEventSOFile != null)
                    {
                        playerEventSOFile.PlayerItemInteractionEvent?.Invoke(closestInteractiveItem);
                    }
                    actionHoldRepeatTimer = actionHoldRepeatInterval;
                }
            }

            // Release
            if (Keyboard.current.fKey.wasReleasedThisFrame)
            {
                isActionKeyHeld = false;
                actionHoldRepeatTimer = 0f;
            }
        }
        else if (Gamepad.current != null)
        {
            // Map gamepad south button (A / Cross) to the same action
            if (Gamepad.current.buttonSouth.wasPressedThisFrame)
            {
                if (closestInteractiveItem == null)
                    UpdateClosestInteractiveItem();

                if (closestInteractiveItem != null && itemEventSOFile != null)
                {
                    playerEventSOFile.PlayerItemInteractionEvent?.Invoke(closestInteractiveItem);
                }

                isActionKeyHeld = true;
                actionHoldRepeatTimer = actionHoldRepeatInterval;
            }

            if (Gamepad.current.buttonSouth.isPressed && isActionKeyHeld)
            {
                actionHoldRepeatTimer -= Time.deltaTime;
                if (actionHoldRepeatTimer <= 0f)
                {
                    if (closestInteractiveItem == null)
                        UpdateClosestInteractiveItem();

                    if (closestInteractiveItem != null && itemEventSOFile != null)
                    {
                        playerEventSOFile.PlayerItemInteractionEvent?.Invoke(closestInteractiveItem);
                    }
                    actionHoldRepeatTimer = actionHoldRepeatInterval;
                }
            }

            if (Gamepad.current.buttonSouth.wasReleasedThisFrame)
            {
                isActionKeyHeld = false;
                actionHoldRepeatTimer = 0f;
            }
        }
    }

    // When player is near a tower and presses F, toggle tower power via the tower event SO
    private void HandleFKeyForTowerToggle()
    {
        // Only respond to a fresh press from a keyboard (avoid repeats)
        if (Keyboard.current == null) return;
        if (!Keyboard.current.fKey.wasPressedThisFrame) return;

        // Use existing proximity tracking: ensure there's a nearby tower and a closest tower reference
        if (!isTowerNearBy) return;
        B_Tower tower = ClosestTower;
        if (tower == null) return;

        // Invoke the tower power toggle event if available
        if (towerEventSOFile != null)
        {
            towerEventSOFile.TowerPowerToggleEvent?.Invoke(tower);
        }
    }

    private B_PlayerInteractiveItem GetClosestInteractiveItem()
    {
        if (nearbyInteractiveItems.Count == 0)
            return null;

        Vector3 playerPos = rb != null ? rb.position : transform.position;

        B_PlayerInteractiveItem closestItem = null;
        float closestDistance = float.MaxValue;

        foreach (B_PlayerInteractiveItem item in nearbyInteractiveItems)
        {
            if (item != null)
            {
                float distance = Vector3.Distance(playerPos, item.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestItem = item;
                }
            }
        }

        return closestItem;
    }
    #endregion

    #region Event Responses

    private void UpdatePlayerReferenceValues()
    {
        if (psofPlayerInstance != null)
        {
            psofPlayerInstance.AssignFromPlayer(this);
        }
    }

    private void OnPlayerParameterSOFileRequest()
    {
        // Update the existing PSOF_Player instance with current player data
        UpdatePlayerReferenceValues();

        // Invoke the response event with the player data
        if (psofPlayerInstance != null)
        {
            playerEventSOFile.PSOFResponseSendEvent?.Invoke(psofPlayerInstance);
        }
    }

    /// <summary>
    /// Response for PSOF_Mouse sent by UI event SO.
    /// Assigns the incoming PSOF_Mouse instance to the local reference.
    /// </summary>
    private void OnPSOFMouseResponseReceived(PSOF_Mouse mouseData)
    {
        psofMouseInstance = mouseData;
    }

    private void OnPlayerHoldItemResponseCheck(bool isValid, GameObject targetObject)
    {
        if (isValid && targetObject != null)
        {
            isHoldingItem = true;
            // Reset last position to current position to avoid accumulated movement delta
            lastPosition = rb != null ? rb.position : transform.position;
            // Update current speed display
            currentMoveSpeed = SlowMoveSpeedFromData;
        }
    }

    private void OnPlayerReceiveAmmo(GameObject initiator, B_Player player, B_Ammo ammo)
    {
        // Check if this event is for this specific player instance
        if (player == this && ammo != null)
        {
            // Apply health change from ammo
            float healthChange = ammo.HealthChange;
            playerHealth += healthChange;

            // Clamp health between 0 and maximum health
            playerHealth = Mathf.Clamp(playerHealth, 0, playerMaxHealth);

            //Debug.Log($"[B_Player] {gameObject.name} received {healthChange} health change. Health: {playerHealth}/{playerMaxHealth}");

            // Check if player is defeated
            if (playerHealth <= 0)
            {
                OnPlayerDefeated();
            }
        }
    }

    private void OnPlayerDefeated()
    {
        //Debug.Log($"[B_Player] {gameObject.name} has been defeated!");

        // Trigger player death event
        playerEventSOFile?.PlayerDeathEvent?.Invoke(this);

        // Add defeat logic here (game over screen, respawn, etc.)
        // For now, just disable player controls and movement
        // You might want to implement respawn mechanics or game over state

        // Disable player controls by stopping movement
        hasTarget = false;
        isHoldingItem = false;

        // Optionally disable the player GameObject or trigger game over
        // gameObject.SetActive(false);
        // Destroy(gameObject);
    }

    // Respond to player death broadcasts. If this event refers to this player instance,
    // reload the current active scene so gameplay restarts.
    private void OnPlayerDeathEvent(B_Player player)
    {
        if (player == this)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void OnInteractiveItemNearPlayer(B_PlayerInteractiveItem itemInteraction, bool isNear)
    {
        if (isNear)
        {
            // Item is nearby - add to list if not already present
            if (!nearbyInteractiveItems.Contains(itemInteraction))
            {
                nearbyInteractiveItems.Add(itemInteraction);
            }
            isInteractiveItemNearBy = true;
            // update assigned item whenever a new item becomes nearby
            UpdateClosestInteractiveItem();
        }
        else
        {
            // Item is no longer nearby - remove from list
            if (nearbyInteractiveItems.Contains(itemInteraction))
            {
                nearbyInteractiveItems.Remove(itemInteraction);
            }
            // Update the nearby status based on whether there are still items in the list
            isInteractiveItemNearBy = nearbyInteractiveItems.Count > 0;
            // Update assigned item because one left
            UpdateClosestInteractiveItem();
        }
    }

    // Updates the assignedInteractiveItem to be the closest in nearbyInteractiveItems
    private void UpdateClosestInteractiveItem()
    {
        closestInteractiveItem = GetClosestInteractiveItem();
    }

    // Updates the assigned closest tower to be the closest in nearbyTowers
    private void UpdateClosestTower()
    {
        closestTower = GetClosestTower();
    }

    // Returns the closest tower from nearbyTowers (or null if none)
    public B_Tower GetClosestTower()
    {
        if (nearbyTowers == null || nearbyTowers.Count == 0)
            return null;

        Vector3 playerPos = rb != null ? rb.position : transform.position;

        B_Tower best = null;
        float bestDist = float.MaxValue;

        foreach (B_Tower tower in nearbyTowers)
        {
            if (tower != null)
            {
                float distance = Vector3.Distance(playerPos, tower.transform.position);
                if (distance < bestDist)
                {
                    bestDist = distance;
                    best = tower;
                }
            }
        }

        return best;
    }

    // Check a single tower's proximity against the configured radius and add/remove it from nearbyTowers.
    // Can be called from the tower (OnTriggerEnter/Exit) or a manager that tests distances.
    public void CheckTowerProximity(B_Tower tower)
    {
        if (tower == null) return;

        Vector3 playerPos = rb != null ? rb.position : transform.position;
        float distance = Vector3.Distance(playerPos, tower.transform.position);

        if (distance <= towerCheckRadius)
        {
            if (!nearbyTowers.Contains(tower))
                nearbyTowers.Add(tower);
        }
        else
        {
            if (nearbyTowers.Contains(tower))
                nearbyTowers.Remove(tower);
        }

        isTowerNearBy = nearbyTowers.Count > 0;
        UpdateClosestTower();
    }

    // Rebuilds the nearbyTowers list by scanning all B_Tower instances in the scene
    // This is a simple, robust approach — if you prefer event-driven updates use
    // triggers on the tower side and call CheckTowerProximity instead.
    private void UpdateNearbyTowers()
    {
        nearbyTowers.Clear();

    // Find all towers in the scene and add those within radius
    // Use FindObjectsByType to avoid the obsolete API and allow faster, unsorted results
    B_Tower[] allTowers = FindObjectsByType<B_Tower>(FindObjectsSortMode.None);
        if (allTowers == null || allTowers.Length == 0)
        {
            isTowerNearBy = false;
            closestTower = null;
            return;
        }

        Vector3 playerPos = rb != null ? rb.position : transform.position;
        foreach (B_Tower tower in allTowers)
        {
            if (tower == null) continue;
            float distance = Vector3.Distance(playerPos, tower.transform.position);
            if (distance <= towerCheckRadius)
            {
                nearbyTowers.Add(tower);
            }
        }

        isTowerNearBy = nearbyTowers.Count > 0;
        UpdateClosestTower();
    }

    // Rebuilds the nearbyTowerMaterials list by scanning all B_TowerMaterial instances in the scene
    // Adds materials within radius to nearbyTowerMaterials and updates closest material.
    private void UpdateNearbyTowerMaterials()
    {
        nearbyTowerMaterials.Clear();

        B_TowerMaterial[] allMaterials = FindObjectsByType<B_TowerMaterial>(FindObjectsSortMode.None);
        if (allMaterials == null || allMaterials.Length == 0)
        {
            isTowerMaterialNearBy = false;
            ClosestTowerMaterial = null;
            return;
        }

        Vector3 playerPos = rb != null ? rb.position : transform.position;
        foreach (B_TowerMaterial mat in allMaterials)
        {
            if (mat == null) continue;
            float distance = Vector3.Distance(playerPos, mat.transform.position);
            if (distance <= towerMaterialCheckRadius)
            {
                nearbyTowerMaterials.Add(mat);
            }
        }

        isTowerMaterialNearBy = nearbyTowerMaterials.Count > 0;
        UpdateClosestTowerMaterial();
    }

    // Check a single material's proximity against the configured radius and add/remove it from nearbyTowerMaterials.
    public void CheckTowerMaterialProximity(B_TowerMaterial material)
    {
        if (material == null) return;

        Vector3 playerPos = rb != null ? rb.position : transform.position;
        float distance = Vector3.Distance(playerPos, material.transform.position);

        if (distance <= towerMaterialCheckRadius)
        {
            if (!nearbyTowerMaterials.Contains(material))
                nearbyTowerMaterials.Add(material);
        }
        else
        {
            if (nearbyTowerMaterials.Contains(material))
                nearbyTowerMaterials.Remove(material);
        }

        isTowerMaterialNearBy = nearbyTowerMaterials.Count > 0;
        UpdateClosestTowerMaterial();
    }

    // Returns the closest tower material from nearbyTowerMaterials (or null if none)
    public B_TowerMaterial GetClosestTowerMaterial()
    {
        if (nearbyTowerMaterials == null || nearbyTowerMaterials.Count == 0)
            return null;

        Vector3 playerPos = rb != null ? rb.position : transform.position;

        B_TowerMaterial best = null;
        float bestDist = float.MaxValue;

        foreach (B_TowerMaterial mat in nearbyTowerMaterials)
        {
            if (mat != null)
            {
                float distance = Vector3.Distance(playerPos, mat.transform.position);
                if (distance < bestDist)
                {
                    bestDist = distance;
                    best = mat;
                }
            }
        }

        return best;
    }

    // Updates the assigned closestTowerMaterial to be the closest in nearbyTowerMaterials
    private void UpdateClosestTowerMaterial()
    {
        ClosestTowerMaterial = GetClosestTowerMaterial();
    }

    // Determines the nearest candidate GameObject to interact with from the three
    // prioritized sources: closest interactive item, closest tower, closest tower material.
    private void UpdateClosestObjectToInteract()
    {
        GameObject best = null;
        float bestSqr = float.MaxValue;
        Vector3 myPos = transform.position;

        if (closestInteractiveItem != null)
        {
            Vector3 p = closestInteractiveItem.transform.position;
            float d = (p - myPos).sqrMagnitude;
            if (d < bestSqr)
            {
                bestSqr = d;
                best = closestInteractiveItem.gameObject;
            }
        }

        if (closestTower != null)
        {
            Vector3 p = closestTower.transform.position;
            float d = (p - myPos).sqrMagnitude;
            if (d < bestSqr)
            {
                bestSqr = d;
                best = closestTower.gameObject;
            }
        }

        if (closestTowerMaterial != null)
        {
            Vector3 p = closestTowerMaterial.transform.position;
            float d = (p - myPos).sqrMagnitude;
            if (d < bestSqr)
            {
                bestSqr = d;
                best = closestTowerMaterial.gameObject;
            }
        }

        // Assign using the property, but raise the "approach" event only when the value actually changes.
        GameObject previous = closestObjectToInteract;
        ClosestObjectToInteract = best;
        if (previous != best)
        {
            if (playerEventSOFile != null)
            {
                playerEventSOFile.PlayerApproachObjectToNoticeEvent?.Invoke(best);
                //Debug.Log($"[B_Player] ClosestObjectToInteract changed to: {(best != null ? best.name : "null")}");
            }
        }
    }

    /// <summary>
    /// Raycasts from the cursor (using psofMouseInstance's screen position when available) into the world
    /// and assigns any detected Tower/Player/Enemy/InteractiveItem to local hovered references.
    /// Assumptions: PSOF_Mouse exposes a Vector2 property named ScreenPosition. If not available,
    /// the system falls back to the current mouse position via the Input System or Input.mousePosition.
    /// </summary>
    private void DetectObjectUnderCursor()
    {
        // Reset previous hover reference
        objectUnderCursor = null;

        // Read screen position from the new Input System (Mouse.current) when available,
        // otherwise fall back to legacy Input.mousePosition.
        Vector2 screenPos;
        if (Mouse.current != null)
        {
            screenPos = Mouse.current.position.ReadValue();
        }
        else
        {
            screenPos = Input.mousePosition;
        }

        // Prefer playerCamera, then uiCamera, then Camera.main
        Camera cam = playerCamera != null ? playerCamera : (uiCamera != null ? uiCamera : Camera.main);
        if (cam == null) return;

        // Optionally apply lens undistortion correction to the screen point
        Vector2 correctedScreenPos = screenPos;
        if (useLensDistortionCorrection)
        {
            correctedScreenPos = UndistortScreenPoint(screenPos, cam);
            //if (debugCursorRay)
                //Debug.Log($"[Detect] applied lens undistort: original={screenPos} corrected={correctedScreenPos}");
        }

        Ray ray = cam.ScreenPointToRay(correctedScreenPos);

        // baseline faint ray for orientation
        if (debugCursorRay)
        {
            Debug.DrawRay(ray.origin, ray.direction * 100f, Color.gray, 0.05f);
            //Debug.Log($"[DetectObjectUnderCursor] screenPos={screenPos} cam={cam.name} rayOrigin={ray.origin} rayDir={ray.direction}");
        }

        // Perform raycast and draw colored debug visuals
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            GameObject hitObj = hit.collider != null ? hit.collider.gameObject : hit.transform.gameObject;

            //if (debugCursorRay)
                //Debug.Log($"[DetectObjectUnderCursor] Ray hit: {hitObj.name}");

            // Accept either expression wrapper components OR direct gameplay components
            bool acceptable = false;

            var te = hitObj.GetComponent<B_TowerExpression>();
            var ee = hitObj.GetComponent<B_EnemyExpression>();
            var pe = hitObj.GetComponent<B_PlayerExpression>();
            var pie = hitObj.GetComponent<B_PlayerInteractiveItemExpression>();

            if (te != null && te.IsDisplayable) acceptable = true;
            if (ee != null && ee.IsDisplayable) acceptable = true;
            if (pe != null && pe.IsDisplayable) acceptable = true;
            if (pie != null && pie.IsDisplayable) acceptable = true;

            if (!acceptable)
            {
                if (hitObj.GetComponent<B_Tower>() != null) acceptable = true;
                if (hitObj.GetComponent<B_Enemy>() != null) acceptable = true;
                if (hitObj.GetComponent<B_Player>() != null) acceptable = true;
                if (hitObj.GetComponent<B_PlayerInteractiveItem>() != null) acceptable = true;
            }

            Color drawColor = acceptable ? Color.green : Color.yellow;
            if (debugCursorRay)
            {
                Debug.DrawLine(ray.origin, hit.point, drawColor, 0.1f);
                Debug.DrawRay(hit.point, Vector3.up * 0.25f, drawColor, 0.1f);
            }

            if (acceptable)
            {
                objectUnderCursor = hitObj;
                //if (debugCursorRay) Debug.Log($"[Detect] objectUnderCursor assigned: {objectUnderCursor.name}");
            }
            else
            {
                //if (debugCursorRay) Debug.Log($"[Detect] Hit object {hitObj.name} is not an accepted type.");
                objectUnderCursor = null;
            }
        }
        else
        {
            if (debugCursorRay)
            {
                Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 0.1f);
            }
            objectUnderCursor = null;
        }
    }

    private void OnWaxPickedUp(B_Wax wax, GameObject playerObject)
    {
        // Check if the input GameObject is this player object
        if (playerObject == this.gameObject)
        {
            // Add 1 to wax collect count
            WaxCollectCount++;
            //Debug.Log($"[B_Player] {gameObject.name} collected wax. Total wax count: {waxCollectCount}");
        }
    }

    // Converts collected wax into build materials.
    // For each 10 wax collected, add one to PlayerBuildMaterialCount, then reset wax count to zero.
    public void ConvertWaxToBuildMaterials()
    {
        const int conversionRate = 10;
        int wax = WaxCollectCount;

        // If no wax collected, ensure it's zero and return
        if (wax <= 0)
        {
            WaxCollectCount = 0;
            return;
        }

        int materials = wax / conversionRate;
        if (materials > 0)
        {
            PlayerBuildMaterialCount = PlayerBuildMaterialCount + materials;
        }

        // Reset collected wax regardless of whether it yielded materials
        WaxCollectCount = 0;
    }

    // Response to a build option being selected by the UI: instantiate the provided prefab
    // at the configured buildPositionReference (position + rotation).
    private void OnPlayerBuildOptionSelect(GameObject buildPrefab)
    {
        if (buildPrefab == null)
            return;

        // Avoid instantiating during editor/playmode teardown or when the scene is unloading.
        // Creating GameObjects during OnDisable/OnDestroy or while exiting Play Mode can cause
        // Unity to warn: "Some objects were not cleaned up when closing the scene.".
        if (!Application.isPlaying)
        {
            // Not playing (editor mode) — do not instantiate runtime objects here.
            return;
        }

        // If the player GameObject's scene is not loaded (tearing down), skip instantiation.
        if (!gameObject.scene.IsValid() || !gameObject.scene.isLoaded)
        {
            return;
        }

        if (buildPositionReference == null)
        {
            Debug.LogWarning("[B_Player] BuildPositionReference is null. Cannot place build prefab.");
            return;
        }

        // Instantiate at the reference's position only (no rotation applied)
        // Consume a build material when placing via UI selection
        if (PlayerBuildMaterialCount > 0)
        {
            PlayerBuildMaterialCount = PlayerBuildMaterialCount - 1;
            Instantiate(buildPrefab, buildPositionReference.position, Quaternion.identity);
        }
        else
        {
            Debug.LogWarning("[B_Player] No build materials available to place build prefab (UI).\nPlease obtain materials before placing.");
        }
    }

    // Invoked when any tower's removal process completes. Give the player one build material.
    private void OnTowerRemovedEvent(B_Tower tower)
    {
        // Increment via the property to trigger any PSOF notifications
        PlayerBuildMaterialCount = PlayerBuildMaterialCount + 1;
    }

    // Invoked when any tower material's removal completes. Give the player one build material.
    private void OnTowerMaterialRemovedEvent(B_TowerMaterial material)
    {
        // Increment via the property to trigger any PSOF notifications
        PlayerBuildMaterialCount = PlayerBuildMaterialCount + 1;
    }

    // Invoked when any tower is destroyed. Give the player one build material.
    private void OnTowerDestroyedEvent(B_Tower tower)
    {
        // Increment via the property to trigger any PSOF notifications
        PlayerBuildMaterialCount = PlayerBuildMaterialCount + 1;
    }

    /// <summary>
    /// Attempts to undo a simple radial lens distortion applied by post-processing.
    /// Uses an iterative Newton-style approach to find the undistorted normalized screen position.
    /// Inputs/outputs are in screen space (pixels) and account for camera pixel rect.
    /// </summary>
    private Vector2 UndistortScreenPoint(Vector2 screenPos, Camera cam)
    {
        if (cam == null) return screenPos;

        Rect pixelRect = cam.pixelRect;
        // Convert to normalized (0..1) relative to pixelRect
        Vector2 nd = new Vector2((screenPos.x - pixelRect.x) / pixelRect.width,
                                 (screenPos.y - pixelRect.y) / pixelRect.height);

        // Translate to center-based coordinates [-1,1] with center at ldCenter
        Vector2 p = new Vector2((nd.x - ldCenter.x) * 2f, (nd.y - ldCenter.y) * 2f);

        // Iteratively solve for undistorted p0 such that Distort(p0) ~= p
        Vector2 p0 = p; // initial guess
        for (int i = 0; i < 8; i++)
        {
            Vector2 d = DistortNormalized(p0);
            Vector2 err = d - p;
            float errMag = err.sqrMagnitude;
            if (errMag < 1e-6f) break;
            // simple Jacobian-free update: move opposite to error scaled
            p0 -= err * 0.5f;
        }

        // Convert back to normalized screen space
        Vector2 ndCorrected = new Vector2(p0.x * 0.5f + ldCenter.x, p0.y * 0.5f + ldCenter.y);
        Vector2 spCorrected = new Vector2(ndCorrected.x * pixelRect.width + pixelRect.x,
                                          ndCorrected.y * pixelRect.height + pixelRect.y);
        return spCorrected;
    }

    // Apply the same distortion model used by the post-process (approximate)
    private Vector2 DistortNormalized(Vector2 p)
    {
        // p is in [-1,1] relative to center
        float r2 = (p.x * p.x) * ldXMultiplier + (p.y * p.y) * ldYMultiplier;
        float k = 1f + ldIntensity * r2;
        Vector2 d = p * k * ldScale;
        return d;
    }

    #endregion
}
