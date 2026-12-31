using System;

namespace VG.Utilites
{
	[AttributeUsage(AttributeTargets.Class)]
	public class InstallScriptableAttribute : Attribute
	{
		public string Id { get; }

		public InstallScriptableAttribute()
		{
		}

		public InstallScriptableAttribute(string id)
		{
			Id = id;
		}
	}
}
