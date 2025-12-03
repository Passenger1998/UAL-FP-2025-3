using System;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "Player Event SO File", menuName = "Events/Player Event")]
public class ESOF_Player : ScriptableObject
{
    public Action PSOFRequestEvent;
    public Action<PSOF_Player> PSOFResponseSendEvent;
    public Action<bool> PlayerHoldItemRequestEvent;
    public Action<bool, GameObject> PlayerHoldItemResponseCheckEvent;
    public Action<Vector3> PlayerHoldItemMovementEvent;
    public Action<GameObject, B_Player, B_Ammo> PlayerReceiveAmmoEvent;
    public Action<B_Player> PlayerDeathEvent;
    public Action<B_PlayerInteractiveItem> PlayerItemInteractionEvent;
    public Action<PlayerToolState> PlayerToolStateChangedEvent;
    public Action<GameObject> PlayerBuildOptionSelectEvent;
    public Action<GameObject> PlayerApproachObjectToNoticeEvent;
}
