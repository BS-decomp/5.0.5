using System;
using System.Collections.Generic;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class UnityEngineComponentWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(Component);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 18, 1);
			Utils.RegisterFunc(L, -3, "GetComponent", _m_GetComponent);
			Utils.RegisterFunc(L, -3, "GetComponentInChildren", _m_GetComponentInChildren);
			Utils.RegisterFunc(L, -3, "GetComponentsInChildren", _m_GetComponentsInChildren);
			Utils.RegisterFunc(L, -3, "GetComponentInParent", _m_GetComponentInParent);
			Utils.RegisterFunc(L, -3, "GetComponentsInParent", _m_GetComponentsInParent);
			Utils.RegisterFunc(L, -3, "GetComponents", _m_GetComponents);
			Utils.RegisterFunc(L, -3, "CompareTag", _m_CompareTag);
			Utils.RegisterFunc(L, -3, "SendMessageUpwards", _m_SendMessageUpwards);
			Utils.RegisterFunc(L, -3, "SendMessage", _m_SendMessage);
			Utils.RegisterFunc(L, -3, "BroadcastMessage", _m_BroadcastMessage);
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
			Utils.RegisterFunc(L, -2, "gameObject", _g_get_gameObject);
			Utils.RegisterFunc(L, -2, "tag", _g_get_tag);
			Utils.RegisterFunc(L, -1, "tag", _s_set_tag);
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
					Component o = new Component();
					objectTranslator.Push(L, o);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Component constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetComponent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && objectTranslator.Assignable<Type>(L, 2))
				{
					Type type = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					Component component2 = component.GetComponent(type);
					objectTranslator.Push(L, component2);
					return 1;
				}
				if (num == 2 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
				{
					string type2 = Lua.lua_tostring(L, 2);
					Component component3 = component.GetComponent(type2);
					objectTranslator.Push(L, component3);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.GetComponent!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetComponentInChildren(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				Type t = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
				Component componentInChildren = component.GetComponentInChildren(t);
				objectTranslator.Push(L, componentInChildren);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetComponentsInChildren(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && objectTranslator.Assignable<Type>(L, 2))
				{
					Type t = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					Component[] componentsInChildren = component.GetComponentsInChildren(t);
					objectTranslator.Push(L, componentsInChildren);
					return 1;
				}
				if (num == 3 && objectTranslator.Assignable<Type>(L, 2) && Lua.lua_type(L, 3) == LuaTypes.LUA_TBOOLEAN)
				{
					Type t2 = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					bool includeInactive = Lua.lua_toboolean(L, 3);
					Component[] componentsInChildren2 = component.GetComponentsInChildren(t2, includeInactive);
					objectTranslator.Push(L, componentsInChildren2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.GetComponentsInChildren!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetComponentInParent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				Type t = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
				Component componentInParent = component.GetComponentInParent(t);
				objectTranslator.Push(L, componentInParent);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetComponentsInParent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && objectTranslator.Assignable<Type>(L, 2))
				{
					Type t = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					Component[] componentsInParent = component.GetComponentsInParent(t);
					objectTranslator.Push(L, componentsInParent);
					return 1;
				}
				if (num == 3 && objectTranslator.Assignable<Type>(L, 2) && Lua.lua_type(L, 3) == LuaTypes.LUA_TBOOLEAN)
				{
					Type t2 = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					bool includeInactive = Lua.lua_toboolean(L, 3);
					Component[] componentsInParent2 = component.GetComponentsInParent(t2, includeInactive);
					objectTranslator.Push(L, componentsInParent2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.GetComponentsInParent!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetComponents(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && objectTranslator.Assignable<Type>(L, 2))
				{
					Type type = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					Component[] components = component.GetComponents(type);
					objectTranslator.Push(L, components);
					return 1;
				}
				if (num == 3 && objectTranslator.Assignable<Type>(L, 2) && objectTranslator.Assignable<List<Component>>(L, 3))
				{
					Type type2 = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
					List<Component> results = (List<Component>)objectTranslator.GetObject(L, 3, typeof(List<Component>));
					component.GetComponents(type2, results);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.GetComponents!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_CompareTag(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				string tag = Lua.lua_tostring(L, 2);
				bool value = component.CompareTag(tag);
				Lua.lua_pushboolean(L, value);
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
				{
					string methodName = Lua.lua_tostring(L, 2);
					component.SendMessageUpwards(methodName);
					return 0;
				}
				if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3))
				{
					string methodName2 = Lua.lua_tostring(L, 2);
					object value = objectTranslator.GetObject(L, 3, typeof(object));
					component.SendMessageUpwards(methodName2, value);
					return 0;
				}
				if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<SendMessageOptions>(L, 3))
				{
					string methodName3 = Lua.lua_tostring(L, 2);
					SendMessageOptions v;
					objectTranslator.Get(L, 3, out v);
					component.SendMessageUpwards(methodName3, v);
					return 0;
				}
				if (num == 4 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<SendMessageOptions>(L, 4))
				{
					string methodName4 = Lua.lua_tostring(L, 2);
					object value2 = objectTranslator.GetObject(L, 3, typeof(object));
					SendMessageOptions v2;
					objectTranslator.Get(L, 4, out v2);
					component.SendMessageUpwards(methodName4, value2, v2);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.SendMessageUpwards!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_SendMessage(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
				{
					string methodName = Lua.lua_tostring(L, 2);
					component.SendMessage(methodName);
					return 0;
				}
				if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3))
				{
					string methodName2 = Lua.lua_tostring(L, 2);
					object value = objectTranslator.GetObject(L, 3, typeof(object));
					component.SendMessage(methodName2, value);
					return 0;
				}
				if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<SendMessageOptions>(L, 3))
				{
					string methodName3 = Lua.lua_tostring(L, 2);
					SendMessageOptions v;
					objectTranslator.Get(L, 3, out v);
					component.SendMessage(methodName3, v);
					return 0;
				}
				if (num == 4 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<SendMessageOptions>(L, 4))
				{
					string methodName4 = Lua.lua_tostring(L, 2);
					object value2 = objectTranslator.GetObject(L, 3, typeof(object));
					SendMessageOptions v2;
					objectTranslator.Get(L, 4, out v2);
					component.SendMessage(methodName4, value2, v2);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.SendMessage!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_BroadcastMessage(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
				{
					string methodName = Lua.lua_tostring(L, 2);
					component.BroadcastMessage(methodName);
					return 0;
				}
				if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3))
				{
					string methodName2 = Lua.lua_tostring(L, 2);
					object parameter = objectTranslator.GetObject(L, 3, typeof(object));
					component.BroadcastMessage(methodName2, parameter);
					return 0;
				}
				if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<SendMessageOptions>(L, 3))
				{
					string methodName3 = Lua.lua_tostring(L, 2);
					SendMessageOptions v;
					objectTranslator.Get(L, 3, out v);
					component.BroadcastMessage(methodName3, v);
					return 0;
				}
				if (num == 4 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<SendMessageOptions>(L, 4))
				{
					string methodName4 = Lua.lua_tostring(L, 2);
					object parameter2 = objectTranslator.GetObject(L, 3, typeof(object));
					SendMessageOptions v2;
					objectTranslator.Get(L, 4, out v2);
					component.BroadcastMessage(methodName4, parameter2, v2);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Component.BroadcastMessage!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_transform(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, component.transform);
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, component.GetComponent<Rigidbody>());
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, component.GetComponent<Rigidbody2D>());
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, component.GetComponent<Camera>());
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, component.GetComponent<Light>());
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, component.GetComponent<Animation>());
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, component.GetComponent<ConstantForce>());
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, component.GetComponent<Renderer>());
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, component.GetComponent<AudioSource>());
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				return Lua.luaL_error(L, "UnityEngine.Component.guiText was removed in Unity 5; not available in 2021.3");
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				return Lua.luaL_error(L, "UnityEngine.Component.guiTexture was removed in Unity 5; not available in 2021.3");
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, component.GetComponent<Collider>());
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, component.GetComponent<Collider2D>());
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, component.GetComponent<HingeJoint>());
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				return Lua.luaL_error(L, "UnityEngine.Component.particleEmitter was removed in Unity 5.5; not available in 2021.3");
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, component.GetComponent<ParticleSystem>());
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, component.gameObject);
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
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushstring(L, component.tag);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_tag(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Component component = (Component)objectTranslator.FastGetCSObj(L, 1);
				component.tag = Lua.lua_tostring(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}
	}
}
