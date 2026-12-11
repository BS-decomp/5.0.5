using UnityEngine;

public class mInAppItem : MonoBehaviour
{
	public enum ItemList
	{
		Purchase = 0,
		Consume = 1
	}

	public ItemList Item;

	public string Sku;

	public UILabel PriceLabel;

	private void Start()
	{
		PriceLabel.text = InAppManager.GetPrice(Sku);
	}

	private void OnClick()
	{
		if (!AccountManager.isConnect)
		{
			UIToast.Show(Localization.Get("Connection account"));
		}
		else if (Item == ItemList.Purchase)
		{
			InAppManager.Purchase(Sku);
		}
		else
		{
			InAppManager.Consume(Sku);
		}
	}
}
