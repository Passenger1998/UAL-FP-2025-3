using UnityEngine;

public class B_UI_TBB_TowerEnergy : B_UI_TextBasedBar
{
    [SerializeField] protected PSOF_Tower psofTower;
    [SerializeField] protected B_Tower targetTower;

    public void PSOFTowerSet(PSOF_Tower psoftower)
    {
        psofTower = psoftower;
    }
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        currentValue = psofTower.TowerCurrentEnergy;
        maxValue = psofTower.TowerMaxEnergy;
        base.Update();
        // NOTE: UI sampling here may run before the tower updates (frame order).
        // Move sampling to LateUpdate to reduce race with other components' Update().
    }

    public void TargetTowerSet(B_Tower tower)
    {
        targetTower = tower;
    }
}
