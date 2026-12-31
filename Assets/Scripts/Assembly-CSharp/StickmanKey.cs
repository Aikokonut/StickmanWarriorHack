public class StickmanKey
{
	public float Time { get; private set; }

	public StickmanPose Pose { get; private set; }

	public StickmanKey(float time, StickmanPose pose)
	{
		Pose = pose;
		Time = time;
	}
}
