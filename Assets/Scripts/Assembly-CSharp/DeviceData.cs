using VG.Utilites;

public static class DeviceData
{
	private const int DEFAULT_GRAVITY = 5;

	private const int DEFAULT_BLOWFORCE = 5;

	private const int DEFAULT_SLOWMO = 5;

	private const int DEFAULT_FLEXIBILITY = 5;

	public static PlayerPrefInt Gravity { get; }

	public static PlayerPrefInt BlowForce { get; }

	public static PlayerPrefInt SlowMo { get; }

	public static PlayerPrefInt Flexibility { get; }

	public static PlayerPrefInt PrecisePhysics { get; }

	public static PlayerPrefInt Particles { get; }

	public static PlayerPrefInt Sounds { get; }

	public static PlayerPrefInt Music { get; }

	public static PlayerPrefInt JoystickPosition { get; }

	static DeviceData()
	{
		PlayerPrefInt playerPrefInt = new PlayerPrefInt("Gravity", 5);
		Gravity = playerPrefInt;
		PlayerPrefInt playerPrefInt2 = new PlayerPrefInt("Blow", 5);
		BlowForce = playerPrefInt2;
		PlayerPrefInt playerPrefInt3 = new PlayerPrefInt("Slowmo", 5);
		SlowMo = playerPrefInt3;
		PlayerPrefInt playerPrefInt4 = new PlayerPrefInt("Flex", 5);
		Flexibility = playerPrefInt4;
		PlayerPrefInt playerPrefInt5 = new PlayerPrefInt("Physics", 1);
		PrecisePhysics = playerPrefInt5;
		PlayerPrefInt playerPrefInt6 = new PlayerPrefInt("Particles", 1);
		Particles = playerPrefInt6;
		PlayerPrefInt playerPrefInt7 = new PlayerPrefInt("Sounds", 1);
		Sounds = playerPrefInt7;
		PlayerPrefInt playerPrefInt8 = new PlayerPrefInt("Music", 1);
		Music = playerPrefInt8;
		PlayerPrefInt playerPrefInt9 = new PlayerPrefInt("Joystick Position", 1);
		JoystickPosition = playerPrefInt9;
	}
}
