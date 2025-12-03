using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class UE_UI_PlayerBuildMenu : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private DSOF_ESOFBundle esofBundleDSOF;
	[HideIf(nameof(HideEsofFieldsInInspector))]
	[SerializeField] private ESOF_Player playerESOF;
	[HideIf(nameof(HideEsofFieldsInInspector))]
	[SerializeField] private ESOF_Tower towerESOF;
	private bool HideEsofFieldsInInspector => esofBundleDSOF != null;
	[SerializeField] private PSOF_Player playerPSOF;

	// Reference to build options data object
	[SerializeField, Tooltip("Reference to DSOF_BuildOptions ScriptableObject (assign in inspector)")] private DSOF_BuildOptions buildOptions;

	// Index used to pick which GameObject from the list will be sent to the event
	[SerializeField, Tooltip("Index into the GameObject list used when invoking the PlayerBuildOptionSelectEvent")] private int selectedIndex = 0;

	// List of candidate GameObjects to choose from. The target sent to the event is list[selectedIndex]
	[SerializeField] private List<GameObject> towerBuildOptionsPrefabList = new List<GameObject>();


	/// <summary>
	/// Public method to invoke the PlayerBuildOptionSelectEvent on the referenced ESOF_Player.
	/// It will pick the GameObject from the optionGameObjects array using selectedIndex.
	/// Safe-guards against null references and out-of-range indices.
	/// </summary>

	// On awake, populate the runtime list from the assigned DSOF_BuildOptions (if provided)
	private void Awake()
	{
		if (esofBundleDSOF != null)
		{
			ESOFSetUp();
		}

		if (buildOptions != null)
		{
			// Defensive copy: if the source list is null just create an empty list
			var source = buildOptions.TowerBuildOptionsPrefabList;
			if (source != null)
			{
				// Copy to avoid accidental shared-list modifications in inspector/runtime
				towerBuildOptionsPrefabList = new List<GameObject>(source);
			}
			else
			{
				towerBuildOptionsPrefabList = new List<GameObject>();
			}
		}
	}

	/// <summary>
	/// Public method to invoke the PlayerBuildOptionSelectEvent on the referenced ESOF_Player.
	/// It will pick the GameObject from the optionGameObjects array using the provided index.
	/// Safe-guards against null references and out-of-range indices.
	/// </summary>
	public void InvokePlayerBuildOptionSelect(int index)
	{
		if (playerESOF == null)
		{
			Debug.LogWarning("[B_Ac_PlayerBuildMenuButtonUnityEvents] playerESOF is null. Assign an ESOF_Player in the inspector.");
			return;
		}

		if (towerBuildOptionsPrefabList == null || towerBuildOptionsPrefabList.Count == 0)
		{
			Debug.LogWarning("[B_Ac_PlayerBuildMenuButtonUnityEvents] optionGameObjects is empty or null. Assign at least one GameObject in the inspector.");
			return;
		}

		if (index < 0 || index >= towerBuildOptionsPrefabList.Count)
		{
			Debug.LogWarning($"[B_Ac_PlayerBuildMenuButtonUnityEvents] index ({index}) is out of range (0..{towerBuildOptionsPrefabList.Count - 1}).");
			return;
		}

		GameObject target = towerBuildOptionsPrefabList[index];
		if (target == null)
		{
			Debug.LogWarning($"[B_Ac_PlayerBuildMenuButtonUnityEvents] optionGameObjects[{index}] is null.");
			return;
		}

		// Resolve the simple B_Tower instance once, then pass that into the tower event
		B_Tower selectedTower = towerBuildOptionsPrefabList[index]?.GetComponent<B_TowerMaterial>()?.TowerPrefab?.GetComponent<B_Tower>();

		if (towerESOF != null)
		{
			towerESOF.TowerBuildOptionAccessibilityCheckRequestEvent?.Invoke(selectedTower, this.gameObject, towerBuildOptionsPrefabList[index]);
		}
		
	}

	// Invoke on enable/disable as requested
	private void OnEnable()
	{

        if (playerESOF != null)
        {
            
            if (playerPSOF == null)
            {
                playerESOF.PSOFResponseSendEvent += OnPSOFResponseSendEvent;
                playerESOF.PSOFRequestEvent?.Invoke();
            }
            
        }

		if (towerESOF != null)
		{
			towerESOF.TowerBuildOptionAccessibilityCheckResponseEvent += OnTowerBuildOptionAccessibilityCheckResponse;
		}
	}

	private void OnDisable()
	{

        if (playerESOF != null)
        {
            if (playerPSOF == null)
            {
                playerESOF.PSOFResponseSendEvent -= OnPSOFResponseSendEvent;
            }
        }

		if (towerESOF != null)
		{
			towerESOF.TowerBuildOptionAccessibilityCheckResponseEvent -= OnTowerBuildOptionAccessibilityCheckResponse;
		}
	}

    private void OnPSOFResponseSendEvent(PSOF_Player psofPlayer)
    {
        playerPSOF = psofPlayer;
    }

	private void OnTowerBuildOptionAccessibilityCheckResponse(B_Tower tower, GameObject requester, GameObject requestTowerMaterialObj, bool isAccessible)
	{
		if (requester != this.gameObject) return;
		if (isAccessible)
		{
			playerESOF.PlayerBuildOptionSelectEvent?.Invoke(requestTowerMaterialObj);
		}
	}

	private void ESOFSetUp()
    {
        if (playerESOF == null)
		{
			playerESOF = esofBundleDSOF.PlayerEventSOFile;
		}

		if (towerESOF == null)
		{
			towerESOF = esofBundleDSOF.TowerEventSOFile;
		}
    }
}
