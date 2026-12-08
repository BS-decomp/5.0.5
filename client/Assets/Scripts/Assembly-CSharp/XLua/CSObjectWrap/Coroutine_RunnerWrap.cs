using System;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class Coroutine_RunnerWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(Coroutine_Runner);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 0, 0);
			Utils.RegisterFunc(L, -3, "YieldAndCallback", _m_YieldAndCallback);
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
					Coroutine_Runner o = new Coroutine_Runner();
					objectTranslator.Push(L, o);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to Coroutine_Runner constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_YieldAndCallback(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				Coroutine_Runner coroutine_Runner = (Coroutine_Runner)objectTranslator.FastGetCSObj(L, 1);
				object to_yield = objectTranslator.GetObject(L, 2, typeof(object));
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				coroutine_Runner.YieldAndCallback(to_yield, callback);
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}
	}
}
