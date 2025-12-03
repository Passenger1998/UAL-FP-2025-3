using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class B_Ac_CarriedTowerNextSceneLoad : MonoBehaviour
{
    // static flag ensures only one instance ever becomes persistent for the lifetime of the application
    private static bool s_hasPersistedOnce = false;

    // marks whether this instance was the one made persistent
    private bool _isPersistentInstance = false;

    // scene where this object became persistent; used to ignore the initial sceneLoaded callback
    private Scene _originScene;

    // prefab to spawn in the next scene at detected tower positions
    [Tooltip("Prefab to spawn in the next scene at each detected B_Tower position")]
    public GameObject referencePrefab;

    // store detected towers as GameObjects so the list is visible/editable in the Inspector
    [Tooltip("Detected tower GameObjects inside this trigger (visible in Inspector)")]
    public List<GameObject> detectedTowers = new List<GameObject>();

    // store the world-space positions and rotations of detected towers so we can spawn prefabs
    // in the newly loaded scene even if the original tower GameObjects get destroyed.
    [SerializeField]
    private List<Vector3> detectedPositions = new List<Vector3>();

    [SerializeField]
    private List<Quaternion> detectedRotations = new List<Quaternion>();

    void Awake()
    {
        // If no instance has been made persistent yet, make this one survive the next scene load
        if (!s_hasPersistedOnce)
        {
            DontDestroyOnLoad(gameObject);
            s_hasPersistedOnce = true;
            _isPersistentInstance = true;

            // remember the scene we are currently in so we don't treat the initial load as "the next scene"
            _originScene = SceneManager.GetActiveScene();

            // Destroy this persistent instance when the next scene finishes loading
            SceneManager.sceneLoaded += OnSceneLoaded_DestroyAfterLoad;
        }
    }

    private void OnSceneLoaded_DestroyAfterLoad(Scene scene, LoadSceneMode mode)
    {
        // Only the persistent instance should react and destroy itself
        if (_isPersistentInstance)
        {
            // Ignore the sceneLoaded callback for the same scene where we were made persistent.
            // Entering Play mode can cause a sceneLoaded event for the active scene; we don't want
            // to treat that as the "next scene".
            if (scene == _originScene)
                return;
            // Spawn reference prefabs at the stored positions/rotations (if a prefab is assigned)
            // We use stored positions/rotations because the original tower GameObjects belong to the
            // previous scene and may be destroyed during the scene transition.
            if (referencePrefab != null && detectedPositions.Count > 0)
            {
                for (int i = 0; i < detectedPositions.Count; i++)
                {
                    var pos = detectedPositions[i];
                    var rot = (i < detectedRotations.Count) ? detectedRotations[i] : Quaternion.identity;
                    var inst = Instantiate(referencePrefab, pos, rot);
                    // move the spawned object into the newly loaded scene so it becomes part of it
                    SceneManager.MoveGameObjectToScene(inst, scene);
                }

                // Clear stored positions after spawning so subsequent loads don't re-spawn
                detectedPositions.Clear();
                detectedRotations.Clear();
            }

            // Unsubscribe to avoid leaks / double-calls
            SceneManager.sceneLoaded -= OnSceneLoaded_DestroyAfterLoad;

            // Destroy this GameObject so subsequent scene loads behave normally
            Destroy(gameObject);
        }
    }

    // Trigger handlers: track objects that have a B_Tower component (or in their parent)
    void OnTriggerEnter(Collider other)
    {
        var tower = other.GetComponentInParent<B_Tower>();
        if (tower != null)
        {
            var go = tower.gameObject;
            if (!detectedTowers.Contains(go))
            {
                detectedTowers.Add(go);
                // store its current world transform for later spawning in the next scene
                detectedPositions.Add(go.transform.position);
                detectedRotations.Add(go.transform.rotation);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        var tower = other.GetComponentInParent<B_Tower>();
        if (tower != null)
        {
            var go = tower.gameObject;
            int idx = detectedTowers.IndexOf(go);
            if (idx >= 0)
            {
                detectedTowers.RemoveAt(idx);
                if (idx < detectedPositions.Count) detectedPositions.RemoveAt(idx);
                if (idx < detectedRotations.Count) detectedRotations.RemoveAt(idx);
            }
        }
    }

    // OnTriggerStay added per request: ensure any towers staying in the trigger are counted
    void OnTriggerStay(Collider other)
    {
        var tower = other.GetComponentInParent<B_Tower>();
        if (tower != null)
        {
            var go = tower.gameObject;
            if (!detectedTowers.Contains(go))
            {
                detectedTowers.Add(go);
                detectedPositions.Add(go.transform.position);
                detectedRotations.Add(go.transform.rotation);
            }
        }
    }

    void OnDestroy()
    {
        // Defensive cleanup in case the object is destroyed earlier
        if (_isPersistentInstance)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded_DestroyAfterLoad;
        }
    }
}
