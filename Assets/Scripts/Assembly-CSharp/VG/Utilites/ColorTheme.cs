using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace VG.Utilites
{
	public static class ColorTheme
	{
		private static ColorThemeResource _resource;

		[CompilerGenerated]
		private static Action<ThemeChangedInfo> m_ThemeChanged;

		[CompilerGenerated]
		private static Action<ColorChangedInfo> m_ColorChanged;

		public static int Index
		{
			get
			{
				if (Check())
				{
					return _resource.CurrentIndex;
				}
				return -1;
			}
		}

		public static string Name
		{
			get
			{
				if (Check())
				{
					return _resource.CurrentName;
				}
				return null;
			}
		}

		public static IEnumerable<string> Themes
		{
			get
			{
				if (Check())
				{
					return _resource.Themes;
				}
				return null;
			}
		}

		public static IEnumerable<string> Colors
		{
			get
			{
				if (Check())
				{
					List<ColorData> colors = (List<ColorData>)_resource.Colors;
					Func<ColorData, string> selector = (ColorData c) => c.Name;
					return colors.Select(selector);
				}
				return null;
			}
		}

		public static event Action<ThemeChangedInfo> ThemeChanged
		{
			[CompilerGenerated]
			add
			{
				Action<ThemeChangedInfo> action = ColorTheme.m_ThemeChanged;
				while (true)
				{
					Delegate obj = Delegate.Combine(action, value);
					Action<ThemeChangedInfo> value2;
					if ((object)obj != null)
					{
						Action<ThemeChangedInfo> action2 = obj as Action<ThemeChangedInfo>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<ThemeChangedInfo> action3 = Interlocked.CompareExchange(ref ColorTheme.m_ThemeChanged, value2, action);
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
				Action<ThemeChangedInfo> action = ColorTheme.m_ThemeChanged;
				while (true)
				{
					Delegate obj = Delegate.Remove(action, value);
					Action<ThemeChangedInfo> value2;
					if ((object)obj != null)
					{
						Action<ThemeChangedInfo> action2 = obj as Action<ThemeChangedInfo>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<ThemeChangedInfo> action3 = Interlocked.CompareExchange(ref ColorTheme.m_ThemeChanged, value2, action);
					if ((object)action3 == action)
					{
						break;
					}
					action = action3;
				}
			}
		}

		public static event Action<ColorChangedInfo> ColorChanged
		{
			[CompilerGenerated]
			add
			{
				Action<ColorChangedInfo> action = ColorTheme.m_ColorChanged;
				while (true)
				{
					Delegate obj = Delegate.Combine(action, value);
					Action<ColorChangedInfo> value2;
					if ((object)obj != null)
					{
						Action<ColorChangedInfo> action2 = obj as Action<ColorChangedInfo>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<ColorChangedInfo> action3 = Interlocked.CompareExchange(ref ColorTheme.m_ColorChanged, value2, action);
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
				Action<ColorChangedInfo> action = ColorTheme.m_ColorChanged;
				while (true)
				{
					Delegate obj = Delegate.Remove(action, value);
					Action<ColorChangedInfo> value2;
					if ((object)obj != null)
					{
						Action<ColorChangedInfo> action2 = obj as Action<ColorChangedInfo>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<ColorChangedInfo> action3 = Interlocked.CompareExchange(ref ColorTheme.m_ColorChanged, value2, action);
					if ((object)action3 == action)
					{
						break;
					}
					action = action3;
				}
			}
		}

		public static void Set(int index)
		{
			if (Check())
			{
				ColorThemeResource resource = _resource;
				if (resource.CurrentIndex != index)
				{
					resource.CurrentIndex = index;
				}
			}
		}

		public static void Set(string name)
		{
			if (Check() && !(name == _resource.CurrentName))
			{
				_resource.CurrentName = name;
			}
		}

		public static void SetNext()
		{
			if (Check())
			{
				ColorThemeResource resource = _resource;
				int currentIndex = resource.CurrentIndex;
				_resource.CurrentIndex = ((resource.Themes.Count() > currentIndex + 1) ? (currentIndex + 1) : 0);
			}
		}

		public static void SetPrev()
		{
			if (Check())
			{
				ColorThemeResource resource = _resource;
				int num = resource.CurrentIndex + -1;
				ColorThemeResource colorThemeResource;
				int currentIndex;
				if (0 >= num)
				{
					int num2 = resource.Themes.Count();
					colorThemeResource = _resource;
					currentIndex = num2 + -1;
				}
				else
				{
					colorThemeResource = resource;
					currentIndex = num;
				}
				colorThemeResource.CurrentIndex = currentIndex;
			}
		}

		public static int GetColorId(int colorIndex)
		{
			if (Check())
			{
				return _resource.GetColorId(colorIndex);
			}
			return -1;
		}

		public static int GetColorId(string colorName)
		{
			if (Check())
			{
				return _resource.GetColorId(colorName);
			}
			return -1;
		}

		public static Color GetColorById(int colorId)
		{
			float r;
			float g;
			float b;
			float a;
			if (Check())
			{
				ColorThemeResource resource = _resource;
				Color colorById = resource.GetColorById(resource.CurrentIndex, colorId);
				r = colorById.r;
				g = colorById.g;
				b = colorById.b;
				a = colorById.a;
			}
			else
			{
				r = 0f;
				g = 0f;
				b = 0f;
				a = 0f;
			}
			return new Color(r, g, b, a);
		}

		public static string GetColorNameById(int colorId)
		{
			if (Check())
			{
				return _resource.GetColorNameById(colorId);
			}
			return null;
		}

		public static Color GetColor(int colorIndex)
		{
			float r;
			float g;
			float b;
			float a;
			if (Check())
			{
				ColorThemeResource resource = _resource;
				Color color = resource.GetColor(resource.CurrentIndex, colorIndex);
				r = color.r;
				g = color.g;
				b = color.b;
				a = color.a;
			}
			else
			{
				r = 0f;
				g = 0f;
				b = 0f;
				a = 0f;
			}
			return new Color(r, g, b, a);
		}

		public static Color GetColor(string colorName)
		{
			float r;
			float g;
			float b;
			float a;
			if (Check())
			{
				ColorThemeResource resource = _resource;
				Color color = resource.GetColor(resource.CurrentName, colorName);
				r = color.r;
				g = color.g;
				b = color.b;
				a = color.a;
			}
			else
			{
				r = 0f;
				g = 0f;
				b = 0f;
				a = 0f;
			}
			return new Color(r, g, b, a);
		}

		public static void SetColor(int colorIndex, Color color)
		{
			if (Check())
			{
				ColorThemeResource resource = _resource;
				resource.SetColor(resource.CurrentIndex, colorIndex, color);
			}
		}

		public static void SetColor(string colorName, Color color)
		{
			if (Check())
			{
				ColorThemeResource resource = _resource;
				resource.SetColor(resource.CurrentName, colorName, color);
			}
		}

		private static bool Check()
		{
			Init();
			bool flag = _resource != null;
			if (!flag)
			{
				Debug.LogError("ColorTheme: resource file is not found!");
			}
			return flag;
		}

		private static void Init()
		{
			if (_resource != null)
			{
				return;
			}
			_resource = Resources.Load<ColorThemeResource>("ColorTheme/ColorThemeResource");
			ColorThemeResource resource = _resource;
			Action<int> value = (int index) =>
			{
				Action<ThemeChangedInfo> themeChanged = ColorTheme.m_ThemeChanged;
				if (themeChanged != null)
				{
					ThemeChangedInfo obj = new ThemeChangedInfo(index, _resource.CurrentName);
					themeChanged(obj);
				}
			};
			resource.ThemeChanged += value;
			ColorThemeResource resource2 = _resource;
			Action<int, int, Color> value2 = (int themeIndex, int colorIndex, Color color) =>
			{
				Action<ColorChangedInfo> colorChanged = ColorTheme.m_ColorChanged;
				if (colorChanged != null)
				{
					string themeName = _resource.Themes.ElementAt(themeIndex);
					int colorId = _resource.GetColorId(colorIndex);
					string colorName = _resource.Colors.ElementAt(colorIndex).Name;
					ColorChangedInfo obj = new ColorChangedInfo(themeIndex, themeName, colorId, colorIndex, colorName, color);
					colorChanged(obj);
				}
			};
			resource2.ColorChanged += value2;
		}
	}
}
