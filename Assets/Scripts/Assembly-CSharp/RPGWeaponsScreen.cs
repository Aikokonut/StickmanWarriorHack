using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public class RPGWeaponsScreen : MyScreen
{
	[SerializeField]
	private RPGWeaponIcon _weaponIconPrefab;

	[SerializeField]
	private Text _expMesh;

	[SerializeField]
	private Vector2 _scrollZone;

	[SerializeField]
	private Transform _parent;

	[SerializeField]
	private ScrollRect _scroll;

	[SerializeField]
	private Button _selectButton;

	private readonly List<RPGWeaponIcon> _weaponIcons = new List<RPGWeaponIcon>();

	private RPGWeaponIcon _selected;

	private bool _isDragged;

	protected override void Awake()
	{
		base.Awake();
		Button.ButtonClickedEvent onClick = _selectButton.onClick;
		UnityAction call = OnSelectButtonClicked;
		onClick.AddListener(call);
		ScrollRect.ScrollRectEvent onValueChanged = _scroll.onValueChanged;
		UnityAction<Vector2> call2 = (Vector2 pos) =>
		{
			foreach (RPGWeaponIcon icon in _weaponIcons)
			{
				Transform transform = icon.transform;
				float num3 = 1f - Math.Abs(transform.position.x / 100f);
				float num4 = ((!(num3 < 0.5f)) ? ((!(1f < num3)) ? num3 : 1f) : 0.5f);
				transform.localScale = new Vector3(num4, num4, num4);
			}
			if (!Input.GetMouseButton(0))
			{
				ScrollRect scroll = _scroll;
				if (!(200f < Math.Abs(scroll.velocity.x)) && _isDragged)
				{
					_isDragged = false;
					scroll.velocity = Vector2.zero;
					Func<RPGWeaponIcon, float> keySelector = (RPGWeaponIcon c) =>
					{
						Vector3 localPosition = _parent.transform.localPosition;
						Vector3 localPosition2 = c.transform.localPosition;
						return Math.Abs(localPosition.x + localPosition2.x);
					};
					_selected = _weaponIcons.OrderBy(keySelector).First();
					RPGWeaponIcon selected3 = _selected;
					Button selectButton2 = _selectButton;
					byte interactable2 = ((!selected3.IsSelected && selected3.CanSelected) ? ((byte)1) : ((byte)0));
					selectButton2.interactable = interactable2 != 0;
					GameObject target = _parent.gameObject;
					float num5 = 0f - _selected.transform.localPosition.x;
					TL.PlayTo("CenterScroll", target, num5);
				}
			}
		};
		onValueChanged.AddListener(call2);
		foreach (KeyValuePair<string, RPGWeaponDesc> pair in App.RPGWeapons)
		{
			string key = pair.Key;
			RPGWeaponDesc value = pair.Value;
			RPGWeaponIcon rPGWeaponIcon = UnityEngine.Object.Instantiate(_weaponIconPrefab, _parent);
			rPGWeaponIcon.SetIcon(value);
			Action<RPGWeaponIcon> value2 = OnIconClicked;
			rPGWeaponIcon.OnClicked += value2;
			_weaponIcons.Add(rPGWeaponIcon);
			if (!(key != BaseGameData<PlayerData>.Cached.RPGCurrentWeapon))
			{
				_selected = rPGWeaponIcon;
				RPGWeaponIcon selected = _selected;
				Image image = selected._image;
				selected._isSelected = true;
				Color color = new Color(1f, 0.88f, 0.78f);
				image.color = color;
			}
		}
		if (_selected == null)
		{
			_selected = _weaponIcons[0];
		}
		RPGWeaponIcon selected2 = _selected;
		Button selectButton = _selectButton;
		byte interactable = ((!selected2.IsSelected && selected2.CanSelected) ? ((byte)1) : ((byte)0));
		selectButton.interactable = interactable != 0;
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
				Button selectButton = _selectButton;
				_isDragged = true;
				selectButton.interactable = false;
			}
		}
	}

	private void OnDestroy()
	{
		foreach (RPGWeaponIcon icon in _weaponIcons)
		{
			icon.OnClicked -= OnIconClicked;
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
		Text expMesh = _expMesh;
		string text = BaseGameData<PlayerData>.Cached.Exp.ToString();
		expMesh.text = text;
	}

	private void OnIconClicked(RPGWeaponIcon icon)
	{
		if (icon != null && !icon.IsSelected && BaseGameData<PlayerData>.Cached.GetWeaponLevel(icon.WeaponDesc.Name) == 1)
		{
			OnSelectButtonClicked();
		}
		Text expMesh = _expMesh;
		string text = BaseGameData<PlayerData>.Cached.Exp.ToString();
		expMesh.text = text;
		foreach (RPGWeaponIcon weaponIcon in _weaponIcons)
		{
			weaponIcon.SetIcon(weaponIcon.WeaponDesc);
		}
	}

	private void OnSelectButtonClicked()
	{
		RPGWeaponIcon currentlySelected = _weaponIcons.FirstOrDefault((RPGWeaponIcon w) => w.IsSelected);
		if (currentlySelected != null)
		{
			currentlySelected.IsSelected = false;
		}
		RPGWeaponIcon selected = _selected;
		Image image = selected._image;
		selected._isSelected = true;
		Color color = new Color(1f, 0.88f, 0.78f);
		image.color = color;
		Action<PlayerData> dataAction = (PlayerData data) =>
		{
			data.RPGCurrentWeapon = _selected.name;
		};
		BaseGameData<PlayerData>.Save(dataAction);
		_selectButton.interactable = false;
	}
}
