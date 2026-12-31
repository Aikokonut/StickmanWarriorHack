using UnityEngine;

namespace VG.Utilites
{
	public readonly struct ColorChangedInfo
	{
		public int ThemeIndex { get; }

		public string ThemeName { get; }

		public int ColorId { get; }

		public int ColorIndex { get; }

		public string ColorName { get; }

		public Color Color { get; }

		public ColorChangedInfo(int themeIndex, string themeName, int colorId, int colorIndex, string colorName, Color color)
		{
			ThemeIndex = themeIndex;
			ThemeName = themeName;
			ColorName = colorName;
			ColorId = colorId;
			ColorIndex = colorIndex;
			Color = color;
		}
	}
}
