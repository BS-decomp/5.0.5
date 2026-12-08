using System.Collections.Generic;
using Photon;
using UnityEngine;

public class HungerGames : PunBehaviour
{
	private List<int> UsedBox = new List<int>();

	private static HungerGames instance;

	private void Awake()
	{
		if (PhotonNetwork.offlineMode)
		{
			Object.Destroy(this);
		}
		else if (PhotonNetwork.room.GetGameMode() != GameMode.HungerGames)
		{
			Object.Destroy(this);
		}
		else
		{
			PhotonClassesManager.Add(this);
		}
	}

	private void Start()
	{
		instance = this;
		UIGameManager.SetActiveScore(true, nValue.int20);
		GameManager.SetStartDamageTime((int)nValue.int3);
		GameManager.SetFriendDamage(true);
		UIPanelManager.ShowPanel("Display");
		GameManager.SetChangeWeapons(false);
		GameManager.SetGlobalChat(false);
		CameraManager.ActiveStaticCamera();
		UIPlayerStatistics.isOnlyBluePanel = true;
		TimerManager.In(nValue.float05, () =>
		{
			GameManager.OnSelectTeam(Team.Blue);
			if (PhotonNetwork.isMasterClient)
			{
				ActivationWaitPlayer();
			}
			else if ((bool)GameManager.GetController().PlayerInput.Dead)
			{
				CameraManager.ActiveSpectateCamera();
			}
		});
		EventManager.AddListener<DamageInfo>("DeadPlayer", OnDeadPlayer);
	}

	private void ActivationWaitPlayer()
	{
		EventManager.Dispatch("WaitPlayer");
		GameManager.UpdateRoundState(RoundState.WaitPlayer);
		OnWaitPlayer();
		OnCreatePlayer();
	}

	private void OnWaitPlayer()
	{
		UIStatus.Add(Localization.Get("Waiting for other players"), true);
		TimerManager.In((int)nValue.int4, () =>
		{
			if (GameManager.GetRoundState() == RoundState.WaitPlayer)
			{
				if (PhotonNetwork.playerList.Length <= (int)nValue.int1)
				{
					OnWaitPlayer();
				}
				else
				{
					TimerManager.In((int)nValue.int4, () =>
					{
						OnStartRound();
					});
				}
			}
		});
	}

	public override void OnPhotonPlayerConnected(PhotonPlayer playerConnect)
	{
		if (!PhotonNetwork.isMasterClient)
		{
			return;
		}
		GameManager.UpdateScore(playerConnect);
		if (GameManager.GetRoundState() != RoundState.WaitPlayer)
		{
			CheckPlayers();
		}
		TimerManager.In(nValue.float15, () =>
		{
			string text = Utils.ArrayToString(UsedBox.ToArray());
			if (!string.IsNullOrEmpty(text))
			{
				base.photonView.RPC("PhotonHideBoxes", playerConnect, text);
			}
		});
	}

	public override void OnPhotonPlayerDisconnected(PhotonPlayer playerDisconnect)
	{
		if (PhotonNetwork.isMasterClient)
		{
			CheckPlayers();
		}
	}

	private void OnStartRound()
	{
		DecalsManager.ClearBulletHoles();
		if (PhotonNetwork.playerList.Length <= (int)nValue.int1)
		{
			ActivationWaitPlayer();
		}
		else if (PhotonNetwork.isMasterClient)
		{
			GameManager.UpdateRoundState(RoundState.PlayRound);
			base.photonView.RPC("OnCreatePlayer", PhotonTargets.All);
		}
	}

	[PunRPC]
	private void OnCreatePlayer()
	{
		EventManager.Dispatch("StartRound");
		UsedBox.Clear();
		if (PhotonNetwork.player.GetTeam() != Team.None)
		{
			PlayerInput playerInput = GameManager.GetController().PlayerInput;
			playerInput.SetHealth(nValue.int100);
			CameraManager.DeactiveAll();
			playerInput.FPCamera.GetComponent<Camera>().farClipPlane = (int)nValue.int300;
			DrawElements playerIDSpawn = GameManager.GetPlayerIDSpawn();
			GameManager.GetController().ActivePlayer(playerIDSpawn.GetSpawnPosition(), playerIDSpawn.GetSpawnRotation());
			WeaponManager.SetSelectWeapon(WeaponType.Knife, nValue.int4);
			WeaponManager.SetSelectWeapon(WeaponType.Pistol, nValue.int0);
			WeaponManager.SetSelectWeapon(WeaponType.Rifle, nValue.int0);
			playerInput.PlayerWeapon.UpdateWeaponAll(WeaponType.Knife);
		}
	}

	private void OnDeadPlayer(DamageInfo damageInfo)
	{
		PhotonNetwork.player.SetDeaths1();
		PlayerRoundManager.SetDeaths1();
		UIStatus.Add(Utils.KillerStatus(damageInfo));
		UIDeathScreen.Show(damageInfo);
		Vector3 ragdollForce = Utils.GetRagdollForce(GameManager.GetController().PlayerInput.PlayerTransform.position, damageInfo.AttackPosition);
		CameraManager.ActiveDeadCamera(GameManager.GetController().PlayerInput.FPCamera.Transform.position, GameManager.GetController().PlayerInput.FPCamera.Transform.eulerAngles, ragdollForce * (int)nValue.int100);
		GameManager.GetController().DeactivePlayer(ragdollForce, damageInfo.HeadShot);
		base.photonView.RPC("OnKilledPlayer", PhotonPlayer.Find(damageInfo.PlayerID), damageInfo);
		base.photonView.RPC("CheckPlayers", PhotonTargets.MasterClient);
		TimerManager.In((int)nValue.int3, () =>
		{
			if ((bool)GameManager.GetController().PlayerInput.Dead)
			{
				CameraManager.ActiveSpectateCamera();
			}
		});
	}

	[PunRPC]
	private void OnKilledPlayer(DamageInfo damageInfo, PhotonMessageInfo info)
	{
		EventManager.Dispatch("KillPlayer", damageInfo);
		PhotonNetwork.player.SetKills1();
		PlayerRoundManager.SetKills1();
		AchievementsManager.UpdateKills(damageInfo);
		UIDeathScreen.AddKill(info.sender.ID);
		if (damageInfo.HeadShot)
		{
			PlayerRoundManager.SetXP(nValue.int12);
			PlayerRoundManager.SetMoney(nValue.int10);
			PlayerRoundManager.SetHeadshot1();
		}
		else
		{
			PlayerRoundManager.SetXP(nValue.int6);
			PlayerRoundManager.SetMoney(nValue.int5);
		}
	}

	[PunRPC]
	private void OnFinishRound(PhotonMessageInfo info)
	{
		GameManager.UpdateRoundState(RoundState.EndRound);
		if (GameManager.CheckScore())
		{
			GameManager.LoadNextLevel(GameMode.HungerGames);
			return;
		}
		float delay = (float)(int)nValue.int8 - (float)(PhotonNetwork.time - info.timestamp);
		TimerManager.In(delay, () =>
		{
			OnStartRound();
		});
	}

	[PunRPC]
	private void CheckPlayers()
	{
		if (!PhotonNetwork.isMasterClient || GameManager.GetRoundState() == RoundState.EndRound)
		{
			return;
		}
		PhotonPlayer[] playerList = PhotonNetwork.playerList;
		bool flag = false;
		int num = -(int)nValue.int1;
		for (int i = 0; i < playerList.Length; i++)
		{
			if (!playerList[i].GetDead())
			{
				if (num != -(int)nValue.int1)
				{
					flag = false;
					break;
				}
				num = playerList[i].ID;
				flag = true;
			}
		}
		if (flag)
		{
			++GameManager.BlueScore;
			GameManager.UpdateScore();
			base.photonView.RPC("OnFinishRound", PhotonTargets.All);
			UIMainStatus.Add(PhotonPlayer.Find(num).NickName + " [@]", false, (int)nValue.int5, "Win");
		}
	}

	public static void PickupBox(int id)
	{
		instance.photonView.RPC("MasterPickupBox", PhotonTargets.MasterClient, id);
	}

	[PunRPC]
	private void MasterPickupBox(int id, PhotonMessageInfo info)
	{
		if (!UsedBox.Contains(id))
		{
			base.photonView.RPC("EventPickupBox", PhotonTargets.All, id, info.sender.ID);
		}
	}

	[PunRPC]
	private void EventPickupBox(int id, int pickupPlayer)
	{
		UsedBox.Add(id);
		EventManager.Dispatch("EventPickupBox", id, pickupPlayer);
	}

	public static void HideBoxes(int[] idBoxes)
	{
		string text = Utils.ArrayToString(idBoxes);
		instance.photonView.RPC("PhotonHideBoxes", PhotonTargets.All, text);
	}

	[PunRPC]
	private void PhotonHideBoxes(string data)
	{
		int[] ids = Utils.StringToArrayInt(data);
		TimerManager.In(nValue.float01, () =>
		{
			for (int i = nValue.int0; i < ids.Length; i++)
			{
				UsedBox.Add(ids[i]);
				EventManager.Dispatch("EventPickupBox", ids[i], -(int)nValue.int1);
			}
		});
	}

	public static void SetWeapon(int weaponID)
	{
		WeaponType type = WeaponManager.GetWeaponData(weaponID).Type;
		PlayerInput playerInput = GameManager.GetController().PlayerInput;
		WeaponManager.SetSelectWeapon(weaponID);
		WeaponCustomData weaponCustomData = new WeaponCustomData();
		weaponCustomData.AmmoMax = nValue.int0;
		playerInput.PlayerWeapon.UpdateWeapon(type, true, weaponCustomData);
	}
}
