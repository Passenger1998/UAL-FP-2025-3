using UnityEngine;

public class B_Am_FixedSlow : B_Ammo
{
	[SerializeField] protected float slowAmount = 0.5f;
	protected virtual void Update()
	{
		SyncScaleWithOwnerRange();
	}

	/// <summary>
	/// If the ammo's owner is a `B_T_AutoSlow`, ensure this object's local
	/// scale X and Z match the owner's `Range` value.
	/// </summary>
	protected virtual void SyncScaleWithOwnerRange()
	{
		if (Owner == null) return;

		B_T_AutoSlow ownerTower = Owner.GetComponent<B_T_AutoSlow>();
		if (ownerTower == null) return;

		float desired = ownerTower.Range;
		Vector3 ls = transform.localScale;

		if (!Mathf.Approximately(ls.x, desired) || !Mathf.Approximately(ls.z, desired))
		{
			ls.x = desired;
			ls.z = desired;
			transform.localScale = ls;
		}
	}

    protected override void AddSpecialEffect(AmmoTargetType ammoTargetType, GameObject target)
    {
		effectEventSOFile?.SlowDownEffectEvent?.Invoke(target, slowAmount);
		
		switch (ammoTargetType)
		{
			case AmmoTargetType.Player:
				break;
			case AmmoTargetType.Tower:
				break;
			case AmmoTargetType.Enemy:
				break;
			default:
				break;
		}
    }
}
