using System.Collections.Generic;
using FreeJSON;
using Prime31;
using UnityEngine;

public class InAppManager : MonoBehaviour
{
	private List<GoogleSkuInfo> Skus = new List<GoogleSkuInfo>();

	private static InAppManager instance;

	private void Start()
	{
		instance = this;
		if (AccountManager.IsOfflineProfile)
		{
			return;
		}
		Init();
	}

	private void OnEnable()
	{
		GoogleIABManager.billingSupportedEvent += billingSupportedEvent;
		GoogleIABManager.billingNotSupportedEvent += billingNotSupportedEvent;
		GoogleIABManager.queryInventorySucceededEvent += queryInventorySucceededEvent;
		GoogleIABManager.purchaseSucceededEvent += purchaseSucceededEvent;
		GoogleIABManager.purchaseFailedEvent += purchaseFailedEvent;
		GoogleIABManager.consumePurchaseSucceededEvent += consumePurchaseSucceededEvent;
		GoogleIABManager.consumePurchaseFailedEvent += consumePurchaseFailedEvent;
	}

	private void OnDisable()
	{
		GoogleIABManager.billingSupportedEvent -= billingSupportedEvent;
		GoogleIABManager.billingNotSupportedEvent -= billingNotSupportedEvent;
		GoogleIABManager.queryInventorySucceededEvent -= queryInventorySucceededEvent;
		GoogleIABManager.purchaseSucceededEvent -= purchaseSucceededEvent;
		GoogleIABManager.purchaseFailedEvent -= purchaseFailedEvent;
		GoogleIABManager.consumePurchaseSucceededEvent -= consumePurchaseSucceededEvent;
		GoogleIABManager.consumePurchaseFailedEvent -= consumePurchaseFailedEvent;
	}

	public static void Init()
	{
		if (AccountManager.IsOfflineProfile)
		{
			return;
		}
		GoogleIAB.init(Utils.XOR(GameSettings.instance.InAppPublicKey));
		GoogleIAB.setAutoVerifySignatures(true);
	}

	private void billingSupportedEvent()
	{
		UpdateQueryInventory();
	}

	private void UpdateQueryInventory()
	{
		string[] skus = new string[4] { "com.rexetstudio.blockstrike.g100", "com.rexetstudio.blockstrike.g250", "com.rexetstudio.blockstrike.g600", "com.rexetstudio.blockstrike.g1000" };
		GoogleIAB.queryInventory(skus);
	}

	private void billingNotSupportedEvent(string error)
	{
		MonoBehaviour.print("billingNotSupportedEvent: " + error);
	}

	public static string GetPrice(string sku)
	{
		if (Application.isEditor)
		{
			return "0,00$";
		}
		for (int i = 0; i < instance.Skus.Count; i++)
		{
			if (instance.Skus[i].productId == sku)
			{
				return instance.Skus[i].price;
			}
		}
		return string.Empty;
	}

	private void queryInventorySucceededEvent(List<GooglePurchase> purchases, List<GoogleSkuInfo> skus)
	{
		Skus = skus;
		for (int i = 0; i < purchases.Count; i++)
		{
			GoogleIAB.consumeProduct(purchases[i].productId);
		}
		EventManager.Dispatch("UpdateInApp");
	}

	public static void Purchase(string sku)
	{
		if (AccountManager.IsOfflineProfile)
		{
			UIToast.Show("Purchases are unavailable in this offline build.");
			return;
		}
		GoogleIAB.purchaseProduct(sku);
	}

	private void purchaseSucceededEvent(GooglePurchase purchase)
	{
		mPopUp.SetActiveWaitPanel(true, Localization.Get("Please wait") + "...");
		FreeJSON.JsonObject jsonObject = new FreeJSON.JsonObject();
		jsonObject.Add("orderId", purchase.orderId);
		jsonObject.Add("packageName", purchase.packageName);
		jsonObject.Add("productId", purchase.productId);
		jsonObject.Add("purchaseTime", purchase.purchaseTime);
		jsonObject.Add("purchaseState", (int)purchase.purchaseState);
		jsonObject.Add("developerPayload", purchase.developerPayload);
		jsonObject.Add("purchaseToken", purchase.purchaseToken);
		FreeJSON.JsonObject jsonObject2 = new FreeJSON.JsonObject();
		jsonObject2.Add("data", jsonObject);
		jsonObject2.Add("signature", purchase.signature);
		AccountManager.InAppPurchase(jsonObject2, (string r) =>
		{
			mPopUp.SetActiveWaitPanel(false);
			UIToast.Show("Purchase Complete");
		}, (string e) =>
		{
			mPopUp.SetActiveWaitPanel(false);
			UIToast.Show("Purchase Error");
		});
		EventManager.Dispatch("UpdateInApp");
	}

	private void purchaseFailedEvent(string error, int response)
	{
		UIToast.Show(Localization.Get("Error") + ": " + error);
	}

	private void Failed()
	{
		mPopUp.ShowPopup(Localization.Get("An error occurred while syncing the data"), Localization.Get("Error"), Localization.Get("Refresh"), () =>
		{
			AccountManager.UpdateData(Failed);
		});
	}

	public static void Consume(string sku)
	{
		if (AccountManager.IsOfflineProfile)
		{
			return;
		}
		GoogleIAB.purchaseProduct(sku, AccountManager.AccountID.ToString());
	}

	private void consumePurchaseSucceededEvent(GooglePurchase purchase)
	{
		UpdateQueryInventory();
	}

	private void consumePurchaseFailedEvent(string error)
	{
		UpdateQueryInventory();
	}
}
