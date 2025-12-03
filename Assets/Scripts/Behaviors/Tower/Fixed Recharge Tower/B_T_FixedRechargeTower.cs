using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

public class B_T_FixedRechargeTower : B_Tower
{
    #region Zone Tower Parameters
    [Header("Fixed Recharge Tower Parameters")]
    [SerializeField] protected float zoneRange = 5f;
    public float ZoneRange { get { return zoneRange; } }
    #endregion
    
    // Runtime list visible in inspector showing towers currently in the zone.
    // Use SerializeField + Sirenix ReadOnly to show but prevent editing in inspector.
    [SerializeField, ReadOnly] protected List<B_Tower> towersInZone = new List<B_Tower>();
    
    // Shooting configuration for zone towers
    [Header("Zone Tower Firing")]
    [SerializeField] protected float shootInterval = 2f;
    [SerializeField] protected float ammoSpeed = 10f;
    // internal timer used to track firing intervals
    protected float shootTimer = 0f;
    // Temporary target used when invoking the TowerFireEvent so the event
    // response knows which tower to aim at.
    protected B_Tower targetToShoot = null;
    
    /// <summary>
    /// Returns a list of B_Tower instances inside a box of size (zoneRange * 2) on X and Z centered on this tower.
    /// Uses Physics.OverlapBox under the hood (no permanent collider spawned).
    /// </summary>
    /// <param name="includeSelf">If true, include this tower in the returned list.</param>
    /// <param name="layerMask">Layer mask to filter the overlap. Default = all layers.</param>
    public List<B_Tower> GetTowersInZone(bool includeSelf = false, int layerMask = Physics.DefaultRaycastLayers)
    {
        List<B_Tower> towers = new List<B_Tower>();

        // Center the box slightly above ground to capture tower colliders that may be on the root or children.
        Vector3 center = transform.position + Vector3.up * 0.5f;

        // Half extents for OverlapBox (zoneRange in X/Z, small height)
        Vector3 halfExtents = new Vector3(zoneRange, 2f, zoneRange);

        Collider[] hits = Physics.OverlapBox(center, halfExtents, Quaternion.identity, layerMask);

        foreach (var col in hits)
        {
            if (col == null) continue;

            // Try to find a B_Tower component on the hit collider or its parents
            B_Tower found = col.GetComponentInParent<B_Tower>();
            if (found != null)
            {
                if (!includeSelf && found == this) continue;
                if (!towers.Contains(found)) towers.Add(found);
            }
        }

        return towers;
    }

    /// <summary>
    /// Refreshes the serialized `towersInZone` list in-place so the Inspector reflects current results during Play mode.
    /// </summary>
    /// <param name="includeSelf">Include this tower in the results.</param>
    /// <param name="layerMask">Physics layer mask to filter colliders.</param>
    public void RefreshTowersInZone(bool includeSelf = false, int layerMask = Physics.DefaultRaycastLayers)
    {
        var found = GetTowersInZone(includeSelf, layerMask);

        // Update the existing list instance so the Inspector reliably updates.
        towersInZone.Clear();
        if (found != null && found.Count > 0)
        {
            towersInZone.AddRange(found);
            // Ensure the current tower is not included in the runtime list shown in
            // the Inspector. Overlap queries can sometimes return the tower's own
            // colliders; remove self explicitly to avoid self-targeting.
            towersInZone.RemoveAll(t => t == this);
        }
    }

    /// <summary>
    /// Check the towers within the zone and invoke the TowerFireEvent for each
    /// target. The actual ammo instantiation and physics are handled in the
    /// event response (`OnTowerFireEvent`) which will read `targetToShoot`.
    /// </summary>
    protected void CheckAndFireCanon()
    {
        // Only fire when powered, automatic mode, and not depleted
        if (!isPowerOn || !isAutomatic || towerIsDepleted) return;

        // Refresh the zone targets
        RefreshTowersInZone(false, Physics.DefaultRaycastLayers);

        if (towersInZone == null || towersInZone.Count == 0) return;

        // For each target, set the temporary target and invoke the fire event.
        // The event handler will perform the actual ammo spawn and physics.
        foreach (B_Tower tower in towersInZone)
        {
            if (tower == null) continue;

            if (tower.TowerCurrentEnergy < tower.TowerMaxEnergy && tower != this)
            {
                targetToShoot = tower;
                
                towerEventSOFile?.TowerFireEvent?.Invoke(this);
            }
            
        }
    }

    /// <summary>
    /// Event response that actually creates and propels the ammo towards the
    /// current `targetToShoot`. This method is called via the TowerFireEvent
    /// subscription in the base class (B_Tower.OnEnable).
    /// </summary>
    /// <param name="tower">The tower that fired (should be this).</param>
    protected override void OnTowerFireEvent(B_Tower tower)
    {
        
        // Only respond to our own fire event and when we have a target
        if (tower != this || targetToShoot == null) return;
        if (ammunitionPrefab == null)
        {
            Debug.LogWarning($"[{nameof(B_T_FixedRechargeTower)}] ammunitionPrefab is not set on {gameObject.name}");
            return;
        }

        // Spawn ammo slightly above tower position
        Vector3 spawnPos = transform.position + Vector3.up * 0.5f;
        GameObject ammoObj = Instantiate(ammunitionPrefab, spawnPos, Quaternion.identity);

        // If ammo has component B_Ammo set owner
        B_Ammo ammoComp = ammoObj.GetComponent<B_Ammo>();
        if (ammoComp != null)
        {
            ammoComp.OwnerSetup(this.gameObject);
        }

        // Set physics velocity towards the target
        Rigidbody ammoRb = ammoObj.GetComponent<Rigidbody>();
        if (ammoRb != null)
        {
            Vector3 dir = (targetToShoot.transform.position - ammoObj.transform.position).normalized;
            ammoRb.AddForce(dir * ammoSpeed, ForceMode.VelocityChange);
        }

        // Register instance in base class list if present (avoid duplicates)
        if (ammunitionInstance_List != null)
        {
            if (!ammunitionInstance_List.Contains(ammoObj))
            {
                ammunitionInstance_List.Add(ammoObj);
            }
        }

        // Clear after firing
        targetToShoot = null;
    }

    protected override void Update()
    {
        base.Update();

        // Keep ammunition list clean each frame (remove destroyed/null entries)
        CleanAmmunitionInstanceList();
        // Zone-specific update logic extracted to separate method for clarity
        UpdateZoneFiring();
    }

    /// <summary>
    /// Zone firing update separated from Update() for readability and easier
    /// override/testing. Handles the shoot timer and triggers CheckAndFireCanon
    /// when the interval elapses.
    /// </summary>
    protected void UpdateZoneFiring()
    {
        // Only update when this tower is a Zone type to avoid unnecessary checks.
        if (towerType != TowerType.Zone || !isPowerOn) return;

        // Update timer and fire at configured intervals
        shootTimer += Time.deltaTime;
        if (shootTimer >= shootInterval)
        {
            shootTimer = 0f;
            // Use the new check-and-fire flow: determines targets and
            // invokes TowerFireEvent per-target; the event response
            // does the actual ammo instantiation.
            CheckAndFireCanon();

            
        }
    }

    /// <summary>
    /// Remove null/destroyed entries from the ammunitionInstance_List and
    /// keep the list compact. Call before adding or periodically to avoid
    /// retaining stale references.
    /// </summary>
    protected void CleanAmmunitionInstanceList()
    {
        if (ammunitionInstance_List == null) return;

        for (int i = ammunitionInstance_List.Count - 1; i >= 0; i--)
        {
            if (ammunitionInstance_List[i] == null)
            {
                ammunitionInstance_List.RemoveAt(i);
            }
        }
    }

    // Visualize the zone in the editor when selected
    protected void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 center = transform.position + Vector3.up * 0.5f;
        Vector3 size = new Vector3(zoneRange * 2f, 4f, zoneRange * 2f);
        Gizmos.DrawWireCube(center, size);
    }

    protected override void OnTowerFireEvent_TowerEnergyConsumption(B_Tower firingTower)
    {
        // No energy consumption for Fixed Recharge Towers
    }
}
