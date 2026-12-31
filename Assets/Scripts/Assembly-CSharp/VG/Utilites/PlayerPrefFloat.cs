using System;
using System.Globalization;
using UnityEngine;

namespace VG.Utilites
{
	public class PlayerPrefFloat : BasePlayerPref<float>
	{
		public unsafe override float Value
		{
			get
			{
				bool isUsingCrypt = IsUsingCrypt;
				string name = Name;
				if (isUsingCrypt)
				{
					string key = Encrypt(name);
					return Convert.ToSingle(Decrypt(PlayerPrefs.GetString(key, Encrypt(Default.ToString(CultureInfo.InvariantCulture)))), CultureInfo.InvariantCulture);
				}
				return PlayerPrefs.GetFloat(name, Default);
			}
			set
			{
				float num = value;
				bool isUsingCrypt = IsUsingCrypt;
				string name = Name;
				if (isUsingCrypt)
				{
					string key = Encrypt(name);
					PlayerPrefs.SetString(key, Encrypt(num.ToString(CultureInfo.InvariantCulture)));
				}
				else
				{
					PlayerPrefs.SetFloat(name, value);
				}
			}
		}

		public PlayerPrefFloat(string name, float defaultValue = 0f, bool useCrypt = false)
			: base(name, defaultValue, useCrypt)
		{
		}
	}
}
