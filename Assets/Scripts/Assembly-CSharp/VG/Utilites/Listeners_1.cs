using System;
using System.Collections.Generic;

namespace VG.Utilites
{
    public class Listeners<TListener> where TListener : IListener
    {
        private readonly Dictionary<Type, HashSet<TListener>> _dictionary =
            new Dictionary<Type, HashSet<TListener>>();

        private readonly Dictionary<Type, List<TListener>> _add =
            new Dictionary<Type, List<TListener>>();

        private readonly Dictionary<Type, List<TListener>> _remove =
            new Dictionary<Type, List<TListener>>();

        private Type _busy;

        public IReadOnlyDictionary<Type, int> Count
        {
            get
            {
                Dictionary<Type, int> result = new Dictionary<Type, int>();

                foreach (KeyValuePair<Type, HashSet<TListener>> pair in _dictionary)
                    result.Add(pair.Key, pair.Value.Count);

                return result;
            }
        }

        public void Add(TListener listener)
        {
            if (listener == null)
                return;

            Add(listener.GetType(), listener);
        }

        public void Add(IEnumerable<TListener> listeners)
        {
            if (listeners == null)
                return;

            foreach (TListener listener in listeners)
                Add(listener);
        }

        public void Remove(TListener listener)
        {
            if (listener == null)
                return;

            Remove(listener.GetType(), listener);
        }

        public void Remove(IEnumerable<TListener> listeners)
        {
            if (listeners == null)
                return;

            foreach (TListener listener in listeners)
                Remove(listener);
        }

        public void ForEach<T>(Action<T> action) where T : TListener
        {
            if (action == null)
                return;

            List<Type> types = new List<Type>();

            foreach (Type type in _dictionary.Keys)
            {
                if (typeof(T).IsAssignableFrom(type))
                    types.Add(type);
            }

            for (int i = 0; i < types.Count; i++)
            {
                Type type = types[i];
                HashSet<TListener> listeners = _dictionary[type];
                _busy = type;

                try
                {
                    foreach (TListener listener in listeners)
                        action((T)(object)listener);
                }
                finally
                {
                    _busy = null;
                    ApplyChanges(type);
                }
            }
        }

        private void Add(Type type, TListener listener)
        {
            if (!_dictionary.TryGetValue(type, out HashSet<TListener> set))
            {
                set = new HashSet<TListener>();
                _dictionary.Add(type, set);
                _add.Add(type, new List<TListener>());
                _remove.Add(type, new List<TListener>());
            }

            if (_busy == type)
            {
                _remove[type].Remove(listener);

                if (!set.Contains(listener) && !_add[type].Contains(listener))
                    _add[type].Add(listener);
            }
            else
            {
                set.Add(listener);
            }
        }

        private void Remove(Type type, TListener listener)
        {
            if (!_dictionary.TryGetValue(type, out HashSet<TListener> set))
                return;

            if (_busy == type)
            {
                _add[type].Remove(listener);

                if (set.Contains(listener) && !_remove[type].Contains(listener))
                    _remove[type].Add(listener);
            }
            else
            {
                set.Remove(listener);
            }
        }

        private void ApplyChanges(Type type)
        {
            if (!_dictionary.TryGetValue(type, out HashSet<TListener> set))
                return;

            List<TListener> remove = _remove[type];
            List<TListener> add = _add[type];

            for (int i = 0; i < remove.Count; i++)
                set.Remove(remove[i]);

            for (int i = 0; i < add.Count; i++)
                set.Add(add[i]);

            remove.Clear();
            add.Clear();
        }
    }
}