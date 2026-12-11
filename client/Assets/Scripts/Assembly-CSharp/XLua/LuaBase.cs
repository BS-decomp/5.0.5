using System;
using XLua.LuaDLL;

namespace XLua
{
	public abstract class LuaBase : IDisposable
	{
		protected bool disposed;

		protected int luaReference;

		protected LuaEnv luaEnv;

		public LuaBase(int reference, LuaEnv luaenv)
		{
			luaReference = reference;
			luaEnv = luaenv;
		}

		~LuaBase()
		{
			Dispose(false);
		}

		public void Dispose()
		{
			Dispose(true);
			GC.SuppressFinalize(this);
		}

		public virtual void Dispose(bool disposeManagedResources)
		{
			if (disposed)
			{
				return;
			}
			if (luaReference != 0)
			{
				bool flag = this is DelegateBridgeBase;
				if (disposeManagedResources)
				{
					luaEnv.translator.ReleaseLuaBase(luaEnv.L, luaReference, flag);
				}
				else
				{
					luaEnv.equeueGCAction(new LuaEnv.GCAction
					{
						Reference = luaReference,
						IsDelegate = flag
					});
				}
			}
			luaEnv = null;
			disposed = true;
		}

		public override bool Equals(object o)
		{
			if (o != null && GetType() == o.GetType())
			{
				LuaBase luaBase = (LuaBase)o;
				IntPtr l = luaEnv.L;
				if (l != luaBase.luaEnv.L)
				{
					return false;
				}
				int newTop = Lua.lua_gettop(l);
				Lua.lua_getref(l, luaBase.luaReference);
				Lua.lua_getref(l, luaReference);
				int num = Lua.lua_rawequal(l, -1, -2);
				Lua.lua_settop(l, newTop);
				return num != 0;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return luaReference + ((luaEnv != null) ? luaEnv.L.ToInt32() : 0);
		}

		internal virtual void push(IntPtr L)
		{
			Lua.lua_getref(L, luaReference);
		}
	}
}
