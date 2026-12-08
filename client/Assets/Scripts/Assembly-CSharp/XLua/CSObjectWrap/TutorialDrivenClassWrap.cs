using System;
using Tutorial;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class TutorialDrivenClassWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(DrivenClass);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 1, 12, 2, 2);
			Utils.RegisterFunc(L, -4, "__add", __AddMeta);
			Utils.RegisterFunc(L, -3, "DMFunc", _m_DMFunc);
			Utils.RegisterFunc(L, -3, "ComplexFunc", _m_ComplexFunc);
			Utils.RegisterFunc(L, -3, "TestFunc", _m_TestFunc);
			Utils.RegisterFunc(L, -3, "DefaultValueFunc", _m_DefaultValueFunc);
			Utils.RegisterFunc(L, -3, "VariableParamsFunc", _m_VariableParamsFunc);
			Utils.RegisterFunc(L, -3, "EnumTestFunc", _m_EnumTestFunc);
			Utils.RegisterFunc(L, -3, "CallEvent", _m_CallEvent);
			Utils.RegisterFunc(L, -3, "TestLong", _m_TestLong);
			Utils.RegisterFunc(L, -3, "GetCalc", _m_GetCalc);
			Utils.RegisterFunc(L, -3, "GetSomeData", _m_GetSomeData);
			Utils.RegisterFunc(L, -3, "GenericMethodOfString", _m_GenericMethodOfString);
			Utils.RegisterFunc(L, -3, "TestEvent", _e_TestEvent);
			Utils.RegisterFunc(L, -2, "DMF", _g_get_DMF);
			Utils.RegisterFunc(L, -2, "TestDelegate", _g_get_TestDelegate);
			Utils.RegisterFunc(L, -1, "DMF", _s_set_DMF);
			Utils.RegisterFunc(L, -1, "TestDelegate", _s_set_TestDelegate);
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
					DrivenClass o = new DrivenClass();
					objectTranslator.Push(L, o);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to Tutorial.DrivenClass constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int __AddMeta(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator.Assignable<DrivenClass>(L, 1) && objectTranslator.Assignable<DrivenClass>(L, 2))
				{
					DrivenClass drivenClass = (DrivenClass)objectTranslator.GetObject(L, 1, typeof(DrivenClass));
					DrivenClass drivenClass2 = (DrivenClass)objectTranslator.GetObject(L, 2, typeof(DrivenClass));
					objectTranslator.Push(L, drivenClass + drivenClass2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to right hand of + operator, need Tutorial.DrivenClass!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_DMFunc(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				DrivenClass drivenClass = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				drivenClass.DMFunc();
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_ComplexFunc(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				DrivenClass drivenClass = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				Param1 v;
				objectTranslator.Get(L, 2, out v);
				int p = Lua.xlua_tointeger(L, 3);
				Action luafunc = objectTranslator.GetDelegate<Action>(L, 4);
				string p2;
				Action csfunc;
				double number = drivenClass.ComplexFunc(v, ref p, out p2, luafunc, out csfunc);
				Lua.lua_pushnumber(L, number);
				Lua.xlua_pushinteger(L, p);
				Lua.lua_pushstring(L, p2);
				objectTranslator.Push(L, csfunc);
				return 4;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_TestFunc(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				DrivenClass drivenClass = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER)
				{
					int i = Lua.xlua_tointeger(L, 2);
					drivenClass.TestFunc(i);
					return 0;
				}
				if (num == 2 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
				{
					string i2 = Lua.lua_tostring(L, 2);
					drivenClass.TestFunc(i2);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to Tutorial.DrivenClass.TestFunc!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_DefaultValueFunc(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				DrivenClass drivenClass = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 4 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 4) || Lua.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
				{
					int a = Lua.xlua_tointeger(L, 2);
					string b = Lua.lua_tostring(L, 3);
					string c = Lua.lua_tostring(L, 4);
					drivenClass.DefaultValueFunc(a, b, c);
					return 0;
				}
				if (num == 3 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
				{
					int a2 = Lua.xlua_tointeger(L, 2);
					string b2 = Lua.lua_tostring(L, 3);
					drivenClass.DefaultValueFunc(a2, b2);
					return 0;
				}
				if (num == 2 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER)
				{
					int a3 = Lua.xlua_tointeger(L, 2);
					drivenClass.DefaultValueFunc(a3);
					return 0;
				}
				if (num == 1)
				{
					drivenClass.DefaultValueFunc();
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to Tutorial.DrivenClass.DefaultValueFunc!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_VariableParamsFunc(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				DrivenClass drivenClass = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				int a = Lua.xlua_tointeger(L, 2);
				string[] strs = objectTranslator.GetParams<string>(L, 3);
				drivenClass.VariableParamsFunc(a, strs);
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_EnumTestFunc(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				DrivenClass drivenClass = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				TestEnum val;
				objectTranslator.Get(L, 2, out val);
				TestEnum val2 = drivenClass.EnumTestFunc(val);
				objectTranslator.PushTutorialTestEnum(L, val2);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_CallEvent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				DrivenClass drivenClass = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				drivenClass.CallEvent();
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_TestLong(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				DrivenClass drivenClass = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				long n = Lua.lua_toint64(L, 2);
				ulong n2 = drivenClass.TestLong(n);
				Lua.lua_pushuint64(L, n2);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetCalc(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				DrivenClass drivenClass = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				Calc calc = drivenClass.GetCalc();
				objectTranslator.PushAny(L, calc);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetSomeData(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				DrivenClass obj = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				int someData = obj.GetSomeData();
				Lua.xlua_pushinteger(L, someData);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GenericMethodOfString(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				DrivenClass obj = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				obj.GenericMethodOfString();
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_DMF(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				DrivenClass drivenClass = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				Lua.xlua_pushinteger(L, drivenClass.DMF);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_TestDelegate(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				DrivenClass drivenClass = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, drivenClass.TestDelegate);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_DMF(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				DrivenClass drivenClass = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				drivenClass.DMF = Lua.xlua_tointeger(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_TestDelegate(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				DrivenClass drivenClass = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				drivenClass.TestDelegate = objectTranslator.GetDelegate<Action<string>>(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _e_TestEvent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				DrivenClass drivenClass = (DrivenClass)objectTranslator.FastGetCSObj(L, 1);
				Action action = objectTranslator.GetDelegate<Action>(L, 3);
				if (action == null)
				{
					return Lua.luaL_error(L, "#3 need System.Action!");
				}
				if (num == 3)
				{
					if (Lua.xlua_is_eq_str(L, 2, "+"))
					{
						drivenClass.TestEvent += action;
						return 0;
					}
					if (Lua.xlua_is_eq_str(L, 2, "-"))
					{
						drivenClass.TestEvent -= action;
						return 0;
					}
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			Lua.luaL_error(L, "invalid arguments to Tutorial.DrivenClass.TestEvent!");
			return 0;
		}
	}
}
