using System.Collections.Generic;
using System.Linq;
using Photon;

public class FootballMode : PunBehaviour
{
	private void Awake()
	{
		PhotonClassesManager.Add(this);
	}

	private void Start()
	{
		UIGameManager.SetActiveScore(true, -(int)nValue.int1);
		GameManager.SetStartDamageTime(-(int)nValue.int1);
		UIPanelManager.ShowPanel("Display");
		CameraManager.ActiveStaticCamera();
		GameManager.GetController().PlayerInput.PlayerWeapon.PushRigidbody = true;
		if (PhotonNetwork.isMasterClient)
		{
			TimerManager.In(nValue.float05, () =>
			{
				ActivationWaitPlayer();
			});
		}
		else
		{
			UISelectTeam.OnStart();
		}
		TimerManager.In(nValue.float05, () =>
		{
			PlayerInput playerInput = GameManager.GetController().PlayerInput;
			playerInput.BunnyHopEnabled = true;
			playerInput.BunnyHopSpeed = nValue.float025;
			playerInput.FPController.MotorJumpForce = nValue.float02;
			playerInput.FPController.MotorAirSpeed = (int)nValue.int1;
		});
		EventManager.AddListener<Team>("SelectTeam", OnSelectTeam);
	}

	private void OnSelectTeam(Team team)
	{
		UIPanelManager.ShowPanel("Display");
		if ((bool)GameManager.GetController().PlayerInput.Dead)
		{
			CameraManager.ActiveSpectateCamera();
		}
	}

	private void ActivationWaitPlayer()
	{
		EventManager.Dispatch("WaitPlayer");
		GameManager.UpdateRoundState(RoundState.WaitPlayer);
		GameManager.OnSelectTeam(Team.Blue);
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
		if (PhotonNetwork.isMasterClient)
		{
			GameManager.UpdateScore(playerConnect);
		}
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
		FootballManager.StartRound();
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

	public void OnCreatePlayer()
	{
		OnCreatePlayer(default(PhotonMessageInfo));
	}

	[PunRPC]
	private void OnCreatePlayer(PhotonMessageInfo info)
	{
		if (PhotonNetwork.player.GetTeam() != Team.None)
		{
			WeaponManager.SetSelectWeapon(WeaponType.Pistol, nValue.int0);
			WeaponManager.SetSelectWeapon(WeaponType.Rifle, nValue.int0);
			PlayerInput playerInput = GameManager.GetController().PlayerInput;
			playerInput.SetHealth(nValue.int100);
			if (info.timestamp != (double)(int)nValue.int0)
			{
				float duration = (float)(PhotonNetwork.time - info.timestamp + (double)(int)nValue.int3);
				playerInput.SetMove(false, duration);
			}
			CameraManager.DeactiveAll();
			int num = UIPlayerStatistics.GetPlayerStatsPosition(PhotonNetwork.player) - (int)nValue.int1;
			if (PhotonNetwork.player.GetTeam() == Team.Red)
			{
				num += (int)nValue.int6;
			}
			GameManager.GetController().ActivePlayer(GameManager.GetSpawn(num).GetSpawnPosition(), GameManager.GetSpawn(num).GetSpawnRotation());
			playerInput.PlayerWeapon.UpdateWeaponAll(WeaponType.Knife);
		}
	}

	public void Goal(PhotonPlayer player, Team gateTeam)
	{
		bool flag = false;
		UIMainStatus.Add(player.NickName + " [@]", false, (int)nValue.int5, "scored a goal");
		if (player.GetTeam() == Team.Red)
		{
			if (gateTeam == Team.Blue)
			{
				++GameManager.RedScore;
				GameManager.UpdateScore();
			}
			else
			{
				++GameManager.BlueScore;
				GameManager.UpdateScore();
				flag = true;
			}
		}
		else if (gateTeam == Team.Red)
		{
			++GameManager.BlueScore;
			GameManager.UpdateScore();
		}
		else
		{
			++GameManager.RedScore;
			GameManager.UpdateScore();
			flag = true;
		}
		base.photonView.RPC("OnFinishRound", PhotonTargets.All);
		if (flag)
		{
			TimerManager.In(nValue.float15, () =>
			{
				UIMainStatus.Add("[@]", false, (int)nValue.int3, "Autogoal");
			});
			base.photonView.RPC("AutoGoal", player);
		}
		else
		{
			base.photonView.RPC("GoalPlayer", player);
		}
	}

	[PunRPC]
	private void GoalPlayer()
	{
		PhotonNetwork.player.SetKills1();
		PlayerRoundManager.SetXP((int)nValue.int10 + (int)nValue.int2 * PhotonNetwork.playerList.Length);
		PlayerRoundManager.SetMoney((int)nValue.int4 + PhotonNetwork.playerList.Length - (int)nValue.int1);
	}

	[PunRPC]
	private void AutoGoal()
	{
		PhotonNetwork.player.SetDeaths1();
	}

	[PunRPC]
	private void OnFinishRound(PhotonMessageInfo info)
	{
		GameManager.UpdateRoundState(RoundState.EndRound);
		GameManager.BalanceTeam(true);
		float delay = (float)(int)nValue.int5 - (float)(PhotonNetwork.time - info.timestamp);
		TimerManager.In(delay, () =>
		{
			OnStartRound();
		});
	}

	private void CheckPlayers()
	{
		if (!PhotonNetwork.isMasterClient || GameManager.GetRoundState() == RoundState.EndRound)
		{
			return;
		}
		PhotonPlayer[] playerList = PhotonNetwork.playerList;
		bool flag = false;
		bool flag2 = false;
		for (int i = nValue.int0; i < playerList.Length; i++)
		{
			if (playerList[i].GetTeam() == Team.Blue && !playerList[i].GetDead())
			{
				flag = true;
				break;
			}
		}
		for (int j = nValue.int0; j < playerList.Length; j++)
		{
			if (playerList[j].GetTeam() == Team.Red && !playerList[j].GetDead())
			{
				flag2 = true;
				break;
			}
		}
		if (!flag || !flag2)
		{
			base.photonView.RPC("OnFinishRound", PhotonTargets.All);
		}
	}

	private void UpdateMasterServer()
	{
		if (PhotonNetwork.isMasterClient && GameManager.GetRoundState() == RoundState.PlayRound)
		{
			List<PhotonPlayer> list = PhotonNetwork.playerList.ToList();
			list.Sort(SortByPing);
			if (list[nValue.int0].ID != PhotonNetwork.player.ID)
			{
				PhotonNetwork.SetMasterClient(list[nValue.int0]);
			}
		}
	}

	public static int SortByPing(PhotonPlayer a, PhotonPlayer b)
	{
		return a.GetPing().CompareTo(b.GetPing());
	}
}
