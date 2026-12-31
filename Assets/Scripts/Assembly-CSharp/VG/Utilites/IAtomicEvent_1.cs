using System;

namespace VG.Utilites
{
	public interface IAtomicEvent<out T>
	{
		void Subscribe(Action<T> action);

		void Unsubscribe(Action<T> action);
	}
}
