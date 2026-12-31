namespace VG.Utilites
{
	public interface IScreen
	{
		float ShowTime { get; }

		float HideTime { get; }

		void Show(object data);

		void Hide();
	}
}
