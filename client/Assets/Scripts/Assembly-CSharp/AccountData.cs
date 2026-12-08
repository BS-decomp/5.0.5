using System;
using System.Collections.Generic;
using FreeJSON;

[Serializable]
public class AccountData
{
	public CryptoString GameVersion;

	public CryptoString AccountName;

	public CryptoInt2 Gold = 0;

	public CryptoInt2 XP = 0;

	public CryptoInt2 Level = 1;

	public CryptoInt2 OpenCase = 0;

	public CryptoInt2 Deaths = 0;

	public CryptoInt2 Kills = 0;

	public CryptoInt2 Headshot = 0;

	public List<CryptoInt> SelectedWeapons = new List<CryptoInt>();

	public CryptoInt SelectedRifle = 12;

	public CryptoInt SelectedPistol = 3;

	public CryptoInt SelectedKnife = 4;

	public AccountPlayerSkinData PlayerSkin = new AccountPlayerSkinData();

	public CryptoString Clan;

	public CryptoInt Session;

	public List<AccountSticker> Stickers = new List<AccountSticker>();

	public List<AccountWeapon> Weapons = new List<AccountWeapon>();

	public List<string> Friends = new List<string>();

	public List<CryptoString> InAppPurchase = new List<CryptoString>();

	public bool UpdateClan;

	public bool UpdateSelectedWeapon;

	public bool UpdateSelectedPlayerSkin;

	public void SortStickers()
	{
		Stickers.Sort(SortStickersComparer);
	}

	private int SortStickersComparer(AccountSticker a, AccountSticker b)
	{
		return ((int)a.ID).CompareTo(b.ID);
	}

	public void UpdateData(string data)
	{
		UpdateData(JsonObject.Parse(data));
	}

	public void UpdateData(JsonObject json)
	{
		if (json.ContainsKey("Gold"))
		{
			Gold = json.Get<int>("Gold");
		}
		if (json.ContainsKey("Gold1"))
		{
			Gold = (int)Gold + json.Get<int>("Gold1");
		}
		if (json.ContainsKey("XP"))
		{
			XP = json.Get<int>("XP");
		}
		if (json.ContainsKey("Level"))
		{
			Level = json.Get<int>("Level");
		}
		if (json.ContainsKey("Deaths"))
		{
			Deaths = json.Get<int>("Deaths");
		}
		if (json.ContainsKey("Kills"))
		{
			Kills = json.Get<int>("Kills");
		}
		if (json.ContainsKey("Head"))
		{
			Headshot = json.Get<int>("Head");
		}
		if (json.ContainsKey("PlayerSkin"))
		{
			PlayerSkin.Deserialize(json.Get<JsonObject>("PlayerSkin"));
		}
		if (!json.ContainsKey("Weapon") || !json.ContainsKey("Skin"))
		{
			return;
		}
		int num = json.Get<int>("Weapon");
		int num2 = json.Get<int>("Skin");
		for (int i = 0; i < Weapons.Count; i++)
		{
			if ((int)Weapons[i].ID == num)
			{
				if (!Weapons[i].Skins.Contains(num2))
				{
					Weapons[i].Skins.Add(num2);
				}
				break;
			}
		}
	}
}
