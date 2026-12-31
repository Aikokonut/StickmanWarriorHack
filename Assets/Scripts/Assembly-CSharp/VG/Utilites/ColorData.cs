using System;
using System.Collections.Generic;
using UnityEngine;

namespace VG.Utilites
{
	[Serializable]
	public class ColorData
	{
		[SerializeField]
		private int _id;

		[SerializeField]
		private string _name;

		[SerializeField]
		private List<Color> _colors;

		public int Id => _id;

		public string Name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
			}
		}

		public List<Color> Colors => _colors;

		public ColorData(int id, int themesCount)
		{
			__Rewind.Note("4 part(s) of this method were not recovered: call argument was not captured");
			_id = id;
			_name = "New Color";
			List<Color> colors = new List<Color>();
			_colors = colors;
			if (themesCount < 1)
			{
				return;
			}
			int num = themesCount;
			while (true)
			{
				List<Color> colors2 = _colors;
				Color item = new Color(__Rewind.Opaque<float>("__missing_argument()"), __Rewind.Opaque<float>("__missing_argument()"), __Rewind.Opaque<float>("__missing_argument()"), __Rewind.Opaque<float>("__missing_argument()"));
				colors2.Add(item);
				int num2 = num + -1;
				if (num == 1)
				{
					break;
				}
				num = num2;
			}
		}

		public void SetColor(int themeIndex, Color color)
		{
			__Rewind.Note("4 part(s) of this method were not recovered: call argument was not captured");
			List<Color> colors = _colors;
			Color value = new Color(__Rewind.Opaque<float>("__missing_argument()"), __Rewind.Opaque<float>("__missing_argument()"), __Rewind.Opaque<float>("__missing_argument()"), __Rewind.Opaque<float>("__missing_argument()"));
			colors[themeIndex] = value;
		}
	}
}
