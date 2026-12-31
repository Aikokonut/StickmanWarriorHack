using System;
using System.Collections.Generic;
using UnityEngine;

namespace VG.Utilites
{
	public class SlLanguage
	{
		private readonly Dictionary<string, string> _data = new Dictionary<string, string>();

		public string Id { get; private set; }

		public string Name { get; private set; }

		public SlLanguage(string id, string name = null)
		{
			Id = id;
			Name = name;
		}

		public List<string> GetKeys()
		{
			List<string> list = new List<string>();
			foreach (string key in _data.Keys)
			{
				list.Add(key);
			}
			return list;
		}

		public string GetValue(string key, SLTextCase textCase = SLTextCase.Original)
		{
			if (key != null && _data.ContainsKey(key))
			{
				return ProcessTextCase(_data[key], textCase);
			}
			Debug.LogWarning("Language " + Id + " doesn't contain key " + key);
			return key;
		}

		public string GetValue(string key, int number, SLTextCase textCase = SLTextCase.Original)
		{
			if (_data.ContainsKey(key))
			{
				string[] array = _data[key].Split(',');
				string text = array[0];
				if (array.Length > 1)
				{
					int n = number % 100;
					if (n < 0)
					{
						n = -n;
					}
					int n1 = n % 10;
					if (array.Length >= 3 && (n < 11 || n > 19))
					{
						if (n1 == 1)
						{
							text = array[0];
						}
						else if (n1 >= 2 && n1 <= 4)
						{
							text = array[1];
						}
						else
						{
							text = array[2];
						}
					}
					else if (number == 1)
					{
						text = array[1];
					}
				}
				return ProcessTextCase(text, textCase);
			}
			Debug.LogWarning("Language " + Id + " doesn't contain key " + key);
			return key;
		}

		public void SetValue(string key, string value)
		{
			bool flag = _data.ContainsKey(key);
			Dictionary<string, string> data = _data;
			if (flag)
			{
				data[key] = value;
			}
			else
			{
				data.Add(key, value);
			}
		}

		public void RemoveKey(string key)
		{
			if (_data.ContainsKey(key))
			{
				_data.Remove(key);
			}
		}

		private static string ProcessTextCase(string text, SLTextCase textCase)
		{
			if (!string.IsNullOrEmpty(text))
			{
				switch (textCase)
				{
				case SLTextCase.UpperCase:
					return text.ToUpper();
				case SLTextCase.LowerCase:
					return text.ToLower();
				case SLTextCase.FirstUpCase:
				{
					string text2 = text.Substring(0, 1).ToUpper();
					int length = text.Length;
					string text4;
					if (length > 1)
					{
						string text3 = text.Substring(1, length + -1).ToLower();
						text4 = text3;
					}
					else
					{
						text4 = string.Empty;
					}
					return text2 + text4;
				}
				}
			}
			return text;
		}
	}
}
