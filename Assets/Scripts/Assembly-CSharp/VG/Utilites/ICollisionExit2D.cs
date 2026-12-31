using UnityEngine;

namespace VG.Utilites
{
	public interface ICollisionExit2D : IEntityListener, IListener
	{
		void OnEntityCollisionExit2D(Collision2D other);
	}
}
