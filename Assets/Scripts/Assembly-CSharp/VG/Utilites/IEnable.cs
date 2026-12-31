namespace VG.Utilites
{
	public interface IEnable : IEntityListener, IListener
	{
		void OnEntityEnable();
	}
}
