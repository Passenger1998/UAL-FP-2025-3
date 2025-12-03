using UnityEngine;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;

public enum TowerType
{
    Direction,
    Zone,
    Core,
    none
}

public class B_Tower : MonoBehaviour
{
    
    [FoldoutGroup("General Settings", expanded: true)]
    [SerializeField] protected DSOF_ESOFBundle esofBundle;
    [FoldoutGroup("General Settings", expanded: true)]
    [SerializeField] protected DSOF_TowerSettings dsofTowerSettings;
    [FoldoutGroup("General Settings", expanded: true)]
    [SerializeField] protected bool isUseTowerSettings = false;

    [FoldoutGroup("General Settings", expanded: true)]
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Player playerEventSOFile;
    [FoldoutGroup("General Settings", expanded: true)]
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Tower towerEventSOFile;
    [FoldoutGroup("General Settings", expanded: true)]
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Enemy enemyEventSOFile;
    [FoldoutGroup("General Settings", expanded: true)]
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Item itemEventSOFile;
    [FoldoutGroup("General Settings", expanded: true)]
    [SerializeField] protected PSOF_Player psofPlayerInstance;
    [FoldoutGroup("General Settings", expanded: true)]
    [SerializeField] protected PSOF_Tower psofTowerInstance;
    [FoldoutGroup("General Settings", expanded: true)]
    [SerializeField] protected float holdDetectRange = 5f;
    [FoldoutGroup("General Settings", expanded: true)]
    [SerializeField] protected TowerType towerType;
    [FoldoutGroup("General Settings", expanded: true)]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField] protected GameObject ammunitionPrefab;
    [FoldoutGroup("General Settings", expanded: true)]
    [SerializeField] protected List<GameObject> ammunitionInstance_List = new List<GameObject>();

    // When an ESOF bundle is assigned, hide the individual ESOF references
    // in the inspector to encourage using the bundle instead.
    protected bool HideEsofFieldsInInspector => esofBundle != null;


    protected bool isTowerTypeCore => towerType == TowerType.Core;
    [FoldoutGroup("Tower Energy System", expanded: true)]
    [Header("Tower Energy System")]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField] protected float towerMaxEnergy = 100f;
    public float TowerMaxEnergy
    {
        get { return towerMaxEnergy; }
        set 
        { 
            if (towerMaxEnergy != value)
            {
                towerMaxEnergy = value; 

                if (psofTowerInstance != null)
                {
                    psofTowerInstance.OnTowerMaxEnergyChanged(value);
                }
            }
        }
    }
    [FoldoutGroup("Tower Energy System", expanded: true)]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField] protected float towerCurrentEnergy = 0f;
    public float TowerCurrentEnergy
    {
        get { return towerCurrentEnergy; }
        set
        {
            if (towerCurrentEnergy != value)
            {
                towerCurrentEnergy = value;
                if (psofTowerInstance != null)
                {
                    psofTowerInstance.OnTowerCurrentEnergyChanged(value);
                }
                    
                CheckEnergy();
            }
        }
    }
    // NOTE: `gameLoopData` was previously used to source the energy-decrease
    // per fire value. That usage has been removed in favor of either a
    // per-tower inspector value or a value supplied by `DSOF_TowerSettings`.
    // Keep a small inspector-exposed fallback so designers can set the
    // energy-decrease directly on the tower when `isUseTowerSettings` is false.
    [FoldoutGroup("Tower Energy System", expanded: true)]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField] protected float energyDecreaseInspector = 1f;
    [FoldoutGroup("Tower Energy System", expanded: true)]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField, ReadOnly] protected float energyDecreasePerFire;
    [FoldoutGroup("Tower Energy System", expanded: true)]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField, ReadOnly] protected bool towerIsDepleted = false;
    public bool TowerIsDepleted 
    { 
        get { return towerIsDepleted; } 
        set 
        { 
            if (towerIsDepleted != value)
            {
                towerIsDepleted = value;
                if (psofTowerInstance != null)
                {
                    psofTowerInstance.OnTowerIsDepletedChanged(value);
                }
            }
        }
    }

    // energyDecreasePerFire is the runtime value used when the tower fires.
    // It will be assigned at `Start()` either from `towerSettings` (when
    // `isUseTowerSettings` is true) or from `energyDecreaseInspector`.
    [FoldoutGroup("Tower Health System", expanded: false)]
    [Header("Tower Health System")]
    //[HideIf(nameof(HideNotCoreParametersInInspector))]
    [SerializeField] protected float towerMaxHealth = 100f;
    public float TowerMaxHealth 
    { 
        get { return towerMaxHealth; } 
        set 
        { 
            if (towerMaxHealth != value)
            {
                towerMaxHealth = value;
                if (psofTowerInstance != null)
                {
                    psofTowerInstance.OnTowerMaxHealthChanged(value);
                }
            }
        }
    }
    [FoldoutGroup("Tower Health System", expanded: false)]
    //[HideIf(nameof(HideNotCoreParametersInInspector))]
    [SerializeField] protected float towerCurrentHealth = 100f;
    public float TowerCurrentHealth
    {
        get { return towerCurrentHealth; }
        set
        {
            if (towerCurrentHealth != value)
            {
                towerCurrentHealth = value;
                if (psofTowerInstance != null)
                    psofTowerInstance.OnTowerCurrentHealthChanged(value);
                CheckHealth();
            }
        }
    }
    [FoldoutGroup("Tower Health System", expanded: false)]
    //[HideIf(nameof(HideNotCoreParametersInInspector))]
    [SerializeField] protected float towerHealthRepairRate = 10f;
    public float TowerHealthRepairRate 
    {
        get { return towerHealthRepairRate; }
        set
        {
            if (towerHealthRepairRate != value)
            {
                towerHealthRepairRate = value;
                if (psofTowerInstance != null)
                {
                    psofTowerInstance.OnTowerHealthRepairRateChanged(value);
                }
            }
        }
    }
    [FoldoutGroup("Tower Health System", expanded: false)]
    //[HideIf(nameof(HideNotCoreParametersInInspector))]
    [SerializeField] protected bool isBeingRepaired = false;
    public bool IsBeingRepaired
    {
        get { return isBeingRepaired; }
        set
        {
            if (isBeingRepaired != value)
            {
                isBeingRepaired = value;
                if (psofTowerInstance != null)
                {
                    psofTowerInstance.OnTowerBeingRepairedChanged(value);
                }
            }
        }
    }
    [FoldoutGroup("Tower Recharge System", expanded: false)]
    [Header("Tower Recharge System")]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField] protected float towerRechargeRate = 10f;
    [FoldoutGroup("Tower Recharge System", expanded: false)]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField] protected bool isBeingRecharged = false;
    public bool IsBeingRecharged
    {
        get { return isBeingRecharged; }
        set
        {
            if (isBeingRecharged != value)
            {
                isBeingRecharged = value;
                if (psofTowerInstance != null)
                {
                    psofTowerInstance.OnTowerBeingRechargedChanged(value);
                }
            }
        }
    }
    [FoldoutGroup("Tower Remove System", expanded: false)]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField] protected bool isBeingRemoved = false;
    public bool IsBeingRemoved
    {
        get { return isBeingRemoved; }
        set
        {
            if (isBeingRemoved != value)
            {
                isBeingRemoved = value;
                if (psofTowerInstance != null)
                    psofTowerInstance.OnTowerBeingRemovedChanged(value);
            }
        }
    }
    [FoldoutGroup("Tower Remove System", expanded: false)]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField] protected float towerRemoveProcess = 0f;
    public float TowerRemoveProcess
    {
        get { return towerRemoveProcess; }
        set
        {
            if (towerRemoveProcess != value)
            {
                towerRemoveProcess = value;
                if (psofTowerInstance != null)
                    psofTowerInstance.OnTowerRemoveProcessChanged(value);
            }
        }
    }
    [FoldoutGroup("Tower Remove System", expanded: false)]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField] protected float towerRemoveProcessMax = 100f;
    public float TowerRemoveProcessMax
    {
        get { return towerRemoveProcessMax; }
        set
        {
            if (towerRemoveProcessMax != value)
            {
                towerRemoveProcessMax = value;
                if (psofTowerInstance != null)
                {
                    psofTowerInstance.OnTowerRemoveProcessMaxChanged(value);
                }
                    
            }
        }
    }
    [FoldoutGroup("Tower Remove System", expanded: false)]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField] protected float towerRemoveRate = 50f;
    public float TowerRemoveRate
    {
        get { return towerRemoveRate; }
        set
        {
            if (towerRemoveRate != value)
            {
                towerRemoveRate = value;
                if (psofTowerInstance != null)
                {
                    psofTowerInstance.OnTowerRemoveRateChanged(value);
                }
            }
        }
    }
    
    [FoldoutGroup("Button Configuration", expanded: false)]
    [Header("Button Configuration")]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField] protected B_PII_Button referenceButton;

    protected B_Player playerReference;
    [FoldoutGroup("Power", expanded: false)]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField] protected bool isPowerOn = false;
    public bool IsPowerOn
    {
        get { return isPowerOn; }
        set
        {
            // Only act when the value actually changes
            if (isPowerOn != value)
            {
                isPowerOn = value;

                if (towerEventSOFile != null)
                {
                    towerEventSOFile.TowerPowerChangedEvent?.Invoke(this, isPowerOn);
                }
                if (psofTowerInstance != null)
                {
                    psofTowerInstance.OnTowerIsPowerOnChanged(value);
                }
            }
        }
    }
    [FoldoutGroup("Power", expanded: false)]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField] protected bool isAutomatic = true;
    public  bool IsAutomatic
    {
        get { return isAutomatic; }
        set
        {
            if (isAutomatic != value)
            {
                isAutomatic = value;
                if (psofTowerInstance != null)
                {
                    psofTowerInstance.OnTowerIsAutomaticChanged(value);
                }
            }
        }
    }
    [FoldoutGroup("Player Hold State", expanded: false)]
    [Header("Player Hold State")]
    //[HideIf(nameof(isTowerTypeCore))]
    [SerializeField] protected bool isMovable = true;
    public bool IsMovable
    {
        get { return isMovable; }
        set
        {
            if (isMovable != value)
            {
                isMovable = value;
                if (psofTowerInstance != null)
                {
                    psofTowerInstance.OnTowerIsMovableChanged(value);
                }
            }
        }
    }   
    [FoldoutGroup("Player Hold State", expanded: false)]
    [HideIf(nameof(isTowerTypeCore))]
    [SerializeField] protected bool isHoldbyPlayer = false;
    public bool IsHoldbyPlayer
    {
        get { return isHoldbyPlayer; }
        set
        {
            if (isHoldbyPlayer != value)
            {
                isHoldbyPlayer = value;
                if (psofTowerInstance != null)
                {
                    psofTowerInstance.OnTowerIsHoldbyPlayerChanged(value);
                }
            }
        }
    }
    protected Rigidbody rb;
    // remember previous kinematic state so we can restore on release
    protected bool prevRbKinematic = false;

#if UNITY_EDITOR
    // Cached inspector values to detect runtime changes made in the Inspector
    double _last_towerMaxEnergy;
    double _last_towerCurrentEnergy;
    double _last_towerMaxHealth;
    double _last_towerCurrentHealth;
    double _last_towerHealthRepairRate;

    double _last_towerRemoveProcess;
    double _last_towerRemoveProcessMax;
    double _last_towerRemoveRate;

    bool _last_isBeingRepaired;
    bool _last_isBeingRecharged;
    bool _last_isBeingRemoved;
    bool _last_isPowerOn;
    bool _last_isAutomatic;
    bool _last_isMovable;
    bool _last_isHoldbyPlayer;
#endif
    protected virtual void OnEnable()
    {
        // Initialize PSOF_Tower instance
        psofTowerInstance = ScriptableObject.CreateInstance<PSOF_Tower>();
        if (psofTowerInstance != null)
        {
            psofTowerInstance.AssignFromTower(this);
        }

        // If any ESOF references were not set on the inspector, try to
        // populate them from the configured `esofBundle`.
        if (esofBundle != null)
        {
            AssignEsofReferencesFromBundleSimple();
        }

        if (towerEventSOFile != null)
        {
            towerEventSOFile.PSOFResponseSendEvent?.Invoke(psofTowerInstance);
        }

        if (towerEventSOFile != null)
        {
            towerEventSOFile.PSOFRequestEvent += OnTowerParameterSOFileRequest;
        }

        if (playerEventSOFile != null)
        {
            playerEventSOFile.PSOFResponseSendEvent += OnPlayerParameterReceived;
            playerEventSOFile.PlayerHoldItemRequestEvent += OnPlayerHoldItemRequest;
            playerEventSOFile.PlayerHoldItemMovementEvent += OnPlayerHoldItemMovement;

            if (psofPlayerInstance == null)
            {
                playerEventSOFile.PSOFRequestEvent?.Invoke();
            }
        }

        if (itemEventSOFile != null)
        {
            itemEventSOFile.ButtonGetToggledEvent += OnButtonGetToggled;
        }

        // Subscribe tower-related events only when towerEventSOFile is set
        if (towerEventSOFile != null)
        {
            towerEventSOFile.TowerGetRepairedByPlayerEvent += OnTowerGetRepairedEvent;
                // Player-initiated removal (start/stop removal process)
                towerEventSOFile.TowerGetRemovedByPlayerEvent += OnTowerGetRemovedByPlayerEvent;
            towerEventSOFile.TowerReceiveAmmoEvent += OnTowerReceiveAmmoEvent;
            // Respond when another tower (or ammo processed as tower repair) recharges this tower
            towerEventSOFile.TowerGetRechargedByTowerEvent += OnTowerGetRechargedByTowerEvent;
            // Respond to external energy affects (positive or negative)
            towerEventSOFile.TowerEnergyExternalAffectEvent += OnTowerEnergyExternalAffectEvent;

            // Respond when a tower removal completes
            towerEventSOFile.TowerRemovedEvent += OnTowerRemovedEvent;

            // Respond when a tower is destroyed
            towerEventSOFile.TowerDestroyedEvent += OnTowerDestroyedEvent;

            // Respond when a player requests toggling tower power
            towerEventSOFile.TowerPowerToggleEvent += OnTowerPowerToggleEvent;

            towerEventSOFile.TowerFireEvent += OnTowerFireEvent_TowerEnergyConsumption;
            towerEventSOFile.TowerFireEvent += OnTowerFireEvent;
        }

    #if UNITY_EDITOR
        // Initialize cached values for inspector-change detection while playing
        // _last_towerMaxEnergy = towerMaxEnergy;
        // _last_towerCurrentEnergy = towerCurrentEnergy;
        // _last_towerMaxHealth = towerMaxHealth;
        // _last_towerCurrentHealth = towerCurrentHealth;
        // _last_towerHealthRepairRate = towerHealthRepairRate;

        // _last_towerRemoveProcess = towerRemoveProcess;
        // _last_towerRemoveProcessMax = towerRemoveProcessMax;
        // _last_towerRemoveRate = towerRemoveRate;

        // _last_isBeingRepaired = isBeingRepaired;
        // _last_isBeingRecharged = isBeingRecharged;
        // _last_isBeingRemoved = isBeingRemoved;
        // _last_isPowerOn = isPowerOn;
        // _last_isAutomatic = isAutomatic;
        // _last_isMovable = isMovable;
        // _last_isHoldbyPlayer = isHoldbyPlayer;
    #endif
    }

    protected virtual void OnDisable()
    {
        if (towerEventSOFile != null)
        {
            towerEventSOFile.PSOFRequestEvent -= OnTowerParameterSOFileRequest;
        }

        if (playerEventSOFile != null)
        {
            playerEventSOFile.PSOFResponseSendEvent -= OnPlayerParameterReceived;
            playerEventSOFile.PlayerHoldItemRequestEvent -= OnPlayerHoldItemRequest;
            playerEventSOFile.PlayerHoldItemMovementEvent -= OnPlayerHoldItemMovement;
        }

        if (itemEventSOFile != null)
        {
            itemEventSOFile.ButtonGetToggledEvent -= OnButtonGetToggled;
        }

        if (towerEventSOFile != null)
        {
            towerEventSOFile.TowerGetRepairedByPlayerEvent -= OnTowerGetRepairedEvent;
                // Unsubscribe player-initiated removal
                towerEventSOFile.TowerGetRemovedByPlayerEvent -= OnTowerGetRemovedByPlayerEvent;
            towerEventSOFile.TowerReceiveAmmoEvent -= OnTowerReceiveAmmoEvent;
            towerEventSOFile.TowerGetRechargedByTowerEvent -= OnTowerGetRechargedByTowerEvent;
            // Unsubscribe the external energy affect handler
            towerEventSOFile.TowerEnergyExternalAffectEvent -= OnTowerEnergyExternalAffectEvent;
            towerEventSOFile.TowerRemovedEvent -= OnTowerRemovedEvent;

            // Unsubscribe destroyed event handler
            towerEventSOFile.TowerDestroyedEvent -= OnTowerDestroyedEvent;

            // Unsubscribe power toggle handler
            towerEventSOFile.TowerPowerToggleEvent -= OnTowerPowerToggleEvent;

            towerEventSOFile.TowerFireEvent -= OnTowerFireEvent_TowerEnergyConsumption;
            towerEventSOFile.TowerFireEvent -= OnTowerFireEvent;
        }

        // Ensure we clean up the temporary ScriptableObject instance when this
        // object is disabled (covers exiting play mode and similar situations).
        CleanupPSOFInstance();
    }

    /// <summary>
    /// Attempts to assign a missing reference from the configured `esofBundle`.
    /// Uses reflection to find the first field/property in the bundle matching
    /// the requested type `T` and assigns it when found.
    /// </summary>
   
    protected void AssignEsofReferencesFromBundleSimple()
    {
        if (esofBundle == null) return;

        if (playerEventSOFile == null && esofBundle.PlayerEventSOFile != null)
        {
            playerEventSOFile = esofBundle.PlayerEventSOFile;
        }

        if (towerEventSOFile == null && esofBundle.TowerEventSOFile != null)
        {
            towerEventSOFile = esofBundle.TowerEventSOFile;
        }

        if (enemyEventSOFile == null && esofBundle.EnemyEventSOFile != null)
        {
            enemyEventSOFile = esofBundle.EnemyEventSOFile;
        }

        if (itemEventSOFile == null && esofBundle.ItemEventSOFile != null)
        {
            itemEventSOFile = esofBundle.ItemEventSOFile;
        }
    }

    protected virtual void OnDestroy()
    {
        // Also ensure cleanup when the object is destroyed.
        CleanupPSOFInstance();
    }

    /// <summary>
    /// Destroys the runtime-created `psofTowerInstance` if it exists.
    /// Uses `DestroyImmediate` when not in play mode to avoid Editor leaks.
    /// </summary>
    protected virtual void CleanupPSOFInstance()
    {
        if (psofTowerInstance != null)
        {
            if (Application.isPlaying)
            {
                Destroy(psofTowerInstance);
            }
            else
            {
                DestroyImmediate(psofTowerInstance);
            }

            psofTowerInstance = null;
        }
    }

#if UNITY_EDITOR
    // Forward inspector edits (serialized backing fields) into the public
    // properties so their setters run and notify the PSOF instance.
    protected virtual void OnValidate()
    {
        // Energy
        TowerMaxEnergy = towerMaxEnergy;
        TowerCurrentEnergy = towerCurrentEnergy;
        TowerIsDepleted = towerIsDepleted;

        // Health
        TowerMaxHealth = towerMaxHealth;
        TowerCurrentHealth = towerCurrentHealth;
        TowerHealthRepairRate = towerHealthRepairRate;

        // Recharge / Repair
        IsBeingRepaired = isBeingRepaired;
        IsBeingRecharged = isBeingRecharged;

        // Remove
        IsBeingRemoved = isBeingRemoved;
        TowerRemoveProcess = towerRemoveProcess;
        TowerRemoveProcessMax = towerRemoveProcessMax;
        TowerRemoveRate = towerRemoveRate;

        // General
        IsPowerOn = isPowerOn;
        IsAutomatic = isAutomatic;
        IsMovable = isMovable;
        IsHoldbyPlayer = isHoldbyPlayer;
    }
#endif

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("Rigidbody component missing on " + gameObject.name);
        }
        
    // Initialize tower energy at full
    //TowerCurrentEnergy = TowerMaxEnergy;

    // Determine energy decrease-per-fire value from settings or inspector
    ApplyEnergyDecreaseFromSettings();

    // Ensure tower power is on at start
    IsPowerOn = true;

    // Ensure depleted flag is correct at start
    CheckEnergy();
    }

    /// <summary>
    /// Assigns `energyDecreasePerFire` either from `towerSettings` (when
    /// `isUseTowerSettings` is true) or from the inspector-provided
    /// `energyDecreaseInspector` value.
    /// </summary>
    protected void ApplyEnergyDecreaseFromSettings()
    {
        if (isUseTowerSettings && dsofTowerSettings != null)
        {
            TowerCurrentHealth =  dsofTowerSettings.TowerBaseHealth;
            energyDecreasePerFire = dsofTowerSettings.TowerBaseEnergyConsumptionRate;
            holdDetectRange = dsofTowerSettings.HoldDetectRange; 
        }
        else
        {
            energyDecreasePerFire = energyDecreaseInspector;
        }
    }

    // Reflection helper: try a list of candidate property/field names and return the first float found.
    protected float TryGetFloatFromSettings(object settingsObj, string[] candidateNames, float fallback)
    {
        if (settingsObj == null) return fallback;
        var t = settingsObj.GetType();

        foreach (var name in candidateNames)
        {
            // Try property first
            var prop = t.GetProperty(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (prop != null && prop.PropertyType == typeof(float))
            {
                try { return (float)prop.GetValue(settingsObj); } catch { }
            }

            // Try field
            var field = t.GetField(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (field != null && field.FieldType == typeof(float))
            {
                try { return (float)field.GetValue(settingsObj); } catch { }
            }
        }

        return fallback;
    }

    // Update is called once per frame
    protected virtual void Update()
    {
#if UNITY_EDITOR
        // Keep Update tidy: forward to editor-only helper
        //EditorDetectInspectorChanges();
#endif
        HandleTowerRepair();
        HandleTowerRemoval();
    }

#if UNITY_EDITOR
    // Editor-only helper: detect inspector edits made during Play Mode and
    // forward changed serialized values into the public properties so their
    // setters run and notify the PSOF instance.
    protected virtual void EditorDetectInspectorChanges()
    {
        if (!(Application.isPlaying && psofTowerInstance != null)) return;
        //Debug.Log("EditorDetectInspectorChanges running");
        // Energy
        if (towerMaxEnergy != (float)_last_towerMaxEnergy)
        {
            TowerMaxEnergy = towerMaxEnergy;
            _last_towerMaxEnergy = towerMaxEnergy;
        }
        if (towerCurrentEnergy != (float)_last_towerCurrentEnergy)
        {
            TowerCurrentEnergy = towerCurrentEnergy;
            _last_towerCurrentEnergy = towerCurrentEnergy;
        }

        // Health
        if (towerMaxHealth != (float)_last_towerMaxHealth)
        {
            TowerMaxHealth = towerMaxHealth;
            _last_towerMaxHealth = towerMaxHealth;
        }
        if (towerCurrentHealth != (float)_last_towerCurrentHealth)
        {
            TowerCurrentHealth = towerCurrentHealth;
            _last_towerCurrentHealth = towerCurrentHealth;
        }
        if (towerHealthRepairRate != (float)_last_towerHealthRepairRate)
        {
            TowerHealthRepairRate = towerHealthRepairRate;
            _last_towerHealthRepairRate = towerHealthRepairRate;
        }

        // Remove
        if (towerRemoveProcess != (float)_last_towerRemoveProcess)
        {
            TowerRemoveProcess = towerRemoveProcess;
            _last_towerRemoveProcess = towerRemoveProcess;
        }
        if (towerRemoveProcessMax != (float)_last_towerRemoveProcessMax)
        {
            TowerRemoveProcessMax = towerRemoveProcessMax;
            _last_towerRemoveProcessMax = towerRemoveProcessMax;
        }
        if (towerRemoveRate != (float)_last_towerRemoveRate)
        {
            TowerRemoveRate = towerRemoveRate;
            _last_towerRemoveRate = towerRemoveRate;
        }

        // Booleans
        if (isBeingRepaired != _last_isBeingRepaired)
        {
            IsBeingRepaired = isBeingRepaired;
            _last_isBeingRepaired = isBeingRepaired;
        }
        if (isBeingRecharged != _last_isBeingRecharged)
        {
            IsBeingRecharged = isBeingRecharged;
            _last_isBeingRecharged = isBeingRecharged;
        }
        if (isBeingRemoved != _last_isBeingRemoved)
        {
            IsBeingRemoved = isBeingRemoved;
            _last_isBeingRemoved = isBeingRemoved;
        }
        if (isPowerOn != _last_isPowerOn)
        {
            IsPowerOn = isPowerOn;
            _last_isPowerOn = isPowerOn;
        }
        if (isAutomatic != _last_isAutomatic)
        {
            IsAutomatic = isAutomatic;
            _last_isAutomatic = isAutomatic;
        }
        if (isMovable != _last_isMovable)
        {
            IsMovable = isMovable;
            _last_isMovable = isMovable;
        }
        if (isHoldbyPlayer != _last_isHoldbyPlayer)
        {
            IsHoldbyPlayer = isHoldbyPlayer;
            _last_isHoldbyPlayer = isHoldbyPlayer;
        }
    }
#endif
    
    protected virtual void HandleTowerRepair()
    {
        if (IsBeingRepaired && TowerCurrentHealth < TowerMaxHealth)
        {
            // Increase energy at the repair rate
            TowerCurrentHealth += TowerHealthRepairRate * Time.deltaTime;

            // Clamp to prevent exceeding max
            TowerCurrentHealth = Mathf.Min(TowerMaxHealth, TowerCurrentHealth);

            CheckHealth();
        }
    }

    /// <summary>
    /// Handles the tower removal process when `isBeingRemoved` is true.
    /// Increases `towerRemoveProcess` by `Time.deltaTime * towerRemoveRate` and
    /// clamps to `towerRemoveProcessMax`. Invokes `TowerRemovedEvent` when max reached.
    /// </summary>
    protected virtual void HandleTowerRemoval()
    {
        if (IsBeingRemoved)
        {
            if (TowerRemoveProcess < TowerRemoveProcessMax)
            {
                TowerRemoveProcess += Time.deltaTime * TowerRemoveRate;
                TowerRemoveProcess = Mathf.Min(TowerRemoveProcessMax, TowerRemoveProcess);

                if (TowerRemoveProcess >= TowerRemoveProcessMax)
                {
                    // Ensure it stays at max
                    TowerRemoveProcess = TowerRemoveProcessMax;

                    // Invoke the removal event once when reaching the max
                    if (towerEventSOFile != null)
                    {
                        towerEventSOFile.TowerRemovedEvent?.Invoke(this);
                        //Debug.Log($"Tower {gameObject.name} removal process completed.");
                    }
                }
            }
        }
    }

    #region Interactions

    #region Canon Interactions

    #endregion

    #endregion

    #region Event Responses

    protected virtual void OnPlayerParameterReceived(PSOF_Player playerData)
    {
        psofPlayerInstance = playerData;
        // Now you can use psofPlayerInstance.moveSpeed, psofPlayerInstance.smoothSpeed, etc.
    }

    protected virtual void OnTowerParameterSOFileRequest(B_Tower tower)
    {
        if (tower != this) return;
        
        if (psofTowerInstance == null)
        {
            // Create a new instance if it doesn't exist
            psofTowerInstance = ScriptableObject.CreateInstance<PSOF_Tower>();
            psofTowerInstance.AssignFromTower(this);
        }

        if (towerEventSOFile != null && psofTowerInstance != null)
        {
            towerEventSOFile.PSOFResponseSendEvent?.Invoke(psofTowerInstance);
        }
    }

    protected virtual void OnPlayerHoldItemRequest(bool isHolding)
    {
        if (isMovable)
        {
            if (isHolding)
            {
                // Try to find player script
                if (playerReference == null)
                {
                    playerReference = FindFirstObjectByType<B_Player>();
                }

                if (playerReference != null)
                {
                    // Check if player is within reference range
                    float distanceToPlayer = Vector3.Distance(transform.position, playerReference.transform.position);

                    if (distanceToPlayer <= holdDetectRange)
                    {
                        // Player is within range - invoke with true and this tower object
                        playerEventSOFile.PlayerHoldItemResponseCheckEvent?.Invoke(true, this.gameObject);
                        IsHoldbyPlayer = true;
                        // prepare the rigidbody for kinematic/manual control while held
                        if (rb == null) rb = GetComponent<Rigidbody>();
                        if (rb != null)
                        {
                            prevRbKinematic = rb.isKinematic;
                            rb.isKinematic = true;
                        }
                    }
                    else
                    {
                        // Player is not within range - invoke with false and null
                        playerEventSOFile.PlayerHoldItemResponseCheckEvent?.Invoke(false, null);
                        IsHoldbyPlayer = false;
                    }
                }
            }
            else if (!isHolding && IsHoldbyPlayer)
            {
                // Player released the tower
                IsHoldbyPlayer = false;
                // restore previous rigidbody kinematic state
                if (rb == null) rb = GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = prevRbKinematic;
                }
            }
        }
        else 
        {
            playerEventSOFile.PlayerHoldItemResponseCheckEvent?.Invoke(false, null);
        }
    
    }

    protected virtual void OnPlayerHoldItemMovement(Vector3 movementDelta)
    {
        if (IsHoldbyPlayer && rb != null)
        {

            Vector3 newPosition = rb.position + movementDelta;
            // If we made the rigidbody kinematic while held, set position directly to
            // avoid physics forces pushing the player. Otherwise use MovePosition.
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

    protected virtual void OnButtonGetToggled(B_PlayerInteractiveItem itemInteraction, bool toggleState)
    {
        // Check if this event is for our reference button
        if (referenceButton != null && itemInteraction == referenceButton)
        {
            // Toggle the power based on the button toggle state (use property to trigger event)
            IsPowerOn = toggleState;
            //Debug.Log($"Tower {gameObject.name} power is now: {(IsPowerOn ? "ON" : "OFF")}");
        }
    }

    protected virtual void OnTowerFireEvent_TowerEnergyConsumption(B_Tower firingTower)
    {
        // Check if this tower is the one that fired
        if (firingTower == this)
        {
            // Decrease energy when firing (uses runtime-assigned value)
            TowerCurrentEnergy -= energyDecreasePerFire;

            // Clamp to prevent dropping below 0
            TowerCurrentEnergy = Mathf.Max(0f, TowerCurrentEnergy);

            // Update depleted flag and invoke event if needed
            CheckEnergy();
            if (TowerIsDepleted)
            {
                // Invoke tower depleted (previously burn out) event
                if (towerEventSOFile != null)
                {
                    towerEventSOFile.TowerBurnOutEvent?.Invoke(this);
                }
            }
        }
    }

    /// <summary>
    /// Checks whether current energy has dropped to (or below) zero
    /// and updates the serialized flag `towerIsDepleted` accordingly.
    /// </summary>
    protected void CheckEnergy()
    {
        TowerIsDepleted = TowerCurrentEnergy <= 0f;
    }

    protected void CheckHealth()
    {
        if (TowerCurrentHealth <= 0f)
        {
            // Invoke tower-destroyed event so other systems can respond
            if (towerEventSOFile != null)
            {
                towerEventSOFile.TowerDestroyedEvent?.Invoke(this);
            }
        }
    }
    
    protected virtual void OnTowerGetRepairedEvent(B_Tower tower, bool isRepairing)
    {
        if (tower == this)
        {
            if (isRepairing)
            {
                // Check if player is within reference range to start repairing
                if (playerReference == null)
                {
                    playerReference = FindFirstObjectByType<B_Player>();
                }

                if (playerReference != null)
                {
                    float distanceToPlayer = Vector3.Distance(transform.position, playerReference.transform.position);
                    if (distanceToPlayer <= holdDetectRange)
                    {
                        IsBeingRepaired = true;
                    }
                }
            }
            else
            {
                // Stop repairing
                IsBeingRepaired = false;
            }
        }
    }

    /// <summary>
    /// Handler invoked when a player starts/stops removing this tower.
    /// When `isRemoving` is true and the event targets this instance, begin the
    /// removal process by setting `isBeingRemoved = true`. If false, stop removal.
    /// </summary>
    protected virtual void OnTowerGetRemovedByPlayerEvent(B_Tower tower, bool isRemoving)
    {
        if (tower == this)
        {
            if (isRemoving)
            {
                IsBeingRemoved = true;
            }
            else
            {
                IsBeingRemoved = false;
                TowerRemoveProcess = 0f; // Reset removal progress
            }
        }
    }

    protected virtual void OnTowerReceiveAmmoEvent(B_Tower tower, B_Ammo ammo)
    {
        // When this tower receives ammo, apply the ammo's HealthChange as a repair amount
        // (reduce burn out). Ensure we only react to events intended for this tower.
        if (tower == this && ammo != null)
        {
            tower.TowerCurrentHealth += ammo.HealthChange;
            tower.TowerCurrentHealth = Mathf.Min(tower.TowerMaxHealth, tower.TowerCurrentHealth);
            CheckHealth();
            
            // if (ammo.HealthChange > 0f)
            // {
            //     towerEventSOFile?.TowerGetRechargedByTowerEvent?.Invoke(this, ammo.HealthChange);
            // }
            // //Debug.Log   ($"[B_Tower] Tower {gameObject.name} received ammo and restored {ammo.HealthChange} energy.");
            // // Update depleted flag in case ammo restored energy
            // CheckEnergy();
        }
    }

    /// <summary>
    /// Handler for when another tower (or a tower-originated event) repairs this tower.
    /// Increases this tower's energy by the provided amount and clamps to max.
    /// </summary>
    protected virtual void OnTowerGetRechargedByTowerEvent(B_Tower tower, float healthAmount)
    {
        if (tower == this)
        {
            // Log instance identity and values before applying recharge so we can trace mismatches
            //Debug.Log($"[B_Tower] {gameObject.name} (id:{GetInstanceID()}) before recharge: {towerCurrentEnergy}, healthAmount: {healthAmount}");
            if (healthAmount > 0f && TowerCurrentEnergy < TowerMaxEnergy)
            {
                float before = TowerCurrentEnergy;
                TowerCurrentEnergy += healthAmount;
                TowerCurrentEnergy = Mathf.Min(TowerMaxEnergy, TowerCurrentEnergy);
                CheckEnergy();
                //Debug.Log($"[B_Tower] {gameObject.name} (id:{GetInstanceID()}) applied recharge: +{healthAmount} (was {before} now {towerCurrentEnergy}/{towerMaxEnergy})");
            }
            else
            {
                //Debug.Log($"[B_Tower] {gameObject.name} (id:{GetInstanceID()}) recharge skipped (healthAmount:{healthAmount}, current:{towerCurrentEnergy}, max:{towerMaxEnergy})");
            }
        }
    }

    /// <summary>
    /// Handles external energy affects delivered via `TowerEnergyExternalAffectEvent`.
    /// Applies the provided `energyAmount` to this tower's current energy when
    /// the event targets this instance and clamps the result between 0 and max.
    /// </summary>
    protected virtual void OnTowerEnergyExternalAffectEvent(B_Tower tower, float energyAmount)
    {
        if (tower != this) return;

        if (energyAmount == 0f) return;

        TowerCurrentEnergy += energyAmount;
        TowerCurrentEnergy = Mathf.Clamp(TowerCurrentEnergy, 0f, TowerMaxEnergy);
        CheckEnergy();
    }

    /// <summary>
    /// Called when a tower removal has completed. Stops the removal process
    /// and destroys this tower GameObject if the event targets this instance.
    /// </summary>
    protected virtual void OnTowerRemovedEvent(B_Tower tower)
    {
        if (tower == this)
        {
            IsBeingRemoved = false;
            Destroy(this.gameObject);
        }
    }

    /// <summary>
    /// Handler invoked when a towerDestroyedEvent is raised.
    /// If the event targets this instance, destroy the GameObject.
    /// </summary>
    protected virtual void OnTowerDestroyedEvent(B_Tower tower)
    {
        if (tower == this)
        {
            Destroy(this.gameObject);
        }
    }

    /// <summary>
    /// Toggles the tower's power when the event targets this instance.
    /// </summary>
    protected virtual void OnTowerPowerToggleEvent(B_Tower tower)
    {
        if (tower == this)
        {
            IsPowerOn = !IsPowerOn;
        }
    }

    protected virtual void OnTowerFireEvent(B_Tower tower)
    {
        
    }

    #endregion
}
