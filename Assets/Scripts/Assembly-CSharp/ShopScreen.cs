using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using VG.Utilites;

public class ShopScreen : MyScreen
{
	[SerializeField]
	private Text _money;

	[SerializeField]
	private BoosterButton _healthBooster;

	[SerializeField]
	private BoosterButton _strengthBooster;

	[SerializeField]
	private BoosterButton _killBooster;

	[SerializeField]
	private Text _healthCost;

	[SerializeField]
	private Text _strengthCost;

	[SerializeField]
	private Text _killCost;

	[SerializeField]
	private GameObject _health;

	[SerializeField]
	private GameObject _strength;

	[SerializeField]
	private GameObject _kill;

	protected override void Awake()
	{
		__Rewind.Note("3 part(s) of this method were not recovered: Frame value used as data (%2505 Add); Frame value used as data (%3290 Add); Frame value used as data (%4075 Add)");
		long num = 0L;
		int num2 = 0;
		base.Awake();
		BoosterButton healthBooster = _healthBooster;
		Action<BoosterType> value = BoosterClicked;
		healthBooster.OnClick += value;
		BoosterButton strengthBooster = _strengthBooster;
		Action<BoosterType> value2 = BoosterClicked;
		strengthBooster.OnClick += value2;
		BoosterButton killBooster = _killBooster;
		Action<BoosterType> value3 = BoosterClicked;
		killBooster.OnClick += value3;
		Text healthCost = _healthCost;
		Dictionary<BoosterType, int> boosterCosts = App.BoosterCosts;
		num &= 0xFFFFFFFFL;
		_ = boosterCosts[(BoosterType)__Rewind.Opaque<long>("__frame()")];
		string text = num2.ToString();
		healthCost.text = text;
		Text strengthCost = _strengthCost;
		Dictionary<BoosterType, int> boosterCosts2 = App.BoosterCosts;
		num = (num & 0xFFFFFFFFL) | 0x100000000L;
		_ = boosterCosts2[(BoosterType)__Rewind.Opaque<long>("__frame()")];
		string text2 = ((int)num).ToString();
		strengthCost.text = text2;
		Text killCost = _killCost;
		Dictionary<BoosterType, int> boosterCosts3 = App.BoosterCosts;
		num = (num & 0xFFFFFFFFL) | 0x200000000L;
		_ = boosterCosts3[(BoosterType)__Rewind.Opaque<long>("__frame()")];
		string text3 = ((int)num).ToString();
		killCost.text = text3;
	}

	public override void Show(object data)
	{
		Tweener t = TL.Play("ScaleComponent", _health.gameObject);
		t.SetDelay(UnityEngine.Random.Range(0f, 0.15f) + 0.1f);
		Tweener t2 = TL.Play("ScaleComponent", _strength.gameObject);
		t2.SetDelay(UnityEngine.Random.Range(0f, 0.15f) + 0.1f);
		Tweener t3 = TL.Play("ScaleComponent", _kill.gameObject);
		t3.SetDelay(UnityEngine.Random.Range(0f, 0.15f) + 0.1f);
		UpdateShop();
		base.Show(null);
	}

	private void BoosterClicked(BoosterType boosterType)
	{
		Action<PlayerData> dataAction = (PlayerData data) =>
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%810 Add)");
			int num = 0;
			int money = data.Money;
			Dictionary<BoosterType, int> boosterCosts = App.BoosterCosts;
			_ = boosterCosts[(BoosterType)__Rewind.Opaque<long>("__frame()")];
			BoosterType type = boosterType;
			data.Money = money - num;
			data.AddBooster(type);
		};
		BaseGameData<PlayerData>.Save(dataAction);
		UpdateShop();
	}

	private void UpdateShop()
	{
		__Rewind.Note("3 part(s) of this method were not recovered: Frame value used as data (%1593 Add); Frame value used as data (%2238 Add); Frame value used as data (%2873 Add)");
		long num = 0L;
		Text money = _money;
		int money2 = BaseGameData<PlayerData>.Cached.Money;
		string text = money2.ToString();
		money.text = text;
		BoosterButton healthBooster = _healthBooster;
		Dictionary<BoosterType, int> boosterCosts = App.BoosterCosts;
		num &= 0xFFFFFFFFL;
		_ = boosterCosts[(BoosterType)__Rewind.Opaque<long>("__frame()")];
		healthBooster.IsEnabled = (int)num <= money2;
		BoosterButton strengthBooster = _strengthBooster;
		Dictionary<BoosterType, int> boosterCosts2 = App.BoosterCosts;
		num = (num & 0xFFFFFFFFL) | 0x100000000L;
		_ = boosterCosts2[(BoosterType)__Rewind.Opaque<long>("__frame()")];
		strengthBooster.IsEnabled = (int)num <= money2;
		BoosterButton killBooster = _killBooster;
		Dictionary<BoosterType, int> boosterCosts3 = App.BoosterCosts;
		num = (num & 0xFFFFFFFFL) | 0x200000000L;
		_ = boosterCosts3[(BoosterType)__Rewind.Opaque<long>("__frame()")];
		killBooster.IsEnabled = (int)num <= money2;
	}
}
