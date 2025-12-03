using UnityEngine;
using Sirenix.OdinInspector;

public class B_TowerMaterial : MonoBehaviour
{
    [SerializeField] private ESOF_Tower towerESOF;

    [FoldoutGroup("Tower Build State", expanded: false)]
    [Header ("Tower Build State")]
    [FoldoutGroup("Tower Build State", expanded: false)]
    [SerializeField] protected bool isBeingBuilt = false;
    [FoldoutGroup("Tower Build State", expanded: false)]
    [SerializeField] protected float buildProgress = 0f;
    public float BuildProgress { get => buildProgress; }
    [FoldoutGroup("Tower Build State", expanded: false)]
    [SerializeField] protected float buildProgressMax = 100f;
    public float BuildProgressMax { get => buildProgressMax; }
    [FoldoutGroup("Tower Build State", expanded: false)]
    [SerializeField] protected float buildRate = 50f;
    [FoldoutGroup("Tower Remove State", expanded: false)]
    [SerializeField] protected bool isBeingRemoved = false;
    public bool IsBeingRemoved { get => isBeingRemoved; }
    [FoldoutGroup("Tower Remove State", expanded: false)]
    [SerializeField] protected float removeProgress = 0f;
    public float RemoveProgress { get => removeProgress; }
    [FoldoutGroup("Tower Remove State", expanded: false)]
    [SerializeField] protected float removeProgressMax = 100f;
    public float RemoveProgressMax { get => removeProgressMax; }
    [FoldoutGroup("Tower Remove State", expanded: false)]
    [SerializeField] protected float removeRate = 50f;

    [FoldoutGroup("Tower Spawn Reference", expanded: false)]
    [Header ("Tower Spawn Reference")]
    [FoldoutGroup("Tower Spawn Reference", expanded: false)]
    [SerializeField] protected GameObject towerPrefab;
    public GameObject TowerPrefab { get => towerPrefab; }

    void Update()
    {
        UpdateBuildProgress();
        UpdateRemoveProgress();
    }

    protected virtual void OnEnable()
    {
        if (towerESOF != null)
        {
            towerESOF.TowerBuiltEvent += OnTowerBuilt;
            towerESOF.TowerMaterialGetBuiltByPlayerEvent += OnTowerMaterialGetBuiltByPlayer;
            towerESOF.TowerMaterialGetRemovedByPlayerEvent += OnTowerMaterialGetRemovedByPlayer;
        }
    }

    protected virtual void OnDisable()
    {
        if (towerESOF != null)
        {
            towerESOF.TowerBuiltEvent -= OnTowerBuilt;
            towerESOF.TowerMaterialGetBuiltByPlayerEvent -= OnTowerMaterialGetBuiltByPlayer;
            towerESOF.TowerMaterialGetRemovedByPlayerEvent -= OnTowerMaterialGetRemovedByPlayer;
        }
    }

    /// <summary>
    /// Responds to the TowerBuiltEvent by spawning the configured prefab
    /// at this object's position and destroying this build object.
    /// Only responds when the event refers to the same GameObject.
    /// </summary>
    /// <param name="builtTower">The tower instance passed by the event.</param>
    protected virtual void OnTowerBuilt(B_Tower builtTower, B_TowerMaterial towermaterial)
    {
        if (towermaterial != this)
            return;
            
        isBeingBuilt = false;

        if (builtTower == null)
            return;

        Destroy(this.gameObject);
    }

    protected virtual void UpdateBuildProgress()
    {
        if (!isBeingBuilt)
            return;

        buildProgress = Mathf.Min(buildProgress + Time.deltaTime * buildRate, buildProgressMax);

            if (buildProgress >= buildProgressMax)
            {
                buildProgress = buildProgressMax;

                if (towerPrefab != null)
                {
                    Vector3 spawnPos = new Vector3(transform.position.x, 1f, transform.position.z);
                    Instantiate(towerPrefab, spawnPos, transform.rotation);
                }
                towerESOF.TowerBuiltEvent?.Invoke(towerPrefab.GetComponent<B_Tower>(), this);
            }
    }

    /// <summary>
    /// Responds to TowerMaterialGetBuiltByPlayerEvent. If the event refers to this
    /// instance, set the "isBeingBuilt" flag based on the provided value.
    /// </summary>
    /// <param name="material">The tower material instance provided by the event.</param>
    /// <param name="isBuilding">True when building starts; false when it stops.</param>
    protected virtual void OnTowerMaterialGetBuiltByPlayer(B_TowerMaterial material, bool isBuilding)
    {
        
        if (towerPrefab == null) return;
        if (material != this)
            return;

        isBeingBuilt = isBuilding;
    }

    /// <summary>
    /// Responds to TowerMaterialGetRemovedByPlayerEvent. If the event refers to this
    /// instance, set the "isRemovedByPlayer" flag based on the provided value.
    /// </summary>
    /// <param name="material">The tower material instance provided by the event.</param>
    /// <param name="isRemoved">True when the material was removed by player; false otherwise.</param>
    protected virtual void OnTowerMaterialGetRemovedByPlayer(B_TowerMaterial material, bool isRemoved)
    {
        
        
        if (material != this)return;

        // Stop building if player starts removing
        if (isRemoved) isBeingBuilt = false;

        isBeingRemoved = isRemoved;
        Debug.Log("OnTowerMaterialGetRemovedByPlayer invoked.");
    }

    /// <summary>
    /// Handles removal progress when `isBeingRemoved` is true.
    /// When `removeProgress` reaches `removeProgressMax`, destroy this material.
    /// </summary>
    protected virtual void UpdateRemoveProgress()
    {
        if (!isBeingRemoved)
            return;

        removeProgress = Mathf.Min(removeProgress + Time.deltaTime * removeRate, removeProgressMax);

        if (removeProgress >= removeProgressMax)
        {
            removeProgress = removeProgressMax;
            towerESOF.TowerMaterialRemovedEvent?.Invoke(this);
            // Removal completed: destroy this material object
            Destroy(this.gameObject);
        }
    }
}
