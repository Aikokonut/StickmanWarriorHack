using System.Globalization;
using UnityEngine;

namespace VG.Utilites
{
	public struct SFloat
	{
		private float _value;

		private float _baseValue;

		public float Value
		{
			get
			{
				return _baseValue - _value;
			}
			set
			{
				float num = Random.Range(-1000f, 1000f);
				_value = num - value;
				_baseValue = num;
			}
		}

		public static implicit operator float(SFloat f)
		{
			return f._baseValue - f._value;
		}

		public SFloat(float value)
		{
			this = default;
			float num = Random.Range(-1000f, 1000f);
			_value = num - value;
			_baseValue = num;
		}

		public override string ToString()
		{
			return (_baseValue - _value).ToString(CultureInfo.InvariantCulture);
		}
	}
}
