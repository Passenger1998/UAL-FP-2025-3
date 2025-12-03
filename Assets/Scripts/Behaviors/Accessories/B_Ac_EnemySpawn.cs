using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct EnemyWave
{
    public List<EnemyCount> enemyCountList;
}

[Serializable]
public struct EnemyCount
{
    public GameObject enemyPrefab;
    public int count;
}


public class B_Ac_EnemySpawn : MonoBehaviour
{

    [SerializeField] private ESOF_Scene sceneEventSOFile;
    [SerializeField] private ESOF_Enemy enemyEventSOFile;
    // A list where each entry is a list of enemy GameObjects representing one wave
    [SerializeField] private List<EnemyWave> enemyWaveList = new List<EnemyWave>();
    public List<EnemyWave> EnemyWaveList { get { return enemyWaveList; } }
    [SerializeField] private int currentWaveIndex = 0;
    public int CurrentWaveIndex { get { return currentWaveIndex; } }
    [SerializeField] private List<EnemyCount> currentEnemyWaveList = new List<EnemyCount>();
    public List<EnemyCount> CurrentEnemyWaveList { get { return currentEnemyWaveList; }}
    // runtime list of spawned enemy instances for the current wave
    [SerializeField]private List<GameObject> currentEnemyInstances = new List<GameObject>();
    public List<GameObject> CurrentEnemyInstances { get { return currentEnemyInstances; }}
    [SerializeField] private float waveStartDelay = 3f;
    public float WaveStartDelay { get { return waveStartDelay; } set { waveStartDelay = value; } }
    [SerializeField] private bool autoStartSpawning = false;
    public bool AutoStartSpawning { get { return autoStartSpawning; } set { autoStartSpawning = value; } }
    [SerializeField] private BoxCollider spawnTriggerBox;
    [Header("Runtime Flags")]
    [SerializeField] private bool allWavesCompleted = false;
    public bool AllWavesCompleted { get { return allWavesCompleted; } private set { allWavesCompleted = value; } }
    [SerializeField] private bool singleWaveMode = false;
    // When true the spawner will NOT automatically start the next wave after a wave ends.
    // Instead it will advance the internal wave index but wait for an explicit start to begin
    // the next wave. Manager can toggle this to control single-wave activations.
    public bool SingleWaveMode { get { return singleWaveMode; } set { singleWaveMode = value; } }
    // tracks the last known number of alive enemies to avoid repeated wave-end invokes
    private int previousAliveCount = -1;
    private void OnEnable()
    {
        // Initialize with a default number of waves so other systems can read the list immediately
        // Subscribe to the Scene SO's wave end event so this component reacts when a wave ends
        if (sceneEventSOFile != null)
        {
            sceneEventSOFile.EnemyWaveEndEvent += OnEnemyWaveEndEvent;
            sceneEventSOFile.EnemyWaveStartEvent += OnEnemyWaveStartEvent;
        }

        if (enemyEventSOFile != null)
        {
            enemyEventSOFile.EnemyDeathEvent += OnEnemyDeathEvent;
        }
        // Ensure flag is reset when this spawner becomes active
        allWavesCompleted = false;
    }

    private void OnDisable()
    {
        // Unsubscribe to avoid dangling delegates
        if (sceneEventSOFile != null)
        {
            sceneEventSOFile.EnemyWaveEndEvent -= OnEnemyWaveEndEvent;
            sceneEventSOFile.EnemyWaveStartEvent -= OnEnemyWaveStartEvent;
        }

        if (enemyEventSOFile != null)
        {
            enemyEventSOFile.EnemyDeathEvent -= OnEnemyDeathEvent;
        }
    }

    private void Start()
    {
        // If spawnTriggerBox wasn't assigned in the inspector, try to get a BoxCollider from this GameObject
        if (spawnTriggerBox == null)
        {
            spawnTriggerBox = GetComponent<BoxCollider>();
            if (spawnTriggerBox == null)
            {
                Debug.LogWarning("No BoxCollider found on " + name + " to use as spawnTriggerBox.");
            }
        }

        // Initialize the current enemy wave list
        CurrentEnemyWaveListSet();

        if (autoStartSpawning)
        {
            StartCoroutine(AutoStartCoroutine());
        }
        // Make sure flag is clear at startup
        allWavesCompleted = false;
    }

    // Update is called once per frame
    void Update()
    {
        // Run the cleaner from Update so we reliably remove null instances.
        // Only run when we previously had enemies or currently have entries to avoid unnecessary work.
        if (previousAliveCount > 0 || (currentEnemyInstances != null && currentEnemyInstances.Count > 0))
        {
            CleanAndCheckCurrentEnemyInstances();
        }
    }

    private void OnEnemyDeathEvent(B_Enemy enemy)
    {
        // Cleaning and wave-end checks moved to Update() to centralize runtime list maintenance.
        // Keep this handler minimal; Update() will detect the change and react.
    }

    /// <summary>
    /// Removes null or missing entries from the runtime `currentEnemyInstances` list.
    /// After cleaning, if no alive enemies remain this invokes the scene SO's
    /// `EnemyWaveEndEvent` to advance the wave logic.
    /// </summary>
    private void CleanAndCheckCurrentEnemyInstances()
    {
        // Remove null / destroyed entries from the list (iterate backwards to safely remove)
        for (int i = currentEnemyInstances.Count - 1; i >= 0; i--)
        {
            if (currentEnemyInstances[i] == null)
            {
                currentEnemyInstances.RemoveAt(i);
            }
        }

        // Count remaining active enemies
        int enemyinwavealive = 0;
        foreach (GameObject enemy in currentEnemyInstances)
        {
            if (enemy != null && enemy.activeInHierarchy)
            {
                enemyinwavealive++;
            }
        }

        // If none alive, signal wave end
        if (enemyinwavealive <= 0)
        {
            if (sceneEventSOFile != null)
            {
                sceneEventSOFile.EnemyWaveEndEvent?.Invoke(this);
            }
        }
    }

    private void CurrentEnemyWaveListSet()
    {
        if (enemyWaveList == null || enemyWaveList.Count == 0)
        {
            currentEnemyWaveList = new List<EnemyCount>();
            return;
        }

        if (currentWaveIndex < 0 || currentWaveIndex >= enemyWaveList.Count)
        {
            Debug.LogWarning("Current wave index out of range. Resetting to 0.");
            currentWaveIndex = 0;
        }

        currentEnemyWaveList = new List<EnemyCount>(enemyWaveList[currentWaveIndex].enemyCountList);
    }

    private void OnEnemyWaveEndEvent(B_Ac_EnemySpawn spawner)
    {
        if (spawner != this)
            return;

        if (currentWaveIndex >= enemyWaveList.Count - 1)
        {
            // mark completion and notify listeners
            allWavesCompleted = true;
            sceneEventSOFile.EnemyAllWaveEndEvent?.Invoke(this);
        }
        else
        {
            // advance to the next wave index
            currentWaveIndex++;

            // If singleWaveMode is enabled, do not auto-start the next wave. Otherwise start as before.
            if (!singleWaveMode)
            {
                StartCoroutine(WaveEndDelayCoroutine());
            }
            // when singleWaveMode is true we intentionally don't call WaveEndDelayCoroutine()
            // so the next wave will only begin when explicitly started by a caller.
        }
    }

    private System.Collections.IEnumerator WaveEndDelayCoroutine()
    {
        if (sceneEventSOFile == null)
            yield break;

        // simple countdown delay before starting the next wave
        if (waveStartDelay > 0f)
            yield return new WaitForSeconds(waveStartDelay);
        else
            yield return null;

        // Invoke the start event (UnityEvent or delegate) if present on the referenced ScriptableObject
        sceneEventSOFile.EnemyWaveStartEvent?.Invoke(this);
    }

    private System.Collections.IEnumerator AutoStartCoroutine()
    {
        if (waveStartDelay > 0f)
            yield return new WaitForSeconds(waveStartDelay);
        else
            yield return null;

        // Start the first wave directly
        OnEnemyWaveStartEvent(this);
    }

    private void OnEnemyWaveStartEvent(B_Ac_EnemySpawn spawner)
    {
        if (spawner != this)
            return;

        // A new wave is starting, clear the completion flag
        allWavesCompleted = false;

        CurrentEnemyWaveListSet();
        SpawnCurrentWaveRandomly();
        
    }

    /// <summary>
    /// Spawns each GameObject in the currentEnemyWaveList at a random position inside the configured
    /// <see cref="spawnTriggerBox"/>. The spawned objects will have their Y position set to this
    /// spawner's Y (transform.position.y) while X/Z are sampled inside the trigger bounds.
    /// If spawnTriggerBox is not set the method does nothing.
    /// </summary>
    public void SpawnCurrentWaveRandomly()
    {
        if (spawnTriggerBox == null)
        {
            Debug.LogWarning("Spawn trigger box not assigned on " + name + ". Cannot spawn enemies.");
            return;
        }

        // Ensure we have a current list
        if (currentEnemyWaveList == null || currentEnemyWaveList.Count == 0)
            return;

        Bounds b = spawnTriggerBox.bounds;
        float y = transform.position.y; // keep identical Y based on this object

        // clear previous instances tracking
        currentEnemyInstances.Clear();

        for (int i = 0; i < currentEnemyWaveList.Count; i++)
        {
            EnemyCount ec = currentEnemyWaveList[i];
            if (ec.enemyPrefab == null || ec.count <= 0) continue;

            for (int k = 0; k < ec.count; k++)
            {
                float x = UnityEngine.Random.Range(b.min.x, b.max.x);
                float z = UnityEngine.Random.Range(b.min.z, b.max.z);
                Vector3 spawnPos = new Vector3(x, y, z);

                GameObject instance = Instantiate(ec.enemyPrefab, spawnPos, ec.enemyPrefab.transform.rotation);
                instance.SetActive(true);
                currentEnemyInstances.Add(instance);
            }
        }

        // update previousAliveCount for accurate transition detection
        int aliveCount = 0;
        foreach (GameObject go in currentEnemyInstances)
        {
            if (go != null && go.activeInHierarchy) aliveCount++;
        }
        previousAliveCount = aliveCount;
    }
}
