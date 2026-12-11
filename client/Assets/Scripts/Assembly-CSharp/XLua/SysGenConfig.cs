using System;
using System.Collections.Generic;
using UnityEngine;

namespace XLua
{
	public static class SysGenConfig
	{
		[GCOptimize(OptimizeFlag.Default)]
		private static List<Type> GCOptimize
		{
			get
			{
				List<Type> list = new List<Type>();
				list.Add(typeof(Vector2));
				list.Add(typeof(Vector3));
				list.Add(typeof(Vector4));
				list.Add(typeof(Color));
				list.Add(typeof(Quaternion));
				list.Add(typeof(Ray));
				list.Add(typeof(Bounds));
				list.Add(typeof(Ray2D));
				return list;
			}
		}

		[AdditionalProperties]
		private static Dictionary<Type, List<string>> AdditionalProperties
		{
			get
			{
				Dictionary<Type, List<string>> dictionary = new Dictionary<Type, List<string>>();
				dictionary.Add(typeof(Ray), new List<string> { "origin", "direction" });
				dictionary.Add(typeof(Ray2D), new List<string> { "origin", "direction" });
				dictionary.Add(typeof(Bounds), new List<string> { "center", "extents" });
				return dictionary;
			}
		}
	}
}
