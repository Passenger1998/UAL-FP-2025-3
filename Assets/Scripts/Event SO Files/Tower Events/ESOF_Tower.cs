using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Tower Event SO File", menuName = "Events/Tower Event")]
public class ESOF_Tower : ScriptableObject
{
    // PSOF (Parameter SO File) request/response support for towers
    public Action<B_Tower> PSOFRequestEvent;
    public Action<PSOF_Tower> PSOFResponseSendEvent;

    public Action<B_Tower> TowerFireEvent;
    public Action<B_Tower> TowerBurnOutEvent;
    public Action<B_Tower> TowerPowerToggleEvent;
    public Action<B_Tower, bool> TowerPowerChangedEvent;
    public Action<B_Tower, bool> TowerGetRepairedByPlayerEvent;
    public Action<B_TowerMaterial, bool> TowerMaterialGetBuiltByPlayerEvent;
    public Action<B_Tower, float> TowerGetRechargedByTowerEvent;
    public Action<B_Tower, B_Ammo> TowerReceiveAmmoEvent;
    public Action<B_Tower, B_TowerMaterial> TowerBuiltEvent;
    public Action<B_Tower, bool> TowerGetRemovedByPlayerEvent;
    public Action<B_TowerMaterial, bool> TowerMaterialGetRemovedByPlayerEvent;  
    public Action<B_Tower> TowerRemovedEvent;
    public Action<B_TowerMaterial> TowerMaterialRemovedEvent;
    public Action<B_Tower, GameObject, GameObject> TowerBuildOptionAccessibilityCheckRequestEvent;
    public Action<B_Tower, GameObject, GameObject,bool> TowerBuildOptionAccessibilityCheckResponseEvent;
    public Action<B_Tower, float> TowerEnergyExternalAffectEvent;
    public Action<B_Tower> TowerDestroyedEvent;
}
