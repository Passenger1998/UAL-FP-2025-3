using System.Collections.Generic;
using UnityEngine;

public class B_E_Splitter : B_Enemy
{
    [SerializeField] protected TrackType trackType;
    
    #region Attack Parameters
    [SerializeField] protected GameObject ammunitionPrefab;
    [SerializeField] protected float attackDistance = 8f;
    [SerializeField] protected float attackInterval = 2.0f;
    [SerializeField] protected float attackDamage = -20f;  // Negative value for damage
    [SerializeField] protected float ammoLifeTime = 3.0f;
    [SerializeField] protected float fireForce = 3000f;
    protected float lastAttackTime = 0f;
    protected System.Collections.Generic.List<GameObject> ammunitionInstance_List = new System.Collections.Generic.List<GameObject>();
    protected System.Collections.Generic.Dictionary<GameObject, float> ammunitionCreationTimes = new System.Collections.Generic.Dictionary<GameObject, float>();
    #endregion
    [SerializeField] protected List<EnemyCount> enemyCountList;
    [SerializeField] protected float spawnRange = 2f;
    [SerializeField] protected float splitHealthThreshold = 0f; // If >0, enemy will destroy itself when health equals this value

     protected override void OnEnable()
    {
        base.OnEnable();
        if (enemyEventSOFile != null)
        {
            enemyEventSOFile.EnemyAttackEvent += OnEnemyAttackEvent;
        }
        // Add tracker-specific enable logic here
    }
    protected override void OnDisable()
    {
        base.OnDisable();
        // Clean up ammunition when enemy is disabled
        CleanupAmmunition();
        if (enemyEventSOFile != null)
        {
            enemyEventSOFile.EnemyAttackEvent -= OnEnemyAttackEvent;
        }
        // Add tracker-specific disable logic here
    }
    protected override void Start()
    {
        base.Start();
        SetupTrackingTargetAtStart();
        SetupAmmunition();
        // Add tracker-specific start logic here
    }

    protected override void Update()
    {
        base.Update();
        // Only (re)acquire a target when current target is null or out of range
        SetupTrackingTargetAtUpdate();

        // Add tracker-specific update logic here
        CheckAndAttackTarget();
        ManageAmmunitionLifetime();
        ManageAmmunitionRange();
        // Monitor health for split/destruction threshold
        MonitorSplitHealth();
    }

    /// <summary>
    /// Checks Enemy health against the inspector-set split threshold.
    /// When the threshold is greater than zero and the enemy's current
    /// health equals the threshold, the enemy GameObject is destroyed.
    /// </summary>
    protected void MonitorSplitHealth()
    {
        if (splitHealthThreshold <= 0f) return;

        // Compare floats using Approximately to avoid precision issues
        if (EnemyHealth <= splitHealthThreshold)
        {
            enemyEventSOFile?.EnemyDeathEvent?.Invoke(this);
        }
    }

    private void SetupTrackingTargetAtUpdate()
    {
        // Use attackDistance as the search radius by default
        float searchRadius = attackDistance;

        // If we already have a target and it's within range, do nothing.
        if (targetObj != null)
        {
            // If target has been destroyed, targetObj will be null — handled below.
            if (targetObj != null)
            {
                float currentDist = Vector3.Distance(transform.position, targetObj.transform.position);
                if (currentDist <= searchRadius)
                    return; // current target is still valid and in range
            }
        }

        switch (trackType)
        {
            case TrackType.JustPlayer:
                if (player != null)
                {
                    targetObj = player.gameObject;
                }
                else
                {
                    Debug.LogWarning("[B_E_Tracker] Cannot set player as target - player reference is null!");
                    targetObj = null;
                }
                break;

            case TrackType.AnyPlayerTowerNearby:
            {
                float bestDist = Mathf.Infinity;
                GameObject bestTarget = null;

                // Find all players in the scene and check distance
                B_Player[] players = Object.FindObjectsByType<B_Player>(FindObjectsSortMode.None);
                foreach (B_Player p in players)
                {
                    if (p == null) continue;
                    float d = Vector3.Distance(transform.position, p.transform.position);
                    if (d <= searchRadius && d < bestDist)
                    {
                        bestDist = d;
                        bestTarget = p.gameObject;
                    }
                }

                // Find all towers in the scene and check distance
                B_Tower[] towers = Object.FindObjectsByType<B_Tower>(FindObjectsSortMode.None);
                foreach (B_Tower t in towers)
                {
                    if (t == null) continue;
                    float d = Vector3.Distance(transform.position, t.transform.position);
                    if (d <= searchRadius && d < bestDist)
                    {
                        bestDist = d;
                        bestTarget = t.gameObject;
                    }
                }

                if (bestTarget != null)
                {
                    targetObj = bestTarget;
                }
                else
                {
                    // Fallback: if no nearby player/tower found, assign the player (if available)
                    targetObj = (player != null) ? player.gameObject : null;
                }
            }
            break;

            case TrackType.None:
                targetObj = null;
                break;

            default:
                Debug.LogWarning("[B_E_Tracker] Unknown TrackType: " + trackType);
                break;
        }
    }

    private void SetupTrackingTargetAtStart()
    {
        switch (trackType)
        {
            case TrackType.JustPlayer:
                if (player != null)
                {
                    targetObj = player.gameObject;
                }
                else
                {
                    Debug.LogWarning("[B_E_Tracker] Cannot set player as target - player reference is null!");
                }
                break;
                
            case TrackType.AnyPlayerTowerNearby:
 
                break;
                
            case TrackType.None:
                targetObj = null;
                break;
                
            default:
                Debug.LogWarning("[B_E_Tracker] Unknown TrackType: " + trackType);
                break;
        }
    }

    private void SetupAmmunition()
    {
        // Set the owner of ammunition prefab to this enemy and configure damage
        if (ammunitionPrefab != null)
        {
            B_Ammo ammoComponent = ammunitionPrefab.GetComponent<B_Ammo>();
            if (ammoComponent != null)
            {
                ammoComponent.OwnerSetup(this.gameObject);
                ammoComponent.HealthChangeSetup(attackDamage);
            }
        }
    }

    protected void CheckAndAttackTarget()
    {
        if (targetObj != null && ammunitionPrefab != null)
        {
            if (Time.time >= lastAttackTime + attackInterval)
            {
                // Check if player is within attack range
                if (IsTargetWithinAttackRange())
                {
                    enemyEventSOFile?.EnemyAttackEvent?.Invoke(this);
                }
            }
        }
    }

    protected bool IsTargetWithinAttackRange()
    {
        if (targetObj == null) return false;

        float distance = Vector3.Distance(transform.position, targetObj.transform.position);
        return distance <= attackDistance;
    }

    protected void OnEnemyAttackEvent(B_Enemy enemy)
    {
        if (enemy != this) return;
        
        if (targetObj != null && ammunitionPrefab != null)
        {
            
            lastAttackTime = Time.time;
            // Calculate direction to player
            Vector3 directionToPlayer = (targetObj.transform.position - transform.position).normalized;
            
            // Instantiate ammunition at enemy position
            GameObject ammunitionInstance = Instantiate(ammunitionPrefab, transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(directionToPlayer));
            
            // Set up ammunition with damage
            B_Ammo ammoComponent = ammunitionInstance.GetComponent<B_Ammo>();
            if (ammoComponent != null)
            {
                ammoComponent.OwnerSetup(this.gameObject);
                ammoComponent.HealthChangeSetup(attackDamage);
            }
            
            // Add to ammunition list and record creation time
            ammunitionInstance_List.Add(ammunitionInstance);
            ammunitionCreationTimes[ammunitionInstance] = Time.time;
            
            // Get rigidbody component and add force towards player
            Rigidbody ammoRb = ammunitionInstance.GetComponent<Rigidbody>();
            if (ammoRb != null)
            {
                ammoRb.AddForce(directionToPlayer * fireForce);
            }
            
            //Debug.Log($"[B_E_Tracker] {gameObject.name} fired at player!");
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

            // Calculate distance from enemy to ammunition
            float distance = Vector3.Distance(transform.position, ammo.transform.position);
            
            // If ammunition has exceeded attack range (with some buffer)
            if (distance > attackDistance * 2f) // Use 2x attack distance as max range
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

    protected void CleanupAmmunition()
    {
        // Destroy all remaining ammunition when enemy is disabled/destroyed
        foreach (GameObject ammo in ammunitionInstance_List)
        {
            if (ammo != null)
            {
                Destroy(ammo);
            }
        }
        ammunitionInstance_List.Clear();
        ammunitionCreationTimes.Clear();
    }
	protected override void OnDestroy()
	{
		base.OnDestroy();

        if (enemyEventSOFile != null)
        {
            List<GameObject> spawned = SpawnAroundFromEnemyCount();
            enemyEventSOFile.EnemySplitEvent?.Invoke(this, spawned);
        }
		
	}

	/// <summary>
	/// Instantiates GameObjects from a list of <see cref="EnemyCount"/> around this object's position.
	/// The spawned objects will have the same Y position as this object and will be placed at a random
	/// X/Z offset within the provided <paramref name="range"/>.
	/// </summary>
	/// <param name="enemyCountList">List of EnemyCount (prefab + count) to spawn.</param>
	/// <param name="range">Maximum distance from this object's X/Z position to spawn (uniform circle).</param>
	/// <returns>List of spawned GameObjects (may be empty).</returns>
	public List<GameObject> SpawnAroundFromEnemyCount()
	{
		List<GameObject> spawned = new List<GameObject>();
		if (enemyCountList == null || spawnRange <= 0f) return spawned;

		float y = transform.position.y;

		foreach (EnemyCount ec in enemyCountList)
		{
			if (ec.enemyPrefab == null || ec.count <= 0) continue;

			for (int i = 0; i < ec.count; i++)
			{
				Vector2 offset = Random.insideUnitCircle * spawnRange;
				Vector3 spawnPos = new Vector3(transform.position.x + offset.x, y, transform.position.z + offset.y);

				GameObject instance = Instantiate(ec.enemyPrefab, spawnPos, ec.enemyPrefab.transform.rotation);
				instance.SetActive(true);
				spawned.Add(instance);
			}
		}

		return spawned;
	}

}
