using System;
using UnityEngine;

namespace VG.Utilites
{
	public abstract class BaseUIBinder<TComponent, T> : BaseUIBinder where TComponent : Component
	{
		protected TComponent _component;

		private Func<T> _getter;

		private Action<T> _setter;

		private AtomicValue<T> _atomicValue;

		protected override void Awake()
		{
			long bits = 0L;
			base.Awake();
			GetComponent<TComponent>();
			_component = __Rewind.Reference<TComponent>(bits);
		}

		protected virtual void Update()
		{
			__Rewind.Note("20 part(s) of this method were not recovered: Alloca value used as data (%265 Sub); load: address without a typed base; indirect call through Val; Frame value used as data (%868 Add)");
			T val = default;
			byte b = 0;
			Func<T> getter = _getter;
			if (getter == null)
			{
				return;
			}
			getter();
			T val2 = val;
			__Rewind.Effect("__alloca()");
			__Rewind.Effect("__call_indirect(__load8((&virtual(this) BaseUIBinder<TComponent, T>.GetValue + 16L)), __load8((&virtual(this) BaseUIBinder<TComponent, T>.GetValue + 8L)), &virtual(this) BaseUIBinder<TComponent, T>.GetValue, this, __frame())");
			__Rewind.Effect("__Box(__klass(), __alloca())");
			if ((__Rewind.Opaque<int>("__undefined()") & 1) == 0)
			{
				long num = __Rewind.Opaque<long>("__rgctx()");
			}
			else
			{
				long num = __Rewind.Opaque<long>("__rgctx()");
			}
			long num2 = __Rewind.Opaque<long>("__load8((m0 + 56L))");
			__Rewind.Effect("__RuntimeConstrainedCall(__klass(), t11, __alloca(), __alloca())");
			if (b == 0)
			{
				val = val2;
				if (!typeof(T).IsValueType)
				{
				}
				__Rewind.Effect("__sharedpassed()");
				__Rewind.Effect("__call_indirect(__load8((&virtual(this) BaseUIBinder<TComponent, T>.SetValue + 16L)), __load8((&virtual(this) BaseUIBinder<TComponent, T>.SetValue + 8L)), &virtual(this) BaseUIBinder<TComponent, T>.SetValue, this, __frame())");
			}
		}

		public void Bind(Func<T> getter, Action<T> setter = null)
		{
			__Rewind.Note("5 part(s) of this method were not recovered: SharedPassed value used as data (%543 Phi); load: address without a typed base; indirect call through Val; Frame value used as data (%548 Add)");
			_getter = getter;
			_setter = setter;
			Func<T> getter2 = _getter;
			if (getter2 != null)
			{
				getter2();
				if (!typeof(T).IsValueType)
				{
				}
				__Rewind.Effect("__sharedpassed()");
				__Rewind.Effect("__call_indirect(__load8((&virtual(this) BaseUIBinder<TComponent, T>.SetValue + 16L)), __load8((&virtual(this) BaseUIBinder<TComponent, T>.SetValue + 8L)), &virtual(this) BaseUIBinder<TComponent, T>.SetValue, this, __frame())");
			}
		}

		public void Bind(AtomicValue<T> value)
		{
			__Rewind.Note("5 part(s) of this method were not recovered: SharedPassed value used as data (%544 Phi); load: address without a typed base; indirect call through Val; Frame value used as data (%549 Add)");
			if (value != null)
			{
				_atomicValue = value;
				if (!typeof(T).IsValueType)
				{
				}
				__Rewind.Effect("__sharedpassed()");
				__Rewind.Effect("__call_indirect(__load8((&virtual(this) BaseUIBinder<TComponent, T>.SetValue + 16L)), __load8((&virtual(this) BaseUIBinder<TComponent, T>.SetValue + 8L)), &virtual(this) BaseUIBinder<TComponent, T>.SetValue, this, __frame())");
				AtomicValue<T> atomicValue = _atomicValue;
				Action<T> action = ChangeableOnChanged;
				atomicValue.Subscribe(action);
			}
		}

		public override void Unbind()
		{
			AtomicValue<T> atomicValue = _atomicValue;
			Action<T> action = ChangeableOnChanged;
			atomicValue.Unsubscribe(action);
			_getter = null;
			_setter = null;
			_atomicValue = null;
		}

		protected abstract void SetValue(T value);

		protected abstract T GetValue();

		protected void UpdateBinding()
		{
			__Rewind.Note("12 part(s) of this method were not recovered: Alloca value used as data (%65 Sub); load: address without a typed base; indirect call through Val; Frame value used as data (%82 Add)");
			AtomicValue<T> atomicValue = _atomicValue;
			if (atomicValue != null)
			{
				__Rewind.Effect("__alloca()");
				__Rewind.Effect("__call_indirect(__load8((&virtual(this) BaseUIBinder<TComponent, T>.GetValue + 16L)), __load8((&virtual(this) BaseUIBinder<TComponent, T>.GetValue + 8L)), &virtual(this) BaseUIBinder<TComponent, T>.GetValue, this, __frame())");
				if (!typeof(T).IsValueType)
				{
				}
				atomicValue.Value = __Rewind.Opaque<T>("__sharedpassed()");
				return;
			}
			Action<T> setter = _setter;
			if (setter != null)
			{
				__Rewind.Effect("__alloca()");
				__Rewind.Effect("__call_indirect(__load8((&virtual(this) BaseUIBinder<TComponent, T>.GetValue + 16L)), __load8((&virtual(this) BaseUIBinder<TComponent, T>.GetValue + 8L)), &virtual(this) BaseUIBinder<TComponent, T>.GetValue, this, __frame())");
				if (!typeof(T).IsValueType)
				{
				}
				setter(__Rewind.Opaque<T>("__sharedpassed()"));
			}
		}

		private void ChangeableOnChanged(T value)
		{
			__Rewind.Note("5 part(s) of this method were not recovered: SharedPassed value used as data (%232 Phi); load: address without a typed base; indirect call through Val; Frame value used as data (%237 Add)");
			if (!typeof(T).IsValueType)
			{
			}
			__Rewind.Effect("__sharedpassed()");
			__Rewind.Effect("__call_indirect(__load8((&virtual(this) BaseUIBinder<TComponent, T>.SetValue + 16L)), __load8((&virtual(this) BaseUIBinder<TComponent, T>.SetValue + 8L)), &virtual(this) BaseUIBinder<TComponent, T>.SetValue, this, __frame())");
		}
	}
}
