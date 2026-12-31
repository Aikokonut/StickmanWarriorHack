using UnityEngine;

namespace VG.Utilites
{
    public class SortedPoolFactory<T> : SortedGameObjectsPool<T>
        where T : Component
    {
        public SortedPoolFactory(
            T prefab,
            int initSize = 0,
            int maxSize = int.MaxValue)
            : base(prefab, initSize, maxSize)
        {
        }

        protected override T Instantiate(
            Vector3 position,
            Quaternion rotation,
            Transform parent = null)
        {
            T item = base.Instantiate(position, rotation, parent);
            DI.Container.InjectTo(item);
            return item;
        }
    }
}
