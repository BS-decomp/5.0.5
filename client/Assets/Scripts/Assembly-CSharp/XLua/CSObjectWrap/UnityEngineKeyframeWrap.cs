using System;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class UnityEngineKeyframeWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(Keyframe);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 5, 5);
			Utils.RegisterFunc(L, -2, "time", _g_get_time);
			Utils.RegisterFunc(L, -2, "value", _g_get_value);
			Utils.RegisterFunc(L, -2, "inTangent", _g_get_inTangent);
			Utils.RegisterFunc(L, -2, "outTangent", _g_get_outTangent);
			Utils.RegisterFunc(L, -2, "tangentMode", _g_get_tangentMode);
			Utils.RegisterFunc(L, -1, "time", _s_set_time);
			Utils.RegisterFunc(L, -1, "value", _s_set_value);
			Utils.RegisterFunc(L, -1, "inTangent", _s_set_inTangent);
			Utils.RegisterFunc(L, -1, "outTangent", _s_set_outTangent);
			Utils.RegisterFunc(L, -1, "tangentMode", _s_set_tangentMode);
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
					float time = (float)Lua.lua_tonumber(L, 2);
					float value = (float)Lua.lua_tonumber(L, 3);
					Keyframe keyframe = new Keyframe(time, value);
					objectTranslator.Push(L, keyframe);
					return 1;
				}
				if (Lua.lua_gettop(L) == 5 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 5) == LuaTypes.LUA_TNUMBER)
				{
					float time2 = (float)Lua.lua_tonumber(L, 2);
					float value2 = (float)Lua.lua_tonumber(L, 3);
					float inTangent = (float)Lua.lua_tonumber(L, 4);
					float outTangent = (float)Lua.lua_tonumber(L, 5);
					Keyframe keyframe2 = new Keyframe(time2, value2, inTangent, outTangent);
					objectTranslator.Push(L, keyframe2);
					return 1;
				}
				if (Lua.lua_gettop(L) == 1)
				{
					objectTranslator.Push(L, default(Keyframe));
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Keyframe constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_time(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Keyframe v;
				objectTranslator.Get(L, 1, out v);
				Lua.lua_pushnumber(L, v.time);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_value(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Keyframe v;
				objectTranslator.Get(L, 1, out v);
				Lua.lua_pushnumber(L, v.value);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_inTangent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Keyframe v;
				objectTranslator.Get(L, 1, out v);
				Lua.lua_pushnumber(L, v.inTangent);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_outTangent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Keyframe v;
				objectTranslator.Get(L, 1, out v);
				Lua.lua_pushnumber(L, v.outTangent);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_tangentMode(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Keyframe v;
				objectTranslator.Get(L, 1, out v);
				Lua.xlua_pushinteger(L, v.tangentMode);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_time(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Keyframe v;
				objectTranslator.Get(L, 1, out v);
				v.time = (float)Lua.lua_tonumber(L, 2);
				objectTranslator.Update(L, 1, v);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_value(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Keyframe v;
				objectTranslator.Get(L, 1, out v);
				v.value = (float)Lua.lua_tonumber(L, 2);
				objectTranslator.Update(L, 1, v);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_inTangent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Keyframe v;
				objectTranslator.Get(L, 1, out v);
				v.inTangent = (float)Lua.lua_tonumber(L, 2);
				objectTranslator.Update(L, 1, v);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_outTangent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Keyframe v;
				objectTranslator.Get(L, 1, out v);
				v.outTangent = (float)Lua.lua_tonumber(L, 2);
				objectTranslator.Update(L, 1, v);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_tangentMode(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Keyframe v;
				objectTranslator.Get(L, 1, out v);
				v.tangentMode = Lua.xlua_tointeger(L, 2);
				objectTranslator.Update(L, 1, v);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}
	}
}
