using System;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class UnityEngineRendererWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(Renderer);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 19, 14);
			Utils.RegisterFunc(L, -3, "SetPropertyBlock", _m_SetPropertyBlock);
			Utils.RegisterFunc(L, -3, "GetPropertyBlock", _m_GetPropertyBlock);
			Utils.RegisterFunc(L, -3, "Render", _m_Render);
			Utils.RegisterFunc(L, -2, "isPartOfStaticBatch", _g_get_isPartOfStaticBatch);
			Utils.RegisterFunc(L, -2, "worldToLocalMatrix", _g_get_worldToLocalMatrix);
			Utils.RegisterFunc(L, -2, "localToWorldMatrix", _g_get_localToWorldMatrix);
			Utils.RegisterFunc(L, -2, "enabled", _g_get_enabled);
			Utils.RegisterFunc(L, -2, "castShadows", _g_get_castShadows);
			Utils.RegisterFunc(L, -2, "receiveShadows", _g_get_receiveShadows);
			Utils.RegisterFunc(L, -2, "material", _g_get_material);
			Utils.RegisterFunc(L, -2, "sharedMaterial", _g_get_sharedMaterial);
			Utils.RegisterFunc(L, -2, "sharedMaterials", _g_get_sharedMaterials);
			Utils.RegisterFunc(L, -2, "materials", _g_get_materials);
			Utils.RegisterFunc(L, -2, "bounds", _g_get_bounds);
			Utils.RegisterFunc(L, -2, "lightmapIndex", _g_get_lightmapIndex);
			Utils.RegisterFunc(L, -2, "lightmapTilingOffset", _g_get_lightmapTilingOffset);
			Utils.RegisterFunc(L, -2, "isVisible", _g_get_isVisible);
			Utils.RegisterFunc(L, -2, "useLightProbes", _g_get_useLightProbes);
			Utils.RegisterFunc(L, -2, "lightProbeAnchor", _g_get_lightProbeAnchor);
			Utils.RegisterFunc(L, -2, "sortingLayerName", _g_get_sortingLayerName);
			Utils.RegisterFunc(L, -2, "sortingLayerID", _g_get_sortingLayerID);
			Utils.RegisterFunc(L, -2, "sortingOrder", _g_get_sortingOrder);
			Utils.RegisterFunc(L, -1, "enabled", _s_set_enabled);
			Utils.RegisterFunc(L, -1, "castShadows", _s_set_castShadows);
			Utils.RegisterFunc(L, -1, "receiveShadows", _s_set_receiveShadows);
			Utils.RegisterFunc(L, -1, "material", _s_set_material);
			Utils.RegisterFunc(L, -1, "sharedMaterial", _s_set_sharedMaterial);
			Utils.RegisterFunc(L, -1, "sharedMaterials", _s_set_sharedMaterials);
			Utils.RegisterFunc(L, -1, "materials", _s_set_materials);
			Utils.RegisterFunc(L, -1, "lightmapIndex", _s_set_lightmapIndex);
			Utils.RegisterFunc(L, -1, "lightmapTilingOffset", _s_set_lightmapTilingOffset);
			Utils.RegisterFunc(L, -1, "useLightProbes", _s_set_useLightProbes);
			Utils.RegisterFunc(L, -1, "lightProbeAnchor", _s_set_lightProbeAnchor);
			Utils.RegisterFunc(L, -1, "sortingLayerName", _s_set_sortingLayerName);
			Utils.RegisterFunc(L, -1, "sortingLayerID", _s_set_sortingLayerID);
			Utils.RegisterFunc(L, -1, "sortingOrder", _s_set_sortingOrder);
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
					Renderer o = new Renderer();
					objectTranslator.Push(L, o);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.Renderer constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_SetPropertyBlock(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				MaterialPropertyBlock propertyBlock = (MaterialPropertyBlock)objectTranslator.GetObject(L, 2, typeof(MaterialPropertyBlock));
				renderer.SetPropertyBlock(propertyBlock);
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetPropertyBlock(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				MaterialPropertyBlock dest = (MaterialPropertyBlock)objectTranslator.GetObject(L, 2, typeof(MaterialPropertyBlock));
				renderer.GetPropertyBlock(dest);
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Render(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				int material = Lua.xlua_tointeger(L, 2);
				return Lua.luaL_error(L, "UnityEngine.Renderer.Render is an internal API; not available in 2021.3");
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_isPartOfStaticBatch(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, renderer.isPartOfStaticBatch);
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
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, renderer.worldToLocalMatrix);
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
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, renderer.localToWorldMatrix);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_enabled(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, renderer.enabled);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_castShadows(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, renderer.castShadows);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_receiveShadows(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, renderer.receiveShadows);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_material(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, renderer.material);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_sharedMaterial(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, renderer.sharedMaterial);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_sharedMaterials(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, renderer.sharedMaterials);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_materials(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, renderer.materials);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_bounds(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.PushUnityEngineBounds(L, renderer.bounds);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_lightmapIndex(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				Lua.xlua_pushinteger(L, renderer.lightmapIndex);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_lightmapTilingOffset(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.PushUnityEngineVector4(L, renderer.lightmapScaleOffset);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_isVisible(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, renderer.isVisible);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_useLightProbes(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, renderer.useLightProbes);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_lightProbeAnchor(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, renderer.probeAnchor);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_sortingLayerName(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushstring(L, renderer.sortingLayerName);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_sortingLayerID(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				Lua.xlua_pushinteger(L, renderer.sortingLayerID);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_sortingOrder(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				Lua.xlua_pushinteger(L, renderer.sortingOrder);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_enabled(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				renderer.enabled = Lua.lua_toboolean(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_castShadows(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				renderer.castShadows = Lua.lua_toboolean(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_receiveShadows(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				renderer.receiveShadows = Lua.lua_toboolean(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_material(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				renderer.material = (Material)objectTranslator.GetObject(L, 2, typeof(Material));
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_sharedMaterial(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				renderer.sharedMaterial = (Material)objectTranslator.GetObject(L, 2, typeof(Material));
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_sharedMaterials(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				renderer.sharedMaterials = (Material[])objectTranslator.GetObject(L, 2, typeof(Material[]));
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_materials(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				renderer.materials = (Material[])objectTranslator.GetObject(L, 2, typeof(Material[]));
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_lightmapIndex(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				renderer.lightmapIndex = Lua.xlua_tointeger(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_lightmapTilingOffset(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				Vector4 val;
				objectTranslator.Get(L, 2, out val);
				renderer.lightmapScaleOffset = val;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_useLightProbes(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				renderer.useLightProbes = Lua.lua_toboolean(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_lightProbeAnchor(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				renderer.probeAnchor = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_sortingLayerName(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				renderer.sortingLayerName = Lua.lua_tostring(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_sortingLayerID(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				renderer.sortingLayerID = Lua.xlua_tointeger(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_sortingOrder(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Renderer renderer = (Renderer)objectTranslator.FastGetCSObj(L, 1);
				renderer.sortingOrder = Lua.xlua_tointeger(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}
	}
}
