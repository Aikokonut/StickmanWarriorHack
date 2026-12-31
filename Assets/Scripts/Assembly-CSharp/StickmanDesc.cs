using UnityEngine;

public class StickmanDesc
{
	public StickmanType Type { get; set; }

	public Vector2 Position { get; set; }

	public WeaponType LeftWeapon { get; set; }

	public WeaponType RightWeapon { get; set; }

	public float HealthModifier { get; set; }

	public StickmanDesc()
	{
		HealthModifier = 1f;
		LeftWeapon = WeaponType.None;
		RightWeapon = WeaponType.None;
	}
}
