using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Hint Event SO File", menuName = "Events/Hint Event")]
public class ESOF_Hint : ScriptableObject
{
    /// <summary>
    /// Event triggered when a hint target signal changes state (bool indicates target state)
    /// </summary>
    public Action<bool, B_Ac_HintTarget> TargetSignalEvent;
}