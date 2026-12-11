using Beebyte.Obfuscator;
using ExitGames.Client.Photon;
using Photon;
using UnityEngine;

public class mPhotonSettings : PunBehaviour
{
	public const string regionKey = "Region";

	private string SelectMap;

	private bool newRegion;

	private RoomInfo queueRoom;

	private static mPhotonSettings instance;

	private static bool RejectOnlineAction()
	{
		if (!AccountManager.IsOfflineProfile)
		{
			return false;
		}
		UIToast.Show("Online multiplayer is unavailable in this offline build.");
		return true;
	}

	public static bool hasRegion
	{
		get
		{
			return PlayerPrefs.HasKey("Region");
		}
	}

	public static string region
	{
		get
		{
			if (hasRegion)
			{
				return PlayerPrefs.GetString("Region");
			}
			return "Best";
		}
		set
		{
			PlayerPrefs.SetString("Region", value);
		}
	}

	private void Start()
	{
		instance = this;
		PhotonClassesManager.Add(this);
		PhotonNetwork.automaticallySyncScene = true;
		PhotonNetwork.offlineMode = false;
	}

	[SkipRename]
	public void OnConnectToPhoton()
	{
		if (RejectOnlineAction())
		{
			return;
		}
		if (!AccountManager.isConnect)
		{
			UIToast.Show(Localization.Get("Connection account"));
			return;
		}
		if (PhotonNetwork.connected && !newRegion)
		{
			mPanelManager.ShowPanel("Server", true);
			return;
		}
		if (PhotonNetwork.connected)
		{
			PhotonNetwork.Disconnect();
		}
		mPopUp.ShowText(Localization.Get("Connecting") + "...");
		string bundleVersion = VersionManager.bundleVersion;
		string appID = Utils.XOR(GameSettings.instance.PhotonID);
		if (hasRegion)
		{
			CloudRegionCode cloudRegionCode = Region.Parse(region);
			PhotonNetwork.ConnectToRegion(cloudRegionCode, bundleVersion, appID);
		}
		else
		{
			PhotonNetwork.ConnectToBestCloudServer(bundleVersion, appID);
		}
		newRegion = false;
	}

	[SkipRename]
	public void OnSelectBestRegion(string region)
	{
		if (!(mPhotonSettings.region == region))
		{
			mPhotonSettings.region = region;
			newRegion = true;
			mVersionManager.UpdateRegion();
			if (PhotonNetwork.connected)
			{
				PhotonNetwork.Disconnect();
			}
		}
	}

	public override void OnConnectedToPhoton()
	{
		mVersionManager.UpdateRegion();
		PhotonNetwork.playerName = AccountManager.instance.Data.AccountName;
		PhotonNetwork.player.SetLevel(AccountManager.GetLevel());
		PhotonNetwork.player.SetClan(AccountManager.GetClan());
		PhotonNetwork.AuthValues = new AuthenticationValues(PhotonNetwork.playerName);
		mFriendsManager.Init();
		mPopUp.HideAll("Server");
	}

	public override void OnDisconnectedFromPhoton()
	{
		mPopUp.HideAll("Menu");
	}

	public override void OnFailedToConnectToPhoton(DisconnectCause cause)
	{
		UIToast.Show("Failed: " + cause);
	}

	public override void OnConnectionFail(DisconnectCause cause)
	{
		UIToast.Show("Fail: " + cause);
	}

	public static void OnCreateServer()
	{
		if (RejectOnlineAction())
		{
			return;
		}
		if (!AccountManager.isConnect)
		{
			UIToast.Show(Localization.Get("Connection account"));
			return;
		}
		mPopUp.ShowText(Localization.Get("Creating Server") + "...");
		PhotonNetwork.player.SetPlayerID(AccountManager.PlayerID);
		PhotonNetwork.player.ClearProperties();
		GameMode gameMode = mCreateServer.GetGameMode();
		string serverName = mCreateServer.GetServerName();
		int maxPlayers = mCreateServer.GetMaxPlayers();
		maxPlayers = ((!(mCreateServer.GetMap() == "50Traps")) ? Mathf.Clamp(maxPlayers, 4, 12) : Mathf.Clamp(maxPlayers, 4, 32));
		string password = mCreateServer.GetPassword();
		instance.SelectMap = mCreateServer.GetMap();
		Hashtable hashtable = PhotonNetwork.room.CreateRoomHashtable(password, gameMode);
		if (gameMode == GameMode.Only)
		{
			hashtable[PhotonCustomValue.onlyWeaponKey] = (byte)mServerSettings.GetOnlyWeapon();
		}
		RoomOptions roomOptions = new RoomOptions();
		roomOptions.MaxPlayers = (byte)maxPlayers;
		roomOptions.IsOpen = true;
		roomOptions.IsVisible = true;
		roomOptions.CustomRoomProperties = hashtable;
		if (gameMode == GameMode.Only)
		{
			roomOptions.CustomRoomPropertiesForLobby = new string[4]
			{
				PhotonCustomValue.sceneNameKey,
				PhotonCustomValue.passwordKey,
				PhotonCustomValue.gameModeKey,
				PhotonCustomValue.onlyWeaponKey
			};
		}
		else
		{
			roomOptions.CustomRoomPropertiesForLobby = new string[3]
			{
				PhotonCustomValue.sceneNameKey,
				PhotonCustomValue.passwordKey,
				PhotonCustomValue.gameModeKey
			};
		}
		PhotonNetwork.CreateRoom(serverName, roomOptions, null);
		AppMetrica.Instance.ReportEvent("Create Server", gameMode.ToString(), instance.SelectMap);
	}

	public static void OnQueueServer(RoomInfo room)
	{
		if (RejectOnlineAction())
		{
			return;
		}
		instance.queueRoom = room;
		mPopUp.ShowPopup(Localization.Get("Please wait") + "...", Localization.Get("Queue"), Localization.Get("Exit"), () =>
		{
			instance.queueRoom = null;
			mPopUp.HideAll("ServerList", false);
		});
		PhotonNetwork.JoinRoom(room.Name);
	}

	public static void OnJoinChat(string chatName)
	{
		if (RejectOnlineAction())
		{
			return;
		}
		mPopUp.ShowText(Localization.Get("Please wait") + "...");
		RoomOptions roomOptions = new RoomOptions();
		roomOptions.MaxPlayers = 0;
		roomOptions.IsOpen = true;
		roomOptions.IsVisible = false;
		PhotonNetwork.JoinOrCreateRoom(chatName, roomOptions, null);
	}

	[SkipRename]
	public void OnCreateServerOffline(string scene)
	{
		AccountManager.EnsureOfflineProfile();
		if (PhotonNetwork.connected)
		{
			PhotonNetwork.Disconnect();
		}
		SelectMap = scene;
		PhotonNetwork.playerName = AccountManager.OfflineNickname;
		PhotonNetwork.player.SetPlayerID(AccountManager.PlayerID);
		PhotonNetwork.offlineMode = true;
		PhotonNetwork.CreateRoom(scene);
	}

	public static void OnJoinServer(RoomInfo room)
	{
		if (RejectOnlineAction())
		{
			return;
		}
		if (!AccountManager.isConnect)
		{
			UIToast.Show(Localization.Get("Connection account"));
			return;
		}
		if (instance.queueRoom == null)
		{
			mPopUp.ShowText(Localization.Get("Connecting") + "...");
			AppMetrica.Instance.ReportEvent("Join Server", room.GetGameMode().ToString(), room.GetSceneName());
		}
		PhotonNetwork.player.SetPlayerID(AccountManager.PlayerID);
		PhotonNetwork.player.ClearProperties();
		instance.SelectMap = room.GetSceneName();
		PhotonNetwork.JoinRoom(room.Name);
	}

	public override void OnJoinedRoom()
	{
		PlayerRoundManager.Clear();
		PlayerRoundManager.SetMode(PhotonNetwork.room.GetGameMode());
		mPopUp.ShowText(Localization.Get("Loading") + "...");
		if (PhotonNetwork.offlineMode)
		{
			LevelManager.LoadLevel(SelectMap);
			return;
		}
		PhotonNetwork.isMessageQueueRunning = false;
		PhotonNetwork.LoadLevel(SelectMap);
	}

	public override void OnPhotonJoinRoomFailed(object[] codeAndMsg)
	{
		if (queueRoom != null)
		{
			TimerManager.In(1f, () =>
			{
				if (queueRoom != null)
				{
					OnJoinServer(queueRoom);
				}
			});
			return;
		}
		short num = (short)codeAndMsg[0];
		string text = (string)codeAndMsg[1];
		mPopUp.HideAll("ServerList", false);
		if (text == "Game full")
		{
			UIToast.Show(Localization.Get("The server is full"));
			return;
		}
		UIToast.Show("Error Code: " + num + " Message: " + text);
	}

	public override void OnPhotonCreateRoomFailed(object[] codeAndMsg)
	{
		short num = (short)codeAndMsg[0];
		string text = (string)codeAndMsg[1];
		mPopUp.HideAll("CreateServer");
		if (num == 32766)
		{
			UIToast.Show(Localization.Get("Server with this name already exists"));
			return;
		}
		UIToast.Show("Error Code: " + num + " Message: " + text);
	}
}
