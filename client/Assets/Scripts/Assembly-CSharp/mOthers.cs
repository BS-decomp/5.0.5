using Beebyte.Obfuscator;
using UnityEngine;

public class mOthers : MonoBehaviour
{
	public GameObject InAppPanel;

	private bool isExit;

	private void Start()
	{
		Application.targetFrameRate = 60;
		InputManager.Init();
		if (PlayerPrefs.HasKey("LeaveRoomText"))
		{
			TimerManager.In(0.5f, () =>
			{
				UIToast.Show(PlayerPrefs.GetString("LeaveRoomText"), 3f);
				PlayerPrefs.DeleteKey("LeaveRoomText");
			});
		}
		BadWordsManager.Init();
		AchievementsManager.UpdateMoney();
		WeaponManager.Init();
		UISelectWeapon.AllWeapons = false;
		UISelectWeapon.SelectedUpdateWeaponManager = false;
		TimerManager.In(1f, () =>
		{
			isExit = true;
		});
		LocalNotification.CancelNotification(1);
		LocalNotification.SendNotification(1, 259200L, "Block Strike", Localization.Get("NotificationText"), Color.red, true, false, false, "app_icon");
		if (!PlayerPrefs.HasKey("InAppInfo"))
		{
			string message = Localization.Get("Block Strike is a free game, however it has paid goods that can be bought for real money. In-game purchases can be disabled in your device's settings.");
			AndroidNativeFunctions.ShowAlert(message, Localization.Get("In-game purchases"), "Ok", string.Empty, string.Empty, (DialogInterface arg0) =>
			{
				PlayerPrefs.SetInt("InAppInfo", 1);
			});
		}
		if (!AccountManager.isConnect)
		{
			EventManager.AddListener("AccountConnected", CheckSecretWeapons);
		}
	}

	private void CheckFireStats()
	{
		for (int i = 0; i < GameSettings.instance.WeaponsStore.Count; i++)
		{
			for (int j = 0; j < GameSettings.instance.WeaponsStore[i].Skins.Count; j++)
			{
				WeaponSkinData weaponSkinData = GameSettings.instance.WeaponsStore[i].Skins[j];
				if (AccountManager.GetFireStat(i + 1, weaponSkinData.ID) && (weaponSkinData.Quality == WeaponSkinQuality.Default || weaponSkinData.Quality == WeaponSkinQuality.Normal || (int)weaponSkinData.Price != 0 || !AccountManager.GetWeaponSkin(i + 1, weaponSkinData.ID)))
				{
					AccountManager.SetFireStatCounter(i + 1, GameSettings.instance.WeaponsStore[i].Skins[j].ID, -1);
				}
			}
		}
	}

	private void CheckSecretWeapons()
	{
		for (int i = 0; i < GameSettings.instance.Weapons.Count; i++)
		{
			if ((bool)GameSettings.instance.Weapons[i].Secret && !GameSettings.instance.Weapons[i].Lock && !AccountManager.GetWeapon(GameSettings.instance.Weapons[i].ID))
			{
				int id = GameSettings.instance.Weapons[i].ID;
				for (int j = 0; j < GameSettings.instance.WeaponsStore[i].Skins.Count && (j == 0 || !AccountManager.GetWeaponSkin(id, GameSettings.instance.WeaponsStore[i].Skins[j].ID)); j++)
				{
				}
			}
		}
	}

	private void Update()
	{
		if (!isExit && Input.GetKeyDown(KeyCode.Escape))
		{
			Application.Quit();
		}
	}

	[SkipRename]
	public void ExitGame()
	{
		if (isExit)
		{
			mPopUp.ShowPopup(Localization.Get("ExitText"), Localization.Get("Exit"), Localization.Get("Yes"), () =>
			{
				Application.Quit();
			}, Localization.Get("No"), () =>
			{
				mPopUp.HideAll("Menu");
			});
		}
	}

	[SkipRename]
	public void ShowOthersGames()
	{
		Application.OpenURL("https://play.google.com/store/apps/dev?id=6363329851677974248");
	}

	[SkipRename]
	public void ComingSoon()
	{
		UIToast.Show(Localization.Get("Coming soon"));
	}

	public void OpenStore()
	{
		if (!AccountManager.isConnect)
		{
			UIToast.Show(Localization.Get("Connection account"));
		}
		else
		{
			mPanelManager.ShowPanel("Store", true);
		}
	}

	public void AccountUpdate()
	{
		AccountManager.UpdateData(null);
	}

	public static void Stream(string url)
	{
		mPopUp.ShowPopup(Localization.Get("Stream Toast"), Localization.Get("Watch the video"), Localization.Get("No"), () =>
		{
			mPopUp.HideAll("Menu");
		}, Localization.Get("Yes"), () =>
		{
			mPopUp.HideAll("Menu");
			Application.OpenURL(url);
		});
	}
}
