using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public class CampaignIcon : MonoBehaviour
{
	[SerializeField]
	private Button _campaignButton;

	[SerializeField]
	private Image _image;

	[SerializeField]
	private Text _name;

	[SerializeField]
	private GameObject _locked;

	[SerializeField]
	private GameObject _unlock;

	[SerializeField]
	private Image _unlockCoinsIcon;

	[SerializeField]
	private Text _unlockCoinsText;

	[SerializeField]
	private Text _starsText;

	[CompilerGenerated]
	private Action m_OnBought;

	private bool _isCoop;

	private Campaign _campaign;

	private bool _canBeBought;

	public int Index { get; private set; }

	public event Action OnBought
	{
		[CompilerGenerated]
		add
		{
			Action action = this.m_OnBought;
			while (true)
			{
				Action action2 = Interlocked.CompareExchange(ref this.m_OnBought, (Action)Delegate.Combine(action, value), action);
				if ((object)action2 == action)
				{
					break;
				}
				action = action2;
			}
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.m_OnBought;
			while (true)
			{
				Action action2 = Interlocked.CompareExchange(ref this.m_OnBought, (Action)Delegate.Remove(action, value), action);
				if ((object)action2 == action)
				{
					break;
				}
				action = action2;
			}
		}
	}

	public void Init(bool isCoop, int index)
	{
		Button campaignButton = _campaignButton;
		Button.ButtonClickedEvent onClick = campaignButton.onClick;
		UnityAction call = OnClicked;
		onClick.AddListener(call);
		_isCoop = isCoop;
		Index = index;
		SortedList<int, Campaign> sortedList = ((!isCoop) ? App.Campaigns : App.CoopCampaigns);
		_campaign = sortedList[Index];
		bool isCoop2 = _isCoop;
		int index2 = Index;
		Sprite sprite = Resources.Load<Sprite>((isCoop2 ? "CoopCampaigns/" : "Campaigns/") + index2);
		if (sprite != null)
		{
			_image.sprite = sprite;
		}
	}

	public void UpdateIcon()
	{
		Campaign campaign = _campaign;
		Text text = _name;
		string value = Sl.GetValue(campaign.Name);
		text.text = value;
		int num = ((!_isCoop) ? BaseGameData<PlayerData>.Cached.OpenedCampaign : BaseGameData<PlayerData>.Cached.OpenedCoopCampaign);
		int index = Index;
		Button campaignButton = _campaignButton;
		int num2 = num;
		int num3 = num2 + 1;
		_canBeBought = index == num3;
		campaignButton.interactable = !((index != num3) & (num2 < index));
		Image image = _image;
		image.color = new Color(1f, 1f, 1f);
		_locked.SetActive(value: false);
		Text starsText = _starsText;
		if (Index != -1)
		{
			starsText.gameObject.SetActive(value: true);
			Campaign campaign2 = _campaign;
			int count = campaign2.Levels.Count;
			int num4 = 0;
			int num5 = count + (count << 1);
			Campaign campaign3 = campaign2;
			int num6 = 0;
			int num7 = 0;
			while (campaign3.Levels.Count > num6)
			{
				int num8 = ((!_isCoop) ? BaseGameData<PlayerData>.Cached.GetLevelStarsCount(Index, num6) : BaseGameData<PlayerData>.Cached.GetCoopLevelStarsCount(Index, num6));
				campaign3 = _campaign;
				int num9 = num8 + num7;
				num6++;
				num4 = num9;
				num7 = num9;
			}
			Text starsText2 = _starsText;
			string text2 = num4.ToString();
			string text3 = text2 + "/" + num5;
			starsText2.text = text3;
			_unlock.SetActive(_canBeBought);
			if (_canBeBought)
			{
				int num10 = ((!_isCoop) ? App.CampaignUnlockCost : App.CoopCampaignUnlockCost);
				Image image2 = _image;
				int num11 = num10;
				image2.color = new Color(0.25f, 0.25f, 0.25f);
				Text unlockCoinsText = _unlockCoinsText;
				string text4 = num11.ToString();
				unlockCoinsText.text = text4;
				_starsText.gameObject.SetActive(value: false);
				if (num11 > BaseGameData<PlayerData>.Cached.Money)
				{
					Text unlockCoinsText2 = _unlockCoinsText;
					Image unlockCoinsIcon = _unlockCoinsIcon;
					unlockCoinsText2.color = new Color(0.5f, 0.5f, 0.5f);
					unlockCoinsIcon.color = new Color(0.5f, 0.5f, 0.5f);
					_campaignButton.interactable = false;
				}
			}
			if (!_campaignButton.interactable)
			{
				if (!_canBeBought)
				{
					_locked.SetActive(value: true);
					Image image3 = _image;
					image3.color = new Color(0.25f, 0.25f, 0.25f);
				}
				_starsText.gameObject.SetActive(value: false);
			}
		}
		else
		{
			starsText.gameObject.SetActive(value: false);
			_locked.SetActive(num2 < 1);
			if (_locked.activeSelf)
			{
				Image image4 = _image;
				image4.color = new Color(0.25f, 0.25f, 0.25f);
			}
			_unlock.SetActive(value: false);
		}
	}

	private unsafe void OnClicked()
	{
		string header;
		string text;
		Action onOkAction;
		byte hasCancel;
		if (Index == -1 && _locked.activeSelf)
		{
			header = string.Empty;
			string value = Sl.GetValue("RandomCampaignTip");
			text = value;
			onOkAction = null;
			hasCancel = 0;
		}
		else
		{
			if (!_canBeBought)
			{
				bool isCoop = _isCoop;
				App.CurrentCampaign = Index;
				if (isCoop)
				{
					Action<PlayerData> dataAction = (PlayerData data) =>
					{
						data.LastCoopCampaign = Index;
					};
					BaseGameData<PlayerData>.Save(dataAction);
					ScreenManager.Show<CoopLevelScreen>();
				}
				else
				{
					Action<PlayerData> dataAction = (PlayerData data) =>
					{
						data.LastCampaign = Index;
					};
					BaseGameData<PlayerData>.Save(dataAction);
					ScreenManager.Show<LevelScreen>();
				}
				return;
			}
			string value2 = Sl.GetValue("Unlock Campaign");
			string value3 = Sl.GetValue("UnlockDesc");
			Text text2 = _name;
			string text3 = string.Format(value3, text2.text);
			Action action = () =>
			{
				if (_isCoop)
					BaseGameData<PlayerData>.Save(OnClicked__b__17_3);
				else
					BaseGameData<PlayerData>.Save(OnClicked__b__17_4);
				this.m_OnBought?.Invoke();
			};
			header = value2;
			text = text3;
			onOkAction = action;
			hasCancel = 1;
		}
		MessageBox.Show(header, text, hasCancel != 0, onOkAction);
	}

	[CompilerGenerated]
	private void OnClicked__b__17_3(PlayerData data)
	{
		int money = data.Money;
		data.OpenedCoopCampaign = Index;
		data.OpenedCoopLevel = 0;
		data.Money = money - App.CoopCampaignUnlockCost;
	}

	[CompilerGenerated]
	private void OnClicked__b__17_4(PlayerData data)
	{
		int money = data.Money;
		data.OpenedCampaign = Index;
		data.OpenedLevel = 0;
		data.Money = money - App.CampaignUnlockCost;
	}
}
