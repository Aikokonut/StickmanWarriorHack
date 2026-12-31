using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

namespace VG.Utilites
{
	public class Operation
	{
		[CompilerGenerated]
		private sealed class __c__DisplayClass0_0
		{
			public Action<Operation> create;

			public Operation operation;

			internal void Create__b__0()
			{
				Action<Operation> action = create;
				action(operation);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass3_0
		{
			public Action<Action> eventRemove;

			public Operation __4__this;

			public Action<Action> eventAdd;

			internal void _ctor__g__Process_0()
			{
				Action<Action> action = eventRemove;
				Action obj = _ctor__g__Process_0;
				action(obj);
				Operation operation = __4__this;
				operation.Finish();
			}

			internal void _ctor__b__1()
			{
				Action<Action> action = eventAdd;
				Action obj = _ctor__g__Process_0;
				action(obj);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass4_0
		{
			public UnityEvent unityEvent;

			public Operation __4__this;

			internal void _ctor__g__Process_0()
			{
				UnityEvent unityEvent = this.unityEvent;
				UnityAction call = _ctor__g__Process_0;
				unityEvent.RemoveListener(call);
				Operation operation = __4__this;
				operation.Finish();
			}

			internal void _ctor__b__1()
			{
				UnityEvent unityEvent = this.unityEvent;
				UnityAction call = _ctor__g__Process_0;
				unityEvent.AddListener(call);
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass5_0
		{
			public Func<Task> function;

			public Operation __4__this;

			internal async void _ctor__g__Process_0()
			{
				await function();
				__4__this.Finish();
			}
		}

		[CompilerGenerated]
		private sealed class __c__DisplayClass6_0
		{
			public IAtomicEvent atomicEvent;

			public Operation __4__this;

			internal void _ctor__g__Process_0()
			{
				IAtomicEvent atomicEvent = this.atomicEvent;
				Action action = _ctor__g__Process_0;
				atomicEvent.Unsubscribe(action);
				Operation operation = __4__this;
				operation.Finish();
			}

			internal void _ctor__b__1()
			{
				IAtomicEvent atomicEvent = this.atomicEvent;
				Action action = _ctor__g__Process_0;
				atomicEvent.Subscribe(action);
			}
		}

		[CompilerGenerated]
		private Action m_Started;

		[CompilerGenerated]
		private Action m_Finished;

		public bool IsBusy { get; private set; }

		public event Action Started
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_Started;
				while (true)
				{
					Action action2 = Interlocked.CompareExchange(ref this.m_Started, (Action)Delegate.Combine(action, value), action);
					if ((object)action2 == action)
					{
						break;
					}
					action = action2;
				}
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_Started;
				while (true)
				{
					Action action2 = Interlocked.CompareExchange(ref this.m_Started, (Action)Delegate.Remove(action, value), action);
					if ((object)action2 == action)
					{
						break;
					}
					action = action2;
				}
			}
		}

		public event Action Finished
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m_Finished;
				while (true)
				{
					Action action2 = Interlocked.CompareExchange(ref this.m_Finished, (Action)Delegate.Combine(action, value), action);
					if ((object)action2 == action)
					{
						break;
					}
					action = action2;
				}
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.m_Finished;
				while (true)
				{
					Action action2 = Interlocked.CompareExchange(ref this.m_Finished, (Action)Delegate.Remove(action, value), action);
					if ((object)action2 == action)
					{
						break;
					}
					action = action2;
				}
			}
		}

		public static Operation Create(Action<Operation> create)
		{
			__c__DisplayClass0_0 obj = new __c__DisplayClass0_0();
			obj.create = create;
			Operation operation = new Operation();
			obj.operation = operation;
			Operation operation2 = obj.operation;
			Action value = obj.Create__b__0;
			operation2.Started += value;
			return obj.operation;
		}

		public Operation()
		{
		}

		public Operation(Action onStart)
		{
			Started += onStart;
			Action value = Finish;
			Started += value;
		}

		public Operation(Action<Action> eventAdd, Action<Action> eventRemove)
		{
			__c__DisplayClass3_0 obj = new __c__DisplayClass3_0();
			obj.eventRemove = eventRemove;
			obj.eventAdd = eventAdd;
			obj.__4__this = this;
			Action value = obj._ctor__b__1;
			Started += value;
		}

		public Operation(UnityEvent unityEvent)
		{
			__c__DisplayClass4_0 obj = new __c__DisplayClass4_0();
			obj.unityEvent = unityEvent;
			obj.__4__this = this;
			Action value = obj._ctor__b__1;
			Started += value;
		}

		public Operation(Func<Task> function)
		{
			__c__DisplayClass5_0 obj = new __c__DisplayClass5_0();
			obj.function = function;
			obj.__4__this = this;
			Action value = obj._ctor__g__Process_0;
			Started += value;
		}

		public Operation(IAtomicEvent atomicEvent)
		{
			__c__DisplayClass6_0 obj = new __c__DisplayClass6_0();
			obj.atomicEvent = atomicEvent;
			obj.__4__this = this;
			Action value = obj._ctor__b__1;
			Started += value;
		}

		public virtual void Start()
		{
			if (IsBusy)
			{
				UnityEngine.Debug.LogWarning("Can't start a busy operation!");
				return;
			}
			Action action = this.m_Started;
			IsBusy = true;
			action?.Invoke();
		}

		public virtual void Finish()
		{
			Action action = this.m_Finished;
			IsBusy = false;
			action?.Invoke();
		}
	}
}
