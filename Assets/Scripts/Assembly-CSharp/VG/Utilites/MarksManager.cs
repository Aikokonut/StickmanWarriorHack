using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

namespace VG.Utilites
{
	public static class MarksManager
	{
		private class MarkPath
		{
			public string[] Marks { get; }

			public int Count { get; set; }

			public MarkPath(string[] marks, int count)
			{
				Marks = marks;
				Count = count;
			}
		}

		[CompilerGenerated]
		private static Action<string, int> m_MarkChanged;

		private static readonly List<MarkPath> _marksPathes;

		public static event Action<string, int> MarkChanged
		{
			[CompilerGenerated]
			add
			{
				Action<string, int> action = MarksManager.m_MarkChanged;
				while (true)
				{
					Delegate obj = Delegate.Combine(action, value);
					Action<string, int> value2;
					if ((object)obj != null)
					{
						Action<string, int> action2 = obj as Action<string, int>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<string, int> action3 = Interlocked.CompareExchange(ref MarksManager.m_MarkChanged, value2, action);
					if ((object)action3 == action)
					{
						break;
					}
					action = action3;
				}
			}
			[CompilerGenerated]
			remove
			{
				Action<string, int> action = MarksManager.m_MarkChanged;
				while (true)
				{
					Delegate obj = Delegate.Remove(action, value);
					Action<string, int> value2;
					if ((object)obj != null)
					{
						Action<string, int> action2 = obj as Action<string, int>;
						value2 = action2;
					}
					else
					{
						value2 = null;
					}
					Action<string, int> action3 = Interlocked.CompareExchange(ref MarksManager.m_MarkChanged, value2, action);
					if ((object)action3 == action)
					{
						break;
					}
					action = action3;
				}
			}
		}

		public static void SetMark(int count, params string[] markPath)
		{
			__Rewind.Note("3 part(s) of this method were not recovered: load: address without a typed base; store: address without a typed base; Frame value used as data (%4460 Add)");
			int num = 0;
			int num2 = 0;
			long num3 = 0L;
			string[] array = markPath;
			if (array.Length == 0)
			{
				return;
			}
			if (count != 0)
			{
				List<MarkPath> marksPathes = _marksPathes;
				Func<MarkPath, bool> predicate = (MarkPath mp) =>
				{
					long bits = 0L;
					mp.Marks.Last();
					markPath.Last();
					return __Rewind.Reference<string>(bits) == __Rewind.Reference<string>(bits);
				};
				marksPathes.FirstOrDefault(predicate);
				if (num3 != 0L)
				{
					if (__Rewind.Opaque<int>("__load4((local8 + 24L))") == count)
					{
						return;
					}
					__Rewind.Effect("__store4((local8 + 24L), count)");
				}
				else
				{
					string[] marks = markPath;
					List<MarkPath> marksPathes2 = _marksPathes;
					MarkPath item = new MarkPath(marks, count);
					marksPathes2.Add(item);
				}
				string[] array2 = markPath;
				if (array2.Length < 1)
				{
					return;
				}
				long num4 = 0L;
				int num5 = num;
				while (true)
				{
					string text = array2[num4];
					Action<string, int> markChanged = MarksManager.m_MarkChanged;
					if (markChanged != null)
					{
						int markCount = GetMarkCount(text);
						num3 = (num3 & -4294967296L) | (long)((ulong)(uint)markCount & 0xFFFFFFFFuL);
						markChanged(text, __Rewind.Opaque<int>("__frame()"));
					}
					else
					{
						num2 = num5;
					}
					long num6 = num4 + 1L;
					if (num6 >= array2.Length)
					{
						break;
					}
					num4 = num6;
					num5 = num2;
				}
			}
			else
			{
				array.Last();
				ClearMark(__Rewind.Reference<string>(num3));
			}
		}

		public static void SetMark(bool isChecked, params string[] markPath)
		{
			SetMark(isChecked ? 1 : 0, markPath);
		}

		public static void SetMark(params string[] markPath)
		{
			SetMark(1, markPath);
		}

		public static int GetMarkCount(string mark)
		{
			List<MarkPath> marksPathes = _marksPathes;
			Func<MarkPath, int> selector = (MarkPath mp) => mp.Marks.Contains(mark) ? mp.Count : 0;
			return marksPathes.Sum(selector);
		}

		public static bool GetMark(string mark)
		{
			return 0 < GetMarkCount(mark);
		}

		public static void ClearMark(string mark)
		{
			__Rewind.Note("5 part(s) of this method were not recovered: load: address without a typed base; load: address with several index terms; Frame value used as data (%3276 Add)");
			int num = 0;
			int num2 = 0;
			long num3 = 0L;
			long num4 = 0L;
			List<MarkPath> marksPathes = _marksPathes;
			Func<MarkPath, bool> predicate = (MarkPath mp) =>
			{
				long bits2 = 0L;
				mp.Marks.Last();
				return __Rewind.Reference<string>(bits2) == mark;
			};
			marksPathes.FirstOrDefault(predicate);
			if (num3 == 0L)
			{
				return;
			}
			_marksPathes.Remove(__Rewind.Reference<MarkPath>(num3));
			long num5 = __Rewind.Opaque<long>("__load8((local6 + 16L))");
			if ((int)__Rewind.Opaque<long>("__load8((t7 + 24L))") < 1)
			{
				return;
			}
			long num6 = num5 + 32L;
			long num7 = 0L;
			while (true)
			{
				long bits = __Rewind.Opaque<long>("__load8((t8 + (m0 << 3)))");
				Action<string, int> markChanged = MarksManager.m_MarkChanged;
				if (markChanged != null)
				{
					int markCount = GetMarkCount(__Rewind.Reference<string>(bits));
					num4 = (num4 & 0xFFFFFFFFL) | (long)(((ulong)(uint)markCount & 0xFFFFFFFFuL) << 32);
					markChanged(__Rewind.Reference<string>(bits), __Rewind.Opaque<int>("__frame()"));
				}
				else
				{
					num2 = num;
				}
				long num8 = num7 + 1L;
				if (num8 >= __Rewind.Opaque<int>("__load4((t7 + 24L))"))
				{
					break;
				}
				num7 = num8;
				num = num2;
			}
		}

		static MarksManager()
		{
			List<MarkPath> marksPathes = new List<MarkPath>();
			_marksPathes = marksPathes;
		}
	}
}
