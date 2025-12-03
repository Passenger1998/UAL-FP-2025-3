using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Item Expression Event SO File", menuName = "Events/Item Expression Event")]
public class ESOF_ItemExpression : ScriptableObject
{
    public Action<GameObject, GameObject> AddItemTextDisplayRquestEvent;
    public Action<GameObject, B_UI_InteractNotice> ItemUIInteractNoticeTargetSetEvent;
}