using System.Collections.Generic;
using FreeJSON;
using UnityEngine;

public class PlayerRoundManager
{
	public class cFireStat
	{
		public CryptoInt weapon;

		public List<CryptoInt> skins = new List<CryptoInt>();

		public List<CryptoInt> counts = new List<CryptoInt>();
	}

	private static GameMode Mode;

	private static CryptoInt2 XP = 0;

	private static CryptoInt2 Money = 0;

	private static CryptoInt2 Kills = 0;

	private static CryptoInt2 Headshot = 0;

	private static CryptoInt2 Deaths = 0;

	private static List<cFireStat> FireStat = new List<cFireStat>();

	private static float StartTime;

	private static float FinishTime;

	public static GameMode GetMode()
	{
		return Mode;
	}

	public static int GetXP()
	{
		return XP;
	}

	public static int GetMoney()
	{
		return Money;
	}

	public static int GetKills()
	{
		return Kills;
	}

	public static int GetHeadshot()
	{
		return Headshot;
	}

	public static int GetDeaths()
	{
		return Deaths;
	}

	public static float GetTime()
	{
		return FinishTime - StartTime;
	}

	public static void SetMode(GameMode mode)
	{
		Mode = mode;
	}

	public static void SetXP(int xp)
	{
		XP = (int)XP + xp;
	}

	public static void SetMoney(int money)
	{
		Money = (int)Money + money;
	}

	public static void SetKills1()
	{
		Kills = (int)Kills + (int)nValue.int1;
	}

	public static void SetHeadshot1()
	{
		Headshot = (int)Headshot + (int)nValue.int1;
	}

	public static void SetDeaths1()
	{
		Deaths = (int)Deaths + (int)nValue.int1;
	}

	public static void SetFireStat1(int weapon, int skin)
	{
		bool flag = false;
		for (int i = 0; i < FireStat.Count; i++)
		{
			if ((int)FireStat[i].weapon != weapon)
			{
				continue;
			}
			if (FireStat[i].skins.Contains(skin))
			{
				for (int j = 0; j < FireStat[i].skins.Count; j++)
				{
					if ((int)FireStat[i].skins[j] == skin)
					{
						List<CryptoInt> counts;
						List<CryptoInt> list = (counts = FireStat[i].counts);
						int index2;
						int index = (index2 = j);
						CryptoInt cryptoInt = counts[index2];
						CryptoInt cryptoInt2 = cryptoInt;
						list[index] = ++cryptoInt2;
					}
				}
			}
			else
			{
				FireStat[i].skins.Add(skin);
				FireStat[i].counts.Add(nValue.int1);
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			cFireStat cFireStat2 = new cFireStat();
			cFireStat2.weapon = weapon;
			cFireStat2.skins.Add(skin);
			cFireStat2.counts.Add(nValue.int1);
			FireStat.Add(cFireStat2);
		}
	}

	public static bool HasValue()
	{
		if (GetXP() != 0)
		{
			return true;
		}
		if (GetMoney() != 0)
		{
			return true;
		}
		if (GetKills() != 0)
		{
			return true;
		}
		if (GetHeadshot() != 0)
		{
			return true;
		}
		if (GetDeaths() != 0)
		{
			return true;
		}
		return false;
	}

	public static void Show()
	{
		if (PhotonNetwork.offlineMode)
		{
			return;
		}
		FinishTime = Time.time;
		TimerManager.In(0.5f, false, () =>
		{
			if (AccountManager.GetInAppPurchase().Count > 0)
			{
				ShowPopup();
			}
			else
			{
				AdsManager.ShowAny("ExitServer");
				TimerManager.In(0.5f, ShowPopup);
			}
		});
	}

	private static void ShowPopup()
	{
		if (HasValue())
		{
			mPlayerRoundManager.Show();
			SetData();
		}
	}

	private static void SetData()
	{
		JsonObject jsonObject = new JsonObject();
		jsonObject.Add("x", GetXP());
		jsonObject.Add("k", GetKills());
		jsonObject.Add("d", GetDeaths());
		jsonObject.Add("h", GetHeadshot());
		JsonObject jsonObject2 = new JsonObject();
		for (int i = 0; i < FireStat.Count; i++)
		{
			JsonObject jsonObject3 = new JsonObject();
			for (int j = 0; j < FireStat[i].skins.Count; j++)
			{
				if ((int)FireStat[i].counts[j] > 0)
				{
					jsonObject3.Add(FireStat[i].skins[j].ToString("D2"), FireStat[i].counts[j]);
				}
			}
			JsonObject jsonObject4 = new JsonObject();
			jsonObject4.Add("FireStats", jsonObject3);
			jsonObject2.Add(FireStat[i].weapon.ToString("D2"), jsonObject4);
		}
		jsonObject.Add("f", jsonObject2);
		AccountManager.UpdateRound(jsonObject, null, (string e) =>
		{
			UIToast.Show("Error: " + e);
		});
	}

	public static void Clear()
	{
		XP = (int)nValue.int0;
		Money = (int)nValue.int0;
		Kills = (int)nValue.int0;
		Headshot = (int)nValue.int0;
		Deaths = (int)nValue.int0;
		StartTime = (int)nValue.int0;
		FinishTime = (int)nValue.int0;
		FireStat.Clear();
	}
}
