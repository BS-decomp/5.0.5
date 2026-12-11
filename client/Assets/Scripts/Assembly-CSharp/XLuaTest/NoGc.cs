using System;
using UnityEngine;
using XLua;

namespace XLuaTest
{
	[LuaCallCSharp(GenFlag.No)]
	public class NoGc : MonoBehaviour
	{
		private LuaEnv luaenv = new LuaEnv();

		private IntParam f1;

		private Vector3Param f2;

		private CustomValueTypeParam f3;

		private EnumParam f4;

		private DecimalParam f5;

		private ArrayAccess farr;

		private Action flua;

		private IExchanger ie;

		[NonSerialized]
		public double[] a1 = new double[2] { 1.0, 2.0 };

		[NonSerialized]
		public Vector3[] a2 = new Vector3[2]
		{
			new Vector3(1f, 2f, 3f),
			new Vector3(4f, 5f, 6f)
		};

		[NonSerialized]
		public MyStruct[] a3 = new MyStruct[2]
		{
			new MyStruct(1, 2),
			new MyStruct(3, 4)
		};

		[NonSerialized]
		public MyEnum[] a4 = new MyEnum[2]
		{
			MyEnum.E1,
			MyEnum.E2
		};

		[NonSerialized]
		public decimal[] a5 = new decimal[2] { 1.00001m, 2.00002m };

		public float FloatParamMethod(float p)
		{
			return p;
		}

		public Vector3 Vector3ParamMethod(Vector3 p)
		{
			return p;
		}

		public MyStruct StructParamMethod(MyStruct p)
		{
			return p;
		}

		public MyEnum EnumParamMethod(MyEnum p)
		{
			return p;
		}

		public decimal DecimalParamMethod(decimal p)
		{
			return p;
		}

		private void Start()
		{
			luaenv.DoString("\n                function id(...)\n                    return ...\n                end\n\n                function add(a, b) return a + b end\n            \n                function array_exchange(arr)\n                    arr[0], arr[1] = arr[1], arr[0]\n                end\n\n                local v3 = CS.UnityEngine.Vector3(7, 8, 9)\n                local vt = CS.XLuaTest.MyStruct(5, 6)\n\n                function lua_access_csharp()\n                    monoBehaviour:FloatParamMethod(123) --primitive\n                    monoBehaviour:Vector3ParamMethod(v3) --vector3\n                    local rnd = math.random(1, 100)\n                    local r = monoBehaviour:Vector3ParamMethod({x = 1, y = 2, z = rnd}) --vector3\n                    assert(r.x == 1 and r.y == 2 and r.z == rnd)\n                    monoBehaviour:StructParamMethod(vt) --custom struct\n                    r = monoBehaviour:StructParamMethod({a = 1, b = rnd, e = {c = rnd}})\n                    assert(r.b == rnd and r.e.c == rnd)\n                    monoBehaviour:EnumParamMethod(CS.XLuaTest.MyEnum.E2) --enum\n                    monoBehaviour:DecimalParamMethod(monoBehaviour.a5[0])\n                    monoBehaviour.a1[0], monoBehaviour.a1[1] = monoBehaviour.a1[1], monoBehaviour.a1[0] -- field\n                end\n\n                exchanger = {\n                    exchange = function(self, arr)\n                        array_exchange(arr)\n                    end\n                }\n\n                A = { B = { C = 789}}\n                GDATA = 1234;\n            ");
			luaenv.Global.Set("monoBehaviour", this);
			luaenv.Global.Get<string, IntParam>("id", out f1);
			luaenv.Global.Get<string, Vector3Param>("id", out f2);
			luaenv.Global.Get<string, CustomValueTypeParam>("id", out f3);
			luaenv.Global.Get<string, EnumParam>("id", out f4);
			luaenv.Global.Get<string, DecimalParam>("id", out f5);
			luaenv.Global.Get<string, ArrayAccess>("array_exchange", out farr);
			luaenv.Global.Get<string, Action>("lua_access_csharp", out flua);
			luaenv.Global.Get<string, IExchanger>("exchanger", out ie);
			luaenv.Global.Set("g_int", 123);
			luaenv.Global.Set(123, 456);
			int value;
			luaenv.Global.Get<string, int>("g_int", out value);
			Debug.Log("g_int:" + value);
			luaenv.Global.Get<int, int>(123, out value);
			Debug.Log("123:" + value);
		}

		private void Update()
		{
			f1(1);
			Vector3 p = new Vector3(1f, 2f, 3f);
			f2(p);
			MyStruct myStruct = new MyStruct(5, 6);
			f3(myStruct);
			f4(MyEnum.E1);
			decimal num = -32132143143100109.00010001010m;
			decimal num2 = f5(num);
			farr(a1);
			farr(a2);
			farr(a3);
			farr(a4);
			farr(a5);
			flua();
			ie.exchange(a2);
			luaenv.Global.Set("g_int", 456);
			int value;
			luaenv.Global.Get<string, int>("g_int", out value);
			luaenv.Global.Set(123.0001, myStruct);
			MyStruct value2;
			luaenv.Global.Get<double, MyStruct>(123.0001, out value2);
			decimal value3 = 0.0000001m;
			luaenv.Global.Set((byte)12, num);
			luaenv.Global.Get<byte, decimal>(12, out value3);
			int num3 = luaenv.Global.Get<int>("GDATA");
			luaenv.Global.SetInPath("GDATA", num3 + 1);
			int inPath = luaenv.Global.GetInPath<int>("A.B.C");
			luaenv.Global.SetInPath("A.B.C", inPath + 1);
			luaenv.Tick();
		}

		private void OnDestroy()
		{
			f1 = null;
			f2 = null;
			f3 = null;
			f4 = null;
			f5 = null;
			farr = null;
			flua = null;
			ie = null;
			luaenv.Dispose();
		}
	}
}
