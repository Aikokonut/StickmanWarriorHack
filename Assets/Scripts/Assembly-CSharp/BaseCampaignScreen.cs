using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public abstract class BaseCampaignScreen : MyScreen
{
	[SerializeField]
	private CampaignIcon _campaignIconPrefab;

	[SerializeField]
	private Text _moneyText;

	[SerializeField]
	private Transform _parent;

	[SerializeField]
	private Vector2 _scrollZone;

	[SerializeField]
	private ScrollRect _scroll;

	private readonly List<CampaignIcon> _campaigns = new List<CampaignIcon>();

	private CampaignIcon _selected;

	private bool _isDragged;

	protected abstract IList<int> Campaigns { get; }

	protected override void Awake()
	{
		base.Awake();
		ScrollRect.ScrollRectEvent onValueChanged = _scroll.onValueChanged;
		UnityAction<Vector2> call = (Vector2 pos) =>
		{
			foreach (CampaignIcon campaign in _campaigns)
			{
				Transform transform = campaign.transform;
				float scale = 1f - Math.Abs(transform.position.x / 100f);
				scale = Mathf.Clamp(scale, 0.5f, 1f);
				transform.localScale = Vector3.one * scale;
			}
			if (!Input.GetMouseButton(0))
			{
				ScrollRect scroll = _scroll;
				if (!(200f < Math.Abs(scroll.velocity.x)) && _isDragged)
				{
					_isDragged = false;
					scroll.velocity = Vector2.zero;
					Func<CampaignIcon, float> keySelector = (CampaignIcon c) =>
					{
						Vector3 localPosition = _parent.transform.localPosition;
						Vector3 localPosition2 = c.transform.localPosition;
						return Math.Abs(localPosition.x + localPosition2.x);
					};
					_selected = _campaigns.OrderBy(keySelector).First();
					GameObject target = _parent.gameObject;
					float num5 = 0f - _selected.transform.localPosition.x;
					TL.PlayTo("CenterScroll", target, num5);
				}
			}
		};
		onValueChanged.AddListener(call);
		int currentCampaign = ((!App.IsCooperative) ? BaseGameData<PlayerData>.Cached.LastCampaign : BaseGameData<PlayerData>.Cached.LastCoopCampaign);
		App.CurrentCampaign = currentCampaign;
		foreach (int current in Campaigns)
		{
			CampaignIcon campaignIcon = UnityEngine.Object.Instantiate(_campaignIconPrefab, _parent);
			campaignIcon.Init(App.IsCooperative, current);
			Action value = UpdateScreen;
			campaignIcon.OnBought += value;
			_campaigns.Add(campaignIcon);
			if (campaignIcon.Index == App.CurrentCampaign)
			{
				_selected = campaignIcon;
			}
		}
	}

	private void Start()
	{
		Canvas.ForceUpdateCanvases();
		Transform transform = _parent.transform;
		Vector3 localPosition = _selected.transform.localPosition;
		Vector3 localPosition2 = _parent.transform.localPosition;
		Vector3 localPosition3 = _parent.transform.localPosition;
		Vector3 localPosition4 = new Vector3(0f - localPosition.x, localPosition2.y, localPosition3.z);
		transform.localPosition = localPosition4;
	}

	private void Update()
	{
		if (!Input.GetMouseButtonDown(0))
		{
			return;
		}
		Vector3 position = transform.position;
		float x = _scrollZone.x;
		Vector3 position2 = transform.position;
		float x2 = _scrollZone.x;
		float y = _scrollZone.y;
		Camera main = Camera.main;
		Vector3 mousePosition = Input.mousePosition;
		float num = position.x - x * 0.5f;
		Vector3 vector = main.ScreenToWorldPoint(mousePosition);
		if (num <= vector.x && vector.x < num + x2)
		{
			float num2 = position2.y - y * 0.5f;
			if (num2 <= vector.y && vector.y < y + num2)
			{
				_isDragged = true;
			}
		}
	}

	private void OnDestroy()
	{
		foreach (CampaignIcon campaign in _campaigns)
		{
			campaign.OnBought -= UpdateScreen;
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(0f, 0f, 1f);
		Vector3 position = transform.position;
		Vector3 size = new Vector3(_scrollZone.x, _scrollZone.y);
		Gizmos.DrawWireCube(position, size);
	}

	public override void Show(object data)
	{
		base.Show(data);
		UpdateScreen();
	}

	private void UpdateScreen()
	{
		Text moneyText = _moneyText;
		string text = BaseGameData<PlayerData>.Cached.Money.ToString();
		moneyText.text = text;
		foreach (CampaignIcon campaign in _campaigns)
		{
			campaign.UpdateIcon();
		}
	}
}
