namespace VG.Utilites
{
	public interface IDisable : IEntityListener, IListener
	{
		void OnEntityDisable();
	}
}
