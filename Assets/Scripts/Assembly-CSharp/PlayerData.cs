using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VG.Utilites;

[Serializable]
public class PlayerData : BaseGameData<PlayerData>
{
	private const int HEAD = 1;

	private const float HEIGHT = 15f;

	private const float THICKNESS = 1.25f;

	private const int POWER = 10;

	private const int HEALTH = 100;

	private const int SPEED = 1;

	private const int EXP = 100;

	private const string RPG_NONE_WEAPON = "None";

	private static int _time;

	private readonly List<List<bool[]>> _stars;

	private readonly List<List<bool[]>> _coopStars;

	private readonly Dictionary<string, int> _weapons = new Dictionary<string, int>();

	private readonly Dictionary<BoosterType, int> _boosters = new Dictionary<BoosterType, int>();

	public int PlayedTime { get; private set; }

	public int OpenedCampaign { get; set; }

	public int OpenedLevel { get; set; }

	public int OpenedCoopCampaign { get; set; }

	public int OpenedCoopLevel { get; set; }

	public int BestSingleEndless { get; set; }

	public int BestMultiEndless { get; set; }

	public int Money = 1000000000;
	public int RewardDay { get; set; }

	public bool WasReward { get; set; }

	public int LastLoginDay { get; set; }

	public int LastCampaign { get; set; }

	public int LastCoopCampaign { get; set; }

	public bool DontShowTutorial { get; set; }

	public int Head { get; private set; }

	public SerializableColor HeadColor { get; private set; }

	public SerializableColor BodyColor1 { get; private set; }

	public SerializableColor BodyColor2 { get; private set; }

	public SerializableColor LegsColor1 { get; set; }

	public SerializableColor LegsColor2 { get; private set; }

	public float Height { get; private set; }

	public float Thickness { get; private set; }

	public int Power { get; set; }

	public int Health { get; set; }

	public int Speed { get; set; }

	public int Crit { get; set; }

	public int Stunning { get; set; }

	public int Exp = 1000000000;

	public string RPGCurrentWeapon { get; set; }

	public int RPGOpenedLevel { get; set; }

	public int RPGLastLevel { get; set; }

	public int RPGRandomSeed { get; set; }

	public bool WasStarted { get; set; }

	public PlayerData()
	{
		__Rewind.Note("15 part(s) of this method were not recovered: Frame value used as data (%10473 Add); Frame value used as data (%10479 Add); Frame value used as data (%10638 Add); Frame value used as data (%10641 Add)");
		long num = 0L;
		_boosters.Add(BoosterType.Health, PlayerPrefs.GetInt("HealthBooster", 0));
		_boosters.Add(BoosterType.Strength, PlayerPrefs.GetInt("StrengthBooster", 0));
		_boosters.Add(BoosterType.Kill, PlayerPrefs.GetInt("KillBooster", 0));
		int num2 = 1;
		PlayerPrefInt playerPrefInt = new PlayerPrefInt("Opened Campaign");
		OpenedCampaign = playerPrefInt.Value;
		PlayerPrefInt playerPrefInt2 = new PlayerPrefInt("Opened Level");
		OpenedLevel = playerPrefInt2.Value;
		PlayerPrefInt playerPrefInt3 = new PlayerPrefInt("Opened Cooperative Campaign");
		OpenedCoopCampaign = playerPrefInt3.Value;
		PlayerPrefInt playerPrefInt4 = new PlayerPrefInt("Opened Cooperative Level");
		OpenedCoopLevel = playerPrefInt4.Value;
		PlayerPrefInt playerPrefInt5 = new PlayerPrefInt("Best Single Endless");
		BestSingleEndless = playerPrefInt5.Value;
		PlayerPrefInt playerPrefInt6 = new PlayerPrefInt("Best Multi Endless");
		BestMultiEndless = playerPrefInt6.Value;
		PlayerPrefInt playerPrefInt7 = new PlayerPrefInt("Money");
		// Money = playerPrefInt7.Value;
		Money = 1000000;
		playerPrefInt7.Value = Money;
		PlayerPrefInt playerPrefInt8 = new PlayerPrefInt("Reward Day");
		RewardDay = playerPrefInt8.Value;
		PlayerPrefBool playerPrefBool = new PlayerPrefBool("WasReward");
		WasReward = playerPrefBool.Value;
		PlayerPrefInt playerPrefInt9 = new PlayerPrefInt("Last Login");
		LastLoginDay = playerPrefInt9.Value;
		PlayerPrefInt playerPrefInt10 = new PlayerPrefInt("Last Campaign");
		LastCampaign = playerPrefInt10.Value;
		PlayerPrefInt playerPrefInt11 = new PlayerPrefInt("Last Cooperative Campaign");
		LastCoopCampaign = playerPrefInt11.Value;
		PlayerPrefBool playerPrefBool2 = new PlayerPrefBool("Dont Show Tutorial");
		DontShowTutorial = playerPrefBool2.Value;
		List<List<bool[]>> stars = new List<List<bool[]>>();
		_stars = stars;
		for (int i = 0; App.Campaigns.Count > i; i++)
		{
			List<List<bool[]>> stars2 = _stars;
			List<bool[]> item = new List<bool[]>();
			stars2.Add(item);
			int num3 = 0;
			while (App.Campaigns[i].Levels.Count > num3)
			{
				string source = PlayerPrefs.GetString($"LevelStars {i} {num3}", "000");
				_stars[i].Add(source.Select((char c) => c != '0').ToArray());
				num3++;
			}
		}
		List<List<bool[]>> coopStars = new List<List<bool[]>>();
		_coopStars = coopStars;
		for (int num5 = 0; App.CoopCampaigns.Count > num5; num5++)
		{
			List<List<bool[]>> coopStars2 = _coopStars;
			List<bool[]> item2 = new List<bool[]>();
			coopStars2.Add(item2);
			int num6 = 0;
			while (App.CoopCampaigns[num5].Levels.Count > num6)
			{
				string source2 = PlayerPrefs.GetString($"CoopLevelStars {num5} {num6}", "000");
				_coopStars[num5].Add(source2.Select((char c) => c != '0').ToArray());
				num6++;
			}
		}
		PlayerPrefInt playerPrefInt12 = new PlayerPrefInt("Head", 1);
		Head = playerPrefInt12.Value;
		Color defaultValue = new Color(1f, 1f, 1f);
		PlayerPrefColor playerPrefColor = new PlayerPrefColor("HeadColor", defaultValue);
		Color value = playerPrefColor.Value;
		HeadColor = new SerializableColor
		{
			R = value.r,
			G = value.g,
			B = value.b,
			A = value.a
		};
		Color defaultValue2 = new Color(1f, 1f, 1f);
		PlayerPrefColor playerPrefColor2 = new PlayerPrefColor("BodyColor1", defaultValue2);
		Color value2 = playerPrefColor2.Value;
		BodyColor1 = new SerializableColor
		{
			R = value2.r,
			G = value2.g,
			B = value2.b,
			A = value2.a
		};
		Color defaultValue3 = new Color(1f, 1f, 1f);
		PlayerPrefColor playerPrefColor3 = new PlayerPrefColor("BodyColor2", defaultValue3);
		Color value3 = playerPrefColor3.Value;
		BodyColor2 = new SerializableColor
		{
			R = value3.r,
			G = value3.g,
			B = value3.b,
			A = value3.a
		};
		Color defaultValue4 = new Color(1f, 1f, 1f);
		PlayerPrefColor playerPrefColor4 = new PlayerPrefColor("LegsColor1", defaultValue4);
		Color value4 = playerPrefColor4.Value;
		LegsColor1 = new SerializableColor
		{
			R = value4.r,
			G = value4.g,
			B = value4.b,
			A = value4.a
		};
		Color defaultValue5 = new Color(1f, 1f, 1f);
		PlayerPrefColor playerPrefColor5 = new PlayerPrefColor("LegsColor2", defaultValue5);
		Color value5 = playerPrefColor5.Value;
		LegsColor2 = new SerializableColor
		{
			R = value5.r,
			G = value5.g,
			B = value5.b,
			A = value5.a
		};
		PlayerPrefFloat playerPrefFloat = new PlayerPrefFloat("Height", 15f);
		Height = playerPrefFloat.Value;
		PlayerPrefFloat playerPrefFloat2 = new PlayerPrefFloat("Thickness", 1.25f);
		Thickness = playerPrefFloat2.Value;
		PlayerPrefInt playerPrefInt13 = new PlayerPrefInt("Power", 10);
		Power = playerPrefInt13.Value;
		PlayerPrefInt playerPrefInt14 = new PlayerPrefInt("Health", 100);
		Health = playerPrefInt14.Value;
		PlayerPrefInt playerPrefInt15 = new PlayerPrefInt("Speed", 1);
		Speed = playerPrefInt15.Value;
		PlayerPrefInt playerPrefInt16 = new PlayerPrefInt("Crit");
		Crit = playerPrefInt16.Value;
		PlayerPrefInt playerPrefInt17 = new PlayerPrefInt("Stunning");
		Stunning = playerPrefInt17.Value;
		PlayerPrefInt playerPrefInt18 = new PlayerPrefInt("Exp", 100);
		// Exp = playerPrefInt18.Value;
		Exp = 1000000000;
		playerPrefInt18.Value = Exp;
		PlayerPrefString playerPrefString = new PlayerPrefString("RPGCurrentWeapon", "None");
		RPGCurrentWeapon = playerPrefString.Value;
		PlayerPrefInt playerPrefInt19 = new PlayerPrefInt("RPGOpendLevel");
		RPGOpenedLevel = playerPrefInt19.Value;
		PlayerPrefInt playerPrefInt20 = new PlayerPrefInt("RPGLastLevel");
		RPGLastLevel = playerPrefInt20.Value;
		PlayerPrefInt playerPrefInt21 = new PlayerPrefInt("RPGRandomSeed");
		RPGRandomSeed = playerPrefInt21.Value;
		PlayerPrefBool playerPrefBool3 = new PlayerPrefBool("RPGWasStarted");
		WasStarted = playerPrefBool3.Value;
		PlayerPrefString playerPrefString2 = new PlayerPrefString("RPGWeapons", "None:1");
		string rpgWeapons = playerPrefString2.Value;
		if (string.IsNullOrEmpty(rpgWeapons))
		{
			rpgWeapons = "None:1";
		}
		string[] array = rpgWeapons.Split(';');
		int num7 = 0;
		while (num7 < array.Length)
		{
			if (!string.IsNullOrEmpty(array[num7]))
			{
				string[] array2 = array[num7].Split(':');
				if (array2.Length >= 2)
				{
					string key = array2[0];
					int level = Convert.ToInt32(array2[1]);
					if (!_weapons.ContainsKey(key))
					{
						_weapons.Add(key, level);
					}
					else
					{
						_weapons[key] = level;
					}
				}
			}
			num7++;
		}
		if (!_weapons.ContainsKey("None"))
		{
			_weapons.Add("None", 1);
		}
		List<string> weaponNames = new List<string>(_weapons.Keys);
		for (int i = 0; i < weaponNames.Count; i++)
		{
			if (_weapons[weaponNames[i]] < 1)
			{
				_weapons[weaponNames[i]] = 1;
			}
		}
		if (Power < 1)
		{
			Power = 10;
		}
		if (Health < 1)
		{
			Health = 100;
		}
		if (Speed < 1)
		{
			Speed = 1;
		}
	}

	public override void CheckSave()
	{
		int num = (int)Time.realtimeSinceStartup;
		int playedTime = PlayedTime;
		int time = _time;
		_time = num;
		PlayedTime = num + playedTime - time;
		base.CheckSave();
	}

	public override bool CheckProperties()
	{
		__Rewind.Note("8 part(s) of this method were not recovered: Frame value used as data (%3025 Add); load: address without a typed base; an instance method called on an object of a type it cannot be called on; Frame value used as data (%5079 Add)");
		long num = 0L;
		int num2 = _stars.Count;
		byte b = 0;
		while (App.Campaigns.Count > num2)
		{
			_stars.Add(new List<bool[]>());
			for (int i = 0; i < App.Campaigns[num2].Levels.Count; i++)
			{
				_stars[num2].Add(new bool[3]);
			}
			num2++;
			b = 1;
		}
		for (int campaignIndex = 0; campaignIndex < _stars.Count && campaignIndex < App.Campaigns.Count; campaignIndex++)
		{
			List<bool[]> campaignStars = _stars[campaignIndex];
			int levelCount = App.Campaigns[campaignIndex].Levels.Count;
			while (campaignStars.Count < levelCount)
			{
				campaignStars.Add(new bool[3]);
				b = 1;
			}
		}
		int num6 = _coopStars.Count;
		byte b2 = b;
		while (App.CoopCampaigns.Count > num6)
		{
			_coopStars.Add(new List<bool[]>());
			for (int i = 0; i < App.CoopCampaigns[num6].Levels.Count; i++)
			{
				_coopStars[num6].Add(new bool[3]);
			}
			num6++;
			b2 = 1;
		}
		for (int campaignIndex = 0; campaignIndex < _coopStars.Count && campaignIndex < App.CoopCampaigns.Count; campaignIndex++)
		{
			List<bool[]> campaignStars = _coopStars[campaignIndex];
			int levelCount = App.CoopCampaigns[campaignIndex].Levels.Count;
			while (campaignStars.Count < levelCount)
			{
				campaignStars.Add(new bool[3]);
				b2 = 1;
			}
		}
		return (byte)(b2 & 1) != 0;
	}

	public void AddBooster(BoosterType type, int count = 1)
	{
		_boosters[type] = _boosters[type] + count;
	}

	public int GetBoosters(BoosterType type)
	{
		return _boosters[type];
	}

	public void SetLevelStars(int campaign, int level, int star, bool value = true)
	{
		if (campaign != -1)
		{
			_stars[campaign][level][star] = value;
		}
	}

	public bool[] GetLevelStars(int campaign, int level)
	{
		if (campaign < 0 || campaign >= _stars.Count || level < 0 || level >= _stars[campaign].Count)
		{
			return new bool[3];
		}
		bool[] stars = _stars[campaign][level];
		if (stars == null || stars.Length < 3)
		{
			return new bool[3];
		}
		return stars;
	}

	public int GetLevelStarsCount(int campaign, int level)
	{
		bool[] stars = _stars[campaign][level];
		int count = 0;
		for (int i = 0; i < stars.Length; i++)
		{
			if (stars[i])
			{
				count++;
			}
		}
		return count;
	}

	public void SetCoopLevelStars(int campaign, int level, int star, bool value = true)
	{
		if (campaign != -1)
		{
			_coopStars[campaign][level][star] = value;
		}
	}

	public bool[] GetCoopLevelStars(int campaign, int level)
	{
		if (campaign < 0 || campaign >= _coopStars.Count || level < 0 || level >= _coopStars[campaign].Count)
		{
			return new bool[3];
		}
		bool[] stars = _coopStars[campaign][level];
		if (stars == null || stars.Length < 3)
		{
			return new bool[3];
		}
		return stars;
	}

	public int GetCoopLevelStarsCount(int campaign, int level)
	{
		bool[] stars = _coopStars[campaign][level];
		int count = 0;
		for (int i = 0; i < stars.Length; i++)
		{
			if (stars[i])
			{
				count++;
			}
		}
		return count;
	}

	public void SaveStickmanSettings(int head, Color headColor, Color bodyColor1, Color bodyColor2, Color legsColor1, Color legsColor2, float height, float thickness)
	{
		HeadColor = new SerializableColor
		{
			R = headColor.r,
			G = headColor.g,
			B = headColor.b,
			A = headColor.a
		};
		LegsColor1 = new SerializableColor
		{
			R = legsColor1.r,
			G = legsColor1.g,
			B = legsColor1.b,
			A = legsColor1.a
		};
		Head = head;
		BodyColor1 = new SerializableColor
		{
			R = bodyColor1.r,
			G = bodyColor1.g,
			B = bodyColor1.b,
			A = bodyColor1.a
		};
		BodyColor2 = new SerializableColor
		{
			R = bodyColor2.r,
			G = bodyColor2.g,
			B = bodyColor2.b,
			A = bodyColor2.a
		};
		LegsColor2 = new SerializableColor
		{
			R = legsColor2.r,
			G = legsColor2.g,
			B = legsColor2.b,
			A = legsColor2.a
		};
		Height = height;
		Thickness = thickness;
	}

	public int GetWeaponLevel(string weaponName)
	{
		int result = 0;
		if (_weapons.ContainsKey(weaponName))
		{
			return _weapons[weaponName];
		}
		return 0;
	}

	public void WeaponLevelUp(string weaponName)
	{
		if (!_weapons.ContainsKey(weaponName) || _weapons[weaponName] < 1)
		{
			_weapons[weaponName] = 1;
			return;
		}
		_weapons[weaponName] = _weapons[weaponName] + 1;
	}

	public void ClearRpg()
	{
		__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%768 Add)");
		Dictionary<string, int> weapons = _weapons;
		weapons.Clear();
		Dictionary<string, int> weapons2 = _weapons;
		weapons2.Add("None", 1);
		RPGCurrentWeapon = "None";
		Power = 10;
		Health = 100;
		Speed = 1;
		Crit = 0;
		Stunning = 0;
		Exp = 1000000000;
		RPGOpenedLevel = 0;
		RPGLastLevel = 0;
		RPGRandomSeed = DateTime.Now.Millisecond;
	}

	public override string ToString()
	{
		string value = Sl.GetValue("PlayerData");
		object[] array = new object[3];
		int playedTime = PlayedTime;
		int num = (int)((ulong)(playedTime * -2004318071L) >> 32) + playedTime;
		int num2 = (num >> 5) + (int)((uint)num >> 31);
		array[0] = num2;
		int money = Money;
		array[1] = money;
		int exp = Exp;
		array[2] = exp;
		return value.ToFormat(array);
	}
}
