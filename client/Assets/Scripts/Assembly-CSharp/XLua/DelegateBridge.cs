using System;
using UnityEngine;
using UnityEngine.Events;
using XLua.LuaDLL;
using XLuaTest;

namespace XLua
{
	public class DelegateBridge : DelegateBridgeBase
	{
		internal static DelegateBridge[] DelegateBridgeList;

		public static bool Gen_Flag;

		public DelegateBridge(int reference, LuaEnv luaenv)
			: base(reference, luaenv)
		{
		}

		static DelegateBridge()
		{
			DelegateBridgeList = new DelegateBridge[0];
			Gen_Flag = false;
			Gen_Flag = true;
		}

		public void __Gen_Delegate_Imp0()
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			Lua.lua_getref(rawL, luaReference);
			if (Lua.lua_pcall(rawL, 0, 0, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Lua.lua_settop(rawL, num - 1);
		}

		public void __Gen_Delegate_Imp1(bool p0)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			Lua.lua_getref(rawL, luaReference);
			Lua.lua_pushboolean(rawL, p0);
			if (Lua.lua_pcall(rawL, 1, 0, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Lua.lua_settop(rawL, num - 1);
		}

		public double __Gen_Delegate_Imp2(double p0, double p1)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			Lua.lua_getref(rawL, luaReference);
			Lua.lua_pushnumber(rawL, p0);
			Lua.lua_pushnumber(rawL, p1);
			if (Lua.lua_pcall(rawL, 2, 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			double result = Lua.lua_tonumber(rawL, num + 1);
			Lua.lua_settop(rawL, num - 1);
			return result;
		}

		public void __Gen_Delegate_Imp3(string p0)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			Lua.lua_getref(rawL, luaReference);
			Lua.lua_pushstring(rawL, p0);
			if (Lua.lua_pcall(rawL, 1, 0, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Lua.lua_settop(rawL, num - 1);
		}

		public void __Gen_Delegate_Imp4(double p0)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			Lua.lua_getref(rawL, luaReference);
			Lua.lua_pushnumber(rawL, p0);
			if (Lua.lua_pcall(rawL, 1, 0, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Lua.lua_settop(rawL, num - 1);
		}

		public InvokeLua.ICalc __Gen_Delegate_Imp5(int p0, string[] p1)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			Lua.xlua_pushinteger(rawL, p0);
			if (p1 != null)
			{
				for (int i = 0; i < p1.Length; i++)
				{
					Lua.lua_pushstring(rawL, p1[i]);
				}
			}
			if (Lua.lua_pcall(rawL, 1 + ((p1 != null) ? p1.Length : 0), 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			InvokeLua.ICalc result = (InvokeLua.ICalc)translator.GetObject(rawL, num + 1, typeof(InvokeLua.ICalc));
			Lua.lua_settop(rawL, num - 1);
			return result;
		}

		public int __Gen_Delegate_Imp6(int p0, string p1, out CSCallLua.DClass p2)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			Lua.xlua_pushinteger(rawL, p0);
			Lua.lua_pushstring(rawL, p1);
			if (Lua.lua_pcall(rawL, 2, 2, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			p2 = (CSCallLua.DClass)translator.GetObject(rawL, num + 2, typeof(CSCallLua.DClass));
			int result = Lua.xlua_tointeger(rawL, num + 1);
			Lua.lua_settop(rawL, num - 1);
			return result;
		}

		public Action __Gen_Delegate_Imp7()
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			if (Lua.lua_pcall(rawL, 0, 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Action result = translator.GetDelegate<Action>(rawL, num + 1);
			Lua.lua_settop(rawL, num - 1);
			return result;
		}

		public int __Gen_Delegate_Imp8(int p0)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			Lua.lua_getref(rawL, luaReference);
			Lua.xlua_pushinteger(rawL, p0);
			if (Lua.lua_pcall(rawL, 1, 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			int result = Lua.xlua_tointeger(rawL, num + 1);
			Lua.lua_settop(rawL, num - 1);
			return result;
		}

		public Vector3 __Gen_Delegate_Imp9(Vector3 p0)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.PushUnityEngineVector3(rawL, p0);
			if (Lua.lua_pcall(rawL, 1, 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Vector3 val;
			translator.Get(rawL, num + 1, out val);
			Lua.lua_settop(rawL, num - 1);
			return val;
		}

		public MyStruct __Gen_Delegate_Imp10(MyStruct p0)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.PushXLuaTestMyStruct(rawL, p0);
			if (Lua.lua_pcall(rawL, 1, 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			MyStruct val;
			translator.Get(rawL, num + 1, out val);
			Lua.lua_settop(rawL, num - 1);
			return val;
		}

		public MyEnum __Gen_Delegate_Imp11(MyEnum p0)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.PushXLuaTestMyEnum(rawL, p0);
			if (Lua.lua_pcall(rawL, 1, 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			MyEnum val;
			translator.Get(rawL, num + 1, out val);
			Lua.lua_settop(rawL, num - 1);
			return val;
		}

		public decimal __Gen_Delegate_Imp12(decimal p0)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.PushDecimal(rawL, p0);
			if (Lua.lua_pcall(rawL, 1, 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			decimal val;
			translator.Get(rawL, num + 1, out val);
			Lua.lua_settop(rawL, num - 1);
			return val;
		}

		public void __Gen_Delegate_Imp13(Array p0)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.Push(rawL, p0);
			if (Lua.lua_pcall(rawL, 1, 0, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Lua.lua_settop(rawL, num - 1);
		}

		public int __Gen_Delegate_Imp14(HotfixCalc p0, int p1, out double p2, ref string p3)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.Push(rawL, p0);
			Lua.xlua_pushinteger(rawL, p1);
			Lua.lua_pushstring(rawL, p3);
			if (Lua.lua_pcall(rawL, 3, 3, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			p2 = Lua.lua_tonumber(rawL, num + 2);
			p3 = Lua.lua_tostring(rawL, num + 3);
			int result = Lua.xlua_tointeger(rawL, num + 1);
			Lua.lua_settop(rawL, num - 1);
			return result;
		}

		public void __Gen_Delegate_Imp15(object p0)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.PushAny(rawL, p0);
			if (Lua.lua_pcall(rawL, 1, 0, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Lua.lua_settop(rawL, num - 1);
		}

		public int __Gen_Delegate_Imp16(object p0, int p1, int p2)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.PushAny(rawL, p0);
			Lua.xlua_pushinteger(rawL, p1);
			Lua.xlua_pushinteger(rawL, p2);
			if (Lua.lua_pcall(rawL, 3, 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			int result = Lua.xlua_tointeger(rawL, num + 1);
			Lua.lua_settop(rawL, num - 1);
			return result;
		}

		public Vector3 __Gen_Delegate_Imp17(object p0, Vector3 p1, Vector3 p2)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.PushAny(rawL, p0);
			translator.PushUnityEngineVector3(rawL, p1);
			translator.PushUnityEngineVector3(rawL, p2);
			if (Lua.lua_pcall(rawL, 3, 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Vector3 val;
			translator.Get(rawL, num + 1, out val);
			Lua.lua_settop(rawL, num - 1);
			return val;
		}

		public int __Gen_Delegate_Imp18(object p0, int p1, out double p2, ref string p3)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.PushAny(rawL, p0);
			Lua.xlua_pushinteger(rawL, p1);
			Lua.lua_pushstring(rawL, p3);
			if (Lua.lua_pcall(rawL, 3, 3, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			p2 = Lua.lua_tonumber(rawL, num + 2);
			p3 = Lua.lua_tostring(rawL, num + 3);
			int result = Lua.xlua_tointeger(rawL, num + 1);
			Lua.lua_settop(rawL, num - 1);
			return result;
		}

		public int __Gen_Delegate_Imp19(object p0, int p1, out double p2, ref string p3, object p4)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.PushAny(rawL, p0);
			Lua.xlua_pushinteger(rawL, p1);
			Lua.lua_pushstring(rawL, p3);
			translator.PushAny(rawL, p4);
			if (Lua.lua_pcall(rawL, 4, 3, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			p2 = Lua.lua_tonumber(rawL, num + 2);
			p3 = Lua.lua_tostring(rawL, num + 3);
			int result = Lua.xlua_tointeger(rawL, num + 1);
			Lua.lua_settop(rawL, num - 1);
			return result;
		}

		public GameObject __Gen_Delegate_Imp20(StructTest p0, int p1, object p2)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.Push(rawL, p0);
			Lua.xlua_pushinteger(rawL, p1);
			translator.PushAny(rawL, p2);
			if (Lua.lua_pcall(rawL, 3, 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			GameObject result = (GameObject)translator.GetObject(rawL, num + 1, typeof(GameObject));
			Lua.lua_settop(rawL, num - 1);
			return result;
		}

		public void __Gen_Delegate_Imp21(StructTest p0, object p1)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.Push(rawL, p0);
			translator.PushAny(rawL, p1);
			if (Lua.lua_pcall(rawL, 2, 0, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Lua.lua_settop(rawL, num - 1);
		}

		public void __Gen_Delegate_Imp22(LuaTable p0, object p1)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.Push(rawL, p0);
			translator.PushAny(rawL, p1);
			if (Lua.lua_pcall(rawL, 2, 0, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Lua.lua_settop(rawL, num - 1);
		}

		public int __Gen_Delegate_Imp23(LuaTable p0)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.Push(rawL, p0);
			if (Lua.lua_pcall(rawL, 1, 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			int result = Lua.xlua_tointeger(rawL, num + 1);
			Lua.lua_settop(rawL, num - 1);
			return result;
		}

		public void __Gen_Delegate_Imp24(LuaTable p0, int p1)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.Push(rawL, p0);
			Lua.xlua_pushinteger(rawL, p1);
			if (Lua.lua_pcall(rawL, 2, 0, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Lua.lua_settop(rawL, num - 1);
		}

		public int __Gen_Delegate_Imp25(LuaTable p0, object p1)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.Push(rawL, p0);
			translator.PushAny(rawL, p1);
			if (Lua.lua_pcall(rawL, 2, 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			int result = Lua.xlua_tointeger(rawL, num + 1);
			Lua.lua_settop(rawL, num - 1);
			return result;
		}

		public void __Gen_Delegate_Imp26(LuaTable p0, object p1, int p2)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.Push(rawL, p0);
			translator.PushAny(rawL, p1);
			Lua.xlua_pushinteger(rawL, p2);
			if (Lua.lua_pcall(rawL, 3, 0, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Lua.lua_settop(rawL, num - 1);
		}

		public void __Gen_Delegate_Imp27(LuaTable p0)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.Push(rawL, p0);
			if (Lua.lua_pcall(rawL, 1, 0, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Lua.lua_settop(rawL, num - 1);
		}

		public void __Gen_Delegate_Imp28(int p0, int p1)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			Lua.lua_getref(rawL, luaReference);
			Lua.xlua_pushinteger(rawL, p0);
			Lua.xlua_pushinteger(rawL, p1);
			if (Lua.lua_pcall(rawL, 2, 0, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Lua.lua_settop(rawL, num - 1);
		}

		public void __Gen_Delegate_Imp29(object p0, int p1, int p2)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.PushAny(rawL, p0);
			Lua.xlua_pushinteger(rawL, p1);
			Lua.xlua_pushinteger(rawL, p2);
			if (Lua.lua_pcall(rawL, 3, 0, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			Lua.lua_settop(rawL, num - 1);
		}

		public LuaTable __Gen_Delegate_Imp30(object p0)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.PushAny(rawL, p0);
			if (Lua.lua_pcall(rawL, 1, 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			LuaTable result = (LuaTable)translator.GetObject(rawL, num + 1, typeof(LuaTable));
			Lua.lua_settop(rawL, num - 1);
			return result;
		}

		public LuaTable __Gen_Delegate_Imp31(object p0, int p1, int p2)
		{
			IntPtr rawL = luaEnv.rawL;
			int num = Lua.load_error_func(rawL, errorFuncRef);
			ObjectTranslator translator = luaEnv.translator;
			Lua.lua_getref(rawL, luaReference);
			translator.PushAny(rawL, p0);
			Lua.xlua_pushinteger(rawL, p1);
			Lua.xlua_pushinteger(rawL, p2);
			if (Lua.lua_pcall(rawL, 3, 1, num) != 0)
			{
				luaEnv.ThrowExceptionFromError(num - 1);
			}
			LuaTable result = (LuaTable)translator.GetObject(rawL, num + 1, typeof(LuaTable));
			Lua.lua_settop(rawL, num - 1);
			return result;
		}

		public override Delegate GetDelegateByType(Type type)
		{
			if (type == typeof(Action))
			{
				return new Action(__Gen_Delegate_Imp0);
			}
			if (type == typeof(UnityAction))
			{
				return new UnityAction(__Gen_Delegate_Imp0);
			}
			if (type == typeof(Action<bool>))
			{
				return new Action<bool>(__Gen_Delegate_Imp1);
			}
			if (type == typeof(Func<double, double, double>))
			{
				return new Func<double, double, double>(__Gen_Delegate_Imp2);
			}
			if (type == typeof(Action<string>))
			{
				return new Action<string>(__Gen_Delegate_Imp3);
			}
			if (type == typeof(Action<double>))
			{
				return new Action<double>(__Gen_Delegate_Imp4);
			}
			if (type == typeof(InvokeLua.CalcNew))
			{
				return new InvokeLua.CalcNew(__Gen_Delegate_Imp5);
			}
			if (type == typeof(CSCallLua.FDelegate))
			{
				return new CSCallLua.FDelegate(__Gen_Delegate_Imp6);
			}
			if (type == typeof(CSCallLua.GetE))
			{
				return new CSCallLua.GetE(__Gen_Delegate_Imp7);
			}
			if (type == typeof(IntParam))
			{
				return new IntParam(__Gen_Delegate_Imp8);
			}
			if (type == typeof(Vector3Param))
			{
				return new Vector3Param(__Gen_Delegate_Imp9);
			}
			if (type == typeof(CustomValueTypeParam))
			{
				return new CustomValueTypeParam(__Gen_Delegate_Imp10);
			}
			if (type == typeof(EnumParam))
			{
				return new EnumParam(__Gen_Delegate_Imp11);
			}
			if (type == typeof(DecimalParam))
			{
				return new DecimalParam(__Gen_Delegate_Imp12);
			}
			if (type == typeof(ArrayAccess))
			{
				return new ArrayAccess(__Gen_Delegate_Imp13);
			}
			if (type == typeof(TestOutDelegate))
			{
				return new TestOutDelegate(__Gen_Delegate_Imp14);
			}
			return null;
		}
	}
}
