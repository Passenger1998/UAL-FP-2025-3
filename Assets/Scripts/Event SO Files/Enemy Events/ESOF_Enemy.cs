using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Enemy Event SO File", menuName = "Events/Enemy Event")]
public class ESOF_Enemy : ScriptableObject
{
    public Action <B_Enemy> EnemyPSOFRequestEvent;
    public Action<PSOF_Enemy> EnemyPSOFResponseSendEvent;
    public Action SceneEnemyTotalProgressPSOFRequestEvent;
    public Action<PSOF_SceneEnemyTotalProgress> SceneEnemyTotalProgressPSOFResponseSendEvent;
    public Action<B_Enemy, B_Ammo> EnemyReceiveAmmoEvent;
    public Action<B_Enemy> EnemyDeathEvent;
    public Action<B_Enemy> EnemyAttackEvent;
    public Action<B_Enemy, List<GameObject>> EnemySplitEvent;
}
