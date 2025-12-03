using UnityEngine;

public class B_T_AutoDualCannon : B_T_AutoCannon
{
	[SerializeField] protected Transform extraAmmoSpawnTransform; // second spawn point for dual firing

	protected override void OnTowerFireEvent(B_Tower tower)
	{
        if (tower == this && ammunitionPrefab != null && canonObj != null)
        {
            // Instantiate ammunition at spawn transform (fallback to canonObj if not set)
            Transform spawn1 = (ammoSpawnTransform != null) ? ammoSpawnTransform : canonObj.transform;
            Transform spawn2 = (extraAmmoSpawnTransform != null) ? extraAmmoSpawnTransform : canonObj.transform;
            if (spawn1 == null) spawn1 = this.transform;
            if (spawn2 == null) spawn2 = this.transform;
            GameObject ammunitionInstance1 = Instantiate(ammunitionPrefab, spawn1.position, spawn1.rotation);
            GameObject ammunitionInstance2 = Instantiate(ammunitionPrefab, spawn2.position, spawn2.rotation);
            
            // Add to ammunition list and record creation time
            ammunitionInstance_List.Add(ammunitionInstance1);
            ammunitionInstance_List.Add(ammunitionInstance2);
            ammunitionCreationTimes[ammunitionInstance1] = Time.time;
            ammunitionCreationTimes[ammunitionInstance2] = Time.time;
            
            // Get rigidbody component and add force
            Rigidbody ammoRb1 = ammunitionInstance1.GetComponent<Rigidbody>();
            Rigidbody ammoRb2 = ammunitionInstance2.GetComponent<Rigidbody>();
            
            if (ammoRb1 != null)
            {
                Vector3 forceDirection = spawn1.forward;
                ammoRb1.AddForce(forceDirection * fireForce);
            }

            if (ammoRb2 != null)
            {
                Vector3 forceDirection = spawn2.forward;
                ammoRb2.AddForce(forceDirection * fireForce);
            }
            
            //Debug.Log($"[B_T_AutoCanon] Ammunition fired from {gameObject.name}");
        }
    }
}
