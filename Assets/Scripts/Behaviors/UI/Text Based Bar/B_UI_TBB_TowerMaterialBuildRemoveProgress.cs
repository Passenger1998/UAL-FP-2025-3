using UnityEngine;

public class B_UI_TBB_TowerMaterialBuildRemoveProgress : B_UI_TextBasedBar
{
    [SerializeField] protected B_TowerMaterial targetTowerMaterial;

    public void TargetTowerMaterialSet(B_TowerMaterial towermaterial)
    {
        targetTowerMaterial = towermaterial;
    }
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        currentValue = targetTowerMaterial.BuildProgress;
        maxValue = targetTowerMaterial.BuildProgressMax;
        base.Update();
    }
}
