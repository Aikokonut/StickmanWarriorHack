using UnityEngine;

namespace VG.Utilites
{
	public interface ICollisionEnter : IEntityListener, IListener
	{
		void OnEntityCollisionEnter(Collision other);
	}
}
