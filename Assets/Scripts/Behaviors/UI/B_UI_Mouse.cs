using UnityEngine;

public class B_UI_Mouse : MonoBehaviour
{
    [Header("Event References")]
    [SerializeField] private ESOF_UI uiEventSOFile;

    [Header("Mouse Parameter Reference")]
    [SerializeField] private PSOF_Mouse psofMouseInstance;

    private void OnEnable()
    {
        if (uiEventSOFile != null)
        {
            uiEventSOFile.PSOFMouseRequestEvent += OnPSOFMouseRequested;
        }
    }

    private void OnDisable()
    {
        if (uiEventSOFile != null)
        {
            uiEventSOFile.PSOFMouseRequestEvent -= OnPSOFMouseRequested;
        }
    }

    /// <summary>
    /// Response method for PSOF mouse request event.
    /// Sends the configured PSOF_Mouse instance back via the UI event SO.
    /// </summary>
    private void OnPSOFMouseRequested()
    {
        if (uiEventSOFile != null)
        {
            PSOFMouseInitialize();
            //Debug.Log("B_UI_Mouse: Responding to PSOFMouseRequestEvent with PSOF_Mouse instance.");
            uiEventSOFile.PSOFMouseResponseSendEvent?.Invoke(psofMouseInstance);
        }
    }

    /// <summary>
    /// Call this (from inspector wiring or at runtime) to set the internal
    /// PSOF_Mouse.cursorObj to this GameObject.
    /// This method is the "another method" mentioned in the task that must
    /// be called before a PSOFMouseRequestEvent is handled.
    /// </summary>
    public void PSOFMouseInitialize()
    {
        if (psofMouseInstance == null)
        {
            psofMouseInstance = ScriptableObject.CreateInstance<PSOF_Mouse>();
        }

        if (psofMouseInstance != null)
        {
            psofMouseInstance.SetCursorObj(this.gameObject);
        }
    }
}
