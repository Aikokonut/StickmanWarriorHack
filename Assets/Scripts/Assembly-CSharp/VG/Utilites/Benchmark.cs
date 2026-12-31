using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using UnityEngine.Profiling;

namespace VG.Utilites
{
	public static class Benchmark
	{
		public class Item
		{
			public string Name { get; }

			public float Time { get; protected set; }

			public long Memory { get; protected set; }

			public int Count { get; protected set; }

			protected Item(string name)
			{
				Name = name;
			}

			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(Name);
				stringBuilder.Append(" Time: ");
				stringBuilder.Append(Time);
				stringBuilder.Append(" ms, Memory: ");
				stringBuilder.Append((float)Memory * (1f / 1024f) * (1f / 1024f));
				stringBuilder.Append(" mb, Count: ");
				stringBuilder.Append(Count);
				return stringBuilder.ToString();
			}
		}

		private sealed class PrivateItem : Item
		{
			private readonly Stopwatch _stopwatch = new Stopwatch();

			private long _memory;

			public PrivateItem(string name)
				: base(name)
			{
			}

			public void Start()
			{
				long memory = GetMemory();
				Stopwatch stopwatch = _stopwatch;
				_memory = memory;
				stopwatch.Start();
			}

			public void Stop()
			{
				Stopwatch stopwatch = _stopwatch;
				stopwatch.Stop();
				Stopwatch stopwatch2 = _stopwatch;
				Count++;
				double totalMilliseconds = stopwatch2.Elapsed.TotalMilliseconds;
				int count = Count;
				long memory = Memory;
				Time = (float)totalMilliseconds / (float)count;
				Memory = (GetMemory() + memory * (count + -1) - _memory) / Count;
			}

			private static long GetMemory()
			{
				long totalAllocatedMemoryLong = Profiler.GetTotalAllocatedMemoryLong();
				return GC.GetTotalMemory(forceFullCollection: false) + totalAllocatedMemoryLong;
			}
		}

		private static readonly Dictionary<string, PrivateItem> _items;

		public static void Start(string name)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
			long num = 0L;
			if (!_items.ContainsKey(name))
			{
				Dictionary<string, PrivateItem> items = _items;
				PrivateItem value = new PrivateItem(name);
				items.Add(name, value);
			}
			_ = _items[name];
			__Rewind.Opaque<PrivateItem>("__receiver(local2)").Start();
		}

		public static Item Stop(string name)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
			long num = 0L;
			long bits;
			if (_items.ContainsKey(name))
			{
				_ = _items[name];
				__Rewind.Opaque<PrivateItem>("__receiver(local1)").Stop();
				bits = num;
			}
			else
			{
				bits = 0L;
			}
			return __Rewind.Reference<Item>(bits);
		}

		public static Item Process(string name, Action action)
		{
			if (action != null)
			{
				Start(name);
				action();
				return Stop(name);
			}
			return null;
		}

		public static Item GetItem(string name)
		{
			long num = 0L;
			long bits;
			if (_items.ContainsKey(name))
			{
				_ = _items[name];
				bits = num;
			}
			else
			{
				bits = 0L;
			}
			return __Rewind.Reference<Item>(bits);
		}

		public static IEnumerable<Item> GetItems()
		{
			return _items.Values;
		}

		public static string GetInfo()
		{
			__Rewind.Note("9 part(s) of this method were not recovered: return buffer location not recovered; Frame value used as data (%2554 Add); runtime helper Memcpy not translated; Frame value used as data (%2694 Add)");
			long num = 0L;
			Dictionary<string, PrivateItem>.ValueCollection.Enumerator enumerator = default;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("BENCHMARK INFO");
			_items.Values.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					__Rewind.Effect("__Memcpy(__frame(), &__frame()._currentValue, sizeof(PrivateItem))");
					long num2 = __Rewind.Opaque<long>("__load8(local25)");
					long bits = __Rewind.Opaque<long>("__call_indirect(__load8((t26 + 360L)), local25, __load8((t26 + 368L)), 0L, 0L)");
					stringBuilder.AppendLine(__Rewind.Reference<string>(bits));
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			return stringBuilder.ToString();
		}

		static Benchmark()
		{
			Dictionary<string, PrivateItem> items = new Dictionary<string, PrivateItem>();
			_items = items;
		}
	}
}
