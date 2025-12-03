using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using Sirenix.OdinInspector;

public class B_Enemy : MonoBehaviour
{
    [FoldoutGroup("ESOF Settings", expanded: true)]
    [SerializeField] protected DSOF_ESOFBundle esofBundle;
    [FoldoutGroup("ESOF Settings", expanded: true)]
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Effect effectEventSOFile;
    [FoldoutGroup("ESOF Settings", expanded: true)]
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Player playerEventSOFile;
    [FoldoutGroup("ESOF Settings", expanded: true)]
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Tower towerEventSOFile;
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [FoldoutGroup("ESOF Settings", expanded: true)]
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Enemy enemyEventSOFile;
    protected bool HideEsofFieldsInInspector => esofBundle != null;
    [SerializeField] protected PSOF_Enemy psofEnemyInstance;
    public PSOF_Enemy PsofEnemyInstance => psofEnemyInstance;
    [SerializeField] protected float moveSpeed = 3f;

    [SerializeField] protected float enemyHealth = 100f;
    public float EnemyHealth
    {
        get => enemyHealth;
        set
        {
            if (enemyHealth != value)
            {
                enemyHealth = value;
                psofEnemyInstance?.OnEnemyCurrentHealthChanged(value);
            }
        }   
    }
    [SerializeField] protected float enemyMaxHealth = 100f;
    public float EnemyMaxHealth
    {
        get => enemyMaxHealth;
        set
        {
            if (enemyMaxHealth != value)
            {
                enemyMaxHealth = value;
                psofEnemyInstance?.OnEnemyMaxHealthChanged(value);
            }
        }   
    }
    [SerializeField] protected float enemyDamage = 10f;
    public float EnemyDamage
    {
        get => enemyDamage;
        set
        {
            if (enemyDamage != value)
            {
                enemyDamage = value;
                psofEnemyInstance?.OnEnemyDamageChanged(value);
            }
        }   
    }

    [SerializeField] protected float waxDropAmount = 1f;
    public float WaxDropAmount
    {
        get => waxDropAmount;
        set
        {
            if (waxDropAmount != value)
            {
                waxDropAmount = value;
                psofEnemyInstance?.OnWaxDropAmountChanged(value);
            }
        }   
    }

    [SerializeField] protected GameObject waxObjectPrefab;
    
    // Indicates whether this enemy is currently slowed by an effect
    [SerializeField] protected bool isSlowed = false;
    [SerializeField] protected float slowRatio = 1f;
    // Stores the enemy's original movement speed so it can be restored
    [SerializeField] 
    protected float originalSpeed = 0f;
    // Duration (seconds) for which a slow effect should persist by default
    [SerializeField] protected float slowEffectDuration = 3f;
    // Internal reference to running coroutine so we can restart/stop it
    protected Coroutine slowEffectCoroutine = null;

    // Public read-only accessors used by PSOF_Enemy.AssignFromEnemy
    
    
    
    
    [SerializeField] protected GameObject targetObj;
    protected B_Player player;
    protected NavMeshAgent navAgent;

    protected virtual void OnEnable()
    {
        // If any ESOF SO references are missing, try to assign them from the bundle
        if (esofBundle != null)
        {
            if (effectEventSOFile == null) effectEventSOFile = esofBundle.EffectEventSOFile;
            if (playerEventSOFile == null) playerEventSOFile = esofBundle.PlayerEventSOFile;
            if (towerEventSOFile == null) towerEventSOFile = esofBundle.TowerEventSOFile;
            if (enemyEventSOFile == null) enemyEventSOFile = esofBundle.EnemyEventSOFile;
        }
        if (psofEnemyInstance == null)
        {
            psofEnemyInstance = ScriptableObject.CreateInstance<PSOF_Enemy>();
            psofEnemyInstance.AssignFromEnemy(this);
        }

        // Subscribe to enemy events
        if (enemyEventSOFile != null)
        {
            enemyEventSOFile.EnemyPSOFRequestEvent += OnEnemyParameterSOFileRequest;
            enemyEventSOFile.EnemyReceiveAmmoEvent += OnEnemyReceiveAmmo;
            enemyEventSOFile.EnemyDeathEvent += OnEnemyDeathEvent;
        }
        // Subscribe to general effect events (e.g., slow)
        if (effectEventSOFile != null)
        {
            effectEventSOFile.SlowDownEffectEvent += OnSlowDownEffect;
        }
        
        // Find and assign the player reference
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.GetComponent<B_Player>();
            if (player == null)
            {
                Debug.LogWarning("[B_Enemy] Player object found but B_Player component is missing!");
            }
        }
        else
        {
            // Alternative method: Find by component type if tag is not set
            player = FindFirstObjectByType<B_Player>();
            if (player == null)
            {
                Debug.LogWarning("[B_Enemy] No B_Player component found in the scene!");
            }
        }
    }

    protected virtual void OnDisable()
    {
        // Unsubscribe from enemy events
        if (enemyEventSOFile != null)
        {
            enemyEventSOFile.EnemyReceiveAmmoEvent -= OnEnemyReceiveAmmo;
            enemyEventSOFile.EnemyDeathEvent -= OnEnemyDeathEvent;
            enemyEventSOFile.EnemyPSOFRequestEvent -= OnEnemyParameterSOFileRequest;
        }
        if (effectEventSOFile != null)
        {
            effectEventSOFile.SlowDownEffectEvent -= OnSlowDownEffect;
        }
        
        // Add enemy-specific disable logic here
        CleanupPSOFInstance();
    }

    protected virtual void Start()
    {
        // Get the NavMeshAgent component from this GameObject
        navAgent = GetComponent<NavMeshAgent>();
        if (navAgent != null)
        {
            // Set the NavMeshAgent speed to match our moveSpeed
            navAgent.speed = moveSpeed;
            // Record the original speed for later restore
            originalSpeed = navAgent.speed;
        }
        // Ensure PSOF reflects initial values in case Start runs after OnEnable
        if (psofEnemyInstance != null)
        {
            psofEnemyInstance.OnEnemyMaxHealthChanged(enemyMaxHealth);
            psofEnemyInstance.OnEnemyCurrentHealthChanged(enemyHealth);
            psofEnemyInstance.OnEnemyDamageChanged(enemyDamage);
            psofEnemyInstance.OnWaxDropAmountChanged(waxDropAmount);
        }
    }
    
    protected virtual void Update()
    {
        // Apply slow-state speed adjustments each frame
        HandleSlowState();

        // Face the target on the Y axis (if present)
        FaceTargetYAxis();

        // Continuously move toward target
        MoveToTargetPosition();
    }
    


    protected void MoveToTargetPosition()
    {
        if (targetObj != null && navAgent != null)
        {
            Vector3 targetPosition = targetObj.transform.position;
            
            // Use NavMeshAgent to set destination
            if (navAgent.isActiveAndEnabled && navAgent.isOnNavMesh)
            {
                navAgent.SetDestination(targetPosition);
            }
        }
        else
        {
            if (targetObj == null)
            {
                Debug.LogWarning("[B_Enemy] Cannot move - targetObj is null on " + gameObject.name);
            }
            if (navAgent == null)
            {
                Debug.LogWarning("[B_Enemy] Cannot move - NavMeshAgent is null on " + gameObject.name);
            }
        }
    }

    /// <summary>
    /// Rotates this GameObject so its local Y rotation faces the horizontal
    /// direction toward `targetObj`. Ignores vertical difference so the
    /// object only turns around the Y axis.
    /// </summary>
    protected virtual void FaceTargetYAxis()
    {
        if (targetObj == null) return;

        Vector3 dir = targetObj.transform.position - transform.position;
        // Ignore vertical difference so we only rotate around Y
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.0001f) return;

        Quaternion lookRot = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Euler(0f, lookRot.eulerAngles.y, 0f);
    }
    
    #region Event Response Methods
    
    protected virtual void OnEnemyReceiveAmmo(B_Enemy enemy, B_Ammo ammo)
    {
        // Check if this event is for this specific enemy instance
        if (enemy == this && ammo != null)
        {
            // Apply damage to enemy health
            float healthchange = ammo.HealthChange;
            enemyHealth += healthchange;
            
            // Clamp health between 0 and maximum health
            enemyHealth = Mathf.Clamp(enemyHealth, 0, enemyMaxHealth);
            
            //Debug.Log($"[B_Enemy] {gameObject.name} received {ammoDamage} damage. Health: {enemyHealth}/{enemyMaxHealth}");
            
            // Check if enemy is defeated
            if (enemyHealth <= 0)
            {
                enemyEventSOFile?.EnemyDeathEvent?.Invoke(this);
            }

            // Sync PSOF
            psofEnemyInstance?.OnEnemyCurrentHealthChanged(enemyHealth);
        }
    }
    

    
    protected virtual void OnEnemyDeathEvent(B_Enemy enemy)
    {
        // Check if this event is for this specific enemy instance
        if (enemy == this)
        {
            //Debug.Log($"[B_Enemy] {gameObject.name} has been defeated!");
            
            // Drop wax at enemy position
            DropWax();
            
            // Add defeat logic here (animations, effects, etc.)
            // For now, just destroy the enemy
            // Update PSOF to reflect death (health 0) then destroy
            psofEnemyInstance?.OnEnemyCurrentHealthChanged(0f);
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Responds to requests for this enemy's PSOF instance.
    /// Ensures a runtime `PSOF_Enemy` exists and invokes the response event.
    /// </summary>
    protected virtual void OnEnemyParameterSOFileRequest(B_Enemy enemy)
    {
        if (enemy != this) return;

        if (enemyEventSOFile != null && psofEnemyInstance != null)
        {
            enemyEventSOFile.EnemyPSOFResponseSendEvent?.Invoke(psofEnemyInstance);
        }
    }

    /// <summary>
    /// Responds to slowdown effect events routed through the effect event SO file.
    /// Sets `isSlowed` true, starts/reset a timer, and clears `isSlowed` after duration.
    /// </summary>
    protected virtual void OnSlowDownEffect(GameObject target, float slowAmount)
    {
        Debug.Log   ("[B_Enemy] OnSlowDownEffect invoked on " + gameObject.name);
        // Ensure the event targets this specific enemy GameObject
        if (target != this.gameObject) return;

        // Mark as slowed
        isSlowed = true;

        // Assign the slow ratio from the event payload
        slowRatio = slowAmount;

        // Restart timer if already running
        if (slowEffectCoroutine != null)
        {
            StopCoroutine(slowEffectCoroutine);
            slowEffectCoroutine = null;
        }

        // Start coroutine to clear the slow flag after the configured duration
        slowEffectCoroutine = StartCoroutine(SlowEffectTimer(slowEffectDuration));
    }

    protected virtual IEnumerator SlowEffectTimer(float duration)
    {
        yield return new WaitForSeconds(duration);
        isSlowed = false;
        slowEffectCoroutine = null;
    }

    /// <summary>
    /// Applies or restores NavMeshAgent speed based on current slow state.
    /// Called from Update each frame so the agent's active speed is always correct.
    /// </summary>
    protected virtual void HandleSlowState()
    {
        if (navAgent == null) return;

        if (isSlowed)
        {
            float targetSpeed = originalSpeed * slowRatio;
            if (!Mathf.Approximately(navAgent.speed, targetSpeed))
            {
                navAgent.speed = targetSpeed;
                moveSpeed = targetSpeed;
            }
        }
        else
        {
            if (!Mathf.Approximately(navAgent.speed, originalSpeed))
            {
                navAgent.speed = originalSpeed;
                moveSpeed = originalSpeed;
            }
        }
    }
    
    protected virtual void DropWax()
    {
        if (waxObjectPrefab != null && waxDropAmount > 0)
        {
            // Get the current position of the enemy
            Vector3 dropPosition = transform.position;
            
            // Create multiple wax objects based on the drop amount
            for (int i = 0; i < Mathf.FloorToInt(waxDropAmount); i++)
            {
                // Add slight random offset to prevent stacking
                Vector3 randomOffset = new Vector3(
                    Random.Range(-0.5f, 0.5f),
                    (dropPosition.y - 2f),
                    Random.Range(-0.5f, 0.5f)
                );
                
                Vector3 finalPosition = dropPosition + randomOffset;
                Instantiate(waxObjectPrefab, finalPosition, Quaternion.identity);
            }
            
            // Handle fractional amounts (chance-based drop)
            float fractionalPart = waxDropAmount - Mathf.FloorToInt(waxDropAmount);
            if (fractionalPart > 0 && Random.Range(0f, 1f) < fractionalPart)
            {
                Vector3 randomOffset = new Vector3(
                    Random.Range(-0.5f, 0.5f),
                    dropPosition.y,
                    Random.Range(-0.5f, 0.5f)
                );
                
                Vector3 finalPosition = dropPosition + randomOffset;
                Instantiate(waxObjectPrefab, finalPosition, Quaternion.identity);
            }
        }
    }

    /// <summary>
    /// Destroys the runtime-created `psofEnemyInstance` if it exists.
    /// Uses `DestroyImmediate` when not in play mode to avoid Editor leaks.
    /// </summary>
    protected virtual void CleanupPSOFInstance()
    {
        if (psofEnemyInstance != null)
        {
            if (Application.isPlaying)
            {
                Destroy(psofEnemyInstance);
            }
            else
            {
                DestroyImmediate(psofEnemyInstance);
            }

            psofEnemyInstance = null;
        }
    }

    protected virtual void OnDestroy()
    {
        CleanupPSOFInstance();
    }

    
    #endregion
}
