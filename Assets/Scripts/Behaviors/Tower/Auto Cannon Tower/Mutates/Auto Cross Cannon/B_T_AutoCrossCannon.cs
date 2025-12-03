using UnityEngine;

public class B_T_AutoCrossCannon : B_T_AutoCannon
{
    [SerializeField] protected Transform muzzleTrans2; // second spawn point for dual firing
    [SerializeField] protected Transform muzzleTrans3; // third spawn point for triple firing
    [SerializeField] protected Transform muzzleTrans4; // fourth spawn point for quadruple firing

	protected override void OnTowerFireEvent(B_Tower tower)
	{
        if (tower == this && ammunitionPrefab != null && canonObj != null)
        {
            // Instantiate ammunition at spawn transform (fallback to canonObj if not set)
            Transform spawn1 = (ammoSpawnTransform != null) ? ammoSpawnTransform : canonObj.transform;
            Transform spawn2 = (muzzleTrans2 != null) ? muzzleTrans2 : canonObj.transform;
            Transform spawn3 = (muzzleTrans3 != null) ? muzzleTrans3 : canonObj.transform;
            Transform spawn4 = (muzzleTrans4 != null) ? muzzleTrans4 : canonObj.transform;
            if (spawn1 == null) spawn1 = this.transform;
            if (spawn2 == null) spawn2 = this.transform;
            if (spawn3 == null) spawn3 = this.transform;
            if (spawn4 == null) spawn4 = this.transform;
            GameObject ammunitionInstance1 = Instantiate(ammunitionPrefab, spawn1.position, spawn1.rotation);
            GameObject ammunitionInstance2 = Instantiate(ammunitionPrefab, spawn2.position, spawn2.rotation);
            GameObject ammunitionInstance3 = Instantiate(ammunitionPrefab, spawn3.position, spawn3.rotation);
            GameObject ammunitionInstance4 = Instantiate(ammunitionPrefab, spawn4.position, spawn4.rotation);
            
            // Add to ammunition list and record creation time
            ammunitionInstance_List.Add(ammunitionInstance1);
            ammunitionInstance_List.Add(ammunitionInstance2);
            ammunitionInstance_List.Add(ammunitionInstance3);
            ammunitionInstance_List.Add(ammunitionInstance4);
            ammunitionCreationTimes[ammunitionInstance1] = Time.time;
            ammunitionCreationTimes[ammunitionInstance2] = Time.time;
            ammunitionCreationTimes[ammunitionInstance3] = Time.time;
            ammunitionCreationTimes[ammunitionInstance4] = Time.time;
            
            // Get rigidbody component and add force
            Rigidbody ammoRb1 = ammunitionInstance1.GetComponent<Rigidbody>();
            Rigidbody ammoRb2 = ammunitionInstance2.GetComponent<Rigidbody>();
            Rigidbody ammoRb3 = ammunitionInstance3.GetComponent<Rigidbody>();
            Rigidbody ammoRb4 = ammunitionInstance4.GetComponent<Rigidbody>();
            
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
            
            if (ammoRb3 != null)
            {
                Vector3 forceDirection = spawn3.forward;
                ammoRb3.AddForce(forceDirection * fireForce);
            }

            if (ammoRb4 != null)
            {
                Vector3 forceDirection = spawn4.forward;
                ammoRb4.AddForce(forceDirection * fireForce);
            }
            //Debug.Log($"[B_T_AutoCanon] Ammunition fired from {gameObject.name}");
        }
    }
}
