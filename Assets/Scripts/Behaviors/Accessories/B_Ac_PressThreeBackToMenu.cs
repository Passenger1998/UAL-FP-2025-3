using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class B_Ac_PressThreeBackToMenu : MonoBehaviour
{
    [Tooltip("Scene name to load when pressing the '3' key. Add the scene to Build Settings.")]
    [SerializeField] private string sceneName;

    void Start()
    {
    }

    void Update()
    {
        bool pressed = false;

#if ENABLE_INPUT_SYSTEM
        // New Input System: check keyboard keys (digit3 and numpad3)
        if (Keyboard.current != null)
        {
            pressed = Keyboard.current.digit3Key.wasPressedThisFrame || Keyboard.current.numpad3Key.wasPressedThisFrame;
        }
#endif

        if (pressed)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogWarning("B_Ac_PressThreeBackToMenu: `sceneName` is empty. Cannot load scene.");
                return;
            }

            SceneManager.LoadScene(sceneName);
        }
    }
}
