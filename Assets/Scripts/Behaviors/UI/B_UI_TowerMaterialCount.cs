using UnityEngine;
using TMPro;

public class B_UI_TowerMaterialCount : MonoBehaviour
{
    [SerializeField] protected ESOF_Player playerESOF;
	[SerializeField] protected PSOF_Player playerPSOF;
	[Header("UI References")]
	[SerializeField] private TextMeshProUGUI materialCountTMP;

    private void OnEnable()
    {
        if (playerESOF != null)
        {

            playerESOF.PSOFResponseSendEvent += OnPSOFResponseSend;
            
        }
    }

    private void OnDisable()
    {
        if (playerESOF != null)
        {

            playerESOF.PSOFResponseSendEvent -= OnPSOFResponseSend;
            
        }
    }

    private void Awake()
    {
        if (playerESOF != null)
        {

            if (playerPSOF == null)
            {
                playerESOF.PSOFRequestEvent?.Invoke();
            }
            
        }
    }

    private void Update()
    {
        if (materialCountTMP == null) return;

        int count = 0;
        if (playerPSOF != null)
        {
            // Use the PSOF_Player parameter object for the current build material count
            count = playerPSOF.PlayerBuildMaterialCount;
        }

        materialCountTMP.text = count.ToString();
    }

    private void OnPSOFResponseSend(PSOF_Player psof_Player)
    {
        playerPSOF = psof_Player;
    }
}
