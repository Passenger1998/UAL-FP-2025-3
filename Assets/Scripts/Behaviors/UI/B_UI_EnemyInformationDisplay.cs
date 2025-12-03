using UnityEngine;
using TMPro;

public class B_UI_EnemyInformationDisplay : MonoBehaviour
{
    [SerializeField] private B_Enemy enemyToDisplay;
    [SerializeField] private ESOF_Enemy enemyEventSOFile;
    [SerializeField] private PSOF_Enemy psofEnemyInstance;

    [SerializeField] private GameObject displayOuterBorder;
    public GameObject DisplayOuterBorder => displayOuterBorder;
    [SerializeField] private TextMeshProUGUI enemyHealthBarTMP;
    public TextMeshProUGUI EnemyHealthBarTMP => enemyHealthBarTMP;

    public virtual void OnEnableManual()
    {
        if (enemyEventSOFile != null)
        {
            enemyEventSOFile.EnemyPSOFResponseSendEvent += OnEnemyParameterSOFileResponse;
            if (psofEnemyInstance == null)
            {
                enemyEventSOFile.EnemyPSOFRequestEvent?.Invoke(enemyToDisplay);
            }
            
        }
    }

    protected virtual void OnDisable()
    {
        if (enemyEventSOFile != null)
        {
            enemyEventSOFile.EnemyPSOFResponseSendEvent -= OnEnemyParameterSOFileResponse;
        }
    }

    private void Start()
    {
    }

    public void EnemyToDisplaySet(B_Enemy enemy)
    {
        enemyToDisplay = enemy;
    }

    private void OnEnemyParameterSOFileResponse(PSOF_Enemy psofEnemy)
    {
        if (psofEnemy.LinkedEnemy != enemyToDisplay) return;
        psofEnemyInstance = psofEnemy;

        if (enemyToDisplay != null && psofEnemyInstance != null)
        {
            B_UI_TBB_EnemyHealth enemyhealth = enemyHealthBarTMP.gameObject.GetComponent<B_UI_TBB_EnemyHealth>();
            if (enemyhealth != null)
            {
                enemyhealth.TargetEnemySet(enemyToDisplay);
                enemyhealth.PSOFEnemySet(psofEnemyInstance);
                
                //Debug.Log("Enemy Health Bar initialized for enemy: " + enemyToDisplay.name);
            }

            //Debug.Log("Enemy Information Display initialized for enemy: " + enemyToDisplay.name);
        }
    }


}
