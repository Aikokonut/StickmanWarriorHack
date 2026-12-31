using UnityEngine;

namespace VG.Utilites
{
	public class Factory<T> where T : Component
	{
		public T Prefab { get; }

		public Factory(T prefab)
		{
			Prefab = prefab;
			T prefab2 = Prefab;
			prefab2.gameObject.SetActive(value: false);
		}

		public T Instantiate()
		{
			T val = Object.Instantiate(Prefab);
			DI.Container.InjectTo(val);
			val.gameObject.SetActive(value: true);
			return val;
		}
	}
}
