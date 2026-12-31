using UnityEngine;

namespace VG.Utilites
{
	public interface ICollisionStay2D : IEntityListener, IListener
	{
		void OnEntityCollisionStay2D(Collision2D other);
	}
}
