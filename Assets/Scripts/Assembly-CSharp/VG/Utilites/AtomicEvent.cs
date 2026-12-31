using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace VG.Utilites
{
	[Serializable]
	public class AtomicEvent : IAtomicEvent
	{
		[CompilerGenerated]
		private Action m__action;

		private event Action _action
		{
			[CompilerGenerated]
			add
			{
				Action action = this.m__action;
				while (true)
				{
					Action action2 = Interlocked.CompareExchange(ref this.m__action, (Action)Delegate.Combine(action, value), action);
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
				Action action = this.m__action;
				while (true)
				{
					Action action2 = Interlocked.CompareExchange(ref this.m__action, (Action)Delegate.Remove(action, value), action);
					if ((object)action2 == action)
					{
						break;
					}
					action = action2;
				}
			}
		}

		public void Subscribe(Action action)
		{
			_action += action;
		}

		public void Unsubscribe(Action action)
		{
			_action -= action;
		}

		public void Invoke()
		{
			this.m__action?.Invoke();
		}
	}
}
