using UnityEngine;

[CreateAssetMenu(fileName = "Game Loop Data", menuName = "Data SO File/Game Loop Data")]
public class DSOF_GameLoop : ScriptableObject
{
    [Header("Wax Fix Settings")]
    [SerializeField] private float waxRepairConsumptionRate = 1.0f;
    public float WaxRepairConsumptionRate { get { return waxRepairConsumptionRate; } }
    [SerializeField] private float towerBurnOutRiseRate = 5.0f;
    public float TowerBurnOutRiseRate { get { return towerBurnOutRiseRate; } }
}
