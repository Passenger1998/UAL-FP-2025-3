using UnityEngine;
using Sirenix.OdinInspector;

public class B_T_AutoCannon : B_Tower
{
    #region Canon Tower Parameters
    [SerializeField, ShowIf("towerType", TowerType.Direction)] protected GameObject canonObj;
    [SerializeField, ShowIf("towerType", TowerType.Direction)] protected float fireInterval = 1.0f;
    [SerializeField, ShowIf("towerType", TowerType.Direction)] protected float ammoLifeTime = 5.0f;
    [SerializeField, ShowIf("towerType", TowerType.Direction)] protected float fireForce = 5000f;
    [SerializeField, ShowIf("towerType", TowerType.Direction)] protected float shootRange = 10f;
    [SerializeField, ShowIf("towerType", TowerType.Direction)] protected Transform ammoSpawnTransform; // optional reference transform to spawn ammo from
    protected float lastFireTime = 0f;
    protected System.Collections.Generic.Dictionary<GameObject, float> ammunitionCreationTimes = new System.Collections.Generic.Dictionary<GameObject, float>();
    #endregion

    protected override void OnEnable()
    {
        base.OnEnable();
        

    }

    protected override void OnDisable()
    {
        base.OnDisable();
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

        base.Update();
        // Add AutoCanon specific Update logic here
        RotateCanonTowardsClosestEnemy();

        CheckAndFireCanon();
        ManageAmmunitionLifetime();
        ManageAmmunitionRange();
    }

    protected void CheckAndFireCanon()
    {
        if (isPowerOn && isAutomatic && !towerIsDepleted)
        {
            if (Time.time >= lastFireTime + fireInterval)
            {
                // Check if there are enemies within shoot range before firing
                if (IsEnemyWithinRange())
                {
                    towerEventSOFile?.TowerFireEvent?.Invoke(this);
                    //Debug.Log("[B_T_AutoCanon] AutoCanon fired!");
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

    protected void RotateCanonTowardsClosestEnemy()
    {
        if (canonObj == null) return;

        // Find all objects with B_Enemy script
        B_Enemy[] enemies = FindObjectsByType<B_Enemy>(FindObjectsSortMode.None);
        
        if (enemies.Length == 0) return;
        
        
        
        B_Enemy closestEnemy = null;
        float closestDistance = Mathf.Infinity;

        // Find the closest enemy
        foreach (B_Enemy enemy in enemies)
        {
            if (enemy != null && enemy.gameObject != null)
            {
                float distance = Vector3.Distance(canonObj.transform.position, enemy.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestEnemy = enemy;
                }
            }
        }

        // Rotate canon to look at the closest enemy
        if (closestEnemy != null)
        {
            Vector3 direction = (closestEnemy.transform.position - canonObj.transform.position).normalized;
            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                canonObj.transform.rotation = lookRotation;
            }
        }
    }

    protected bool IsEnemyWithinRange()
    {
        // Find all objects with B_Enemy script
        B_Enemy[] enemies = FindObjectsByType<B_Enemy>(FindObjectsSortMode.None);
        
        if (enemies.Length == 0) return false;

        // Check if any enemy is within shoot range
        foreach (B_Enemy enemy in enemies)
        {
            if (enemy != null && enemy.gameObject != null)
            {
                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                if (distance <= shootRange)
                {
                    return true;
                }
            }
        }

        return false;
    }

    protected override void OnTowerFireEvent(B_Tower tower)
    {
        if (tower == this && ammunitionPrefab != null && canonObj != null)
        {
            // Instantiate ammunition at spawn transform (fallback to canonObj if not set)
            Transform spawn = (ammoSpawnTransform != null) ? ammoSpawnTransform : canonObj.transform;
            if (spawn == null) spawn = this.transform;
            GameObject ammunitionInstance = Instantiate(ammunitionPrefab, spawn.position, spawn.rotation);
            
            // Add to ammunition list and record creation time
            ammunitionInstance_List.Add(ammunitionInstance);
            ammunitionCreationTimes[ammunitionInstance] = Time.time;
            
            // Get rigidbody component and add force
            Rigidbody ammoRb = ammunitionInstance.GetComponent<Rigidbody>();
            if (ammoRb != null)
            {
                Vector3 forceDirection = spawn.forward;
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
