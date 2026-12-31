using UnityEngine;

namespace VG.Utilites
{
	public abstract class BaseIfAttribute : PropertyAttribute
	{
		public string Name { get; }

		public object Value { get; }

		public ComparsionType Comparsion { get; }

		protected BaseIfAttribute(string fieldName, object fieldValue = null, ComparsionType comparsionType = ComparsionType.Equals)
		{
			Name = fieldName;
			Value = fieldValue;
			Comparsion = comparsionType;
		}
	}
}
