using System;
using UnityEngine;

namespace VG.Utilites
{
	public class PlayerPrefBool : BasePlayerPref<bool>
	{
		public override bool Value
		{
			get
			{
				bool isUsingCrypt = IsUsingCrypt;
				string name = Name;
				if (isUsingCrypt)
				{
					string key = Encrypt(name);
					return Convert.ToBoolean(Decrypt(PlayerPrefs.GetString(key, Encrypt(Default.ToString()))));
				}
				return PlayerPrefs.GetInt(name, Default ? 1 : 0) == 1;
			}
			set
			{
				bool flag = value;
				bool isUsingCrypt = IsUsingCrypt;
				string name = Name;
				if (isUsingCrypt)
				{
					string key = Encrypt(name);
					PlayerPrefs.SetString(key, Encrypt(flag.ToString()));
				}
				else
				{
					PlayerPrefs.SetInt(name, value ? 1 : 0);
				}
			}
		}

		public PlayerPrefBool(string name, bool defaultValue = false, bool useCrypt = false)
			: base(name, defaultValue, useCrypt)
		{
		}
	}
}
