using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using Sirenix.OdinInspector;

public class M_TowerBuildAccess : MonoBehaviour
{
    private bool HideEsofFieldsInInspector => esofBundleDSOF != null;
    [SerializeField] private DSOF_ESOFBundle esofBundleDSOF;
    [HideIf(nameof(HideEsofFieldsInInspector))]
    [SerializeField] private ESOF_Tower towerESOF;
    [SerializeField] private DSOF_BuildOptions dSOF_BuildOptions;
    [SerializeField] private List<BuildOptionAccessStatus> buildOptionAccessStatusesList = new List<BuildOptionAccessStatus>();
    [SerializeField] private bool isSetAllAccessible = false;
    private void OnEnable()
    {
        EOSFInitialize();
        InitializeBuildOptionAccessStatuses(isSetAllAccessible);
        if (towerESOF != null)
        {
            towerESOF.TowerBuildOptionAccessibilityCheckRequestEvent += OnTowerBuildOptionAccessibilityCheckRequest;
            towerESOF.TowerRemovedEvent += OnTowerRemoved;
        }
    }

    private void OnDisable()
    {
        if (towerESOF != null)
        {
            towerESOF.TowerBuildOptionAccessibilityCheckRequestEvent -= OnTowerBuildOptionAccessibilityCheckRequest;
            towerESOF.TowerRemovedEvent -= OnTowerRemoved;
        }
    }

    private void InitializeBuildOptionAccessStatuses(bool issetallaccessible)
    {
        buildOptionAccessStatusesList.Clear();
        foreach (GameObject buildoption in dSOF_BuildOptions.TowerBuildOptionsPrefabList)
        {
            if (buildoption != null)
            {
                B_TowerMaterial towerMaterial = buildoption.GetComponent<B_TowerMaterial>();
                if (towerMaterial != null)
                {
                    B_Tower towerScript = towerMaterial.TowerPrefab.GetComponent<B_Tower>();
                    if (towerScript != null)
                    {
                        BuildOptionAccessStatus status = new BuildOptionAccessStatus
                        {
                            TowerScript = towerScript,
                            IsAccessible = false
                        };
                        buildOptionAccessStatusesList.Add(status);
                    }
                }
            }
        }

        if (issetallaccessible)
        {
            for (int i = 0; i < buildOptionAccessStatusesList.Count; i++)
            {
                BuildOptionAccessStatus s = buildOptionAccessStatusesList[i];
                s.IsAccessible = true;
                buildOptionAccessStatusesList[i] = s;
            }
        }
    }

    private void OnTowerBuildOptionAccessibilityCheckRequest(B_Tower requestedTower, GameObject requester, GameObject requestTowerMaterialObj)
    {
        bool result = buildOptionAccessStatusesList.Any(m => (m.TowerScript == requestedTower && m.IsAccessible));
        towerESOF.TowerBuildOptionAccessibilityCheckResponseEvent?.Invoke(requestedTower, requester, requestTowerMaterialObj, result);
    }

    private void OnTowerRemoved(B_Tower removedTower)
    {   
        int idx = buildOptionAccessStatusesList.FindIndex(m => m.TowerScript.GetType() == removedTower.GetType() && m.IsAccessible == false);
        
        //Debug.Log(idx);
        
        if (idx > -1 && buildOptionAccessStatusesList.Count > 0)
        {
            BuildOptionAccessStatus s = buildOptionAccessStatusesList[idx];
            s.IsAccessible = true;
            buildOptionAccessStatusesList[idx] = s;
        }
    }

    private void EOSFInitialize()
    {
        if (esofBundleDSOF != null)
        {
            if (towerESOF == null)
            {
                towerESOF = esofBundleDSOF.TowerEventSOFile;
            }
        }
    }
}
