namespace VG.Utilites
{
	public interface ISignal<in T> : IEntityListener, IListener, IManagerListener
	{
		void OnSignal(T signal);
	}
}
