
using UnityEngine;

public class B_T_ZoneSpinWheel : B_Tower
{
	[Header("Reference Rotation")]
	[Tooltip("Transform that will be rotated around its Y axis as the reference center. If left null, defaults to this GameObject's transform.")]
	[SerializeField]
	protected Transform referenceRotateCenter;

	[Tooltip("Reference rotation speed in degrees per second.")]
	[SerializeField]
	protected float referenceRotationSpeed = 90f;

	[Tooltip("When true the reference rotation will move clockwise (looking down the Y axis). When false it will rotate counter-clockwise.")]
	[SerializeField]
	protected bool referenceClockwise = true;

	private void Reset()
	{
		if (referenceRotateCenter == null)
			referenceRotateCenter = this.transform;
	}

	protected override void Update()
	{
		// Preserve base class Update behaviour
		base.Update();
		UpdateReferenceRotation();
	}

	private void UpdateReferenceRotation()
	{
		if (referenceRotateCenter == null) return;
		// Require power on from B_Tower to rotate
		if (!IsPowerOn) return;

		// Clockwise when looking down (from above) is negative Y rotation in Unity
		float dir = referenceClockwise ? -1f : 1f;
		float delta = referenceRotationSpeed * dir * Time.deltaTime;
		referenceRotateCenter.Rotate(0f, delta, 0f, Space.Self);
	}

	// Fields are exposed as protected [SerializeField] so they can be edited
	// directly in the Inspector by designers and used by derived classes.
}
