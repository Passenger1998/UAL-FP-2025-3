using UnityEngine;

public class B_UI_TBB_TowerRemoveProgress : B_UI_TextBasedBar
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
        currentValue = psofTower.TowerRemoveProgress;
        maxValue = psofTower.TowerRemoveProgressMax;
        base.Update();
    }

    public void TargetTowerSet(B_Tower tower)
    {
        targetTower = tower;
    }
}
