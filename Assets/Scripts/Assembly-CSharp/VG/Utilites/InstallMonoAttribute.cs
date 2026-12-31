using System;

namespace VG.Utilites
{
	[AttributeUsage(AttributeTargets.Class)]
	public class InstallMonoAttribute : Attribute
	{
		public bool IdFromName { get; }

		public InstallType Type { get; }

		public int PoolInitSize { get; }

		public int PoolMaxSize { get; }

		public InstallMonoAttribute()
		{
		}

		public InstallMonoAttribute(bool idFromName)
		{
			IdFromName = idFromName;
		}

		public InstallMonoAttribute(InstallType type, int poolInitSize = 0, int poolMaxSize = 2147483647)
		{
			Type = type;
			PoolInitSize = poolInitSize;
			PoolMaxSize = poolMaxSize;
		}
	}
}
