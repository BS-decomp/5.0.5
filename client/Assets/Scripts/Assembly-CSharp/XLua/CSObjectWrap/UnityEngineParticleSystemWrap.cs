using System;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap
{
	public class UnityEngineParticleSystemWrap
	{
		public static void __Register(IntPtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			Type typeFromHandle = typeof(ParticleSystem);
			Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 22, 16);
			Utils.RegisterFunc(L, -3, "SetParticles", _m_SetParticles);
			Utils.RegisterFunc(L, -3, "GetParticles", _m_GetParticles);
			Utils.RegisterFunc(L, -3, "GetCollisionEvents", _m_GetCollisionEvents);
			Utils.RegisterFunc(L, -3, "Simulate", _m_Simulate);
			Utils.RegisterFunc(L, -3, "Play", _m_Play);
			Utils.RegisterFunc(L, -3, "Stop", _m_Stop);
			Utils.RegisterFunc(L, -3, "Pause", _m_Pause);
			Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
			Utils.RegisterFunc(L, -3, "IsAlive", _m_IsAlive);
			Utils.RegisterFunc(L, -3, "Emit", _m_Emit);
			Utils.RegisterFunc(L, -2, "startDelay", _g_get_startDelay);
			Utils.RegisterFunc(L, -2, "isPlaying", _g_get_isPlaying);
			Utils.RegisterFunc(L, -2, "isStopped", _g_get_isStopped);
			Utils.RegisterFunc(L, -2, "isPaused", _g_get_isPaused);
			Utils.RegisterFunc(L, -2, "loop", _g_get_loop);
			Utils.RegisterFunc(L, -2, "playOnAwake", _g_get_playOnAwake);
			Utils.RegisterFunc(L, -2, "time", _g_get_time);
			Utils.RegisterFunc(L, -2, "duration", _g_get_duration);
			Utils.RegisterFunc(L, -2, "playbackSpeed", _g_get_playbackSpeed);
			Utils.RegisterFunc(L, -2, "particleCount", _g_get_particleCount);
			Utils.RegisterFunc(L, -2, "safeCollisionEventSize", _g_get_safeCollisionEventSize);
			Utils.RegisterFunc(L, -2, "enableEmission", _g_get_enableEmission);
			Utils.RegisterFunc(L, -2, "emissionRate", _g_get_emissionRate);
			Utils.RegisterFunc(L, -2, "startSpeed", _g_get_startSpeed);
			Utils.RegisterFunc(L, -2, "startSize", _g_get_startSize);
			Utils.RegisterFunc(L, -2, "startColor", _g_get_startColor);
			Utils.RegisterFunc(L, -2, "startRotation", _g_get_startRotation);
			Utils.RegisterFunc(L, -2, "startLifetime", _g_get_startLifetime);
			Utils.RegisterFunc(L, -2, "gravityModifier", _g_get_gravityModifier);
			Utils.RegisterFunc(L, -2, "maxParticles", _g_get_maxParticles);
			Utils.RegisterFunc(L, -2, "simulationSpace", _g_get_simulationSpace);
			Utils.RegisterFunc(L, -2, "randomSeed", _g_get_randomSeed);
			Utils.RegisterFunc(L, -1, "startDelay", _s_set_startDelay);
			Utils.RegisterFunc(L, -1, "loop", _s_set_loop);
			Utils.RegisterFunc(L, -1, "playOnAwake", _s_set_playOnAwake);
			Utils.RegisterFunc(L, -1, "time", _s_set_time);
			Utils.RegisterFunc(L, -1, "playbackSpeed", _s_set_playbackSpeed);
			Utils.RegisterFunc(L, -1, "enableEmission", _s_set_enableEmission);
			Utils.RegisterFunc(L, -1, "emissionRate", _s_set_emissionRate);
			Utils.RegisterFunc(L, -1, "startSpeed", _s_set_startSpeed);
			Utils.RegisterFunc(L, -1, "startSize", _s_set_startSize);
			Utils.RegisterFunc(L, -1, "startColor", _s_set_startColor);
			Utils.RegisterFunc(L, -1, "startRotation", _s_set_startRotation);
			Utils.RegisterFunc(L, -1, "startLifetime", _s_set_startLifetime);
			Utils.RegisterFunc(L, -1, "gravityModifier", _s_set_gravityModifier);
			Utils.RegisterFunc(L, -1, "maxParticles", _s_set_maxParticles);
			Utils.RegisterFunc(L, -1, "simulationSpace", _s_set_simulationSpace);
			Utils.RegisterFunc(L, -1, "randomSeed", _s_set_randomSeed);
			Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
			Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
			Utils.EndClassRegister(typeFromHandle, L, translator);
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int __CreateInstance(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				if (Lua.lua_gettop(L) == 1)
				{
					ParticleSystem o = new ParticleSystem();
					objectTranslator.Push(L, o);
					return 1;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem constructor!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_SetParticles(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				ParticleSystem.Particle[] particles = (ParticleSystem.Particle[])objectTranslator.GetObject(L, 2, typeof(ParticleSystem.Particle[]));
				int size = Lua.xlua_tointeger(L, 3);
				particleSystem.SetParticles(particles, size);
				return 0;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetParticles(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				ParticleSystem.Particle[] particles = (ParticleSystem.Particle[])objectTranslator.GetObject(L, 2, typeof(ParticleSystem.Particle[]));
				int particles2 = particleSystem.GetParticles(particles);
				Lua.xlua_pushinteger(L, particles2);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_GetCollisionEvents(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				GameObject go = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				ParticleCollisionEvent[] collisionEvents = (ParticleCollisionEvent[])objectTranslator.GetObject(L, 3, typeof(ParticleCollisionEvent[]));
				int collisionEvents2 = particleSystem.GetCollisionEvents(go, collisionEvents);
				Lua.xlua_pushinteger(L, collisionEvents2);
				return 1;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Simulate(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER)
				{
					float t = (float)Lua.lua_tonumber(L, 2);
					particleSystem.Simulate(t);
					return 0;
				}
				if (num == 3 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TBOOLEAN)
				{
					float t2 = (float)Lua.lua_tonumber(L, 2);
					bool withChildren = Lua.lua_toboolean(L, 3);
					particleSystem.Simulate(t2, withChildren);
					return 0;
				}
				if (num == 4 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 3) == LuaTypes.LUA_TBOOLEAN && Lua.lua_type(L, 4) == LuaTypes.LUA_TBOOLEAN)
				{
					float t3 = (float)Lua.lua_tonumber(L, 2);
					bool withChildren2 = Lua.lua_toboolean(L, 3);
					bool restart = Lua.lua_toboolean(L, 4);
					particleSystem.Simulate(t3, withChildren2, restart);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.Simulate!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Play(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				switch (Lua.lua_gettop(L))
				{
				case 1:
					particleSystem.Play();
					return 0;
				case 2:
					if (Lua.lua_type(L, 2) == LuaTypes.LUA_TBOOLEAN)
					{
						bool withChildren = Lua.lua_toboolean(L, 2);
						particleSystem.Play(withChildren);
						return 0;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.Play!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Stop(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				switch (Lua.lua_gettop(L))
				{
				case 1:
					particleSystem.Stop();
					return 0;
				case 2:
					if (Lua.lua_type(L, 2) == LuaTypes.LUA_TBOOLEAN)
					{
						bool withChildren = Lua.lua_toboolean(L, 2);
						particleSystem.Stop(withChildren);
						return 0;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.Stop!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Pause(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				switch (Lua.lua_gettop(L))
				{
				case 1:
					particleSystem.Pause();
					return 0;
				case 2:
					if (Lua.lua_type(L, 2) == LuaTypes.LUA_TBOOLEAN)
					{
						bool withChildren = Lua.lua_toboolean(L, 2);
						particleSystem.Pause(withChildren);
						return 0;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.Pause!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Clear(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				switch (Lua.lua_gettop(L))
				{
				case 1:
					particleSystem.Clear();
					return 0;
				case 2:
					if (Lua.lua_type(L, 2) == LuaTypes.LUA_TBOOLEAN)
					{
						bool withChildren = Lua.lua_toboolean(L, 2);
						particleSystem.Clear(withChildren);
						return 0;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.Clear!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_IsAlive(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				switch (Lua.lua_gettop(L))
				{
				case 1:
				{
					bool value2 = particleSystem.IsAlive();
					Lua.lua_pushboolean(L, value2);
					return 1;
				}
				case 2:
					if (Lua.lua_type(L, 2) == LuaTypes.LUA_TBOOLEAN)
					{
						bool withChildren = Lua.lua_toboolean(L, 2);
						bool value = particleSystem.IsAlive(withChildren);
						Lua.lua_pushboolean(L, value);
						return 1;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.IsAlive!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _m_Emit(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				int num = Lua.lua_gettop(L);
				if (num == 2 && Lua.lua_type(L, 2) == LuaTypes.LUA_TNUMBER)
				{
					int count = Lua.xlua_tointeger(L, 2);
					particleSystem.Emit(count);
					return 0;
				}
				if (num == 2 && objectTranslator.Assignable<ParticleSystem.Particle>(L, 2))
				{
					ParticleSystem.Particle v;
					objectTranslator.Get(L, 2, out v);
					particleSystem.Emit(v);
					return 0;
				}
				if (num == 6 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && Lua.lua_type(L, 4) == LuaTypes.LUA_TNUMBER && Lua.lua_type(L, 5) == LuaTypes.LUA_TNUMBER && objectTranslator.Assignable<Color32>(L, 6))
				{
					Vector3 val;
					objectTranslator.Get(L, 2, out val);
					Vector3 val2;
					objectTranslator.Get(L, 3, out val2);
					float size = (float)Lua.lua_tonumber(L, 4);
					float lifetime = (float)Lua.lua_tonumber(L, 5);
					Color32 v2;
					objectTranslator.Get(L, 6, out v2);
					particleSystem.Emit(val, val2, size, lifetime, v2);
					return 0;
				}
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return Lua.luaL_error(L, "invalid arguments to UnityEngine.ParticleSystem.Emit!");
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_startDelay(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushnumber(L, particleSystem.startDelay);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_isPlaying(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, particleSystem.isPlaying);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_isStopped(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, particleSystem.isStopped);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_isPaused(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, particleSystem.isPaused);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_loop(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, particleSystem.loop);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_playOnAwake(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, particleSystem.playOnAwake);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_time(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushnumber(L, particleSystem.time);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_duration(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushnumber(L, particleSystem.duration);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_playbackSpeed(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushnumber(L, particleSystem.playbackSpeed);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_particleCount(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.xlua_pushinteger(L, particleSystem.particleCount);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_safeCollisionEventSize(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.xlua_pushinteger(L, particleSystem.GetSafeCollisionEventSize());
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_enableEmission(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushboolean(L, particleSystem.enableEmission);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_emissionRate(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushnumber(L, particleSystem.emissionRate);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_startSpeed(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushnumber(L, particleSystem.startSpeed);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_startSize(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushnumber(L, particleSystem.startSize);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_startColor(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.PushUnityEngineColor(L, particleSystem.startColor);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_startRotation(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushnumber(L, particleSystem.startRotation);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_startLifetime(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushnumber(L, particleSystem.startLifetime);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_gravityModifier(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.lua_pushnumber(L, particleSystem.gravityModifier);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_maxParticles(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.xlua_pushinteger(L, particleSystem.maxParticles);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_simulationSpace(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				objectTranslator.Push(L, particleSystem.simulationSpace);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _g_get_randomSeed(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Lua.xlua_pushuint(L, particleSystem.randomSeed);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 1;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_startDelay(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				particleSystem.startDelay = (float)Lua.lua_tonumber(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_loop(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				particleSystem.loop = Lua.lua_toboolean(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_playOnAwake(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				particleSystem.playOnAwake = Lua.lua_toboolean(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_time(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				particleSystem.time = (float)Lua.lua_tonumber(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_playbackSpeed(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				particleSystem.playbackSpeed = (float)Lua.lua_tonumber(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_enableEmission(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				particleSystem.enableEmission = Lua.lua_toboolean(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_emissionRate(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				particleSystem.emissionRate = (float)Lua.lua_tonumber(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_startSpeed(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				particleSystem.startSpeed = (float)Lua.lua_tonumber(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_startSize(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				particleSystem.startSize = (float)Lua.lua_tonumber(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_startColor(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				Color val;
				objectTranslator.Get(L, 2, out val);
				particleSystem.startColor = val;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_startRotation(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				particleSystem.startRotation = (float)Lua.lua_tonumber(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_startLifetime(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				particleSystem.startLifetime = (float)Lua.lua_tonumber(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_gravityModifier(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				particleSystem.gravityModifier = (float)Lua.lua_tonumber(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_maxParticles(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				particleSystem.maxParticles = Lua.xlua_tointeger(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_simulationSpace(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				ParticleSystemSimulationSpace v;
				objectTranslator.Get(L, 2, out v);
				particleSystem.simulationSpace = v;
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}

		[MonoPInvokeCallback(typeof(lua_CSFunction))]
		private static int _s_set_randomSeed(IntPtr L)
		{
			try
			{
				ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
				ParticleSystem particleSystem = (ParticleSystem)objectTranslator.FastGetCSObj(L, 1);
				particleSystem.randomSeed = Lua.xlua_touint(L, 2);
			}
			catch (Exception ex)
			{
				return Lua.luaL_error(L, "c# exception:" + ex);
			}
			return 0;
		}
	}
}
