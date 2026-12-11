using System;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class UnityEngineObjectWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(UnityEngine.Object);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 1, 4, 2, 2);
			Utils.RegisterFunc(L, -4, "__eq", __EqMeta);
			Utils.RegisterFunc(L, -3, "Equals", _m_Equals);
			Utils.RegisterFunc(L, -3, "GetHashCode", _m_GetHashCode);
			Utils.RegisterFunc(L, -3, "GetInstanceID", _m_GetInstanceID);
			Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
			Utils.RegisterFunc(L, -2, "name", _g_get_name);
			Utils.RegisterFunc(L, -2, "hideFlags", _g_get_hideFlags);
			Utils.RegisterFunc(L, -1, "name", _s_set_name);
			Utils.RegisterFunc(L, -1, "hideFlags", _s_set_hideFlags);
			Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
			Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 8, 0, 0);
			Utils.RegisterFunc(L, -4, "Instantiate", _m_Instantiate_xlua_st_);
			Utils.RegisterFunc(L, -4, "Destroy", _m_Destroy_xlua_st_);
			Utils.RegisterFunc(L, -4, "DestroyImmediate", _m_DestroyImmediate_xlua_st_);
			Utils.RegisterFunc(L, -4, "FindObjectsOfType", _m_FindObjectsOfType_xlua_st_);
			Utils.RegisterFunc(L, -4, "FindObjectOfType", _m_FindObjectOfType_xlua_st_);
			Utils.RegisterFunc(L, -4, "DontDestroyOnLoad", _m_DontDestroyOnLoad_xlua_st_);
			Utils.RegisterFunc(L, -4, "DestroyObject", _m_DestroyObject_xlua_st_);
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
					UnityEngine.Object o = new UnityEngine.Object();
					objectTranslator.Push(L, o);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Object constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int __EqMeta(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<UnityEngine.Object>(L, 2))
				{
					UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
					UnityEngine.Object obj2 = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
					Lua.lua_pushboolean(L, obj == obj2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to right hand of == operator, need UnityEngine.Object!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Equals(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.FastGetCSObj(L, 1);
				object o = objectTranslator.GetObject(L, 2, typeof(object));
				bool value = obj.Equals(o);
				Lua.lua_pushboolean(L, value);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetHashCode(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.FastGetCSObj(L, 1);
				int hashCode = obj.GetHashCode();
				Lua.xlua_pushinteger(L, hashCode);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetInstanceID(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.FastGetCSObj(L, 1);
				int instanceID = obj.GetInstanceID();
				Lua.xlua_pushinteger(L, instanceID);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Instantiate_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
				{
					UnityEngine.Object original = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
					UnityEngine.Object o = UnityEngine.Object.Instantiate(original);
					objectTranslator.Push(L, o);
					return 1;
				}
				if (num == 3 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Quaternion>(L, 3))
				{
					UnityEngine.Object original2 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
					Vector3 val;
					objectTranslator.Get(L, 2, out val);
					Quaternion val2;
					objectTranslator.Get(L, 3, out val2);
					UnityEngine.Object o2 = UnityEngine.Object.Instantiate(original2, val, val2);
					objectTranslator.Push(L, o2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.Instantiate!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Destroy_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
				{
					UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
					UnityEngine.Object.Destroy(obj);
					return 0;
				}
				if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER)
				{
					UnityEngine.Object obj2 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
					float t = (float)Lua.lua_tonumber(L, 2);
					UnityEngine.Object.Destroy(obj2, t);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.Destroy!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_DestroyImmediate_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
				{
					UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
					UnityEngine.Object.DestroyImmediate(obj);
					return 0;
				}
				if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && Lua.lua_type(L, 2) == LuaTypes.LUA_TBOOLEAN)
				{
					UnityEngine.Object obj2 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
					bool allowDestroyingAssets = Lua.lua_toboolean(L, 2);
					UnityEngine.Object.DestroyImmediate(obj2, allowDestroyingAssets);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.DestroyImmediate!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_FindObjectsOfType_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Type type = (Type)objectTranslator.GetObject(L, 1, typeof(Type));
				UnityEngine.Object[] o = UnityEngine.Object.FindObjectsOfType(type);
				objectTranslator.Push(L, o);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_FindObjectOfType_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Type type = (Type)objectTranslator.GetObject(L, 1, typeof(Type));
				UnityEngine.Object o = UnityEngine.Object.FindObjectOfType(type);
				objectTranslator.Push(L, o);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_DontDestroyOnLoad_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				UnityEngine.Object target = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				UnityEngine.Object.DontDestroyOnLoad(target);
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_DestroyObject_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 1 && objectTranslator.Assignable<UnityEngine.Object>(L, 1))
				{
					UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
					UnityEngine.Object.DestroyObject(obj);
					return 0;
				}
				if (num == 2 && objectTranslator.Assignable<UnityEngine.Object>(L, 1) && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER)
				{
					UnityEngine.Object obj2 = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
					float t = (float)Lua.lua_tonumber(L, 2);
					UnityEngine.Object.DestroyObject(obj2, t);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Object.DestroyObject!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_ToString(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.FastGetCSObj(L, 1);
				string str = obj.ToString();
				Lua.lua_pushstring(L, str);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_name(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushstring(L, obj.name);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_hideFlags(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, obj.hideFlags);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_name(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.FastGetCSObj(L, 1);
				obj.name = Lua.lua_tostring(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_hideFlags(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				UnityEngine.Object obj = (UnityEngine.Object)objectTranslator.FastGetCSObj(L, 1);
				HideFlags v;
				objectTranslator.Get(L, 2, out v);
				obj.hideFlags = v;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}
	}
}
