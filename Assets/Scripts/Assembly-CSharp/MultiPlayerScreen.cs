using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VG.Utilites;

public class MultiPlayerScreen : MyScreen
{
	[SerializeField]
	private Button _continueButton;

	[SerializeField]
	private Button _selectLevelButton;

	[SerializeField]
	private Button _versusButton;

	[SerializeField]
	private Button _endlessButton;

	[SerializeField]
	private Text _currentLevel;

	[SerializeField]
	private Text _best;

	protected override void Awake()
	{
		__Rewind.Note("2 part(s) of this method were not recovered: Frame value used as data (%6069 Add); load: address without a typed base");
		long num = 0L;
		long num2 = 0L;
		base.Awake();
		Button.ButtonClickedEvent onClick = _continueButton.onClick;
		UnityAction call = ContinueOnClicked;
		onClick.AddListener(call);
		Button.ButtonClickedEvent onClick2 = _selectLevelButton.onClick;
		UnityAction call2 = SelectLevelOnClicked;
		onClick2.AddListener(call2);
		Button.ButtonClickedEvent onClick3 = _versusButton.onClick;
		UnityAction call3 = VersusOnClicked;
		onClick3.AddListener(call3);
		Button.ButtonClickedEvent onClick4 = _endlessButton.onClick;
		UnityAction call4 = StartMultipleEndless;
		onClick4.AddListener(call4);
		Text currentLevel = _currentLevel;
		Button continueButton;
		byte interactable;
		if (App.CoopCampaigns.Count + -1 > BaseGameData<PlayerData>.Cached.OpenedCoopCampaign)
		{
			string[] array = new string[5];
			SortedList<int, Campaign> coopCampaigns = App.CoopCampaigns;
			num = (num & 0xFFFFFFFFL) | (long)(((ulong)(uint)BaseGameData<PlayerData>.Cached.OpenedCoopCampaign & 0xFFFFFFFFuL) << 32);
			_ = coopCampaigns[(int)__Rewind.Opaque<long>("__frame()")];
			array[0] = Sl.GetValue(__Rewind.Opaque<string>("__load8((local15 + 16L))"));
			array[1] = " ";
			array[2] = Sl.GetValue("level");
			array[3] = " ";
			array[4] = (BaseGameData<PlayerData>.Cached.OpenedCoopLevel + 1).ToString();
			string text = string.Concat(array);
			currentLevel.text = text;
			continueButton = _continueButton;
			interactable = 1;
		}
		else
		{
			string value = Sl.GetValue("New levels will be soon");
			currentLevel.text = value;
			continueButton = _continueButton;
			interactable = 0;
		}
		continueButton.interactable = interactable != 0;
		Text best = _best;
		string text2 = "(" + Sl.GetValue("Best:") + " " + BaseGameData<PlayerData>.Cached.BestMultiEndless + ")";
		best.text = text2;
	}

	private void OnDestroy()
	{
		_continueButton.onClick.RemoveAllListeners();
		_selectLevelButton.onClick.RemoveAllListeners();
		_versusButton.onClick.RemoveAllListeners();
		_endlessButton.onClick.RemoveAllListeners();
	}

	public override void Show(object data)
	{
		App.GameType = GameType.Single;
		App.IsCooperative = true;
		base.Show(data);
	}

	private void ContinueOnClicked()
	{
		App.CurrentCampaign = BaseGameData<PlayerData>.Cached.OpenedCoopCampaign;
		App.CurrentLevel = BaseGameData<PlayerData>.Cached.OpenedCoopLevel;
		Action<PlayerData> dataAction = (PlayerData data) =>
		{
			data.LastCoopCampaign = App.CurrentCampaign;
		};
		BaseGameData<PlayerData>.Save(dataAction);
		SceneManager.LoadScene(2);
	}

	private void SelectLevelOnClicked()
	{
		ScreenManager.Show<CoopCampaignScreen>();
	}

	private void VersusOnClicked()
	{
		App.IsCooperative = false;
		ScreenManager.Show<VersusScreen>();
	}

	private void StartMultipleEndless()
	{
		App.GameType = GameType.MultiEndless;
		SceneManager.LoadScene(2);
	}
}
