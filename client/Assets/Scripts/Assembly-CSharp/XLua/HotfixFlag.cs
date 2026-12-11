using System;

namespace XLua
{
	[Flags]
	public enum HotfixFlag
	{
		Stateless = 0,
		Stateful = 1,
		ValueTypeBoxing = 2,
		IgnoreProperty = 4,
		IgnoreNotPublic = 8,
		Inline = 0x10,
		IntKey = 0x20
	}
}
