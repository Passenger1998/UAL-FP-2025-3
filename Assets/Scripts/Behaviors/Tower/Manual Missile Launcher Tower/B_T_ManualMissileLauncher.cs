using UnityEngine;

public class B_T_ManualMissileLauncher : B_Tower
{
	[SerializeField] private float spawnYOffset = 0.5f;
	// Time (seconds) required between spawned ammunition
	[SerializeField] private float spawnCooldown = 1.0f;

	// Remaining cooldown time before next spawn is allowed
	[SerializeField] private float spawnCooldownRemaining = 0f;

	protected override void Start()
	{
		base.Start();

		// Ensure prefab owner setup (extracted to method for reuse/testability)
		EnsureAmmunitionPrefabOwnerSetup();
	}

	protected override void Update()
	{
		base.Update();

		// Tick cooldown, clean up destroyed/null entries and try to spawn when powered
		UpdateSpawnCooldown();
		CleanupAmmunitionList();
		TrySpawnAmmoIfPowered();
	}

	/// <summary>
	/// Decrease the spawn cooldown timer each frame.
	/// </summary>
	private void UpdateSpawnCooldown()
	{
		if (spawnCooldownRemaining > 0f)
		{
			spawnCooldownRemaining -= Time.deltaTime;
			if (spawnCooldownRemaining < 0f) spawnCooldownRemaining = 0f;
		}
	}

	/// <summary>
	/// Start/reset the spawn cooldown after spawning ammo.
	/// </summary>
	private void StartSpawnCooldown()
	{
		spawnCooldownRemaining = spawnCooldown;
	}

	/// <summary>
	/// Returns true when cooldown has elapsed and next spawn is allowed.
	/// </summary>
	private bool IsSpawnCooldownReady()
	{
		return spawnCooldownRemaining <= 0f;
	}

	/// <summary>
	/// Ensures the configured ammunition prefab (not instances) has its B_Ammo owner setup.
	/// Called from Start so the prefab's B_Ammo Owner reference can be set once.
	/// </summary>
	private void EnsureAmmunitionPrefabOwnerSetup()
	{
		if (ammunitionPrefab != null)
		{
			B_Ammo ammoComponent = ammunitionPrefab.GetComponent<B_Ammo>();
			if (ammoComponent != null)
			{
				ammoComponent.OwnerSetup(this.gameObject);
			}
		}
	}

	/// <summary>
	/// Remove null/destroyed entries from the ammunition instance list.
	/// </summary>
	private void CleanupAmmunitionList()
	{
		if (ammunitionInstance_List == null) return;
		for (int i = ammunitionInstance_List.Count - 1; i >= 0; i--)
		{
			if (ammunitionInstance_List[i] == null)
			{
				ammunitionInstance_List.RemoveAt(i);

				// If removing this element left the list empty, start the spawn cooldown
				// so the tower waits before spawning new ammo. This avoids immediate
				// respawn when the last ammunition is destroyed.
				if (ammunitionInstance_List.Count == 0)
				{
					StartSpawnCooldown();
				}
			}
		}
	}

	/// <summary>
	/// If tower is powered and has no ammo instances, spawn one and consume power.
	/// </summary>
	private void TrySpawnAmmoIfPowered()
	{
		// Only request a fire when power is on and no ammunition exists
		if (!IsPowerOn) return;
		if (ammunitionInstance_List == null) return;
		if (ammunitionInstance_List.Count != 0) return;

		// Respect the spawn cooldown timer
		if (!IsSpawnCooldownReady()) return;

		// Fire via the tower event so registered handlers (including this class)
		// will respond. This keeps behavior consistent with other towers.
		towerEventSOFile?.TowerFireEvent?.Invoke(this);
	}

	protected override void OnTowerFireEvent(B_Tower tower)
	{
		// Only handle events targeting this instance
		if (tower != this) return;

		// Spawn ammo when the event is received
		if (ammunitionPrefab == null) return;

		Vector3 spawnPos = transform.position + Vector3.up * spawnYOffset;
		GameObject ammoObj = Instantiate(ammunitionPrefab, spawnPos, transform.rotation);

		// Track instance in the base ammo list
		if (ammunitionInstance_List != null)
		{
			ammunitionInstance_List.Add(ammoObj);
		}

		// If the ammo has a B_Ammo component, set its owner reference
		B_Ammo ammoComp = ammoObj.GetComponent<B_Ammo>();
		if (ammoComp != null)
		{
			ammoComp.OwnerSetup(this.gameObject);
		}

		// Consume the power after firing
		IsPowerOn = false;

	}
}
