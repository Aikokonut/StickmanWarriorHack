using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VG.Utilites
{
	public class ListField : MonoBehaviour
	{
		[SerializeField]
		private Button _prevButton;

		[SerializeField]
		private Button _nextButton;

		[SerializeField]
		private Text _valueText;

		[SerializeField]
		private int _minValue = 1;

		[SerializeField]
		private int _maxValue = 10;

		[SerializeField]
		private bool _loop;

		[SerializeField]
		private string[] _textValues;

		[SerializeField]
		private bool _useColors;

		[SerializeField]
		private Color _minColor = new Color(1f, 1f, 1f);

		[SerializeField]
		private Color _maxColor = new Color(1f, 1f, 1f);

		[CompilerGenerated]
		private Action<int> m_ValueChanged;

		private bool _isInited;

		private bool _isInteractable;

		private int _value;

		private Color _color;

		public bool IsInteractable
		{
			get
			{
				return _isInteractable;
			}
			set
			{
				Button nextButton = _nextButton;
				_isInteractable = value;
				Button prevButton = _prevButton;
				nextButton.interactable = value;
				prevButton.interactable = value;
			}
		}

		public int Value
		{
			get
			{
				return _value;
			}
			set
			{
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%2928 Add)");
				long bits = 0L;
				long num = 0L;
				Init();
				int minValue = _minValue;
				int maxValue = _maxValue;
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
				value2 = num2;
				if (_nextButton != null)
				{
					Button nextButton = _nextButton;
					byte interactable;
					if (_loop)
					{
						if ((object)nextButton == null)
						{
							goto IL_0329;
						}
						interactable = 1;
					}
					else
					{
						interactable = ((_value != _maxValue) ? ((byte)1) : ((byte)0));
					}
					nextButton.interactable = interactable != 0;
				}
				if (_prevButton != null)
				{
					Button prevButton = _prevButton;
					byte interactable2;
					if (_loop)
					{
						if ((object)prevButton == null)
						{
							goto IL_0329;
						}
						interactable2 = 1;
					}
					else
					{
						interactable2 = ((_value != _minValue) ? ((byte)1) : ((byte)0));
					}
					prevButton.interactable = interactable2 != 0;
				}
				string[] textValues = _textValues;
				int num3 = _value - _minValue;
				string textValue;
				if (textValues.Length > num3)
				{
					textValue = textValues[num3];
				}
				else
				{
					string text = _value.ToString();
					textValue = text;
				}
				TextValue = textValue;
				string textValue2 = TextValue;
				Func<string, string> textValueProcessor = TextValueProcessor;
				Text valueText = _valueText;
				string text2;
				if (textValueProcessor != null)
				{
					textValueProcessor(textValue2);
					text2 = __Rewind.Reference<string>(bits);
				}
				else
				{
					text2 = textValue2;
				}
				valueText.text = text2;
				Text valueText2 = _valueText;
				float r3;
				float g3;
				float b3;
				float a3;
				if (_useColors)
				{
					float r = _maxColor.r;
					float g = _maxColor.g;
					float b = _maxColor.b;
					float a = _maxColor.a;
					float num4 = (float)num3 / (float)(_maxValue - _minValue);
					float r2 = _minColor.r;
					float g2 = _minColor.g;
					float b2 = _minColor.b;
					float a2 = _minColor.a;
					float num5;
					if (num4 < 0f)
					{
						num5 = 0f;
					}
					else
					{
						num5 = ((!(1f < num4)) ? num4 : 1f);
					}
					r3 = r2 + (r - r2) * num5;
					g3 = g2 + (g - g2) * num5;
					b3 = b2 + (b - b2) * num5;
					a3 = a2 + (a - a2) * num5;
				}
				else
				{
					float r4 = _color.r;
					float g4 = _color.g;
					float b4 = _color.b;
					float a4 = _color.a;
					g3 = g4;
					b3 = b4;
					a3 = a4;
					r3 = r4;
				}
				Color color = new Color(r3, g3, b3, a3);
				valueText2.color = color;
				Action<int> action = this.m_ValueChanged;
				if (action != null)
				{
					num = (num & 0xFFFFFFFFL) | (long)(((ulong)(uint)_value & 0xFFFFFFFFuL) << 32);
					action(__Rewind.Opaque<int>("__frame()"));
				}
				return;
				IL_0329:
				throw new NullReferenceException();
			}
		}

		public string TextValue { get; private set; }

		public int MinValue
		{
			get
			{
				return _minValue;
			}
			set
			{
				int value2 = _value;
				_minValue = value;
				if (value > value2)
				{
					Value = value;
				}
				else if (_prevButton != null)
				{
					Button prevButton = _prevButton;
					byte interactable = ((_loop || _value != _minValue) ? ((byte)1) : ((byte)0));
					prevButton.interactable = interactable != 0;
				}
			}
		}

		public int MaxValue
		{
			get
			{
				return _maxValue;
			}
			set
			{
				int value2 = _value;
				_maxValue = value;
				if (value2 > value)
				{
					Value = value;
				}
				else if (_nextButton != null)
				{
					Button nextButton = _nextButton;
					byte interactable = ((_loop || _value != _maxValue) ? ((byte)1) : ((byte)0));
					nextButton.interactable = interactable != 0;
				}
			}
		}

		public bool IsLoop
		{
			get
			{
				return _loop;
			}
			set
			{
				_loop = value;
			}
		}

		public string[] TextValues
		{
			get
			{
				return _textValues;
			}
			set
			{
				_textValues = value;
			}
		}

		public bool IsUseColors
		{
			get
			{
				return _useColors;
			}
			set
			{
				_useColors = value;
			}
		}

		public Color MinColor
		{
			get
			{
				return _minColor;
			}
			set
			{
				_minColor = value;
			}
		}

		public Color MaxColor
		{
			get
			{
				return _maxColor;
			}
			set
			{
				_maxColor = value;
			}
		}

		public Func<string, string> TextValueProcessor { get; set; }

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
			if (_prevButton != null)
			{
				Button.ButtonClickedEvent onClick = _prevButton.onClick;
				UnityAction call = Prev;
				onClick.AddListener(call);
			}
			if (_nextButton != null)
			{
				Button.ButtonClickedEvent onClick2 = _nextButton.onClick;
				UnityAction call2 = Next;
				onClick2.AddListener(call2);
			}
			Init();
		}

		public void Next()
		{
			int num = _value + 1;
			int value;
			if (num <= _maxValue)
			{
				value = num;
			}
			else
			{
				value = ((!_loop) ? num : _minValue);
			}
			Value = value;
		}

		public void Prev()
		{
			int num = _value + -1;
			int value;
			if (_minValue <= num)
			{
				value = num;
			}
			else
			{
				value = ((!_loop) ? num : _maxValue);
			}
			Value = value;
		}

		private void Init()
		{
			if (!_isInited)
			{
				Text valueText = _valueText;
				_isInited = true;
				Color color = valueText.color;
				bool useColors = _useColors;
				_color = color;
				if (useColors)
				{
					Text valueText2 = _valueText;
					valueText2.color = _minColor;
				}
			}
		}
	}
}
