using UnityEngine;

namespace Prime31
{
	public class GoogleIAB
	{
		private static AndroidJavaObject _plugin;

		static GoogleIAB()
		{
			// BS505: com.prime31.GoogleIABPlugin is absent from the APK. Billing is off:
			// _plugin stays null and every method below returns early.
			try
			{
				Debug.Log("[BS505] GoogleIAB disabled (no Java SDK)");
			}
			catch (System.Exception ex)
			{
				Debug.LogWarning("[BS505] GoogleIAB log failed: " + ex.Message);
			}
		}

		public static void enableLogging(bool shouldEnable)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				if (shouldEnable)
				{
					Debug.LogWarning("YOU HAVE ENABLED HIGH DETAIL LOGS. DO NOT DISTRIBUTE THE GENERATED APK PUBLICLY. IT WILL DUMP SENSITIVE INFORMATION TO THE CONSOLE!");
				}
				_plugin.Call("enableLogging", shouldEnable);
			}
		}

		public static void setAutoVerifySignatures(bool shouldVerify)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("setAutoVerifySignatures", shouldVerify);
			}
		}

		public static void init(string publicKey)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("init", publicKey);
			}
		}

		public static void unbindService()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("unbindService");
			}
		}

		public static bool areSubscriptionsSupported()
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return default;
			}
			if (Application.platform != RuntimePlatform.Android)
			{
				return false;
			}
			return _plugin.Call<bool>("areSubscriptionsSupported", new object[0]);
		}

		public static void queryInventory(string[] skus)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("queryInventory", new object[1] { skus });
			}
		}

		public static void purchaseProduct(string sku)
		{
			purchaseProduct(sku, string.Empty);
		}

		public static void purchaseProduct(string sku, string developerPayload)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("purchaseProduct", sku, developerPayload);
			}
		}

		public static void consumeProduct(string sku)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("consumeProduct", sku);
			}
		}

		public static void consumeProducts(string[] skus)
		{
			// BS505: Java plugin absent - no-op.
			if (_plugin == null)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.Android)
			{
				_plugin.Call("consumeProducts", new object[1] { skus });
			}
		}
	}
}
