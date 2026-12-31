using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class LevelScreen : BaseLevelScreen
{
	protected override SortedList<int, Campaign> Campaigns => App.Campaigns;

	protected override void RandomStartButtonOnClicked()
	{
		App.GenerateRandomCampaign(ValueField.ParseStickmanType("Player1", _p1Stickman.ValueName), (WeaponType)(_p1Left.Value + -1), (WeaponType)(_p1Right.Value + -1), _difficulty.Value);
		App.CurrentLevel = 0;
		SceneManager.LoadScene(2);
	}
}
