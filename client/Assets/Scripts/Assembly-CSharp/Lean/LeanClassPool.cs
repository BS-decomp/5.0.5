using System;
using System.Collections.Generic;

namespace Lean
{
	public static class LeanClassPool<T> where T : class
	{
		private static List<T> cache = new List<T>();

		public static T Spawn()
		{
			return Spawn(null, null);
		}

		public static T Spawn(Action<T> onSpawn)
		{
			return Spawn(null, onSpawn);
		}

		public static T Spawn(Predicate<T> match)
		{
			return Spawn(match, null);
		}

		public static T Spawn(Predicate<T> match, Action<T> onSpawn)
		{
			int num = ((match == null) ? (cache.Count - 1) : cache.FindIndex(match));
			if (num >= 0)
			{
				T val = cache[num];
				cache.RemoveAt(num);
				if (onSpawn != null)
				{
					onSpawn(val);
				}
				return val;
			}
			return (T)null;
		}

		public static void Despawn(T instance)
		{
			Despawn(instance, null);
		}

		public static void Despawn(T instance, Action<T> onDespawn)
		{
			if (instance != null)
			{
				if (onDespawn != null)
				{
					onDespawn(instance);
				}
				cache.Add(instance);
			}
		}
	}
}
