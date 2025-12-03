using UnityEngine;
using TMPro;

public class B_UI_TowerInformationDisplay : MonoBehaviour
{
    [SerializeField] private B_Tower towerToDisplay;
    [SerializeField] private ESOF_Tower towerEventSOFile;
    [SerializeField] private PSOF_Tower psofTowerInstance;

    [SerializeField] private GameObject displayOuterBorder;
    public GameObject DisplayOuterBorder => displayOuterBorder;
    [SerializeField] private TextMeshProUGUI towerHealthBarTMP;
    public TextMeshProUGUI TowerHealthBarTMP => towerHealthBarTMP;
    [SerializeField] private TextMeshProUGUI towerEnergyBarTMP;
    public TextMeshProUGUI TowerEnergyBarTMP => towerEnergyBarTMP;

    public virtual void OnEnableManual()
    {
        if (towerEventSOFile != null)
        {
            towerEventSOFile.PSOFResponseSendEvent += OnTowerParameterSOFileResponse;
            if (psofTowerInstance == null)
            {   
                towerEventSOFile.PSOFRequestEvent?.Invoke(towerToDisplay);
            }
            
        }
    }

    protected virtual void OnDisable()
    {
        if (towerEventSOFile != null)
        {
            towerEventSOFile.PSOFResponseSendEvent -= OnTowerParameterSOFileResponse;
        }
    }

    private void Start()
    {
    }

    public void TowerToDisplaySet(B_Tower tower)
    {
        towerToDisplay = tower;
    }

    private void OnTowerParameterSOFileResponse(PSOF_Tower psofTower)
    {
        if (psofTower.LinkedTower != towerToDisplay) return;
        psofTowerInstance = psofTower;

        if (towerToDisplay != null && psofTowerInstance != null)
        {
            B_UI_TBB_TowerHealth towerhealth = towerHealthBarTMP.gameObject.GetComponent<B_UI_TBB_TowerHealth>();
            if (towerhealth != null)
            {
                towerhealth.TargetTowerSet(towerToDisplay);
                towerhealth.PSOFTowerSet(psofTowerInstance);
                
                //Debug.Log("Tower Health Bar initialized for tower: " + towerToDisplay.name);
            }

            B_UI_TBB_TowerEnergy towerenergy = towerEnergyBarTMP.gameObject.GetComponent<B_UI_TBB_TowerEnergy>();
            if (towerenergy != null)
            {
                towerenergy.TargetTowerSet(towerToDisplay);
                towerenergy.PSOFTowerSet(psofTowerInstance);
                
                //Debug.Log("Tower Energy Bar initialized for tower: " + towerToDisplay.name);
            }

            //Debug.Log("Tower Information Display initialized for tower: " + towerToDisplay.name);
        }
    }


}
