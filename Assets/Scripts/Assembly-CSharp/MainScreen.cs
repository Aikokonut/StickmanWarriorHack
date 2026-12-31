using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public class MainScreen : MyScreen
{
	[SerializeField]
	private RewardWindow _rewardWindow;

	[SerializeField]
	private Transform _logo;

	[SerializeField]
	private Button _rpgButton;

	[SerializeField]
	private Button _singlePlayerButton;

	[SerializeField]
	private Button _multiPlayerButton;

	[SerializeField]
	private Button _optionsButton;

	[SerializeField]
	private Button _shopButton;

	[SerializeField]
	private Button _gpButton;

	[SerializeField]
	private Button _vkButton;

	[SerializeField]
	private Button _fbButton;

	[SerializeField]
	private Button _exitButton;

	protected override void Awake()
	{
		base.Awake();
		Button.ButtonClickedEvent onClick = _rpgButton.onClick;
		UnityAction call = () =>
		{
			ScreenManager.Show<RPGMainScreen>();
		};
		onClick.AddListener(call);
		Button.ButtonClickedEvent onClick2 = _singlePlayerButton.onClick;
		UnityAction call2 = () =>
		{
			ScreenManager.Show<SinglePlayerScreen>();
		};
		onClick2.AddListener(call2);
		Button.ButtonClickedEvent onClick3 = _multiPlayerButton.onClick;
		UnityAction call3 = () =>
		{
			ScreenManager.Show<MultiPlayerScreen>();
		};
		onClick3.AddListener(call3);
		Button.ButtonClickedEvent onClick4 = _optionsButton.onClick;
		UnityAction call4 = () =>
		{
			ScreenManager.Show<OptionsScreen>();
		};
		onClick4.AddListener(call4);
		Button.ButtonClickedEvent onClick5 = _shopButton.onClick;
		UnityAction call5 = () =>
		{
			ScreenManager.Show<ShopScreen>();
		};
		onClick5.AddListener(call5);
		Button.ButtonClickedEvent onClick6 = _gpButton.onClick;
		UnityAction call6 = () =>
		{
			string value = Sl.GetValue("GooglePlayDialog");
			Action onOkAction = () =>
			{
				Application.OpenURL("https://play.google.com/store/apps/developer?id=ViperGames");
			};
			MessageBox.Show(value, hasCancel: true, onOkAction);
		};
		onClick6.AddListener(call6);
		Button.ButtonClickedEvent onClick7 = _fbButton.onClick;
		UnityAction call7 = () =>
		{
			string value = Sl.GetValue("FBDialog");
			Action onOkAction = () =>
			{
				Application.OpenURL("https://www.facebook.com/ViperGamesDev");
			};
			MessageBox.Show(value, hasCancel: true, onOkAction);
		};
		onClick7.AddListener(call7);
		Button.ButtonClickedEvent onClick8 = _vkButton.onClick;
		UnityAction call8 = () =>
		{
			string value = Sl.GetValue("VKDialog");
			Action onOkAction = () =>
			{
				Application.OpenURL("https://vk.com/vipergamesdev");
			};
			MessageBox.Show(value, hasCancel: true, onOkAction);
		};
		onClick8.AddListener(call8);
		Button.ButtonClickedEvent onClick9 = _exitButton.onClick;
		UnityAction call9 = () =>
		{
			string value = Sl.GetValue("Exit Game");
			string value2 = Sl.GetValue("ExitDesc");
			Action onOkAction = Application.Quit;
			MessageBox.Show(value, value2, hasCancel: true, onOkAction);
		};
		onClick9.AddListener(call9);
		int day;
		if ((day = DateTime.Now.DayOfYear) != BaseGameData<PlayerData>.Cached.LastLoginDay)
		{
			Action<PlayerData> dataAction = (PlayerData data) =>
			{
				int num = day - data.LastLoginDay;
				if (((0 > num) ? (-num) : num) >= 2)
				{
					data.RewardDay = 0;
				}
				int lastLoginDay = day;
				data.WasReward = false;
				data.LastLoginDay = lastLoginDay;
			};
			BaseGameData<PlayerData>.Save(dataAction);
		}
		if (!BaseGameData<PlayerData>.Cached.WasReward)
		{
			_rewardWindow.gameObject.SetActive(value: true);
			RewardWindow rewardWindow = _rewardWindow;
			Action onCloseAction = () =>
			{
				Action<PlayerData> dataAction2 = (PlayerData data) =>
				{
					int num = App.DailyRewards[data.RewardDay];
					int money = data.Money;
					int rewardDay = data.RewardDay;
					data.WasReward = true;
					int num2 = rewardDay + 1;
					data.Money = num + money;
					data.RewardDay = num2;
					if (num2 >= App.DailyRewards.Count)
					{
						data.RewardDay = 0;
					}
				};
				BaseGameData<PlayerData>.Save(dataAction2);
			};
			rewardWindow.Show(onCloseAction);
		}
		float orthographicSize = Camera.main.orthographicSize;
		float aspect = Camera.main.aspect;
		Transform transform = _logo.transform;
		Vector3 position = transform.position;
		Vector3 position2 = new Vector3(orthographicSize * (1.7777778f - aspect) * 0.75f + position.x, position.y + 0f, position.z + 0f);
		transform.position = position2;
	}

	public override void Show(object data)
	{
		App.IsCooperative = false;
		base.Show(data);
	}
	public void DeleteAllData()
	{
		PlayerPrefs.DeleteAll();
		GameDataService.DeleteData("player.gd");
	}
}
