using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace VG.Utilites
{
	[AddComponentMenu("")]
	public sealed class CoroutineHelper : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class ProcessCoroutine__d__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int __1__state;

			private object __2__current;

			public IEnumerator coroutine;

			public Action onComplete;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return __2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return __2__current;
				}
			}

			[DebuggerHidden]
			public ProcessCoroutine__d__5(int __1__state)
			{
				this.__1__state = __1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = __1__state;
				switch (num)
				{
				case 1:
				{
					Action action = onComplete;
					__1__state = -1;
					action?.Invoke();
					break;
				}
				case 0:
					__1__state = -1;
					__2__current = _instance.StartCoroutine(coroutine);
					__1__state = 1;
					break;
				}
				return num == 0;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				NotSupportedException ex = new NotSupportedException();
				throw ex;
			}
		}

		private static readonly CoroutineHelper _instance;

		static CoroutineHelper()
		{
			GameObject gameObject = new GameObject("CoroutineHelper");
			_instance = gameObject.AddComponent<CoroutineHelper>();
			UnityEngine.Object.DontDestroyOnLoad(_instance);
		}

		public static Coroutine Start(IEnumerator coroutine, Action onComplete)
		{
			CoroutineHelper instance = _instance;
			return instance.StartCoroutine(ProcessCoroutine(coroutine, onComplete));
		}

		public static void Stop(IEnumerator coroutine)
		{
			_instance.StopCoroutine(coroutine);
		}

		public static void Stop(Coroutine coroutine)
		{
			_instance.StopCoroutine(coroutine);
		}

		[IteratorStateMachine(typeof(ProcessCoroutine__d__5))]
		private static IEnumerator ProcessCoroutine(IEnumerator coroutine, Action onComplete)
		{
			//yield-return decompiler failed: Unable to find 'return true' for yield return
			ProcessCoroutine__d__5 obj = new ProcessCoroutine__d__5(0);
			obj.coroutine = coroutine;
			obj.onComplete = onComplete;
			return obj;
		}
	}
}
