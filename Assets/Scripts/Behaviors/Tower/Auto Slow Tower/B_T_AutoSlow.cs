using UnityEngine;

public class B_T_AutoSlow : B_Tower
{
	[Header("Reference Firing")]
    [SerializeField] protected float range;
    public float Range { get { return range; } }
	[SerializeField] protected float referenceInterval = 1.0f; // seconds between invoking the event on the reference

	// internal timer to track when to next invoke
	[SerializeField] protected float lastReferenceInvokeTime = 0f;

	protected override void Start()
	{
		base.Start();
		SpawnAndRegisterAmmunition();
	}

	protected override void Update()
	{
		base.Update();

		// Periodically invoke the TowerFireEvent for the configured reference
		HandleReferenceFiring();
	}

	/// <summary>
	/// Checks conditions and periodically invokes the TowerFireEvent for the configured reference tower.
	/// </summary>
	protected virtual void HandleReferenceFiring()
	{
		// Use the public property `IsPowerOn` to respect any side-effects
		// that occur when the power state changes on the base class.
		if (!IsPowerOn || !isAutomatic || towerIsDepleted) return;

		if (Time.time >= lastReferenceInvokeTime + referenceInterval)
		{
			towerEventSOFile?.TowerFireEvent?.Invoke(this);
			lastReferenceInvokeTime = Time.time;
		}
	}

	/// <summary>
	/// Spawns an ammunition instance, registers it into the base ammunition list,
	/// and keeps it inactive until needed.
	/// </summary>
	protected virtual void SpawnAndRegisterAmmunition()
	{
		if (ammunitionPrefab == null) return;

		GameObject ammoObj = Instantiate(ammunitionPrefab, transform.position, transform.rotation);
		if (ammoObj == null) return;

		// Parent the spawned ammo to this tower so it's organized under the tower in the hierarchy
		ammoObj.transform.SetParent(this.transform, true);

		// Deactivate the spawned object so it's available when needed but not active in scene
		ammoObj.SetActive(false);

		// Set owner on the ammo component if present
		B_Ammo ammoComp = ammoObj.GetComponent<B_Ammo>();
		if (ammoComp != null)
		{
			ammoComp.OwnerSetup(this.gameObject);
		}

		// Register into the base ammunition list
		if (ammunitionInstance_List != null)
		{
			if (!ammunitionInstance_List.Contains(ammoObj))
			{
				ammunitionInstance_List.Add(ammoObj);
			}
		}
	}

	/// <summary>
	/// Toggle active state of all ammunition instances when this tower fires.
	/// </summary>
	protected override void OnTowerFireEvent(B_Tower tower)
	{
		// Only respond to events targeting this instance
		if (tower != this) return;

		if (ammunitionInstance_List == null) return;

		for (int i = 0; i < ammunitionInstance_List.Count; i++)
		{
			GameObject ammoObj = ammunitionInstance_List[i];
			if (ammoObj == null) continue;
			ammoObj.SetActive(!ammoObj.activeSelf);
		}
	}

	/// <summary>
	/// When the tower's power toggles, ensure ammunition is deactivated if power is off.
	/// </summary>
	protected override void OnTowerPowerToggleEvent(B_Tower tower)
	{
		base.OnTowerPowerToggleEvent(tower);

		// If power is off, deactivate any active ammo instances
		if (!IsPowerOn)
		{
			if (ammunitionInstance_List == null) return;

			for (int i = 0; i < ammunitionInstance_List.Count; i++)
			{
				GameObject ammoObj = ammunitionInstance_List[i];
				if (ammoObj == null) continue;
				if (ammoObj.activeSelf)
				{
					ammoObj.SetActive(false);
				}
			}
		}
	}
}
