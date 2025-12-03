using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Effect Event SO File", menuName = "Events/Effect Event")]
public class ESOF_Effect : ScriptableObject
{
    public Action<GameObject, float> SlowDownEffectEvent;
}
