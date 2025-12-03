using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public enum SceneType
{
    MainTitle,
    SelectMenu,
    InGame
}

[System.Serializable]
public struct SceneData
{
    public string sceneName;
    public SceneType sceneType;
}

public class M_Scene : MonoBehaviour
{
    [Header("Scene Event System")]
    [SerializeField] private ESOF_Scene sceneEventSO;
    
    [Header("Scene Management")]
    [SerializeField] private List<SceneData> allowedScenes = new List<SceneData>();
    [Header("Current Scene Data")]
    [SerializeField] private SceneData currentSceneData;
    [SerializeField] private SceneData lastSceneData;

    // Read-only accessors for other systems
    public SceneData CurrentSceneData => currentSceneData;
    public SceneData LastSceneData => lastSceneData;
    
    private void Awake()
    {
        // Make this object persistent across scene loads
        
    }

    private void Start()
    {
        // Ensure current/last scene data are initialized at startup
        string activeSceneName = SceneManager.GetActiveScene().name;

        if (string.IsNullOrEmpty(currentSceneData.sceneName))
        {
            SceneData found = allowedScenes.Find(s => s.sceneName == activeSceneName);
            if (!string.IsNullOrEmpty(found.sceneName))
            {
                currentSceneData = found;
            }
            else
            {
                currentSceneData.sceneName = activeSceneName;
                currentSceneData.sceneType = default;
            }
        }

        if (string.IsNullOrEmpty(lastSceneData.sceneName))
        {
            // If there's no last scene recorded, set it equal to current
            //lastSceneData = currentSceneData;
        }
    }
    
    private void OnEnable()
    {
        if (sceneEventSO != null)
        {
            sceneEventSO.SceneChangeRequestEvent += OnSceneChangeRequested;
            // Subscribe to requests for the current scene data
            sceneEventSO.SceneDataRequestEvent += OnCurrentSceneDataRequested;
            // Subscribe to requests to advance to the next scene
            sceneEventSO.NextSceneRequestEvent += OnNextSceneRequested;
        }
    }
    
    private void OnDisable()
    {
        if (sceneEventSO != null)
        {
            sceneEventSO.SceneChangeRequestEvent -= OnSceneChangeRequested;
            // Unsubscribe from current scene data requests
            sceneEventSO.SceneDataRequestEvent -= OnCurrentSceneDataRequested;
            // Unsubscribe next-scene requests
            sceneEventSO.NextSceneRequestEvent -= OnNextSceneRequested;
        }
    }

    /// <summary>
    /// Handles requests to advance to the next scene in `allowedScenes`.
    /// If the current scene is the last in the list, this wraps to the first scene.
    /// </summary>
    private void OnNextSceneRequested()
    {
        if (sceneEventSO == null)
            return;

        if (allowedScenes == null || allowedScenes.Count == 0)
        {
            Debug.LogWarning("Allowed scenes list is empty. Cannot advance to next scene.");
            return;
        }

        // Prefer the tracked currentSceneData name; fall back to the active scene name
        string currentName = currentSceneData.sceneName;
        if (string.IsNullOrEmpty(currentName))
            currentName = SceneManager.GetActiveScene().name;

        int index = allowedScenes.FindIndex(s => s.sceneName == currentName);
        if (index < 0)
        {
            Debug.LogWarning($"Current scene '{currentName}' not found in allowedScenes. Cannot advance to next scene.");
            return;
        }

        int nextIndex = (index + 1) % allowedScenes.Count;
        string nextSceneName = allowedScenes[nextIndex].sceneName;
        LoadScene(nextSceneName);
    }

    /// <summary>
    /// Responds to a request for the current scene data by invoking
    /// the response send event on the scene event scriptable object.
    /// </summary>
    private void OnCurrentSceneDataRequested(string requestSceneName)
    {

        if (sceneEventSO == null)
            return;

        // First try to find a matching SceneData in the allowed scenes list
        SceneData found = allowedScenes.Find(s => s.sceneName == requestSceneName);
        
        
        if (!string.IsNullOrEmpty(found.sceneName))
        {
            //Debug.Log(found.sceneName);
            sceneEventSO.SceneDataResponseSendEvent?.Invoke(found);
            return;
        }
        
    }
    
    /// <summary>
    /// Handles scene change requests
    /// </summary>
    /// <param name="sceneName">The name of the scene to load</param>
    private void OnSceneChangeRequested(string sceneName)
    {
        // Check if the requested scene name is in the allowed list
        if (allowedScenes.Exists(s => s.sceneName == sceneName))
        {
            LoadScene(sceneName);
        }
        else
        {
            Debug.LogWarning($"Scene '{sceneName}' is not in the allowed scenes list. Scene change request ignored.");
        }
    }
    
    /// <summary>
    /// Loads the specified scene
    /// </summary>
    /// <param name="sceneName">The name of the scene to load</param>
    private void LoadScene(string sceneName)
    {
        try
        {
            // Update last/current scene data before loading
            lastSceneData = currentSceneData;

            // Try to find matching SceneData in the allowed list
            SceneData found = allowedScenes.Find(s => s.sceneName == sceneName);
            if (!string.IsNullOrEmpty(found.sceneName))
            {
                currentSceneData = found;
            }
            else
            {
                // If not found in allowedScenes, still set the name so we have a record
                currentSceneData.sceneName = sceneName;
                currentSceneData.sceneType = default;
            }

            //Debug.Log($"Loading scene: {sceneName} (Type: {currentSceneData.sceneType})");
            SceneManager.LoadScene(sceneName);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load scene '{sceneName}': {e.Message}");
        }
    }
}
