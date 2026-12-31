using System.Collections.Generic;
using UnityEngine;

public class ComplexWeapon : BaseWeapon
{
	public WeaponPart[] Damagables;

	protected override void Awake()
	{
		base.Awake();
		for (int i = 0; i < Damagables.Length; i++)
		{
			Damagables[i].Parent = this;
			_parts.Add(Damagables[i].transform);
		}
		WeaponBodyToSet = Damagables[0].GetComponent<Rigidbody>();
	}

	public void ProcessOnCollision(Collision collision, Rigidbody weaponBody)
	{
		Process(collision, weaponBody);
	}

	public override void SetToStickman(Stickman stickman, StickmanPart part)
	{
		base.SetToStickman(stickman, part);
		if (Stickman == null || Stickman.CurrentHealth < 1)
		{
			return;
		}
		Collider[] componentsInChildren = Stickman.GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			for (int j = 0; j < Damagables.Length; j++)
			{
				Physics.IgnoreCollision(componentsInChildren[i], Damagables[j].GetComponent<Collider>(), ignore: true);
			}
		}
	}

	public override void Release()
	{
		if (Stickman != null)
		{
			Collider[] componentsInChildren = Stickman.GetComponentsInChildren<Collider>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				for (int j = 0; j < Damagables.Length; j++)
				{
					EnableCollision(componentsInChildren[i], Damagables[j].GetComponent<Collider>(), 1f);
				}
			}
		}
		base.Release();
	}
}
