using System.Collections.Generic;

public class Campaign
{
	public string Name { get; private set; }

	public List<Level> Levels { get; set; }

	public float PlayerHealthModifier { get; set; }

	public float EnemyHealthModifier { get; set; }

	public Campaign(string name)
	{
		Name = name;
		List<Level> list = new List<Level>();
		Levels = list;
		PlayerHealthModifier = 1f;
		EnemyHealthModifier = 1f;
	}
}
