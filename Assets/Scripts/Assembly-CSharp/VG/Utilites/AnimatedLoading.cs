using System;
using UnityEngine;
using UnityEngine.UI;

namespace VG.Utilites
{
	public class AnimatedLoading : MonoBehaviour
	{
		private enum Type
		{
			Linear,
			Radial
		}

		[SerializeField]
		private Type _type;

		[SerializeField]
		private Image _dotElement;

		[SerializeField]
		private bool _useScale = true;

		[SerializeField]
		private Vector3 _fromScale = Vector3.one;

		[SerializeField]
		private Vector3 _toScale = new Vector3(Vector3.one.x * 1.5f, Vector3.one.y * 1.5f, Vector3.one.z * 1.5f);

		[SerializeField]
		private float _scaleEffectWidth = 1f;

		[SerializeField]
		private bool _useColor;

		[SerializeField]
		private Color _fromColor = new Color(1f, 1f, 1f);

		[SerializeField]
		private Color _toColor = new Color(1f, 1f, 1f);

		[SerializeField]
		private float _colorEffectWidth = 1f;

		[SerializeField]
		private int _size = 250;

		[SerializeField]
		private uint _dotsCount = 9u;

		[SerializeField]
		private float _animationTime = 2f;

		[SerializeField]
		private bool _unscaledTime = true;

		private Image[] _dots;

		private float _cycleT;

		private float _stepT;

		private float _distT;

		private void Awake()
		{
			CreateDots();
		}

		private void Update()
		{
			Animate();
		}

		private void OnEnable()
		{
			_cycleT = 0f;
		}

		private void OnValidate()
		{
			float scaleEffectWidth = _scaleEffectWidth;
			float colorEffectWidth = _colorEffectWidth;
			ref float scaleEffectWidth2 = ref _scaleEffectWidth;
			float num;
			if (scaleEffectWidth < 0f)
			{
				num = 0f;
			}
			else
			{
				num = ((!(3.4028235E+38f < scaleEffectWidth)) ? scaleEffectWidth : 3.4028235E+38f);
			}
			scaleEffectWidth2 = num;
			ref float colorEffectWidth2 = ref _colorEffectWidth;
			float num2;
			if (colorEffectWidth < 0f)
			{
				num2 = 0f;
			}
			else
			{
				num2 = ((!(3.4028235E+38f < colorEffectWidth)) ? colorEffectWidth : 3.4028235E+38f);
			}
			colorEffectWidth2 = num2;
		}

		private void CreateDots()
		{
			if (_dotElement == null)
			{
				return;
			}
			_dots = new Image[_dotsCount];
			if (_dotsCount != 0)
			{
				int num = 0;
				while (true)
				{
					Image dotElement = _dotElement;
					Image image = UnityEngine.Object.Instantiate(dotElement, transform, worldPositionStays: false);
					_dots[num] = image;
					switch (_type)
					{
					case Type.Linear:
					{
						int size2 = _size;
						uint dotsCount = _dotsCount;
						float num8 = size2;
						image.transform.localPosition = new Vector3(((float)num + 0.5f) * (num8 / (float)dotsCount) - num8 * 0.5f, 0f);
						break;
					}
					case Type.Radial:
					{
						float num2 = num;
						float num3 = num2 * (float)Math.PI;
						float num4 = (num3 + num3) / (float)_dotsCount;
						float num5 = (float)Math.Sin(num4);
						float num6 = (float)Math.Cos(num4);
						int size = _size;
						float num7 = size;
						Vector3 localPosition = new Vector3(num5 * num7 * 0.5f, num6 * num7 * 0.5f);
						image.transform.localPosition = localPosition;
						Vector3 localEulerAngles = new Vector3(0f, 0f, num2 * -360f / (float)_dotsCount);
						image.transform.localEulerAngles = localEulerAngles;
						break;
					}
					}
					int num9 = num + 1;
					if (num9 >= _dotsCount)
					{
						break;
					}
					num = num9;
				}
			}
			_dotElement.gameObject.SetActive(value: false);
			_stepT = 1f / (float)_dotsCount;
		}

		private void Animate()
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
			int num12 = 0;
			int num13 = 0;
			int num14 = 0;
			int num15 = 0;
			int num16 = 0;
			int num17 = 0;
			int num18 = 0;
			if (_dots == null)
			{
				return;
			}
			float cycleT = _cycleT;
			float num19;
			if (_unscaledTime)
			{
				float unscaledDeltaTime = Time.unscaledDeltaTime;
				num19 = unscaledDeltaTime;
			}
			else
			{
				float deltaTime = Time.deltaTime;
				num19 = deltaTime;
			}
			uint dotsCount = _dotsCount;
			float num20 = cycleT + num19 / _animationTime;
			float num21 = ((!(1f < num20)) ? num20 : (num20 + -1f));
			_cycleT = ((!(num21 < 0f)) ? num21 : (num21 + 1f));
			if (dotsCount == 0)
			{
				return;
			}
			int num22 = 0;
			uint num23 = dotsCount;
			int num24 = num;
			int num25 = num2;
			int num26 = num3;
			int num27 = num4;
			int num28 = num5;
			int num29 = num6;
			while (true)
			{
				Image[] dots = _dots;
				float num30 = Math.Abs(_cycleT - (float)num22 / (float)num23);
				_distT = ((!(0.5f < num30)) ? num30 : (1f - num30));
				Image image = dots[num22];
				if (_useScale)
				{
					Transform transform = image.transform;
					float z = _toScale.z;
					float x = _fromScale.x;
					float y = _fromScale.y;
					float num31 = _distT / (_scaleEffectWidth * _stepT);
					float x2 = _toScale.x;
					float y2 = _toScale.y;
					float num32;
					if (num31 < 0f)
					{
						num32 = 0f;
					}
					else
					{
						num32 = ((!(1f < num31)) ? num31 : 1f);
					}
					Vector3 localScale = new Vector3(x2 + (x - x2) * num32, y2 + (y - y2) * num32, z + (_fromScale.z - z) * num32);
					transform.localScale = localScale;
				}
				else
				{
					num7 = num24;
					num8 = num25;
					num9 = num26;
					num10 = num27;
					num11 = num28;
					num12 = num29;
				}
				if (_useColor)
				{
					float r = _fromColor.r;
					float g = _fromColor.g;
					float b = _fromColor.b;
					float a = _fromColor.a;
					float num33 = _distT / (_colorEffectWidth * _stepT);
					float r2 = _toColor.r;
					float g2 = _toColor.g;
					float b2 = _toColor.b;
					float a2 = _toColor.a;
					float num34;
					if (num33 < 0f)
					{
						num34 = 0f;
					}
					else
					{
						num34 = ((!(1f < num33)) ? num33 : 1f);
					}
					image.color = new Color(r2 + (r - r2) * num34, g2 + (g - g2) * num34, b2 + (b - b2) * num34, a2 + (a - a2) * num34);
				}
				else
				{
					num13 = num7;
					num14 = num8;
					num15 = num9;
					num16 = num10;
					num17 = num11;
					num18 = num12;
				}
				int num35 = num22 + 1;
				uint dotsCount2 = _dotsCount;
				if (num35 >= dotsCount2)
				{
					break;
				}
				num22 = num35;
				num23 = dotsCount2;
				num24 = num13;
				num25 = num14;
				num26 = num15;
				num27 = num16;
				num28 = num17;
				num29 = num18;
			}
		}

		public AnimatedLoading()
		{
		}
	}
}
