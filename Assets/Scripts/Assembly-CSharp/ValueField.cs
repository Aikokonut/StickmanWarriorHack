using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VG.Utilites;

public class ValueField : MonoBehaviour
{
	private int _value;

	[SerializeField]
	private Text _valueText;

	[SerializeField]
	private Button _lessButton;

	[SerializeField]
	private Button _moreButton;

	public bool IsOnOff;

	public int MinValue;

	public int MaxValue = 10;

	public int DefaultValue;

	public Color MinColor = new Color(1f, 1f, 1f);

	public Color MaxColor = new Color(1f, 1f, 1f);

	public string[] ValueNames;

	[CompilerGenerated]
	private Action<int> m_ValueChanged;

	public int Value
	{
		get
		{
			return _value;
		}
		set
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2523 Add)");
			long num = 0L;
			int minValue = MinValue;
			int maxValue = MaxValue;
			ref int value2 = ref _value;
			int num2;
			if (value < minValue)
			{
				num2 = minValue;
			}
			else
			{
				num2 = ((value >= maxValue) ? maxValue : value);
			}
			int num3 = (value2 = num2);
			Text valueText = _valueText;
			float num4 = (float)(num3 - minValue) / (float)(maxValue - minValue);
			float r = MinColor.r;
			float g = MinColor.g;
			float b = MinColor.b;
			float a = MinColor.a;
			float r2 = MaxColor.r;
			float g2 = MaxColor.g;
			float b2 = MaxColor.b;
			float a2 = MaxColor.a;
			float num5;
			if (num4 < 0f)
			{
				num5 = 0f;
			}
			else
			{
				num5 = ((!(1f < num4)) ? num4 : 1f);
			}
			Color color = new Color(r + (r2 - r) * num5, g + (g2 - g) * num5, b + (b2 - b) * num5, a + (a2 - a) * num5);
			valueText.color = color;
			_lessButton.interactable = _value != MinValue;
			_moreButton.interactable = _value != MaxValue;
			Text text;
			string key;
			Text text3;
			string text4;
			if (IsOnOff)
			{
				text = _valueText;
				key = ((_value != 0) ? "on" : "off");
			}
			else
			{
				string[] valueNames = ValueNames;
				int value3 = _value;
				Text valueText2 = _valueText;
				if (valueNames.Length <= value3)
				{
					string text2 = _value.ToString();
					text3 = valueText2;
					text4 = text2;
					goto IL_01dc;
				}
				key = valueNames[value3];
				text = valueText2;
			}
			string value4 = Sl.GetValue(key);
			text3 = text;
			text4 = value4;
			goto IL_01dc;
			IL_01dc:
			text3.text = text4;
			Action<int> action = this.m_ValueChanged;
			if (action != null)
			{
				action(_value);
			}
		}
	}

	public string ValueName => ValueNames[_value];

	public event Action<int> ValueChanged
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = this.m_ValueChanged;
			while (true)
			{
				Delegate obj = Delegate.Combine(action, value);
				Action<int> value2;
				if ((object)obj != null)
				{
					Action<int> action2 = obj as Action<int>;
					value2 = action2;
				}
				else
				{
					value2 = null;
				}
				Action<int> action3 = Interlocked.CompareExchange(ref this.m_ValueChanged, value2, action);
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
			Action<int> action = this.m_ValueChanged;
			while (true)
			{
				Delegate obj = Delegate.Remove(action, value);
				Action<int> value2;
				if ((object)obj != null)
				{
					Action<int> action2 = obj as Action<int>;
					value2 = action2;
				}
				else
				{
					value2 = null;
				}
				Action<int> action3 = Interlocked.CompareExchange(ref this.m_ValueChanged, value2, action);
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
		if (IsOnOff)
		{
			MinValue = 0;
			MaxValue = 1;
		}
		int num = ValueNames.Length;
		if (num != 0)
		{
			MinValue = 0;
			MaxValue = num + -1;
		}
		Button.ButtonClickedEvent onClick = _moreButton.onClick;
		UnityAction call = () =>
		{
			Value = _value + 1;
		};
		onClick.AddListener(call);
		Button.ButtonClickedEvent onClick2 = _lessButton.onClick;
		UnityAction call2 = () =>
		{
			Value = _value + -1;
		};
		onClick2.AddListener(call2);
	}

	private void Start()
	{
		Value = DefaultValue;
	}

	private void OnDestroy()
	{
		_lessButton.onClick.RemoveAllListeners();
		_moreButton.onClick.RemoveAllListeners();
	}

	public static StickmanType ParseStickmanType(string prefix, string value)
	{
		string value2;
		if (value != "Simple")
		{
			string text = prefix + value;
			value2 = text;
		}
		else
		{
			value2 = prefix;
		}
		return (StickmanType)Enum.Parse(typeof(StickmanType), value2);
	}
}
