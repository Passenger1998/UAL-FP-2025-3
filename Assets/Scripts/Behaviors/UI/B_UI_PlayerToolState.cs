using UnityEngine;

public class B_UI_PlayerToolState : MonoBehaviour
{
	// Reference to the player event ScriptableObject
	[SerializeField] private ESOF_Player playerEventSOFile;
    [SerializeField] private PSOF_Player psofPlayerInstance;
    [Header("UI References - Player Tool State Select")]
    [SerializeField] private System.Collections.Generic.List<TMPro.TextMeshProUGUI> playerToolStateSelectTMPList;
    [SerializeField] private GameObject ToolSelectBackgroundObj;

    private void OnEnable()
    {
        if (playerEventSOFile != null)
        {
            playerEventSOFile.PSOFResponseSendEvent += OnPlayerParameterReceived;
            if (psofPlayerInstance == null)
            {
                playerEventSOFile.PSOFRequestEvent?.Invoke();
            }

            playerEventSOFile.PlayerToolStateChangedEvent += OnPlayerToolStateChanged;
        }

    }

    private void OnDisable()
    {
        if (playerEventSOFile != null)
        {
            playerEventSOFile.PSOFResponseSendEvent -= OnPlayerParameterReceived;
            playerEventSOFile.PlayerToolStateChangedEvent -= OnPlayerToolStateChanged;
        }
    }

	// Response method for playerEventSOFile.PlayerToolStateChangedEvent.
	// Left intentionally blank; implement behavior here when needed.
	public void OnPlayerToolStateChanged(PlayerToolState newState)
	{
        // Move the ToolSelectBackgroundObj to the corresponding TMP element
        if (psofPlayerInstance == null || playerToolStateSelectTMPList == null || playerToolStateSelectTMPList.Count == 0)
            return;

        var states = psofPlayerInstance.AvailableToolStates;
        if (states == null || states.Count == 0)
            return;

        // Find the index of the new state inside the available tool states
        int index = states.IndexOf(newState);
        if (index < 0)
            return;

        int maxToShow = 5; // match Display logic
        if (index >= maxToShow)
            return; // not currently shown in the limited display

        if (index >= playerToolStateSelectTMPList.Count)
            return;

        var targetTMP = playerToolStateSelectTMPList[index];
        if (targetTMP == null || ToolSelectBackgroundObj == null)
            return;

        // Try to align RectTransforms if possible (UI)
        var bgRect = ToolSelectBackgroundObj.GetComponent<RectTransform>();
        var targetRect = targetTMP.GetComponent<RectTransform>();
        if (bgRect != null && targetRect != null)
        {
            // Move background to the same world position as the target text element
            bgRect.position = targetRect.position;
        }
        else
        {
            // Fallback to transform position
            ToolSelectBackgroundObj.transform.position = targetTMP.transform.position;
        }
    }


    /// <summary>
    /// Populate the TMP list with enum names from the PSOF_Player availableToolStates.
    /// Shows up to the first 5 available tool states in order. Any extra TMP entries
    /// beyond the available states are set to "XXX".
    /// Safe to call when psofPlayerInstance is null (will set all entries to "XXX").
    /// </summary>
    private void UpdatePlayerToolStateSelectDisplay()
    {
        if (playerToolStateSelectTMPList == null || playerToolStateSelectTMPList.Count == 0)
            return;

        int maxToShow = 5;
        var states = psofPlayerInstance != null ? psofPlayerInstance.AvailableToolStates : null;

        for (int i = 0; i < playerToolStateSelectTMPList.Count; i++)
        {
            var tmp = playerToolStateSelectTMPList[i];
            if (tmp == null) continue;

            if (states != null && i < states.Count && i < maxToShow)
            {
                tmp.text = SplitOnCaps(states[i].ToString());
            }
            else
            {
                tmp.text = "XXX";
            }
        }
    }

        // Insert a newline before capital letters when previous char is lowercase or a digit.
    // Example: "HoldingRepairTool" -> "Holding\nRepair\nTool"
    private static string SplitOnCaps(string s)
    {
        if (string.IsNullOrEmpty(s)) return s;
        var sb = new System.Text.StringBuilder();
        sb.Append(s[0]);
        for (int i = 1; i < s.Length; i++)
        {
            char c = s[i];
            char prev = s[i - 1];
            if (char.IsUpper(c) && (char.IsLower(prev) || char.IsDigit(prev)))
            {
                sb.Append('\n');
            }
            sb.Append(c);
        }
        return sb.ToString();
    }

    private void OnPlayerParameterReceived(PSOF_Player psof_Player)
    {
        psofPlayerInstance = psof_Player;
        UpdatePlayerToolStateSelectDisplay();
    }
}
