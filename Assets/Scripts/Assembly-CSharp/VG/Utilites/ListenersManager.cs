using System;
using System.Collections.Generic;
using UnityEngine;

namespace VG.Utilites
{
	[AddComponentMenu("")]
	public sealed class ListenersManager : MonoBehaviour
	{
		private static readonly ListenersManager _instance;

		private static readonly Listeners<IManagerListener> _listeners;

		public static bool IsUpdatesEnabled
		{
			get
			{
				return _instance.enabled;
			}
			set
			{
				_instance.enabled = value;
			}
		}

		static ListenersManager()
		{
			Listeners<IManagerListener> listeners = new Listeners<IManagerListener>();
			_listeners = listeners;
			GameObject gameObject = new GameObject("ListenersManager");
			_instance = gameObject.AddComponent<ListenersManager>();
			UnityEngine.Object.DontDestroyOnLoad(_instance);
		}

		public static void Add(IManagerListener listener)
		{
			_listeners.Add(listener);
		}

		public static void Add(IEnumerable<IManagerListener> listeners)
		{
			_listeners.Add(listeners);
		}

		public static void Remove(IManagerListener listener)
		{
			_listeners.Remove(listener);
		}

		public static void Remove(IEnumerable<IManagerListener> listeners)
		{
			_listeners.Remove(listeners);
		}

		public static void Invoke<T>(Action<T> action) where T : IManagerListener
		{
			_listeners.ForEach(action);
		}

		public static void Signal<T>(T signal)
		{
			Action<ISignal<T>> action = (ISignal<T> l) =>
			{
				__Rewind.Note("9 part(s) of this method were not recovered: Rgctx value used as data (%359 Load); Rgctx value used as data (%514 Load); load: address without a typed base; SharedPassed value used as data (%746 Phi)");
				if ((__Rewind.Opaque<int>("__undefined()") & 1) == 0)
				{
					long num = __Rewind.Opaque<long>("__rgctx()");
				}
				else
				{
					long num = __Rewind.Opaque<long>("__rgctx()");
				}
				if (__Rewind.Opaque<int>("__load4((__load8((m0 + 16L)) + 40L))") >= 0)
				{
				}
				__Rewind.Effect("__sharedpassed()");
				__Rewind.Effect("__call_indirect(__load8((&virtual(l) ISignal<T>.OnSignal + 16L)), __load8((&virtual(l) ISignal<T>.OnSignal + 8L)), &virtual(l) ISignal<T>.OnSignal, l, __frame())");
			};
			Invoke(action);
		}

		private void Update()
		{
			Listeners<IManagerListener> listeners = _listeners;
			Action<IUpdate> action = Update;
			listeners.ForEach(action);
		}

		private void LateUpdate()
		{
			Listeners<IManagerListener> listeners = _listeners;
			Action<ILateUpdate> action = LateUpdate;
			listeners.ForEach(action);
		}

		private void FixedUpdate()
		{
			Listeners<IManagerListener> listeners = _listeners;
			Action<IFixedUpdate> action = FixedUpdate;
			listeners.ForEach(action);
		}

		private static void Update(IUpdate listener)
		{
			listener.OnUpdate();
		}

		private static void LateUpdate(ILateUpdate listener)
		{
			listener.OnLateUpdate();
		}

		private static void FixedUpdate(IFixedUpdate listener)
		{
			listener.OnFixedUpdate();
		}
	}
}
