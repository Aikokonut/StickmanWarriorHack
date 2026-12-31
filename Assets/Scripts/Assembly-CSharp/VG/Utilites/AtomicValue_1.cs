using System;
using UnityEngine;

namespace VG.Utilites
{
	[Serializable]
	public class AtomicValue<T> : AtomicEvent<T>, IAtomicValue<T>, IAtomicEvent<T>
	{
		[SerializeField]
		private T _value;

		public T Value
		{
			get
			{
				return _value;
			}
			set
			{
				__Rewind.Note("33 part(s) of this method were not recovered: Rgctx value used as data (%88 Load); Rgctx value used as data (%252 Load); load: address without a typed base; runtime helper GetInstanceFieldDataPointer not translated");
				byte b = 0;
				if ((__Rewind.Opaque<int>("__undefined()") & 1) == 0)
				{
					long num = __Rewind.Opaque<long>("__rgctx()");
				}
				else
				{
					long num = __Rewind.Opaque<long>("__rgctx()");
				}
				long num2 = __Rewind.Opaque<long>("__GetInstanceFieldDataPointer(this, __load8((__load8(m0) + 128L)))");
				__Rewind.Effect("__Memcpy(__alloca(), t6, sizeof(T))");
				long num3 = __Rewind.Opaque<long>("__WouldBoxToNonNull(__klass(), __alloca())");
				T val;
				if (((int)num3 & 1) == 0)
				{
					val = value;
					long num4 = __Rewind.Opaque<long>("__WouldBoxToNonNull(__klass(), __alloca())");
					if (((int)num4 & 1) == 0)
					{
						return;
					}
				}
				val = _value;
				long num5 = __Rewind.Opaque<long>("__WouldBoxToNonNull(__klass(), __alloca())");
				if (((int)num5 & 1) != 0)
				{
					long num6 = __Rewind.Opaque<long>("__alloca()");
					val = value;
					__Rewind.Effect("__Box(__klass(), __alloca())");
					if ((__Rewind.Opaque<int>("__undefined()") & 1) == 0)
					{
						long num7 = __Rewind.Opaque<long>("__rgctx()");
					}
					else
					{
						long num7 = __Rewind.Opaque<long>("__rgctx()");
					}
					long num8 = __Rewind.Opaque<long>("__load8((m1 + 40L))");
					long num9 = __Rewind.Opaque<long>("__GetInstanceFieldDataPointer(this, __load8((__load8(m1) + 128L)))");
					__Rewind.Effect("__RuntimeConstrainedCall(__klass(), t14, __alloca(), t15)");
					if (b != 0)
					{
						return;
					}
					long num10 = num6;
				}
				else
				{
					long num10 = __Rewind.Opaque<long>("__alloca()");
				}
				val = value;
				_value = val;
				__Rewind.Effect("__Memcpy(m2, &this._value, sizeof(T))");
				long bits = (typeof(T).IsValueType ? __Rewind.Opaque<long>("__alloca()") : __Rewind.Opaque<long>("__load8(m2)"));
				Invoke(__Rewind.Reference<T>(bits));
			}
		}

		public static implicit operator T(AtomicValue<T> c)
		{
			return c._value;
		}

		public AtomicValue()
		{
		}

		public AtomicValue(T value)
		{
			_value = value;
		}
	}
}
