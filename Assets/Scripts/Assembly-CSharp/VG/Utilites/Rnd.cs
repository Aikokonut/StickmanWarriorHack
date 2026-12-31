using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace VG.Utilites
{
	public static class Rnd
	{
		public static float Value => UnityEngine.Random.value;

		static Rnd()
		{
			UnityEngine.Random.InitState(DateTime.Now.Millisecond);
		}

		public static int Range(int min, int max, bool inclusive = false)
		{
			return UnityEngine.Random.Range(min, (inclusive ? 1 : 0) + max);
		}

		public static float Range(float min, float max)
		{
			return UnityEngine.Random.Range(min, max);
		}

		public static bool Chance(int chance)
		{
			return UnityEngine.Random.Range(1, 100) <= chance;
		}

		public static bool Chance(float chance)
		{
			return UnityEngine.Random.Range(0f, 100f) < chance;
		}

		public static void WithSeed(int seed, Action action)
		{
			UnityEngine.Random.State state = UnityEngine.Random.state;
			UnityEngine.Random.InitState(seed);
			action?.Invoke();
			UnityEngine.Random.state = state;
		}

		public static T WithSeed<T>(int seed, Func<T> function)
		{
			T val = default;
			UnityEngine.Random.State state = UnityEngine.Random.state;
			UnityEngine.Random.InitState(seed);
			T val2 = default;
			if (function != null)
			{
				function();
				val2 = val;
			}
			UnityEngine.Random.state = state;
			val = val2;
			return val2;
		}

		public static bool AsChance(this int chance)
		{
			return Chance(chance);
		}

		public static bool AsChance(this float chance)
		{
			return Chance(chance);
		}

		public static void AsSeed(this int seed, Action action)
		{
			WithSeed(seed, action);
		}

		public static T AsSeed<T>(this int seed, Func<T> function)
		{
			T result = default;
			WithSeed(seed, function);
			return result;
		}

		public static T Enum<T>() where T : Enum
		{
			__Rewind.Note("2 part(s) of this method were not recovered: runtime helper Memcpy not translated; Unboxed value used as data (%1682 Proj)");
			T val = default;
			System.Enum.GetValues(typeof(T));
			return __Rewind.Opaque<T>("__Memcpy(&result0, __unboxed(), sizeof(T))");
		}

		public static T GetRandom<T>(this IEnumerable<T> collection)
		{
			T result = default;
			object obj;
			if (!(collection is IList<T> list))
			{
				T[] array = collection.ToArray();
				obj = array;
			}
			else
			{
				obj = list;
			}
			((IEnumerable<T>)obj).ElementAt(Range(0, ((ICollection<T>)obj).Count));
			return result;
		}
	}
}
