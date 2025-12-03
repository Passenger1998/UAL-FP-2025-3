using UnityEngine;

public class B_UI_TBB_TowerMaterialRemoveProgress : B_UI_TextBasedBar
{
    [SerializeField] protected B_TowerMaterial targetTowerMaterial;

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        currentValue = targetTowerMaterial.RemoveProgress;
        maxValue = targetTowerMaterial.RemoveProgressMax;
        base.Update();
    }

    public void TargetTowerMaterialSet(B_TowerMaterial towermaterial)
    {
        targetTowerMaterial = towermaterial;
    }
}
