using UnityEngine;

namespace VG.Utilites
{
	public interface ICollisionExit : IEntityListener, IListener
	{
		void OnEntityCollisionExit(Collision other);
	}
}
