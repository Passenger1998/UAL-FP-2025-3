using UnityEngine;

public class B_Ac_PressGateStartEnemyWave : MonoBehaviour
{
	[Header("Button & Item References")]
	[SerializeField] protected B_PII_Button referenceButton;
	[SerializeField] protected ESOF_Item itemEventSOFile;
    [SerializeField] protected ESOF_Scene sceneEventSOFile;
	[SerializeField] protected B_Ac_EnemySpawn enemySpawnBehavior;

	// NOTE: The fields above are intentionally left as references only.
	// Subscribe/unsubscribe to the ESOF_Item events in OnEnable/OnDisable
	// and implement response methods as needed.

	protected virtual void OnEnable()
	{
		if (itemEventSOFile != null)
		{
			itemEventSOFile.ButtonGetToggledEvent += OnButtonGetToggled;
		}
	}

	protected virtual void OnDisable()
	{
		if (itemEventSOFile != null)
		{
			itemEventSOFile.ButtonGetToggledEvent -= OnButtonGetToggled;
		}
	}

	// Empty response method for the ButtonGetToggledEvent.
	// Signature matches: Action<B_PlayerInteractiveItem, bool>
	protected virtual void OnButtonGetToggled(B_PlayerInteractiveItem button, bool isOn)
	{
		// Only respond when the event comes from our configured referenceButton
		if (button == referenceButton && isOn)
		{
			if (sceneEventSOFile != null)
			{
				sceneEventSOFile.EnemyWaveStartEvent?.Invoke(enemySpawnBehavior);
                Debug.Log("EnemyWaveStartEvent invoked from B_Ac_PressGateStartEnemyWave.");
			}
		}
	}
}
