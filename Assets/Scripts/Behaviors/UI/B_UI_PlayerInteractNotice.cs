using UnityEngine;
using TMPro;

public class B_UI_PlayerInteractNotice : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI interactActionTMP;
    [SerializeField] private string originalTitleText = "[SPACE]";
    [SerializeField] private TextMeshProUGUI titleTMP;
    public TextMeshProUGUI InteractActionTMP { get => interactActionTMP; }
    [SerializeField] private PlayerToolState currentPlayerToolState;
    [SerializeField] private GameObject currentInteractObject;

    public void CurrentPlayerToolStateSet(PlayerToolState newState, GameObject newObj)
    {
        currentPlayerToolState = newState;
        currentInteractObject = newObj;

        if (InteractActionTMP == null)
            return;

        switch (currentPlayerToolState)
        {
            case PlayerToolState.CARRY:
                // Only show MOVE when the interacted object is a movable tower
                if (newObj != null)
                {
                    var tower = newObj.GetComponent<B_Tower>();
                    if (tower != null && tower.IsMovable)
                    {
                        titleTMP.text = originalTitleText;
                        InteractActionTMP.text = "MOVE";
                    }
                    else
                    {
                        titleTMP.text = null;
                        InteractActionTMP.text = null;
                    }
                }
                else
                {
                    titleTMP.text = null;
                    InteractActionTMP.text = null;
                }
                break;
            case PlayerToolState.REPAIR:
                if (newObj != null)
                {
                    var tower = newObj.GetComponent<B_Tower>();
                    if (tower != null && tower.TowerCurrentHealth < tower.TowerMaxHealth)
                    {
                        titleTMP.text = originalTitleText;
                        InteractActionTMP.text = "REPAIR";
                    }
                    else
                    {
                        titleTMP.text = null;
                        InteractActionTMP.text = null;
                    }
                }
                else
                {
                    titleTMP.text = null;
                    InteractActionTMP.text = null;
                }
                break;
            case PlayerToolState.BUILD:
                titleTMP.text = null;
                InteractActionTMP.text = null;
                break;
            case PlayerToolState.REMOVE:
                if (newObj != null)
                {
                    var tower = newObj.GetComponent<B_Tower>();
                    if (tower != null)
                    {
                        titleTMP.text = originalTitleText;
                        InteractActionTMP.text = "REMOVE";
                    }
                    else
                    {
                        titleTMP.text = null;
                        InteractActionTMP.text = null;
                    }
                }
                else
                {
                    titleTMP.text = null;
                    InteractActionTMP.text = null;
                }
                break;
            default:
                titleTMP.text = null;
                InteractActionTMP.text = string.Empty;
                break;
        }
    }

}
