using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VG.Utilites
{
	[AddComponentMenu("")]
	[RequireComponent(typeof(Slider))]
	public class SliderIntBinder : BaseUIBinder<Slider, int>
	{
		protected override void Awake()
		{
			base.Awake();
			Slider.SliderEvent onValueChanged = _component.onValueChanged;
			UnityAction<float> call = OnValueChanged;
			onValueChanged.AddListener(call);
			_component.wholeNumbers = true;
		}

		protected virtual void OnDestroy()
		{
			Slider.SliderEvent onValueChanged = _component.onValueChanged;
			UnityAction<float> call = OnValueChanged;
			onValueChanged.RemoveListener(call);
		}

		protected override void SetValue(int value)
		{
			Slider component = _component;
			component.value = value;
		}

		protected override int GetValue()
		{
			Slider component = _component;
			return (int)component.value;
		}

		private void OnValueChanged(float value)
		{
			UpdateBinding();
		}
	}
}
