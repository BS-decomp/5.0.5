using UnityEngine;
using XLua;

namespace XLuaTest
{
	public class RawObjectTest : MonoBehaviour
	{
		public static void PrintType(object o)
		{
			Debug.Log(string.Concat("type:", o.GetType(), ", value:", o));
		}

		private void Start()
		{
			LuaEnv luaEnv = new LuaEnv();
			luaEnv.DoString("CS.XLuaTest.RawObjectTest.PrintType(1234)");
			luaEnv.DoString("CS.XLuaTest.RawObjectTest.PrintType(CS.XLuaTest.IntObject(1234))");
			luaEnv.Dispose();
		}

		private void Update()
		{
		}
	}
}
