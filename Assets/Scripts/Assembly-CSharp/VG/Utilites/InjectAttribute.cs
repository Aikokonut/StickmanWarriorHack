using System;

namespace VG.Utilites
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Field | AttributeTargets.Parameter)]
	public class InjectAttribute : Attribute
	{
		public string Id { get; }

		public InjectAttribute()
		{
		}

		public InjectAttribute(string id)
		{
			Id = id;
		}
	}
}
