using System;
using System.Collections.Generic;
using UnityEngine;

namespace VG.Utilites
{
    public class SortedGameObjectsPool<T> : BaseGameObjectsPool<T, List<T>>
        where T : Component
    {
        private Action _sort;

        public int SiblingIndexOffset { get; set; }

        public T this[int index] => _active[index];

        public SortedGameObjectsPool(
            T prefab,
            int initSize = 0,
            int maxSize = int.MaxValue)
            : base(prefab, initSize, maxSize)
        {
        }

        public void PutAt(int index)
        {
            if (index < 0 || index >= _active.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            T item = _active[index];
            _active.RemoveAt(index);

            if (item != null)
            {
                item.gameObject.SetActive(false);
                _disabled.Enqueue(item);
            }
        }

        public void SetSorting<TValue>(
            Func<T, TValue> selector,
            bool isDescending = false)
        {
            if (selector == null)
            {
                _sort = null;
                return;
            }

            _sort = () =>
            {
                _active.Sort((a, b) =>
                {
                    TValue valueA = selector(a);
                    TValue valueB = selector(b);

                    int result = Comparer<TValue>.Default.Compare(valueA, valueB);
                    return isDescending ? -result : result;
                });
            };

            Sort();
        }

        public void Sort()
        {
            if (_sort == null)
                return;

            _sort();

            for (int i = 0; i < _active.Count; i++)
            {
                if (_active[i] != null)
                    _active[i].transform.SetSiblingIndex(i + SiblingIndexOffset);
            }
        }

        protected sealed override void AfterGet()
        {
            Sort();
        }
    }
}
