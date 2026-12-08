using XLua;

namespace XLuaTest
{
	public class IntObject : RawObject
	{
		private int mTarget;

		public object Target
		{
			get
			{
				return mTarget;
			}
		}

		public IntObject(int i)
		{
			mTarget = i;
		}
	}
}
