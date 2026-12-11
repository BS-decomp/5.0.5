using System;

namespace XLua
{
	public class LuaCallCSharpAttribute : Attribute
	{
		private GenFlag flag;

		public GenFlag Flag
		{
			get
			{
				return flag;
			}
		}

		public LuaCallCSharpAttribute(GenFlag flag = GenFlag.No)
		{
			this.flag = flag;
		}
	}
}
