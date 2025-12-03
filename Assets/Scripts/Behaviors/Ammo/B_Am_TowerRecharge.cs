using UnityEngine;

public class B_Am_TowerRecharge : B_Ammo
{
	[SerializeField] private float energyChange = 50f;
	public float EnergyChange { get { return energyChange; } }
	void Update()
	{
		TryDestroyIfOutsideOwnerZone();
	}

	/// <summary>
	/// If this ammo has an owner that is a B_T_FixedRechargeTower, destroy
	/// the ammo when it leaves the tower's ZoneRange.
	/// </summary>
	private void TryDestroyIfOutsideOwnerZone()
	{
		// Quick null checks
		if (Owner == null) return;

		B_T_FixedRechargeTower tower = Owner.GetComponent<B_T_FixedRechargeTower>();
		if (tower == null) return;

		// Destroy this ammo when it's outside the tower's zone range
		float dist = Vector3.Distance(transform.position, tower.transform.position);
		if (dist > tower.ZoneRange)
		{
			Destroy(gameObject);
		}
	}

	/// <summary>
	/// When this ammo hits a tower, apply an external energy affect via the
	/// configured `ESOF_Tower` event file. Attempts to resolve a `B_Tower`
	/// from the provided `target` `GameObject` and invokes
	/// `TowerEnergyExternalAffectEvent` with this ammo's `HealthChange` value.
	/// </summary>
	protected override void AddSpecialEffect(AmmoTargetType ammoTargetType, GameObject target)
	{
		if (ammoTargetType != AmmoTargetType.Tower) return;

		// Try to get the B_Tower component from the provided target GameObject
		B_Tower btower = target != null ? target.GetComponent<B_Tower>() : null;
		if (btower == null) return;

		// Invoke the tower event with the resolved tower and this ammo's HealthChange
		towerEventSOFile?.TowerEnergyExternalAffectEvent?.Invoke(btower, energyChange);
	}
}
