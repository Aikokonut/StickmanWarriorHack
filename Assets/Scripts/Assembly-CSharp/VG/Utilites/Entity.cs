using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace VG.Utilites
{
	public abstract class Entity : MonoBehaviour, IEntityListener, IListener, IManagerListener
	{
		private bool _wasEnable;

		private readonly Dictionary<Type, HashSet<EntityComponent>> _components = new Dictionary<Type, HashSet<EntityComponent>>();

		private readonly Listeners<IEntityListener> _listeners = new Listeners<IEntityListener>();

		private readonly Dictionary<Type, object> _data = new Dictionary<Type, object>();

		public Transform Transform { get; private set; }

		public GameObject GameObject { get; private set; }

		public void InvokeListeners<T>(Action<T> action) where T : IEntityListener
		{
			_listeners.ForEach(action);
		}

		public void Add(Type type, EntityComponent component)
		{
			component.Init(this);
			_listeners.Add(component);
			if (!_components.ContainsKey(type))
			{
				Dictionary<Type, HashSet<EntityComponent>> components = _components;
				HashSet<EntityComponent> value = new HashSet<EntityComponent>();
				components.Add(type, value);
			}
			_components[type].Add(component);
			if (_wasEnable && gameObject.activeInHierarchy)
			{
				ListenersManager.Add(component);
			}
			if (component is IAwake awake)
			{
				awake.OnAwake();
			}
			if (component is IStart start)
			{
				start.OnStart();
			}
		}

		public void Add<T>(T component) where T : EntityComponent
		{
			Add(typeof(T), component);
		}

		public EntityComponent Add(Type type)
		{
			ConstructorInfo constructor = type.GetConstructor(new Type[0]);
			EntityComponent entityComponent;
			if ((object)constructor != null)
			{
				object obj = constructor.Invoke(null);
				entityComponent = (EntityComponent)((obj == null) ? null : obj);
			}
			else
			{
				entityComponent = null;
			}
			Add(entityComponent);
			return entityComponent;
		}

		public T Add<T>() where T : EntityComponent, new()
		{
			T component = new T();
			Add(component);
			return component;
		}

		public void Remove(Type type, EntityComponent component)
		{
			Dictionary<Type, HashSet<EntityComponent>> components = _components;
			HashSet<EntityComponent> value = null;
			if (components.TryGetValue(type, out value))
			{
				value.Remove(component);
			}
		}

		public void Remove<T>(T component) where T : EntityComponent
		{
			Remove(typeof(T), component);
		}

		public void RemoveAll(Type type)
		{
			Dictionary<Type, HashSet<EntityComponent>> components = _components;
			HashSet<EntityComponent> value = null;
			if (components.TryGetValue(type, out value))
			{
				value.Clear();
			}
		}

		public void RemoveAll<T>() where T : EntityComponent
		{
			RemoveAll(typeof(T));
		}

		public EntityComponent Get(Type type)
		{
			Dictionary<Type, HashSet<EntityComponent>> components = _components;
			HashSet<EntityComponent> value = null;
			if (components.TryGetValue(type, out value))
			{
				foreach (EntityComponent component in value)
				{
					return component;
				}
			}
			return null;
		}

		public T Get<T>() where T : EntityComponent
		{
			EntityComponent entityComponent = Get(typeof(T));
			if (entityComponent != null)
			{
				return entityComponent as T;
			}
			return null;
		}

		public bool TryGet(Type type, out EntityComponent component)
		{
			component = Get(type);
			return component != null;
		}

		public bool TryGet<T>(out T component) where T : EntityComponent
		{
			component = Get<T>();
			return component != null;
		}

		public EntityComponent GetOrAdd(Type type)
		{
			EntityComponent entityComponent = Get(type);
			if (entityComponent != null)
			{
				return entityComponent;
			}
			return Add(type);
		}

		public T GetOrAdd<T>() where T : EntityComponent, new()
		{
			T val = Get<T>();
			if (val != null)
			{
				return val;
			}
			return Add<T>();
		}

		public IEnumerable<EntityComponent> GetAll(Type type)
		{
			Dictionary<Type, HashSet<EntityComponent>> components = _components;
			HashSet<EntityComponent> value = null;
			return (!components.TryGetValue(type, out value)) ? null : value;
		}

		public IEnumerable<T> GetAll<T>() where T : EntityComponent
		{
			IEnumerable<EntityComponent> all = GetAll(typeof(T));
			if (all != null)
			{
				return all as IEnumerable<T>;
			}
			return null;
		}

		protected void AddData<T>(T data)
		{
			Type typeFromHandle = typeof(T);
			Dictionary<Type, object> data2 = _data;
			if (!data2.TryAdd(typeFromHandle, data))
			{
				Debug.LogWarning($"Entity data with type {typeFromHandle} is already exists!");
			}
		}

		protected void RemoveData<T>()
		{
			Dictionary<Type, object> data = _data;
			data.Remove(typeof(T));
		}

		public T GetData<T>()
		{
			Dictionary<Type, object> data = _data;
			object value = null;
			if (data.TryGetValue(typeof(T), out value))
			{
				return (T)value;
			}
			return default;
		}

		public void TryGetData<T>(out T data)
		{
			Dictionary<Type, object> data2 = _data;
			object value = null;
			if (data2.TryGetValue(typeof(T), out value))
			{
				data = (T)value;
			}
			else
			{
				data = default;
			}
		}

		public void Signal<T>(T signal)
		{
			Action<ISignal<T>> action = (ISignal<T> l) =>
			{
				l.OnSignal(signal);
			};
			InvokeListeners(action);
		}

		private void Awake()
		{
			Transform = transform;
			GameObject = gameObject;
			_listeners.Add(this);
			if (this is IAwake awake)
			{
				awake.OnAwake();
			}
		}

		private void Start()
		{
			if (this is IStart start)
			{
				start.OnStart();
			}
		}

		private void OnEnable()
		{
			Listeners<IEntityListener> listeners = _listeners;
			Action<IEnable> action = (IEnable l) =>
			{
				l.OnEntityEnable();
			};
			listeners.ForEach(action);
			ListenersManager.Add(this);
			foreach (HashSet<EntityComponent> components in _components.Values)
			{
				ListenersManager.Add(components);
			}
			if (!_wasEnable)
			{
				_wasEnable = true;
			}
		}

		private void OnDisable()
		{
			Listeners<IEntityListener> listeners = _listeners;
			Action<IDisable> action = (IDisable l) =>
			{
				l.OnEntityDisable();
			};
			listeners.ForEach(action);
			ListenersManager.Remove(this);
			foreach (HashSet<EntityComponent> components in _components.Values)
			{
				ListenersManager.Remove(components);
			}
		}

		private void OnDestroy()
		{
			Listeners<IEntityListener> listeners = _listeners;
			Action<IDestroy> action = (IDestroy l) =>
			{
				l.OnEntityDestroy();
			};
			listeners.ForEach(action);
			foreach (HashSet<EntityComponent> components in _components.Values)
			{
				ListenersManager.Remove(components);
			}
		}

		private void OnBecameVisible()
		{
			Listeners<IEntityListener> listeners = _listeners;
			Action<IBecameVisible> action = (IBecameVisible l) =>
			{
				l.OnEntityBecameVisible();
			};
			listeners.ForEach(action);
		}

		private void OnBecameInvisible()
		{
			Listeners<IEntityListener> listeners = _listeners;
			Action<IBecameInvisible> action = (IBecameInvisible l) =>
			{
				l.OnEntityBecameInvisible();
			};
			listeners.ForEach(action);
		}

		private void OnCollisionEnter(Collision other)
		{
			Listeners<IEntityListener> listeners = _listeners;
			Action<ICollisionEnter> action = (ICollisionEnter l) =>
			{
				l.OnEntityCollisionEnter(other);
			};
			listeners.ForEach(action);
		}

		private void OnCollisionStay(Collision other)
		{
			Listeners<IEntityListener> listeners = _listeners;
			Action<ICollisionStay> action = (ICollisionStay l) =>
			{
				l.OnEntityCollisionStay(other);
			};
			listeners.ForEach(action);
		}

		private void OnCollisionExit(Collision other)
		{
			Listeners<IEntityListener> listeners = _listeners;
			Action<ICollisionExit> action = (ICollisionExit l) =>
			{
				l.OnEntityCollisionExit(other);
			};
			listeners.ForEach(action);
		}

		private void OnCollisionEnter2D(Collision2D other)
		{
			Listeners<IEntityListener> listeners = _listeners;
			Action<ICollisionEnter2D> action = (ICollisionEnter2D l) =>
			{
				l.OnEntityCollisionEnter2D(other);
			};
			listeners.ForEach(action);
		}

		private void OnCollisionStay2D(Collision2D other)
		{
			Listeners<IEntityListener> listeners = _listeners;
			Action<ICollisionStay2D> action = (ICollisionStay2D l) =>
			{
				l.OnEntityCollisionStay2D(other);
			};
			listeners.ForEach(action);
		}

		private void OnCollisionExit2D(Collision2D other)
		{
			Listeners<IEntityListener> listeners = _listeners;
			Action<ICollisionExit2D> action = (ICollisionExit2D l) =>
			{
				l.OnEntityCollisionExit2D(other);
			};
			listeners.ForEach(action);
		}
	}
}
