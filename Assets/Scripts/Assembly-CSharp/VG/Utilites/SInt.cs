using UnityEngine;

namespace VG.Utilites
{
	public struct SInt
	{
		private int _value;

		private int _baseValue;

		public int Value
		{
			get
			{
				return _baseValue - _value;
			}
			set
			{
				int num = Random.Range(-1000, 1001);
				_value = num - value;
				_baseValue = num;
			}
		}

		public static implicit operator int(SInt i)
		{
			return i._baseValue - i._value;
		}

		public SInt(int value)
		{
			this = default;
			int num = Random.Range(-1000, 1001);
			_value = num - value;
			_baseValue = num;
		}

		public override string ToString()
		{
			return (_baseValue - _value).ToString();
		}
	}
}
