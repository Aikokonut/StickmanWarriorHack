using System;
using UnityEngine;

namespace VG.Utilites
{
	[ExecuteAlways]
	public abstract class BaseColorBinder<T> : MonoBehaviour where T : Component
	{
		[SerializeField]
		[HideInInspector]
		private int _colorId;

		[SerializeField]
		[HideInInspector]
		private bool _isOverrideAlpha;

		[SerializeField]
		[HideInInspector]
		private float _alpha = 1f;

		private T _component;

		public bool IsOverrideAlpha
		{
			get
			{
				return _isOverrideAlpha;
			}
			set
			{
				_isOverrideAlpha = value;
			}
		}

		public float Alpha
		{
			get
			{
				return _alpha;
			}
			set
			{
				_alpha = value;
			}
		}

		protected T Component
		{
			get
			{
				long bits = 0L;
				if (_component == null)
				{
					GetComponent<T>();
					_component = __Rewind.Reference<T>(bits);
				}
				return _component;
			}
		}

		protected virtual void Awake()
		{
			Color colorById = ColorTheme.GetColorById(_colorId);
			Color color = new Color(a: (!_isOverrideAlpha) ? colorById.a : _alpha, r: colorById.r, g: colorById.g, b: colorById.b);
			SetColor(color);
		}

		protected virtual void OnEnable()
		{
			Action<ThemeChangedInfo> value = OnThemeChanged;
			ColorTheme.ThemeChanged += value;
			Action<ColorChangedInfo> value2 = OnColorChanged;
			ColorTheme.ColorChanged += value2;
		}

		protected virtual void OnDisable()
		{
			Action<ThemeChangedInfo> value = OnThemeChanged;
			ColorTheme.ThemeChanged -= value;
			Action<ColorChangedInfo> value2 = OnColorChanged;
			ColorTheme.ColorChanged -= value2;
		}

		protected virtual void OnValidate()
		{
			Color colorById = ColorTheme.GetColorById(_colorId);
			Color color = new Color(a: (!_isOverrideAlpha) ? colorById.a : _alpha, r: colorById.r, g: colorById.g, b: colorById.b);
			SetColor(color);
		}

		public void SetColor(int colorId)
		{
			_colorId = colorId;
			Color colorById = ColorTheme.GetColorById(colorId);
			Color color = new Color(a: (!_isOverrideAlpha) ? colorById.a : _alpha, r: colorById.r, g: colorById.g, b: colorById.b);
			SetColor(color);
		}

		public void SetColor(string colorName)
		{
			SetColor(ColorTheme.GetColorId(colorName));
		}

		protected abstract void SetColor(Color color);

		private void UpdateColor(Color color)
		{
			SetColor(new Color(a: (!_isOverrideAlpha) ? color.a : _alpha, r: color.r, g: color.g, b: color.b));
		}

		private void OnThemeChanged(ThemeChangedInfo info)
		{
			Color colorById = ColorTheme.GetColorById(_colorId);
			Color color = new Color(a: (!_isOverrideAlpha) ? colorById.a : _alpha, r: colorById.r, g: colorById.g, b: colorById.b);
			SetColor(color);
		}

		private void OnColorChanged(ColorChangedInfo info)
		{
			int themeIndex = info.ThemeIndex;
			if (themeIndex == ColorTheme.Index)
			{
				int colorId = info.ColorId;
				if (colorId == _colorId && ColorTheme.GetColorNameById(colorId) != null)
				{
					Color color = new Color(info.Color.r, info.Color.g, info.Color.b, _isOverrideAlpha ? _alpha : info.Color.a);
					SetColor(color);
				}
			}
		}
	}
}
