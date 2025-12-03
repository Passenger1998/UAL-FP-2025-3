using UnityEngine;

[CreateAssetMenu(fileName = "Tower Parameter SO File", menuName = "Parameters/Tower Parameter")]
public class PSOF_Tower : ScriptableObject
{
    [SerializeField] protected B_Tower linkedTower;
	public B_Tower LinkedTower => linkedTower;

	[Header("Energy")]
	[SerializeField] protected float towerMaxEnergy = 100f;
	[SerializeField] protected float towerCurrentEnergy = 100f;
	[SerializeField] protected bool towerIsDepleted = false;

	[Header("Health")]
	[SerializeField] protected float towerMaxHealth = 100f;
	[SerializeField] protected float towerCurrentHealth = 100f;
	[SerializeField] protected float towerHealthRepairRate = 10f;
	[SerializeField] protected bool isBeingRepaired = false;

	[Header("Recharge")]
	[SerializeField] protected bool isBeingRecharged = false;

	[Header("Remove State")]
	[SerializeField] protected bool isBeingRemoved = false;
	[SerializeField] protected float towerRemoveProgress = 0f;
	[SerializeField] protected float towerRemoveProgressMax = 100f;
	[SerializeField] protected float towerRemoveRate = 50f;

	[Header("General")]
	[SerializeField] protected bool isPowerOn = false;
	[SerializeField] protected bool isAutomatic = false;
	[SerializeField] protected bool isMovable = false;
	[SerializeField] protected bool isHoldbyPlayer = false;

	public float TowerMaxEnergy => towerMaxEnergy;
	public float TowerCurrentEnergy => towerCurrentEnergy;
	// Energy decrease per fire is derived from game loop data on the tower and may not be publicly accessible.
	public bool TowerIsDepleted => towerIsDepleted;

	public float TowerMaxHealth => towerMaxHealth;
	public float TowerCurrentHealth => towerCurrentHealth;
	public float TowerHealthRepairRate => towerHealthRepairRate;
	public bool IsBeingRepaired => isBeingRepaired;

	public bool IsBeingRecharged => isBeingRecharged;

	public bool IsBeingRemoved => isBeingRemoved;
	public float TowerRemoveProgress => towerRemoveProgress;
	public float TowerRemoveProgressMax => towerRemoveProgressMax;
	public float TowerRemoveRate => towerRemoveRate;

	public bool IsPowerOn => isPowerOn;
	public bool IsAutomatic => isAutomatic;
	public bool IsMovable => isMovable;
	public bool IsHoldByPlayer => isHoldbyPlayer;

	public void AssignFromTower(B_Tower tower)
	{
		if (tower == null) return;
        linkedTower = tower;

		towerMaxEnergy = tower.TowerMaxEnergy;
		towerCurrentEnergy = tower.TowerCurrentEnergy;
		towerIsDepleted = tower.TowerIsDepleted;

		towerMaxHealth = tower.TowerMaxHealth;
		towerCurrentHealth = tower.TowerCurrentHealth;
		towerHealthRepairRate = tower.TowerHealthRepairRate;
		isBeingRepaired = tower.IsBeingRepaired;

		// Only assign values that are exposed publicly on B_Tower
		isBeingRecharged = false; // default; tower does not expose a public getter for recharge rate/state

		isBeingRemoved = false;
		towerRemoveProgress = 0f;
		towerRemoveProgressMax = 100f;
		towerRemoveRate = 50f;

		isPowerOn = tower.IsPowerOn;
		// `isAutomatic`, `isMovable`, and `isHoldbyPlayer` are protected on B_Tower and not accessible here.
	}

    public void OnTowerIsHoldbyPlayerChanged(bool value)
    {
        if (isHoldbyPlayer != value)
        {
            isHoldbyPlayer = value;
        }
    }

    public void OnTowerIsMovableChanged(bool value)
    {
        if (isMovable != value)
        {
            isMovable = value;
        }
    }

    public void OnTowerIsAutomaticChanged(bool value)
    {
        if (isAutomatic != value)
        {
            isAutomatic = value;
        }
    }

    public void OnTowerRemoveRateChanged(float value)
    {
        if (towerRemoveRate != value)
        {
            towerRemoveRate = value;
        }
    }

    public void OnTowerRemoveProcessMaxChanged(float value)
    {
        if (towerRemoveProgressMax != value)
        {
            towerRemoveProgressMax = value;
        }
    }

    public void OnTowerMaxEnergyChanged(float value)
    {
        if (towerMaxEnergy != value)
        {
            towerMaxEnergy = value;
        }
    }

	public void OnTowerCurrentEnergyChanged(float value)
	{
		if (towerCurrentEnergy != value)
		{
			towerCurrentEnergy = value;
		}
	}

	public void OnTowerCurrentHealthChanged(float value)
	{
		if (towerCurrentHealth != value)
		{
			towerCurrentHealth = value;
		}
	}

	public void OnTowerIsPowerOnChanged(bool value)
	{
		if (isPowerOn != value)
		{
			isPowerOn = value;
		}
	}

	public void OnTowerRemoveProcessChanged(float value)
	{
		if (towerRemoveProgress != value)
		{
			towerRemoveProgress = value;
		}
	}

	public void OnTowerBeingRemovedChanged(bool value)
	{
		if (isBeingRemoved != value)
		{
			isBeingRemoved = value;
		}
	}

	public void OnTowerBeingRepairedChanged(bool value)
	{
		if (isBeingRepaired != value)
		{
			isBeingRepaired = value;
		}
	}

    public void OnTowerIsDepletedChanged(bool value)
    {
        if (towerIsDepleted != value)
        {
            towerIsDepleted = value;
        }
    }

    public void OnTowerMaxHealthChanged(float value)
    {
        if (towerMaxHealth != value)
        {
            towerMaxHealth = value;
        }
    }

	public void OnTowerHealthRepairRateChanged(float value)
	{
		if (towerHealthRepairRate != value)
		{
			towerHealthRepairRate = value;
		}
	}

    public void OnTowerBeingRechargedChanged(bool value)    
    {
        if (isBeingRecharged != value)
        {
            isBeingRecharged = value;
        }
    }
}
