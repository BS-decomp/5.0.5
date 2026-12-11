using XLua;

namespace XLuaTest
{
	[LuaCallCSharp(GenFlag.No)]
	[GCOptimize(OptimizeFlag.Default)]
	public struct MyStruct
	{
		public int a;

		public int b;

		public decimal c;

		public Pedding e;

		public MyStruct(int p1, int p2)
		{
			a = p1;
			b = p2;
			c = p2;
			e.c = (byte)p1;
		}
	}
}
