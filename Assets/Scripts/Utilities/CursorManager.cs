using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Keeps the mouse cursor hidden and locked from startup and after scene loads.
/// Add this to an object in your initial scene. It will persist across scenes when
/// `dontDestroyOnLoad` is enabled.
/// </summary>
public class CursorManager : MonoBehaviour
{
    [Tooltip("If true, cursor will be hidden and locked on startup and when scenes load.")]
    [SerializeField] private bool hideOnStart = true;

    [Tooltip("Lock mode to use when hiding the cursor.")]
    [SerializeField] private CursorLockMode lockMode = CursorLockMode.Locked;

    [Tooltip("If true, lock the cursor when hiding. If false, cursor is hidden but movement remains.")]
    [SerializeField] private bool lockWhenHidden = false;

    [Tooltip("If true, keep this GameObject across scene loads.")]
    [SerializeField] private bool dontDestroyOnLoad = true;

    private static CursorManager instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        if (dontDestroyOnLoad)
            DontDestroyOnLoad(gameObject);

        if (hideOnStart)
            ApplyCursorHidden();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (hideOnStart)
            ApplyCursorHidden();
    }

    private void ApplyCursorHidden()
    {
        Cursor.visible = false;
        Cursor.lockState = lockWhenHidden ? lockMode : CursorLockMode.None;
    }

    /// <summary>Public API to show the cursor (e.g. for menus).</summary>
    public void ShowCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    /// <summary>Public API to hide the cursor again.</summary>
    public void HideCursor()
    {
        ApplyCursorHidden();
    }
}
