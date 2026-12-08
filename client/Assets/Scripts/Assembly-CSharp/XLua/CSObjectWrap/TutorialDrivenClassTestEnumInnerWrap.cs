using System;
using Tutorial;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class TutorialDrivenClassTestEnumInnerWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Utils.BeginObjectRegister(typeof(DrivenClass.TestEnumInner), L, translator, 0, 0, 0, 0);
			Utils.EndObjectRegister(typeof(DrivenClass.TestEnumInner), L, translator, null, null, null, null, null);
			Utils.BeginClassRegister(typeof(DrivenClass.TestEnumInner), L, null, 3, 0, 0);
			Utils.RegisterObject(L, translator, -4, "E3", DrivenClass.TestEnumInner.E3);
			Utils.RegisterObject(L, translator, -4, "E4", DrivenClass.TestEnumInner.E4);
			Utils.RegisterFunc(L, -4, "__CastFrom", __CastFrom);
			Utils.EndClassRegister(typeof(DrivenClass.TestEnumInner), L, translator);
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int __CastFrom(IntPtr L)
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaTypes luaTypes = Lua.lua_type(L, 1);
			switch (luaTypes)
			{
			case LuaTypes.LUA_TNUMBER:
				objectTranslator.PushTutorialDrivenClassTestEnumInner(L, (DrivenClass.TestEnumInner)Lua.xlua_tointeger(L, 1));
				break;
			case LuaTypes.LUA_TSTRING:
				if (Lua.xlua_is_eq_str(L, 1, "E3"))
				{
					objectTranslator.PushTutorialDrivenClassTestEnumInner(L, DrivenClass.TestEnumInner.E3);
					break;
				}
				if (Lua.xlua_is_eq_str(L, 1, "E4"))
				{
					objectTranslator.PushTutorialDrivenClassTestEnumInner(L, DrivenClass.TestEnumInner.E4);
					break;
				}
				return Lua.luaL_error(L, "invalid string for Tutorial.DrivenClass.TestEnumInner!");
			default:
				return Lua.luaL_error(L, "invalid lua type for Tutorial.DrivenClass.TestEnumInner! Expect number or string, got + " + luaTypes);
			}
			return 1;
		}
	}
}
