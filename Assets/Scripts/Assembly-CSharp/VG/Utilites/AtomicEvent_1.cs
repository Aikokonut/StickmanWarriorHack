using System;

namespace VG.Utilites
{
	[Serializable]
	public class AtomicEvent<T> : IAtomicEvent<T>
	{
		private Action<T> _action;

		public void Subscribe(Action<T> action)
		{
			_action += action;
		}

		public void Unsubscribe(Action<T> action)
		{
			_action -= action;
		}

		public void Invoke(T value)
		{
			_action?.Invoke(value);
		}
	}
}
