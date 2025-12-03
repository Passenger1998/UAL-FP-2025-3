using UnityEngine;

public class B_UI_TBB_TowerHealth : B_UI_TextBasedBar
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
        currentValue = psofTower.TowerCurrentHealth;
        maxValue = psofTower.TowerMaxHealth;
        base.Update();
    }

    public void TargetTowerSet(B_Tower tower)
    {
        targetTower = tower;
    }
}
