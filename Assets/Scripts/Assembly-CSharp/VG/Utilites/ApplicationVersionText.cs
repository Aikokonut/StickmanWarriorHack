using UnityEngine;
using UnityEngine.UI;

namespace VG.Utilites
{
	[RequireComponent(typeof(Text))]
	public class ApplicationVersionText : MonoBehaviour
	{
		[SerializeField]
		private string _prefix;

		[SerializeField]
		private string _postfix;

		[SerializeField]
		private string _separator = ".";

		[SerializeField]
		private bool _major = true;

		[SerializeField]
		private bool _minor = true;

		[SerializeField]
		private bool _patch = true;

		[SerializeField]
		private bool _build = true;

		private void Awake()
		{
			__Rewind.Note("4 part(s) of this method were not recovered: load: address without a typed base; indirect call through Val");
			long num = 0L;
			string empty = string.Empty;
			string[] array = Application.version.Split('.');
			string text2;
			if (_major)
			{
				string text = empty + array[0] + _separator;
				text2 = text;
			}
			else
			{
				text2 = empty;
			}
			string text4;
			if (_minor)
			{
				if (array.Length >= 2)
				{
					string text3 = text2 + array[1] + _separator;
					text4 = text3;
				}
				else
				{
					text4 = text2;
				}
			}
			else
			{
				text4 = text2;
			}
			string text6;
			if (_patch)
			{
				if (array.Length >= 3)
				{
					string text5 = text4 + array[2] + _separator;
					text6 = text5;
				}
				else
				{
					text6 = text4;
				}
			}
			else
			{
				text6 = text4;
			}
			string text8;
			if (_build)
			{
				if (array.Length >= 4)
				{
					string text7 = text6 + array[3] + _separator;
					text8 = text7;
				}
				else
				{
					text8 = text6;
				}
			}
			else
			{
				text8 = text6;
			}
			GetComponent<Text>();
			string prefix = _prefix;
			string text9 = prefix + text8.Substring(0, text8.Length - _separator.Length) + _postfix;
			long num2 = __Rewind.Opaque<long>("__load8(local10)");
			__Rewind.Effect("__call_indirect(__load8((t13 + 1512L)), local10, t12, __load8((t13 + 1520L)), 0L)");
		}
	}
}
