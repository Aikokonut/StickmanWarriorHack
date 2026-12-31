using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VG.Utilites;

public class SinglePlayerScreen : MyScreen
{
	[SerializeField]
	private Button _continueButton;

	[SerializeField]
	private Button _selectLevelButton;

	[SerializeField]
	private Button _endlessModeButton;

	[SerializeField]
	private Text _currentLevelText;

	[SerializeField]
	private Text _bestText;

	protected override void Awake()
	{
		base.Awake();
		Button.ButtonClickedEvent onClick = _continueButton.onClick;
		UnityAction call = ContinueOnClicked;
		onClick.AddListener(call);
		Button.ButtonClickedEvent onClick2 = _selectLevelButton.onClick;
		UnityAction call2 = SelectLevelOnClicked;
		onClick2.AddListener(call2);
		Button.ButtonClickedEvent onClick3 = _endlessModeButton.onClick;
		UnityAction call3 = StartSingleEndless;
		onClick3.AddListener(call3);
		Text currentLevelText = _currentLevelText;
		Button continueButton;
		byte interactable;
		if (App.Campaigns.Count + -1 > BaseGameData<PlayerData>.Cached.OpenedCampaign)
		{
			string[] array = new string[5];
			array[0] = Sl.GetValue(App.Campaigns[BaseGameData<PlayerData>.Cached.OpenedCampaign].Name);
			array[1] = " ";
			array[2] = Sl.GetValue("level");
			array[3] = " ";
			array[4] = (BaseGameData<PlayerData>.Cached.OpenedLevel + 1).ToString();
			string text = string.Concat(array);
			currentLevelText.text = text;
			continueButton = _continueButton;
			interactable = 1;
		}
		else
		{
			string value = Sl.GetValue("New levels will be soon");
			currentLevelText.text = value;
			continueButton = _continueButton;
			interactable = 0;
		}
		continueButton.interactable = interactable != 0;
		Text bestText = _bestText;
		string text2 = "(" + Sl.GetValue("Best:") + " " + BaseGameData<PlayerData>.Cached.BestSingleEndless + ")";
		bestText.text = text2;
	}

	private void OnDestroy()
	{
		_continueButton.onClick.RemoveAllListeners();
		_selectLevelButton.onClick.RemoveAllListeners();
		_endlessModeButton.onClick.RemoveAllListeners();
	}

	public override void Show(object data)
	{
		App.GameType = GameType.Single;
		base.Show(data);
	}

	private void ContinueOnClicked()
	{
		App.CurrentCampaign = BaseGameData<PlayerData>.Cached.OpenedCampaign;
		App.CurrentLevel = BaseGameData<PlayerData>.Cached.OpenedLevel;
		Action<PlayerData> dataAction = (PlayerData data) =>
		{
			data.LastCampaign = App.CurrentCampaign;
		};
		BaseGameData<PlayerData>.Save(dataAction);
		SceneManager.LoadScene(2);
	}

	private void SelectLevelOnClicked()
	{
		ScreenManager.Show<CampaignScreen>();
	}

	private void StartSingleEndless()
	{
		App.GameType = GameType.SingleEndless;
		SceneManager.LoadScene(2);
	}
}
