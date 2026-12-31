using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VG.Utilites
{
	[AddComponentMenu("")]
	[RequireComponent(typeof(Toggle))]
	public class ToggleBinder : BaseUIBinder<Toggle, bool>
	{
		protected override void Awake()
		{
			base.Awake();
			Toggle.ToggleEvent onValueChanged = _component.onValueChanged;
			UnityAction<bool> call = OnValueChanged;
			onValueChanged.AddListener(call);
		}

		protected virtual void OnDestroy()
		{
			Toggle.ToggleEvent onValueChanged = _component.onValueChanged;
			UnityAction<bool> call = OnValueChanged;
			onValueChanged.RemoveListener(call);
		}

		protected override void SetValue(bool value)
		{
			_component.isOn = value;
		}

		protected override bool GetValue()
		{
			return _component.isOn;
		}

		private void OnValueChanged(bool isOn)
		{
			UpdateBinding();
		}
	}
}
