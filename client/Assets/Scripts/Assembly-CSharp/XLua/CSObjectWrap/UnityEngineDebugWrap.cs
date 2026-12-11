using System;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class UnityEngineDebugWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(Debug);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
			Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
			Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 10, 2, 1);
			Utils.RegisterFunc(L, -4, "DrawLine", _m_DrawLine_xlua_st_);
			Utils.RegisterFunc(L, -4, "DrawRay", _m_DrawRay_xlua_st_);
			Utils.RegisterFunc(L, -4, "Break", _m_Break_xlua_st_);
			Utils.RegisterFunc(L, -4, "DebugBreak", _m_DebugBreak_xlua_st_);
			Utils.RegisterFunc(L, -4, "Log", _m_Log_xlua_st_);
			Utils.RegisterFunc(L, -4, "LogError", _m_LogError_xlua_st_);
			Utils.RegisterFunc(L, -4, "ClearDeveloperConsole", _m_ClearDeveloperConsole_xlua_st_);
			Utils.RegisterFunc(L, -4, "LogException", _m_LogException_xlua_st_);
			Utils.RegisterFunc(L, -4, "LogWarning", _m_LogWarning_xlua_st_);
			Utils.RegisterFunc(L, -2, "developerConsoleVisible", _g_get_developerConsoleVisible);
			Utils.RegisterFunc(L, -2, "isDebugBuild", _g_get_isDebugBuild);
			Utils.RegisterFunc(L, -1, "developerConsoleVisible", _s_set_developerConsoleVisible);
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
					Debug o = new Debug();
					objectTranslator.Push(L, o);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_DrawLine_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2))
				{
					Vector3 val;
					objectTranslator.Get(L, 1, out val);
					Vector3 val2;
					objectTranslator.Get(L, 2, out val2);
					Debug.DrawLine(val, val2);
					return 0;
				}
				if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Color>(L, 3))
				{
					Vector3 val3;
					objectTranslator.Get(L, 1, out val3);
					Vector3 val4;
					objectTranslator.Get(L, 2, out val4);
					Color val5;
					objectTranslator.Get(L, 3, out val5);
					Debug.DrawLine(val3, val4, val5);
					return 0;
				}
				if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER)
				{
					Vector3 val6;
					objectTranslator.Get(L, 1, out val6);
					Vector3 val7;
					objectTranslator.Get(L, 2, out val7);
					Color val8;
					objectTranslator.Get(L, 3, out val8);
					float duration = (float)Lua.lua_tonumber(L, 4);
					Debug.DrawLine(val6, val7, val8, duration);
					return 0;
				}
				if (num == 5 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 5) == LuaTypes.LUA_TBOOLEAN)
				{
					Vector3 val9;
					objectTranslator.Get(L, 1, out val9);
					Vector3 val10;
					objectTranslator.Get(L, 2, out val10);
					Color val11;
					objectTranslator.Get(L, 3, out val11);
					float duration2 = (float)Lua.lua_tonumber(L, 4);
					bool depthTest = Lua.lua_toboolean(L, 5);
					Debug.DrawLine(val9, val10, val11, duration2, depthTest);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.DrawLine!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_DrawRay_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2))
				{
					Vector3 val;
					objectTranslator.Get(L, 1, out val);
					Vector3 val2;
					objectTranslator.Get(L, 2, out val2);
					Debug.DrawRay(val, val2);
					return 0;
				}
				if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Color>(L, 3))
				{
					Vector3 val3;
					objectTranslator.Get(L, 1, out val3);
					Vector3 val4;
					objectTranslator.Get(L, 2, out val4);
					Color val5;
					objectTranslator.Get(L, 3, out val5);
					Debug.DrawRay(val3, val4, val5);
					return 0;
				}
				if (num == 4 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER)
				{
					Vector3 val6;
					objectTranslator.Get(L, 1, out val6);
					Vector3 val7;
					objectTranslator.Get(L, 2, out val7);
					Color val8;
					objectTranslator.Get(L, 3, out val8);
					float duration = (float)Lua.lua_tonumber(L, 4);
					Debug.DrawRay(val6, val7, val8, duration);
					return 0;
				}
				if (num == 5 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 5) == LuaTypes.LUA_TBOOLEAN)
				{
					Vector3 val9;
					objectTranslator.Get(L, 1, out val9);
					Vector3 val10;
					objectTranslator.Get(L, 2, out val10);
					Color val11;
					objectTranslator.Get(L, 3, out val11);
					float duration2 = (float)Lua.lua_tonumber(L, 4);
					bool depthTest = Lua.lua_toboolean(L, 5);
					Debug.DrawRay(val9, val10, val11, duration2, depthTest);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.DrawRay!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Break_xlua_st_(IntPtr L)
		{
			try
			{
				Debug.Break();
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_DebugBreak_xlua_st_(IntPtr L)
		{
			try
			{
				Debug.DebugBreak();
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Log_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 1 && objectTranslator.Assignable<object>(L, 1))
				{
					object message = objectTranslator.GetObject(L, 1, typeof(object));
					Debug.Log(message);
					return 0;
				}
				if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<UnityEngine.Object>(L, 2))
				{
					object message2 = objectTranslator.GetObject(L, 1, typeof(object));
					UnityEngine.Object context = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
					Debug.Log(message2, context);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.Log!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_LogError_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 1 && objectTranslator.Assignable<object>(L, 1))
				{
					object message = objectTranslator.GetObject(L, 1, typeof(object));
					Debug.LogError(message);
					return 0;
				}
				if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<UnityEngine.Object>(L, 2))
				{
					object message2 = objectTranslator.GetObject(L, 1, typeof(object));
					UnityEngine.Object context = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
					Debug.LogError(message2, context);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.LogError!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_ClearDeveloperConsole_xlua_st_(IntPtr L)
		{
			try
			{
				Debug.ClearDeveloperConsole();
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_LogException_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 1 && objectTranslator.Assignable<Exception>(L, 1))
				{
					Exception exception = (Exception)objectTranslator.GetObject(L, 1, typeof(Exception));
					Debug.LogException(exception);
					return 0;
				}
				if (num == 2 && objectTranslator.Assignable<Exception>(L, 1) && objectTranslator.Assignable<UnityEngine.Object>(L, 2))
				{
					Exception exception2 = (Exception)objectTranslator.GetObject(L, 1, typeof(Exception));
					UnityEngine.Object context = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
					Debug.LogException(exception2, context);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.LogException!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_LogWarning_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 1 && objectTranslator.Assignable<object>(L, 1))
				{
					object message = objectTranslator.GetObject(L, 1, typeof(object));
					Debug.LogWarning(message);
					return 0;
				}
				if (num == 2 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<UnityEngine.Object>(L, 2))
				{
					object message2 = objectTranslator.GetObject(L, 1, typeof(object));
					UnityEngine.Object context = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
					Debug.LogWarning(message2, context);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Debug.LogWarning!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_developerConsoleVisible(IntPtr L)
		{
			try
			{
				Lua.lua_pushboolean(L, Debug.developerConsoleVisible);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_isDebugBuild(IntPtr L)
		{
			try
			{
				Lua.lua_pushboolean(L, Debug.isDebugBuild);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_developerConsoleVisible(IntPtr L)
		{
			try
			{
				Debug.developerConsoleVisible = Lua.lua_toboolean(L, 1);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}
	}
}
