using UnityEngine;

public class B_TE_ZoneSpinWheel : B_TowerExpression
{
	[SerializeField] private GameObject effectObj;

	protected override void OnEnable()
	{
		base.OnEnable();
		if (esofTower != null)
		{
			esofTower.TowerPowerChangedEvent += OnTowerPowerChanged;
		}
	}

	protected override void OnDisable()
	{
		if (esofTower != null)
		{
			esofTower.TowerPowerChangedEvent -= OnTowerPowerChanged;
		}
		base.OnDisable();
	}

	protected override void Start()
	{
		base.Start();
		if (effectObj != null)
		{
			effectObj.SetActive(true);
		}
	}

	private void OnTowerPowerChanged(B_Tower sender, bool isPowered)
	{
		if (sender == null || sender != tower) return;

		if (effectObj != null)
		{
			effectObj.SetActive(isPowered);
		}
	}
}
