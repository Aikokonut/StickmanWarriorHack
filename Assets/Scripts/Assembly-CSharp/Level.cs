using System.Collections.Generic;
using System.Runtime.Serialization;

public class Level
{
	public ArenaType ArenaType { get; set; }

	public LevelType Type { get; set; }

	public int TypeValue { get; set; }

	public Star3Type Star3Type { get; set; }

	public int Star3Value { get; set; }

	public StickmanDesc Player1 { get; set; }

	public StickmanDesc Player2 { get; set; }

	public List<StickmanDesc> Enemies { get; set; }

	public List<List<StickmanDesc>> EmitEnemies { get; set; }

	public List<StickmanDesc> EndlessEnemies { get; set; }

	public List<WeaponDesc> Weapons { get; set; }

	public Level()
	{
		StickmanDesc stickmanDesc = (StickmanDesc)FormatterServices.GetUninitializedObject(typeof(StickmanDesc));
		stickmanDesc.HealthModifier = 1f;
		Player1 = stickmanDesc;
		stickmanDesc.LeftWeapon = WeaponType.None;
		stickmanDesc.RightWeapon = WeaponType.None;
		StickmanDesc stickmanDesc2 = (StickmanDesc)FormatterServices.GetUninitializedObject(typeof(StickmanDesc));
		stickmanDesc2.HealthModifier = 1f;
		Player2 = stickmanDesc2;
		stickmanDesc2.LeftWeapon = WeaponType.None;
		stickmanDesc2.RightWeapon = WeaponType.None;
		List<StickmanDesc> list = new List<StickmanDesc>();
		Enemies = list;
		List<List<StickmanDesc>> list2 = new List<List<StickmanDesc>>();
		EmitEnemies = list2;
		List<StickmanDesc> list3 = new List<StickmanDesc>();
		EndlessEnemies = list3;
		List<WeaponDesc> list4 = new List<WeaponDesc>();
		Weapons = list4;
		Star3Type = Star3Type.Health;
		Star3Value = 30;
	}
}
