
using System.Linq;
using UnityEngine;

public class B_Am_Track : B_Ammo
{
	[SerializeField] private float moveSpeed = 10f;
	[SerializeField] private float acquireRadius = 100f;

	private Transform currentTarget;
	private Rigidbody rb;

	void Awake()
	{
		rb = GetComponent<Rigidbody>();
		if (rb == null)
		{
			rb = gameObject.AddComponent<Rigidbody>();
		}
		rb.useGravity = false;
		rb.isKinematic = false;
	}

	void FixedUpdate()
	{
		// Attempt to acquire or validate target and move using Rigidbody in physics step
		bool movedToTarget = TrackClosestTarget(moveSpeed);

		// If no valid target, move forward using Rigidbody
		if (!movedToTarget)
		{
			Vector3 next = rb.position + transform.forward * (moveSpeed * Time.fixedDeltaTime);
			rb.MovePosition(next);
		}
	}

	/// <summary>
	/// Finds the closest allowed target (Player, Tower, Enemy) and moves towards it.
	/// Returns true if a target was acquired and movement towards it was performed.
	/// </summary>
	public bool TrackClosestTarget(float speed)
	{
		// If current target is invalid or too far, try reacquire
		if (currentTarget == null)
		{
			currentTarget = FindClosestAllowedTarget();
		}
		else
		{
			// If the target was destroyed or disabled, clear reference
			if (currentTarget.gameObject == null || !currentTarget.gameObject.activeInHierarchy)
			{
				currentTarget = null;
				return false;
			}
		}

		if (currentTarget == null) return false;

		// Move towards target position using Rigidbody when available
		Vector3 targetPos = currentTarget.position;
		Vector3 currentPos = rb != null ? rb.position : transform.position;
		Vector3 next = Vector3.MoveTowards(currentPos, targetPos, speed * Time.fixedDeltaTime);

		if (rb != null)
		{
			rb.MovePosition(next);
			Vector3 dir = (targetPos - next).normalized;
			if (dir.sqrMagnitude > 0f)
			{
				rb.MoveRotation(Quaternion.LookRotation(dir));
			}
		}
		else
		{
			transform.position = next;
			Vector3 dir = (targetPos - transform.position).normalized;
			if (dir.sqrMagnitude > 0f)
			{
				transform.rotation = Quaternion.LookRotation(dir);
			}
		}

		return true;
	}

	private Transform FindClosestAllowedTarget()
	{
		Transform best = null;
		float bestDistSqr = acquireRadius * acquireRadius;

		// Check Player targets
		if (targetType_List.Contains(AmmoTargetType.Player))
		{
			foreach (var p in FindObjectsByType<B_Player>(FindObjectsSortMode.None))
			{
				float d = (p.transform.position - transform.position).sqrMagnitude;
				if (d < bestDistSqr)
				{
					bestDistSqr = d;
					best = p.transform;
				}
			}
		}

		// Check Tower targets
		if (targetType_List.Contains(AmmoTargetType.Tower))
		{
			foreach (var t in FindObjectsByType<B_Tower>(FindObjectsSortMode.None))
			{
				// Skip owner tower to avoid immediate self-hit
				if (Owner != null && t.gameObject == Owner) continue;

				float d = (t.transform.position - transform.position).sqrMagnitude;
				if (d < bestDistSqr)
				{
					bestDistSqr = d;
					best = t.transform;
				}
			}
		}

		// Check Enemy targets
		if (targetType_List.Contains(AmmoTargetType.Enemy))
		{
			foreach (var e in FindObjectsByType<B_Enemy>(FindObjectsSortMode.None))
			{
				float d = (e.transform.position - transform.position).sqrMagnitude;
				if (d < bestDistSqr)
				{
					bestDistSqr = d;
					best = e.transform;
				}
			}
		}

		return best;
	}
}
