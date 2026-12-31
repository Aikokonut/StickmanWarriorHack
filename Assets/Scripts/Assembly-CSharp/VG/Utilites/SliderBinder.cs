using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace VG.Utilites
{
	[AddComponentMenu("")]
	[RequireComponent(typeof(Slider))]
	public class SliderBinder : BaseUIBinder<Slider, float>
	{
		protected override void Awake()
		{
			base.Awake();
			Slider.SliderEvent onValueChanged = _component.onValueChanged;
			UnityAction<float> call = OnValueChanged;
			onValueChanged.AddListener(call);
		}

		protected virtual void OnDestroy()
		{
			Slider.SliderEvent onValueChanged = _component.onValueChanged;
			UnityAction<float> call = OnValueChanged;
			onValueChanged.RemoveListener(call);
		}

		protected override void SetValue(float value)
		{
			Slider component = _component;
			component.value = value;
		}

		protected override float GetValue()
		{
			Slider component = _component;
			return component.value;
		}

		private void OnValueChanged(float value)
		{
			UpdateBinding();
		}
	}
}
