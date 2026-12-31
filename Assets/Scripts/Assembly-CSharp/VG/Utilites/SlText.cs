using UnityEngine;
using UnityEngine.UI;

namespace VG.Utilites
{
	[AddComponentMenu("Simple Localization/Sl Text")]
	[RequireComponent(typeof(Text))]
	public class SlText : SlItem
	{
		private Text _text;

		[SerializeField]
		private bool _useDifferentFonts;

		[SerializeField]
		private Font[] _fonts;

		protected override void Set(string text)
		{
			if (_text == null)
			{
				_text = GetComponent<Text>();
			}
			Text text2 = _text;
			text2.text = text;
			if (_useDifferentFonts)
			{
				Text text3 = _text;
				Font[] fonts = _fonts;
				text3.font = fonts[Sl.GetLanguages().IndexOf(Sl.CurrentLanguage)];
			}
		}
	}
}
