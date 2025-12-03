using UnityEngine;
using Sirenix.OdinInspector;

public class B_T_ManualCannon : B_Tower
{
    #region Canon Tower Parameters
    [SerializeField, ShowIf("towerType", TowerType.Direction)] protected GameObject canonObj;
    [SerializeField, ShowIf("towerType", TowerType.Direction)] protected float fireInterval = 1.0f;
    [SerializeField, ShowIf("towerType", TowerType.Direction)] protected float ammoLifeTime = 5.0f;
    [SerializeField, ShowIf("towerType", TowerType.Direction)] protected float fireForce = 5000f;
    [SerializeField, ShowIf("towerType", TowerType.Direction)] protected float shootRange = 10f;
    [SerializeField, ShowIf("towerType", TowerType.Direction)] [Tooltip("Maximum thickness (radius) of the detection volume at the end of the shoot range.")]
    protected float aimThickness = 1.0f;
    [SerializeField, ShowIf("towerType", TowerType.Direction)] [Tooltip("Number of sampling steps from cannon to max range (higher = smoother cone approximation).")]
    protected int aimSteps = 5;
    protected float lastFireTime = 0f;
    protected System.Collections.Generic.Dictionary<GameObject, float> ammunitionCreationTimes = new System.Collections.Generic.Dictionary<GameObject, float>();
    // Tracks whether the player is currently inside this tower's trigger collider
    [SerializeField] private bool isPlayerInTrigger = false;
    #endregion
    
    protected override void OnEnable()
    {
        base.OnEnable();
        
    }

    protected override void OnDisable()
    {
        base.OnDisable();
    }

    // Unity trigger callbacks to detect when a player enters/exits the tower's trigger box.
    // These set the private flag `isPlayerInTrigger` accordingly.
    private void OnTriggerEnter(Collider other)
    {
        if (other == null) return;

        // Check the collider (or its parents) for a B_Player component
        B_Player player = other.GetComponentInParent<B_Player>();
        if (player != null)
        {
            isPlayerInTrigger = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other == null) return;

        B_Player player = other.GetComponentInParent<B_Player>();
        if (player != null)
        {
            isPlayerInTrigger = false;
        }
    }

    protected override void Start()
    {

        base.Start();
        // Add AutoCanon specific Start logic here
        
        // Set the owner of ammunition prefab to this tower
        if (ammunitionPrefab != null)
        {
            B_Ammo ammoComponent = ammunitionPrefab.GetComponent<B_Ammo>();
            if (ammoComponent != null)
            {
                ammoComponent.OwnerSetup(this.gameObject);
            }
        }
    }

    protected override void Update()
    {
        // Run base tower update logic first
        base.Update();

        // Then handle manual cannon rotation toward player
        RotateCanonToPlayer();
        CheckAndFireCanon();
        ManageAmmunitionLifetime();
        ManageAmmunitionRange();
    }

    /// <summary>
    /// Rotate the canonObj so its back faces the first found B_Player, constrained to Y axis only.
    /// </summary>
    protected void RotateCanonToPlayer()
    {
        if (canonObj == null) return;

        var player = UnityEngine.Object.FindFirstObjectByType<B_Player>();
        if (player == null) return;

        Vector3 fromPos = canonObj.transform.position;
        Vector3 toPos = player.transform.position;
        Vector3 dir = toPos - fromPos;
        dir.y = 0f;

        if (dir.sqrMagnitude <= 1e-6f) return;

        // Make the cannon's back face the player (forward points away)
        Quaternion target = Quaternion.LookRotation(-dir.normalized, Vector3.up);
        canonObj.transform.rotation = target;
    }

    protected void CheckAndFireCanon()
    {
        // When power is on the tower should start shooting (if not depleted).
        // This condition ignores `isAutomatic` and `isPlayerInTrigger` so
        // the tower will fire as long as it has power and isn't depleted.
        if (isPowerOn && !towerIsDepleted)
        {
            if (Time.time >= lastFireTime + fireInterval)
            {
                // Check if there are enemies within shoot range before firing
                if (IsEnemyAimedInRange())
                {
                    towerEventSOFile?.TowerFireEvent?.Invoke(this);
                    lastFireTime = Time.time;
                }
            }
        }
    }

    protected void ManageAmmunitionLifetime()
    {
        // Create a list to store ammunition that needs to be removed
        System.Collections.Generic.List<GameObject> ammunitionToRemove = new System.Collections.Generic.List<GameObject>();

        // Check each ammunition in the list
        for (int i = ammunitionInstance_List.Count - 1; i >= 0; i--)
        {
            GameObject ammo = ammunitionInstance_List[i];
            
            // Check if ammunition still exists (might have been destroyed by other means)
            if (ammo == null)
            {
                ammunitionInstance_List.RemoveAt(i);
                continue;
            }

            // Check if we have creation time recorded for this ammunition
            if (ammunitionCreationTimes.ContainsKey(ammo))
            {
                float elapsedTime = Time.time - ammunitionCreationTimes[ammo];
                
                // If ammunition has exceeded its lifetime
                if (elapsedTime >= ammoLifeTime)
                {
                    ammunitionToRemove.Add(ammo);
                }
            }
        }

        // Remove expired ammunition
        foreach (GameObject ammo in ammunitionToRemove)
        {
            if (ammo != null)
            {
                ammunitionInstance_List.Remove(ammo);
                ammunitionCreationTimes.Remove(ammo);
                Destroy(ammo);
            }
        }
    }

    protected void ManageAmmunitionRange()
    {
        // Create a list to store ammunition that needs to be removed due to range
        System.Collections.Generic.List<GameObject> ammunitionToRemove = new System.Collections.Generic.List<GameObject>();

        // Check each ammunition in the list
        for (int i = ammunitionInstance_List.Count - 1; i >= 0; i--)
        {
            GameObject ammo = ammunitionInstance_List[i];
            
            // Check if ammunition still exists
            if (ammo == null)
            {
                ammunitionInstance_List.RemoveAt(i);
                continue;
            }

            // Calculate distance from tower to ammunition
            float distance = Vector3.Distance(transform.position, ammo.transform.position);
            
            // If ammunition has exceeded shoot range
            if (distance > shootRange)
            {
                ammunitionToRemove.Add(ammo);
            }
        }

        // Remove out-of-range ammunition
        foreach (GameObject ammo in ammunitionToRemove)
        {
            if (ammo != null)
            {
                ammunitionInstance_List.Remove(ammo);
                ammunitionCreationTimes.Remove(ammo);
                Destroy(ammo);
            }
        }
    }

    protected bool IsEnemyAimedInRange()
    {
        // Use a volumetric, cone-like sampling approach instead of a single thin ray.
        // We approximate a cone by sampling a series of spheres along the forward ray.
        if (canonObj == null) return false;

        Vector3 origin = canonObj.transform.position;
        Vector3 direction = canonObj.transform.forward.normalized;

        // Clamp steps to at least 1 to avoid division by zero
        int steps = Mathf.Max(1, aimSteps);

        for (int i = 1; i <= steps; i++)
        {
            float t = (float)i / steps; // 0..1 along the range
            float sampleDist = shootRange * t;

            // Radius grows linearly from 0 at the origin to aimThickness at the max range
            float radius = aimThickness * t;

            Vector3 sampleCenter = origin + direction * sampleDist;

            // Overlap sphere to find any colliders in this sample volume
            Collider[] hits = Physics.OverlapSphere(sampleCenter, radius);
            if (hits != null && hits.Length > 0)
            {
                for (int h = 0; h < hits.Length; h++)
                {
                    Collider col = hits[h];
                    if (col == null) continue;

                    B_Enemy enemy = col.GetComponentInParent<B_Enemy>();
                    if (enemy != null)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    protected override void OnTowerFireEvent(B_Tower tower)
    {
        if (tower == this && ammunitionPrefab != null && canonObj != null)
        {
            // Instantiate ammunition at canon position
            GameObject ammunitionInstance = Instantiate(ammunitionPrefab, canonObj.transform.position, canonObj.transform.rotation);
            
            // Add to ammunition list and record creation time
            ammunitionInstance_List.Add(ammunitionInstance);
            ammunitionCreationTimes[ammunitionInstance] = Time.time;
            
            // Get rigidbody component and add force
            Rigidbody ammoRb = ammunitionInstance.GetComponent<Rigidbody>();
            if (ammoRb != null)
            {
                Vector3 forceDirection = canonObj.transform.forward;
                ammoRb.AddForce(forceDirection * fireForce);
            }
            
            //Debug.Log($"[B_T_AutoCanon] Ammunition fired from {gameObject.name}");
        }
    }

    protected override void OnPlayerParameterReceived(PSOF_Player playerData)
    {
        base.OnPlayerParameterReceived(playerData);
        // Add AutoCanon specific player parameter handling here
    }

    protected override void OnPlayerHoldItemRequest(bool isHolding)
    {
        base.OnPlayerHoldItemRequest(isHolding);
        // Add AutoCanon specific hold item request handling here
    }

    protected override void OnPlayerHoldItemMovement(Vector3 movementDelta)
    {
        base.OnPlayerHoldItemMovement(movementDelta);
        // Add AutoCanon specific movement handling here
    }
}
