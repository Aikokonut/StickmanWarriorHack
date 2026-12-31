using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VG.Utilites
{
	[AddComponentMenu("")]
	[RequireComponent(typeof(Dropdown))]
	public class DropdownBinder : BaseUIBinder<Dropdown, int>
	{
		protected override void Awake()
		{
			base.Awake();
			Dropdown.DropdownEvent onValueChanged = _component.onValueChanged;
			UnityAction<int> call = OnValueChanged;
			onValueChanged.AddListener(call);
		}

		protected virtual void OnDestroy()
		{
			Dropdown.DropdownEvent onValueChanged = _component.onValueChanged;
			UnityAction<int> call = OnValueChanged;
			onValueChanged.RemoveListener(call);
		}

		protected override void SetValue(int value)
		{
			_component.value = value;
		}

		protected override int GetValue()
		{
			return _component.value;
		}

		private void OnValueChanged(int value)
		{
			UpdateBinding();
		}
	}
}
