using VG.Utilites;

public class RPGWeaponDesc
{
	private readonly int _cost;

	private readonly int _levelCostStep;

	private readonly int _damage;

	private readonly int _levelStepDamage;

	public string Name { get; private set; }

	public WeaponType Type { get; private set; }

	public bool IsDouble { get; private set; }

	public int MaxLevel { get; private set; }

	public RPGWeaponDesc(string name, WeaponType type, bool isDouble, int cost, int maxLevel, int levelCostStep, int damage, int levelStepDamage)
	{
		Name = name;
		Type = type;
		IsDouble = isDouble;
		MaxLevel = maxLevel;
		_cost = cost;
		_levelCostStep = levelCostStep;
		_damage = damage;
		_levelStepDamage = levelStepDamage;
	}

	public int GetCurrentDamage()
	{
		int weaponLevel = BaseGameData<PlayerData>.Cached.GetWeaponLevel(Name);
		int damage = _damage;
		int num = weaponLevel + -1;
		int num2 = ((weaponLevel >= 1) ? (_levelStepDamage * num) : 0);
		return num2 + damage;
	}

	public int GetCurrentCost()
	{
		int weaponLevel = BaseGameData<PlayerData>.Cached.GetWeaponLevel(Name);
		if (weaponLevel > 0)
		{
			return _levelCostStep * weaponLevel;
		}
		return _cost;
	}
}
