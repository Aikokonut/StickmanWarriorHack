namespace VG.Utilites
{
	public static class DI
	{
		public static DIContainer Container { get; }

		static DI()
		{
			DIContainer dIContainer = new DIContainer();
			Container = dIContainer;
		}
	}
}
