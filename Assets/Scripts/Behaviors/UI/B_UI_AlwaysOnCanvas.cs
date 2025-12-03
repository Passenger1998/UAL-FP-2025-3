using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

public enum UIGameState
{
    MainMenu,
    InGameRunning,
    InGamePaused
}

public class B_UI_AlwaysOnCanvas : MonoBehaviour
{
    [Header("UI Game State")]
    [SerializeField] private UIGameState currentUIGameState = UIGameState.MainMenu;
    private UIGameState previousUIGameState;
    
    [Header("UI Object References")]
    [SerializeField] private GameObject mainMenuUIObj;
    [SerializeField] private GameObject inGameRunningUIObj;
    [SerializeField] private GameObject inGamePausedUIObj;
    [SerializeField] private GameObject playerBuildMenuObj;
    [SerializeField] private GameObject selectMenuObj;
    [SerializeField] private GameObject instructionNoticeObj;

    // When the select menu is open we want to prevent certain
    // sibling info display objects from becoming active.
    private List<GameObject> blockedInfoObjects = new List<GameObject>();

    [Header("Event References")]
    [SerializeField] private ESOF_UI uiEventSOFile;
    [SerializeField] protected ESOF_Player playerEventSOFile;
    [SerializeField] protected ESOF_Scene sceneEventSOFile;
    
    [Header("Player Parameter Reference")]
    [SerializeField] private PSOF_Player psofPlayerInstance;

    [Header("UI References - Player Health Bar")]
    [SerializeField] private TMPro.TextMeshProUGUI textBasePlayerHealthBarTMP;

    [Header("UI References - Mouse Label")]
    [SerializeField] private TMPro.TextMeshProUGUI textBaseMouseTMP;

    [Header("Mouse Follow Calibration")]
    [Tooltip("Minimum follow multiplier when the pointer is near the canvas center (0..1 keeps label near center)")]
    [SerializeField] private float mouseFollowMin = 1.0f;
    [Tooltip("Maximum follow multiplier when the pointer is far from center. Values > 1 will push the label beyond the pointer along the same vector.")]
    [SerializeField] private float mouseFollowMax = 1.25f;
    // NOTE: uses a proportional (linear) mapping from center distance to follow multiplier.
    [Tooltip("Enable the calibrated follow behavior for the mouse label")]
    [SerializeField] private bool enableMouseFollowCalibration = true;

    [Header("UI References - Player Tool State Select")]
    //[SerializeField] private System.Collections.Generic.List<TMPro.TextMeshProUGUI> playerToolStateSelectTMPList;

    // Properties
    public UIGameState CurrentUIGameState 
    { 
        get => currentUIGameState; 
        set 
        { 
            if (currentUIGameState != value)
            {
                previousUIGameState = currentUIGameState;
                currentUIGameState = value;
                if (uiEventSOFile != null && uiEventSOFile.UIGameStateChangedEvent != null)
                {
                    uiEventSOFile.UIGameStateChangedEvent.Invoke(currentUIGameState);
                }
            }
        } 
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initialize previous state
        previousUIGameState = currentUIGameState;
        // Hide the system cursor so the game can use a custom cursor/label
        Cursor.visible = false;
        
        // Set initial UI state
        OnUIGameStateChanged(currentUIGameState);
        // Ensure select menu is hidden at start
        if (selectMenuObj != null)
            selectMenuObj.SetActive(false);
        // Ensure instruction notice is hidden at start
        if (instructionNoticeObj != null)
            instructionNoticeObj.SetActive(false);
        // Populate tool state selection display (runs once at start)
        //UpdatePlayerToolStateSelectDisplay();
    }

    private void OnEnable()
    {
        if (uiEventSOFile != null)
        {
            uiEventSOFile.UIGameStateChangedEvent += OnUIGameStateChanged;
            // Listen for instruction toggle events
            uiEventSOFile.InstructionToggleEvent += OnInstructionToggled;
        }

        if (playerEventSOFile != null)
        {
            playerEventSOFile.PSOFResponseSendEvent += OnPlayerParameterReceived;
            if (psofPlayerInstance == null)
            {
                playerEventSOFile.PSOFRequestEvent?.Invoke();
            }
        }
        if (sceneEventSOFile != null)
        {
            sceneEventSOFile.SelectMenuToggleEvent += OnSelectMenuToggled;
        }
    }

    private void OnDisable()
    {
        if (uiEventSOFile != null)
        {
            uiEventSOFile.UIGameStateChangedEvent -= OnUIGameStateChanged;
            // Stop listening for instruction toggle events
            uiEventSOFile.InstructionToggleEvent -= OnInstructionToggled;
        }

        if (playerEventSOFile != null)
        {
            playerEventSOFile.PSOFResponseSendEvent -= OnPlayerParameterReceived;
        }
        if (sceneEventSOFile != null)
        {
            sceneEventSOFile.SelectMenuToggleEvent -= OnSelectMenuToggled;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Check for UI game state changes
        CheckUIGameStateChanged();
        // Always update the mouse-following label position
        UpdateMouseLabelPosition();
        UpdatePlayerHealthBar();
        // Update build menu visibility based on the player's current tool
        UpdatePlayerBuildMenuVisibility();
        // Prevent sibling info displays from becoming active while select menu is open
        EnforceBlockedInfoDisplays();
    }

    /// <summary>
    /// Detects if the UI game state has changed and invokes the event
    /// </summary>
    private void CheckUIGameStateChanged()
    {
        if (currentUIGameState != previousUIGameState)
        {
            previousUIGameState = currentUIGameState;
            if (uiEventSOFile != null && uiEventSOFile.UIGameStateChangedEvent != null)
            {
                uiEventSOFile.UIGameStateChangedEvent.Invoke(currentUIGameState);
            }
        }
    }

    /// <summary>
    /// Response method for UI game state changed event
    /// Toggles the active state of UI objects based on the current game state
    /// </summary>
    /// <param name="newState">The new UI game state</param>
    private void OnUIGameStateChanged(UIGameState newState)
    {
        // Deactivate all UI objects first
        if (mainMenuUIObj != null) mainMenuUIObj.SetActive(false);
        if (inGameRunningUIObj != null) inGameRunningUIObj.SetActive(false);
        if (inGamePausedUIObj != null) inGamePausedUIObj.SetActive(false);

        // Activate the appropriate UI object based on the new state
        switch (newState)
        {
            case UIGameState.MainMenu:
                if (mainMenuUIObj != null) mainMenuUIObj.SetActive(true);
                break;
            case UIGameState.InGameRunning:
                if (inGameRunningUIObj != null) inGameRunningUIObj.SetActive(true);
                break;
            case UIGameState.InGamePaused:
                if (inGamePausedUIObj != null) inGamePausedUIObj.SetActive(true);
                break;
        }
    }

    /// <summary>
    /// Public method to set the UI game state
    /// </summary>
    /// <param name="newState">The new UI game state</param>
    public void SetUIGameState(UIGameState newState)
    {
        CurrentUIGameState = newState;
    }

    /// <summary>
    /// Reference accessor for the player's build menu GameObject.
    /// Assign in Inspector or via code at runtime.
    /// </summary>
    public GameObject PlayerBuildMenu
    {
        get => playerBuildMenuObj;
        set => playerBuildMenuObj = value;
    }

    /// <summary>
    /// Safely toggle the active state of the player's build menu.
    /// </summary>
    /// <param name="active">True to show, false to hide.</param>
    public void SetPlayerBuildMenuActive(bool active)
    {
        if (playerBuildMenuObj != null)
            playerBuildMenuObj.SetActive(active);
    }

    protected virtual void OnPlayerParameterReceived(PSOF_Player playerData)
    {
        psofPlayerInstance = playerData;
        UpdatePlayerHealthBar();
        // Update tool state selection display when PSOF arrives
        //UpdatePlayerToolStateSelectDisplay();
        // Now you can use psofPlayerInstance.moveSpeed, psofPlayerInstance.smoothSpeed, etc.
    }

    private void UpdatePlayerHealthBar()
    {
        if (textBasePlayerHealthBarTMP != null && psofPlayerInstance != null)
        {
            // Assume PlayerHealth is a float or int, and psofPlayerInstance has MaxHealth
            float health = psofPlayerInstance.PlayerHealth;
            float maxHealth = psofPlayerInstance.PlayerMaxHealth;
            int barLength = 10;
            float percent = (maxHealth > 0) ? (health / maxHealth) : 0f;
            int filled = Mathf.RoundToInt(percent * barLength);
            int empty = barLength - filled;
            string bar = "[" + new string('█', filled) + new string('░', empty) + "] ";
            int percentInt = Mathf.RoundToInt(percent * 100f);
            textBasePlayerHealthBarTMP.text = bar + percentInt.ToString() + "%";
        }
    }

    /// <summary>
    /// Shows or hides the player build menu based on the player's current tool state.
    /// If `psofPlayerInstance` is null, the build menu will be hidden.
    /// </summary>
    private void UpdatePlayerBuildMenuVisibility()
    {
        if (playerBuildMenuObj == null)
            return;

        if (psofPlayerInstance == null)
        {
            playerBuildMenuObj.SetActive(false);
            return;
        }

        bool isBuildTool = psofPlayerInstance.CurrentPlayerToolState == PlayerToolState.BUILD;
        playerBuildMenuObj.SetActive(isBuildTool);
    }

    /// <summary>
    /// Response for scene select menu toggle event. Toggles the select menu GameObject active state.
    /// </summary>
    /// <param name="isOn">True to show, false to hide.</param>
    private void OnSelectMenuToggled(bool isOn)
    {
        if (selectMenuObj != null)
        {
            selectMenuObj.SetActive(isOn);
            if (isOn)
                BlockSiblingInfoDisplays();
            else
                ClearBlockedInfoDisplays();
        }
    }

    // Scan siblings (shared parent with selectMenuObj) for info display components
    // and make sure they stay inactive while the select menu is active.
    private void BlockSiblingInfoDisplays()
    {
        blockedInfoObjects.Clear();
        if (selectMenuObj == null)
            return;

        Transform parent = selectMenuObj.transform.parent != null ? selectMenuObj.transform.parent : selectMenuObj.transform;
        foreach (Transform child in parent)
        {
            if (child == selectMenuObj.transform)
                continue;

            GameObject go = child.gameObject;
            if (go.GetComponent<B_UI_EnemyInformationDisplay>() != null || go.GetComponent<B_UI_TowerInformationDisplay>() != null)
            {
                // Track for enforcement and immediately deactivate
                if (!blockedInfoObjects.Contains(go))
                    blockedInfoObjects.Add(go);
                if (go.activeSelf)
                    go.SetActive(false);
            }
        }
    }

    private void ClearBlockedInfoDisplays()
    {
        blockedInfoObjects.Clear();
    }

    // Called every frame while select menu is active to prevent re-activation
    private void EnforceBlockedInfoDisplays()
    {
        if (selectMenuObj == null || !selectMenuObj.activeInHierarchy)
            return;

        for (int i = 0; i < blockedInfoObjects.Count; i++)
        {
            var go = blockedInfoObjects[i];
            if (go != null && go.activeSelf)
                go.SetActive(false);
        }
    }

    /// <summary>
    /// Response for UI instruction toggle event. Shows or hides the instruction notice GameObject.
    /// </summary>
    /// <param name="isOn">True to show, false to hide.</param>
    private void OnInstructionToggled(bool isOn)
    {
        if (instructionNoticeObj != null)
        {
            instructionNoticeObj.SetActive(isOn);
        }
    }

    /// <summary>
    /// Populate the TMP list with enum names from the PSOF_Player availableToolStates.
    /// Shows up to the first 5 available tool states in order. Any extra TMP entries
    /// beyond the available states are set to "XXX".
    /// Safe to call when psofPlayerInstance is null (will set all entries to "XXX").
    /// </summary>
    // private void UpdatePlayerToolStateSelectDisplay()
    // {
    //     if (playerToolStateSelectTMPList == null || playerToolStateSelectTMPList.Count == 0)
    //         return;

    //     int maxToShow = 5;
    //     var states = psofPlayerInstance != null ? psofPlayerInstance.AvailableToolStates : null;

    //     for (int i = 0; i < playerToolStateSelectTMPList.Count; i++)
    //     {
    //         var tmp = playerToolStateSelectTMPList[i];
    //         if (tmp == null) continue;

    //         if (states != null && i < states.Count && i < maxToShow)
    //         {
    //             tmp.text = SplitOnCaps(states[i].ToString());
    //         }
    //         else
    //         {
    //             tmp.text = "XXX";
    //         }
    //     }
    // }

    // Insert a newline before capital letters when previous char is lowercase or a digit.
    // Example: "HoldingRepairTool" -> "Holding\nRepair\nTool"
    // private static string SplitOnCaps(string s)
    // {
    //     if (string.IsNullOrEmpty(s)) return s;
    //     var sb = new System.Text.StringBuilder();
    //     sb.Append(s[0]);
    //     for (int i = 1; i < s.Length; i++)
    //     {
    //         char c = s[i];
    //         char prev = s[i - 1];
    //         if (char.IsUpper(c) && (char.IsLower(prev) || char.IsDigit(prev)))
    //         {
    //             sb.Append('\n');
    //         }
    //         sb.Append(c);
    //     }
    //     return sb.ToString();
    // }

    /// <summary>
    /// Move the mouse-following TMP object to the current mouse position.
    /// Handles both UI RectTransform cases (Canvas) and world-space TextMeshPro.
    /// Assumptions: Camera.main is available for world-space conversion. Assign
    /// the `textBaseMouseTMP` field in the Inspector.
    /// </summary>
    private void UpdateMouseLabelPosition()
    {
        if (textBaseMouseTMP == null)
            return;

        // If the TMP has a RectTransform, treat it as UI and position inside its parent canvas
        var rt = textBaseMouseTMP.transform as RectTransform;
        if (rt != null)
        {
            // Prefer the Canvas that is actually a parent of the TMP. Finding by tag is brittle
            // (there may be multiple canvases or no Canvas-tagged object). Use GetComponentInParent.
            Canvas parentCanvas = rt.GetComponentInParent<Canvas>();

            // If we have a valid parent canvas and it's not world-space, convert the screen point
            // to a world point on the canvas and set the RectTransform position. This handles
            // ScreenSpace-Overlay and ScreenSpace-Camera correctly.
            if (parentCanvas != null && parentCanvas.renderMode != RenderMode.WorldSpace)
            {
                RectTransform canvasRect = parentCanvas.GetComponent<RectTransform>();
                Vector2 screenPos = GetMouseScreenPosition();
                // Apply calibration so the label follows more as the pointer moves away from canvas center
                if (enableMouseFollowCalibration)
                {
                    screenPos = CalibrateMouseScreenPosition(screenPos);
                }
                Camera cam = parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : parentCanvas.worldCamera;

                // Convert screen point to a world point on the canvas plane.
                Vector3 worldPoint;
                if (RectTransformUtility.ScreenPointToWorldPointInRectangle(canvasRect, screenPos, cam, out worldPoint))
                {
                    rt.position = worldPoint;
                }
                else
                {
                    // Fallback: convert to local point and set anchoredPosition (less ideal but safe)
                    Vector2 localPoint;
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, cam, out localPoint);
                    rt.anchoredPosition = localPoint;
                }
            }
            else
            {
                // World-space canvas or no parent canvas: convert to world point using Camera.main.
                var cam = Camera.main;
                if (cam != null)
                {
                    Vector2 mouseScreen = GetMouseScreenPosition();
                    if (enableMouseFollowCalibration)
                        mouseScreen = CalibrateMouseScreenPosition(mouseScreen);
                    float z = Vector3.Dot(rt.position - cam.transform.position, cam.transform.forward);
                    Vector3 mousePos = new Vector3(mouseScreen.x, mouseScreen.y, Mathf.Max(0.01f, z));
                    rt.position = cam.ScreenToWorldPoint(mousePos);
                }
                else
                {
                    var ms = GetMouseScreenPosition();
                    rt.position = new Vector3(ms.x, ms.y, rt.position.z);
                }
            }
        }
        else
        {
            // Non-UI TextMeshPro: move in world space based on Camera.main
            var cam = Camera.main;
            if (cam != null)
            {
                Vector2 mouseScreen = GetMouseScreenPosition();
                if (enableMouseFollowCalibration)
                    mouseScreen = CalibrateMouseScreenPosition(mouseScreen);
                float z = Vector3.Dot(textBaseMouseTMP.transform.position - cam.transform.position, cam.transform.forward);
                Vector3 mousePos = new Vector3(mouseScreen.x, mouseScreen.y, Mathf.Max(0.01f, z));
                textBaseMouseTMP.transform.position = cam.ScreenToWorldPoint(mousePos);
            }
            else
            {
                var ms = GetMouseScreenPosition();
                textBaseMouseTMP.transform.position = new Vector3(ms.x, ms.y, textBaseMouseTMP.transform.position.z);
            }
        }
    }

    // Returns the current mouse/touch pointer position in screen-space (Vector2)
    private static Vector2 GetMouseScreenPosition()
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        // Prefer the new Input System if enabled
        if (Mouse.current != null)
            return Mouse.current.position.ReadValue();
        // Fallback to pointer (touch) if mouse isn't present
        if (Pointer.current != null)
            return Pointer.current.position.ReadValue();
        return Vector2.zero;
#else
        // Legacy Input Manager
        Vector3 mp = Input.mousePosition;
        return new Vector2(mp.x, mp.y);
#endif
    }

    // Calibrates the raw mouse screen position so the label follows more when the
    // pointer is further away from the canvas/screen center. Uses serialized
    // min/max multipliers and an exponent curve. Returns a new screen-space
    // position to use for the label placement conversions.
    private Vector2 CalibrateMouseScreenPosition(Vector2 screenPos)
    {
        // Use the screen center as the calibration pivot. This is a robust default
        // for common Canvas setups (ScreenSpace-Overlay and typical ScreenSpace-Camera).
        Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        Vector2 dir = screenPos - center;
        float dist = dir.magnitude;

        // Define a reference maximum distance (half of the smaller screen dimension)
        float maxDist = Mathf.Min(Screen.width, Screen.height) * 0.5f;
        float normalized = (maxDist > 0f) ? Mathf.Clamp01(dist / maxDist) : 0f;

    // Use a proportional (linear) mapping: follow transitions linearly from min to max
    // based on normalized distance (0 == center, 1 == edge reference).
    float follow = Mathf.Lerp(mouseFollowMin, mouseFollowMax, normalized);

        // If the pointer is essentially at center, just return a small offset
        if (dir.sqrMagnitude <= 0.000001f)
            return center + dir * mouseFollowMin;

        Vector2 result = center + dir * follow;
        return result;
    }

}
