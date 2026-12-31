namespace VG.Utilites
{
	public interface IUpdate : IManagerListener, IListener
	{
		void OnUpdate();
	}
}
