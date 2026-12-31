using UnityEngine;

namespace VG.Utilites
{
	public class PlayerPrefColor : BasePlayerPref<Color>
	{
		public override Color Value
		{
			get
			{
				string text2;
				if (IsUsingCrypt)
				{
					string key = Encrypt(Name);
					string text = Decrypt(PlayerPrefs.GetString(key, Encrypt(ToString(Default))));
					text2 = text;
				}
				else
				{
					string text3 = PlayerPrefs.GetString(Name, ToString(Default));
					text2 = text3;
				}
				string[] array = text2.Split(' ');
				float r = float.Parse(array[0]);
				float g = float.Parse(array[1]);
				float b = float.Parse(array[2]);
				return new Color(r, g, b, float.Parse(array[3]));
			}
			set
			{
				string value2;
				string key;
				if (IsUsingCrypt)
				{
					string text = Encrypt(Name);
					string text2 = Encrypt(ToString(value));
					value2 = text2;
					key = text;
				}
				else
				{
					string text3 = ToString(value);
					value2 = text3;
					key = Name;
				}
				PlayerPrefs.SetString(key, value2);
			}
		}

		public PlayerPrefColor(string name, Color defaultValue = default(Color), bool useCrypt = false)
			: base(name, defaultValue, useCrypt)
		{
		}

		private string ToString(Color color)
		{
			object[] array = new object[4];
			float r = color.r;
			array[0] = r;
			float g = color.g;
			array[1] = g;
			float b = color.b;
			array[2] = b;
			float a = color.a;
			array[3] = a;
			return string.Format("{0} {1} {2} {3}", array);
		}
	}
}
