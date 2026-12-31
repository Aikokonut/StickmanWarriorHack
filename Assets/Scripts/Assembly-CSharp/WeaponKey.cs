using System.Collections.Generic;

public class WeaponKey
{
	public float Time { get; private set; }

	public List<WeaponPose> Poses { get; private set; }

	public object Additional { get; private set; }

	public WeaponKey(float time, IEnumerable<WeaponPose> poses, object additional)
	{
		Time = time;
		List<WeaponPose> list = new List<WeaponPose>(poses);
		Poses = list;
		Additional = additional;
	}
}
