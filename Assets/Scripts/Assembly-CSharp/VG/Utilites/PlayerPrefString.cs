using UnityEngine;

namespace VG.Utilites
{
	public class PlayerPrefString : BasePlayerPref<string>
	{
		public override string Value
		{
			get
			{
				bool isUsingCrypt = IsUsingCrypt;
				string name = Name;
				if (isUsingCrypt)
				{
					string key = Encrypt(name);
					return Decrypt(PlayerPrefs.GetString(key, Encrypt(Default)));
				}
				return PlayerPrefs.GetString(name, Default);
			}
			set
			{
				bool isUsingCrypt = IsUsingCrypt;
				string name = Name;
				string key;
				string value2;
				if (isUsingCrypt)
				{
					string text = Encrypt(name);
					string text2 = Encrypt(value);
					key = text;
					value2 = text2;
				}
				else
				{
					key = name;
					value2 = value;
				}
				PlayerPrefs.SetString(key, value2);
			}
		}

		public PlayerPrefString(string name, string defaultValue = null, bool useCrypt = false)
			: base(name, defaultValue, useCrypt)
		{
		}
	}
}
