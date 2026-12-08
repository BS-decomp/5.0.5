using System;

namespace XLua
{
	public static class TypeExtensions
	{
		public static bool IsValueType(this Type type)
		{
			return type.IsValueType;
		}

		public static bool IsEnum(this Type type)
		{
			return type.IsEnum;
		}

		public static bool IsPrimitive(this Type type)
		{
			return type.IsPrimitive;
		}

		public static bool IsAbstract(this Type type)
		{
			return type.IsAbstract;
		}

		public static bool IsSealed(this Type type)
		{
			return type.IsSealed;
		}

		public static bool IsInterface(this Type type)
		{
			return type.IsInterface;
		}

		public static bool IsClass(this Type type)
		{
			return type.IsClass;
		}

		public static Type BaseType(this Type type)
		{
			return type.BaseType;
		}

		public static bool IsGenericType(this Type type)
		{
			return type.IsGenericType;
		}

		public static bool IsGenericTypeDefinition(this Type type)
		{
			return type.IsGenericTypeDefinition;
		}

		public static bool IsNestedPublic(this Type type)
		{
			return type.IsNestedPublic;
		}

		public static bool IsPublic(this Type type)
		{
			return type.IsPublic;
		}
	}
}
