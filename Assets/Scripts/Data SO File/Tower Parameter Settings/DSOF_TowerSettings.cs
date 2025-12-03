using UnityEngine;

[CreateAssetMenu(menuName = "Data SO File/Tower Settings", fileName = "Tower Settings")]
public class DSOF_TowerSettings : ScriptableObject
{
    [Header("Tower Settings")]
    [SerializeField] protected float towerBaseHealth = 100.0f;
    public float TowerBaseHealth => towerBaseHealth;

    [SerializeField] protected float towerBaseEnergyConsumptionRate = 5.0f;
    public float TowerBaseEnergyConsumptionRate => towerBaseEnergyConsumptionRate;
    [SerializeField] protected float holdDetectRange = 2.0f;
    public float HoldDetectRange => holdDetectRange;
}
