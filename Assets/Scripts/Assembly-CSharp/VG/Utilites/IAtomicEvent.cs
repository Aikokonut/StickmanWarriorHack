using System;

namespace VG.Utilites
{
	public interface IAtomicEvent
	{
		void Subscribe(Action action);

		void Unsubscribe(Action action);
	}
}
