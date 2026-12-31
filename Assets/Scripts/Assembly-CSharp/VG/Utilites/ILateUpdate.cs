namespace VG.Utilites
{
	public interface ILateUpdate : IManagerListener, IListener
	{
		void OnLateUpdate();
	}
}
