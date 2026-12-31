using System;
using UnityEngine;
using UnityEngine.UI;
using VG.Utilites;

public class RPGUpgradeScreen : MyScreen
{
	[SerializeField]
	private Text _expText;

	[SerializeField]
	private RPGPropertyField _power;

	[SerializeField]
	private RPGPropertyField _health;

	[SerializeField]
	private RPGPropertyField _speed;

	[SerializeField]
	private RPGPropertyField _crit;

	[SerializeField]
	private RPGPropertyField _stunning;

	protected override void Awake()
	{
		base.Awake();
		_power.Value = BaseGameData<PlayerData>.Cached.Power;
		_health.Value = BaseGameData<PlayerData>.Cached.Health;
		_speed.Value = BaseGameData<PlayerData>.Cached.Speed;
		_crit.Value = BaseGameData<PlayerData>.Cached.Crit;
		_stunning.Value = BaseGameData<PlayerData>.Cached.Stunning;
		RPGPropertyField power = _power;
		Action<int, RPGPropertyField> value = OnPowerValueChanged;
		power.ValueChanged += value;
		RPGPropertyField health = _health;
		Action<int, RPGPropertyField> value2 = OnHealthValueChanged;
		health.ValueChanged += value2;
		RPGPropertyField speed = _speed;
		Action<int, RPGPropertyField> value3 = OnSpeedValueChanged;
		speed.ValueChanged += value3;
		RPGPropertyField crit = _crit;
		Action<int, RPGPropertyField> value4 = OnCritValueChanged;
		crit.ValueChanged += value4;
		RPGPropertyField stunning = _stunning;
		Action<int, RPGPropertyField> value5 = OnStunnigValueChanged;
		stunning.ValueChanged += value5;
	}

	private void OnDestroy()
	{
		RPGPropertyField power = _power;
		Action<int, RPGPropertyField> value = OnPowerValueChanged;
		power.ValueChanged -= value;
		RPGPropertyField health = _health;
		Action<int, RPGPropertyField> value2 = OnHealthValueChanged;
		health.ValueChanged -= value2;
		RPGPropertyField speed = _speed;
		Action<int, RPGPropertyField> value3 = OnSpeedValueChanged;
		speed.ValueChanged -= value3;
		RPGPropertyField crit = _crit;
		Action<int, RPGPropertyField> value4 = OnCritValueChanged;
		crit.ValueChanged -= value4;
		RPGPropertyField stunning = _stunning;
		Action<int, RPGPropertyField> value5 = OnStunnigValueChanged;
		stunning.ValueChanged -= value5;
	}

	public override void Show(object data)
	{
		base.Show(data);
		CheckFieldIsEnabled(0);
		Text expText = _expText;
		string text = BaseGameData<PlayerData>.Cached.Exp.ToString();
		expText.text = text;
	}

	private void OnPowerValueChanged(int value, RPGPropertyField field)
	{
		Action<PlayerData> dataAction = (PlayerData data) =>
		{
			data.Power = value;
		};
		BaseGameData<PlayerData>.Save(dataAction);
		int costStep = field.CostStep;
		CheckFieldIsEnabled(field._cost - costStep + field._value * costStep);
	}

	private void OnHealthValueChanged(int value, RPGPropertyField field)
	{
		Action<PlayerData> dataAction = (PlayerData data) =>
		{
			data.Health = value;
		};
		BaseGameData<PlayerData>.Save(dataAction);
		int costStep = field.CostStep;
		CheckFieldIsEnabled(field._cost - costStep + field._value * costStep);
	}

	private void OnSpeedValueChanged(int value, RPGPropertyField field)
	{
		Action<PlayerData> dataAction = (PlayerData data) =>
		{
			data.Speed = value;
		};
		BaseGameData<PlayerData>.Save(dataAction);
		int costStep = field.CostStep;
		CheckFieldIsEnabled(field._cost - costStep + field._value * costStep);
	}

	private void OnCritValueChanged(int value, RPGPropertyField field)
	{
		Action<PlayerData> dataAction = (PlayerData data) =>
		{
			data.Crit = value;
		};
		BaseGameData<PlayerData>.Save(dataAction);
		int costStep = field.CostStep;
		CheckFieldIsEnabled(field._cost - costStep + field._value * costStep);
	}

	private void OnStunnigValueChanged(int value, RPGPropertyField field)
	{
		Action<PlayerData> dataAction = (PlayerData data) =>
		{
			data.Stunning = value;
		};
		BaseGameData<PlayerData>.Save(dataAction);
		int costStep = field.CostStep;
		CheckFieldIsEnabled(field._cost - costStep + field._value * costStep);
	}

	private void CheckFieldIsEnabled(int cost)
	{
		int exp = BaseGameData<PlayerData>.Cached.Exp;
		int num = cost;
		int num2 = exp;
		if (!((exp < num) | (num < 1)))
		{
			Action<PlayerData> dataAction = (PlayerData data) =>
			{
				data.Exp -= cost;
			};
			BaseGameData<PlayerData>.Save(dataAction);
			num2 = BaseGameData<PlayerData>.Cached.Exp;
		}
		Text expText = _expText;
		string text = num2.ToString();
		expText.text = text;
		RPGPropertyField power = _power;
		power.SetEnabled(power.Cost <= num2);
		RPGPropertyField health = _health;
		health.SetEnabled(health.Cost <= num2);
		RPGPropertyField speed = _speed;
		speed.SetEnabled(speed.Cost <= num2);
		RPGPropertyField crit = _crit;
		crit.SetEnabled(crit.Cost <= num2);
		RPGPropertyField stunning = _stunning;
		stunning.SetEnabled(stunning.Cost <= num2);
	}
}
