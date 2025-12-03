using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Tower Expression Event SO File", menuName = "Events/TowerExpression")]
public class ESOF_TowerExpression : ScriptableObject
{
    // Public event-style Action for tower hover under cursor
    public Action<B_TowerExpression, bool> TowerHoverUnderCursorEvent;

}
