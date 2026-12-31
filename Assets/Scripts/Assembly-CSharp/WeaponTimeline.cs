using System.Collections.Generic;

public class WeaponTimeline
{
	public WeaponType WeaponType { get; private set; }

	public List<WeaponKey> Keys { get; private set; }

	public WeaponTimeline(WeaponType type)
	{
		WeaponType = type;
		List<WeaponKey> list = new List<WeaponKey>();
		Keys = list;
	}
}
