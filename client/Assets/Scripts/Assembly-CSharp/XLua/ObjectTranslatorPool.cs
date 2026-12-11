using System;
using System.Collections.Generic;

namespace XLua
{
	public class ObjectTranslatorPool
	{
		private Dictionary<IntPtr, WeakReference> translators = new Dictionary<IntPtr, WeakReference>();

		private IntPtr lastState = default(IntPtr);

		private ObjectTranslator lastTranslator;

		public static ObjectTranslatorPool Instance
		{
			get
			{
				return InternalGlobals.objectTranslatorPool;
			}
		}

		public void Add(IntPtr L, ObjectTranslator translator)
		{
			translators.Add(L, new WeakReference(translator));
		}

		public ObjectTranslator Find(IntPtr L)
		{
			if (lastState == L)
			{
				return lastTranslator;
			}
			if (translators.ContainsKey(L))
			{
				lastState = L;
				lastTranslator = translators[L].Target as ObjectTranslator;
				return lastTranslator;
			}
			IntPtr mainState = Utils.GetMainState(L);
			if (translators.ContainsKey(mainState))
			{
				lastState = L;
				lastTranslator = translators[mainState].Target as ObjectTranslator;
				translators[L] = new WeakReference(lastTranslator);
				return lastTranslator;
			}
			return null;
		}

		public void Remove(IntPtr L)
		{
			if (!translators.ContainsKey(L))
			{
				return;
			}
			if (lastState == L)
			{
				lastState = default(IntPtr);
				lastTranslator = null;
			}
			ObjectTranslator objectTranslator = translators[L].Target as ObjectTranslator;
			List<IntPtr> list = new List<IntPtr>();
			foreach (KeyValuePair<IntPtr, WeakReference> translator in translators)
			{
				if (translator.Value.Target as ObjectTranslator == objectTranslator)
				{
					list.Add(translator.Key);
				}
			}
			foreach (IntPtr item in list)
			{
				translators.Remove(item);
			}
		}
	}
}
