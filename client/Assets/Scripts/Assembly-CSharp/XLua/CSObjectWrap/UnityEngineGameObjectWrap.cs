using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class UnityEngineGameObjectWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(GameObject);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 13, 22, 3);
			Utils.RegisterFunc(L, -3, "SampleAnimation", _m_SampleAnimation);
			Utils.RegisterFunc(L, -3, "GetComponent", _m_GetComponent);
			Utils.RegisterFunc(L, -3, "GetComponentInChildren", _m_GetComponentInChildren);
			Utils.RegisterFunc(L, -3, "GetComponentInParent", _m_GetComponentInParent);
			Utils.RegisterFunc(L, -3, "GetComponents", _m_GetComponents);
			Utils.RegisterFunc(L, -3, "GetComponentsInChildren", _m_GetComponentsInChildren);
			Utils.RegisterFunc(L, -3, "GetComponentsInParent", _m_GetComponentsInParent);
			Utils.RegisterFunc(L, -3, "SetActive", _m_SetActive);
			Utils.RegisterFunc(L, -3, "CompareTag", _m_CompareTag);
			Utils.RegisterFunc(L, -3, "SendMessageUpwards", _m_SendMessageUpwards);
			Utils.RegisterFunc(L, -3, "SendMessage", _m_SendMessage);
			Utils.RegisterFunc(L, -3, "BroadcastMessage", _m_BroadcastMessage);
			Utils.RegisterFunc(L, -3, "AddComponent", _m_AddComponent);
			Utils.RegisterFunc(L, -2, "isStatic", _g_get_isStatic);
			Utils.RegisterFunc(L, -2, "transform", _g_get_transform);
			Utils.RegisterFunc(L, -2, "rigidbody", _g_get_rigidbody);
			Utils.RegisterFunc(L, -2, "rigidbody2D", _g_get_rigidbody2D);
			Utils.RegisterFunc(L, -2, "camera", _g_get_camera);
			Utils.RegisterFunc(L, -2, "light", _g_get_light);
			Utils.RegisterFunc(L, -2, "animation", _g_get_animation);
			Utils.RegisterFunc(L, -2, "constantForce", _g_get_constantForce);
			Utils.RegisterFunc(L, -2, "renderer", _g_get_renderer);
			Utils.RegisterFunc(L, -2, "audio", _g_get_audio);
			Utils.RegisterFunc(L, -2, "guiText", _g_get_guiText);
			Utils.RegisterFunc(L, -2, "guiTexture", _g_get_guiTexture);
			Utils.RegisterFunc(L, -2, "collider", _g_get_collider);
			Utils.RegisterFunc(L, -2, "collider2D", _g_get_collider2D);
			Utils.RegisterFunc(L, -2, "hingeJoint", _g_get_hingeJoint);
			Utils.RegisterFunc(L, -2, "particleEmitter", _g_get_particleEmitter);
			Utils.RegisterFunc(L, -2, "particleSystem", _g_get_particleSystem);
			Utils.RegisterFunc(L, -2, "layer", _g_get_layer);
			Utils.RegisterFunc(L, -2, "activeSelf", _g_get_activeSelf);
			Utils.RegisterFunc(L, -2, "activeInHierarchy", _g_get_activeInHierarchy);
			Utils.RegisterFunc(L, -2, "tag", _g_get_tag);
			Utils.RegisterFunc(L, -2, "gameObject", _g_get_gameObject);
			Utils.RegisterFunc(L, -1, "isStatic", _s_set_isStatic);
			Utils.RegisterFunc(L, -1, "layer", _s_set_layer);
			Utils.RegisterFunc(L, -1, "tag", _s_set_tag);
			Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
			Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 6, 0, 0);
			Utils.RegisterFunc(L, -4, "CreatePrimitive", _m_CreatePrimitive_xlua_st_);
			Utils.RegisterFunc(L, -4, "FindGameObjectWithTag", _m_FindGameObjectWithTag_xlua_st_);
			Utils.RegisterFunc(L, -4, "FindWithTag", _m_FindWithTag_xlua_st_);
			Utils.RegisterFunc(L, -4, "FindGameObjectsWithTag", _m_FindGameObjectsWithTag_xlua_st_);
			Utils.RegisterFunc(L, -4, "Find", _m_Find_xlua_st_);
			Utils.EndClassRegister(typeFromHandle, L, translator);
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int __CreateInstance(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (Lua.lua_gettop(L) == 2 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
				{
					string name = Lua.lua_tostring(L, 2);
					GameObject o = new GameObject(name);
					objectTranslator.Push(L, o);
					return 1;
				}
				if (Lua.lua_gettop(L) == 1)
				{
					GameObject o2 = new GameObject();
					objectTranslator.Push(L, o2);
					return 1;
				}
				if (Lua.lua_gettop(L) >= 2 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_type(L, 3) == LuaTypes.LUA_TNONE || objectTranslator.Assignable<Type>(L, 3)))
				{
					string name2 = Lua.lua_tostring(L, 2);
					Type[] components = objectTranslator.GetParams<Type>(L, 3);
					GameObject o3 = new GameObject(name2, components);
					objectTranslator.Push(L, o3);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_SampleAnimation(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				AnimationClip animation = (AnimationClip)objectTranslator.GetObject(L, 2, typeof(AnimationClip));
				float time = (float)Lua.lua_tonumber(L, 3);
				animation.SampleAnimation(gameObject, time);
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_CreatePrimitive_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				PrimitiveType v;
				objectTranslator.Get(L, 1, out v);
				GameObject o = GameObject.CreatePrimitive(v);
				objectTranslator.Push(L, o);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetComponent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && objectTranslator.Assignable<Type>(L, 2))
				{
					Type type = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					Component component = gameObject.GetComponent(type);
					objectTranslator.Push(L, component);
					return 1;
				}
				if (num == 2 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
				{
					string type2 = Lua.lua_tostring(L, 2);
					Component component2 = gameObject.GetComponent(type2);
					objectTranslator.Push(L, component2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.GetComponent!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetComponentInChildren(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				Type type = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
				Component componentInChildren = gameObject.GetComponentInChildren(type);
				objectTranslator.Push(L, componentInChildren);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetComponentInParent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				Type type = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
				Component componentInParent = gameObject.GetComponentInParent(type);
				objectTranslator.Push(L, componentInParent);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetComponents(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && objectTranslator.Assignable<Type>(L, 2))
				{
					Type type = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					Component[] components = gameObject.GetComponents(type);
					objectTranslator.Push(L, components);
					return 1;
				}
				if (num == 3 && objectTranslator.Assignable<Type>(L, 2) && objectTranslator.Assignable<List<Component>>(L, 3))
				{
					Type type2 = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					List<Component> results = (List<Component>)objectTranslator.GetObject(L, 3, typeof(List<Component>));
					gameObject.GetComponents(type2, results);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.GetComponents!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetComponentsInChildren(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && objectTranslator.Assignable<Type>(L, 2))
				{
					Type type = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					Component[] componentsInChildren = gameObject.GetComponentsInChildren(type);
					objectTranslator.Push(L, componentsInChildren);
					return 1;
				}
				if (num == 3 && objectTranslator.Assignable<Type>(L, 2) && Lua.lua_type(L, 3) == LuaTypes.LUA_TBOOLEAN)
				{
					Type type2 = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					bool includeInactive = Lua.lua_toboolean(L, 3);
					Component[] componentsInChildren2 = gameObject.GetComponentsInChildren(type2, includeInactive);
					objectTranslator.Push(L, componentsInChildren2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.GetComponentsInChildren!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetComponentsInParent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && objectTranslator.Assignable<Type>(L, 2))
				{
					Type type = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					Component[] componentsInParent = gameObject.GetComponentsInParent(type);
					objectTranslator.Push(L, componentsInParent);
					return 1;
				}
				if (num == 3 && objectTranslator.Assignable<Type>(L, 2) && Lua.lua_type(L, 3) == LuaTypes.LUA_TBOOLEAN)
				{
					Type type2 = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					bool includeInactive = Lua.lua_toboolean(L, 3);
					Component[] componentsInParent2 = gameObject.GetComponentsInParent(type2, includeInactive);
					objectTranslator.Push(L, componentsInParent2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.GetComponentsInParent!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_SetActive(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				bool active = Lua.lua_toboolean(L, 2);
				gameObject.SetActive(active);
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_CompareTag(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				string tag = Lua.lua_tostring(L, 2);
				bool value = gameObject.CompareTag(tag);
				Lua.lua_pushboolean(L, value);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_FindGameObjectWithTag_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				string tag = Lua.lua_tostring(L, 1);
				GameObject o = GameObject.FindGameObjectWithTag(tag);
				objectTranslator.Push(L, o);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_FindWithTag_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				string tag = Lua.lua_tostring(L, 1);
				GameObject o = GameObject.FindWithTag(tag);
				objectTranslator.Push(L, o);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_FindGameObjectsWithTag_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				string tag = Lua.lua_tostring(L, 1);
				GameObject[] o = GameObject.FindGameObjectsWithTag(tag);
				objectTranslator.Push(L, o);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_SendMessageUpwards(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
				{
					string methodName = Lua.lua_tostring(L, 2);
					gameObject.SendMessageUpwards(methodName);
					return 0;
				}
				if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3))
				{
					string methodName2 = Lua.lua_tostring(L, 2);
					object value = objectTranslator.GetObject(L, 3, typeof(object));
					gameObject.SendMessageUpwards(methodName2, value);
					return 0;
				}
				if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<SendMessageOptions>(L, 3))
				{
					string methodName3 = Lua.lua_tostring(L, 2);
					SendMessageOptions v;
					objectTranslator.Get(L, 3, out v);
					gameObject.SendMessageUpwards(methodName3, v);
					return 0;
				}
				if (num == 4 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<SendMessageOptions>(L, 4))
				{
					string methodName4 = Lua.lua_tostring(L, 2);
					object value2 = objectTranslator.GetObject(L, 3, typeof(object));
					SendMessageOptions v2;
					objectTranslator.Get(L, 4, out v2);
					gameObject.SendMessageUpwards(methodName4, value2, v2);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.SendMessageUpwards!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_SendMessage(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
				{
					string methodName = Lua.lua_tostring(L, 2);
					gameObject.SendMessage(methodName);
					return 0;
				}
				if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3))
				{
					string methodName2 = Lua.lua_tostring(L, 2);
					object value = objectTranslator.GetObject(L, 3, typeof(object));
					gameObject.SendMessage(methodName2, value);
					return 0;
				}
				if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<SendMessageOptions>(L, 3))
				{
					string methodName3 = Lua.lua_tostring(L, 2);
					SendMessageOptions v;
					objectTranslator.Get(L, 3, out v);
					gameObject.SendMessage(methodName3, v);
					return 0;
				}
				if (num == 4 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<SendMessageOptions>(L, 4))
				{
					string methodName4 = Lua.lua_tostring(L, 2);
					object value2 = objectTranslator.GetObject(L, 3, typeof(object));
					SendMessageOptions v2;
					objectTranslator.Get(L, 4, out v2);
					gameObject.SendMessage(methodName4, value2, v2);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.SendMessage!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_BroadcastMessage(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
				{
					string methodName = Lua.lua_tostring(L, 2);
					gameObject.BroadcastMessage(methodName);
					return 0;
				}
				if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3))
				{
					string methodName2 = Lua.lua_tostring(L, 2);
					object parameter = objectTranslator.GetObject(L, 3, typeof(object));
					gameObject.BroadcastMessage(methodName2, parameter);
					return 0;
				}
				if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<SendMessageOptions>(L, 3))
				{
					string methodName3 = Lua.lua_tostring(L, 2);
					SendMessageOptions v;
					objectTranslator.Get(L, 3, out v);
					gameObject.BroadcastMessage(methodName3, v);
					return 0;
				}
				if (num == 4 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<SendMessageOptions>(L, 4))
				{
					string methodName4 = Lua.lua_tostring(L, 2);
					object parameter2 = objectTranslator.GetObject(L, 3, typeof(object));
					SendMessageOptions v2;
					objectTranslator.Get(L, 4, out v2);
					gameObject.BroadcastMessage(methodName4, parameter2, v2);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.BroadcastMessage!");
		}

		// Unity 4.x had GameObject.AddComponent(string); it was removed in 5.x, and
		// APIUpdaterRuntimeServices.AddComponent is editor-only (obsolete as error).
		// Resolve the class name across loaded assemblies - the same lookup the old
		// API performed - and add the component by Type.
		private static Component AddComponentByTypeName(GameObject gameObject, string className)
		{
			if (string.IsNullOrEmpty(className))
			{
				throw new ArgumentException("Component class name is null or empty.");
			}
			Type type = Type.GetType(className);
			if (type == null)
			{
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				for (int i = 0; i < assemblies.Length; i++)
				{
					type = assemblies[i].GetType(className);
					if (type != null)
					{
						break;
					}
				}
			}
			if (type == null || !typeof(Component).IsAssignableFrom(type))
			{
				throw new ArgumentException("Cannot find a Component type named '" + className + "'.");
			}
			return gameObject.AddComponent(type);
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_AddComponent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
				{
					string className = Lua.lua_tostring(L, 2);
					Component o = AddComponentByTypeName(gameObject, className);
					objectTranslator.Push(L, o);
					return 1;
				}
				if (num == 2 && objectTranslator.Assignable<Type>(L, 2))
				{
					Type componentType = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					Component o2 = gameObject.AddComponent(componentType);
					objectTranslator.Push(L, o2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.GameObject.AddComponent!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Find_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				string name = Lua.lua_tostring(L, 1);
				GameObject o = GameObject.Find(name);
				objectTranslator.Push(L, o);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_isStatic(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, gameObject.isStatic);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_transform(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, gameObject.transform);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_rigidbody(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, gameObject.GetComponent<Rigidbody>());
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_rigidbody2D(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, gameObject.GetComponent<Rigidbody2D>());
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_camera(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, gameObject.GetComponent<Camera>());
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_light(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, gameObject.GetComponent<Light>());
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_animation(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, gameObject.GetComponent<Animation>());
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_constantForce(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, gameObject.GetComponent<ConstantForce>());
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_renderer(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, gameObject.GetComponent<Renderer>());
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_audio(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, gameObject.GetComponent<AudioSource>());
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_guiText(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				return Lua.luaL_error(L, "UnityEngine.GameObject.guiText was removed in Unity 5; not available in 2021.3");
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_guiTexture(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				return Lua.luaL_error(L, "UnityEngine.GameObject.guiTexture was removed in Unity 5; not available in 2021.3");
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_collider(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, gameObject.GetComponent<Collider>());
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_collider2D(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, gameObject.GetComponent<Collider2D>());
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_hingeJoint(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, gameObject.GetComponent<HingeJoint>());
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_particleEmitter(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				return Lua.luaL_error(L, "UnityEngine.GameObject.particleEmitter was removed in Unity 5.5; not available in 2021.3");
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_particleSystem(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, gameObject.GetComponent<ParticleSystem>());
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_layer(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				Lua.xlua_pushinteger(L, gameObject.layer);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_activeSelf(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, gameObject.activeSelf);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_activeInHierarchy(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, gameObject.activeInHierarchy);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_tag(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushstring(L, gameObject.tag);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_gameObject(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, gameObject.gameObject);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_isStatic(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				gameObject.isStatic = Lua.lua_toboolean(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_layer(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				gameObject.layer = Lua.xlua_tointeger(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_tag(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				GameObject gameObject = (GameObject)objectTranslator.FastGetCSObj(L, 1);
				gameObject.tag = Lua.lua_tostring(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}
	}
}
