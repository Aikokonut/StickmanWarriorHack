using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VG.Utilites
{
	[AddComponentMenu("")]
	[RequireComponent(typeof(InputField))]
	public class InputFieldBinder : BaseUIBinder<InputField, string>
	{
		protected override void Awake()
		{
			base.Awake();
			InputField.OnChangeEvent onValueChange = _component.onValueChange;
			UnityAction<string> call = OnValueChanged;
			onValueChange.AddListener(call);
		}

		protected virtual void OnDestroy()
		{
			InputField.OnChangeEvent onValueChange = _component.onValueChange;
			UnityAction<string> call = OnValueChanged;
			onValueChange.RemoveListener(call);
		}

		protected override void SetValue(string value)
		{
			_component.text = value;
		}

		protected override string GetValue()
		{
			return _component.text;
		}

		private void OnValueChanged(string text)
		{
			UpdateBinding();
		}
	}
}
