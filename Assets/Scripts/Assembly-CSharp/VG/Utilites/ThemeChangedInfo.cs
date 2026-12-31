namespace VG.Utilites
{
	public readonly struct ThemeChangedInfo
	{
		public int ThemeIndex { get; }

		public string ThemeName { get; }

		public ThemeChangedInfo(int themeIndex, string themeName)
		{
			ThemeIndex = themeIndex;
			ThemeName = themeName;
		}
	}
}
