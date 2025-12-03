using UnityEngine;
using TMPro;
using System.Text;

public class B_UI_TBB_EnemyTotalCountProgress : B_UI_TextBasedBar
{
    [SerializeField] private ESOF_Enemy enemyEventSOFile;
    [SerializeField] private PSOF_SceneEnemyTotalProgress psofSceneEnemyTotalProgress;
    
    protected override void OnEnable()
    {
        base.OnEnable();

        if (enemyEventSOFile != null)
        {
            enemyEventSOFile.SceneEnemyTotalProgressPSOFResponseSendEvent += OnSceneEnemyTotalProgressPSOFResponse;            
        }
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if (enemyEventSOFile != null)
        {
            enemyEventSOFile.SceneEnemyTotalProgressPSOFResponseSendEvent -= OnSceneEnemyTotalProgressPSOFResponse;
        }
    }
    
    protected override void Start()
    {
        
        base.Start();
        if (psofSceneEnemyTotalProgress == null)
        {
            enemyEventSOFile.SceneEnemyTotalProgressPSOFRequestEvent?.Invoke();
        }   

    }
    protected override void Update()
    {
        if (psofSceneEnemyTotalProgress == null) return;
        
        if (psofSceneEnemyTotalProgress.TotalEnemyCount == 0) return;
        // Ensure floating-point division so 1/2 doesn't evaluate to 0 (integer division)
        currentValue = (psofSceneEnemyTotalProgress.CurrentEnemyCount * 100f) / psofSceneEnemyTotalProgress.TotalEnemyCount;
        maxValue = 100f;
        base.Update();
    }

    protected override void UpdateTextBar(float currentValue, float maxValue)
    {
        // if (targetTMP == null)
        //     return;

        // char f = (!string.IsNullOrEmpty(filledCharacter)) ? filledCharacter[0] : '#';
        // char e = (!string.IsNullOrEmpty(emptyCharacter)) ? emptyCharacter[0] : '-';

        // targetTMP.text = GenerateTextBar(currentValue, maxValue, barLength, f, e, prefix, suffix, showPercentage);

        if (targetTMP != null)
        {
            int barLength = 50;
            float percent = (maxValue > 0f) ? Mathf.Clamp01(currentValue / maxValue) : 0f;
            int filled = (percent > 0f) ? Mathf.CeilToInt(percent * barLength) : 0;
            filled = Mathf.Clamp(filled, 0, barLength);
            int empty = barLength - filled;
            string bar = "[" + new string('█', filled) + new string('░', empty) + "] ";
            int percentInt = Mathf.RoundToInt(percent * 100f);
            targetTMP.text = bar + percentInt.ToString() + "%";
        }
    }

    private void OnSceneEnemyTotalProgressPSOFResponse(PSOF_SceneEnemyTotalProgress psof)
    {
        psofSceneEnemyTotalProgress = psof;
    }
}
