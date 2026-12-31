using UnityEngine;
using UnityEngine.UI;

namespace VG.Utilites
{
	[AddComponentMenu("")]
	[RequireComponent(typeof(InputField))]
	public class InputFieldObjectBinder : BaseUIBinder<InputField, object>
	{
		private object _value;

		protected override void SetValue(object value)
		{
			InputField component = _component;
			component.text = value.ToString();
			_value = value;
		}

		protected override object GetValue()
		{
			return _value;
		}
	}
}
