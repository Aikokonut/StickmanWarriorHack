using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace VG.Utilites
{
	public class ColorThemeResource : ScriptableObject
	{
		private static ColorThemeResource _instance;

		[SerializeField]
		[HideInInspector]
		private int _lastId;

		[SerializeField]
		[HideInInspector]
		private int _current;

		[SerializeField]
		[HideInInspector]
		private List<string> _themes = new List<string> { "Default" };

		[SerializeField]
		[HideInInspector]
		private List<ColorData> _colors = new List<ColorData>
		{
			new ColorData(0, 1)
		};

		[SerializeField]
		[HideInInspector]
		private List<bool> _themesFoldouts = new List<bool> { (byte)__Rewind.Opaque<long>("__frame()") != 0 };

		[SerializeField]
		[HideInInspector]
		private bool _isLogEnabled;

		[CompilerGenerated]
		private Action<int> m_ThemeChanged;

		[CompilerGenerated]
		private Action<int, int, Color> m_ColorChanged;

		public int CurrentIndex
		{
			get
			{
				return _current;
			}
			set
			{
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%383 Add)");
				long num = 0L;
				if (CheckTheme(value))
				{
					Action<int> action = this.m_ThemeChanged;
					_current = value;
					if (action != null)
					{
						num = (num & 0xFFFFFFFFL) | (long)(((ulong)(uint)value & 0xFFFFFFFFuL) << 32);
						action(__Rewind.Opaque<int>("__frame()"));
					}
				}
			}
		}

		public string CurrentName
		{
			get
			{
				long bits = 0L;
				_ = _themes[_current];
				return __Rewind.Reference<string>(bits);
			}
			set
			{
				__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%392 Add)");
				int index = 0;
				if (CheckTheme(value, out index))
				{
					Action<int> action = this.m_ThemeChanged;
					_current = index;
					action?.Invoke(__Rewind.Opaque<int>("__frame()"));
				}
			}
		}

		public IEnumerable<string> Themes => _themes;

		public IEnumerable<ColorData> Colors => _colors;

		public bool IsLogEnabled
		{
			get
			{
				return _isLogEnabled;
			}
			set
			{
				_isLogEnabled = value;
			}
		}

		public event Action<int> ThemeChanged
		{
			[CompilerGenerated]
			add
			{
				Action<int> action = this.m_ThemeChanged;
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
					Action<int> action3 = Interlocked.CompareExchange(ref this.m_ThemeChanged, value2, action);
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
				Action<int> action = this.m_ThemeChanged;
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
					Action<int> action3 = Interlocked.CompareExchange(ref this.m_ThemeChanged, value2, action);
					if ((object)action3 == action)
					{
						break;
					}
					action = action3;
				}
			}
		}

		public event Action<int, int, Color> ColorChanged
		{
			[CompilerGenerated]
			add
			{
				Action<int, int, Color> action = this.m_ColorChanged;
				while (true)
				{
					Delegate obj = Delegate.Combine(action, value);
					Action<int, int, Color> value2;
					if ((object)obj != null)
					{
						Action<int, int, Color> action2 = obj as Action<int, int, Color>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<int, int, Color> action3 = Interlocked.CompareExchange(ref this.m_ColorChanged, value2, action);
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
				Action<int, int, Color> action = this.m_ColorChanged;
				while (true)
				{
					Delegate obj = Delegate.Remove(action, value);
					Action<int, int, Color> value2;
					if ((object)obj != null)
					{
						Action<int, int, Color> action2 = obj as Action<int, int, Color>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<int, int, Color> action3 = Interlocked.CompareExchange(ref this.m_ColorChanged, value2, action);
					if ((object)action3 == action)
					{
						break;
					}
					action = action3;
				}
			}
		}

		public void AddTheme(string themeName)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%1179 Add)");
			if (CheckThemeAvailable(themeName))
			{
				_themes.Add(themeName);
				List<bool> themesFoldouts = _themesFoldouts;
				themesFoldouts.Add((byte)__Rewind.Opaque<long>("__frame()") != 0);
				List<ColorData> colors = _colors;
				Action<ColorData> action = (ColorData c) =>
				{
					__Rewind.Note("4 part(s) of this method were not recovered: call argument was not captured");
					List<Color> colors2 = c.Colors;
					Color item = new Color(__Rewind.Opaque<float>("__missing_argument()"), __Rewind.Opaque<float>("__missing_argument()"), __Rewind.Opaque<float>("__missing_argument()"), __Rewind.Opaque<float>("__missing_argument()"));
					colors2.Add(item);
				};
				colors.ForEach(action);
			}
		}

		public void SetThemeName(int themeIndex, string themeName)
		{
			if (CheckTheme(themeIndex) && CheckThemeAvailable(themeName))
			{
				_themes[themeIndex] = themeName;
			}
		}

		public void RemoveTheme(int themeIndex)
		{
			int themeIndex2 = themeIndex;
			if (CheckTheme(themeIndex))
			{
				_themes.RemoveAt(themeIndex2);
				_themesFoldouts.RemoveAt(themeIndex2);
				List<ColorData> colors = _colors;
				Action<ColorData> action = (ColorData c) =>
				{
					c.Colors.RemoveAt(themeIndex2);
				};
				colors.ForEach(action);
			}
		}

		public bool GetThemeFoldout(int themeIndex)
		{
			byte b = 0;
			if (CheckTheme(themeIndex))
			{
				_ = _themesFoldouts[themeIndex];
				return b != 0;
			}
			return false;
		}

		public void SetThemeFoldout(int themeIndex, bool value)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%350 Add)");
			if (CheckTheme(themeIndex))
			{
				List<bool> themesFoldouts = _themesFoldouts;
				themesFoldouts[themeIndex] = (byte)__Rewind.Opaque<long>("__frame()") != 0;
			}
		}

		public void AddColor()
		{
			List<string> themes = _themes;
			int id = ++_lastId;
			int count = themes.Count;
			ColorData colorData = new ColorData(id, count);
			ColorData color = colorData;
			List<ColorData> colors = _colors;
			Predicate<ColorData> match = (ColorData c) => c.Name == color.Name;
			if (colors.Exists(match))
			{
				color.Name += " new";
			}
			_colors.Add(color);
		}

		public int GetColorId(int colorIndex)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: load: address without a typed base");
			long num = 0L;
			if (CheckColor(colorIndex))
			{
				_ = _colors[colorIndex];
				return __Rewind.Opaque<int>("__load4((local1 + 16L))");
			}
			return -1;
		}

		public int GetColorId(string colorName)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: load: address without a typed base");
			long num = 0L;
			int index = 0;
			if (CheckColor(colorName, out index))
			{
				_ = _colors[index];
				return __Rewind.Opaque<int>("__load4((local2 + 16L))");
			}
			return -1;
		}

		public unsafe Color GetColorById(int themeIndex, int colorId)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			ColorData color = null;
			float r;
			float g;
			float b;
			float a;
			if (CheckTheme(themeIndex))
			{
				if (CheckColorId(colorId, out color))
				{
					_ = color.Colors[themeIndex];
					r = *(float*)(&num);
					g = *(float*)(&num2);
					b = *(float*)(&num3);
					a = *(float*)(&num4);
				}
				else
				{
					r = 0f;
					g = 0f;
					b = 0f;
					a = 0f;
				}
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

		public string GetColorNameById(int colorId)
		{
			ColorData color = null;
			if (CheckColorId(colorId, out color))
			{
				return color.Name;
			}
			return null;
		}

		public unsafe Color GetColor(int themeIndex, int colorIndex)
		{
			__Rewind.Note("2 part(s) of this method were not recovered: load: address without a typed base; an instance method called on an object of a type it cannot be called on");
			long num = 0L;
			int num2 = 0;
			int num3 = 0;
			float r;
			float g;
			float b;
			float a;
			if (CheckTheme(themeIndex))
			{
				if (CheckColor(colorIndex))
				{
					_ = _colors[colorIndex];
					_ = __Rewind.Opaque<List<Color>>("__receiver(__load8((local5 + 32L)))")[themeIndex];
					int num4 = (int)num;
					int num5 = (int)((ulong)num >> 32);
					r = *(float*)(&num4);
					g = *(float*)(&num5);
					b = *(float*)(&num2);
					a = *(float*)(&num3);
				}
				else
				{
					r = 0f;
					g = 0f;
					b = 0f;
					a = 0f;
				}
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

		public unsafe Color GetColor(string themeName, string colorName)
		{
			__Rewind.Note("2 part(s) of this method were not recovered: load: address without a typed base; an instance method called on an object of a type it cannot be called on");
			long num = 0L;
			int num2 = 0;
			int num3 = 0;
			int index = 0;
			int index2 = 0;
			float r;
			float g;
			float b;
			float a;
			if (CheckTheme(themeName, out index2))
			{
				if (CheckColor(colorName, out index))
				{
					_ = _colors[index];
					_ = __Rewind.Opaque<List<Color>>("__receiver(__load8((local7 + 32L)))")[index2];
					int num4 = (int)num;
					int num5 = (int)((ulong)num >> 32);
					r = *(float*)(&num4);
					g = *(float*)(&num5);
					b = *(float*)(&num2);
					a = *(float*)(&num3);
				}
				else
				{
					r = 0f;
					g = 0f;
					b = 0f;
					a = 0f;
				}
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

		public void SetColorName(int colorIndex, string colorName)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: store: address without a typed base");
			long num = 0L;
			if (CheckColor(colorIndex) && CheckColorAvailable(colorName))
			{
				_ = _colors[colorIndex];
				__Rewind.Effect("__store8((local0 + 24L), colorName)");
			}
		}

		public void SetColor(int themeIndex, int colorIndex, Color color)
		{
			__Rewind.Note("3 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on; Frame value used as data (%1274 Add); Frame value used as data (%1277 Add)");
			long num = 0L;
			long num2 = 0L;
			if (CheckTheme(themeIndex) && CheckColor(colorIndex))
			{
				_ = _colors[colorIndex];
				__Rewind.Opaque<ColorData>("__receiver(local4)").SetColor(themeIndex, color);
				Action<int, int, Color> action = this.m_ColorChanged;
				if (action != null)
				{
					num = (num & -4294967296L) | (long)((ulong)(uint)BitConverter.SingleToInt32Bits(color.r) & 0xFFFFFFFFuL);
					num = (num & 0xFFFFFFFFL) | (long)(((ulong)(uint)BitConverter.SingleToInt32Bits(color.g) & 0xFFFFFFFFuL) << 32);
					num2 = (num2 & -4294967296L) | (long)((ulong)(uint)BitConverter.SingleToInt32Bits(color.b) & 0xFFFFFFFFuL);
					num2 = (num2 & 0xFFFFFFFFL) | (long)(((ulong)(uint)BitConverter.SingleToInt32Bits(color.a) & 0xFFFFFFFFuL) << 32);
					action(__Rewind.Opaque<int>("__frame()"), __Rewind.Opaque<int>("__frame()"), default);
				}
			}
		}

		public void SetColor(string themeName, string colorName, Color color)
		{
			__Rewind.Note("3 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on; Frame value used as data (%1295 Add); Frame value used as data (%1298 Add)");
			long num = 0L;
			long num2 = 0L;
			int index = 0;
			int index2 = 0;
			if (CheckTheme(themeName, out index2) && CheckColor(colorName, out index))
			{
				_ = _colors[index];
				__Rewind.Opaque<ColorData>("__receiver(local6)").SetColor(index2, color);
				Action<int, int, Color> action = this.m_ColorChanged;
				if (action != null)
				{
					num = (num & -4294967296L) | (long)((ulong)(uint)BitConverter.SingleToInt32Bits(color.r) & 0xFFFFFFFFuL);
					num = (num & 0xFFFFFFFFL) | (long)(((ulong)(uint)BitConverter.SingleToInt32Bits(color.g) & 0xFFFFFFFFuL) << 32);
					num2 = (num2 & -4294967296L) | (long)((ulong)(uint)BitConverter.SingleToInt32Bits(color.b) & 0xFFFFFFFFuL);
					num2 = (num2 & 0xFFFFFFFFL) | (long)(((ulong)(uint)BitConverter.SingleToInt32Bits(color.a) & 0xFFFFFFFFuL) << 32);
					action(__Rewind.Opaque<int>("__frame()"), __Rewind.Opaque<int>("__frame()"), default);
				}
			}
		}

		public void RemoveColor(int colorIndex)
		{
			if (CheckColor(colorIndex))
			{
				_colors.RemoveAt(colorIndex);
			}
		}

		public void MoveColorUp(int colorIndex)
		{
			long bits = 0L;
			if (CheckColor(colorIndex))
			{
				_ = _colors[colorIndex];
				_colors.RemoveAt(colorIndex);
				_colors.Insert(colorIndex + -1, __Rewind.Reference<ColorData>(bits));
			}
		}

		public void MoveColorDown(int colorIndex)
		{
			long bits = 0L;
			if (CheckColor(colorIndex))
			{
				_ = _colors[colorIndex];
				_colors.RemoveAt(colorIndex);
				_colors.Insert(colorIndex + 1, __Rewind.Reference<ColorData>(bits));
			}
		}

		private bool CheckTheme(int themeIndex)
		{
			int count = _themes.Count;
			if ((uint)themeIndex >= (uint)count)
			{
				Log(string.Format("{0}: theme index {1} is out of range!", "ColorTheme", themeIndex));
			}
			return (uint)themeIndex < (uint)count;
		}

		private bool CheckTheme(string themeName, out int index)
		{
			int num = (index = _themes.IndexOf(themeName));
			if (0 > num)
			{
				Log("ColorTheme: theme with name " + themeName + " is not exist!");
			}
			return (byte)((uint)(~num) >> 31) != 0;
		}

		private bool CheckThemeAvailable(string themeName)
		{
			bool flag = _themes.Contains(themeName);
			if (flag)
			{
				Log("ColorTheme: theme with name " + themeName + " is already exist!");
			}
			return (byte)(~(flag ? 1u : 0u) & 1) != 0;
		}

		private bool CheckColor(int colorIndex)
		{
			int count = _colors.Count;
			if ((uint)colorIndex >= (uint)count)
			{
				Log(string.Format("{0}: color index {1} is out of range!", "ColorTheme", colorIndex));
			}
			return (uint)colorIndex < (uint)count;
		}

		private bool CheckColor(string colorName, out int index)
		{
			List<ColorData> colors = _colors;
			Predicate<ColorData> match = (ColorData c) => c.Name == colorName;
			int num = (index = colors.FindIndex(match));
			if (0 > num)
			{
				Log("ColorTheme: color with name " + colorName + " is not exist!");
			}
			return (byte)((uint)(~num) >> 31) != 0;
		}

		private bool CheckColorId(int colorId, out ColorData color)
		{
			long bits = 0L;
			List<ColorData> colors = _colors;
			int colorId2 = colorId;
			Func<ColorData, bool> predicate = (ColorData c) => c.Id == colorId2;
			colors.FirstOrDefault(predicate);
			color = __Rewind.Reference<ColorData>(bits);
			ColorData colorData = color;
			if (colorData == null)
			{
				int num = colorId2;
				Log(string.Format("{0}: color with id {1} is not exist!", "ColorTheme", num));
			}
			return colorData != null;
		}

		private bool CheckColorAvailable(string colorName)
		{
			List<ColorData> colors = _colors;
			Predicate<ColorData> match = (ColorData c) => c.Name == colorName;
			bool flag = colors.Exists(match);
			if (flag)
			{
				Log("ColorTheme: color with name " + colorName + " is already exist!");
			}
			return (byte)(~(flag ? 1u : 0u) & 1) != 0;
		}

		private void Log(string message)
		{
			if (_isLogEnabled)
			{
				Debug.LogWarning(message);
			}
		}

		public ColorThemeResource()
		{
			__Rewind.Note("1 part(s) of this method were not recovered: Frame value used as data (%3291 Add)");
		}
	}
}
