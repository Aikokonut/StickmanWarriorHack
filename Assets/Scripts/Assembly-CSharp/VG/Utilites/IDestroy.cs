namespace VG.Utilites
{
	public interface IDestroy : IEntityListener, IListener
	{
		void OnEntityDestroy();
	}
}
