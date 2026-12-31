using UnityEngine;

namespace VG.Utilites
{
	public interface ICollisionEnter2D : IEntityListener, IListener
	{
		void OnEntityCollisionEnter2D(Collision2D other);
	}
}
