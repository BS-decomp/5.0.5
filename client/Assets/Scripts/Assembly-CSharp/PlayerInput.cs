using System;
using DG.Tweening;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
	public CryptoInt3 Health = 100;

	public Team PlayerTeam;

	public CryptoFloat PlayerSpeed = 0.18f;

	public bool isAwake;

	public CryptoBool Dead = true;

	public CryptoBool NoDamage;

	public CryptoBool Move = true;

	public CryptoBool Zombie;

	public CryptoBool DamageSpeed = false;

	public CryptoInt DamageForce = 0;

	public CryptoBool MoveIce = false;

	public CryptoInt3 MaxHealth = 100;

	public CryptoBool Climb = false;

	public CryptoBool Water = false;

	[Header("UFPS")]
	public vp_FPController FPController;

	public vp_FPCamera FPCamera;

	[Header("Player")]
	public Transform PlayerTransform;

	public Camera PlayerCamera;

	public Camera PlayerWeaponCamera;

	public PlayerWeapons PlayerWeapon;

	public ControllerManager Controller;

	public AudioClip[] PlayerFoosteps;

	[Disabled]
	public Vector2 MoveAxis;

	[Disabled]
	public Vector2 LookAxis;

	[Disabled]
	public float RotateCamera;

	[Header("Fall Damage")]
	public CryptoBool FallDamage;

	public CryptoFloat FallDamageThreshold = 10f;

	private CryptoBool FallingDamage = false;

	private float StartFallDamage;

	[Header("AFK")]
	public bool AfkEnabled;

	public float AfkDuration = 40f;

	private float AfkTimer = -1f;

	[Header("Bunny Hop")]
	public CryptoBool BunnyHopEnabled;

	public CryptoFloat BunnyHopSpeed = 0.4f;

	public CryptoFloat BunnyHopLerp = 5f;

	public CryptoFloat BunnyHopDefaultLerp = 0.5f;

	public CryptoFloat BunnyHopDefaultSpeed = 0.18f;

	private CryptoBool BunnyHopActive = false;

	private CryptoBool BunnyHopAutoJump;

	[Header("Surf")]
	public CryptoBool SurfEnabled;

	public CryptoFloat SurfAcceleration = 2f;

	public CryptoFloat SurfMaxSpeed = 120f;

	private CryptoFloat SurfSpeed;

	private CryptoBool Surf;

	private CryptoBool isStopSurf;

	[Header("Others")]
	public AudioSource m_AudioSource;

	public nTimer Timer;

	private CryptoBool isJump;

	private int MoveTimerID;

	private bool isCursor = true;

	private byte GroundedDetect;

	public static PlayerInput instance;

	public bool Grounded
	{
		get
		{
			if ((bool)Water || (bool)Surf)
			{
				return false;
			}
			return mCharacterController.isGrounded;
		}
	}

	public CharacterController mCharacterController
	{
		get
		{
			return FPController.mCharacterController;
		}
	}

	private void Start()
	{
		instance = this;
		isAwake = true;
		Controller = base.transform.root.GetComponent<ControllerManager>();
		SetHealth(Health);
		EventManager.AddListener("UpdateSettings", UpdateSettings);
		UpdateSettings();
		Timer.In((int)nValue.int3, true, CheckController);
		Timer.In((int)nValue.int1, true, CheckCamera);
		Timer.In((int)nValue.int2, true, UpdateValue);
	}

	[ContextMenu("UpdateValue")]
	private void UpdateValue()
	{
		Health.UpdateValue();
		PlayerSpeed.UpdateValue();
		Dead.UpdateValue();
		NoDamage.UpdateValue();
		Move.UpdateValue();
		Zombie.UpdateValue();
		DamageSpeed.UpdateValue();
		DamageForce.UpdateValue();
		MoveIce.UpdateValue();
		MaxHealth.UpdateValue();
		Climb.UpdateValue();
		Water.UpdateValue();
		FallDamage.UpdateValue();
		FallDamageThreshold.UpdateValue();
		FallingDamage.UpdateValue();
		BunnyHopEnabled.UpdateValue();
		BunnyHopSpeed.UpdateValue();
		BunnyHopLerp.UpdateValue();
		BunnyHopDefaultLerp.UpdateValue();
		BunnyHopDefaultSpeed.UpdateValue();
		BunnyHopActive.UpdateValue();
		BunnyHopAutoJump.UpdateValue();
		SurfEnabled.UpdateValue();
		SurfAcceleration.UpdateValue();
		SurfMaxSpeed.UpdateValue();
		SurfSpeed.UpdateValue();
		Surf.UpdateValue();
		isStopSurf.UpdateValue();
		isJump.UpdateValue();
	}

	private void OnEnable()
	{
		LODObject.Target = PlayerCamera.transform;
		vp_FPCamera fPCamera = FPCamera;
		fPCamera.BobStepCallback = (vp_FPCamera.BobStepDelegate)Delegate.Combine(fPCamera.BobStepCallback, new vp_FPCamera.BobStepDelegate(PlayFoosteps));
		InputManager.GetButtonDownEvent += GetButtonDown;
		InputManager.GetButtonUpEvent += GetButtonUp;
		InputManager.GetAxisEvent += GetAxis;
		if (GameManager.isStartDamage())
		{
			StartNoDamage();
		}
		if ((bool)Climb)
		{
			SetClimb(false);
		}
		if ((bool)Water)
		{
			SetWater(false);
		}
		if ((bool)MoveIce)
		{
			SetMoveIce(false);
		}
		Dead = false;
	}

	private void OnDisable()
	{
		vp_FPCamera fPCamera = FPCamera;
		fPCamera.BobStepCallback = (vp_FPCamera.BobStepDelegate)Delegate.Remove(fPCamera.BobStepCallback, new vp_FPCamera.BobStepDelegate(PlayFoosteps));
		InputManager.GetButtonDownEvent -= GetButtonDown;
		InputManager.GetButtonUpEvent -= GetButtonUp;
		InputManager.GetAxisEvent -= GetAxis;
		MoveAxis = Vector2.zero;
		LookAxis = Vector2.zero;
		BunnyHopAutoJump = false;
		SurfSpeed = nValue.float0;
		Dead = true;
		isJump = false;
	}

	private void GetButtonDown(string name)
	{
		if (name == "Jump")
		{
			isJump = true;
		}
	}

	private void GetButtonUp(string name)
	{
		if (name == "Jump")
		{
			isJump = false;
		}
	}

	private void GetAxis(string name, float value)
	{
		switch (name)
		{
		case "Horizontal":
			MoveAxis.x = value;
			break;
		case "Vertical":
			MoveAxis.y = value;
			break;
		case "Mouse X":
			LookAxis.x = value;
			break;
		case "Mouse Y":
			LookAxis.y = value;
			break;
		}
	}

	private void Update()
	{
		if (mCharacterController.isGrounded != FPController.Grounded)
		{
			MoveAxis = Vector2.zero;
			LookAxis = Vector2.zero;
		}
		UpdateMove();
		UpdateLook();
		UpdateJump();
		UpdateBunnyHop();
		UpdateSurf();
		UpdateFallDamage();
		UpdateVelocity();
		UpdateAFK();
	}

	private void UpdateMove()
	{
		if ((bool)Move)
		{
			MoveAxis = MoveAxis.normalized;
			if (PlayerWeapon.isScope && (bool)PlayerWeapon.GetSelectedWeaponData().Scope2)
			{
				MoveAxis /= (float)(int)nValue.int2;
			}
			FPController.OnValue_InputMoveVector = MoveAxis;
		}
	}

	private void UpdateLook()
	{
		if (PlayerWeapon.isScope)
		{
			LookAxis *= (float)((!PlayerWeapon.GetSelectedWeaponData().Scope) ? PlayerWeapon.GetSelectedWeaponData().Scope2Sensitivity : PlayerWeapon.GetSelectedWeaponData().ScopeSensitivity);
		}
		FPCamera.UpdateLook(LookAxis);
		RotateCamera = (0f - FPCamera.Pitch) / (float)nValue.float60;
	}

	private void UpdateJump()
	{
		if ((bool)BunnyHopAutoJump)
		{
			if (Grounded)
			{
				if (FPController.CanStartJump())
				{
					FPController.OnStartJump();
				}
			}
			else
			{
				FPController.OnStopJump();
			}
		}
		else if ((bool)isJump && !Climb && !Water)
		{
			if (FPController.CanStartJump())
			{
				FPController.OnStartJump();
			}
		}
		else
		{
			FPController.OnStopJump();
		}
	}

	private void UpdateBunnyHop()
	{
		if (!BunnyHopEnabled)
		{
			return;
		}
		if (!Grounded && mCharacterController.velocity.sqrMagnitude > (float)(int)nValue.int20)
		{
			if (!BunnyHopActive)
			{
				BunnyHopActive = true;
				DOTween.Kill("BunnyHop");
				DOTween.To(() => FPController.MotorAcceleration, (float x) =>
				{
					FPController.MotorAcceleration = x;
				}, BunnyHopSpeed, BunnyHopLerp).SetId("BunnyHop");
			}
		}
		else if ((bool)BunnyHopActive)
		{
			BunnyHopActive = false;
			DOTween.Kill("BunnyHop");
			DOTween.To(() => FPController.MotorAcceleration, (float x) =>
			{
				FPController.MotorAcceleration = x;
			}, BunnyHopDefaultSpeed, BunnyHopDefaultLerp).SetId("BunnyHop");
		}
	}

	private void UpdateSurf()
	{
		if (!SurfEnabled)
		{
			return;
		}
		if ((bool)isStopSurf)
		{
			Surf = false;
			SurfSpeed = nValue.float0;
			FPController.Stop();
			isStopSurf = false;
			return;
		}
		if (FPController.GroundAngle > (float)(int)nValue.int30 && mCharacterController.isGrounded)
		{
			if (!Surf)
			{
				SurfSpeed = (float)SurfSpeed + ((float)SurfAcceleration + mCharacterController.velocity.magnitude * (float)SurfAcceleration);
			}
			else
			{
				SurfSpeed = (float)SurfSpeed + (float)SurfAcceleration;
			}
			Surf = true;
		}
		else if (FPController.GroundAngle < (float)(int)nValue.int30 && mCharacterController.isGrounded)
		{
			Surf = false;
			SurfSpeed = nValue.float0;
		}
		else if ((float)SurfSpeed > (float)nValue.float0)
		{
			Surf = false;
			SurfSpeed = (float)SurfSpeed - (float)SurfAcceleration / (float)(int)nValue.int3;
		}
		SurfSpeed = Mathf.Clamp(SurfSpeed, nValue.float0, SurfMaxSpeed);
		if ((float)SurfSpeed > (float)nValue.float0)
		{
			FPController.AddForce(FPCamera.Forward * ((float)SurfSpeed * (float)nValue.float00001 + MoveAxis.y / (float)(int)nValue.int100));
		}
	}

	private void UpdateFallDamage()
	{
		if (!FallDamage)
		{
			return;
		}
		if (Grounded)
		{
			if ((bool)FallingDamage)
			{
				FallingDamage = false;
				if (PlayerTransform.position.y < StartFallDamage - (float)FallDamageThreshold)
				{
					int damage = (int)(StartFallDamage - PlayerTransform.position.y);
					DamageInfo damageInfo = DamageInfo.Get(damage, Vector3.zero, Team.None, nValue.int0, nValue.int0, -(int)nValue.int1, false);
					Damage(damageInfo);
				}
			}
		}
		else if (!FallingDamage)
		{
			FallingDamage = true;
			StartFallDamage = PlayerTransform.position.y;
		}
	}

	private void UpdateVelocity()
	{
		if (mCharacterController.velocity.y < (float)(-(int)nValue.int100))
		{
			DamageInfo damageInfo = DamageInfo.Get(nValue.int1000, Vector3.zero, Team.None, nValue.int0, nValue.int0, -(int)nValue.int1, false);
			Damage(damageInfo);
		}
	}

	public void SetBunnyHopAutoJump(bool active)
	{
		BunnyHopAutoJump = active;
	}

	public void Damage(DamageInfo damageInfo)
	{
		if ((bool)Dead || (bool)NoDamage)
		{
			damageInfo.Dispose();
			return;
		}
		Health = (int)Health - damageInfo.Damage;
		Health = Mathf.Clamp(Health, nValue.int0, MaxHealth);
		UIGameManager.SetHealthLabel(Health);
		if (damageInfo.AttackPosition != Vector3.zero)
		{
			UIDamage.Damage(damageInfo.AttackPosition, FPCamera.Transform);
			if ((int)DamageForce > (int)nValue.int0)
			{
				float num = (float)(int)nValue.int1 - Vector3.Distance(PlayerTransform.position, damageInfo.AttackPosition) / (float)(int)nValue.int100;
				Vector3 force = (damageInfo.AttackPosition - PlayerTransform.position).normalized * num * -(int)DamageForce / (int)nValue.int100;
				force.y = nValue.float0;
				FPController.AddForce(force);
			}
		}
		if ((int)Health <= (int)nValue.int0)
		{
			GameManager.OnDeadPlayer(damageInfo);
			PlayerWeapon.DeactiveScope();
		}
		else
		{
			if ((bool)DamageSpeed)
			{
				FPController.MotorAcceleration = nValue.float013;
				if (DOTween.IsTweening("DamageSpeed"))
				{
					DOTween.Kill("DamageSpeed");
				}
				DOTween.To(() => FPController.MotorAcceleration, (float x) =>
				{
					FPController.MotorAcceleration = x;
				}, nValue.float019, nValue.float15).SetId("DamageSpeed");
			}
			FPCamera.AddRollForce(UnityEngine.Random.Range(-(int)nValue.int2, nValue.int2));
		}
		damageInfo.Dispose();
	}

	private void PlayFoosteps()
	{
		if (!Water && !Climb && Grounded)
		{
			UpdateFoosteps();
		}
	}

	public void UpdateFoosteps()
	{
		if (Settings.Sound)
		{
			AudioClip clip = PlayerFoosteps[UnityEngine.Random.Range(nValue.int0, PlayerFoosteps.Length)];
			m_AudioSource.pitch = UnityEngine.Random.Range(1f, 1.5f);
			m_AudioSource.clip = clip;
			m_AudioSource.Play();
		}
	}

	public void StartNoDamage()
	{
		NoDamage = true;
		try
		{
			float startDamageTime = GameManager.GetStartDamageTime();
			if (startDamageTime != (float)(-(int)nValue.int1))
			{
				Timer.In(GameManager.GetStartDamageTime(), () =>
				{
					NoDamage = false;
				});
			}
		}
		catch
		{
			NoDamage = false;
		}
	}

	private void UpdateSettings()
	{
		Timer.In(nValue.float01, () =>
		{
			float num = Settings.Sensitivity * 16f;
			FPCamera.MouseSensitivity = new Vector2(num, num);
			PlayerWeaponCamera.enabled = Settings.ShowWeapon;
		});
	}

	public void SetHealth(int health)
	{
		Health = health;
		UIGameManager.SetHealthLabel(Health);
	}

	public void SetMove(bool move)
	{
		Move = move;
		if (!move)
		{
			MoveAxis = Vector2.zero;
			FPController.OnValue_InputMoveVector = MoveAxis;
		}
	}

	public void SetMove(bool move, float duration)
	{
		Move = move;
		if (Timer.isActive(MoveTimerID))
		{
			Timer.Cancel(MoveTimerID);
		}
		MoveTimerID = Timer.In(duration, () =>
		{
			Move = !move;
		});
	}

	public void SetMoveIce(bool active)
	{
		MoveIce = active;
		if (active)
		{
			DOTween.To(() => FPController.MotorDamping, (float x) =>
			{
				FPController.MotorDamping = x;
			}, nValue.float002, nValue.float02);
		}
		else
		{
			DOTween.To(() => FPController.MotorDamping, (float x) =>
			{
				FPController.MotorDamping = x;
			}, nValue.float017, nValue.float02);
		}
	}

	public void UpdatePlayerSpeed(float speed)
	{
		PlayerSpeed = speed;
		FPController.MotorAcceleration = PlayerSpeed;
	}

	public void SetPlayerSpeed(float mass)
	{
		FPController.MotorAcceleration = (float)PlayerSpeed - mass;
	}

	public void SetClimb(bool active)
	{
		Climb = active;
		if ((bool)Climb)
		{
			FPController.Stop();
			FPController.PhysicsGravityModifier = (int)nValue.int0;
			FPController.MotorFreeFly = true;
		}
		else
		{
			FPController.PhysicsGravityModifier = nValue.float02;
			FPController.MotorFreeFly = false;
		}
	}

	public void SetWater(bool active)
	{
		SetWater(active, false);
	}

	public void SetWater(bool active, bool freeGravity)
	{
		Water = active;
		if ((bool)Water)
		{
			if (freeGravity)
			{
				FPController.Stop();
			}
			FPController.PhysicsGravityModifier = nValue.float001;
			FPController.MotorFreeFly = true;
		}
		else
		{
			FPController.PhysicsGravityModifier = nValue.float02;
			FPController.MotorFreeFly = false;
		}
	}

	public void StopSurf()
	{
		if ((bool)Surf)
		{
			isStopSurf = true;
		}
	}

	private void CheckController()
	{
		if ((bool)Dead)
		{
			return;
		}
		if (mCharacterController.slopeLimit != (float)nValue.float45)
		{
			CheckManager.Detected();
		}
		if (mCharacterController.stepOffset != (float)nValue.float03)
		{
			CheckManager.Detected();
		}
		if (mCharacterController.center.x != (float)(int)nValue.int0 && mCharacterController.center.y != (float)nValue.float0745 && mCharacterController.center.z != (float)(int)nValue.int0)
		{
			CheckManager.Detected();
		}
		if (mCharacterController.radius != (float)nValue.float0375)
		{
			CheckManager.Detected();
		}
		if (mCharacterController.height != (float)nValue.float149)
		{
			CheckManager.Detected();
		}
		if (mCharacterController.isGrounded)
		{
			if (Physics.CheckSphere(PlayerTransform.position, mCharacterController.radius, -1749041173))
			{
				GroundedDetect = (byte)Mathf.Max(GroundedDetect--, nValue.int0);
			}
			else
			{
				GroundedDetect += (byte)(int)nValue.int3;
			}
		}
		if (GroundedDetect >= (int)nValue.int9)
		{
			CheckManager.Detected("Controller Error");
		}
	}

	private void CheckCamera()
	{
		if (Mathf.Abs(FPCamera.Transform.localPosition.x) > (float)(int)nValue.int2 || Mathf.Abs(FPCamera.Transform.localPosition.y) > (float)(int)nValue.int2 || Mathf.Abs(FPCamera.Transform.localPosition.z) > (float)(int)nValue.int2)
		{
			GroundedDetect++;
			if (GroundedDetect >= (int)nValue.int3)
			{
				CheckManager.Detected("Camera Error");
			}
		}
	}

	private void UpdateAFK()
	{
		if (!AfkEnabled)
		{
			return;
		}
		if (Input.touchCount != 0)
		{
			if (Input.touches[0].phase == TouchPhase.Began)
			{
				StopAFK();
			}
			if (Input.touches[0].phase == TouchPhase.Ended || Input.touches[0].phase == TouchPhase.Canceled)
			{
				StartAFK();
			}
		}
		if (AfkTimer != -1f && GameManager.GetRoundState() == RoundState.PlayRound)
		{
			AfkTimer -= Time.deltaTime;
			if (AfkTimer < 0f)
			{
				AFKDetection();
			}
		}
	}

	public void StartAFK()
	{
		if (AfkEnabled)
		{
			AfkTimer = AfkDuration;
		}
	}

	public void StopAFK()
	{
		AfkTimer = -1f;
	}

	private void AFKDetection()
	{
		GameManager.SetLeaveRoomText("AFK");
		PhotonNetwork.LeaveRoom();
	}
}
