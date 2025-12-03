using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Scene Event SO File", menuName = "Events/Scene Event")]
public class ESOF_Scene : ScriptableObject
{
    /// <summary>
    /// Event triggered when the elevator starts falling
    /// </summary>
    public Action<bool> ElevatorFallingEvent;
    public Action<bool> ElevatorRisingEvent;
    public Action<bool> ElevatorEngineStartEvent;
    public Action<string> SceneChangeRequestEvent;
    public Action NextSceneRequestEvent;

    public Action<B_Ac_EnemySpawn> EnemyWaveEndEvent;
    public Action <B_Ac_EnemySpawn> EnemyWaveStartEvent;
    public Action<B_Ac_EnemySpawn> EnemyAllWaveEndEvent;
    public Action AllEnemysOnLevelDefeatedEvent;
    public Action<string> SceneDataRequestEvent;
    public Action<SceneData> SceneDataResponseSendEvent;
    public Action <bool> SelectMenuToggleEvent;
}