using UnityEngine;

[CreateAssetMenu(fileName = "Enemy Parameter SO File", menuName = "Parameters/Enemy Parameter")]
public class PSOF_Enemy : ScriptableObject
{
    [SerializeField] protected B_Enemy linkedEnemy;
    public B_Enemy LinkedEnemy => linkedEnemy;

    [Header("Health")]
    [SerializeField] protected float enemyMaxHealth = 100f;
    [SerializeField] protected float enemyHealth = 100f;

    [Header("Combat")]
    [SerializeField] protected float enemyDamage = 10f;

    [Header("Drops")]
    [SerializeField] protected float waxDropAmount = 1f;

    public float EnemyMaxHealth => enemyMaxHealth;
    public float EnemyHealth => enemyHealth;
    public float EnemyDamage => enemyDamage;
    public float WaxDropAmount => waxDropAmount;

    public void AssignFromEnemy(B_Enemy enemy)
    {
        if (enemy == null) return;
        linkedEnemy = enemy;

        enemyMaxHealth = enemy.EnemyMaxHealth;
        enemyHealth = enemy.EnemyHealth;
        enemyDamage = enemy.EnemyDamage;
        waxDropAmount = enemy.WaxDropAmount;
    }

    public void OnEnemyCurrentHealthChanged(float value)
    {
        if (enemyHealth != value)
        {
            enemyHealth = value;
        }
    }

    public void OnEnemyMaxHealthChanged(float value)
    {
        if (enemyMaxHealth != value)
        {
            enemyMaxHealth = value;
        }
    }

    public void OnEnemyDamageChanged(float value)
    {
        if (enemyDamage != value)
        {
            enemyDamage = value;
        }
    }

    public void OnWaxDropAmountChanged(float value)
    {
        if (waxDropAmount != value)
        {
            waxDropAmount = value;
        }
    }
}
