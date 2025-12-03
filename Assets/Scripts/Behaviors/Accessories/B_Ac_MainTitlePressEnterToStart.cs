using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class B_Ac_MainTitlePressEnterToStart : MonoBehaviour
{
	[Tooltip("Name of the scene to load when Enter is pressed.")]
	[SerializeField] private string nextSceneName = "";

	[Tooltip("Optional Input Action Reference for an 'enter' or 'submit' action. If assigned it will be used instead of polling the keyboard.")]
	[SerializeField] private InputActionReference enterAction;

	private void OnEnable()
	{
		if (enterAction != null && enterAction.action != null)
		{
			enterAction.action.Enable();
			enterAction.action.performed += OnEnterPerformed;
		}
	}

	private void OnDisable()
	{
		if (enterAction != null && enterAction.action != null)
		{
			enterAction.action.performed -= OnEnterPerformed;
			enterAction.action.Disable();
		}
	}

	private void Update()
	{
		// If no action reference assigned, fall back to polling the keyboard via the new Input System API
		if (enterAction == null)
		{
			var keyboard = Keyboard.current;
			if (keyboard == null) return;

			if (keyboard.enterKey.wasPressedThisFrame || (keyboard.numpadEnterKey != null && keyboard.numpadEnterKey.wasPressedThisFrame))
			{
				LoadNextScene();
			}
		}
	}

	private void OnEnterPerformed(InputAction.CallbackContext ctx)
	{
		if (ctx.performed)
			LoadNextScene();
	}

	private void LoadNextScene()
	{
		if (string.IsNullOrWhiteSpace(nextSceneName))
		{
			Debug.LogWarning($"[{nameof(B_Ac_MainTitlePressEnterToStart)}] nextSceneName is empty on GameObject '{gameObject.name}'. Assign a scene name in the inspector.");
			return;
		}

		SceneManager.LoadScene(nextSceneName);
	}
}
