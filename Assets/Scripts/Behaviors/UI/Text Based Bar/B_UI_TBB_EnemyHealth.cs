using UnityEngine;

public class B_UI_TBB_EnemyHealth : B_UI_TextBasedBar
{
    [SerializeField] protected PSOF_Enemy psofEnemy;
    [SerializeField] protected B_Enemy targetEnemy;

    public void PSOFEnemySet(PSOF_Enemy psofenemy)
    {
        psofEnemy = psofenemy;
    }
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        if (psofEnemy == null) return;
        
        currentValue = psofEnemy.EnemyHealth;
        maxValue = psofEnemy.EnemyMaxHealth;
        base.Update();
    }

    public void TargetEnemySet(B_Enemy enemy)
    {
        targetEnemy = enemy;
    }
}
