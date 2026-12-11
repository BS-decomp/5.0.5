using XLua;

namespace Tutorial
{
	[LuaCallCSharp(GenFlag.No)]
	public interface Calc
	{
		int add(int a, int b);
	}
}
