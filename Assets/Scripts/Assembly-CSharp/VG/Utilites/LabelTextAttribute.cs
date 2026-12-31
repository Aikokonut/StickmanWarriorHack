using UnityEngine;

namespace VG.Utilites
{
	public class LabelTextAttribute : PropertyAttribute
	{
		public string Text { get; private set; }

		public TextAlignment Aligment { get; private set; }

		public float Alpha { get; private set; }

		public LabelTextAttribute(string text, TextAlignment alignment = TextAlignment.Left, float alpha = 0.85f)
		{
			Text = text;
			Aligment = alignment;
			Alpha = alpha;
		}
	}
}
