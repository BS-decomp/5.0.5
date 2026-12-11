using System;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class UnityEngineVector2Wrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(Vector2);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 6, 7, 5, 2);
			Utils.RegisterFunc(L, -4, "__add", __AddMeta);
			Utils.RegisterFunc(L, -4, "__sub", __SubMeta);
			Utils.RegisterFunc(L, -4, "__unm", __UnmMeta);
			Utils.RegisterFunc(L, -4, "__mul", __MulMeta);
			Utils.RegisterFunc(L, -4, "__div", __DivMeta);
			Utils.RegisterFunc(L, -4, "__eq", __EqMeta);
			Utils.RegisterFunc(L, -3, "Set", _m_Set);
			Utils.RegisterFunc(L, -3, "Scale", _m_Scale);
			Utils.RegisterFunc(L, -3, "Normalize", _m_Normalize);
			Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
			Utils.RegisterFunc(L, -3, "GetHashCode", _m_GetHashCode);
			Utils.RegisterFunc(L, -3, "Equals", _m_Equals);
			Utils.RegisterFunc(L, -3, "SqrMagnitude", _m_SqrMagnitude);
			Utils.RegisterFunc(L, -2, "normalized", _g_get_normalized);
			Utils.RegisterFunc(L, -2, "magnitude", _g_get_magnitude);
			Utils.RegisterFunc(L, -2, "sqrMagnitude", _g_get_sqrMagnitude);
			Utils.RegisterFunc(L, -2, "x", _g_get_x);
			Utils.RegisterFunc(L, -2, "y", _g_get_y);
			Utils.RegisterFunc(L, -1, "x", _s_set_x);
			Utils.RegisterFunc(L, -1, "y", _s_set_y);
			Utils.EndObjectRegister(typeFromHandle, L, translator, __CSIndexer, __NewIndexer, null, null, null);
			Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 13, 4, 0);
			Utils.RegisterFunc(L, -4, "Lerp", _m_Lerp_xlua_st_);
			Utils.RegisterFunc(L, -4, "MoveTowards", _m_MoveTowards_xlua_st_);
			Utils.RegisterFunc(L, -4, "Scale", _m_Scale_xlua_st_);
			Utils.RegisterFunc(L, -4, "Dot", _m_Dot_xlua_st_);
			Utils.RegisterFunc(L, -4, "Angle", _m_Angle_xlua_st_);
			Utils.RegisterFunc(L, -4, "Distance", _m_Distance_xlua_st_);
			Utils.RegisterFunc(L, -4, "ClampMagnitude", _m_ClampMagnitude_xlua_st_);
			Utils.RegisterFunc(L, -4, "SqrMagnitude", _m_SqrMagnitude_xlua_st_);
			Utils.RegisterFunc(L, -4, "Min", _m_Min_xlua_st_);
			Utils.RegisterFunc(L, -4, "Max", _m_Max_xlua_st_);
			Utils.RegisterFunc(L, -4, "SmoothDamp", _m_SmoothDamp_xlua_st_);
			Utils.RegisterObject(L, translator, -4, "kEpsilon", 1E-05f);
			Utils.RegisterFunc(L, -2, "zero", _g_get_zero);
			Utils.RegisterFunc(L, -2, "one", _g_get_one);
			Utils.RegisterFunc(L, -2, "up", _g_get_up);
			Utils.RegisterFunc(L, -2, "right", _g_get_right);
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
					float x = (float)Lua.lua_tonumber(L, 2);
					float y = (float)Lua.lua_tonumber(L, 3);
					Vector2 val = new Vector2(x, y);
					objectTranslator.PushUnityEngineVector2(L, val);
					return 1;
				}
				if (Lua.lua_gettop(L) == 1)
				{
					objectTranslator.PushUnityEngineVector2(L, default(Vector2));
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Vector2 constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		public static int __CSIndexer(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator.Assignable<Vector2>(L, 1) && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER)
				{
					Vector2 val;
					objectTranslator.Get(L, 1, out val);
					int index = Lua.xlua_tointeger(L, 2);
					Lua.lua_pushboolean(L, true);
					Lua.lua_pushnumber(L, val[index]);
					return 2;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			Lua.lua_pushboolean(L, false);
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		public static int __NewIndexer(IntPtr L)
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			try
			{
				if (objectTranslator.Assignable<Vector2>(L, 1) && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER)
				{
					Vector2 val;
					objectTranslator.Get(L, 1, out val);
					int index = Lua.xlua_tointeger(L, 2);
					val[index] = (float)Lua.lua_tonumber(L, 3);
					Lua.lua_pushboolean(L, true);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			Lua.lua_pushboolean(L, false);
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int __AddMeta(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2))
				{
					Vector2 val;
					objectTranslator.Get(L, 1, out val);
					Vector2 val2;
					objectTranslator.Get(L, 2, out val2);
					objectTranslator.PushUnityEngineVector2(L, val + val2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to right hand of + operator, need UnityEngine.Vector2!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int __SubMeta(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2))
				{
					Vector2 val;
					objectTranslator.Get(L, 1, out val);
					Vector2 val2;
					objectTranslator.Get(L, 2, out val2);
					objectTranslator.PushUnityEngineVector2(L, val - val2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to right hand of - operator, need UnityEngine.Vector2!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int __UnmMeta(IntPtr L)
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			try
			{
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				objectTranslator.PushUnityEngineVector2(L, -val);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int __MulMeta(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator.Assignable<Vector2>(L, 1) && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER)
				{
					Vector2 val;
					objectTranslator.Get(L, 1, out val);
					float num = (float)Lua.lua_tonumber(L, 2);
					objectTranslator.PushUnityEngineVector2(L, val * num);
					return 1;
				}
				if (Lua.lua_type(L, 1) == LuaTypes.LUA_TNUMBER && objectTranslator.Assignable<Vector2>(L, 2))
				{
					float num2 = (float)Lua.lua_tonumber(L, 1);
					Vector2 val2;
					objectTranslator.Get(L, 2, out val2);
					objectTranslator.PushUnityEngineVector2(L, num2 * val2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to right hand of * operator, need UnityEngine.Vector2!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int __DivMeta(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator.Assignable<Vector2>(L, 1) && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER)
				{
					Vector2 val;
					objectTranslator.Get(L, 1, out val);
					float num = (float)Lua.lua_tonumber(L, 2);
					objectTranslator.PushUnityEngineVector2(L, val / num);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to right hand of / operator, need UnityEngine.Vector2!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int __EqMeta(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2))
				{
					Vector2 val;
					objectTranslator.Get(L, 1, out val);
					Vector2 val2;
					objectTranslator.Get(L, 2, out val2);
					Lua.lua_pushboolean(L, val == val2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to right hand of == operator, need UnityEngine.Vector2!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Set(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				float new_x = (float)Lua.lua_tonumber(L, 2);
				float new_y = (float)Lua.lua_tonumber(L, 3);
				val.Set(new_x, new_y);
				objectTranslator.UpdateUnityEngineVector2(L, 1, val);
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Lerp_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				Vector2 val2;
				objectTranslator.Get(L, 2, out val2);
				float t = (float)Lua.lua_tonumber(L, 3);
				Vector2 val3 = Vector2.Lerp(val, val2, t);
				objectTranslator.PushUnityEngineVector2(L, val3);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_MoveTowards_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				Vector2 val2;
				objectTranslator.Get(L, 2, out val2);
				float maxDistanceDelta = (float)Lua.lua_tonumber(L, 3);
				Vector2 val3 = Vector2.MoveTowards(val, val2, maxDistanceDelta);
				objectTranslator.PushUnityEngineVector2(L, val3);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Scale_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				Vector2 val2;
				objectTranslator.Get(L, 2, out val2);
				Vector2 val3 = Vector2.Scale(val, val2);
				objectTranslator.PushUnityEngineVector2(L, val3);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Scale(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				Vector2 val2;
				objectTranslator.Get(L, 2, out val2);
				val.Scale(val2);
				objectTranslator.UpdateUnityEngineVector2(L, 1, val);
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Normalize(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				val.Normalize();
				objectTranslator.UpdateUnityEngineVector2(L, 1, val);
				return 0;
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
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				switch (Lua.lua_gettop(L))
				{
				case 1:
				{
					string str2 = val.ToString();
					Lua.lua_pushstring(L, str2);
					objectTranslator.UpdateUnityEngineVector2(L, 1, val);
					return 1;
				}
				case 2:
					if (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING)
					{
						string text = Lua.lua_tostring(L, 2);
						string str = val.ToString(text);
						Lua.lua_pushstring(L, str);
						objectTranslator.UpdateUnityEngineVector2(L, 1, val);
						return 1;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Vector2.ToString!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetHashCode(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				int hashCode = val.GetHashCode();
				Lua.xlua_pushinteger(L, hashCode);
				objectTranslator.UpdateUnityEngineVector2(L, 1, val);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Equals(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				object other = objectTranslator.GetObject(L, 2, typeof(object));
				bool value = val.Equals(other);
				Lua.lua_pushboolean(L, value);
				objectTranslator.UpdateUnityEngineVector2(L, 1, val);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Dot_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				Vector2 val2;
				objectTranslator.Get(L, 2, out val2);
				float num = Vector2.Dot(val, val2);
				Lua.lua_pushnumber(L, num);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Angle_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				Vector2 val2;
				objectTranslator.Get(L, 2, out val2);
				float num = Vector2.Angle(val, val2);
				Lua.lua_pushnumber(L, num);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Distance_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				Vector2 val2;
				objectTranslator.Get(L, 2, out val2);
				float num = Vector2.Distance(val, val2);
				Lua.lua_pushnumber(L, num);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_ClampMagnitude_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				float maxLength = (float)Lua.lua_tonumber(L, 2);
				Vector2 val2 = Vector2.ClampMagnitude(val, maxLength);
				objectTranslator.PushUnityEngineVector2(L, val2);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_SqrMagnitude_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				float num = Vector2.SqrMagnitude(val);
				Lua.lua_pushnumber(L, num);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_SqrMagnitude(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				float num = val.SqrMagnitude();
				Lua.lua_pushnumber(L, num);
				objectTranslator.UpdateUnityEngineVector2(L, 1, val);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Min_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				Vector2 val2;
				objectTranslator.Get(L, 2, out val2);
				Vector2 val3 = Vector2.Min(val, val2);
				objectTranslator.PushUnityEngineVector2(L, val3);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Max_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				Vector2 val2;
				objectTranslator.Get(L, 2, out val2);
				Vector2 val3 = Vector2.Max(val, val2);
				objectTranslator.PushUnityEngineVector2(L, val3);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_SmoothDamp_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 4 && objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER)
				{
					Vector2 val;
					objectTranslator.Get(L, 1, out val);
					Vector2 val2;
					objectTranslator.Get(L, 2, out val2);
					Vector2 val3;
					objectTranslator.Get(L, 3, out val3);
					float smoothTime = (float)Lua.lua_tonumber(L, 4);
					Vector2 val4 = Vector2.SmoothDamp(val, val2, ref val3, smoothTime);
					objectTranslator.PushUnityEngineVector2(L, val4);
					objectTranslator.PushUnityEngineVector2(L, val3);
					objectTranslator.UpdateUnityEngineVector2(L, 3, val3);
					return 2;
				}
				if (num == 5 && objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 5) == LuaTypes.LUA_TNUMBER)
				{
					Vector2 val5;
					objectTranslator.Get(L, 1, out val5);
					Vector2 val6;
					objectTranslator.Get(L, 2, out val6);
					Vector2 val7;
					objectTranslator.Get(L, 3, out val7);
					float smoothTime2 = (float)Lua.lua_tonumber(L, 4);
					float maxSpeed = (float)Lua.lua_tonumber(L, 5);
					Vector2 val8 = Vector2.SmoothDamp(val5, val6, ref val7, smoothTime2, maxSpeed);
					objectTranslator.PushUnityEngineVector2(L, val8);
					objectTranslator.PushUnityEngineVector2(L, val7);
					objectTranslator.UpdateUnityEngineVector2(L, 3, val7);
					return 2;
				}
				if (num == 6 && objectTranslator.Assignable<Vector2>(L, 1) && objectTranslator.Assignable<Vector2>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 5) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 6) == LuaTypes.LUA_TNUMBER)
				{
					Vector2 val9;
					objectTranslator.Get(L, 1, out val9);
					Vector2 val10;
					objectTranslator.Get(L, 2, out val10);
					Vector2 val11;
					objectTranslator.Get(L, 3, out val11);
					float smoothTime3 = (float)Lua.lua_tonumber(L, 4);
					float maxSpeed2 = (float)Lua.lua_tonumber(L, 5);
					float deltaTime = (float)Lua.lua_tonumber(L, 6);
					Vector2 val12 = Vector2.SmoothDamp(val9, val10, ref val11, smoothTime3, maxSpeed2, deltaTime);
					objectTranslator.PushUnityEngineVector2(L, val12);
					objectTranslator.PushUnityEngineVector2(L, val11);
					objectTranslator.UpdateUnityEngineVector2(L, 3, val11);
					return 2;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Vector2.SmoothDamp!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_normalized(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				objectTranslator.PushUnityEngineVector2(L, val.normalized);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_magnitude(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				Lua.lua_pushnumber(L, val.magnitude);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_sqrMagnitude(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				Lua.lua_pushnumber(L, val.sqrMagnitude);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_zero(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				objectTranslator.PushUnityEngineVector2(L, Vector2.zero);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_one(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				objectTranslator.PushUnityEngineVector2(L, Vector2.one);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_up(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				objectTranslator.PushUnityEngineVector2(L, Vector2.up);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_right(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				objectTranslator.PushUnityEngineVector2(L, Vector2.right);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_x(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				Lua.lua_pushnumber(L, val.x);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_y(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				Lua.lua_pushnumber(L, val.y);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_x(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				val.x = (float)Lua.lua_tonumber(L, 2);
				objectTranslator.UpdateUnityEngineVector2(L, 1, val);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_y(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Vector2 val;
				objectTranslator.Get(L, 1, out val);
				val.y = (float)Lua.lua_tonumber(L, 2);
				objectTranslator.UpdateUnityEngineVector2(L, 1, val);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}
	}
}
