using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Mouse Parameter SO File", menuName = "Parameters/Mouse Parameter")]
public class PSOF_Mouse : ScriptableObject
{
    [SerializeField] private GameObject cursorObj;
    public GameObject CursorObj { get => cursorObj; }

    public void SetCursorObj(GameObject cursorObj)
    {
        this.cursorObj = cursorObj;
    }
}
