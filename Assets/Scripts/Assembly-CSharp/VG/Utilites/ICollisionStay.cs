using UnityEngine;

namespace VG.Utilites
{
	public interface ICollisionStay : IEntityListener, IListener
	{
		void OnEntityCollisionStay(Collision other);
	}
}
