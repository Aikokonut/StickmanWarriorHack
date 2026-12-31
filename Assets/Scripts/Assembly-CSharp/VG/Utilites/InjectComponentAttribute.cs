using System;

namespace VG.Utilites
{
	[AttributeUsage(AttributeTargets.Field)]
	public class InjectComponentAttribute : Attribute
	{
		public string Name { get; }

		public bool OnlyFromSelf { get; }

		public InjectComponentAttribute()
		{
		}

		public InjectComponentAttribute(string name)
		{
			Name = name;
		}

		public InjectComponentAttribute(bool onlyFromSelf)
		{
			OnlyFromSelf = onlyFromSelf;
		}
	}
}
