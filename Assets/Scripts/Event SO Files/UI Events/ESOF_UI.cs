using System;
using UnityEngine;

[CreateAssetMenu(fileName = "UI Event SO File", menuName = "Events/UI Event")]
public class ESOF_UI : ScriptableObject
{
    public Action<UIGameState> UIGameStateChangedEvent;
    public Action PSOFMouseRequestEvent;
    public Action<PSOF_Mouse> PSOFMouseResponseSendEvent;
    public Action <bool> InstructionToggleEvent;
}
