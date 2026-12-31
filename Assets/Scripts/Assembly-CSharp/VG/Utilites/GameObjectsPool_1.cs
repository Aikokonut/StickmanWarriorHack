using System.Collections.Generic;
using UnityEngine;

namespace VG.Utilites
{
	public class GameObjectsPool<T> : BaseGameObjectsPool<T, HashSet<T>> where T : Component
	{
		public GameObjectsPool(T prefab, int initSize = 0, int maxSize = 2147483647)
			: base(prefab, initSize, maxSize)
		{
		}
	}
}
