using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CoopLevelScreen : BaseLevelScreen
{
	[SerializeField]
	private ValueField _p2Stickman;

	[SerializeField]
	private ValueField _p2Left;

	[SerializeField]
	private ValueField _p2Right;

	protected override SortedList<int, Campaign> Campaigns => App.CoopCampaigns;

	protected override void RandomStartButtonOnClicked()
	{
		StickmanType p1Type = ValueField.ParseStickmanType("Player1", _p1Stickman.ValueName);
		App.GenerateRandomCoopCampaign(p1Type, ValueField.ParseStickmanType("Player2", _p2Stickman.ValueName), (WeaponType)(_p1Left.Value + -1), (WeaponType)(_p1Right.Value + -1), (WeaponType)(_p2Left.Value + -1), (WeaponType)(_p2Right.Value + -1), _difficulty.Value);
		App.CurrentLevel = 0;
		SceneManager.LoadScene(2);
	}
}
