namespace VG.Utilites
{
	public abstract class SelfInjected
	{
		protected SelfInjected()
		{
			DIContainer container = DI.Container;
			container.InjectTo(GetType(), this);
		}
	}
}
