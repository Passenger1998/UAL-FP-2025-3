using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

using System.Reflection;

public enum AmmoTargetType
{
    Player,
    Tower,
    Enemy
}

public class B_Ammo : MonoBehaviour
{
    [FoldoutGroup("General Settings", expanded: true)]
    [SerializeField] protected DSOF_ESOFBundle esofBundle;

    [FoldoutGroup("General Settings", expanded: true)]
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Player playerEventSOFile;
    [FoldoutGroup("General Settings", expanded: true)]
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Tower towerEventSOFile;
    [FoldoutGroup("General Settings", expanded: true)]
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Enemy enemyEventSOFile;
    [FoldoutGroup("General Settings", expanded: true)]
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] protected ESOF_Effect effectEventSOFile;


    // When an ESOF bundle is assigned, hide the individual ESOF references
    // in the inspector to encourage using the bundle instead.
    protected bool HideEsofFieldsInInspector => esofBundle != null;
    [SerializeField] protected List<AmmoTargetType> targetType_List = new List<AmmoTargetType>();
    [SerializeField] protected bool isPenetratable;
    [SerializeField] protected float healthChange;
    public float HealthChange { get { return healthChange; } }
    [SerializeField] protected GameObject owner;
    public GameObject Owner { get { return owner; } }

    public virtual void OwnerSetup(GameObject ownerObj)
    {
        owner = ownerObj;
    }

    protected virtual void OnEnable()
    {
        if (esofBundle != null)
        {
            AssignEsofReferencesFromBundleSimple();
        }
    }

    protected virtual void OnTriggerEnter(Collider col)
    {
        GameObject hitObject = col.gameObject;

        // Check if the hit object is a Player
        B_Player playerComponent = hitObject.GetComponent<B_Player>();
        if (playerComponent != null && targetType_List.Contains(AmmoTargetType.Player))
        {
            playerEventSOFile?.PlayerReceiveAmmoEvent?.Invoke(this.gameObject,playerComponent, this);
            AddSpecialEffect(AmmoTargetType.Player, hitObject);
            // Handle player hit logic here if needed
            // Destroy the ammo only if it's not penetratable
            if (!isPenetratable)
            {
                StartCoroutine(DelayedDestroy());
                return;
            }
            // else
            // {
            //     Destroy(gameObject);
            //     return;
            // }
        }

        // Check if the hit object is a Tower
        B_Tower towerComponent = hitObject.GetComponent<B_Tower>();
        // Only process tower hits if this ammo is allowed to target towers
        // and the detected tower is NOT the ammo owner (avoid friendly-fire on owner)
        if (towerComponent != null && targetType_List.Contains(AmmoTargetType.Tower) && towerComponent.gameObject != owner)
        {
            //Debug.Log(1);
            towerEventSOFile?.TowerReceiveAmmoEvent?.Invoke(towerComponent, this);
            AddSpecialEffect(AmmoTargetType.Tower, hitObject);
            //Debug.Log($"[B_Ammo] Ammo hit tower: {towerComponent.gameObject.name}");
            // Handle tower hit logic here if needed
            // Destroy the ammo only if it's not penetratable
            if (!isPenetratable)
            {
                StartCoroutine(DelayedDestroy());
                return;
            }
            // else
            // {
            //     Destroy(gameObject);
            //     return;
            // }
        }

        // Check if the hit object is an Enemy
        B_Enemy enemyComponent = hitObject.GetComponent<B_Enemy>();
        if (enemyComponent != null && targetType_List.Contains(AmmoTargetType.Enemy))
        {
            // Invoke enemy event from reference
            enemyEventSOFile?.EnemyReceiveAmmoEvent?.Invoke(enemyComponent, this);
            AddSpecialEffect(AmmoTargetType.Enemy, hitObject);
            //Debug.Log($"[B_Ammo] Ammo hit enemy: {enemyComponent.gameObject.name}");
            // Destroy the ammo only if it's not penetratable
            // Use delayed destruction to ensure all event listeners complete
            if (!isPenetratable)
            {
                StartCoroutine(DelayedDestroy());
                return;
            }
            // else
            // {
            //     Destroy(gameObject);
            //     return;
            // }
        }
    }

    protected virtual IEnumerator DelayedDestroy()
    {
        // Wait for end of frame to ensure all event processing is complete
        yield return new WaitForEndOfFrame();
        Destroy(gameObject);
    }

    public virtual void HealthChangeSetup(float healthChangeValue)
    {
        healthChange = healthChangeValue;
    }

    // Simple explicit assignment helper: assigns local ESOF references from
    // corresponding properties on the configured `esofBundle` when present.
    protected void AssignEsofReferencesFromBundleSimple()
    {
        if (esofBundle == null) return;

        if (playerEventSOFile == null && esofBundle.PlayerEventSOFile != null)
        {
            playerEventSOFile = esofBundle.PlayerEventSOFile;
        }

        if (towerEventSOFile == null && esofBundle.TowerEventSOFile != null)
        {
            towerEventSOFile = esofBundle.TowerEventSOFile;
        }

        if (enemyEventSOFile == null && esofBundle.EnemyEventSOFile != null)
        {
            enemyEventSOFile = esofBundle.EnemyEventSOFile;
        }

        if (effectEventSOFile == null && esofBundle.EffectEventSOFile != null)
        {
            effectEventSOFile = esofBundle.EffectEventSOFile;
        }
    }

    protected virtual void AddSpecialEffect(AmmoTargetType ammoTargetType, GameObject target)
    {
        
    }




}
