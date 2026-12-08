using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class UnityEngineWWWWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(WWW);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 15, 1);
			Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
			Utils.RegisterFunc(L, -3, "InitWWW", _m_InitWWW);
			Utils.RegisterFunc(L, -3, "GetAudioClip", _m_GetAudioClip);
			Utils.RegisterFunc(L, -3, "GetAudioClipCompressed", _m_GetAudioClipCompressed);
			Utils.RegisterFunc(L, -3, "LoadImageIntoTexture", _m_LoadImageIntoTexture);
			Utils.RegisterFunc(L, -3, "LoadUnityWeb", _m_LoadUnityWeb);
			Utils.RegisterFunc(L, -2, "responseHeaders", _g_get_responseHeaders);
			Utils.RegisterFunc(L, -2, "text", _g_get_text);
			Utils.RegisterFunc(L, -2, "bytes", _g_get_bytes);
			Utils.RegisterFunc(L, -2, "size", _g_get_size);
			Utils.RegisterFunc(L, -2, "error", _g_get_error);
			Utils.RegisterFunc(L, -2, "texture", _g_get_texture);
			Utils.RegisterFunc(L, -2, "textureNonReadable", _g_get_textureNonReadable);
			Utils.RegisterFunc(L, -2, "audioClip", _g_get_audioClip);
			Utils.RegisterFunc(L, -2, "isDone", _g_get_isDone);
			Utils.RegisterFunc(L, -2, "progress", _g_get_progress);
			Utils.RegisterFunc(L, -2, "uploadProgress", _g_get_uploadProgress);
			Utils.RegisterFunc(L, -2, "bytesDownloaded", _g_get_bytesDownloaded);
			Utils.RegisterFunc(L, -2, "url", _g_get_url);
			Utils.RegisterFunc(L, -2, "assetBundle", _g_get_assetBundle);
			Utils.RegisterFunc(L, -2, "threadPriority", _g_get_threadPriority);
			Utils.RegisterFunc(L, -1, "threadPriority", _s_set_threadPriority);
			Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
			Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
			Utils.RegisterFunc(L, -4, "EscapeURL", _m_EscapeURL_xlua_st_);
			Utils.RegisterFunc(L, -4, "UnEscapeURL", _m_UnEscapeURL_xlua_st_);
			Utils.RegisterFunc(L, -4, "LoadFromCacheOrDownload", _m_LoadFromCacheOrDownload_xlua_st_);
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
					string url = Lua.lua_tostring(L, 2);
					WWW o = new WWW(url);
					objectTranslator.Push(L, o);
					return 1;
				}
				if (Lua.lua_gettop(L) == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<WWWForm>(L, 3))
				{
					string url2 = Lua.lua_tostring(L, 2);
					WWWForm form = (WWWForm)objectTranslator.GetObject(L, 3, typeof(WWWForm));
					WWW o2 = new WWW(url2, form);
					objectTranslator.Push(L, o2);
					return 1;
				}
				if (Lua.lua_gettop(L) == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
				{
					string url3 = Lua.lua_tostring(L, 2);
					byte[] postData = Lua.lua_tobytes(L, 3);
					WWW o3 = new WWW(url3, postData);
					objectTranslator.Push(L, o3);
					return 1;
				}
				if (Lua.lua_gettop(L) == 4 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Dictionary<string, string>>(L, 4))
				{
					string url4 = Lua.lua_tostring(L, 2);
					byte[] postData2 = Lua.lua_tobytes(L, 3);
					Dictionary<string, string> headers = (Dictionary<string, string>)objectTranslator.GetObject(L, 4, typeof(Dictionary<string, string>));
					WWW o4 = new WWW(url4, postData2, headers);
					objectTranslator.Push(L, o4);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.WWW constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Dispose(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				wWW.Dispose();
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_InitWWW(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				string url = Lua.lua_tostring(L, 2);
				byte[] postData = Lua.lua_tobytes(L, 3);
				string[] iHeaders = (string[])objectTranslator.GetObject(L, 4, typeof(string[]));
				return Lua.luaL_error(L, "UnityEngine.WWW.InitWWW is an internal API; not available in 2021.3");
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_EscapeURL_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 1 && (Lua.lua_isnil(L, 1) || Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
				{
					string s = Lua.lua_tostring(L, 1);
					string str = WWW.EscapeURL(s);
					Lua.lua_pushstring(L, str);
					return 1;
				}
				if (num == 2 && (Lua.lua_isnil(L, 1) || Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Encoding>(L, 2))
				{
					string s2 = Lua.lua_tostring(L, 1);
					Encoding e = (Encoding)objectTranslator.GetObject(L, 2, typeof(Encoding));
					string str2 = WWW.EscapeURL(s2, e);
					Lua.lua_pushstring(L, str2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.WWW.EscapeURL!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_UnEscapeURL_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 1 && (Lua.lua_isnil(L, 1) || Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
				{
					string s = Lua.lua_tostring(L, 1);
					string str = WWW.UnEscapeURL(s);
					Lua.lua_pushstring(L, str);
					return 1;
				}
				if (num == 2 && (Lua.lua_isnil(L, 1) || Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Encoding>(L, 2))
				{
					string s2 = Lua.lua_tostring(L, 1);
					Encoding e = (Encoding)objectTranslator.GetObject(L, 2, typeof(Encoding));
					string str2 = WWW.UnEscapeURL(s2, e);
					Lua.lua_pushstring(L, str2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.WWW.UnEscapeURL!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetAudioClip(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && Lua.lua_type(L, 2) == LuaTypes.LUA_TBOOLEAN)
				{
					bool threeD = Lua.lua_toboolean(L, 2);
					AudioClip audioClip = wWW.GetAudioClip(threeD);
					objectTranslator.Push(L, audioClip);
					return 1;
				}
				if (num == 3 && Lua.lua_type(L, 2) == LuaTypes.LUA_TBOOLEAN && Lua.lua_type(L, 3) == LuaTypes.LUA_TBOOLEAN)
				{
					bool threeD2 = Lua.lua_toboolean(L, 2);
					bool stream = Lua.lua_toboolean(L, 3);
					AudioClip audioClip2 = wWW.GetAudioClip(threeD2, stream);
					objectTranslator.Push(L, audioClip2);
					return 1;
				}
				if (num == 4 && Lua.lua_type(L, 2) == LuaTypes.LUA_TBOOLEAN && Lua.lua_type(L, 3) == LuaTypes.LUA_TBOOLEAN && objectTranslator.Assignable<AudioType>(L, 4))
				{
					bool threeD3 = Lua.lua_toboolean(L, 2);
					bool stream2 = Lua.lua_toboolean(L, 3);
					AudioType v;
					objectTranslator.Get(L, 4, out v);
					AudioClip audioClip3 = wWW.GetAudioClip(threeD3, stream2, v);
					objectTranslator.Push(L, audioClip3);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.WWW.GetAudioClip!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetAudioClipCompressed(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				switch (num)
				{
				case 1:
				{
					AudioClip audioClipCompressed2 = wWW.GetAudioClipCompressed();
					objectTranslator.Push(L, audioClipCompressed2);
					return 1;
				}
				case 2:
					if (Lua.lua_type(L, 2) == LuaTypes.LUA_TBOOLEAN)
					{
						bool threeD = Lua.lua_toboolean(L, 2);
						AudioClip audioClipCompressed = wWW.GetAudioClipCompressed(threeD);
						objectTranslator.Push(L, audioClipCompressed);
						return 1;
					}
					break;
				}
				if (num == 3 && Lua.lua_type(L, 2) == LuaTypes.LUA_TBOOLEAN && objectTranslator.Assignable<AudioType>(L, 3))
				{
					bool threeD2 = Lua.lua_toboolean(L, 2);
					AudioType v;
					objectTranslator.Get(L, 3, out v);
					AudioClip audioClipCompressed3 = wWW.GetAudioClipCompressed(threeD2, v);
					objectTranslator.Push(L, audioClipCompressed3);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.WWW.GetAudioClipCompressed!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_LoadImageIntoTexture(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				Texture2D tex = (Texture2D)objectTranslator.GetObject(L, 2, typeof(Texture2D));
				wWW.LoadImageIntoTexture(tex);
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_LoadUnityWeb(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				return Lua.luaL_error(L, "UnityEngine.WWW.LoadUnityWeb is an internal API; not available in 2021.3");
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_LoadFromCacheOrDownload_xlua_st_(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				int num = Lua.lua_gettop(L);
				if (num == 2 && (Lua.lua_isnil(L, 1) || Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER)
				{
					string url = Lua.lua_tostring(L, 1);
					int version = Lua.xlua_tointeger(L, 2);
					WWW o = WWW.LoadFromCacheOrDownload(url, version);
					objectTranslator.Push(L, o);
					return 1;
				}
				if (num == 3 && (Lua.lua_isnil(L, 1) || Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TNUMBER)
				{
					string url2 = Lua.lua_tostring(L, 1);
					int version2 = Lua.xlua_tointeger(L, 2);
					uint crc = Lua.xlua_touint(L, 3);
					WWW o2 = WWW.LoadFromCacheOrDownload(url2, version2, crc);
					objectTranslator.Push(L, o2);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.WWW.LoadFromCacheOrDownload!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_responseHeaders(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, wWW.responseHeaders);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_text(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushstring(L, wWW.text);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_bytes(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushstring(L, wWW.bytes);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_size(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				Lua.xlua_pushinteger(L, wWW.size);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_error(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushstring(L, wWW.error);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_texture(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, wWW.texture);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_textureNonReadable(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, wWW.textureNonReadable);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_audioClip(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, wWW.GetAudioClip());
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_isDone(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, wWW.isDone);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_progress(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushnumber(L, wWW.progress);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_uploadProgress(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushnumber(L, wWW.uploadProgress);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_bytesDownloaded(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				Lua.xlua_pushinteger(L, wWW.bytesDownloaded);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_url(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushstring(L, wWW.url);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_assetBundle(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, wWW.assetBundle);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_threadPriority(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, wWW.threadPriority);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_threadPriority(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				WWW wWW = (WWW)objectTranslator.FastGetCSObj(L, 1);
				ThreadPriority v;
				objectTranslator.Get(L, 2, out v);
				wWW.threadPriority = v;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}
	}
}
