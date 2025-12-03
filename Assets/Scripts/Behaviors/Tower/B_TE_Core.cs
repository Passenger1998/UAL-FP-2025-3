using UnityEngine;

public class B_TE_Core : B_TowerExpression
{
	[Header("Core Rotation")]
	[Tooltip("Reference to the internal core GameObject to rotate")]
	[SerializeField] private GameObject coreInternalObj;

	[Tooltip("Per-axis rotation direction (degrees per second multiplier). Use negative values to invert an axis.")]
	[SerializeField] private Vector3 rotationDirection = new Vector3(1f, 1f, 1f);

	[Tooltip("Rotation speed multiplier applied to the rotation direction")]
	[SerializeField] private float rotationSpeed = 30f;

	[Tooltip("If true, rotate in local space; otherwise rotate in world space")]
	[SerializeField] private bool useLocalSpace = true;

	protected override void Update()
	{
        base.Update();
		RotateCoreInternal();
	}

	// Public method separated from Update so it can be called from other scripts or animation events.
	public void RotateCoreInternal()
	{
		if (coreInternalObj == null)
			return;

		Vector3 delta = rotationDirection * rotationSpeed * Time.deltaTime;

		if (useLocalSpace)
			coreInternalObj.transform.Rotate(delta, Space.Self);
		else
			coreInternalObj.transform.Rotate(delta, Space.World);
	}

	// Small helpers for runtime assignment if needed
	public void SetCoreInternal(GameObject obj) => coreInternalObj = obj;
	public void SetRotationDirection(Vector3 dir) => rotationDirection = dir;
	public void SetRotationSpeed(float speed) => rotationSpeed = speed;
}
