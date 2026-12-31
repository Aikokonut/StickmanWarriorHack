using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class RPGPropertyField : MonoBehaviour
{
	[SerializeField]
	public Button _button;

	[SerializeField]
	public Text _valueText;

	[SerializeField]
	public Text _costText;

	[SerializeField]
	public int _startValue = 1;

	[SerializeField]
	public int _maxValue = 10;

	[SerializeField]
	private int _valueStep = 1;

	[SerializeField]
	public int _cost = 100;

	[SerializeField]
	public int _costStep = 50;

	[SerializeField]
	public GameObject _coin;

	[SerializeField]
	public Text _maxText;

	[CompilerGenerated]
	private Action<int, RPGPropertyField> m_ValueChanged;

	public int _value;

	public int StartValue => _startValue;

	public int MaxValue => _maxValue;

	public int Value
	{
		get
		{
			return _startValue + _valueStep * _value;
		}
		set
		{
			int startValue = _startValue;
			int valueStep = _valueStep;
			Text valueText = _valueText;
			int num = _maxValue / valueStep;
			int num2 = (value - startValue) / valueStep;
			string text = (startValue + (_value = ((num2 >= 0) ? ((num2 >= num) ? num : num2) : 0)) * valueStep).ToString();
			valueText.text = text;
			Text costText = _costText;
			string text2 = (_cost + _value * _costStep).ToString();
			costText.text = text2;
			if (_startValue + _valueStep * _value >= _maxValue)
			{
				_coin.SetActive(value: false);
				_maxText.gameObject.SetActive(value: true);
				_button.interactable = false;
			}
		}
	}

	public int ValueStep => _valueStep;

	public int Cost => _cost + _value * _costStep;

	public int CostStep => _costStep;

	public event Action<int, RPGPropertyField> ValueChanged
	{
		[CompilerGenerated]
		add
		{
			Action<int, RPGPropertyField> action = this.m_ValueChanged;
			while (true)
			{
				Delegate obj = Delegate.Combine(action, value);
				Action<int, RPGPropertyField> value2;
				if ((object)obj != null)
				{
					Action<int, RPGPropertyField> action2 = obj as Action<int, RPGPropertyField>;
					value2 = action2;
				}
				else
				{
					value2 = null;
				}
				Action<int, RPGPropertyField> action3 = Interlocked.CompareExchange(ref this.m_ValueChanged, value2, action);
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
			Action<int, RPGPropertyField> action = this.m_ValueChanged;
			while (true)
			{
				Delegate obj = Delegate.Remove(action, value);
				Action<int, RPGPropertyField> value2;
				if ((object)obj != null)
				{
					Action<int, RPGPropertyField> action2 = obj as Action<int, RPGPropertyField>;
					value2 = action2;
				}
				else
				{
					value2 = null;
				}
				Action<int, RPGPropertyField> action3 = Interlocked.CompareExchange(ref this.m_ValueChanged, value2, action);
				if ((object)action3 == action)
				{
					break;
				}
				action = action3;
			}
		}
	}

	private void Awake()
	{
		Button.ButtonClickedEvent onClick = _button.onClick;
		UnityAction call = OnClicked;
		onClick.AddListener(call);
		_maxText.gameObject.SetActive(value: false);
	}

	private void OnDestroy()
	{
		_button.onClick.RemoveAllListeners();
	}

	public void SetEnabled(bool isEnabled)
	{
		Button button = _button;
		byte interactable = ((isEnabled && _startValue + _valueStep * _value < _maxValue) ? ((byte)1) : ((byte)0));
		button.interactable = interactable != 0;
	}

	private void OnClicked()
	{
		int valueStep = _valueStep;
		Value = valueStep + _startValue + valueStep * _value;
		Action<int, RPGPropertyField> action = this.m_ValueChanged;
		if (action != null)
		{
			action(Value, this);
		}
	}
}
