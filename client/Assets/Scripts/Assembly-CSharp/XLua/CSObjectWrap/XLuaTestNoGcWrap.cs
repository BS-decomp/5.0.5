using System;
using UnityEngine;
using XLua.LuaDLL;
using XLuaTest;

namespace XLua.CSObjectWrap
{
	public class XLuaTestNoGcWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(NoGc);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 5, 5);
			Utils.RegisterFunc(L, -3, "FloatParamMethod", _m_FloatParamMethod);
			Utils.RegisterFunc(L, -3, "Vector3ParamMethod", _m_Vector3ParamMethod);
			Utils.RegisterFunc(L, -3, "StructParamMethod", _m_StructParamMethod);
			Utils.RegisterFunc(L, -3, "EnumParamMethod", _m_EnumParamMethod);
			Utils.RegisterFunc(L, -3, "DecimalParamMethod", _m_DecimalParamMethod);
			Utils.RegisterFunc(L, -2, "a1", _g_get_a1);
			Utils.RegisterFunc(L, -2, "a2", _g_get_a2);
			Utils.RegisterFunc(L, -2, "a3", _g_get_a3);
			Utils.RegisterFunc(L, -2, "a4", _g_get_a4);
			Utils.RegisterFunc(L, -2, "a5", _g_get_a5);
			Utils.RegisterFunc(L, -1, "a1", _s_set_a1);
			Utils.RegisterFunc(L, -1, "a2", _s_set_a2);
			Utils.RegisterFunc(L, -1, "a3", _s_set_a3);
			Utils.RegisterFunc(L, -1, "a4", _s_set_a4);
			Utils.RegisterFunc(L, -1, "a5", _s_set_a5);
			Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
			Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
			Utils.EndClassRegister(typeFromHandle, L, translator);
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int __CreateInstance(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (Lua.lua_gettop(L) == 1)
				{
					NoGc o = new NoGc();
					objectTranslator.Push(L, o);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to XLuaTest.NoGc constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_FloatParamMethod(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				NoGc noGc = (NoGc)objectTranslator.FastGetCSObj(L, 1);
				float p = (float)Lua.lua_tonumber(L, 2);
				float num = noGc.FloatParamMethod(p);
				Lua.lua_pushnumber(L, num);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Vector3ParamMethod(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				NoGc noGc = (NoGc)objectTranslator.FastGetCSObj(L, 1);
				Vector3 val;
				objectTranslator.Get(L, 2, out val);
				Vector3 val2 = noGc.Vector3ParamMethod(val);
				objectTranslator.PushUnityEngineVector3(L, val2);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_StructParamMethod(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				NoGc noGc = (NoGc)objectTranslator.FastGetCSObj(L, 1);
				MyStruct val;
				objectTranslator.Get(L, 2, out val);
				MyStruct val2 = noGc.StructParamMethod(val);
				objectTranslator.PushXLuaTestMyStruct(L, val2);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_EnumParamMethod(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				NoGc noGc = (NoGc)objectTranslator.FastGetCSObj(L, 1);
				MyEnum val;
				objectTranslator.Get(L, 2, out val);
				MyEnum val2 = noGc.EnumParamMethod(val);
				objectTranslator.PushXLuaTestMyEnum(L, val2);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_DecimalParamMethod(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				NoGc noGc = (NoGc)objectTranslator.FastGetCSObj(L, 1);
				decimal val;
				objectTranslator.Get(L, 2, out val);
				decimal val2 = noGc.DecimalParamMethod(val);
				objectTranslator.PushDecimal(L, val2);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_a1(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				NoGc noGc = (NoGc)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, noGc.a1);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_a2(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				NoGc noGc = (NoGc)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, noGc.a2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_a3(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				NoGc noGc = (NoGc)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, noGc.a3);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_a4(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				NoGc noGc = (NoGc)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, noGc.a4);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_a5(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				NoGc noGc = (NoGc)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, noGc.a5);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_a1(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				NoGc noGc = (NoGc)objectTranslator.FastGetCSObj(L, 1);
				noGc.a1 = (double[])objectTranslator.GetObject(L, 2, typeof(double[]));
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_a2(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				NoGc noGc = (NoGc)objectTranslator.FastGetCSObj(L, 1);
				noGc.a2 = (Vector3[])objectTranslator.GetObject(L, 2, typeof(Vector3[]));
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_a3(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				NoGc noGc = (NoGc)objectTranslator.FastGetCSObj(L, 1);
				noGc.a3 = (MyStruct[])objectTranslator.GetObject(L, 2, typeof(MyStruct[]));
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_a4(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				NoGc noGc = (NoGc)objectTranslator.FastGetCSObj(L, 1);
				noGc.a4 = (MyEnum[])objectTranslator.GetObject(L, 2, typeof(MyEnum[]));
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_a5(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				NoGc noGc = (NoGc)objectTranslator.FastGetCSObj(L, 1);
				noGc.a5 = (decimal[])objectTranslator.GetObject(L, 2, typeof(decimal[]));
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}
	}
}
