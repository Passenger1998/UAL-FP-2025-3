using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class M_SelectMenu : MonoBehaviour
{
    [SerializeField] private bool isSelectMenuOn = false;
    [SerializeField] private ESOF_Scene esofScene;
    [SerializeField] private ESOF_UI esofUI;
    [SerializeField] private string sceneNameToLoad = "";
    private float originalVolume;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalVolume = AudioListener.volume;
        
    }

    // Update is called once per frame
    void Update()
    {
        ToggleSelectMenu();
        HandleSelectMenuInput();
    }

    // Handle input when the select menu is on (uses the new Input System)
    public void HandleSelectMenuInput()
    {
        if (!isSelectMenuOn) return;
        if (Keyboard.current == null) return;

        // Hold 1: show instruction while holding
        if (Keyboard.current.digit1Key.isPressed)
        {
            esofUI.InstructionToggleEvent?.Invoke(true);
        }

        // Release 1: hide instruction when released
        if (Keyboard.current.digit1Key.wasReleasedThisFrame)
        {
            esofUI.InstructionToggleEvent?.Invoke(false);
        }

        // Press 2: reload the current active scene
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        // Press 3: load specific scene name from reference
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            if (!string.IsNullOrEmpty(sceneNameToLoad))
            {
                SceneManager.LoadScene(sceneNameToLoad);
            }
            else
            {
                Debug.LogWarning("`sceneNameToLoad` is empty — cannot load scene.");
            }
        }

        // Press 4: exit the application (stop playmode in editor)
        if (Keyboard.current.digit4Key.wasPressedThisFrame)
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    public void ToggleSelectMenu()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            isSelectMenuOn = !isSelectMenuOn;
            // set system (global) volume to half while the select menu is on,
            // and restore original volume when it's closed
            if (isSelectMenuOn)
            {
                AudioListener.volume = originalVolume * 0.25f;
            }
            else
            {
                AudioListener.volume = originalVolume;
            }

            esofScene.SelectMenuToggleEvent?.Invoke(isSelectMenuOn);
            //Debug.Log($"Select menu toggled: {isSelectMenuOn}");
            
        }
        
    }

    
}
