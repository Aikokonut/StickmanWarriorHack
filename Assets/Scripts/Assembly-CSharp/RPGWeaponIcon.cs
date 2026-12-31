using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public class RPGWeaponIcon : MonoBehaviour
{
	[SerializeField]
	private Button _button;

	[SerializeField]
	public Image _image;

	[SerializeField]
	public Text _nameText;

	[SerializeField]
	public Text _damageText;

	[SerializeField]
	public SlText _buyText;

	[SerializeField]
	public Image _costIcon;

	[SerializeField]
	public Text _costText;

	[SerializeField]
	public Text _levelText;

	[CompilerGenerated]
	public Action<RPGWeaponIcon> m_OnClicked;

	public int _level;

	public bool _isSelected;

	public int _damage;

	public int _cost;

	public bool CanSelected { get; private set; }

	public RPGWeaponDesc WeaponDesc { get; private set; }

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			Image image = _image;
			_isSelected = value;
			float r;
			float g;
			float b;
			if (value)
			{
				r = 1f;
				g = 0.88f;
				b = 0.78f;
			}
			else
			{
				bool canSelected = CanSelected;
				b = (canSelected ? 1f : 0.25f);
				g = (canSelected ? 1f : 0.25f);
				r = (canSelected ? 1f : 0.25f);
			}
			image.color = new Color(r, g, b);
		}
	}

	public event Action<RPGWeaponIcon> OnClicked
	{
		[CompilerGenerated]
		add
		{
			Action<RPGWeaponIcon> action = this.m_OnClicked;
			while (true)
			{
				Delegate obj = Delegate.Combine(action, value);
				Action<RPGWeaponIcon> value2;
				if ((object)obj != null)
				{
					Action<RPGWeaponIcon> action2 = obj as Action<RPGWeaponIcon>;
					value2 = action2;
				}
				else
				{
					value2 = null;
				}
				Action<RPGWeaponIcon> action3 = Interlocked.CompareExchange(ref this.m_OnClicked, value2, action);
				if ((object)action3 == action)
				{
					break;
				}
				action = action3;
			}
		}
		[CompilerGenerated]
		remove
		{
			Action<RPGWeaponIcon> action = this.m_OnClicked;
			while (true)
			{
				Delegate obj = Delegate.Remove(action, value);
				Action<RPGWeaponIcon> value2;
				if ((object)obj != null)
				{
					Action<RPGWeaponIcon> action2 = obj as Action<RPGWeaponIcon>;
					value2 = action2;
				}
				else
				{
					value2 = null;
				}
				Action<RPGWeaponIcon> action3 = Interlocked.CompareExchange(ref this.m_OnClicked, value2, action);
				if ((object)action3 == action)
				{
					break;
				}
				action = action3;
			}
		}
	}

	private void Start()
	{
		Button.ButtonClickedEvent onClick = _button.onClick;
		UnityAction call = () =>
		{
			string value = Sl.GetValue((0 >= BaseGameData<PlayerData>.Cached.GetWeaponLevel(WeaponDesc.Name)) ? "BuyWeaponDesk" : "UpgradeWeaponDesk");
			string text = string.Format(value, Sl.GetValue(WeaponDesc.Name));
			Action onOkAction = () =>
			{
				Action<PlayerData> dataAction = (PlayerData data) =>
				{
					RPGWeaponDesc weaponDesc = WeaponDesc;
					data.Exp -= _cost;
					data.WeaponLevelUp(weaponDesc.Name);
				};
				BaseGameData<PlayerData>.Save(dataAction);
				this.m_OnClicked?.Invoke(this);
			};
			MessageBox.Show("", text, hasCancel: true, onOkAction);
		};
		onClick.AddListener(call);
	}

	public void SetIcon(RPGWeaponDesc weaponDesc)
	{
		WeaponDesc = weaponDesc;
		_level = BaseGameData<PlayerData>.Cached.GetWeaponLevel(WeaponDesc.Name);
		_damage = WeaponDesc.GetCurrentDamage();
		_cost = weaponDesc.GetCurrentCost();
		Image image = _image;
		image.sprite = Resources.Load<Sprite>("RPGWeapons/" + WeaponDesc.Name);
		bool isSelected = _isSelected;
		CanSelected = 0 < _level;
		IsSelected = isSelected;
		this.gameObject.name = WeaponDesc.Name;
		Text nameText = _nameText;
		string value = Sl.GetValue(WeaponDesc.Name);
		nameText.text = value;
		Text damageText = _damageText;
		string value2 = Sl.GetValue("damage");
		string text = value2 + " " + _damage;
		damageText.text = text;
		_damageText.gameObject.SetActive(0 < _damage);
		byte active = ((_cost >= 1 && _level < WeaponDesc.MaxLevel) ? ((byte)1) : ((byte)0));
		_buyText.SetValue(CanSelected ? "+LEVEL" : "BUY");
		_buyText.gameObject.SetActive(active != 0);
		Text costText = _costText;
		string text2 = _cost.ToString();
		costText.text = text2;
		Image costIcon = _costIcon;
		Text costText2 = _costText;
		float num = ((BaseGameData<PlayerData>.Cached.Exp >= _cost) ? 1f : 0.5f);
		costText2.color = new Color(num, num, num);
		costIcon.color = new Color(num, num, num);
		_costText.gameObject.SetActive(active != 0);
		Text levelText = _levelText;
		string text3 = Sl.GetValue("level") + " " + _level + "/" + WeaponDesc.MaxLevel;
		levelText.text = text3;
		GameObject gameObject = _levelText.gameObject;
		byte active2 = ((_level >= 1 && 1 < weaponDesc.MaxLevel) ? ((byte)1) : ((byte)0));
		gameObject.SetActive(active2 != 0);
		Button button = _button;
		byte interactable = ((WeaponDesc.MaxLevel > _level && _cost <= BaseGameData<PlayerData>.Cached.Exp) ? ((byte)1) : ((byte)0));
		button.interactable = interactable != 0;
	}
}
