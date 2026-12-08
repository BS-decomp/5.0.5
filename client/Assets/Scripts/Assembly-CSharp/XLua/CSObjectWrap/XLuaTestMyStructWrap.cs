using System;
using XLua.LuaDLL;
using XLuaTest;

namespace XLua.CSObjectWrap
{
	public class XLuaTestMyStructWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(MyStruct);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 4, 4);
			Utils.RegisterFunc(L, -2, "a", _g_get_a);
			Utils.RegisterFunc(L, -2, "b", _g_get_b);
			Utils.RegisterFunc(L, -2, "c", _g_get_c);
			Utils.RegisterFunc(L, -2, "e", _g_get_e);
			Utils.RegisterFunc(L, -1, "a", _s_set_a);
			Utils.RegisterFunc(L, -1, "b", _s_set_b);
			Utils.RegisterFunc(L, -1, "c", _s_set_c);
			Utils.RegisterFunc(L, -1, "e", _s_set_e);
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
				if (Lua.lua_gettop(L) == 3 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER)
				{
					int p = Lua.xlua_tointeger(L, 2);
					int p2 = Lua.xlua_tointeger(L, 3);
					MyStruct val = new MyStruct(p, p2);
					objectTranslator.PushXLuaTestMyStruct(L, val);
					return 1;
				}
				if (Lua.lua_gettop(L) == 1)
				{
					objectTranslator.PushXLuaTestMyStruct(L, default(MyStruct));
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to XLuaTest.MyStruct constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_a(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				MyStruct val;
				objectTranslator.Get(L, 1, out val);
				Lua.xlua_pushinteger(L, val.a);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_b(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				MyStruct val;
				objectTranslator.Get(L, 1, out val);
				Lua.xlua_pushinteger(L, val.b);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_c(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				MyStruct val;
				objectTranslator.Get(L, 1, out val);
				objectTranslator.PushDecimal(L, val.c);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_e(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				MyStruct val;
				objectTranslator.Get(L, 1, out val);
				objectTranslator.PushXLuaTestPedding(L, val.e);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_a(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				MyStruct val;
				objectTranslator.Get(L, 1, out val);
				val.a = Lua.xlua_tointeger(L, 2);
				objectTranslator.UpdateXLuaTestMyStruct(L, 1, val);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_b(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				MyStruct val;
				objectTranslator.Get(L, 1, out val);
				val.b = Lua.xlua_tointeger(L, 2);
				objectTranslator.UpdateXLuaTestMyStruct(L, 1, val);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_c(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				MyStruct val;
				objectTranslator.Get(L, 1, out val);
				decimal val2;
				objectTranslator.Get(L, 2, out val2);
				val.c = val2;
				objectTranslator.UpdateXLuaTestMyStruct(L, 1, val);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_e(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				MyStruct val;
				objectTranslator.Get(L, 1, out val);
				Pedding val2;
				objectTranslator.Get(L, 2, out val2);
				val.e = val2;
				objectTranslator.UpdateXLuaTestMyStruct(L, 1, val);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}
	}
}
