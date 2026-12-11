using System;
using System.Collections;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class UnityEngineTransformWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(Transform);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 21, 17, 12);
			Utils.RegisterFunc(L, -3, "SetParent", _m_SetParent);
			Utils.RegisterFunc(L, -3, "Translate", _m_Translate);
			Utils.RegisterFunc(L, -3, "Rotate", _m_Rotate);
			Utils.RegisterFunc(L, -3, "RotateAround", _m_RotateAround);
			Utils.RegisterFunc(L, -3, "LookAt", _m_LookAt);
			Utils.RegisterFunc(L, -3, "TransformDirection", _m_TransformDirection);
			Utils.RegisterFunc(L, -3, "InverseTransformDirection", _m_InverseTransformDirection);
			Utils.RegisterFunc(L, -3, "TransformVector", _m_TransformVector);
			Utils.RegisterFunc(L, -3, "InverseTransformVector", _m_InverseTransformVector);
			Utils.RegisterFunc(L, -3, "TransformPoint", _m_TransformPoint);
			Utils.RegisterFunc(L, -3, "InverseTransformPoint", _m_InverseTransformPoint);
			Utils.RegisterFunc(L, -3, "DetachChildren", _m_DetachChildren);
			Utils.RegisterFunc(L, -3, "SetAsFirstSibling", _m_SetAsFirstSibling);
			Utils.RegisterFunc(L, -3, "SetAsLastSibling", _m_SetAsLastSibling);
			Utils.RegisterFunc(L, -3, "SetSiblingIndex", _m_SetSiblingIndex);
			Utils.RegisterFunc(L, -3, "GetSiblingIndex", _m_GetSiblingIndex);
			Utils.RegisterFunc(L, -3, "Find", _m_Find);
			Utils.RegisterFunc(L, -3, "IsChildOf", _m_IsChildOf);
			Utils.RegisterFunc(L, -3, "FindChild", _m_FindChild);
			Utils.RegisterFunc(L, -3, "GetEnumerator", _m_GetEnumerator);
			Utils.RegisterFunc(L, -3, "GetChild", _m_GetChild);
			Utils.RegisterFunc(L, -2, "position", _g_get_position);
			Utils.RegisterFunc(L, -2, "localPosition", _g_get_localPosition);
			Utils.RegisterFunc(L, -2, "eulerAngles", _g_get_eulerAngles);
			Utils.RegisterFunc(L, -2, "localEulerAngles", _g_get_localEulerAngles);
			Utils.RegisterFunc(L, -2, "right", _g_get_right);
			Utils.RegisterFunc(L, -2, "up", _g_get_up);
			Utils.RegisterFunc(L, -2, "forward", _g_get_forward);
			Utils.RegisterFunc(L, -2, "rotation", _g_get_rotation);
			Utils.RegisterFunc(L, -2, "localRotation", _g_get_localRotation);
			Utils.RegisterFunc(L, -2, "localScale", _g_get_localScale);
			Utils.RegisterFunc(L, -2, "parent", _g_get_parent);
			Utils.RegisterFunc(L, -2, "worldToLocalMatrix", _g_get_worldToLocalMatrix);
			Utils.RegisterFunc(L, -2, "localToWorldMatrix", _g_get_localToWorldMatrix);
			Utils.RegisterFunc(L, -2, "root", _g_get_root);
			Utils.RegisterFunc(L, -2, "childCount", _g_get_childCount);
			Utils.RegisterFunc(L, -2, "lossyScale", _g_get_lossyScale);
			Utils.RegisterFunc(L, -2, "hasChanged", _g_get_hasChanged);
			Utils.RegisterFunc(L, -1, "position", _s_set_position);
			Utils.RegisterFunc(L, -1, "localPosition", _s_set_localPosition);
			Utils.RegisterFunc(L, -1, "eulerAngles", _s_set_eulerAngles);
			Utils.RegisterFunc(L, -1, "localEulerAngles", _s_set_localEulerAngles);
			Utils.RegisterFunc(L, -1, "right", _s_set_right);
			Utils.RegisterFunc(L, -1, "up", _s_set_up);
			Utils.RegisterFunc(L, -1, "forward", _s_set_forward);
			Utils.RegisterFunc(L, -1, "rotation", _s_set_rotation);
			Utils.RegisterFunc(L, -1, "localRotation", _s_set_localRotation);
			Utils.RegisterFunc(L, -1, "localScale", _s_set_localScale);
			Utils.RegisterFunc(L, -1, "parent", _s_set_parent);
			Utils.RegisterFunc(L, -1, "hasChanged", _s_set_hasChanged);
			Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
			Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
			Utils.EndClassRegister(typeFromHandle, L, translator);
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int __CreateInstance(IntPtr L)
		{
			return Lua.luaL_error(L, "UnityEngine.Transform does not have a constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_SetParent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && objectTranslator.Assignable<Transform>(L, 2))
				{
					Transform parent = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
					transform.SetParent(parent);
					return 0;
				}
				if (num == 3 && objectTranslator.Assignable<Transform>(L, 2) && Lua.lua_type(L, 3) == LuaTypes.LUA_TBOOLEAN)
				{
					Transform parent2 = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
					bool worldPositionStays = Lua.lua_toboolean(L, 3);
					transform.SetParent(parent2, worldPositionStays);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.SetParent!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Translate(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 4 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER)
				{
					float x = (float)Lua.lua_tonumber(L, 2);
					float y = (float)Lua.lua_tonumber(L, 3);
					float z = (float)Lua.lua_tonumber(L, 4);
					transform.Translate(x, y, z);
					return 0;
				}
				if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
				{
					Vector3 val;
					objectTranslator.Get(L, 2, out val);
					transform.Translate(val);
					return 0;
				}
				if (num == 5 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER && objectTranslator.Assignable<Space>(L, 5))
				{
					float x2 = (float)Lua.lua_tonumber(L, 2);
					float y2 = (float)Lua.lua_tonumber(L, 3);
					float z2 = (float)Lua.lua_tonumber(L, 4);
					Space v;
					objectTranslator.Get(L, 5, out v);
					transform.Translate(x2, y2, z2, v);
					return 0;
				}
				if (num == 5 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER && objectTranslator.Assignable<Transform>(L, 5))
				{
					float x3 = (float)Lua.lua_tonumber(L, 2);
					float y3 = (float)Lua.lua_tonumber(L, 3);
					float z3 = (float)Lua.lua_tonumber(L, 4);
					Transform relativeTo = (Transform)objectTranslator.GetObject(L, 5, typeof(Transform));
					transform.Translate(x3, y3, z3, relativeTo);
					return 0;
				}
				if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Space>(L, 3))
				{
					Vector3 val2;
					objectTranslator.Get(L, 2, out val2);
					Space v2;
					objectTranslator.Get(L, 3, out v2);
					transform.Translate(val2, v2);
					return 0;
				}
				if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Transform>(L, 3))
				{
					Vector3 val3;
					objectTranslator.Get(L, 2, out val3);
					Transform relativeTo2 = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
					transform.Translate(val3, relativeTo2);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.Translate!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Rotate(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 4 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER)
				{
					float xAngle = (float)Lua.lua_tonumber(L, 2);
					float yAngle = (float)Lua.lua_tonumber(L, 3);
					float zAngle = (float)Lua.lua_tonumber(L, 4);
					transform.Rotate(xAngle, yAngle, zAngle);
					return 0;
				}
				if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
				{
					Vector3 val;
					objectTranslator.Get(L, 2, out val);
					transform.Rotate(val);
					return 0;
				}
				if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER)
				{
					Vector3 val2;
					objectTranslator.Get(L, 2, out val2);
					float angle = (float)Lua.lua_tonumber(L, 3);
					transform.Rotate(val2, angle);
					return 0;
				}
				if (num == 5 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER && objectTranslator.Assignable<Space>(L, 5))
				{
					float xAngle2 = (float)Lua.lua_tonumber(L, 2);
					float yAngle2 = (float)Lua.lua_tonumber(L, 3);
					float zAngle2 = (float)Lua.lua_tonumber(L, 4);
					Space v;
					objectTranslator.Get(L, 5, out v);
					transform.Rotate(xAngle2, yAngle2, zAngle2, v);
					return 0;
				}
				if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Space>(L, 3))
				{
					Vector3 val3;
					objectTranslator.Get(L, 2, out val3);
					Space v2;
					objectTranslator.Get(L, 3, out v2);
					transform.Rotate(val3, v2);
					return 0;
				}
				if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER && objectTranslator.Assignable<Space>(L, 4))
				{
					Vector3 val4;
					objectTranslator.Get(L, 2, out val4);
					float angle2 = (float)Lua.lua_tonumber(L, 3);
					Space v3;
					objectTranslator.Get(L, 4, out v3);
					transform.Rotate(val4, angle2, v3);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.Rotate!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_RotateAround(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				Vector3 val;
				objectTranslator.Get(L, 2, out val);
				Vector3 val2;
				objectTranslator.Get(L, 3, out val2);
				float angle = (float)Lua.lua_tonumber(L, 4);
				transform.RotateAround(val, val2, angle);
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_LookAt(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && objectTranslator.Assignable<Transform>(L, 2))
				{
					Transform target = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
					transform.LookAt(target);
					return 0;
				}
				if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
				{
					Vector3 val;
					objectTranslator.Get(L, 2, out val);
					transform.LookAt(val);
					return 0;
				}
				if (num == 3 && objectTranslator.Assignable<Transform>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3))
				{
					Transform target2 = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
					Vector3 val2;
					objectTranslator.Get(L, 3, out val2);
					transform.LookAt(target2, val2);
					return 0;
				}
				if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3))
				{
					Vector3 val3;
					objectTranslator.Get(L, 2, out val3);
					Vector3 val4;
					objectTranslator.Get(L, 3, out val4);
					transform.LookAt(val3, val4);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.LookAt!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_TransformDirection(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 4 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER)
				{
					float x = (float)Lua.lua_tonumber(L, 2);
					float y = (float)Lua.lua_tonumber(L, 3);
					float z = (float)Lua.lua_tonumber(L, 4);
					Vector3 val = transform.TransformDirection(x, y, z);
					objectTranslator.PushUnityEngineVector3(L, val);
					return 1;
				}
				if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
				{
					Vector3 val2;
					objectTranslator.Get(L, 2, out val2);
					Vector3 val3 = transform.TransformDirection(val2);
					objectTranslator.PushUnityEngineVector3(L, val3);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.TransformDirection!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_InverseTransformDirection(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 4 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER)
				{
					float x = (float)Lua.lua_tonumber(L, 2);
					float y = (float)Lua.lua_tonumber(L, 3);
					float z = (float)Lua.lua_tonumber(L, 4);
					Vector3 val = transform.InverseTransformDirection(x, y, z);
					objectTranslator.PushUnityEngineVector3(L, val);
					return 1;
				}
				if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
				{
					Vector3 val2;
					objectTranslator.Get(L, 2, out val2);
					Vector3 val3 = transform.InverseTransformDirection(val2);
					objectTranslator.PushUnityEngineVector3(L, val3);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.InverseTransformDirection!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_TransformVector(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 4 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER)
				{
					float x = (float)Lua.lua_tonumber(L, 2);
					float y = (float)Lua.lua_tonumber(L, 3);
					float z = (float)Lua.lua_tonumber(L, 4);
					Vector3 val = transform.TransformVector(x, y, z);
					objectTranslator.PushUnityEngineVector3(L, val);
					return 1;
				}
				if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
				{
					Vector3 val2;
					objectTranslator.Get(L, 2, out val2);
					Vector3 val3 = transform.TransformVector(val2);
					objectTranslator.PushUnityEngineVector3(L, val3);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.TransformVector!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_InverseTransformVector(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 4 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER)
				{
					float x = (float)Lua.lua_tonumber(L, 2);
					float y = (float)Lua.lua_tonumber(L, 3);
					float z = (float)Lua.lua_tonumber(L, 4);
					Vector3 val = transform.InverseTransformVector(x, y, z);
					objectTranslator.PushUnityEngineVector3(L, val);
					return 1;
				}
				if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
				{
					Vector3 val2;
					objectTranslator.Get(L, 2, out val2);
					Vector3 val3 = transform.InverseTransformVector(val2);
					objectTranslator.PushUnityEngineVector3(L, val3);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.InverseTransformVector!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_TransformPoint(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 4 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER)
				{
					float x = (float)Lua.lua_tonumber(L, 2);
					float y = (float)Lua.lua_tonumber(L, 3);
					float z = (float)Lua.lua_tonumber(L, 4);
					Vector3 val = transform.TransformPoint(x, y, z);
					objectTranslator.PushUnityEngineVector3(L, val);
					return 1;
				}
				if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
				{
					Vector3 val2;
					objectTranslator.Get(L, 2, out val2);
					Vector3 val3 = transform.TransformPoint(val2);
					objectTranslator.PushUnityEngineVector3(L, val3);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.TransformPoint!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_InverseTransformPoint(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 4 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER)
				{
					float x = (float)Lua.lua_tonumber(L, 2);
					float y = (float)Lua.lua_tonumber(L, 3);
					float z = (float)Lua.lua_tonumber(L, 4);
					Vector3 val = transform.InverseTransformPoint(x, y, z);
					objectTranslator.PushUnityEngineVector3(L, val);
					return 1;
				}
				if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
				{
					Vector3 val2;
					objectTranslator.Get(L, 2, out val2);
					Vector3 val3 = transform.InverseTransformPoint(val2);
					objectTranslator.PushUnityEngineVector3(L, val3);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.InverseTransformPoint!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_DetachChildren(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				transform.DetachChildren();
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_SetAsFirstSibling(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				transform.SetAsFirstSibling();
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_SetAsLastSibling(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				transform.SetAsLastSibling();
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_SetSiblingIndex(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				int siblingIndex = Lua.xlua_tointeger(L, 2);
				transform.SetSiblingIndex(siblingIndex);
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetSiblingIndex(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				int siblingIndex = transform.GetSiblingIndex();
				Lua.xlua_pushinteger(L, siblingIndex);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Find(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				string name = Lua.lua_tostring(L, 2);
				Transform o = transform.Find(name);
				objectTranslator.Push(L, o);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_IsChildOf(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				Transform parent = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
				bool value = transform.IsChildOf(parent);
				Lua.lua_pushboolean(L, value);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_FindChild(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				string name = Lua.lua_tostring(L, 2);
				Transform o = transform.Find(name);
				objectTranslator.Push(L, o);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetEnumerator(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				IEnumerator enumerator = transform.GetEnumerator();
				objectTranslator.PushAny(L, enumerator);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetChild(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				int index = Lua.xlua_tointeger(L, 2);
				Transform child = transform.GetChild(index);
				objectTranslator.Push(L, child);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_position(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.PushUnityEngineVector3(L, transform.position);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_localPosition(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.PushUnityEngineVector3(L, transform.localPosition);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_eulerAngles(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.PushUnityEngineVector3(L, transform.eulerAngles);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_localEulerAngles(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.PushUnityEngineVector3(L, transform.localEulerAngles);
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
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.PushUnityEngineVector3(L, transform.right);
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
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.PushUnityEngineVector3(L, transform.up);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_forward(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.PushUnityEngineVector3(L, transform.forward);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_rotation(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.PushUnityEngineQuaternion(L, transform.rotation);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_localRotation(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.PushUnityEngineQuaternion(L, transform.localRotation);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_localScale(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.PushUnityEngineVector3(L, transform.localScale);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_parent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, transform.parent);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_worldToLocalMatrix(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, transform.worldToLocalMatrix);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_localToWorldMatrix(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, transform.localToWorldMatrix);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_root(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, transform.root);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_childCount(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				Lua.xlua_pushinteger(L, transform.childCount);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_lossyScale(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.PushUnityEngineVector3(L, transform.lossyScale);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_hasChanged(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, transform.hasChanged);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_position(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				Vector3 val;
				objectTranslator.Get(L, 2, out val);
				transform.position = val;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_localPosition(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				Vector3 val;
				objectTranslator.Get(L, 2, out val);
				transform.localPosition = val;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_eulerAngles(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				Vector3 val;
				objectTranslator.Get(L, 2, out val);
				transform.eulerAngles = val;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_localEulerAngles(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				Vector3 val;
				objectTranslator.Get(L, 2, out val);
				transform.localEulerAngles = val;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_right(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				Vector3 val;
				objectTranslator.Get(L, 2, out val);
				transform.right = val;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_up(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				Vector3 val;
				objectTranslator.Get(L, 2, out val);
				transform.up = val;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_forward(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				Vector3 val;
				objectTranslator.Get(L, 2, out val);
				transform.forward = val;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_rotation(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				Quaternion val;
				objectTranslator.Get(L, 2, out val);
				transform.rotation = val;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_localRotation(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				Quaternion val;
				objectTranslator.Get(L, 2, out val);
				transform.localRotation = val;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_localScale(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				Vector3 val;
				objectTranslator.Get(L, 2, out val);
				transform.localScale = val;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_parent(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				transform.parent = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_hasChanged(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Transform transform = (Transform)objectTranslator.FastGetCSObj(L, 1);
				transform.hasChanged = Lua.lua_toboolean(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}
	}
}
