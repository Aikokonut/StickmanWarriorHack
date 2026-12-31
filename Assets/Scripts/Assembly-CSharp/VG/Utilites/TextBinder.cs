using UnityEngine;
using UnityEngine.UI;

namespace VG.Utilites
{
	[AddComponentMenu("")]
	[RequireComponent(typeof(Text))]
	public class TextBinder : BaseUIBinder<Text, object>
	{
		private object _value;

		protected override void SetValue(object value)
		{
			Text component = _component;
			string text = value.ToString();
			component.text = text;
			_value = value;
		}

		protected override object GetValue()
		{
			return _value;
		}
	}
}
