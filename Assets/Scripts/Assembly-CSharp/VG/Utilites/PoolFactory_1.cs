using UnityEngine;

namespace VG.Utilites
{
	public class PoolFactory<T> : GameObjectsPool<T> where T : Component
	{
		public PoolFactory(T prefab, int initSize = 0, int maxSize = 2147483647)
			: base(prefab, initSize, maxSize)
		{
		}

		protected override T Instantiate(Vector3 position, Quaternion rotation, Transform parent = null)
		{
			T val = base.Instantiate(position, rotation, parent);
			DI.Container.InjectTo(val);
			return val;
		}
	}
}
