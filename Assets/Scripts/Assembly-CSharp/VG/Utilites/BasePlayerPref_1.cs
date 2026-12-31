using System;
using System.Text;
using UnityEngine;

namespace VG.Utilites
{
	public abstract class BasePlayerPref<T>
	{
		public string Name { get; private set; }

		public abstract T Value { get; set; }

		public T Default { get; private set; }

		public bool IsUsingCrypt { get; private set; }

		public bool IsExist
		{
			get
			{
				bool isUsingCrypt = IsUsingCrypt;
				string name = Name;
				string key;
				if (isUsingCrypt)
				{
					string text = Encrypt(name);
					key = text;
				}
				else
				{
					key = name;
				}
				return PlayerPrefs.HasKey(key);
			}
		}

		protected BasePlayerPref(string name, T defaultValue = default(T), bool useCrypt = false)
		{
			Name = name;
			Default = defaultValue;
			IsUsingCrypt = useCrypt;
		}

		public void Clear()
		{
			bool isUsingCrypt = IsUsingCrypt;
			string name = Name;
			string key;
			if (isUsingCrypt)
			{
				string text = Encrypt(name);
				key = text;
			}
			else
			{
				key = name;
			}
			PlayerPrefs.DeleteKey(key);
		}

		protected string Encrypt(string plainText)
		{
			Encoding uTF = Encoding.UTF8;
			string s = Convert.ToBase64String(uTF.GetBytes(plainText));
			Encoding uTF2 = Encoding.UTF8;
			byte[] bytes = uTF2.GetBytes(s);
			Array.Reverse(bytes);
			return Convert.ToBase64String(bytes);
		}

		protected string Decrypt(string base64EncodedData)
		{
			byte[] array = Convert.FromBase64String(base64EncodedData);
			Array.Reverse(array);
			Encoding uTF = Encoding.UTF8;
			byte[] bytes = Convert.FromBase64String(uTF.GetString(array));
			Encoding uTF2 = Encoding.UTF8;
			return uTF2.GetString(bytes);
		}
	}
}
