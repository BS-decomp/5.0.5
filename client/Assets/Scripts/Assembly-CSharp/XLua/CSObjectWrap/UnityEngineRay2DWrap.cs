using System;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class UnityEngineRay2DWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(Ray2D);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 2, 2);
			Utils.RegisterFunc(L, -3, "GetPoint", _m_GetPoint);
			Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
			Utils.RegisterFunc(L, -2, "origin", _g_get_origin);
			Utils.RegisterFunc(L, -2, "direction", _g_get_direction);
			Utils.RegisterFunc(L, -1, "origin", _s_set_origin);
			Utils.RegisterFunc(L, -1, "direction", _s_set_direction);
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
				if (Lua.lua_gettop(L) == 3 && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3))
				{
					Vector2 val;
					objectTranslator.Get(L, 2, out val);
					Vector2 val2;
					objectTranslator.Get(L, 3, out val2);
					Ray2D val3 = new Ray2D(val, val2);
					objectTranslator.PushUnityEngineRay2D(L, val3);
					return 1;
				}
				if (Lua.lua_gettop(L) == 1)
				{
					objectTranslator.PushUnityEngineRay2D(L, default(Ray2D));
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Ray2D constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetPoint(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Ray2D val;
				objectTranslator.Get(L, 1, out val);
				float distance = (float)Lua.lua_tonumber(L, 2);
				Vector2 point = val.GetPoint(distance);
				objectTranslator.PushUnityEngineVector2(L, point);
				objectTranslator.UpdateUnityEngineRay2D(L, 1, val);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_ToString(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Ray2D val;
				objectTranslator.Get(L, 1, out val);
				switch (Lua.lua_gettop(L))
				{
				case 1:
				{
					string str2 = val.ToString();
					Lua.lua_pushstring(L, str2);
					objectTranslator.UpdateUnityEngineRay2D(L, 1, val);
					return 1;
				}
				case 2:
					if (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING)
					{
						string text = Lua.lua_tostring(L, 2);
						string str = val.ToString(text);
						Lua.lua_pushstring(L, str);
						objectTranslator.UpdateUnityEngineRay2D(L, 1, val);
						return 1;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Ray2D.ToString!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_origin(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Ray2D val;
				objectTranslator.Get(L, 1, out val);
				objectTranslator.PushUnityEngineVector2(L, val.origin);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_direction(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Ray2D val;
				objectTranslator.Get(L, 1, out val);
				objectTranslator.PushUnityEngineVector2(L, val.direction);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_origin(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Ray2D val;
				objectTranslator.Get(L, 1, out val);
				Vector2 val2;
				objectTranslator.Get(L, 2, out val2);
				val.origin = val2;
				objectTranslator.UpdateUnityEngineRay2D(L, 1, val);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_direction(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Ray2D val;
				objectTranslator.Get(L, 1, out val);
				Vector2 val2;
				objectTranslator.Get(L, 2, out val2);
				val.direction = val2;
				objectTranslator.UpdateUnityEngineRay2D(L, 1, val);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}
	}
}
