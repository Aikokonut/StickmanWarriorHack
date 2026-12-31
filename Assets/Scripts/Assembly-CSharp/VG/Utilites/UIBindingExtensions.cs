using System;
using UnityEngine;
using UnityEngine.UI;

namespace VG.Utilites
{
	public static class UIBindingExtensions
	{
		public static void Bind(this Text component, Func<object> getter)
		{
			component.GetOrAddComponent<TextBinder>().Bind(getter);
		}

		public static void Bind(this Text component, AtomicValue<object> value)
		{
			component.GetOrAddComponent<TextBinder>().Bind(value);
		}

		public static void Unbind(this Text component)
		{
			TextBinder component2 = null;
			if (component.TryGetComponent<TextBinder>(out component2))
			{
				component2.Unbind();
			}
		}

		public static void Bind(this Toggle component, Func<bool> getter, Action<bool> setter)
		{
			component.GetOrAddComponent<ToggleBinder>().Bind(getter, setter);
		}

		public static void Bind(this Toggle component, AtomicValue<bool> value)
		{
			component.GetOrAddComponent<ToggleBinder>().Bind(value);
		}

		public static void Unbind(this Toggle component)
		{
			BaseUIBinder component2 = null;
			if (component.TryGetComponent<BaseUIBinder>(out component2))
			{
				component2.Unbind();
			}
		}

		public static void Bind(this InputField component, Func<object> getter)
		{
			component.GetOrAddComponent<InputFieldObjectBinder>().Bind(getter);
		}

		public static void Bind(this InputField component, AtomicValue<object> value)
		{
			component.GetOrAddComponent<InputFieldObjectBinder>().Bind(value);
		}

		public static void Bind(this InputField component, Func<string> getter, Action<string> setter)
		{
			component.GetOrAddComponent<InputFieldBinder>().Bind(getter, setter);
		}

		public static void Bind(this InputField component, AtomicValue<string> value)
		{
			component.GetOrAddComponent<InputFieldBinder>().Bind(value);
		}

		public static void Unbind(this InputField component)
		{
			BaseUIBinder component2 = null;
			if (component.TryGetComponent<BaseUIBinder>(out component2))
			{
				component2.Unbind();
			}
		}

		public static void Bind(this Slider component, Func<float> getter, Action<float> setter)
		{
			component.GetOrAddComponent<SliderBinder>().Bind(getter, setter);
		}

		public static void Bind(this Slider component, AtomicValue<float> value)
		{
			component.GetOrAddComponent<SliderBinder>().Bind(value);
		}

		public static void Bind(this Slider component, Func<int> getter, Action<int> setter)
		{
			component.GetOrAddComponent<SliderIntBinder>().Bind(getter, setter);
		}

		public static void Bind(this Slider component, AtomicValue<int> value)
		{
			component.GetOrAddComponent<SliderIntBinder>().Bind(value);
		}

		public static void Unbind(this Slider component)
		{
			BaseUIBinder component2 = null;
			if (component.TryGetComponent<BaseUIBinder>(out component2))
			{
				component2.Unbind();
			}
		}

		public static void Bind(this Dropdown component, Func<int> getter, Action<int> setter)
		{
			component.GetOrAddComponent<DropdownBinder>().Bind(getter, setter);
		}

		public static void Bind(this Dropdown component, AtomicValue<int> value)
		{
			component.GetOrAddComponent<DropdownBinder>().Bind(value);
		}

		public static void Unbind(this Dropdown component)
		{
			BaseUIBinder component2 = null;
			if (component.TryGetComponent<BaseUIBinder>(out component2))
			{
				component2.Unbind();
			}
		}

		private static T GetOrAddComponent<T>(this Component component) where T : BaseUIBinder
		{
			T component2 = null;
			if (component.TryGetComponent<T>(out component2))
			{
				return component2;
			}
			T val = component.gameObject.AddComponent<T>();
			component2 = val;
			return val;
		}
	}
}
