using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class M_SceneEnemyTotalProgress : MonoBehaviour
{
    [SerializeField] private ESOF_Scene sceneEventSOFile;
    [SerializeField] private ESOF_Enemy enemyEventSOFile;
    [SerializeField] private PSOF_SceneEnemyTotalProgress sceneEnemyTotalProgressParameterSOFile;
    public PSOF_SceneEnemyTotalProgress SceneEnemyTotalProgressParameterSOFile { get { return sceneEnemyTotalProgressParameterSOFile; }}
    [SerializeField] private List<B_Ac_EnemySpawn> nonAutoStartSpawners = new List<B_Ac_EnemySpawn>();
    public List<B_Ac_EnemySpawn> NonAutoStartSpawners { get { return nonAutoStartSpawners; } }
    [Header("UI")]
    [SerializeField] private GameObject allEnemiesDefeatedUIPrefab;
    [SerializeField] private Canvas uiCanvas;
    [SerializeField] private string uiCanvasTag = "Canvas";
    [Header("Sequential Spawner Runner")]
    [SerializeField] private bool autoStartNonAutoSpawnersSequence = false;
    private bool isSequentialRunning = false;
    private List<B_Ac_EnemySpawn> sequentialRemainingSpawners = new List<B_Ac_EnemySpawn>();
    // A reference integer that holds the total number of enemies in the scene (all spawners/waves)
    [SerializeField] private int currentEnemyCount = 0;
    // Tracks whether the initial enemy count calculation has completed
    private bool currentEnemyCountInitialized = false;

    [Header("Auto-reactivate spawns")]
    [Tooltip("If true, when no enemy instances are found but waves aren't flagged defeated, the manager will try to activate spawners.")]
    [SerializeField] private bool autoStartIfNoEnemiesDetected = true;
    [Tooltip("Minimum seconds between automatic spawn activation checks.")]
    [SerializeField] private float spawnActivationCheckInterval = 1f;
    private float lastSpawnActivationCheckTime = -Mathf.Infinity;

    public int CurrentEnemyCount
    {
        get { return currentEnemyCount; }
        private set 
        {
            if (currentEnemyCount != value)
            {
                currentEnemyCount = value;
                if (sceneEnemyTotalProgressParameterSOFile != null)
                {
                    sceneEnemyTotalProgressParameterSOFile.OnCurrentEnemyCountChanged(CurrentEnemyCount);
                }
                // If the count has been initialized and reaches zero, notify the scene
                if (currentEnemyCountInitialized && currentEnemyCount == 0)
                {
                    if (sceneEventSOFile != null)
                    {
                        sceneEventSOFile.AllEnemysOnLevelDefeatedEvent?.Invoke();
                        Debug.Log("[M_SceneEnemyTotalProgress] All enemies on level defeated event invoked.");
                    }
                }
            }
        }
    }
    [SerializeField] private int totalEnemyCount = 0;
    public int TotalEnemyCount
    {
        get { return totalEnemyCount; }
        private set
        {
            if (totalEnemyCount != value)
            {
                totalEnemyCount = value;
                if (sceneEnemyTotalProgressParameterSOFile != null)
                {
                    sceneEnemyTotalProgressParameterSOFile.OnTotalEnemyCountChanged(TotalEnemyCount);
                }
            }
        }
    }

    [Header("State")]
    [Tooltip("Set to true when all enemy waves in this level are defeated.")]
    [SerializeField] private bool allEnemyWavesDefeated = false;
    public bool AllEnemyWavesDefeated { get { return allEnemyWavesDefeated; } private set { allEnemyWavesDefeated = value; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Ensure spawners have finished their Awake/OnEnable before querying them
        FindNonAutoStartSpawners();

        CalculateTotalEnemiesInScene();
        if (autoStartNonAutoSpawnersSequence)
        {
            BeginSequentialNonAutoSpawnersSequence();
        }
    }

    private void Awake()
    {
        // Discovery moved to Start so spawners have completed their Awake/OnEnable.
    }

    // Update is called once per frame
    void Update()
    {
        CheckForNextSceneInput();
        // Periodically check for missing enemies and try to activate spawners if needed
        CheckAndActivateMissingSpawns();
    }

    // Checks for the Enter key via the new Input System when all waves are defeated.
    private void CheckForNextSceneInput()
    {
        if (!AllEnemyWavesDefeated)
            return;

        if (Keyboard.current == null)
            return;

        bool enterPressed = false;

        if (Keyboard.current.enterKey != null && Keyboard.current.enterKey.wasPressedThisFrame)
            enterPressed = true;

        // Try numpad enter if present
        if (Keyboard.current.numpadEnterKey != null && Keyboard.current.numpadEnterKey.wasPressedThisFrame)
            enterPressed = true;

        if (!enterPressed)
            return;

        if (sceneEventSOFile != null)
        {
            sceneEventSOFile.NextSceneRequestEvent?.Invoke();
            Debug.Log("[M_SceneEnemyTotalProgress] NextSceneRequestEvent invoked via Enter key.");
        }
    }

    // Finds all B_Ac_EnemySpawn components in the scene and sums every EnemyCount.count
    // across every wave and every spawner, storing the result in `TotalEnemyCount`.
    public void CalculateTotalEnemiesInScene()
    {
        CurrentEnemyCount = 0;

        // Find all spawners in the scene using the non-deprecated API
        B_Ac_EnemySpawn[] spawners = UnityEngine.Object.FindObjectsByType<B_Ac_EnemySpawn>(UnityEngine.FindObjectsSortMode.None);

        if (spawners == null || spawners.Length == 0)
            return;

        foreach (B_Ac_EnemySpawn spawner in spawners)
        {
            foreach (EnemyWave wave in spawner.EnemyWaveList)
            {
                foreach (EnemyCount enemyCount in wave.enemyCountList)
                {
                    CurrentEnemyCount += enemyCount.count;
                }
            }
        }

        TotalEnemyCount = CurrentEnemyCount;
                // Mark that the initial enemy count has been calculated
                currentEnemyCountInitialized = true;
    }

    // Find all B_Ac_EnemySpawn instances in the scene that are not set to auto-start
    // and store them in the `nonAutoStartSpawners` list.
    public void FindNonAutoStartSpawners()
    {
        if (nonAutoStartSpawners == null)
            nonAutoStartSpawners = new List<B_Ac_EnemySpawn>();

        nonAutoStartSpawners.Clear();

        B_Ac_EnemySpawn[] spawners = UnityEngine.Object.FindObjectsByType<B_Ac_EnemySpawn>(UnityEngine.FindObjectsSortMode.None);

        if (spawners == null || spawners.Length == 0)
            return;

        foreach (B_Ac_EnemySpawn spawner in spawners)
        {
            // Use the public property to determine if the spawner auto-starts
            if (!spawner.AutoStartSpawning)
            {
                nonAutoStartSpawners.Add(spawner);
            }
        }
        Debug.Log($"[M_SceneEnemyTotalProgress] Found {nonAutoStartSpawners.Count} non-auto spawners.");
    }

    /// <summary>
    /// Public entry to begin starting non-auto spawners one-by-one in a random order.
    /// Each spawner will be started and the routine will wait until all of that spawner's
    /// waves have completed before selecting the next spawner.
    /// </summary>
    public void BeginSequentialNonAutoSpawnersSequence()
    {
        if (isSequentialRunning)
            return;

        if (nonAutoStartSpawners == null || nonAutoStartSpawners.Count == 0)
            return;

        Debug.Log($"[M_SceneEnemyTotalProgress] Beginning sequential start of {nonAutoStartSpawners.Count} non-auto spawners.");

        sequentialRemainingSpawners = new List<B_Ac_EnemySpawn>(nonAutoStartSpawners);
        StartCoroutine(SequentialSpawnRoutine());
    }

    private IEnumerator SequentialSpawnRoutine()
    {
        isSequentialRunning = true;

        while (sequentialRemainingSpawners.Count > 0)
        {
            int idx = Random.Range(0, sequentialRemainingSpawners.Count);
            B_Ac_EnemySpawn chosen = sequentialRemainingSpawners[idx];
            sequentialRemainingSpawners.RemoveAt(idx);

            if (chosen == null)
                continue;

            Debug.Log($"[M_SceneEnemyTotalProgress] Starting spawner: {chosen.name}");

            // Ensure the spawner will progress through all its waves automatically
            bool previousSingleWaveMode = chosen.SingleWaveMode;
            chosen.SingleWaveMode = false;

            // Start the spawner's first wave via the scene event (the spawner listens for this)
            if (sceneEventSOFile != null)
            {
                sceneEventSOFile.EnemyWaveStartEvent?.Invoke(chosen);
            }

            // Wait until the chosen spawner reports that all its waves are completed
            yield return new WaitUntil(() => chosen.AllWavesCompleted);

            // restore previous mode
            chosen.SingleWaveMode = previousSingleWaveMode;

            // small gap to avoid immediate back-to-back spawns (optional)
            yield return null;
        }

        isSequentialRunning = false;
    }

    private void OnEnable()
    {
        if (sceneEnemyTotalProgressParameterSOFile == null)
        {
            PSOF_SceneEnemyTotalProgress newpsof = ScriptableObject.CreateInstance<PSOF_SceneEnemyTotalProgress>();
            sceneEnemyTotalProgressParameterSOFile = newpsof;
        }
        if (enemyEventSOFile != null)
        {
            enemyEventSOFile.EnemyDeathEvent += OnEnemyDeathEvent;
            enemyEventSOFile.SceneEnemyTotalProgressPSOFRequestEvent += OnSceneEnemyTotalProgressPSOFRequestEvent;
        }

        if (sceneEventSOFile != null)
        {
            sceneEventSOFile.AllEnemysOnLevelDefeatedEvent += OnAllEnemysOnLevelDefeated;
        }
            
    }

    private void OnDisable()
    {
        if (enemyEventSOFile != null)
        {
            enemyEventSOFile.EnemyDeathEvent -= OnEnemyDeathEvent;
            enemyEventSOFile.SceneEnemyTotalProgressPSOFRequestEvent -= OnSceneEnemyTotalProgressPSOFRequestEvent;
        }
        if (sceneEventSOFile != null)
        {
            sceneEventSOFile.AllEnemysOnLevelDefeatedEvent -= OnAllEnemysOnLevelDefeated;
        }
            
    }


    // Response method for when an enemy dies. Matches the ESOF_Enemy.Action<B_Enemy> signature.
    private void OnEnemyDeathEvent(B_Enemy deadEnemy)
    {
       CurrentEnemyCount = Mathf.Max(0, CurrentEnemyCount - 1);
    }

    private void  OnSceneEnemyTotalProgressPSOFRequestEvent()
    {
        if (enemyEventSOFile != null && sceneEnemyTotalProgressParameterSOFile != null)
        {
                    enemyEventSOFile.SceneEnemyTotalProgressPSOFResponseSendEvent?.Invoke(sceneEnemyTotalProgressParameterSOFile);
        }
    }

    // Periodically ensures that if there are no enemy instances but the scene
    // hasn't been marked as completed yet, we attempt to activate spawners.
    private void CheckAndActivateMissingSpawns()
    {
        if (!autoStartIfNoEnemiesDetected)
            return;

        if (Time.time - lastSpawnActivationCheckTime < spawnActivationCheckInterval)
            return;

        lastSpawnActivationCheckTime = Time.time;

        // Look for any live enemy instances in the scene
        B_Enemy[] enemies = UnityEngine.Object.FindObjectsByType<B_Enemy>(UnityEngine.FindObjectsSortMode.None);
        if (enemies != null && enemies.Length > 0)
        {
            // Enemies exist; nothing to do
            return;
        }

        // No enemies found, but scene not flagged as completed -> try to activate spawners
        if (AllEnemyWavesDefeated)
            return;

        Debug.Log("[M_SceneEnemyTotalProgress] No enemy instances found but waves not flagged as defeated. Attempting to activate spawners.");
        TryActivateSpawns();
    }

    // Attempt to activate available spawners using existing scene events or the sequential runner.
    private void TryActivateSpawns()
    {
        if (sceneEventSOFile == null)
        {
            Debug.LogWarning("[M_SceneEnemyTotalProgress] Cannot activate spawners because sceneEventSOFile is null.");
            return;
        }

        if (nonAutoStartSpawners == null || nonAutoStartSpawners.Count == 0)
        {
            FindNonAutoStartSpawners();
        }

        // If we have non-auto spawners, either run the sequential runner or start each immediately
        if (nonAutoStartSpawners != null && nonAutoStartSpawners.Count > 0)
        {
            if (autoStartNonAutoSpawnersSequence)
            {
                BeginSequentialNonAutoSpawnersSequence();
                return;
            }

            foreach (B_Ac_EnemySpawn sp in nonAutoStartSpawners)
            {
                if (sp == null)
                    continue;
                Debug.Log($"[M_SceneEnemyTotalProgress] Forcing start of non-auto spawner: {sp.name}");
                sceneEventSOFile.EnemyWaveStartEvent?.Invoke(sp);
            }
            return;
        }

        // No non-auto spawners found; try to force-start all spawners in scene
        B_Ac_EnemySpawn[] allSpawners = UnityEngine.Object.FindObjectsByType<B_Ac_EnemySpawn>(UnityEngine.FindObjectsSortMode.None);
        if (allSpawners == null || allSpawners.Length == 0)
        {
            Debug.LogWarning("[M_SceneEnemyTotalProgress] No spawners found to activate.");
            return;
        }

        foreach (B_Ac_EnemySpawn sp in allSpawners)
        {
            if (sp == null)
                continue;
            Debug.Log($"[M_SceneEnemyTotalProgress] Forcing start of spawner: {sp.name}");
            sceneEventSOFile.EnemyWaveStartEvent?.Invoke(sp);
        }
    }

    // Response method to instantiate the assigned UI prefab into a Canvas when all enemies are defeated.
    private void OnAllEnemysOnLevelDefeated()
    {
        // Mark the reference boolean so other systems can detect that all waves are defeated
        AllEnemyWavesDefeated = true;

        if (allEnemiesDefeatedUIPrefab == null)
        {
            Debug.LogWarning("[M_SceneEnemyTotalProgress] All-enemies-defeated UI prefab not assigned.");
            return;
        }

        Canvas targetCanvas = uiCanvas;
        if (targetCanvas == null)
        {
            if (!string.IsNullOrEmpty(uiCanvasTag))
            {
                GameObject canvasGO = GameObject.FindWithTag(uiCanvasTag);
                if (canvasGO != null)
                {
                    targetCanvas = canvasGO.GetComponent<Canvas>();
                }
            }

            // Fallback: use first Canvas found in scene if tag lookup fails
            if (targetCanvas == null)
            {
                targetCanvas = UnityEngine.Object.FindFirstObjectByType<Canvas>();
            }
        }

        if (targetCanvas == null)
        {
            Debug.LogWarning("[M_SceneEnemyTotalProgress] No Canvas found in scene to parent the all-enemies-defeated UI.");
            return;
        }

        GameObject instance = Instantiate(allEnemiesDefeatedUIPrefab, targetCanvas.transform);
        if (instance != null)
        {
            Debug.Log("[M_SceneEnemyTotalProgress] Instantiated all-enemies-defeated UI prefab on Canvas.");
        }
    }

}
