using UnityEngine;

[CreateAssetMenu(fileName = "ESOF Bundle", menuName = "Data SO File/Event SO File Bundle")]
public class DSOF_ESOFBundle : ScriptableObject
{
    [SerializeField] protected ESOF_Enemy enemyEventSOFile;
    public ESOF_Enemy EnemyEventSOFile { get { return enemyEventSOFile; } }
    [SerializeField] protected ESOF_Hint hintEventSOFile;
    public ESOF_Hint HintEventSOFile { get { return hintEventSOFile; } }
    [SerializeField] protected ESOF_Item itemEventSOFile;
    public ESOF_Item ItemEventSOFile { get { return itemEventSOFile; } }

    [SerializeField] protected ESOF_Player playerEventSOFile;
    public ESOF_Player PlayerEventSOFile { get { return playerEventSOFile; } }

    [SerializeField] protected ESOF_Scene sceneEventSOFile;
    public ESOF_Scene SceneEventSOFile { get { return sceneEventSOFile; } }

    [SerializeField] protected ESOF_Tower towerEventSOFile;
    public ESOF_Tower TowerEventSOFile { get { return towerEventSOFile; } }

    [SerializeField] protected ESOF_UI uiEventSOFile;
    public ESOF_UI UIEventSOFile { get { return uiEventSOFile; } }

    [SerializeField] protected ESOF_TowerExpression towerExpressionEventSOFile;
    public ESOF_TowerExpression TowerExpressionEventSOFile { get { return towerExpressionEventSOFile; } }
    [SerializeField] protected ESOF_Effect effectEventSOFile;
    public ESOF_Effect EffectEventSOFile { get { return effectEventSOFile; } }

}
