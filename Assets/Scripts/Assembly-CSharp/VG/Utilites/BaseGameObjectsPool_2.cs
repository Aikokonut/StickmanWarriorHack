using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VG.Utilites
{
    public abstract class BaseGameObjectsPool<T, TCollection> : IEnumerable<T>
        where T : Component
        where TCollection : ICollection<T>, new()
    {
        protected readonly TCollection _active;
        protected readonly Queue<T> _disabled;

        public T Prefab { get; }
        public int MaxSize { get; }
        public int Count => _active.Count + _disabled.Count;

        protected BaseGameObjectsPool(T prefab, int initSize = 0, int maxSize = int.MaxValue)
        {
            if (prefab == null)
                throw new NullReferenceException();

            _active = new TCollection();
            _disabled = new Queue<T>();
            Prefab = prefab;
            MaxSize = Math.Max(1, maxSize);

            Prefab.gameObject.SetActive(false);
            Init(initSize);
        }

        public IEnumerator<T> GetEnumerator()
        {
            return _active.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public T Get(
            Vector3 position,
            Quaternion rotation,
            Transform parent,
            Action<T> initAction = null)
        {
            T item;

            if (_disabled.Count > 0)
            {
                item = _disabled.Dequeue();
                item.transform.SetParent(parent);
                item.transform.SetPositionAndRotation(position, rotation);
            }
            else if (Count < MaxSize)
            {
                item = Instantiate(position, rotation, parent);
            }
            else
            {
                foreach (T activeItem in _active)
                {
                    item = activeItem;
                    initAction?.Invoke(item);
                    AfterGet();
                    return item;
                }

                return null;
            }

            _active.Add(item);
            item.gameObject.SetActive(true);
            initAction?.Invoke(item);
            AfterGet();

            return item;
        }

        public T Get(
            Vector3 position,
            Quaternion rotation,
            bool keepParent = false,
            Action<T> initAction = null)
        {
            return Get(
                position,
                rotation,
                keepParent ? Prefab.transform.parent : null,
                initAction);
        }

        public T Get(Transform parent, Action<T> initAction = null)
        {
            if (parent == null)
                return Get(false, initAction);

            return Get(parent.position, parent.rotation, parent, initAction);
        }

        public T Get(bool keepParent = false, Action<T> initAction = null)
        {
            return Get(
                Prefab.transform.position,
                Prefab.transform.rotation,
                keepParent,
                initAction);
        }

        public void Put(T poolObject)
        {
            if (poolObject == null || !_active.Remove(poolObject))
                return;

            poolObject.gameObject.SetActive(false);
            _disabled.Enqueue(poolObject);
        }

        public void PutAll()
        {
            T[] items = new T[_active.Count];
            _active.CopyTo(items, 0);
            _active.Clear();

            for (int i = 0; i < items.Length; i++)
            {
                T item = items[i];
                if (item == null)
                    continue;

                item.gameObject.SetActive(false);
                _disabled.Enqueue(item);
            }
        }

        public void DestroyAll()
        {
            foreach (T item in _active)
            {
                if (item != null)
                    UnityEngine.Object.Destroy(item.gameObject);
            }

            _active.Clear();

            while (_disabled.Count > 0)
            {
                T item = _disabled.Dequeue();

                if (item != null)
                    UnityEngine.Object.Destroy(item.gameObject);
            }
        }

        protected virtual T Instantiate(
            Vector3 position,
            Quaternion rotation,
            Transform parent = null)
        {
            return UnityEngine.Object.Instantiate(Prefab, position, rotation, parent);
        }

        protected virtual void AfterGet()
        {
        }

        private void Init(int initSize)
        {
            int size = Math.Min(initSize, MaxSize);

            if (size < 1)
                return;

            Vector3 position = Prefab.transform.position;
            Quaternion rotation = Prefab.transform.rotation;
            Transform parent = Prefab.transform.parent;

            for (int i = 0; i < size; i++)
            {
                T item = Instantiate(position, rotation, parent);

                if (item != null)
                {
                    item.gameObject.SetActive(false);
                    _disabled.Enqueue(item);
                }
            }
        }
    }
}
