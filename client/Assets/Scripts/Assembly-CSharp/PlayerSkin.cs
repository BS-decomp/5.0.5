using System.Collections.Generic;
using Beebyte.Obfuscator;
using DG.Tweening;
using UnityEngine;

public class PlayerSkin : TimerBehaviour
{
	public bool isPlayerActive;

	public Team PlayerTeam;

	private bool StartDamage;

	public ControllerManager Controller;

	public PlayerAnimator PlayerAnimator;

	public RagdollObject PlayerRagdoll;

	public Transform[] PlayerLimbs;

	public MeshAtlas[] PlayerAtlas;

	public MeshAtlas PlayerHeadAtlas;

	public MeshAtlas[] PlayerBodyAtlas;

	public MeshAtlas[] PlayerLegsAtlas;

	public PlayerSkinIcon PlayerIcon;

	public Transform[] PlayerWeaponContainers;

	public Transform PlayerWeaponRoot;

	public Transform PlayerTwoWeaponRoot;

	public AudioClip[] PlayerFoosteps;

	public AudioSource cachedAudioSource;

	public Transform PlayerTransform;

	public Transform PlayerSpectatePoint;

	public GameObject PlayerRoot;

	public nTimer Timer;

	public PlayerSounds Sounds;

	private bool Sound = true;

	private bool ShowDamage;

	public float PhotonSpeed = 10f;

	public Vector3 PhotonPosition = Vector3.zero;

	public Quaternion PhotonRotation = Quaternion.identity;

	public bool Dead;

	private float Move;

	private float Rotate;

	private Tweener RotateTween;

	private bool Foostep;

	private bool mVisible;

	private int HeadSkin = -1;

	private int BodySkin = -1;

	private int LegsSkin = -1;

	private bool activeRagdoll;

	public TPWeaponShooter SelectWeapon;

	private List<TPWeaponShooter> WeaponsList = new List<TPWeaponShooter>();

	public bool visible
	{
		get
		{
			return mVisible;
		}
	}

	private void Start()
	{
		Controller = PlayerTransform.root.GetComponent<ControllerManager>();
		Timer.In(0.15f, true, CheckPosition);
		Timer.In(0.12f, true, UpdateMove);
		EventManager.AddListener("UpdateSettings", UpdateSettings);
		UpdateSettings();
		RotateTween = DOTween.To(() => Rotate, (float x) =>
		{
			Rotate = x;
		}, 0f, 0.15f).SetAutoKill(false).OnUpdate(UpdateRotate)
			.SetEase(Ease.Linear);
	}

	private void UpdateSettings()
	{
		Sound = Settings.Sound;
		ShowDamage = Settings.ShowDamage;
	}

	[SkipRename]
	public void OnEnableRoot()
	{
		Foostep = false;
		isPlayerActive = true;
		CameraManager.players.Add(this);
		PlayerAnimator.SetDefault();
	}

	[SkipRename]
	public void OnDisableRoot()
	{
		isPlayerActive = false;
		CameraManager.players.Remove(this);
	}

	private void CheckPosition()
	{
		if (visible && !Dead && (PlayerTransform.position - PhotonPosition).sqrMagnitude > 3f)
		{
			PlayerTransform.position = PhotonPosition;
		}
	}

	private void LateUpdate()
	{
		if (!Dead)
		{
			if (visible)
			{
				PlayerTransform.position = Vector3.Lerp(PlayerTransform.position, PhotonPosition, Time.deltaTime * PhotonSpeed);
				PlayerTransform.rotation = Quaternion.Lerp(PlayerTransform.rotation, PhotonRotation, Time.deltaTime * PhotonSpeed);
			}
			else
			{
				PlayerTransform.position = PhotonPosition;
				PlayerTransform.rotation = PhotonRotation;
			}
		}
	}

	private void UpdateMove()
	{
		if (isPlayerActive)
		{
			if (visible)
			{
				PlayerAnimator.move = Move;
			}
			if (!Foostep && Sound && Mathf.Abs(Move) >= 0.3f)
			{
				UpdateFoosteps();
			}
		}
	}

	private void UpdateRotate()
	{
		PlayerAnimator.rotate = Rotate;
	}

	public void SetMove(float move)
	{
		Move = move;
	}

	public void SetRotate(float rotate)
	{
		if (visible && !Dead)
		{
			if (RotateTween != null)
			{
				RotateTween.ChangeStartValue(Rotate);
				RotateTween.ChangeEndValue(rotate).Restart();
			}
		}
		else
		{
			Rotate = rotate;
			UpdateRotate();
		}
	}

	public void SetGrounded(bool grounded)
	{
		if (isPlayerActive)
		{
			PlayerAnimator.grounded = grounded;
		}
	}

	public void SetPlayerVisible(bool visible)
	{
		mVisible = visible;
		if (!visible)
		{
			PlayerAnimator.move = 0f;
		}
	}

	public void SetWeapon(WeaponData weaponType, int skinID, int fireStat, byte[] stickers)
	{
		PlayerAnimator.SetWeapon(weaponType.Animation);
		if (SelectWeapon != null && SelectWeapon.name == weaponType.Name)
		{
			return;
		}
		if (SelectWeapon != null)
		{
			SelectWeapon.Deactive();
		}
		TPWeaponShooter tPWeaponShooter = ContainsWeapon(weaponType.Name);
		if (tPWeaponShooter == null)
		{
			GameObject gameObject = Utils.AddChild(weaponType.TpsPrefab, PlayerWeaponRoot, weaponType.TpsPrefab.transform.position, weaponType.TpsPrefab.transform.rotation);
			SelectWeapon = gameObject.GetComponent<TPWeaponShooter>();
			SelectWeapon.name = weaponType.Name;
			WeaponsList.Add(SelectWeapon);
			SelectWeapon.Init(weaponType.ID, skinID, this);
			if (fireStat > 0)
			{
				SelectWeapon.SetFireStat(fireStat);
			}
			SelectWeapon.SetStickers(stickers);
		}
		else
		{
			SelectWeapon = tPWeaponShooter;
			SelectWeapon.WeaponSkin = skinID;
			SelectWeapon.UpdateSkin();
			if (fireStat > 0)
			{
				SelectWeapon.UpdateFireStat(fireStat);
			}
			SelectWeapon.SetStickers(stickers);
		}
		SelectWeapon.Active();
		Sounds.Stop();
	}

	private TPWeaponShooter ContainsWeapon(string weaponName)
	{
		for (int i = 0; i < WeaponsList.Count; i++)
		{
			if (weaponName == WeaponsList[i].name)
			{
				return WeaponsList[i];
			}
		}
		return null;
	}

	public void Fire()
	{
		if (SelectWeapon != null)
		{
			SelectWeapon.Fire(visible);
		}
	}

	public void Reload()
	{
		if (SelectWeapon != null)
		{
			PlayerAnimator.reload = true;
			SelectWeapon.Reload();
		}
	}

	public void Damage(DamageInfo damageInfo)
	{
		if (!Dead && (PlayerTeam != damageInfo.AttackerTeam || GameManager.GetFriendDamage()) && !StartDamage)
		{
			if (ShowDamage)
			{
				UIToast.Show(Localization.Get("Damage") + ": " + damageInfo.Damage, 2f);
			}
			UICrosshair.Hit();
			Controller.Damage(damageInfo);
		}
	}

	public void ActiveRagdoll(Vector3 force, bool head)
	{
		if (visible)
		{
			if (force.magnitude < 0.5f)
			{
				force = new Vector3(0f, 0f, Random.Range(-1, 1));
			}
			Sounds.Stop();
			if (!activeRagdoll)
			{
				Timer.In(2f, () =>
				{
					if (Dead)
					{
						if (activeRagdoll)
						{
							DeactiveRagdoll();
						}
					}
					else
					{
						DeactiveRagdoll();
					}
				});
			}
			activeRagdoll = true;
			SelectWeapon.SetParent(PlayerRagdoll.playerWeaponRoot, PlayerRagdoll.player2WeaponRoot);
			PlayerRagdoll.Active(force, PlayerLimbs);
			PlayerRoot.SetActive(false);
		}
		else
		{
			if (activeRagdoll)
			{
				DeactiveRagdoll();
			}
			PlayerRoot.SetActive(false);
		}
	}

	public void DeactiveRagdoll()
	{
		SelectWeapon.SetParent(PlayerWeaponRoot, PlayerTwoWeaponRoot);
		activeRagdoll = false;
		PlayerRagdoll.Deactive();
	}

	private void UpdateFoosteps()
	{
		Foostep = true;
		cachedAudioSource.pitch = Random.Range(1f, 1.5f);
		cachedAudioSource.clip = PlayerFoosteps[Random.Range(0, PlayerFoosteps.Length)];
		cachedAudioSource.Play();
		Timer.In(0.3f, FinishFoosteps);
	}

	private void FinishFoosteps()
	{
		Foostep = false;
	}

	public void SetPosition(Vector3 pos)
	{
		PhotonPosition = pos;
		PlayerTransform.position = PhotonPosition;
	}

	public void SetRotation(Vector3 rot)
	{
		PhotonRotation = Quaternion.Euler(rot);
		PlayerTransform.rotation = PhotonRotation;
	}

	public void SetSkin(int head, int body, int legs)
	{
		HeadSkin = head;
		BodySkin = body;
		LegsSkin = legs;
	}

	public void UpdateSkin()
	{
		UIAtlas atlas = ((PlayerTeam != Team.Blue) ? GameSettings.instance.PlayerAtlasRed : GameSettings.instance.PlayerAtlasBlue);
		if (HeadSkin == 99)
		{
			atlas = GameSettings.instance.PlayerAtlasRed;
		}
		Timer.In(0.01f, () =>
		{
			PlayerHeadAtlas.atlas = atlas;
			PlayerHeadAtlas.spriteName = "0-" + HeadSkin;
			for (int i = 0; i < PlayerBodyAtlas.Length; i++)
			{
				PlayerBodyAtlas[i].atlas = atlas;
				PlayerBodyAtlas[i].spriteName = "1-" + BodySkin;
			}
			for (int j = 0; j < PlayerLegsAtlas.Length; j++)
			{
				PlayerLegsAtlas[j].atlas = atlas;
				PlayerLegsAtlas[j].spriteName = "2-" + LegsSkin;
			}
		});
		Timer.In(Random.Range(0.1f, 0.12f), () =>
		{
			PlayerRagdoll.SetSkin(atlas, HeadSkin.ToString(), BodySkin.ToString(), LegsSkin.ToString());
		});
	}

	[SkipRename]
	public void StartDamageTime()
	{
		if (GameManager.isStartDamage())
		{
			StartDamage = true;
			Timer.In(GameManager.GetStartDamageTime(), () =>
			{
				StartDamage = false;
			});
		}
	}
}
