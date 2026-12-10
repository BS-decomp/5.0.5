using System;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class UnityEngineResourcesWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(Resources);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
			Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
			Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 9, 0, 0);
			Utils.RegisterFunc(L, -4, "FindObjectsOfTypeAll", _m_FindObjectsOfTypeAll_xlua_st_);
			Utils.RegisterFunc(L, -4, "Load", _m_Load_xlua_st_);
			Utils.RegisterFunc(L, -4, "LoadAsync", _m_LoadAsync_xlua_st_);
			Utils.RegisterFunc(L, -4, "LoadAll", _m_LoadAll_xlua_st_);
			Utils.RegisterFunc(L, -4, "GetBuiltinResource", _m_GetBuiltinResource_xlua_st_);
			Utils.RegisterFunc(L, -4, "LoadAssetAtPath", _m_LoadAssetAtPath_xlua_st_);
			Utils.RegisterFunc(L, -4, "UnloadAsset", _m_UnloadAsset_xlua_st_);
			Utils.RegisterFunc(L, -4, "UnloadUnusedAssets", _m_UnloadUnusedAssets_xlua_st_);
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
					Resources o = new Resources();
					objectTranslator.Push(L, o);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Resources constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_FindObjectsOfTypeAll_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Type type = (Type)objectTranslator.GetObject(L, 1, typeof(Type));
				UnityEngine.Object[] o = Resources.FindObjectsOfTypeAll(type);
				objectTranslator.Push(L, o);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Load_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 1 && (Lua.lua_isnil(L, 1) || Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
				{
					string path = Lua.lua_tostring(L, 1);
					UnityEngine.Object o = Resources.Load(path);
					objectTranslator.Push(L, o);
					return 1;
				}
				if (num == 2 && (Lua.lua_isnil(L, 1) || Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Type>(L, 2))
				{
					string path2 = Lua.lua_tostring(L, 1);
					Type systemTypeInstance = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					UnityEngine.Object o2 = Resources.Load(path2, systemTypeInstance);
					objectTranslator.Push(L, o2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Resources.Load!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_LoadAsync_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 1 && (Lua.lua_isnil(L, 1) || Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
				{
					string path = Lua.lua_tostring(L, 1);
					ResourceRequest o = Resources.LoadAsync(path);
					objectTranslator.Push(L, o);
					return 1;
				}
				if (num == 2 && (Lua.lua_isnil(L, 1) || Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Type>(L, 2))
				{
					string path2 = Lua.lua_tostring(L, 1);
					Type type = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					ResourceRequest o2 = Resources.LoadAsync(path2, type);
					objectTranslator.Push(L, o2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Resources.LoadAsync!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_LoadAll_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 1 && (Lua.lua_isnil(L, 1) || Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
				{
					string path = Lua.lua_tostring(L, 1);
					UnityEngine.Object[] o = Resources.LoadAll(path);
					objectTranslator.Push(L, o);
					return 1;
				}
				if (num == 2 && (Lua.lua_isnil(L, 1) || Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Type>(L, 2))
				{
					string path2 = Lua.lua_tostring(L, 1);
					Type systemTypeInstance = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					UnityEngine.Object[] o2 = Resources.LoadAll(path2, systemTypeInstance);
					objectTranslator.Push(L, o2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Resources.LoadAll!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetBuiltinResource_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Type type = (Type)objectTranslator.GetObject(L, 1, typeof(Type));
				string path = Lua.lua_tostring(L, 2);
				UnityEngine.Object builtinResource = Resources.GetBuiltinResource(type, path);
				objectTranslator.Push(L, builtinResource);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_LoadAssetAtPath_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				string assetPath = Lua.lua_tostring(L, 1);
				Type type = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
#if UNITY_EDITOR
				UnityEngine.Object o = UnityEditor.AssetDatabase.LoadAssetAtPath(assetPath, type);
				objectTranslator.Push(L, o);
				return 1;
#else
				return Lua.luaL_error(L, "Resources.LoadAssetAtPath is editor-only (AssetDatabase); use Resources.Load in a player build.");
#endif
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_UnloadAsset_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				UnityEngine.Object assetToUnload = (UnityEngine.Object)objectTranslator.GetObject(L, 1, typeof(UnityEngine.Object));
				Resources.UnloadAsset(assetToUnload);
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_UnloadUnusedAssets_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				AsyncOperation o = Resources.UnloadUnusedAssets();
				objectTranslator.Push(L, o);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}
	}
}
