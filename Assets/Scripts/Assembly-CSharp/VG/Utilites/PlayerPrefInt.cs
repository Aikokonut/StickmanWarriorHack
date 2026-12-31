using System;
using UnityEngine;

namespace VG.Utilites
{
	public class PlayerPrefInt : BasePlayerPref<int>
	{
		public override int Value
		{
			get
			{
				bool isUsingCrypt = IsUsingCrypt;
				string name = Name;
				if (isUsingCrypt)
				{
					string key = Encrypt(name);
					return Convert.ToInt32(Decrypt(PlayerPrefs.GetString(key, Encrypt(Default.ToString()))));
				}
				return PlayerPrefs.GetInt(name, Default);
			}
			set
			{
				int num = value;
				bool isUsingCrypt = IsUsingCrypt;
				string name = Name;
				if (isUsingCrypt)
				{
					string key = Encrypt(name);
					PlayerPrefs.SetString(key, Encrypt(num.ToString()));
				}
				else
				{
					PlayerPrefs.SetInt(name, value);
				}
			}
		}

		public PlayerPrefInt(string name, int defaultValue = 0, bool useCrypt = false)
			: base(name, defaultValue, useCrypt)
		{
		}
	}
}
