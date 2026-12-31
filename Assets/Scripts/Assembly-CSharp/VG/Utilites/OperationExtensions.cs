using UnityEngine.Events;

namespace VG.Utilites
{
	public static class OperationExtensions
	{
		public static Operation ToOperation(this UnityEvent unityEvent)
		{
			return new Operation(unityEvent);
		}

		public static Operation ToOperation(this IAtomicEvent atomicEvent)
		{
			return new Operation(atomicEvent);
		}
	}
}
